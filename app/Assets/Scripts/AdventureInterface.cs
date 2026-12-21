using System;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    string regionSelection;
    Vector2 historyScroll;
    void HistoryPanel(float x,float y,float w) {
        var run=sim.data.run;
        var catalogue=CampaignCatalogue.Current;
        var area=new Rect(x,y,w,375);
        historyScroll=GUI.BeginScrollView(area,historyScroll,new Rect(0,0,w-20,Math.Max(375,run.outcomes.Count*108)));
        int index=0;
        foreach (var outcome in run.outcomes) {
            var chapter=catalogue.Episode(outcome.episodeId);
            float row=index++*108;
            T(new Rect(0,row,w-23,27),catalogue.Campaign(chapter.campaignId).ruler+"   ·   "+chapter.title,18,TealInk,true);
            string text=chapter.closing;
            var decision=chapter.objectives.FirstOrDefault(g=>g.condition=="choice");
            if (decision!=null) text+="  Council decree · "+(decision.decision==outcome.choice ? decision.label : decision.alternateLabel);
            T(new Rect(0,row+29,w-23,72),text,15,Ink,false,false,TextAnchor.UpperLeft,true);
        }
        if (index==0) T(new Rect(0,0,w-25,40),"Your first account will be written when Thebes unites the three cities.",16,Ink);
        GUI.EndScrollView();
        if (B(new Rect(x,y+387,w,32),"Return to campaign")) ClosePanel();
    }

    void EpisodePanel(float x,float y,float w) {
        var run=sim.data.run;
        var episode=sim.Start.episode;
        var state=run.active;
        if (B(new Rect(x+w-147,y,147,29),"Chronicle")) { historyScroll=Vector2.zero; page="history"; return; }
        T(new Rect(x,y,w-154,32),episode.title,24,Ink,true);
        T(new Rect(x,y+34,w,22),episode.period+"   ·   "+CampaignCatalogue.Current.Campaign(episode.campaignId).ruler,15,TealInk,false,true);
        y+=65;
        if (run.lifecycle=="failed") {
            T(new Rect(x,y,w,78),state.failure,17,Ink,false,false,TextAnchor.UpperLeft,true);
            if (B(new Rect(x,y+87,w,36),"Retry landing",true)) { ResumeEpisode(); return; }
            if (B(new Rect(x,y+134,w,36),"Retreat to prepare again")) {
                if (InstallCheckpoint(CampaignCatalogue.Current.Retreat(sim.data))) page="adventure";
            }
            T(new Rect(x,y+185,w,60),"Retreat restores your city before departure. You keep earlier victories and lose progress on this landing.",15,Muted,false,false,TextAnchor.UpperLeft,true);
            return;
        }
        if (run.lifecycle=="result" || run.lifecycle=="ending") {
            T(new Rect(x,y,w,94),episode.closing,17,Ink,false,false,TextAnchor.UpperLeft,true);
            if (run.lifecycle=="result") {
                var next=CampaignCatalogue.Current.Episode(run.nextEpisode);
                if (B(new Rect(x,y+106,w,36),"Continue to "+next.period.Split('·')[0].Trim(),true)) ResumeEpisode();
            } else {
                T(new Rect(x,y+105,w,36),"Victory   ·   The fall of Troy",23,TealInk,true);
                string seals=run.outcomes.Any(o=>o.choice=="autonomy") ? "Eretria joined by treaty." : "Sparta took the Eretrian garrison.";
                string ships=run.outcomes.Any(o=>o.choice=="harbor") ? "Trade bought Athens its freedom." : "Theban guards broke the blockade.";
                T(new Rect(x,y+154,w,49),ships+"  "+seals,16,Ink,false,false,TextAnchor.UpperLeft,true);
                if (B(new Rect(x,y+220,w,32),"Return to the beachhead")) page="";
            }
            return;
        }
        T(new Rect(x,y,w,62),episode.briefing,16,Ink,false,false,TextAnchor.UpperLeft,true);
        var goal=sim.CurrentGoal;
        if (goal==null) {
            if (B(new Rect(x,y+90,w,36),"Save episode result",true)) CommitEpisodeResult();
            return;
        }
        string progress="ORDER "+(state.fulfilled.Count+1)+" OF "+episode.objectives.Length;
        if (episode.landing) progress+="     •     Fleet leaves in "+((sim.LandingLimit-state.elapsed+29)/30)+" s";
        T(new Rect(x,y+63,w,24),progress,13,TealInk,false,true);
        DrawOrder(x,y+93,w,goal);
        if (sim.data.run!=run || page!="adventure") return;
        if (state.fulfilled.Count>0)
            T(new Rect(x,y+275,w,40),episode.objectives[state.fulfilled.Count-1].result,14,Muted,false,false,TextAnchor.UpperLeft,true);
        float width=(w-16)/3;
        if (B(new Rect(x,y+332,width,34),"Aegean map",true)) { regionSelection=""; page="world"; }
        if (B(new Rect(x+width+8,y+332,width,34),"Find a place")) page="places";
        if (B(new Rect(x+2*width+16,y+332,width,34),"Return to city")) page="";
    }

    void IssueOrder(EpisodeObjective goal,bool alternative=false) {
        if (!sim.Dispatch(goal.id,alternative)) return;
        if (sim.CurrentGoal==null) CommitEpisodeResult();
        else page="";
    }

    void DrawOrder(float x,float y,float w,EpisodeObjective goal) {
        var state=sim.data.run.active;
        T(new Rect(x,y,w,32),goal.condition=="choice" ? "Council decision" : sim.OrderLabel(goal),20,Ink,true);
        T(new Rect(x,y+35,w,45),sim.OrderHint(goal),15,Ink,false,false,TextAnchor.UpperLeft,true);
        if (state.remaining>0) {
            T(new Rect(x,y+81,w,29),"En route to "+goal.target+"   ·   "+((state.remaining+29)/30)+" s remaining",16,TealInk,false,true);
            Fill(new Rect(x,y+115,w,6),Rule);
            Fill(new Rect(x,y+115,w*(1f-(float)state.remaining/sim.TravelTicks),6),TealInk);
            if (B(new Rect(x,y+136,w,32),"Return to city to advance time")) page="";
            return;
        }
        if (goal.condition=="choice") {
            if (B(new Rect(x,y+90,w*.49f,36),goal.label,true)) IssueOrder(goal);
            else if (B(new Rect(x+w*.51f,y+90,w*.49f,36),goal.alternateLabel)) IssueOrder(goal,true);
            return;
        }
        string count=sim.ProgressFor(goal)+" / "+goal.quantity;
        if (CitySimulation.LocalGoal(goal)) {
            T(new Rect(x,y+89,w,28),count+"   ·   Complete in your city",16,TealInk,false,true);
            return;
        }
        bool landing=goal.condition=="sail";
        string cost=landing ? "reserved for landing" : sim.MissionFare+" drachmas   ·   "+sim.TravelTicks/30+" s";
        T(new Rect(x,y+81,w,26),count+" "+sim.OrderGood(goal)+"   ·   "+cost,15,TealInk,false,true);
        string reason=sim.OrderBlock(goal);
        if (reason!="") {
            T(new Rect(x,y+116,w,29),reason,15,CityMesh.Wine,false,true);
        } else if (landing) {
            if (B(new Rect(x,y+116,w*.47f,34),"Depart for "+goal.target,true)) { IssueOrder(goal); return; }
            bool stocked=sim.ProgressFor(goal)>=goal.quantity+CitySimulation.ReserveCargo;
            GUI.enabled=stocked;
            string reserve="Bring "+CitySimulation.ReserveCargo+" extra "+goal.good+" for "+CitySimulation.ReserveSteps/30+" more seconds";
            if (B(new Rect(x+w*.48f,y+116,w*.52f,34),reserve)) IssueOrder(goal,true);
            GUI.enabled=true;
        } else if (B(new Rect(x,y+116,w,34),"Dispatch to "+goal.target,true)) IssueOrder(goal);
    }

    // Schematic positions leave room for the city labels at the smallest supported window.
    static readonly System.Collections.Generic.Dictionary<string,Vector2> Ports = new System.Collections.Generic.Dictionary<string,Vector2> {
        {"Thebes",new Vector2(196,112)},{"Argos",new Vector2(168,171)},{"Athens",new Vector2(267,160)},
        {"Eretria",new Vector2(304,109)},{"Amphipolis",new Vector2(310,24)},{"Iolcus",new Vector2(213,64)},
        {"Tiryns",new Vector2(180,192)},{"Sparta",new Vector2(144,218)},{"Olympia",new Vector2(65,165)},
        {"Mycenae",new Vector2(157,142)},{"Troy",new Vector2(516,48)},{"Crete",new Vector2(318,225)},
        {"Calydon",new Vector2(62,106)},{"Orchomenos",new Vector2(104,65)},{"Miletos",new Vector2(540,167)},
        {"Gorgon Isle",new Vector2(494,219)},{"Delos",new Vector2(387,173)},{"Knossos",new Vector2(308,224)},
        {"Persia",new Vector2(604,110)},{"Lerna",new Vector2(66,181)},{"Pelion",new Vector2(188,66)},
        {"Colchis",new Vector2(601,30)},{"Dardania",new Vector2(603,88)}
    };
    Texture2D seaChart;
    Texture2D SeaChart() {
        if (seaChart!=null) return seaChart;
        const int width=680,height=254;
        seaChart=new Texture2D(width,height,TextureFormat.RGBA32,false);
        var pixels=new Color32[width*height];
        var west=new[]{314,286,215,218,186,236,264,219,175,156,142,110};
        var east=new[]{555,538,521,510,542,499,518,501,567,560,620,680};
        float Coast(int[] points,float v) {
            float n=v*(points.Length-1);
            return Mathf.Lerp(points[(int)n],points[(int)n+1],n%1);
        }
        for (int j=0;j<height;j++) for (int i=0;i<width;i++) {
            float v=j/(float)height;
            float noise=Mathf.PerlinNoise(i*.038f,j*.038f);
            float edge=(noise-.5f)*72;
            float d=Mathf.Min(i-Coast(west,v),Coast(east,v)-i)+edge;
            d=Mathf.Min(d,new Vector2((i-312)*.25f,j-227).magnitude-13+edge*.23f);
            if (i>275 && i<482 && j>65 && j<203) d=Mathf.Min(d,46-65*noise);
            float grain=CityLand.Hash(i,j)*.1f;
            Color color=d<0 ? Color.Lerp(SandInk,Paper,.44f+noise*.28f+grain) :
                d<2 ? Brass : d<5 ? CityMesh.Teal : Color.Lerp(DeepInk,CityMesh.Teal,.25f+noise*.3f+grain);
            if (d>6 && (i%68==0 || j%51==0)) color=Color.Lerp(color,Paper,.1f);
            pixels[(height-1-j)*width+i]=color;
        }
        seaChart.SetPixels32(pixels);
        seaChart.Apply(false,true);
        return seaChart;
    }

    void RegionPanel(float x,float y,float w) {
        var run=sim.data.run;
        var goal=sim.CurrentGoal;
        if (goal==null || run.lifecycle!="active") { page="adventure"; return; }
        var catalogue=CampaignCatalogue.Current;
        var city=sim.Start.episode.landscapeId;
        var missions=catalogue.Campaign(run.campaignId).episodes.SelectMany(id=>catalogue.Episode(id).objectives)
            .Where(g=>Ports.ContainsKey(g.target ?? "")).ToArray();
        var seats=catalogue.Campaign(run.campaignId).episodes.Select(id=>catalogue.Episode(id).landscapeId);
        var ports=missions.Select(g=>g.target).Concat(seats).Distinct().ToArray();
        string target=Ports.ContainsKey(goal.target ?? "") ? goal.target : city;
        if (!ports.Contains(regionSelection)) regionSelection=target;
        T(new Rect(x+195,y-58,221,29),target==city ? "Objective in "+city : "Gold line marks your objective",13,Muted);
        if (B(new Rect(x+w-245,y-58,166,29),"Campaign panel")) { page="adventure"; return; }
        GUI.DrawTexture(new Rect(x,y,w,254),SeaChart());
        T(new Rect(x+288,y+116,150,28),"AEGEAN  SEA",12,Bone,false,true,TextAnchor.MiddleRight);
        Vector2 Point(string port) => new Vector2(x,y)+Ports[port];
        if (target!=city) {
            var a=Point(city);
            var b=Point(target);
            int dots=Mathf.CeilToInt((a-b).magnitude/10);
            for (int i=1;i<dots;i++) {
                var p=Vector2.Lerp(a,b,(float)i/dots);
                Fill(new Rect(p.x-2,p.y-2,4,4),Bright);
            }
        }
        if (run.active.remaining>0 && target!=city) {
            var marker=Vector2.Lerp(Point(city),Point(target),1f-(float)run.active.remaining/sim.TravelTicks);
            Fill(new Rect(marker.x-6,marker.y-6,12,12),Ink);
            Fill(new Rect(marker.x-4,marker.y-4,8,8),Bright);
        }
        bool Ruled(string port) => run.outcomes.Any(o=>catalogue.Episode(o.episodeId).campaignId==run.campaignId &&
            catalogue.Episode(o.episodeId).landscapeId==port) || missions.Any(g=>g.target==port &&
            (g.condition=="control" || g.id=="euboea") &&
            (sim.Start.episode.objectives.Contains(g) ? run.active.fulfilled.Contains(g.id) :
            run.outcomes.Any(o=>catalogue.Episode(o.episodeId).objectives.Contains(g))));
        foreach (string port in ports) {
            var p=Point(port);
            bool ruled=Ruled(port);
            var r=new Rect(p.x-49,p.y-12,98,24);
            if (B(r,port,port==city || ruled,port==regionSelection)) regionSelection=port;
            if (ruled && city!=port) Fill(new Rect(r.x+3,r.y+4,3,16),Bright);
            if (target==port) Fill(new Rect(r.x,r.yMax-2,98,3),Bright);
        }
        y+=263;
        if (regionSelection==target) DrawOrder(x,y,w,goal);
        else {
            string status=regionSelection==city ? "Current settlement" : Ruled(regionSelection) ? "Under your rule" :
                run.outcomes.Any(o=>catalogue.Episode(o.episodeId).landscapeId==regionSelection) ? "Former seat of power" : "Independent";
            T(new Rect(x,y,w,32),regionSelection+"   ·   "+status,21,Ink,true);
            string orders=string.Join("   ·   ",missions.Where(g=>g.target==regionSelection).Select(sim.OrderLabel));
            if (orders=="") orders=catalogue.Campaign(run.campaignId).challenge;
            T(new Rect(x,y+41,w,44),orders,15,Muted,false,false,TextAnchor.UpperLeft,true);
            if (B(new Rect(x,y+96,w,32),"Show current objective")) regionSelection=target;
        }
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
        if (sim.Start.episode!=null) { RegionPanel(x,y,w); return; }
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
