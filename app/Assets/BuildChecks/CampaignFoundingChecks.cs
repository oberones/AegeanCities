#if AEGEAN_BUILD_CHECK
using System;
using System.IO;
using System.Collections;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    string checkButton;
    Vector2? checkButtonCenter;
    IEnumerator ClickCampaignButton(string label) {
        checkButton=label;
        checkButtonCenter=null;
        yield return null;
        yield return new WaitForEndOfFrame();
        checkButton=null;
        if(!checkButtonCenter.HasValue){Debug.LogWarning("Missing test button "+label);yield break;}
        foreach(var type in new[]{EventType.MouseDown,EventType.MouseUp}){
            testPointerEvent=new Event {type=type, mousePosition=checkButtonCenter.Value, button=0, clickCount=1};
            yield return new WaitForEndOfFrame();
        }
        yield return null;
    }
    IEnumerator CaptureCampaignFrame(string name) {
        yield return null;
        yield return new WaitForEndOfFrame();
        var frame=ScreenCapture.CaptureScreenshotAsTexture();
        Write(Path.Combine(Path.GetDirectoryName(testPath),name+".png"),frame.EncodeToPNG());
        Destroy(frame);
    }
    IEnumerator TestFoundingInterface(Report r) {
        bool shared=true;
        foreach(bool mycenaean in new[]{false,true}){
            foreach(bool lesson in new[]{false,true}){
                StartCity(new CitySave(),true);atTitle=true;page="welcome";
                yield return ClickCampaignButton("Found a city");
                if(mycenaean)yield return ClickCampaignButton("Mycenaean");
                // Scroll to the shared rows on the longer Greek list.
                firstFoundingRow=mycenaean ? 0 : 7;
                string label=lesson ? "Lesson · "+lessons[0].title : "Open Play Sandbox";
                yield return ClickCampaignButton(label);
                yield return ClickCampaignButton("Start city");
                shared &= lesson ? ActiveLesson==0 : sim.data.freePlay && sim.data.coins==100000;
            }
        }
        r.steps.Add(new TestStep("shared founding choices",shared,"Started the first lesson and the sandbox from each civilization tab."));
        bool both=true,trade=false;
        foreach(string id in new[]{"coastal-watch","broken-route"}){
            StartCity(new CitySave(),true);atTitle=true;page="welcome";
            yield return ClickCampaignButton("Found a city");
            yield return ClickCampaignButton("Mycenaean");
            var a=CampaignCatalogue.Current.adventures.Single(d=>d.id==id);
            yield return ClickCampaignButton(a.title);
            yield return ClickCampaignButton("Normal");
            if(id=="broken-route")yield return CaptureCampaignFrame("founding-preview");
            yield return ClickCampaignButton("Start city");
            both &= sim.Adventure==a && page=="adventure";
        }
        if(both){
            yield return ClickCampaignButton("Other cities");
            yield return ClickCampaignButton("Open trade");
            yield return ClickCampaignButton("Sell Olive oil");
            yield return ClickCampaignButton("Buy Bronze");
            yield return ClickCampaignButton("Adventure objectives");
            yield return ClickCampaignButton("Continue the adventure");
            trade=sim.data.episode==1 && sim.Chapter.title=="Fewer Sails";
            yield return CaptureCampaignFrame("argolid-shortage");
        }
        r.steps.Add(new TestStep("rendered campaign controls",both && trade,
            $"Started both briefings with pointer input: {both}. Settled oil and bronze orders and reached Fewer Sails: {trade}."));
    }

    void TestCampaignParity(Report report){
        CampaignCheck(report,"Greek catalogue, shared rules and frame timing",()=>{
            var greek=maps.Where(m=>m.kind==0 && m.colony==0 && !m.adventure.StartsWith("Open Play")).ToArray();
            ExpectCampaign(greek.Length==7,"Greek adventure count");
            foreach(var map in greek){
                var city=new CitySimulation(new CitySave{map=map.id,campaign=true},true);
                ExpectCampaign(city.Adventure==null && city.Episode.title==CampaignCatalogue.Current.greek[map.id].episodes[0].title,map.adventure);
            }
            foreach(var state in new[]{new CitySave(),new CitySave{map=38},new CitySave{map=41,military=true},new CitySave{map=38,freePlay=true}}){
                var city=new CitySimulation(state,true);
                ExpectCampaign(city.Adventure==null && city.data.adventureId==CampaignCatalogue.GreekId(state),"Greek city mode");
            }
            var coast=new CitySimulation(ReadCandidate(campaignSaves["bargain-kept"]),false);
            var other=ReadCandidate(campaignSaves["bargain-kept"]);
            other.campaign=false;other.civilizationId="greek";other.adventureId=CampaignCatalogue.GreekId(other);other.progress=null;other.episode=0;
            var control=new CitySimulation(other,false);
            var road=coast.data.sites.First(s=>s.Road);
            var tile=new Vector2Int(road.x,road.z);
            var plot=coast.Adventure.layout.expansion.First();
            var site=new Vector2Int(plot.x,plot.z);
            int costPaid=-1;
            foreach(var city in new[]{control,coast}){
                city.ClearLand(site,site,out _,out _);
                int treasury=city.data.coins;
                PlaceForCheck(city,"road",plot.x,plot.z);
                city.ClearLand(site,site,out _,out _);
                PlaceForCheck(city,"house",plot.x,plot.z);
                int paid=treasury-city.data.coins;
                if(costPaid<0)costPaid=paid;
                ExpectCampaign(paid==costPaid && city.At(plot.x,plot.z).net>=0,"Shared construction bills or roads");
                int stock=city.data.goods[1];
                ExpectCampaign(city.Deliver(1,1)==1 && city.data.goods[1]==stock+1,"Shared price or delivery");
                city.Order(-1,tile);
                city.StepCompanies(1f/30);
            }
            ExpectCampaign(control.Employed==coast.Employed && control.data.companies.Zip(coast.data.companies,
                (a,b)=>a.tx==b.tx && a.tz==b.tz && a.x==b.x && a.z==b.z).All(equal=>equal),"Shared company orders");
            Vector2? reference=null;double duration=0;
            foreach(int fps in new[]{60,120,144,237}){
                StartCity(ReadCandidate(campaignSaves["bargain-kept"]),false);
                var company=sim.data.companies.First();
                Vector2 start=new Vector2(company.x,company.z);
                paused=true;AdvanceCityTime(.25f);paused=false;
                ExpectCampaign(new Vector2(company.x,company.z)==start,"Paused company");
                double initial=sim.CityMonths;
                for(int n=0;n<fps*24;n++)AdvanceCityTime(1f/fps);
                AdvanceCityTime(.00001f);
                var position=new Vector2(company.x,company.z);
                if(!reference.HasValue){reference=position;duration=sim.CityMonths-initial;}
                ExpectCampaign(sim.CoastalBattle && Math.Abs(sim.CityMonths-initial-duration)<.0001 &&
                    Vector2.Distance(reference.Value,position)<.04f,"Frame pacing "+fps);
            }
            return "Seven Greek campaigns, the four city modes and equivalent deliveries and orders passed. Matched 24 seconds of city time at 60, 120, 144 and 237 updates/second.";
        });
    }

    IEnumerator TestCampaignFrameRates(Report report){
        var results=new System.Collections.Generic.List<string>();
        int original=Application.targetFrameRate;
        bool passed=true;
        double? referenceSpeed=null;
        foreach(int cap in new[]{60,120,144,-1}){
            Application.targetFrameRate=cap;
            StartCity(ReadCandidate(campaignSaves["bargain-kept"]),false);
            paused=true;
            double initial=sim.CityMonths;
            var troop=sim.data.companies.First();
            Vector2 start=new Vector2(troop.x,troop.z);
            for(int f=0;f<4;f++)yield return null;
            passed &= sim.CityMonths==initial && start==new Vector2(troop.x,troop.z);
            paused=false;
            int rendered=0;
            double elapsed=0,wall=0;
            while(elapsed<1){
                yield return null;
                wall+=Time.unscaledDeltaTime;
                elapsed+=Math.Min(.1f,Time.unscaledDeltaTime);
                rendered++;
            }
            paused=true;
            double citySeconds=(sim.CityMonths-initial)*8;
            double speed=Vector2.Distance(start,new Vector2(troop.x,troop.z))/citySeconds;
            if(!referenceSpeed.HasValue)referenceSpeed=speed;
            passed &= Math.Abs(citySeconds-elapsed)<.005 && speed>0 && Math.Abs(referenceSpeed.Value-speed)<.10 &&
                Math.Abs(sim.ProgressRecord.deadline-sim.CityMonths-(3-citySeconds/8))<.0001;
            results.Add((cap<0?"uncapped":cap.ToString())+" setting, "+(rendered/wall).ToString("0.0")+" fps and "+speed.ToString("0.00")+" tiles/s");
        }
        Application.targetFrameRate=original;
        report.steps.Add(new TestStep("rendered campaign frame pacing",passed,string.Join(" · ",results)));
    }

    IEnumerator TestDefeatInterface(Report report){
        StartCity(ReadCandidate(coastalBattleSave),false);
        bool ok=SaveGame();
        var bytes=File.ReadAllBytes(savePath);
        foreach(string loss in new[]{sackedHarbor,lostDefenders}){
            StartCity(ReadCandidate(loss),false);
            yield return ClickCampaignButton("Restart The Coastal Watch");
            ok &= sim.Adventure?.id=="coastal-watch" && sim.data.episode==0 && !sim.Defeated && bytes.SequenceEqual(File.ReadAllBytes(savePath));
            StartCity(ReadCandidate(loss),false);
            yield return ClickCampaignButton("Return to saved city");
            ok &= sim.CoastalBattle && bytes.SequenceEqual(File.ReadAllBytes(savePath));
        }
        string realPath=savePath;
        try{
            StartCity(ReadCandidate(sackedHarbor),false);
            savePath=Path.Combine(Path.GetDirectoryName(realPath),"absent.json");
            yield return ClickCampaignButton("Return to saved city");
            ok &= sim.Defeated && fileMessage.Contains("no saved city");
        }finally{savePath=realPath;RefreshSaveAvailability();}
        report.steps.Add(new TestStep("rendered defeat recovery",ok,"Used both buttons after each defeat. An empty slot explained the missing city."));
    }

    IEnumerator TestCampaignViews(Report report){
        if(!campaignSaves.ContainsKey("combat"))yield break;
        int width=Screen.width,height=Screen.height;
        bool fullscreen=Screen.fullScreen;
        foreach(bool full in new[]{false,true}){
            Screen.SetResolution(full?Screen.currentResolution.width:960,full?Screen.currentResolution.height:640,full);
            for(int i=0;i<5;i++)yield return null;
            StartCity(ReadCandidate(campaignSaves["combat"]),false);
            page="";paused=true;view.center=sim.Adventure.layout.target;
            string size=full?"fullscreen":"window";
            yield return CaptureCampaignFrame("coastal-companies-"+size);
            page="adventure";yield return CaptureCampaignFrame("coastal-ledger-"+size);
            StartCity(sim.Adventure.NewCity("Normal"),true);
            page="";Choose("house");
            var plot=sim.Adventure.layout.expansion[0];
            Act(new Vector2Int(plot.x,plot.z));
            view.center=new Vector2(plot.x,plot.z);
            yield return CaptureCampaignFrame("coastal-placement-"+size);
            StartCity(CampaignCatalogue.Current.adventures.First(a=>a.id=="broken-route").NewCity("Normal"),true);
            sim.OpenRoute("alashiya");sim.OrderTrade("alashiya",6,true,110);
            var port=sim.data.sites.First(s=>s.key=="trade");Inspect(new Vector2Int(port.x,port.z));
            yield return CaptureCampaignFrame("argolid-delivery-"+size);
        }
        Screen.SetResolution(width,height,fullscreen);
        report.steps.Add(new TestStep("campaign viewing sizes",true,"Captured placement, delivery, ledger and the labeled battle at both viewing sizes."));
    }

    void TestCampaignFounding(Report report) {
        var catalogue = CampaignCatalogue.Current;
        bool counts = catalogue.greek[0].episodes.Length == 7 && catalogue.greek[maps.Single(m => m.adventure=="food").id].episodes.Length == 1;
        foreach (var adventure in catalogue.adventures) {
            var expectedTargets=adventure.id=="broken-route" ? new[]{1,1,1,1,1,1,4,4}:new[]{40,1,1,20,60,4,1,60,4};
            counts &= adventure.episodes.SelectMany(ch=>ch.goals.Select(g=>g.target)).SequenceEqual(expectedTargets);
            var copy = JsonUtility.FromJson<CampaignCatalogue>(JsonUtility.ToJson(catalogue));
            var changed = copy.adventures.Single(a => a.id == adventure.id);
            Array.Resize(ref changed.episodes, adventure.id=="coastal-watch" ? 4 : 2);
            try { copy.Validate(); counts=false; } catch (InvalidDataException) { }
        }
        StartCity(new CitySave(),true);
        SaveGame();
        var bytes = File.ReadAllBytes(savePath);
        var original = sim;
        var center = view.center;
        OpenFounding();
        SelectCampaign("broken-route");
        CommitFounding();
        bool confirmation = startNewConfirm && sim == original;
        SelectCampaign("coastal-watch");
        confirmation &= !startNewConfirm;
        ClosePanel();
        confirmation &= page=="menu" && sim==original && center==view.center;
        bool starts = true;
        foreach (var a in catalogue.adventures) {
            atTitle=true;
            OpenFounding();
            SelectCampaign(a.id);
            difficulty=a.id=="broken-route"?"Normal":"Easy";
            CommitFounding();
            starts &= sim.Adventure == a && page=="adventure" && sim.data.difficulty==difficulty &&
                sim.data.sites.All(s => s.net>=0) && sim.GoalName.Length>0 && sim.Population>0;
        }
        OpenFounding(); SelectCampaign("broken-route"); CommitFounding(); CommitFounding();
        bool restored = sim.Adventure.id=="broken-route" && bytes.SequenceEqual(File.ReadAllBytes(savePath)) && LoadGame() && sim.data.map==-1;
        report.steps.Add(new TestStep("campaign founding",counts && confirmation && starts && restored,
            $"Imported and authored episode counts: {counts}. Cancel and row change: {confirmation}. Both title starts: {starts}. Greek save restored: {restored}."));
    }
}
#endif
