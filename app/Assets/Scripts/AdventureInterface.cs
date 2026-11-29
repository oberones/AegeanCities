using System;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    Vector2 tradeScroll,worldScroll;
    void TradePanel(float x,float y,float w){
        if(sim.data.campaign&&B(new Rect(x,y,w,30),"Choose a trading partner")){page="world";return;}y+=36;
        var r=new Rect(x,y,w,267);tradeScroll=GUI.BeginScrollView(r,tradeScroll,new Rect(0,0,w-20,CitySimulation.Goods.Length*31));w-=22;
        for(int i=0;i<CitySimulation.Goods.Length;i++){
            var yy=i*31;T(new Rect(0,yy,w*.33f,27),CitySimulation.Goods[i],14,Ink);T(new Rect(w*.33f,yy,w*.18f,27),sim.data.goods[i]+" loads",12,Muted);
            bool sell=sim.CanTrade(i,false),buy=sim.CanTrade(i,true);GUI.enabled=buy;
            if(B(new Rect(w*.53f,yy,w*.21f,26),"Buy "+sim.BuyPrice(i))){sim.Trade(i,true);Say(sim.News);}GUI.enabled=sell;
            if(B(new Rect(w*.76f,yy,w*.23f,26),"Sell "+sim.Price(i))){sim.Trade(i,false);Say(sim.News);}GUI.enabled=true;
        }
        GUI.EndScrollView();y+=276;T(new Rect(x,y,w,38),sim.data.campaign?"Prices and traded goods follow this adventure’s market.":"Each order trades one load at the displayed price.",13,Muted,false,false,TextAnchor.MiddleLeft,true);y+=45;
        if(B(new Rect(x,y,w+20,30),"City ledger"))page="ledger";
    }
    void AdventurePanel(float x,float y,float w){
        var ep=sim.Episode;if(ep==null)return;
        T(new Rect(x,y,w*.60f,22),maps[sim.data.map].adventure.ToUpperInvariant(),11,Muted,false,true);
        if(!string.IsNullOrEmpty(ep.voice)&&B(new Rect(x+w*.67f,y-2,w*.33f,24),sim.EpisodeReady?"Hear victory account":"Hear episode account"))Narrate(ep.voice+(sim.EpisodeReady?"_v":"_i"));
        y+=25;
        T(new Rect(x,y,w,37),ep.title,25,Ink,true);y+=44;
        string sub=sim.data.won?"Adventure complete":ep.goals.Length==0?(maps[sim.data.map].kind==2?"Practice lesson":"Open play"):("Episode "+(sim.data.episode+1)+" of "+sim.Scenario.episodes.Length);
        T(new Rect(x,y,w,23),sub+"   ·   "+PlaceName,14,Muted);y+=34;
        for(int i=0;i<ep.goals.Length;i++){
            var g=ep.goals[i];int n=sim.Target(g),v=sim.Progress(g,i);
            T(new Rect(x,y,w*.60f,26),sim.Describe(g),15,Ink);T(new Rect(x+w*.58f,y,w*.19f,26),Mathf.Min(v,n)+" / "+n,14,Muted,false,true,TextAnchor.MiddleRight);
            if(g.type==14&&v<n&&B(new Rect(x+w*.79f,y,w*.21f,26),"Set aside"))sim.SetAside(i);
            Line(x,y+29,w,Rule);y+=33;
        }
        bool lesson=maps[sim.data.map].kind==2;
        if(lesson){
            string hint=LessonHint(maps[sim.data.map].adventure);
            T(new Rect(x,y,w,48),hint,15,Ink,false,false,TextAnchor.MiddleLeft,true);y+=54;
            if(ep.goals.Length==0&&B(new Rect(x,y,w*.54f,30),"Start the next lesson")){NextLesson();return;}
            if(ep.goals.Length==0)y+=37;
        }else if(ep.goals.Length==0){T(new Rect(x,y,w,35),"Develop the city at your own pace.",16,Ink);y+=40;}
        y+=10;
        if(sim.EpisodeReady&&B(new Rect(x,y,w,33),"Continue the adventure",true)){FinishEpisode();return;}
        if(sim.EpisodeReady)y+=39;
        if(sim.data.requestQty>0){
            if(B(new Rect(x,y,w,29),"Send requested "+sim.data.requestQty+" "+sim.RequestLabel)){sim.FulfillRequest();Say(sim.News);}y+=35;}
        if(ep.goals.Any(g=>g.type==4||g.type==5)||sim.data.monster>0){if(B(new Rect(x,y,w,29),"Petition a hero")){sim.Petition();Say(sim.News);}y+=35;}
        if(B(new Rect(x,y,w*.48f,30),"Other cities"))page="world";if(B(new Rect(x+w*.52f,y,w*.48f,30),"Return to city",true))page="";y+=37;
        T(new Rect(x,y,w,43),sim.News,13,Muted,false,false,TextAnchor.MiddleLeft,true);
    }
    void WorldPanel(float x,float y,float w){
        var towns=sim.Scenario?.neighbors;if(towns==null)return;
        T(new Rect(x,y,w,28),"Diplomacy & trade routes",19,Ink,true);y+=36;
        var r=new Rect(x,y,w,342);worldScroll=GUI.BeginScrollView(r,worldScroll,new Rect(0,0,w-22,Math.Max(0,towns.Length-1)*50));int row=0;
        for(int i=0;i<towns.Length;i++){
            var n=towns[i];if(!sim.IsPartner(i))continue;float yy=row++*50;
            string sells=string.Join(", ",n.sells.Select(CitySimulation.Good).Where(g=>g>=0).Select(g=>CitySimulation.Goods[g]));
            T(new Rect(0,yy,w*.44f,23),n.name+"   ·   "+sim.Favor(i)+" favor",17,Ink,true);T(new Rect(0,yy+22,w*.45f,20),sells.Length>0?"Exports "+sells:"No goods for export",12,Muted);
            if(B(new Rect(w*.46f,yy+5,w*.17f,28),"Gifts & aid")){
                diplomaticCity=i;giftSize=0;giftScroll=Vector2.zero;page="diplomacy";
            }
            if(B(new Rect(w*.64f,yy+5,w*.15f,28),sim.data.treaties.Contains(i)?"Route open":"Open trade")){sim.Treaty(i);Say(sim.News);}
            if(B(new Rect(w*.80f,yy+5,w*.16f,28),sim.data.subjects.Contains(i)?"Subject":"Expedition")){sim.Expedition(i);Say(sim.News);}
            Line(0,yy+46,w-23,Rule);
        }GUI.EndScrollView();y+=352;
        T(new Rect(x,y,w,38),sim.News,13,Muted,false,false,TextAnchor.MiddleLeft,true);y+=45;
        if(B(new Rect(x,y,w*.48f,30),"Trade ledger"))page="trade";if(B(new Rect(x+w*.52f,y,w*.48f,30),"Muster defenders")){sim.Muster();Say(sim.News);}
    }
}
