#if AEGEAN_BUILD_CHECK
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    readonly Dictionary<string,string> islandShots=new Dictionary<string,string>();
    string pendingRescue;
    static CitySimulation ReloadIsland(CitySimulation city) =>
        new CitySimulation(JsonUtility.FromJson<CitySave>(JsonUtility.ToJson(city.data)),false);
    static void ImportLoads(CitySimulation city,int good,int amount) {
        while(city.data.goods[good]<amount)
            ExpectCampaign(city.Trade(good,true),"Import "+CitySimulation.Goods[good]+" "+city.News);
    }
    void IslandShot(CitySimulation c,string label) {
        if(c.data.difficulty=="Normal")islandShots[label]=JsonUtility.ToJson(c.data);
    }
    static void CheckLastBoat(CitySimulation source) {
        // Replay the same final boat with enough earlier arrivals to hit the threshold or miss by one.
        foreach(int delta in new[]{-1,0}) {
            var city=ReloadIsland(source);
            var a=city.Saga;
            a.stage=2;
            int earlier=city.RescueTarget+delta-35;
            a.arrivals[0]=Math.Min(50,earlier);
            a.arrivals[1]=earlier-a.arrivals[0];
            a.rescued=earlier;
            ExpectCampaign(city.Launch(2,0,true) && a.rescued==earlier,"counted passengers before arrival");
            while(city.IslandBusy)city.StepIsland();
            var result=city.AdvanceIsland();
            var restored=ReloadIsland(result);
            ExpectCampaign(restored.Saga.rescued==city.RescueTarget+delta && restored.Saga.failed==(delta<0) &&
                restored.Saga.ended==(delta==0) && !restored.Launch(2,0,true),"rescue boundary");
        }
    }
    string SailChronicle(Report report,string difficulty) {
        var c=CitySimulation.BeginAtlantis(difficulty);
        int d=c.IslandDifficulty;
        bool reverse=d%2==1;
        for(int i=0;i<100 && !c.Saga.ended;i++) {
            var a=c.Saga;
            var g=a.Goal;
            string label=c.Start.title+" "+a.chapter+"."+a.order+" "+g.type;
            try {
                int choice=0;
                switch(g.type) {
                    case "population":
                        if(a.chapter==0) {
                            for(int x=20;x<=52;x++)if(x!=35)c.Place("road",x,34,false,out _);
                            for(int x=36;x<=44;x++)c.Place("road",x,15,false,out _);
                            if(d==4) {
                                // A parallel connection keeps the western block open when the cross street falls.
                                for(int z=21;z<34;z++)ExpectCampaign(c.Place("road",24,z,false,out _),"inland detour");
                                for(int x=26;x<=46;x+=2)ExpectCampaign(c.Place("house",x,35,false,out _),"inland housing");
                                c.StepHouseholds(300);
                            }
                            if(reverse)for(int z=35;z<=44;z++)c.Place("road",35,z,false,out _);
                        }
                        if(d==4 && a.chapter==0) {
                            for(int month=0;month<8 && c.Population<170;month++) {
                                c.TickMonth();
                                c.StepHouseholds(300);
                            }
                        }
                        SettleHomes(c,g.quantity);
                        if(a.chapter==0)ExpectCampaign(!c.InDistrict(15,25),"western district opened too soon");
                        break;
                    case "building":
                        if(g.target=="fish" || g.target=="wharf")
                            for(int x=34;x>=26;x--)c.Place("road",x,g.target=="fish"?14:15,false,out _);
                        for(int k=c.StaffedCount(g.target);k<g.quantity;k++)BuildConnected(c,g.target);
                        break;
                    case "dedicate":
                        choice=reverse?13:1;
                        BuildConnected(c,"god"+choice);
                        ExpectCampaign(c.Honor(choice,1) && c.LocalWorship(choice)==3,"festival");
                        IslandShot(c,"capital");
                        break;
                    case "sail":
                        var targets=c.Destinations.Where(t=>!a.Done(t)).ToArray();
                        ImportLoads(c,4,c.Freight+2);
                        c=c.Sail(reverse?targets.Last():targets.First(),reverse);
                        ExpectCampaign(c!=null,"departure");
                        c=ReloadIsland(c);
                        if(a.chapter==1 || a.chapter==2)ExpectCampaign(c.data.devotion[a.firstPatron]==1,"local worship");
                        var timed=ReloadIsland(c);
                        timed.Saga.elapsed=timed.IslandLimit;
                        if(!timed.IslandReady) {
                            timed.StepIsland();
                            ExpectCampaign(timed.Saga.failed && timed.RetryIsland(false).Saga.elapsed==0 &&
                                timed.RetryIsland(true).Saga.Goal.type=="sail","landing recovery");
                        }
                        continue;
                    case "hero":
                        bool extra=a.chapter==6 && reverse;
                        ImportLoads(c,c.CrewGood,c.CrewCost+(extra?2:0));
                        ExpectCampaign(c.IslandAction(extra?1:0) && !c.IslandAction(),"one hero");
                        c=c.AdvanceIsland();
                        if(a.chapter==6 || a.chapter==12) {
                            for(int j=0;j<a.heroLength/2;j++)c.StepIsland();
                            IslandShot(c,a.chapter==6?"straits":"lycia");
                        }
                        c=ReloadIsland(c);
                        continue;
                    case "return":
                        while(a.heroTime>0)c.StepIsland();
                        break;
                    case "monuments":case "olympus":
                        foreach(string item in g.type=="olympus"?new[]{"olympus"}:new[]{"pyramid","hippodrome"}) {
                            BuildConnected(c,item);
                            ImportLoads(c,item=="hippodrome"?4:5,6);
                            if(item=="pyramid" && difficulty=="Normal") {
                                var duplicate=ReloadIsland(c);
                                BuildConnected(duplicate,item);
                                var sites=duplicate.data.sites.Where(s=>s.key==item).ToArray();
                                ExpectCampaign(duplicate.DeliverStone(sites[1]) && sites[0].progress==0 &&
                                    sites[1].progress==1,"deliver to inspected pyramid");
                            }
                            for(int k=0;k<3;k++)ExpectCampaign(c.DeliverStone(c.MonumentForDelivery(item)),"stone "+item);
                        }
                        break;
                    case "ports":
                        choice=Enumerable.Range(0,4).First(k=>!a.Port(k) && k!=d%4);
                        ImportLoads(c,CitySimulation.PortGoods[choice],3);
                        break;
                    case "cargo":ImportLoads(c,c.CostGood,c.IslandCost);break;
                    case "escort":choice=d%2;break;
                    case "pledge":choice=d==3?1:0;break;
                    case "fishers":choice=d>=2?1:0;break;
                    case "prepare":
                        ExpectCampaign(c.Finished("pyramid")==1 && c.Finished("olympus")==1 && c.At(35,20).Road &&
                            c.InDistrict(15,25) && c.InDistrict(58,24),"capital continuity");
                        if(d==2 || d==4) {
                            ExpectCampaign(c.Relationship(1)=="Wrathful","broken vow");
                            if(d==2) {
                                ImportLoads(c,4,4);
                                ExpectCampaign(c.Honor(1,2) && !c.Honor(1,2) && a.atoned,"single atonement");
                            }
                        }
                        ImportLoads(c,4,6);
                        var idle=ReloadIsland(c);
                        foreach(var yard in idle.data.sites.Where(s=>s.key=="wharf"))idle.SetWharfCrew(yard,false);
                        ExpectCampaign(idle.StaffedCount("wharf")==0 && !idle.BuildHull(),"off-duty shipwrights");
                        ImportLoads(c,0,9);
                        ImportLoads(c,10,1);
                        while(c.Seats<(d==4?60:50))ExpectCampaign(c.BuildHull(),"fleet");
                        IslandShot(c,"last-capital");
                        break;
                    case "rescue":
                        if(a.stage==0) {
                            CheckLastBoat(c);
                            var lost=ReloadIsland(c);
                            lost.Saga.ships=0;
                            lost.Saga.escort=2;
                            lost.Saga.pledge=2;
                            lost.Saga.atoned=false;
                            lost.Saga.ports=14;
                            for(int k=0;k<3 && !lost.Saga.failed;k++) {
                                ExpectCampaign(lost.Launch(k,1,true),"failure voyage");
                                while(lost.IslandBusy)lost.StepIsland();
                                lost=lost.AdvanceIsland();
                            }
                            ExpectCampaign(lost.Saga.failed && !lost.Saga.ended && lost.RetryIsland(false).Saga.stage==0 &&
                                lost.RetryIsland(true).Saga.Goal.type=="prepare","evacuation recovery");
                        }
                        ExpectCampaign(c.Launch(a.stage,a.stage==0?2:a.stage==1?1:0,!reverse),"launch "+a.stage+" rescued "+a.rescued+" reachable "+c.ReachableResidents+" grain "+c.data.goods[0]+" failed "+a.failed);
                        c=ReloadIsland(c);
                        while(c.IslandBusy) {
                            c.StepIsland();
                            if(c.Saga.mission==100 && c.Saga.stage==1)IslandShot(c,"flood");
                        }
                        break;
                }
                if(g.type=="rescue" && a.stage==0 && difficulty=="Normal")pendingRescue=JsonUtility.ToJson(c.data);
                if(!c.IslandReady && g.type!="rescue")ExpectCampaign(c.IslandAction(choice),"order");
                while(c.IslandBusy)c.StepIsland();
                if(g.type=="ports" && !c.IslandReady)continue;
                ExpectCampaign(c.IslandReady,"unfulfilled "+c.IslandProgress+" of "+g.quantity);
                c=ReloadIsland(c.AdvanceIsland());
            } catch(Exception e) {throw new InvalidOperationException(label+" "+e.Message,e);}
        }
        ExpectCampaign(c.Saga.ended && c.Saga.rescued>=c.RescueTarget && c.Saga.PortCount==3,"ending");
        report.Measure("evacuation","Minimum safe arrivals",c.RescueTarget,"people",difficulty);
        IslandShot(c,"chronicle");
        var refuge=ReloadIsland(c.NewHomeland(difficulty));
        ExpectCampaign(refuge.Saga==null && refuge.Atlantean && refuge.data.settlers==c.Founders &&
            refuge.data.heirlooms==c.Saga.treasures,"refuge");
        return c.Saga.rescued+" safe. All six campaigns completed.";
    }
    IEnumerator IslandCapture(string label) {
        yield return null;
        yield return new WaitForEndOfFrame();
        var frame=ScreenCapture.CaptureScreenshotAsTexture();
        Write(Path.Combine(CheckEvidenceDirectory,"atlantis",label+".png"),frame.EncodeToPNG());
        Destroy(frame);
    }
    IEnumerator TestAtlantis(Report report) {
        CampaignCheck(report,"Fourteen sanctuaries",()=>{
            for(int god=0;god<14;god++) {
                var start=CampaignCatalogue.Current.Start("kallipolis");
                var test=new CitySimulation(start.NewCity("Normal"),true,start);
                for(int z=24;z>=18;z--)test.Place("road",31,z,false,out _);
                string key=god==2?"temple":"god"+god;
                BuildConnected(test,key);
                var shrine=test.data.sites.First(s=>s.key==key);
                ExpectCampaign(test.HasTemple(god) && CitySimulation.Powers[god].Length>0,key+" passive");
                test.Pray(shrine);
                var saved=ReloadIsland(test);
                ExpectCampaign(saved.data.prayerMonths[god]==9 && saved.Saga==null && !saved.Honor(god,0),key+" cooldown");
            }
            return "All fourteen staffed temples accepted prayers and preserved cooldowns outside the saga.";
        });
        foreach(string d in RulesFile.Difficulties)CampaignCheck(report,"Atlantis on "+d,()=>SailChronicle(report,d));
        CampaignCheck(report,"Atlantean workshop",()=>{
            var city=CitySimulation.BeginAtlantis("Normal");
            ExpectCampaign(!city.CanPlace("house",44,15,false,out var why) && why.Contains("district"),"locked northeast corner");
            foreach(var r in city.rules.Values.Where(r=>city.Available(r.key) && r.key!="clear")) {
                int first=r.key=="house"?-1:0,top=r.key=="house"?6:r.key=="elite"?4:0;
                for(int level=first;level<=top;level++) {
                    string id=r.key+(top>0?level.ToString():"");
                    var m=CityView.IslandModel(id);
                    ExpectCampaign(m!=null && m.vertexCount>0 && m.colors32.Length==m.vertexCount,id);
                }
            }
            return "Painted models for all available construction and housing levels.";
        });
        var previous=savePath;
        CampaignCheck(report,"Resume a pending rescue",()=>{
            savePath=Path.Combine(CheckEvidenceDirectory,"atlantis",Guid.NewGuid().ToString("N"),"city.json");
            var pending=new CitySimulation(ReadCandidate(pendingRescue),false);
            int aboard=pending.Saga.aboard;
            ExpectCampaign(aboard>0 && InstallCheckpoint(pending),"save pending crossing");
            Directory.CreateDirectory(savePath+".tmp");
            try {
                AdvanceCityTime(1f/30);
                ExpectCampaign(page=="saveError" && sim==pending && sim.Saga.rescued==0,"interrupted arrival");
            } finally { Directory.Delete(savePath+".tmp"); }
            ExpectCampaign(SaveGame() && LoadGame(),"retry save and reload pending crossing");
            AdvanceCityTime(1f/30);
            ExpectCampaign(sim.Saga.stage==1 && sim.Saga.rescued==aboard && sim.Saga.aboard==0,"settle crossing");
            ExpectCampaign(LoadGame(),"reload arrivals");
            AdvanceCityTime(1f/30);
            ExpectCampaign(sim.Saga.stage==1 && sim.Saga.rescued==aboard,"duplicate arrivals");
            return "Recovered the completed voyage exactly once.";
        });
        savePath=Path.Combine(CheckEvidenceDirectory,"atlantis",Guid.NewGuid().ToString("N"),"city.json");
        atTitle=true;page="welcome";
        foreach(string label in new[]{"New Game","Campaigns","Atlantis","Found Atlantis"})yield return ClickCampaignButton(label);
        string first=savePath;
        bool founded=sim.Saga!=null && File.Exists(first);
        if(founded) {
            yield return ClickCampaignButton("Sea chart");
            yield return IslandCapture("chart");
            founded &= page=="voyages";
            yield return ClickCampaignButton("Return to campaign");
            yield return ClickCampaignButton("Pantheon");
            yield return IslandCapture("pantheon");
            founded &= page=="pantheon";
            page="characters";
            yield return ClickCampaignButton("Atlantis");
            yield return IslandCapture("heroes");
            founded &= characterGroups[galleryGroup]=="Atlantis";
            galleryGroup=galleryIndex=galleryMotion=0;
            page="";
        }
        foreach(var shot in islandShots) {
            var city=new CitySimulation(ReadCandidate(shot.Value),false);
            city.data.zoom=shot.Key=="last-capital"?12:8;
            if(shot.Key=="straits" || shot.Key=="flood")city.data.cz=13;
            if(shot.Key=="lycia")city.data.cz=26;
            if(shot.Key=="chronicle") {
                bool saved=FoundNamed(city,"The Chronicle");
                string ending=savePath;
                yield return IslandCapture(shot.Key);
                yield return ClickCampaignButton("Found a new homeland");
                foundingName="The Chronicle";
                yield return ClickCampaignButton("Found a separate city");
                paused=true;
                yield return IslandCapture("refuge");
                ChooseSave();
                founded &= saved && first!=ending && ending!=savePath && sim.Saga==null && sim.Atlantean &&
                    namedCities.Count==3 && namedCities.Count(n=>n.name=="The Chronicle")==2 && ValidGeneration(ending)?.Saga?.ended==true && ValidGeneration(first)?.Saga?.chapter==0;
                yield return IslandCapture("slots");
            } else {
                InstallCity(city,false);
                paused=true;tool="";
                yield return IslandCapture(shot.Key);
            }
        }
        report.steps.Add(new TestStep("Atlantis named saves",founded && islandShots.ContainsKey("chronicle"),"Founding, Pantheon, completed Chronicle and independent refugee city."));
        savePath=previous;
        ObserveSlot();
        page="";
    }
}
#endif
