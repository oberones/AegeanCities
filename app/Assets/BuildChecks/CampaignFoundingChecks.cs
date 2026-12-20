#if AEGEAN_BUILD_CHECK
using System;
using System.IO;
using System.Collections;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    static SequenceEpisode FoundationEpisode() {
        var layout = CampaignCatalogue.Read<CampaignLayout>("Layouts/FiveCups");
        return new SequenceEpisode {
            id = "fixture-feast", campaignId = "fixture-campaign", order = 1, title = "Founding trial",
            landscapeId = layout.landscapeId, landscapeRevision = layout.landscapeRevision,
            layoutId = layout.id, layout = layout,
            buildings = layout.sites.Concat(layout.expansion).Select(p => p.key).Append("road").Distinct().ToArray(),
            objectives = new[] { new EpisodeObjective {
                id = "millers-meal", good = "Wheat", unit = "load", quantity = 1,
                sources = new[] { "grain" }, recipients = new[] { "miller" },
                condition = "receipt", remedy = "Connect the streets", finish = "The miller ate."
            }},
            events = new[] { new EpisodeEvent { id = "bell", actor = "Maira", place = "grain",
                trigger = "clock", tick = 1, sign = "The feast bell rings." } }
        };
    }
    void TestEpisodeOpening(Report report) {
        CampaignCheck(report,"episode opening and delivery",() => {
            var episode = FoundationEpisode();
            CampaignCatalogue.ValidateOpening(episode);
            var start = new StartDefinition { id = "fixture", mode = "campaign", difficulties = RulesFile.Difficulties };
            start = start.ForEpisode(episode);
            var state = start.NewCity("Normal");
            var city = new CitySimulation(state,true,start);
            int wheat = city.data.goods[0];
            ExpectCampaign(city.DispatchEpisodeOrder("basket","porter","grain","miller","Wheat",1),"Dispatch from stocked granary");
            city.Walk(1f/30);
            ExpectCampaign(state.run.active.elapsed == 1 && state.run.active.events.Contains("bell"),"Opening bell");
            var restored = new CitySimulation(JsonUtility.FromJson<CitySave>(JsonUtility.ToJson(state)),false,start);
            var attempt = restored.data.run.active;
            ExpectCampaign(attempt.orders.Single().travelTicks > 0,"Restore carrier between cells");
            for (int i = 0; i < 240; i++) restored.Walk(1f/30);
            ExpectCampaign(restored.data.goods[0] == wheat-1 && attempt.receipts.Count == 1 &&
                attempt.receipts[0].recipient == "miller" && attempt.fulfilled.Contains("millers-meal") &&
                !restored.DispatchEpisodeOrder("basket","porter","grain","miller","Wheat",1),"Exactly one household delivery");
            ExpectCampaign(restored.DispatchEpisodeOrder("court-basket","carter","grain","court","Wheat",1) &&
                restored.SetCorridorClosed("ramp",true),"Close the ramp after loading");
            for (int i = 0; i < 240; i++) restored.Walk(1f/30);
            var waiting = attempt.orders.Last();
            ExpectCampaign(waiting.phase == "blocked" && attempt.receipts.Count == 1,"Closed ramp retained the load");
            ExpectCampaign(restored.SetCorridorClosed("ramp",false),"Reopen the ramp");
            for (int i = 0; i < 400; i++) restored.Walk(1f/30);
            ExpectCampaign(waiting.phase == "delivered" && attempt.receipts.Count == 2,"Court received the original load");
            ExpectCampaign(!restored.Place("clear",26,29,false,out _),"Protected court footprint");
            ExpectCampaign(restored.DispatchEpisodeOrder("third-basket","carter","grain","weaver","Wheat",1) &&
                restored.Place("clear",14,18,false,out _),"Demolish the destination after departure");
            restored.Walk(1f/30);
            ExpectCampaign(attempt.orders.Last().phase == "blocked" && restored.RedirectEpisodeOrder("third-basket","herder"),
                "Redirect a stranded basket to a surviving household");
            for (int i = 0; i < 240; i++) restored.Walk(1f/30);
            ExpectCampaign(attempt.receipts.Count == 3 && attempt.receipts.Last().recipient == "herder" &&
                restored.data.goods[0] == wheat-3,"Three withdrawals for three deliveries");
            return "Resumed a loaded porter, reopened a blocked ramp and redirected a stranded basket without losing cargo.";
        });
    }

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
        yield return ClickCampaignButton("Mycenaeans");
        bool locks = true;
        foreach (var campaign in catalogue.campaigns.Skip(1)) {
            yield return ClickCampaignButton(campaign.title);
            yield return FindCampaignButton("Start episode");
            locks &= previewCampaign == campaign.id && !checkButtonEnabled &&
                LockReason(campaign).Contains(catalogue.Campaign(campaign.preceding).title);
            yield return ClickCampaignButton("Back");
        }
        yield return ClickCampaignButton(catalogue.campaigns[0].title);
        bool levels = true;
        foreach (var level in RulesFile.Difficulties) {
            yield return ClickCampaignButton(level == "VeryEasy" ? "Very easy" : level);
            levels &= difficulty == level;
        }
        yield return ClickCampaignButton("Normal");
        yield return ClickCampaignButton("Start episode");
        var live = sim;
        bool first = !atTitle && sim.Start.episode?.id == "five-cups" && sim.data.year == 1200 && sim.data.difficulty == "Normal";
        string before = File.ReadAllText(savePath);
        page = "";
        OpenFounding();
        yield return ClickCampaignButton("Campaigns");
        yield return ClickCampaignButton("Mycenaeans");
        yield return ClickCampaignButton(catalogue.campaigns[0].title);
        yield return ClickCampaignButton("Start episode");
        bool prompted = startNewConfirm && sim == live;
        yield return ClickCampaignButton("Back");
        yield return ClickCampaignButton("Close");
        bool cancelled = sim == live && before == File.ReadAllText(savePath);
        report.steps.Add(new TestStep("Mycenaean campaign entry", empty && locks && levels && first && prompted && cancelled &&
            catalogue.starts.Count(s => s.mode == "campaign") == 1,"Both lock reasons, five difficulties, founding and replacement cancellation."));
        RememberCampaign(sequence.startId+"-town");
        CampaignCheck(report,"six episode openings",() => {
            catalogue.ValidateSequence();
            foreach (var episode in catalogue.episodes) {
                var start = catalogue.Start(sequence.startId).ForEpisode(episode);
                foreach (var variant in (episode.id == "place-at-table" ? new[]{"quay","beach"} : new[]{""})) {
                    var state = start.NewCity("Normal");
                    state.run.entry.departure = variant;
                    var town = new CitySimulation(state,true,start);
                    ExpectCampaign(town.Population > 0 && town.roads > 0 && town.data.layoutId == episode.layout.id,episode.id);
                    if (variant.Length == 0) continue;
                    foreach (var approach in episode.layout.corridors.Where(c => !string.IsNullOrEmpty(c.variant)))
                        ExpectCampaign(approach.cells.All(p => town.OpenRoad(p.x,p.y) == (approach.variant == variant)),approach.id);
                }
            }
            return "Founded six layouts, including both inherited approaches to lower Tiryns.";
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

    IEnumerator TestStandaloneViews(Report report) {
        if (Application.platform != RuntimePlatform.OSXPlayer) yield break;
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
                // The macOS work area can be shorter than a supported fullscreen preset.
                Screen.SetResolution(size.x,size.y,FullScreenMode.FullScreenWindow);
                for (int i=0;i<120 && (Screen.width!=size.x || Screen.height!=size.y);i++) yield return null;
            }
            if (Screen.width!=size.x || Screen.height!=size.y) {
                failures.Add($"Requested {size.x}x{size.y}, got {Screen.width}x{Screen.height}");
                continue;
            }
            if (mode==FullScreenMode.FullScreenWindow && !Screen.fullScreen) failures.Add("Fullscreen at "+size);
            foreach (string panel in new[]{"welcome","new","town","adventure","history","ledger"}) {
                atTitle=panel=="welcome" || panel=="new";
                if (panel == "new") {
                    OpenFounding();
                    foundingStep="preview"; previewCampaign=catalogue.campaigns[0].id;
                } else if (panel=="history") OpenHistoricalNote("five-cups");
                else page=panel=="town" ? "" : panel;
                paused=true;
                yield return null;
                yield return new WaitForEndOfFrame();
                var frame=ScreenCapture.CaptureScreenshotAsTexture();
                Write(Path.Combine(directory,$"{size.x}x{size.y}-{panel}.png"),frame.EncodeToPNG());
                Destroy(frame);
            }
            page="adventure"; atTitle=false;
            yield return ClickCampaignButton("Decline Hera’s vow");
            PlantFeastWheat();
            page="adventure";
            yield return ClickCampaignButton("Send wheat to the feast");
            if (!sim.FeastCartMoving) failures.Add("Feast dispatch at "+size);
            page=""; tool="house"; rotated=false;
            var plot=sim.Start.layout.expansion.First(p=>p.key=="house");
            Act(new Vector2Int(plot.x,plot.z)); tool="";
            if (sim.At(plot.x,plot.z)?.key!="house") failures.Add("House placement at "+size);
            var shop=sim.data.sites.First(b=>b.key=="granary");
            var center=shop.Center;
            var screen=cam.WorldToScreenPoint(new Vector3(center.x,sim.land.Y(shop.x,shop.z),center.y));
            Inspect(view.Pick(screen));
            if (selected!=shop) failures.Add($"Feast granary picking at {size.x}x{size.y}");
            if (catalogue.Stage == "ga") {
                StartCity(catalogue.Start("kallipolis").NewCity("Normal"),true);
                page="";
                paused=true;
                yield return null;
                yield return new WaitForEndOfFrame();
                var frame=ScreenCapture.CaptureScreenshotAsTexture();
                Write(Path.Combine(CheckEvidenceDirectory,"nameplates",$"{size.x}x{size.y}-harbor.png"),frame.EncodeToPNG());
                Destroy(frame);
            }
        }
        atTitle=false;
        page="";
        paused=false;
        Screen.SetResolution(original.x,original.y,originalMode);
        report.steps.Add(new TestStep("Standalone views and inspection",failures.Count==0,
            failures.Count==0 ? "Captured the campaign preview, historical note and city panels at four supported sizes including fullscreen; dispatched a meal, placed a home and picked the granary at each size." : string.Join(", ",failures)));
    }

    IEnumerator TestSimulationRateAcrossRenderTargets(Report report) {
        var samples = new System.Collections.Generic.List<double>();
        var rates = new System.Collections.Generic.List<double>();
        var details = new System.Collections.Generic.List<string>();
        var old = Application.targetFrameRate;
        string snapshot = campaignSaves["coast-warning"];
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
