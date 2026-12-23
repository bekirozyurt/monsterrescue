using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static HarborArt;
using static HarborBoard;

public sealed partial class Harbor : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Launch()=>new GameObject("Canavar Limanı").AddComponent<Harbor>();
    static readonly string[] names={"Pip","Miso","Sprout","Frost","Ember","Boo"};
    static readonly string[] sea={"Shore","Vale","Peak"};
    static string Island(int world)=>world==0?GameText.Coral:world==1?GameText.Flower:GameText.Star;
    readonly Dictionary<string,AudioClip> sounds=new Dictionary<string,AudioClip>();
    readonly List<(Rect area,Action click)> buttons=new List<(Rect,Action)>();
    HarborArt art;
    Canvas canvas;
    AudioSource audioOut;
    Rect safe;
    RectTransform root,layer;
    HarborBoard board,previous;
    Outcome outcome;
    Move? rescue;
    string[] levels;
    int maxLevel;
    bool muted,busy,ring;
    int World=>(board.level-1)/8;
    float h,scale,top,step,dock;
    RectTransform[] pieces;
    Text tip;
    string panel="";
    Move? hint;
    readonly List<RectTransform> dance=new List<RectTransform>();
    const string Key="harbor.state.2";
    int Targets=>board.saved.Length+board.cells.Count(Pet);

    void Start(){
        GameText.LoadPreference();
        Application.targetFrameRate=60;
        QualitySettings.vSyncCount=0;
        Screen.orientation=ScreenOrientation.Portrait;
        art=new HarborArt();
        canvas=new GameObject("Canvas",typeof(RectTransform)).AddComponent<Canvas>();
        canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        gameObject.AddComponent<AudioListener>();
        audioOut=gameObject.AddComponent<AudioSource>();
        foreach(var clip in Resources.LoadAll<AudioClip>("Sounds"))sounds[clip.name]=clip;
        muted=PlayerPrefs.GetInt("mute")==1;
        levels=Resources.Load<TextAsset>("HarborLevels").text.Split(new[]{'\n','\r'},StringSplitOptions.RemoveEmptyEntries);
        maxLevel=Mathf.Clamp(PlayerPrefs.GetInt("open",1),1,levels.Length);
        if(PlayerPrefs.HasKey(Key)){
            try{
                board=JsonUtility.FromJson<HarborBoard>(PlayerPrefs.GetString(Key));
                var start=Load(levels[board.level-1]);
                if(board.width!=start.width || board.cells.Length!=start.cells.Length || board.saved==null)board=null;
                if(board!=null && PlayerPrefs.HasKey("undo"))previous=JsonUtility.FromJson<HarborBoard>(PlayerPrefs.GetString("undo"));
            }catch(Exception){board=previous=null;}
        }
        if(board==null)Begin(maxLevel);
        else Draw();
    }

    void Play(string name,float amount=.68f){
        if(!muted && sounds.TryGetValue(name,out var clip))audioOut.PlayOneShot(clip,amount);
    }
    void Begin(int id){
        board=Load(levels[id-1]);previous=null;Save();Draw();
    }
    void Save(){
        PlayerPrefs.SetString(Key,JsonUtility.ToJson(board));
        if(previous!=null)PlayerPrefs.SetString("undo",JsonUtility.ToJson(previous));
        else PlayerPrefs.DeleteKey("undo");
        if(board.Won){
            maxLevel=Math.Max(maxLevel,Math.Min(levels.Length,board.level+1));
            PlayerPrefs.SetInt("open",maxLevel);
            var key="best"+board.level;
            PlayerPrefs.SetInt(key,Math.Max(board.score,PlayerPrefs.GetInt(key)));
        }
        PlayerPrefs.Save();
    }
    void Undo(){
        if(previous==null){tip.text=GameText.NoUndo;return;}
        board=previous;previous=null;Save();Draw();
    }

    void Plate(float x,float y,float w,float height,int r=30,string fill="103B68"){
        art.Box(layer,x,y+7,w,height,"06235BBF",r);
        art.Box(layer,x,y,w,height,"B1F7FF",r);
        art.Box(layer,x,y+1,w-7,height-7,fill,r-3);
    }
    Text Title(string label,float x,float y,float w,int size,string color="FFFFFF"){
        var text=art.Label(layer,label,x,y,w,size*1.45f,size,color);
        var outline=text.gameObject.AddComponent<Outline>();
        outline.effectColor=Col("082D60DC");outline.effectDistance=new Vector2(2,-3);
        return text;
    }
    void Button(float x,float y,float width,float height,string label,Action click,bool gold=false,int size=28,bool enabled=true){
        int r=Mathf.Min(30,(int)height/2);
        string rim=gold?"C2601B":"104282";
        string bright=gold?"FFEE8C":enabled?"8BEEFF":"86A5BE";
        string fill=gold?"FFBF29":enabled?"157BCB":"46678C";
        art.Box(layer,x,y+7,width,height,rim,r);
        art.Box(layer,x,y,width,height,bright,r);
        art.Box(layer,x,y+2,width-7,height-8,fill,r-3);
        art.Box(layer,x,y-height*.29f,width-25,6,"FFFFFF38",3);
        if(label!="")art.Label(layer,label,x,y+1,width-12,height-3,size,gold?"6E330D":"FFFFFF");
        if(enabled)buttons.Add((new Rect(x-width/2,y-height/2,width,height+7),click));
    }
    RawImage Friend(Transform parent,char pet,float x,float y,float size){
        var raw=art.Picture(parent,null,x,y,size,size);
        art.Monster(raw,pet-'A',size);
        return raw;
    }
    Vector2 Pos(int i)=>new Vector2(42+(i%board.width+.5f)*step,-top-(i/board.width+.5f)*step);
    float Berth(int n)=>360+(n-(Targets-1)*.5f)*Mathf.Min(102,570f/Targets);

    void Draw()=>DrawBoard(false);
    void DrawBoard(bool showRescue){
        StopAllCoroutines();
        preview=Array.Empty<int>();
        if(root)Destroy(root.gameObject);
        safe=Screen.safeArea;
        scale=Mathf.Min(safe.width/720,safe.height/1280);
        h=safe.height/scale;canvas.scaleFactor=scale;
        step=636f/board.width;
        top=264+(h-1280)*.48f;
        dock=top+step*board.Height+44;
        root=Node(canvas.transform,"Safe",safe.center.x/scale,(Screen.height-safe.center.y)/scale,720,h);
        layer=root;panel="";buttons.Clear();dance.Clear();busy=false;ring=false;hint=null;ResetInput();
        float bw=Mathf.Max(Screen.width/scale,Screen.height/scale*9/16);
        art.Picture(root,sea[World],360,h/2,bw,bw*16/9);
        float head=65+(h-1280)*.19f;
        Button(76,head,88,79,"",()=>Menu("levels"));
        Button(644,head,88,79,"",()=>Menu("pause"));
        for(int i=-1;i<=1;i+=2){
            art.Box(root,644+i*10,head+1,12,35,"FFFFFF",5);
            for(int j=-1;j<=1;j+=2)art.Box(root,76+i*11,head+1+j*11,17,17,"FFFFFF",4);
        }
        Title(GameText.Level+board.level,360,head-11,442,49);
        art.Box(root,360,head+34,247,39,"103B68EB",19);
        art.Label(root,Island(World),360,head+33,230,37,23,"E1FDFF");
        float hud=top-79;
        Plate(360,hud,676,107,30);
        for(int i=0;i<2;i++)art.Box(root,219+282*i,hud,3,66,"36618B",1);
        art.Label(root,GameText.Moves,121,hud-24,160,34,21,"AAE6FF");
        art.Label(root,board.turns.ToString(),121,hud+16,145,57,49,board.turns<3?"FF967E":"FFE66B");
        art.Label(root,GameText.Saved,360,hud-24,258,34,21,"AAE6FF");
        art.Picture(root,"Ring",300,hud+17,49,49);
        art.Label(root,board.saved.Length+" / "+Targets,391,hud+16,135,57,42,"FFFFFF");
        art.Label(root,GameText.Score,601,hud-24,165,34,21,"AAE6FF");
        art.Label(root,board.score.ToString(),601,hud+16,159,56,39,"97FF9D");

        float bh=board.Height*step;
        Plate(360,top+bh/2,672,bh+34,32,"0C3155EC");
        pieces=new RectTransform[board.cells.Length];
        for(int i=0;i<pieces.Length;i++){
            var pos=Pos(i);
            art.Box(root,pos.x,-pos.y,step-4,step-4,(i%board.width+i/board.width)%2==0?"1C4B70":"184365",16);
        }
        for(int i=0;i<pieces.Length;i++){
            char c=board.cells[i];
            if(c=='.')continue;
            var pos=Pos(i);
            var p=pieces[i]=Node(root,"Item "+c,pos.x,-pos.y,step,step);
            if(Pet(c)){
                art.Box(p,step/2,step*.84f,step*.65f,step*.14f,"03113280",9);
                Friend(p,c,step/2,step*.48f,step*1.14f);
            }else art.Picture(p,"Tile"+c,step/2,step/2,step-.8f,step-.8f);
        }
        art.Picture(root,"Jetty",360,dock,680,82);
        for(int j=0;j<Targets;j++){
            float x=Berth(j);
            art.Box(root,x,dock+8,72,23,"672E2880",12);
            if(j<board.saved.Length)Friend(root,board.saved[j],x,dock-15,89);
            else art.Picture(root,"Ring",x,dock-3,59,59);
        }

        float f=dock+43+(h-dock-43)*.48f;
        art.Box(root,360,f-39,670,52,"073662E8",23);
        tip=art.Label(root,Tip(),360,f-40,642,50,25,"FFFFFF");
        Button(124,f+36,201,76,GameText.Undo,Undo,false,29,previous!=null);
        Button(360,f+36,236,76,"",ToggleRing,board.rings>0,29);
        art.Picture(root,"Ring",291,f+36,57,57);
        art.Label(root,GameText.Ring+board.rings,394,f+37,148,60,29,board.rings>0?"673607":"FFFFFF");
        Button(596,f+36,201,76,GameText.Hint,Suggest);
        outcome=board.Evaluate(out rescue);
        if(outcome==Outcome.LastChance && showRescue)Suggest();
        else if(outcome!=Outcome.Playing)Menu("end");
        else if(board.level==1 && previous==null && board.score==0)hint=new Move(7);
    }
    string Tip(){
        if(board.level==1)return GameText.FirstTip;
        if(board.level==2)return GameText.Vertical;
        if(board.level==4)return GameText.SwapTip;
        if(board.level%3==0)return GameText.RingTip;
        return GameText.BonusTip;
    }
}
