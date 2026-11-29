#if AEGEAN_BUILD_CHECK
using System;
using System.Collections;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    IEnumerator TestTutorialGuide(Report report) {
        // Recorded from the active objectives in tutorial00.sav through tutorial15.sav.
        int[] goalTypes = {-1,-1,-1,-1,-1,-1,-1,9,-1,8,-1,-1,2,14,7,-1};
        string[] order = "housing food agora culture hygiene goods oliveoil firstcity interface trade palace warrior sanctuary colony peacewar bigcity".Split(' ');
        bool starts = lessons.Select(l=>l.map).SequenceEqual(order);
        foreach (var m in maps.Where(m=>m.kind==2 && m.colony==0)) {
            int i=LessonIndex(m.id);
            var city=new CitySimulation(new CitySave {map=m.id,campaign=true},true);
            var goal=city.Episode.goals.FirstOrDefault();
            starts &= i>=0 && (goal?.type??-1)==goalTypes[i] && lessons[i].Pages(city).Length>=2;
            if(m.adventure=="sanctuary") starts &= city.Available("god10");
            if(m.adventure=="peacewar") starts &= city.NameOf(goal.a)=="Nemea";
            if(m.adventure=="goods"){
                var market=city.data.sites.FirstOrDefault(s=>s.key=="market"&&s.vendors==1);
                bool goods=city.data.goods[1]==4 && city.data.goods[12]==39
                    && city.data.sites.Any(s=>s.key=="pasture") && market!=null && market.net>=0;
                bool installed=market!=null && city.InstallVendor(market,2);
                report.steps.Add(new TestStep("tutorial market and flock",goods && installed && market.vendors==3,
                    "Checked the two neighborhoods, four stored fleece loads, 39 fish loads, live sheep and opening the missing fleece stall."));
            }
            if(m.adventure=="trade") TestTutorialTrade(city,report);
            yield return null;
        }
        report.steps.Add(new TestStep("original tutorial openings",starts,
            "Checked all sixteen lessons in disc order against the saved starting goals, including the open practice lessons."));
        int priorMap=sim.data.map, priorCoins=sim.data.coins;
        StartLesson(7,sim.data.difficulty);yield return null;
        bool canLeave=page=="adventure" && !sim.EpisodeReady && sim.GoalTarget==50;
        StartLesson(8,sim.data.difficulty);yield return null;
        sim.data.tutorialStep=1;
        StartCity(JsonUtility.FromJson<CitySave>(JsonUtility.ToJson(sim.data)),false);yield return null;
        bool bookmark=ActiveLesson==8 && sim.data.tutorialStep==1;
        StartLesson(8,sim.data.difficulty);yield return null;
        bool fresh=sim.data.tutorialStep==0;
        StartLesson(13,sim.data.difficulty);yield return null;
        sim.Deliver(9,8);sim.SetAside(0);
        bool departed=sim.EpisodeReady;
        if(departed){FinishEpisode();yield return null;}
        bool arrived=sim.Scenario.map!=sim.Scenario.parent && sim.data.goods[9]==8
            && lessons[13].Pages(sim)==lessons[13].colony;
        bool returned=false;
        if(arrived){
            // Supply the colony's final objective state to isolate the handoff.
            sim.data.reserved[0]=16;sim.data.reserved[1]=8;
            var apartment=sim.Add("house",10,10);
            apartment.level=5;apartment.people=100;
            if(sim.EpisodeReady){FinishEpisode();yield return null;}
            returned=sim.data.episode==1 && sim.Scenario.map==sim.Scenario.parent
                && lessons[13].Pages(sim)==lessons[13].later && sim.data.goods[6]>=8 && sim.data.goods[0]>=16;
        }
        report.steps.Add(new TestStep("tutorial colony handoff",departed&&arrived&&returned,
            "Reserved wine, carried eight loads to Halicarnassos and checked the return to Megara with the colony objectives fulfilled."));
        ExitTutorial();yield return null;
        report.steps.Add(new TestStep("tutorial navigation",canLeave&&bookmark&&fresh&&sim.data.map==priorMap&&sim.data.coins==priorCoins,
            "Left an unfinished goal, restored a saved instruction, restarted the lesson and returned to the previous city."));
    }

    IEnumerator TestTutorialViews(Report report) {
        // Read a bar above a hut at world position, through the regular map HUD.
        var house=sim.data.sites.First(s=>s.key=="house");
        page="";paused=true;
        view.center=new Vector2(house.x,house.z);
        view.CameraMove(rail*scale);
        house.water=12;
        var screen=cam.WorldToScreenPoint(new Vector3(house.x+(house.W-1)*.5f,
            sim.land.Y(house.x,house.z)+1f,house.z+(house.H-1)*.5f));
        var sample=new Texture2D(1,1,TextureFormat.RGB24,false);
        Color ReadBar() {
            sample.ReadPixels(new Rect((int)screen.x,(int)(screen.y+17*scale),1,1),0,0,false);
            return sample.GetPixel(0,0);
        }
        var frame=new WaitForEndOfFrame();
        yield return frame;
        var before=ReadBar();
        tutorialOverlay="Water";
        yield return null;yield return frame;
        var supplied=ReadBar();
        house.water=0;
        yield return null;yield return frame;
        var empty=ReadBar();
        bool shown=Vector3.Distance(new Vector3(supplied.r,supplied.g,supplied.b),new Vector3(Bright.r,Bright.g,Bright.b))<.1f;
        report.steps.Add(new TestStep("tutorial service view",shown && supplied!=before && empty==before,
            "Rendered a full water column over an occupied hut and verified it receded when the household ran out."));
        Destroy(sample);tutorialOverlay=null;page="adventure";paused=false;
        yield return null;
    }

    void TestTutorialTrade(CitySimulation city, Report report) {
        var store=city.data.sites.First(s=>s.key=="store");
        bool BuildNearRoad(string key) {
            var rule=city.rules[key];
            var roads=city.data.sites.Where(s=>s.Road && s.net==store.net).ToArray();
            foreach(var road in roads)
                for(int z=road.z-rule.h; z<=road.z+1; z++)
                    for(int x=road.x-rule.w; x<=road.x+1; x++){
                        var site=new Site {x=x,z=z,rule=rule};
                        if(city.Perimeter(site).Any(p=>p.x==road.x && p.y==road.z) &&
                            city.CanPlace(key,x,z,false,out _) && city.Place(key,x,z,false,out _))return true;
                    }
            return false;
        }
        bool built=BuildNearRoad("trade") && BuildNearRoad("sculpture");
        city.Treaty(Array.FindIndex(city.Scenario.neighbors,n=>n.name=="Mantineia"));
        city.Treaty(Array.FindIndex(city.Scenario.neighbors,n=>n.name=="Cyprus"));
        bool bought=city.Trade(6,true);
        for(int i=0;i<4 && city.data.goods[10]==0;i++)city.TickMonth();
        bool sold=city.Trade(10,false);
        report.steps.Add(new TestStep("tutorial sculpture trade",built&&bought&&sold&&city.data.annualProfit>0,
            "Placed a trading post and studio, bought bronze from Mantineia, cast sculpture and sold it to Cyprus."));
    }
}
#endif
