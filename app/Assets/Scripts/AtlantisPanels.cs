using System;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    int godIndex,harbor,freight;
    bool westFirst=true;
    Vector2 chronicleOffset;
    string islandMessage="";

    void IslandCommit(Func<CitySimulation,CitySimulation> change) {
        var before=JsonUtility.FromJson<CitySave>(CaptureCity());
        var next=change(new CitySimulation(before,false));
        if(next==null){islandMessage="Check supplies, staffing and road access before sending the order.";return;}
        if(!InstallCheckpoint(next))return;
        tool="";
        islandMessage="";
        page=sim.IslandBusy?"":"adventure";
        if(sim.Saga.Flood) {
            harbor=Math.Min(3,sim.Saga.stage);
            freight=0;
        }
    }
    void SendIsland(int choice=0) {
        IslandCommit(city=> {
            if(!city.IslandAction(choice))return null;
            return city.IslandBusy?city:city.AdvanceIsland();
        });
    }
    void IslandDifficultyPicker(float x,float y,float w) {
        float width=(w-24)/5;
        int i=0;
        foreach(var d in RulesFile.Difficulties) {
            if(B(new Rect(x+i*(width+6),y,width,30),d=="VeryEasy"?"Very easy":d,false,difficulty==d))difficulty=d;
            i++;
        }
    }
    // A schematic route map. Chapter IDs refer to the settlements in the campaign book.
    void IslandChart(float x,float y,float w) {
        var a=sim.Saga;
        var names=AtlantisBook.Current.maps;
        var chapters=new[]{0,1,2,7,9,10,12,15,16};
        var positions=new[]{new Vector2(272,127),new Vector2(163,48),new Vector2(175,198),
            new Vector2(350,36),new Vector2(64,125),new Vector2(441,153),
            new Vector2(635,99),new Vector2(561,212),new Vector2(492,68)};
        var notes=new[]{"The founding quay and its central road connect homes to the rescue fleet.",
            "The quarry supplies eight loads of marble for the first monuments.",
            "Defend the fishing fleet here to double the berths at Evenestus.",
            "Scylla closes trade until Jason returns. Widening the channel brings bronze home.",
            "The naval yard sends a rescue ship back to the capital.",
            "A grain reserve and housing open 35 berths for the evacuation.",
            "Apollo protects harvests while Perseus hunts the Chimera.",
            "Establish granaries and homes to receive up to 50 evacuees.",
            "A shipment from the capital supplies 45 berths before the final warning."};
        GUI.DrawTexture(new Rect(x,y,w,254),SeaChart());
        int selectedIndex=0;
        for(int i=1;i<positions.Length;i++) {
            if(!a.Done(chapters[i]) && (i==8 || names[i]!=sim.Start.title) && !(a.Goal.type=="sail" && sim.Destinations.Contains(chapters[i])))continue;
            for(float t=.05f;t<1;t+=.05f) {
                var p=Vector2.Lerp(positions[0],positions[i],t);
                Fill(new Rect(x+p.x,y+p.y,4,4),a.Done(chapters[i])?TealInk:Bright);
            }
        }
        for(int i=0;i<positions.Length;i++) {
            string name=i==8?"Salamis":names[i];
            var p=positions[i];
            bool done=i==0 || a.Done(chapters[i]) || i==8 && a.chapter==16 && a.order>0;
            if(B(new Rect(x+p.x-58,y+p.y-14,116,28),name,done,name==regionSelection))regionSelection=name;
            if(name==regionSelection)selectedIndex=i;
        }
        T(new Rect(x,y+262,w,32),regionSelection+"   ·   "+(regionSelection==sim.Start.title?"Current city":
            a.Done(chapters[selectedIndex]) || selectedIndex==8 && a.chapter==16 && a.order>0?"Established":"Planned passage"),19,Ink,true);
        T(new Rect(x,y+296,w,50),notes[selectedIndex],16,Ink,false,false,TextAnchor.UpperLeft,true);
        T(new Rect(x,y+345,w,30),"Western ports    "+a.PortCount+" / 3",17,TealInk,false,true);
        T(new Rect(x,y+377,w,36),a.PortCount==0?"Provision three ports during Jason’s voyage.":string.Join("    ·    ",
            AtlantisRun.Ports.Where((port,i)=>a.Port(i))),15,Ink);
        if(B(new Rect(x,y+435,w,35),"Return to campaign"))page="adventure";
    }
    void IslandHistory(float x,float y,float w) {
        var a=sim.Saga;
        var rows=a.history;
        chronicleOffset=GUI.BeginScrollView(new Rect(x,y,w,405),chronicleOffset,new Rect(0,0,w-24,Math.Max(405,rows.Count*54)));
        for(int j=0;j<rows.Count;j++) {
            int index=rows.Count-1-j;
            T(new Rect(4,j*54,w-34,52),rows[index],16,Ink,false,false,TextAnchor.MiddleLeft,true);
            Line(0,j*54+53,w-28,Rule);
        }
        if(rows.Count==0)T(new Rect(0,0,w-30,40),"Your first dedication will be recorded here.",16,Muted);
        GUI.EndScrollView();
        if(B(new Rect(x,y+425,w,34),a.ended?"Return to the ending":"Return to campaign"))page="adventure";
    }
    void PantheonPanel(float x,float y,float w) {
        var a=sim.Saga;
        for(int p=0;p<14;p++) {
            if(B(new Rect(x,y+32*p,155,28),CitySimulation.Gods[p],false,p==godIndex))godIndex=p;
        }
        int i=godIndex;
        float right=x+176,width=w-176;
        void Row(string s,int offset,int h=38,bool heading=false) {
            T(new Rect(right,y+offset,width,h),s,heading?20:15,heading?TealInk:Ink,heading,heading,TextAnchor.MiddleLeft,true);
        }
        Row(CitySimulation.Gods[i]+"   ·   "+sim.LocalLabel(i)+" in "+sim.Start.title,0,34,true);
        Row((sim.HasTemple(i)?"Sanctuary staffed. ":"Build a sanctuary beside a road and assign priests. ")+CitySimulation.Powers[i],36,66);
        Row("Prayer   ·   "+(sim.data.prayerMonths[i]==0?"Ready":sim.data.prayerMonths[i]+" months remaining")+
            (sim.data.devotion[i]>0?"    ·    "+(sim.data.devotion[i]>1?"Devoted community":"An offering or founding blessing"):""),103);
        if(!a.Flood) {
            if(B(new Rect(right,y+146,width*.48f,33),"Offer 2 wheat"))Worship(i,0);
            if(B(new Rect(right+width*.5f,y+146,width*.5f,33),"Festival  ·  2 wine + 80 dr"))Worship(i,1);
        }
        Row("Atlantis   ·   "+sim.Relationship(i),190,35,true);
        var last=a.history.LastOrDefault(s=>s.Contains(CitySimulation.Gods[i]));
        bool broken=i==1 && a.pledge==4 && !a.atoned;
        Row(a.standing[i]==-1?"Your last decision cost this god’s favor. Offer wheat or hold a local festival to reconcile.":broken?"You broke the escort vow. Poseidon withholds the extra rescue ship. Replace the boats through a staffed trading post.":last??"No recorded obligations. Major deeds follow the city across eras.",231,72);
        if(broken && !a.Flood && B(new Rect(right,y+307,width,33),"Atone   ·   send 4 timber with an escort"))Worship(i,2);
        Row(islandMessage,347,52);
        if(B(new Rect(right,y+411,width*.48f,32),"Chronicle"))page="chronicle";
        if(B(new Rect(right+width*.5f,y+411,width*.5f,32),"Campaign"))page="adventure";
    }
    void Worship(int i,int action) {
        islandMessage=sim.Honor(i,action)?"The priests have recorded your deed.":"Check temple staff and supplies. Devoted cities need no further offerings.";
        if(action==2 && sim.Saga.atoned)islandMessage="The convoy arrived. Poseidon will help at the last sailing.";
    }
    void IslandPanel(float x,float y,float w) {
        var a=sim.Saga;
        var e=a.Episode;
        var g=a.Goal;
        void Row(string s,float dy,float h=32,int size=16,bool title=false) =>
            T(new Rect(x,y+dy,w,h),s,size,title?TealInk:Ink,title,title,TextAnchor.MiddleLeft,true);
        bool Button(string label,float dy,int i=0,int count=1,bool active=false) {
            float stride=(w+8)/count;
            return B(new Rect(x+i*stride,y+dy,stride-8,34),label,true,active);
        }
        Row(sim.Start.title.ToUpperInvariant()+"    /    "+AtlantisBook.Current.districts[a.era].ToUpperInvariant()+
            (a.Landing?"    /    "+Math.Max(0,(sim.IslandLimit-a.elapsed+29)/30)+" s TO DEPARTURE":"    /    ERA "+(a.era+1)+" OF 6"),0,20,12);
        Row(e.title,22,37,26,true);
        Row(a.ended?"The waves have covered the old city. The survivors carried its story to the harbors below.":e.brief,61,55,16);
        Line(x,y+121,w,Rule);
        if(a.failed) {
            Row(a.Flood?"Only "+a.rescued+" of "+sim.RescueTarget+" reached safety.":"The fleet left before you finished the landing.",140,42,20,true);
            Row(a.Flood?"Send people before treasures, or prepare more timber and build extra ships.":"Bring two extra timber for another minute ashore.",190,54);
            if(Button(a.Flood?"Retry the flood":"Retry landing",262))IslandCommit(c=>c.RetryIsland(false));
            if(Button("Return to preparations",307))IslandCommit(c=>c.RetryIsland(true));
        } else if(a.ended) {
            Row("Atlantis fell. Its people survived.",137,40,23,true);
            Row(a.rescued+" people survived. "+a.lost+" were lost. Cargo saved   ·   "+a.grain+" grain and "+a.treasures+(a.treasures==1?" sacred bronze.":" sacred bronzes."),183);
            Row(string.Join("    ·    ",AtlantisRun.Havens.Select((name,i)=>name+"  "+a.arrivals[i])),219);
            Row((a.atoned?"Poseidon forgave the broken vow. ":a.pledge==3?"Poseidon honored the escort. ":"The last captains remember the lost coast. ")+
                (a.quayGuard?"Hera sheltered the central quay.":"The central quay vanished in the flood."),255,60);
            if(Button("Found a new homeland",328)){foundingName="";difficulty=sim.data.difficulty;page="refuge";}
            if(Button("Return to main menu",373)){atTitle=true;page="welcome";RefreshSaveAvailability();}
        } else if(sim.IslandBusy) {
            Row(a.Flood?a.aboard+" people aboard for "+AtlantisRun.Havens[a.destination]:"Voyage under way",144,42,21,true);
            Row("Return to the city to watch the crossing. The ledger pauses time.",210);
        } else if(a.Flood) {
            Row(sim.WaveWarning,128,38,17,true);
            Row("Safe   "+a.rescued+" / "+sim.RescueTarget+"      Reachable   "+sim.ReachableResidents+"      Seats   "+sim.Seats+"      Lost   "+a.lost,170);
            Row("Still needed   "+Math.Max(0,sim.RescueTarget-a.rescued)+"     ·     Choose a port by available berths and a cargo.",206);
            for(int j=0;j<4;j++)if(Button(AtlantisRun.Havens[j]+"  ·  "+sim.HavenRoom(j),243,j,4,j==harbor))harbor=j;
            for(int j=0;j<3;j++)if(Button(new[]{"People only","3 grain  ·  10 seats","1 bronze statue  ·  10 seats"}[j],285,j,3,j==freight))freight=j;
            if(Button(westFirst?"West homes first   ⇄":"East homes first   ⇄",330,0,2))westFirst=!westFirst;
            if(Button("Sail with "+sim.Passage(harbor,freight)+" people",330,1,2)) {
                if(sim.Passage(harbor,freight)==0)islandMessage="Choose a port with berths for the remaining passengers.";
                else if(freight==1 && sim.data.goods[0]<3 || freight==2 && sim.data.goods[10]<1)
                    islandMessage="There is too little cargo left. Change the cargo or send people only.";
                else IslandCommit(c=>c.Launch(harbor,freight,westFirst)?c:null);
            }
            Row("Carry grain from wheat stocks or a bronze from Sculpture. Only safe arrivals count.",367,36,14);
        } else {
            Row(g.label,133,38,21,true);
            Row("Order "+(a.order+1)+" of "+e.goals.Length+"    ·    "+sim.Population+" residents    ·    "+sim.data.settlers+" people waiting"+
                (a.heroTime>0?"    ·    "+a.hero+" returns in "+((a.heroTime+29)/30)+" s":""),171,30,14);
            switch(g.type) {
                case "dedicate":
                    Row("Under Culture, build a sanctuary next to a road and provide priests.",205);
                    if(Button("Poseidon  ·  safer crossings",252,0,2))SendIsland(1);
                    if(Button("Atlas  ·  cheaper monuments",252,1,2))SendIsland(13);
                    break;
                case "sail":
                    Row("Supply a staffed trading post with "+sim.Freight+" timber. Reinforce with two extra loads for 60 more seconds.",207,57);
                    int n=0;
                    foreach(int dest in sim.Destinations.Where(d=>!a.Done(d))) {
                        string place=AtlantisBook.Current.maps[dest==1?1:dest==2?2:dest==9?4:dest==10?5:dest==12?6:7];
                        if(Button("Sail to "+place,270+45*n,0,2)){IslandCommit(c=>c.Sail(dest));return;}
                        if(Button("Reinforce and sail",270+45*n,1,2)){IslandCommit(c=>c.Sail(dest,true));return;}
                        n++;
                    }
                    break;
                case "escort":case "pledge":case "fishers":
                    string[] options=g.type=="escort"?new[]{"Send a rescue ship home","Guard Evenestus  ·  more berths"}:
                        g.type=="pledge"?new[]{"Promise an escort to Poseidon","Decline without offense"}:
                        new[]{"Protect the fishers  ·  2 timber",a.pledge==1?"Break vow  ·  gain 4 bronze":"Divert escort  ·  gain 4 bronze"};
                    Row("Poseidon remembers a kept promise. A broken vow calls for atonement.",212,50);
                    for(int j=0;j<2;j++)if(Button(options[j],272,j,2))SendIsland(j);
                    break;
                case "ports":
                    Row(a.PortCount+" of 3 ports supplied. The fourth route will close.",205);
                    for(int j=0;j<4;j++) {
                        string effect=new[]{"escort","food","cheaper ships","bronze"}[j];
                        string text=AtlantisRun.Ports[j]+(a.Port(j)?"   ·   settled":"  ·  3 "+CitySimulation.Goods[CitySimulation.PortGoods[j]]+" for "+effect);
                        if(Button(text,250+j/2*44,j%2,2,a.Port(j)) && !a.Port(j))SendIsland(j);
                    }
                    break;
                case "cargo":
                    Row("Connect a staffed trading post. Buy missing supplies in the trade ledger.",202,48);
                    if(Button("Dispatch   ·   "+sim.IslandCost+" "+g.target+"   /   "+sim.data.goods[sim.CostGood]+" stored",262))SendIsland();
                    break;
                case "hero":
                    Row(a.chapter==6?"Scylla blocks trade. Poseidon’s favor reduces the timber needed. Spare hulls shorten the battle.":
                        "Devotion and past deeds affect the cost. Watch the hero from the city.",205,54);
                    if(Button("Send "+g.target+"  ·  "+sim.CrewCost+(sim.CrewGood==7?" armor":" timber"),267))SendIsland();
                    if(a.chapter==6 && Button("Commit extra ships   ·   "+(sim.CrewCost+2)+" timber",312))SendIsland(1);
                    break;
                case "prepare":
                    Row("Minimum rescue   "+sim.RescueTarget+"     ·     "+sim.RescueShips+" ships     ·     "+sim.FleetCapacity+" seats over three sailings",206,38);
                    Row("Connect homes to the central road ("+sim.ReachableResidents+" reachable). Staff a naval wharf for extra ships. Each cargo uses ten seats.",247,49);
                    if(Button("Build a ship   ·   "+sim.HullCost+" timber",306))islandMessage=sim.BuildHull()?"A new hull is ready.":"Check timber and wharf staff. The yard holds eight extra hulls.";
                    break;
                case "monuments":case "olympus":
                    Row("Build under Culture and staff each site. Each delivery needs "+(sim.HasTemple(13)||a.firstPatron==13?1:2)+" loads.",205,50);
                    int pos=0;
                    foreach(var key in g.type=="olympus"?new[]{"olympus"}:new[]{"pyramid","hippodrome"}) {
                        var site=sim.MonumentForDelivery(key)??sim.data.sites.FirstOrDefault(s=>s.key==key);
                        if(Button(sim.rules[key].label+"    ·    "+(site==null?"Build first":(int)site.progress+" / 3   ·   Deliver "+(key=="hippodrome"?"timber":"marble")),260+pos++*40))
                            islandMessage=sim.DeliverStone(site)?"Materials delivered.":"Check staff, supplies and road access.";
                    }
                    break;
                case "return":Row(a.heroTime>0?"Return to the city to let the hero finish the journey.":"The hero has returned.",210);break;
                default:
                    Row(sim.IslandProgress+" / "+g.quantity+"    ·    "+(g.type=="population"?"Build homes along connected roads.":g.target=="fish" || g.target=="wharf"?
                        "Extend a side road behind the fisheries to open shoreline plots.":"Supply a road and workers."),215,56);
                    break;
            }
            if(sim.IslandReady && Button(g.type=="prepare"?"Begin the evacuation":"Complete order",363))IslandCommit(c=>c.AdvanceIsland());
        }
        bool last=a.order==e.goals.Length-1 && !a.Flood && !a.Landing && g.type!="sail" &&
            AtlantisBook.Current.episodes[a.chapter+1].era>a.era;
        Row(islandMessage!=""?islandMessage:last?"Next era   ·   "+AtlantisBook.Current.districts[a.era+1]+
            " opens around the old city. "+(12+4*a.era)+" newcomers will need homes.":"",405,38,14);
        if(Button("Sea chart",455,0,4)){regionSelection=sim.Start.title;page="voyages";}
        if(Button("Chronicle",455,1,4)){chronicleOffset=Vector2.zero;page="chronicle";}
        if(Button("Pantheon",455,2,4)){page="pantheon";islandMessage="";}
        if(Button(a.ended?"View the ruins":"Return to city",455,3,4)){page="";tool="";paused=false;islandMessage="";}
    }
    void RefugePanel(float x,float y,float w) {
        T(new Rect(x,y,w,48),"An Atlantean shore in Free Play",22,TealInk,true);
        T(new Rect(x,y+55,w,85),sim.Founders+" refugees will arrive as homes become available. Bring "+sim.Provisions+" additional wheat and "+sim.Saga.treasures+(sim.Saga.treasures==1?" heirloom.":" heirlooms.")+" Your architecture endures. The campaign and its vows end here.",17,Ink,false,false,TextAnchor.UpperLeft,true);
        IslandDifficultyPicker(x,y+166,w);
        NameField(x,y+223,w,"New Atlantis");
        if(B(new Rect(x,y+287,w,38),"Found a separate city",true))FoundNamed(sim.NewHomeland(difficulty),foundingName);
        if(B(new Rect(x,y+335,w,33),"Back to the Chronicle"))page="adventure";
    }
}
