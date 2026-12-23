using System;
using UnityEngine;
using static HarborArt;

public sealed partial class Harbor
{
    void LanguageRow(float y){
        art.Label(layer,GameText.Language,175,y,155,62,27,"E2F6FF");
        Button(346,y,164,72,"Türkçe",()=>ChangeLanguage(false),!GameText.English,28);
        Button(530,y,164,72,"English",()=>ChangeLanguage(true),GameText.English,28);
    }

    void ChangeLanguage(bool english){
        if(GameText.English==english)return;
        bool paused=panel=="pause";
        GameText.Select(english);
        Draw();
        if(paused)Menu("pause");
    }

    void Menu(string id){
        ClearHint();Cancel();buttons.Clear();dance.Clear();
        if(layer!=root)Destroy(layer.gameObject);
        panel=id;
        float y=h/2;
        layer=Node(root,id,360,y,720,h);
        art.Box(layer,360,y,Screen.width/scale+400,Screen.height/scale+400,"04183CCE",0);
        if(id=="levels"){
            Plate(360,y,662,1040);
            Title(GameText.LevelHeading,360,y-452,545,43,"FFDC63");
            for(int w=0;w<3;w++){
                float line=y-370+w*261;
                art.Label(layer,Island(w),360,line,517,47,30,"ABEFFF");
                for(int j=0;j<8;j++){
                    int level=8*w+j+1;
                    float x=144+(j%4)*144,cy=line+72+j/4*91;
                    bool open=level<=maxLevel;
                    Button(x,cy,120,70,level.ToString(),()=>Begin(level),level==board.level,31,open);
                    if(PlayerPrefs.HasKey("best"+level))art.Picture(layer,"Star",x+44,cy-19,41,41);
                }
            }
            Button(360,y+439,326,80,GameText.Back,Draw);
        }else if(id=="pause"){
            Plate(360,y,632,950);
            Title(GameText.Settings,360,y-408,590,44,"FFE66E");
            LanguageRow(y-313);
            art.Label(layer,GameText.Help,360,y-161,560,175,26,"E2F6FF");
            Button(360,y+2,498,81,GameText.Resume,Draw,true,34);
            Button(360,y+111,498,81,GameText.Restart,()=>Begin(board.level));
            Button(360,y+220,498,81,muted?GameText.Unmute:GameText.Mute,()=>{
                muted=!muted;PlayerPrefs.SetInt("mute",muted?1:0);PlayerPrefs.Save();
                if(muted)audioOut.Stop();else Play("pick");
                Menu("pause");
            });
            Button(360,y+329,498,81,GameText.Levels,()=>Menu("levels"));
        }else{
            Plate(360,y,640,761);
            Plate(360,y+456,640,110);
            LanguageRow(y+456);
            if(board.Won){
                bool last=board.level==levels.Length;
                Title(last?GameText.Final:GameText.AllSaved,360,y-281,586,48,"FFE46C");
                art.Label(layer,string.Format(GameText.Summary,board.level,Targets),360,y-198,573,63,29,"FFFFFF");
                for(int k=0;k<8;k++){
                    float x=102+k*74;
                    var spark=art.Picture(layer,k%3==0?"Star":"Glimmer",x,y-111+20*Mathf.Cos(k*2),36,36);
                    spark.color=new Color(1,1,1,.86f);
                }
                art.Picture(layer,"Jetty",360,y+23,581,71);
                for(int i=0;i<Targets;i++){
                    float size=Mathf.Min(157,574/Targets);
                    float x=360+(i-(Targets-1)*.5f)*size;
                    dance.Add(Friend(layer,board.saved[i],x,y-31,size*1.07f).rectTransform);
                }
                Title(board.score+GameText.Points,360,y+121,526,45,"95FFA6");
                art.Label(layer,GameText.Best+PlayerPrefs.GetInt("best"+board.level),360,y+170,502,42,23,"BCDEFF");
                Button(360,y+265,483,96,last?GameText.Levels:GameText.Next,()=>{
                    if(last)Menu("levels");else Begin(board.level+1);
                },true,34);
                StartCoroutine(Scatter(new Vector2(180,-y+190),45,1.75f,344));
                StartCoroutine(Scatter(new Vector2(540,-y+180),45,1.85f,344));
            }else if(outcome==HarborBoard.Outcome.LastChance){
                bool ringMove=rescue.Value.Ring;
                Title(GameText.LastChance,360,y-275,575,46,"FFDB65");
                art.Picture(layer,"Ring",360,y-156,135,135);
                art.Label(layer,ringMove?GameText.LastRing:GameText.LastSwap,360,y-16,560,105,30,"E2FBFF");
                Button(360,y+105,471,86,ringMove?GameText.SelectRing:GameText.ShowSwap,()=>DrawBoard(true),true);
                Button(234,y+235,227,81,GameText.Undo,Undo,false,27,previous!=null);
                Button(486,y+235,227,81,GameText.Retry,()=>Begin(board.level));
            }else{
                Title(GameText.Lost,360,y-273,575,50,"FFDB65");
                art.Picture(layer,"Ring",360,y-154,135,135);
                art.Label(layer,board.turns<=0?GameText.Out:GameText.Blocked,360,y-41,560,52,33,"FFFFFF");
                art.Label(layer,board.saved.Length+" / "+Targets+GameText.Safe,360,y+14,537,48,27,"E2FBFF");
                Button(360,y+112,471,86,GameText.Retry,()=>Begin(board.level),true);
                Button(234,y+228,227,81,GameText.Undo,Undo,false,27,previous!=null);
                Button(486,y+228,227,81,GameText.Levels,()=>Menu("levels"));
            }
        }
    }
}
