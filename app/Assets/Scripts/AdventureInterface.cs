using System;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    string readNote, noteReturn;
    void OpenHistoricalNote(string id) {
        if (sim.Start.episode==null || id!=sim.Start.episode.id && !sim.data.run.outcomes.Any(o=>o.episodeId==id)) return;
        readNote=id; noteReturn=page; page="history";
    }
    void HistoryPanel(float x,float y,float w) {
        var episode=CampaignCatalogue.Current.Episode(readNote);
        var note=episode.note;
        T(new Rect(x,y,w,34),episode.title,22,Ink,true); y+=38;
        void Passage(string label,string body,float h) {
            T(new Rect(x,y,w,22),label,15,TealInk,true); y+=23;
            T(new Rect(x,y,w,h),body,15,Ink,false,false,TextAnchor.UpperLeft,true); y+=h+6;
        }
        Passage("What survives",note.setting,55);
        Passage("What the evidence can tell us",note.limit,55);
        Passage("In this story",note.inventions,55);
        Passage("Sources",string.Join("\n",note.citations),75);
        if (B(new Rect(x,y,w,31),"Return to "+(noteReturn=="adventure"?"episode":"city"))) ClosePanel();
    }

    string storySelection, storyDestination;
    string feastHintOrder;
    void DispatchPanel(float x,float y,float w) {
        var active=sim.data.run.active;
        var episode=sim.Start.episode;
        var options=new System.Collections.Generic.List<(string id,string label,string[] targets)>();
        void Offer(string id,string label,params string[] targets) => options.Add((id,label,targets));
        switch (episode.id) {
            case "empty-berth":
                Offer("pledge","Promise Poseidon the first oil jar"); Offer("oil","Offer an oil jar"); Offer("sell-oil","Sell the oil jar");
                Offer("haul-grain","Haul the millers’ grain","beach","quay"); Offer("haul-tools","Haul the smiths’ tools","beach","quay");
                Offer("sail","Launch the relief ship · "+sim.EpisodeBalance.shipmentCost+" dr","beach","quay"); break;
            case "two-sails":
                Offer("repair","Repair the beacon · 45 dr"); Offer("watch","Staff the watch · "+sim.EpisodeBalance.watchCrew+" workers");
                Offer("rescue","Land a civilian crew","crew-one","crew-two"); Offer("cove-food","Send rations for both crews"); Offer("one-ration","Send one crew’s ration"); break;
            case "last-cart":
                Offer("scout","Scout the service lane · 20 dr");
                Offer("keepers","Send the seed keepers","staging","exit"); Offer("millers","Send the millers","staging","exit");
                Offer("cart-seed","Dispatch the last cart · seed jars","staging","exit");
                Offer("cart-millstones","Dispatch the last cart · millstones","staging","exit"); break;
            case "lion-road":
                Offer("ridge","Staff the ridge · 2 workers and 1 wheat"); Offer("lure","Lure the lion · 2 goats");
                Offer("keepers","Send the seed keepers","camp"); Offer("millers","Send the millers","camp");
                Offer("inheritance","Send the inheritance cart","camp"); Offer("meal","Send the next meal","camp"); break;
            case "place-at-table":
                Offer("settle","Assign the two families to homes","field","upper"); Offer("carriers","Staff the upper road · "+sim.EpisodeBalance.upperCarriers+" workers");
                Offer("provision","Haul grain from the surviving approach","field","upper");
                Offer("exchange-seed","Trade for seed · 25 dr"); Offer("hire-mill","Barter for milling time · 20 dr");
                Offer("sow","Sow the next crop"); Offer("mill","Grind the arrival ration"); Offer("oven","Deliver flour to the communal oven");
                Offer("winter-meal","Carry a household winter ration","keepers","millers"); break;
        }
        string status=episode.id=="two-sails" ? $"Watch {active.integrity}/120 · landed {active.receipts.Count(r=>r.recipient=="cove" && r.cargo=="")} · fed {active.fedCrews.Count}/2 · tide at 720" :
            episode.id=="last-cart" ? $"{Math.Max(0,sim.EpisodeBalance.escapeDeadline-active.elapsed)} steps to evacuate · "+(active.lamps?"Lane lit":active.scouted?"Lane marked":"Send keepers or scout the lane") :
            episode.id=="empty-berth" ? "Inner channel · "+active.vow+"   |   Wind turns in "+Math.Max(0,1050-active.elapsed)+" city steps" :
            episode.id=="lion-road" ? (active.ridge?"Ridge relay staffed.":"Spring road · "+active.creature) :
            "Step "+active.elapsed+"/2400 · "+(string.IsNullOrEmpty(active.neighborhood)?"choose a neighborhood":active.neighborhood+" settled")+" · "+(active.sown?"field sown":"awaiting seed")+" · "+(active.ground?"ration milled":"awaiting flour");
        T(new Rect(x,y,w,24),status,14,Ink,true); y+=26;
        T(new Rect(x,y,w,35),sim.News,13,Muted,false,false,TextAnchor.UpperLeft,true); y+=38;
        if (episode.id=="empty-berth") {
            T(new Rect(x,y,w,39),"Poseidon asks for the first jar of oil for safe passage past the kētos. Selling the promised jar brings a surge. Offer a replacement or use the longer outer beach.",13,Ink,false,false,TextAnchor.UpperLeft,true);
            y+=40;
        }
        if (episode.id=="place-at-table") {
            string hint=string.IsNullOrEmpty(active.neighborhood)
                ? "Connect two homes, a granary, wheat field and oven west of column 29 near the fields, or east from column 29 on the upper road. Locate a place shows suggested lots."
                : "Send one ration to each household before step "+sim.EpisodeBalance.winterInterval+" and another in the following period. Staff the granary to release its grain.";
            T(new Rect(x,y,w,39),hint,13,Ink,false,false,TextAnchor.UpperLeft,true); y+=42;
        }
        if (!string.IsNullOrEmpty(storySelection) && options.Any(o=>o.id==storySelection)) {
            var choice=options.First(o=>o.id==storySelection);
            T(new Rect(x,y,w,28),choice.label,17,Ink,true); y+=32;
            foreach (var target in choice.targets) {
                var place=episode.layout.places.FirstOrDefault(p=>p.id==target);
                if (B(new Rect(x,y,w,27),place?.name ?? target,false,storyDestination==target)) storyDestination=target;
                y+=31;
            }
            if (B(new Rect(x,y,w,32),"Confirm order",true)) {
                if (sim.StoryAction(choice.id,storyDestination)) { storySelection=storyDestination=""; page=""; }
            }
            if (B(new Rect(x,y+38,w,28),"Choose another order")) storySelection="";
            return;
        }
        float width=(w-9)*.5f;
        for (int i=0;i<options.Count;i++) {
            var option=options[i];
            if (B(new Rect(x+(i%2)*(width+9),y+34*(i/2),width,29),option.label)) {
                storySelection=option.id;storyDestination=option.targets.FirstOrDefault() ?? "";
            }
        }
        y+=34*((options.Count+1)/2)+5;
        var pending=active.orders.Where(o=>o.phase!="delivered").Select(o=>o.actor+" · "+o.phase+" → "+o.destination);
        T(new Rect(x,y,w,48),string.Join("   ",pending),13,Ink,false,false,TextAnchor.UpperLeft,true);
    }

    void EpisodePanel(float x,float y,float w) {
        var run=sim.data.run;
        var episode=sim.Start.episode;
        if (B(new Rect(x+w-137,y,137,25),"Historical note")) { OpenHistoricalNote(episode.id); return; }
        T(new Rect(x,y,w-145,32),episode.title,24,Ink,true); y+=34;
        T(new Rect(x,y,w,24),episode.period,15,Muted); y+=29;
        if (run.lifecycle=="result" || run.lifecycle=="ending") {
            T(new Rect(x,y,w,105),run.outcomes.Last().narrative,17,Ink,false,false,TextAnchor.UpperLeft,true);
            if (run.lifecycle=="result") {
                var next=CampaignCatalogue.Current.Episode(run.nextEpisode);
                if (B(new Rect(x,y+122,w,35),"Continue to "+next.period.Split('·')[0].Trim(),true)) ResumeEpisode();
            }
            if (run.lifecycle=="ending") {
                float row=y+120;
                foreach (var outcome in run.outcomes) {
                    var prior=CampaignCatalogue.Current.Episode(outcome.episodeId);
                    if (B(new Rect(x,row,w,26),prior.title+" · note")) OpenHistoricalNote(prior.id);
                    row+=29;
                }
                if (B(new Rect(x,row+2,w,28),"Return to lower Tiryns")) page="";
            }
            return;
        }
        if (run.lifecycle=="failed") {
            T(new Rect(x,y,w,100),run.active.failure,17,Ink,false,false,TextAnchor.UpperLeft,true);
            if (B(new Rect(x,y+105,w,34),"Retry episode",true)) ResumeEpisode();
            return;
        }
        T(new Rect(x,y,w,68),episode.briefing,16,Ink,false,false,TextAnchor.UpperLeft,true); y+=72;
        if (episode.id!="five-cups" && B(new Rect(x+w-140,y-98,140,24),"Locate a place")) { page="places"; return; }
        if (episode.id!="five-cups") { DispatchPanel(x,y,w); return; }
        DrawFeastOrders(x,y,w);
    }

    void DrawFeastOrders(float x,float y,float w) {
        var goal=sim.FeastOrder;
        if (goal==null) return;
        var state=sim.data.run.active;
        foreach (var order in sim.Start.episode.objectives) {
            bool current=order.id==goal.id;
            string line=order.good+"   "+sim.FeastReceived(order)+" / "+order.quantity+" at table    ·    "+order.payment+" dr";
            T(new Rect(x,y,w,22),line,15,current?TealInk:Muted,current); y+=23;
        }
        string housing=state.feastHousingTier==0 ? sim.FeastHouseholds(1)+" / 3 shacks to unlock sheep farming"
            : state.feastHousingTier==1 ? sim.FeastHouseholds(2)+" / 3 hovels to unlock bronze working" : "Bronze working unlocked";
        if (state.feastHousingTier==1 && sim.HasPalaceCompound)
            housing=Math.Min(3,sim.FeastHouseholds(2))+" / 3 hovels   ·   "+sim.Population+" / "+CitySimulation.FeastBronzePopulation+" residents for bronze";
        T(new Rect(x+116,y,w-116,26),housing,15,TealInk,true);
        bool hintOpen=feastHintOrder==goal.id;
        if (B(new Rect(x,y,104,26),hintOpen?"Hide hint":"Hint")) feastHintOrder=hintOpen?null:goal.id;
        y+=30;
        if (feastHintOrder==goal.id) {
            var hint=sim.Start.episode.objectives[Math.Min(state.feastHousingTier,Array.IndexOf(sim.Start.episode.objectives,goal))];
            string guidance=sim.HasPalaceCompound && goal.good=="Bronze cups" && state.feastHousingTier==1
                ? "Extend the village road and build homes. Families move in by cart. Supply their homes with wheat, water and mutton to make room for more residents."
                : hint.remedy;
            T(new Rect(x,y,w,42),guidance,15,Ink,false,false,TextAnchor.UpperLeft,true);
            y+=43;
        }
        if (goal.good=="Wheat") {
            T(new Rect(x,y,w,37),"Hera asks for 5 wheat for the households before the first palace cart leaves. The palace buys "+goal.quantity+" wheat for "+goal.payment+" dr.",14,Ink,false,false,TextAnchor.UpperLeft,true); y+=39;
            if (state.vow=="offered") {
                if (B(new Rect(x,y,w*.5f-4,26),"Accept Hera’s vow")) sim.OfferFeastVow(true);
                if (B(new Rect(x+w*.5f+4,y,w*.5f-4,26),"Decline Hera’s vow")) sim.OfferFeastVow(false);
            } else if (state.vow=="promised" && !state.feastReserved) {
                if (B(new Rect(x,y,w,26),"Reserve 5 wheat for the households")) sim.ReserveFeastWheat();
            } else T(new Rect(x,y,w,26),state.feastReserved?"Five household shares reserved":"Hera’s vow · "+state.vow,14,TealInk,true);
            y+=30;
        }
        T(new Rect(x,y,w,27),"At the feast granary · "+sim.FeastAvailable(goal.good)+" "+goal.good.ToLowerInvariant(),16,Ink,true); y+=29;
        if (sim.FeastCartMoving) T(new Rect(x,y,w,27),"Palace cart · "+state.orders.Last().phase,15,TealInk,true);
        else if (B(new Rect(x,y,w,27),"Send "+goal.good.ToLowerInvariant()+" to the feast",true)) sim.SendFeastCart();
        y+=31;
        T(new Rect(x,y,w,35),sim.News,13,Muted,false,false,TextAnchor.UpperLeft,true); y+=36;
        if (B(new Rect(x,y,w,28),"Return to city")) page="";
    }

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
        if(sim.Start.episode!=null){EpisodePanel(x,y,w);return;}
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
