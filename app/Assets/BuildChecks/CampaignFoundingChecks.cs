#if AEGEAN_BUILD_CHECK
using System;
using System.IO;
using System.Collections;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    string checkButton;
    Vector2? checkButtonCenter;
    bool checkButtonEnabled;
    IEnumerator FindCampaignButton(string label) {
        checkButton=label;
        checkButtonCenter=null;
        checkButtonEnabled=false;
        yield return null;
        yield return new WaitForEndOfFrame();
        checkButton=null;
    }
    IEnumerator ClickCampaignButton(string label) {
        yield return FindCampaignButton(label);
        if(!checkButtonCenter.HasValue){Debug.LogWarning("Missing test button "+label);yield break;}
        foreach(var type in new[]{EventType.MouseDown,EventType.MouseUp}){
            testPointerEvent=new Event {type=type, mousePosition=checkButtonCenter.Value, button=0, clickCount=1};
            yield return new WaitForEndOfFrame();
        }
        yield return null;
    }
    Event testPointerEvent;
    void DrawTestPointerEvent() {
        var original = Event.current;
        Event.current = testPointerEvent;
        testPointerEvent = null;
        try { DrawInterface(); } finally { Event.current = original; }
    }

    IEnumerator TestFoundingInterface(Report report) {
        var catalogue = CampaignCatalogue.Current;
        var sequence = catalogue.sequence;
        yield return ClickCampaignButton("Load Saved Game");
        bool empty = atTitle && checkButtonCenter.HasValue && !checkButtonEnabled;
        yield return ClickCampaignButton("New Game");
        yield return ClickCampaignButton("Campaigns");
        yield return ClickCampaignButton(sequence.name);
        bool locks = true;
        foreach (var campaign in catalogue.campaigns.Skip(1)) {
            yield return ClickCampaignButton(campaign.order+"   "+campaign.title+"    ·    Locked");
            yield return FindCampaignButton("Start episode");
            locks &= previewCampaign == campaign.id && !checkButtonEnabled &&
                LockReason(campaign).Contains(catalogue.Campaign(campaign.preceding).title);
            yield return ClickCampaignButton("Back");
        }
        yield return ClickCampaignButton("1   Meet the Gods    ·    New campaign");
        bool levels = true;
        foreach (var level in RulesFile.Difficulties) {
            yield return ClickCampaignButton(level == "VeryEasy" ? "Very easy" : level);
            levels &= difficulty == level;
        }
        yield return ClickCampaignButton("Normal");
        yield return ClickCampaignButton("Start episode");
        var live = sim;
        bool first = !atTitle && sim.Start.episode?.id == "cadmus" && sim.data.landscapeId == "Thebes" && sim.data.difficulty == "Normal";
        string before = File.ReadAllText(savePath);
        page = "";
        OpenFounding();
        yield return ClickCampaignButton("Campaigns");
        yield return ClickCampaignButton(sequence.name);
        yield return ClickCampaignButton("1   Meet the Gods    ·    New campaign");
        yield return ClickCampaignButton("Start episode");
        bool prompted = startNewConfirm && sim == live;
        yield return ClickCampaignButton("Back");
        yield return ClickCampaignButton("Close");
        bool cancelled = sim == live && before == File.ReadAllText(savePath);
        report.steps.Add(new TestStep("Mycenaean campaign entry", empty && locks && levels && first && prompted && cancelled &&
            catalogue.starts.Count(s => s.mode == "campaign") == 1,"Six chapter locks, five difficulties, founding and replacement cancellation."));
        RememberCampaign(sequence.startId+"-town");
        CampaignCheck(report,"Grand campaign maps",()=>{
            catalogue.ValidateSequence();
            ExpectCampaign(catalogue.campaigns.Length==7 && catalogue.episodes.Length==14 &&
                catalogue.episodes.Select(e=>e.landscapeId).Distinct().Count()==11,"Roster");
            foreach (var episode in catalogue.episodes) {
                var start=catalogue.Start(sequence.startId).ForEpisode(episode);
                var city=new CitySimulation(start.NewCity("Normal"),true,start);
                ExpectCampaign(city.Population>0 && city.roads>0 && city.data.sites.All(s=>s.net>=0),episode.id);
                ExpectCampaign(episode.objectives.All(g=>string.IsNullOrEmpty(g.target) || g.condition=="building" ||
                    Ports.ContainsKey(g.target)),episode.id+" regional target");
            }
            return "Seven chapters, fourteen episodes and eleven connected settlements.";
        });
        foreach (var entry in catalogue.starts.Where(s => s.mode != "campaign")) {
            atTitle=true;page="welcome";
            if (entry.mode == "tutorial") yield return ClickCampaignButton("Tutorial");
            else {
                yield return ClickCampaignButton("New Game");
                yield return ClickCampaignButton("Free Play");
                yield return ClickCampaignButton(entry.title);
                yield return ClickCampaignButton("Found City");
            }
            report.steps.Add(new TestStep("found "+entry.id,!atTitle && sim.Start.id == entry.id && sim.data.run == null,
                "Entered the independent town from the title."));
            RememberCampaign(entry.id+"-town");
        }

        // Exercise backup-only availability and recovery through the title button.
        string previousSlot = savePath;
        var priorObservation = (observedPath,observedRevision);
        try {
            savePath = Path.Combine(Path.GetDirectoryName(previousSlot),"menu-recovery.json");
            File.WriteAllText(savePath + ".bak",CaptureCheckpoint());
            int expectedCoins = sim.data.coins;
            atTitle = true;
            page = "welcome";
            RefreshSaveAvailability();
            yield return ClickCampaignButton("Load Saved Game");
            bool backupOnly = checkButtonEnabled && !atTitle && sim.data.coins == expectedCoins;
            File.WriteAllText(savePath,"damaged");
            atTitle = true;
            page = "welcome";
            RefreshSaveAvailability();
            yield return ClickCampaignButton("Load Saved Game");
            report.steps.Add(new TestStep("load backup from the title",backupOnly && !atTitle && sim.data.coins == expectedCoins,
                "The title reopened the backup both on its own and alongside a damaged primary."));
        } finally {
            savePath = previousSlot;
            (observedPath,observedRevision) = priorObservation;
            RefreshSaveAvailability();
        }
    }

    IEnumerator TestChapterViews(Report report) {
        var catalogue=CampaignCatalogue.Current;
        var maps=catalogue.episodes.GroupBy(e=>e.landscapeId).Select(g=>g.First()).ToArray();
        var directory=Path.Combine(CheckEvidenceDirectory,"chapters");
        foreach (var episode in maps) {
            var start=catalogue.Start(catalogue.sequence.startId).ForEpisode(episode);
            var city=new CitySimulation(start.NewCity("Normal"),true,start);
            if (episode.id=="horse" && campaignSaves.ContainsKey("victory")) {
                city=new CitySimulation(ReadCandidate(campaignSaves["victory"]),false);
            }
            InstallCity(city,true);
            paused=true;
            page="";
            tool="";
            yield return null;
            yield return new WaitForEndOfFrame();
            var image=ScreenCapture.CaptureScreenshotAsTexture();
            Write(Path.Combine(directory,episode.landscapeId+".png"),image.EncodeToPNG());
            Destroy(image);
        }
        report.steps.Add(new TestStep("Chapter views",maps.Length==11,"Captured each home, colony and military foothold."));
        paused=false;
    }

    IEnumerator TestGuideViews(string directory, System.Collections.Generic.List<string> failures) {
        yield return ClickCampaignButton("City ledger");
        yield return ClickCampaignButton("Kallipolis guide");
        if (page != "guide") { failures.Add("Open Kallipolis guide"); yield break; }
        paused=false;
        int clock=sim.clock;
        AdvanceCityTime(1f);
        if (clock!=sim.clock) failures.Add("Guide did not pause");
        paused=true;
        string before=JsonUtility.ToJson(sim.data);
        foreach (var district in Districts) {
            yield return ClickCampaignButton(district.name);
            if (Districts[guideDistrict].name!=district.name) failures.Add(district.name);
            string key=district.sites[0];
            foreach (string example in district.sites)
                if (GuideExample(example)==null) failures.Add("Missing "+example);
            if (key=="drama" && GuideExample("house")?.CulturalServices!=2) failures.Add("Festival home visits");
            if (key=="hall" && GuideExample("house")?.philosophy==0) failures.Add("Agora teaching");
            if (key=="drama" || key=="hall" || key=="fish") yield return GuideShot(directory,key+"-guide");
            yield return ClickCampaignButton("Locate "+sim.rules[key].label.ToLowerInvariant());
            if (page!="inspect" || selected?.key!=key || view.center!=selected.Center) {
                failures.Add("Inspect "+key);
                yield break;
            }
            yield return GuideShot(directory,key);
            yield return ClickCampaignButton("Back to guide");
            if (page!="guide" || Districts[guideDistrict].name!=district.name) failures.Add("Return to "+district.name);
        }
        if (before!=JsonUtility.ToJson(sim.data)) failures.Add("Guide edited the city");
        yield return ClickCampaignButton("Palace Quarter");
        yield return ClickCampaignButton("Locate palace");
        yield return ClickCampaignButton("Muster defenders");
        var companies=sim.data.companies;
        if (!new[]{"Horseman","Hoplite","Rabble"}.All(kind=>companies.Any(c=>c.kind==kind)) ||
            companies.Any(c=>sim.At((int)c.tx,(int)c.tz) is Site s && !s.Road)) failures.Add("Palace parade ground");
        for (int i=0;i<240;i++) sim.StepCompanies(1f/30);
        yield return GuideShot(directory,"muster");
        sim.Order(-1,new Vector2Int(40,29));
        if (companies.Any(c=>c.tx!=40 || c.tz!=29)) failures.Add("Company orders");
        sim.Order(-1,Vector2Int.zero,true);
        if (companies.Any(c=>!c.home)) failures.Add("Return to palace");
    }

    IEnumerator GuideShot(string directory,string name) {
        yield return null;
        yield return new WaitForEndOfFrame();
        var frame=ScreenCapture.CaptureScreenshotAsTexture();
        Write(Path.Combine(directory,"kallipolis",name+".png"),frame.EncodeToPNG());
        Destroy(frame);
    }

    IEnumerator TestStandaloneViews(Report report) {
        var original = new Vector2Int(Screen.width,Screen.height);
        var originalMode = Screen.fullScreenMode;
        var directory = Path.Combine(CheckEvidenceDirectory,"views");
        var failures = new System.Collections.Generic.List<string>();
        var catalogue = CampaignCatalogue.Current;
        foreach (var size in new[]{new Vector2Int(1280,720),new Vector2Int(1600,960),
                                   new Vector2Int(1920,1080),new Vector2Int(2560,1440)}) {
            StartCity(catalogue.Start("mycenaean").NewCity("Normal"),true);
            var mode=size.x==2560 ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
            Screen.SetResolution(size.x,size.y,mode);
            for (int i=0;i<30 && (Screen.width!=size.x || Screen.height!=size.y || Screen.fullScreenMode!=mode);i++) yield return null;
            if (Screen.width!=size.x || Screen.height!=size.y) {
                // The desktop work area can be shorter than a supported fullscreen preset.
                Screen.SetResolution(size.x,size.y,FullScreenMode.FullScreenWindow);
                for (int i=0;i<120 && (Screen.width!=size.x || Screen.height!=size.y);i++) yield return null;
            }
            if (Screen.width!=size.x || Screen.height!=size.y) {
                failures.Add($"Requested {size.x}x{size.y}, got {Screen.width}x{Screen.height}");
                continue;
            }
            if (mode==FullScreenMode.FullScreenWindow && !Screen.fullScreen) failures.Add("Fullscreen at "+size);
            foreach (string panel in new[]{"welcome","new","town","adventure","world","history","ledger"}) {
                atTitle=panel=="welcome" || panel=="new";
                if (panel == "new") {
                    OpenFounding();
                    foundingStep="preview"; previewCampaign=catalogue.campaigns[0].id;
                }
                else page=panel=="town" ? "" : panel;
                paused=true;
                yield return null;
                yield return new WaitForEndOfFrame();
                var frame=ScreenCapture.CaptureScreenshotAsTexture();
                Write(Path.Combine(directory,$"{size.x}x{size.y}-{panel}.png"),frame.EncodeToPNG());
                Destroy(frame);
            }
            page="adventure"; atTitle=false;
            yield return ClickCampaignButton("Aegean map");
            if (page!="world") failures.Add("Open map at "+size);
            yield return ClickCampaignButton("Campaign panel");
            if (page!="adventure") failures.Add("Return to orders at "+size);
            page=""; tool="house"; rotated=false;
            var plot=sim.Start.layout.expansion.First(p=>p.key=="house");
            Act(new Vector2Int(plot.x,plot.z)); tool="";
            if (sim.At(plot.x,plot.z)?.key!="house") failures.Add("House placement at "+size);
            var shop=sim.data.sites.First(b=>b.key=="granary");
            var center=shop.Center;
            var screen=cam.WorldToScreenPoint(new Vector3(center.x,sim.land.Y(shop.x,shop.z),center.y));
            Inspect(view.Pick(screen));
            if (selected!=shop) failures.Add($"Theban granary picking at {size.x}x{size.y}");
            if (catalogue.Stage == "ga") {
                StartCity(catalogue.Start("kallipolis").NewCity("Normal"),true);
                page="";
                paused=true;
                yield return null;
                yield return new WaitForEndOfFrame();
                var frame=ScreenCapture.CaptureScreenshotAsTexture();
                Write(Path.Combine(CheckEvidenceDirectory,"nameplates",$"{size.x}x{size.y}-harbor.png"),frame.EncodeToPNG());
                Destroy(frame);
                if (size.x==1280) yield return TestGuideViews(directory,failures);
            }
        }
        atTitle=false;
        page="";
        paused=false;
        Screen.SetResolution(original.x,original.y,originalMode);
        report.steps.Add(new TestStep("Standalone views and inspection",failures.Count==0,
            failures.Count==0 ? "Captured the campaign preview, regional map and city panels at four supported sizes including fullscreen; switched views, placed a home and picked the granary at each size." : string.Join(", ",failures)));
    }

    IEnumerator TestSimulationRateAcrossRenderTargets(Report report) {
        var samples = new System.Collections.Generic.List<double>();
        var rates = new System.Collections.Generic.List<double>();
        var details = new System.Collections.Generic.List<string>();
        var old = Application.targetFrameRate;
        string snapshot = campaignSaves["mycenaean-town"];
        foreach (int cap in new[]{24,60}) {
            Application.targetFrameRate = cap;
            StartCity(ReadCandidate(snapshot),false);
            paused=true; page="";
            for(int i=0;i<5;i++) yield return null;
            var clock = System.Diagnostics.Stopwatch.StartNew();
            double before = sim.CityMonths;
            int frames=0;
            paused=false;
            do { yield return null; frames++; } while(clock.Elapsed.TotalSeconds < 10);
            paused=true;
            double wall=clock.Elapsed.TotalSeconds;
            double fps=frames/wall, rate=(sim.CityMonths-before)/wall;
            samples.Add(fps); rates.Add(rate);
            details.Add($"{cap} requested, {fps:F2} fps, {rate:F5} months per wall second over {wall:F3}s");
        }
        Application.targetFrameRate=old;
        bool pass = Math.Abs(samples[0]-samples[1])>1 && rates.Min()>0 && rates.Max()/rates.Min()<=1.02;
        report.steps.Add(new TestStep("TestSimulationRateAcrossRenderTargets",pass,string.Join("; ",details)));
    }
}
#endif
