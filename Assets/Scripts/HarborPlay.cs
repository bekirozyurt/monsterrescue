using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static HarborArt;
using static HarborBoard;

public sealed partial class Harbor
{
    int pressed=-1, finger=-1;
    int[] preview=Array.Empty<int>();

    void Highlight(int start,bool single){
        preview=single ? new[]{start} : board.Cluster(start);
        foreach(int i in preview){
            pieces[i].localScale=Vector3.one*.91f;
            pieces[i].GetChild(0).GetComponent<RawImage>().color=new Color(1,.98f,.94f,.84f);
        }
    }
    void RestoreGroup(){
        foreach(int i in preview){
            pieces[i].localScale=Vector3.one;
            pieces[i].GetChild(0).GetComponent<RawImage>().color=Color.white;
        }
        preview=Array.Empty<int>();
    }
    Vector2 origin;
    Action hit;
    Rect area;
    void ResetInput(){pressed=finger=-1;hit=null;}
    Vector2 Local(Vector2 p)=>new Vector2((p.x-safe.center.x)/scale+360,(safe.yMax-p.y)/scale);
    void Update(){
        if(!root)return;
        if(safe!=Screen.safeArea){Draw();return;}
        for(int i=0;i<dance.Count;i++){
            float wave=Mathf.Sin(Time.time*6+i*.85f);
            var p=dance[i];
            p.anchoredPosition=new Vector2(p.anchoredPosition.x,-h*.5f+31+Mathf.Max(0,wave)*48);
            p.localRotation=Quaternion.Euler(0,0,wave*10);
        }
        if(busy)return;
        if(Input.GetKeyDown(KeyCode.Escape)){
            if(panel=="")Menu("pause");
            else Draw();
            return;
        }
        if(hint.HasValue){
            var m=hint.Value;
            float pulse=(1+Mathf.Sin(Time.time*6))*.5f;
            pieces[m.a].localScale=Vector3.one*(.96f+.12f*pulse);
            if(m.Swap)pieces[m.a].anchoredPosition=Vector2.Lerp(Pos(m.a),Pos(m.b),pulse*.4f);
        }
        if(Input.touchCount>0){
            for(int i=0;i<Input.touchCount;i++){
                var t=Input.GetTouch(i);
                if(t.phase==TouchPhase.Began && finger<0){
                    finger=t.fingerId;Down(Local(t.position));
                }else if(t.fingerId==finger){
                    if(t.phase==TouchPhase.Canceled){Cancel();return;}
                    if(t.phase==TouchPhase.Ended){Up(Local(t.position));return;}
                    if(t.phase==TouchPhase.Moved && Drag(Local(t.position)))return;
                }
            }
        }else if(finger>=0)Cancel();
        else if(!Application.isMobilePlatform){
            if(Input.GetMouseButtonDown(0))Down(Local(Input.mousePosition));
            if(Input.GetMouseButton(0))Drag(Local(Input.mousePosition));
            if(Input.GetMouseButtonUp(0))Up(Local(Input.mousePosition));
        }
    }
    void Cancel(){
        RestoreGroup();
        if(pressed>=0 && pieces[pressed]){
            pieces[pressed].localScale=Vector3.one;
            pieces[pressed].anchoredPosition=Pos(pressed);
        }
        ResetInput();
    }
    void ClearHint(){
        if(!hint.HasValue)return;
        RestoreGroup();
        int i=hint.Value.a;
        pieces[i].localScale=Vector3.one;pieces[i].anchoredPosition=Pos(i);hint=null;
    }
    void Down(Vector2 p){
        ClearHint();
        foreach(var item in buttons){
            if(item.area.Contains(p)){area=item.area;hit=item.click;return;}
        }
        if(panel!="")return;
        int x=Mathf.FloorToInt((p.x-42)/step),y=Mathf.FloorToInt((p.y-top)/step);
        if(x<0 || x>=board.width || y<0 || y>=board.Height)return;
        int i=x+y*board.width;
        char value=board.cells[i];
        if(Pet(value)){
            tip.text=string.Format(GameText.PetTip,names[value-'A']);
            Play("voice"+names[value-'A'],.5f);
        }else if(Block(value)){
            pressed=i;origin=p;
            Highlight(i,ring);
            pieces[i].SetAsLastSibling();pieces[i].localScale=Vector3.one*1.065f;
        }
    }
    bool Drag(Vector2 p){
        if(pressed<0 || ring)return false;
        Vector2 delta=(p-origin)/step;
        float x=Mathf.Abs(delta.x),y=Mathf.Abs(delta.y);
        if(Mathf.Max(x,y)<.24f || Mathf.Max(x,y)<Mathf.Min(x,y)*1.12f){
            pieces[pressed].anchoredPosition=Pos(pressed)+Vector2.ClampMagnitude(new Vector2(delta.x,-delta.y),.22f)*step;
            return false;
        }
        int a=pressed,b=a+(x>y?(delta.x>0?1:-1):(delta.y>0?board.width:-board.width));
        Cancel();
        if(b<0 || b>=board.cells.Length || !board.Near(a,b)){tip.text=GameText.Adjacent;return true;}
        // Tracing along one color is equivalent to tapping its cluster.
        Attempt(board.cells[a]==board.cells[b]?new Move(a):new Move(a,b));return true;
    }
    void Up(Vector2 p){
        if(hit!=null){
            var action=hit;ResetInput();
            if(area.Contains(p)){Play("button",.48f);action();}
            return;
        }
        if(Drag(p))return;
        int a=pressed;Cancel();
        if(a>=0 && Vector2.Distance(p,origin)<step*.4f)Attempt(new Move(a,ring?-2:-1));
    }
    void ToggleRing(){
        if(board.rings==0){tip.text=GameText.NoRing;return;}
        ring=!ring;
        tip.text=ring?GameText.RingSelected:Tip();
    }
    void Suggest(){
        // Replay the verified route if the player is on it. On alternate
        // paths, prefer moves that lower monsters and conserve lifebuoys.
        string row=levels[board.level-1];
        var test=Load(row);
        foreach(string token in row.Split(';')[5].Split(' ')){
            var pair=token.Split(',');
            var m=new Move(int.Parse(pair[0]),int.Parse(pair[1]));
            if(test.cells==board.cells && test.rings==board.rings){hint=m;break;}
            test=test.Play(m).after;
        }
        if(!hint.HasValue)hint=rescue;
        if(!hint.HasValue){
            hint=board.Choices().OrderByDescending(s=>s.after.Won?10000:
                (!s.after.Choices().Any()?-500:0)-4*s.after.Depth()+s.popped.Length-(s.move.Ring?5:0)).First().move;
        }
        var v=hint.Value;ring=v.Ring;
        pieces[v.a].SetAsLastSibling();
        Highlight(v.a,v.Swap||v.Ring);
        if(v.Swap){
            var dir=v.b-v.a;
            string word=dir==1?GameText.Right:dir==-1?GameText.Left:dir>0?GameText.Down:GameText.Up;
            tip.text=string.Format(GameText.Swipe,word);
        }else tip.text=ring?GameText.RingHint:GameText.Tap;
    }
    void Attempt(Move m){
        var s=board.Play(m);
        if(s==null){
            Play("bounce",.32f);
            tip.text=m.Swap?GameText.SwapFail:GameText.Single;
            return;
        }
        previous=board;board=s.after;
        Save();busy=true;
        StartCoroutine(Animate(s));
    }
    IEnumerator Tween(float seconds,Action<float> paint){
        for(float t=0;t<seconds;t+=Time.deltaTime){
            paint(t/seconds);yield return null;
        }
        paint(1);
    }
    IEnumerator Animate(Step s){
        int a=s.move.a,b=s.move.b;
        if(s.move.Swap){
            Play("swish");
            yield return Tween(.125f,t=>{
                pieces[a].anchoredPosition=Vector2.Lerp(Pos(a),Pos(b),t);
                pieces[b].anchoredPosition=Vector2.Lerp(Pos(b),Pos(a),t);
            });
            (pieces[a],pieces[b])=(pieces[b],pieces[a]);
        }
        Play("pop"+Math.Min(5,s.popped.Length));
        Vector2 focus=Vector2.zero;
        foreach(int i in s.popped){
            focus+=Pos(i);
            StartCoroutine(Scatter(Pos(i),6,.39f,63));
        }
        focus/=s.popped.Length;
        int gain=board.score-previous.score;
        var plus=Title("+"+gain,Mathf.Clamp(focus.x,116,604),-focus.y,205,53,"A5FF72");
        yield return Tween(.18f,t=>{
            foreach(int i in s.popped){
                pieces[i].localScale=Vector3.one*(1+.23f*Mathf.Sin(t*Mathf.PI)-t*t);
            }
        });
        yield return Tween(.265f,t=>{
            plus.rectTransform.anchoredPosition+=Vector2.up*Time.deltaTime*155;
            for(int i=0;i<pieces.Length;i++){
                var j=s.destinations[i];
                if(j>=0){
                    var from=Pos(i);var to=Pos(j);
                    pieces[i].anchoredPosition=new Vector2(Mathf.Lerp(from.x,to.x,t*t),Mathf.Lerp(from.y,to.y,Mathf.Min(1,t*t*1.35f)));
                }
            }
            foreach(int i in s.rescued){
                var start=Pos(i);
                pieces[i].anchoredPosition=Vector2.Lerp(start,new Vector2(start.x,-dock+41),t*t);
            }
        });
        Play("land",.41f);
        Destroy(plus.gameObject);
        if(s.rescued.Count>0){
            for(int k=0;k<s.rescued.Count;k++){
                int i=s.rescued[k];
                var p=pieces[i];p.SetAsLastSibling();
                var start=p.anchoredPosition;
                var goal=new Vector2(Berth(previous.saved.Length+k),-dock+15);
                Play("voice"+names[previous.cells[i]-'A']+(board.turns%2==0?"2":""),.66f);
                yield return Tween(.305f,t=>{
                    p.anchoredPosition=Vector2.Lerp(start,goal,t)+Vector2.up*(104*Mathf.Sin(t*Mathf.PI));
                    p.localScale=Vector3.one*(1+.16f*Mathf.Sin(t*Mathf.PI));
                    p.localRotation=Quaternion.Euler(0,0,12*Mathf.Sin(2*Mathf.PI*t));
                });
                StartCoroutine(Scatter(goal,11,.35f,73));
            }
            yield return new WaitForSeconds(.21f);
        }
        Draw();
        if(outcome==Outcome.Won)Play("win");
        else if(outcome==Outcome.Lost)Play("retry");
        else if(outcome==Outcome.Playing){
            if(board.rings>previous.rings)tip.text=GameText.Earned;
            else if(s.rescued.Count>0)tip.text=names[board.saved.Last()-'A']+GameText.Docked;
        }
    }
    static readonly string[] confetti={"FFE179","FA6983","61FBCC","FEFAE1","89DEFF"};
    IEnumerator Scatter(Vector2 origin,int count,float duration,float radius){
        var bits=new RectTransform[count];
        for(int i=0;i<count;i++)
            bits[i]=art.Box(layer,0,0,11,17,confetti[i%5],4).rectTransform;
        yield return Tween(duration,t=>{
            for(int i=0;i<count;i++){
                float angle=i*2.40f;
                var v=new Vector2(Mathf.Sin(angle),Mathf.Cos(angle));
                bits[i].anchoredPosition=origin+v*(radius*t*(1+i%3*.28f))+Vector2.down*(radius*.75f*t*t);
                bits[i].localRotation=Quaternion.Euler(0,0,i*43+t*285);
                bits[i].localScale=Vector3.one*(1-t*t);
            }
        });
        foreach(var bit in bits)Destroy(bit.gameObject);
    }
}
