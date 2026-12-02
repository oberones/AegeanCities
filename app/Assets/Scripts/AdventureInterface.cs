using System;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    Vector2 tradeScroll;
    readonly System.Collections.Generic.Dictionary<CampaignOffer,int> displayedQuotes = new System.Collections.Generic.Dictionary<CampaignOffer,int>();
    void TradePanel(float x,float y,float w){
        if(sim.Adventure!=null){CampaignMarket(x,y,w);return;}
        var r=new Rect(x,y,w,267);tradeScroll=GUI.BeginScrollView(r,tradeScroll,new Rect(0,0,w-20,CitySimulation.Goods.Length*31));w-=22;
        for(int i=0;i<CitySimulation.Goods.Length;i++){
            var yy=i*31;T(new Rect(0,yy,w*.33f,27),CitySimulation.Goods[i],14,Ink);T(new Rect(w*.33f,yy,w*.18f,27),sim.data.goods[i]+" loads",12,Muted);
            bool sell=sim.CanTrade(i,false),buy=sim.CanTrade(i,true);GUI.enabled=buy;
            if(B(new Rect(w*.53f,yy,w*.21f,26),"Buy "+sim.BuyPrice(i))){sim.Trade(i,true);Say(sim.News);}GUI.enabled=sell;
            if(B(new Rect(w*.76f,yy,w*.23f,26),"Sell "+sim.Price(i))){sim.Trade(i,false);Say(sim.News);}GUI.enabled=true;
        }
        GUI.EndScrollView();y+=276;T(new Rect(x,y,w,38),"Each order trades one load at the displayed price.",13,Muted,false,false,TextAnchor.MiddleLeft,true);y+=45;
        if(B(new Rect(x,y,w+20,30),"City ledger"))page="ledger";
    }
    void AdventurePanel(float x,float y,float w){
        if(sim.Adventure!=null){CampaignObjectives(x,y,w);return;}
        if(sim.Start.mode=="tutorial"){TutorialGuide(x,y,w);return;}
        T(new Rect(x,y,w,35),"Develop the city at your own pace.",16,Ink);
    }
    void WorldPanel(float x,float y,float w) {
        TradePanel(x,y,w);
    }
    void CampaignMarket(float x,float y,float w) {
        T(new Rect(x,y,w,30),sim.Adventure.settlement+" · Trade routes",21,Ink,true);y+=36;
        foreach(var p in sim.Adventure.partners.Where(sim.Visible)){
            string route=sim.RouteState(p);
            T(new Rect(x,y,w*.65f,28),p.name+" · "+route,17,Ink,true);
            if(route=="Unopened" && B(new Rect(x+w*.69f,y,w*.31f,26),"Open trade"))sim.OpenRoute(p.id);
            if(route=="Open" && B(new Rect(x+w*.69f,y,w*.31f,26),"Gifts & aid")){
                diplomaticCity=Array.IndexOf(sim.Adventure.partners,p);giftSize=0;giftScroll=Vector2.zero;page="diplomacy";return;
            }
            y+=30;
            T(new Rect(x,y,w,22),p.role+" · "+p.transport,13,Muted);y+=26;
            foreach(var o in p.offers){
                int price=sim.Quote(p.id,o.Good,o.buy);
                string label=(o.buy?"Buy ":"Sell ")+o.good;
                T(new Rect(x,y,w*.64f,25),label+(price>0?" · "+price+" dr / load":" · unavailable"),15,Ink);
                if(Event.current.type==EventType.Repaint)displayedQuotes[o]=price;
                if(price>0 && route=="Open" && B(new Rect(x+w*.67f,y,w*.33f,24),label) &&
                    displayedQuotes.TryGetValue(o,out int shown))sim.OrderTrade(p.id,o.Good,o.buy,shown);
                y+=29;
            }
            Line(x,y,w,Rule);y+=8;
        }
        if(sim.Adventure.id=="coastal-watch" && sim.data.episode>0){
            T(new Rect(x,y,w,35),"Methone reserves its wheat after the poor harvest.",14,Muted);y+=37;
        }
        T(new Rect(x,y,w,46),sim.News,14,Ink,false,false,TextAnchor.UpperLeft,true);y+=51;
        if(B(new Rect(x,y,w,28),"Adventure objectives"))page="adventure";
    }

    void CampaignObjectives(float x,float y,float w) {
        var a=sim.Adventure;
        var ep=sim.Chapter;
        var progress=sim.ProgressRecord;
        T(new Rect(x,y,w,23),a.settlement+"   ·   "+a.title+"   ·   "+(sim.data.episode+1)+" / "+a.episodes.Length,14,Muted);y+=29;
        T(new Rect(x,y,w,34),sim.data.won?"Adventure complete":ep.title,24,Ink,true);y+=41;
        if(sim.data.won){
            var end=progress.ending;
            T(new Rect(x,y,w,50),a.ending,16,Ink,false,false,TextAnchor.UpperLeft,true);y+=57;
            T(new Rect(x,y,w,26),"Recorded at victory",18,Ink,true);y+=30;
            string figures=a.id=="broken-route"?end.armor+" armor delivered":
                end.housed+" residents housed · provisions "+end.bargain+" · "+end.defense+" · "+(end.relief?"Arcadian relief arrived":"local defense");
            T(new Rect(x,y,w,50),figures+" · "+end.food+" food retained",16,Ink,false,false,TextAnchor.UpperLeft,true);y+=58;
            if(B(new Rect(x,y,w,34),"Continue governing",true))page="";
            return;
        }
        string briefing = ep.briefing.Replace("{bronzePrice}", sim.Quote("alashiya",6,true).ToString());
        if(sim.CoastalBattle)briefing="The Sea Peoples have landed. Sea trade is suspended. Order your companies to defend the harbor.";
        if(progress.raid=="repelled")briefing="The harbor held. Methone’s ships can carry fleece again. Restore the listed food and housing before reporting victory.";
        T(new Rect(x,y,w,62),briefing,16,Ink,false,false,TextAnchor.UpperLeft,true);y+=66;
        foreach(var g in ep.goals){
            T(new Rect(x,y,w*.57f,24),g.label,15,Ink);
            T(new Rect(x+w*.56f,y,w*.44f,24),sim.GoalAmount(g)+" / "+g.target+" "+g.unit,14,Muted,false,false,TextAnchor.MiddleRight);
            Line(x,y+25,w,Rule);y+=29;
        }
        T(new Rect(x,y,w,38),ep.completion,14,Muted,false,false,TextAnchor.UpperLeft,true);y+=39;
        if(!string.IsNullOrEmpty(ep.loss) && progress.raid!="repelled"){
            T(new Rect(x,y,w,38),ep.loss,14,Ink,false,false,TextAnchor.UpperLeft,true);y+=40;
        }
        CampaignActions(x,ref y,w);
        if(sim.EpisodeReady && !sim.BargainDue && B(new Rect(x,y,w,30),sim.data.episode==2?"Complete adventure":"Continue the adventure",true))FinishEpisode();
        if(sim.EpisodeReady && !sim.BargainDue)y+=35;
        if(B(new Rect(x,y,w*.48f,29),"Other cities"))page="world";
        if(B(new Rect(x+w*.52f,y,w*.48f,29),"Return to city"))page="";
        y+=33;
        T(new Rect(x,y,w,40),sim.News,13,Muted,false,false,TextAnchor.UpperLeft,true);
    }
    void CampaignActions(float x,ref float y,float w) {
        if(sim.BargainDue){
            T(new Rect(x,y,w,23),sim.ProgressRecord.waiting+" people waiting · Send four food for an Arcadian company, or keep the food and defend locally.",13,Ink);y+=26;
            GUI.enabled=sim.CampaignReady;
            if(B(new Rect(x,y,w*.48f,28),"Send four food for relief"))sim.AdvanceCampaign("sent");
            if(B(new Rect(x+w*.52f,y,w*.48f,28),"Keep food and defend locally"))sim.AdvanceCampaign("kept");
            GUI.enabled=true;y+=33;
        }
        if(sim.Adventure.id=="coastal-watch" && sim.data.episode==2){
            var p=sim.ProgressRecord;
            string stage=p.raid=="preparing"?System.Math.Max(0,p.deadline-sim.CityMonths).ToString("0.00")+" city months to landing":
                p.raid=="fighting"?"Harbor integrity "+p.integrity+" / "+sim.Adventure.integrity:"Raid repelled · sea trade restored";
            T(new Rect(x,y,w*.72f,26),"Provisions "+p.bargain+" · "+stage,14,Ink);
            if(B(new Rect(x+w*.73f,y,w*.27f,26),"Locate harbor")){view.center=sim.Adventure.layout.target;page="";}
            y+=32;
            if(p.raid=="preparing" || p.raid=="fighting"){
                if(B(new Rect(x,y,w*.48f,28),"Muster levy"))sim.Muster();
                GUI.enabled=sim.data.companies.Count>0;
                if(B(new Rect(x+w*.52f,y,w*.48f,28),"Rally at harbor"))sim.Order(-1,sim.Start.layout.target);
                GUI.enabled=true;y+=32;
            }
        }
        if(sim.Adventure.id=="broken-route" && sim.data.episode==2){
            if(B(new Rect(x,y,w,28),"Dispatch four armor to the allied harbor"))sim.DispatchArmor();
            y+=32;
        }
    }
}
