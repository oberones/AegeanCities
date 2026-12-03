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
        yield return ClickCampaignButton("Load Saved Game");
        bool emptySlot = checkButtonCenter.HasValue && !checkButtonEnabled && atTitle && page == "welcome";
        yield return ClickCampaignButton("New Game");
        bool defaults = page == "new" && foundingCampaign == "broken-route" && difficulty == "Normal";
        // A longer catalogue exercises scrolling even when all four public starts fit.
        foundingFreePlay = Enumerable.Repeat(new StartDefinition {title="Scroll test city"},12).ToArray();
        yield return FindCampaignButton("Found City");
        Vector2? footerPosition = checkButtonCenter;
        yield return FindCampaignButton("Normal");
        Vector2? difficultyPosition = checkButtonCenter;
        yield return ClickCampaignButton(foundingStories[0].title);
        if (checkButtonCenter.HasValue) {
            testPointerEvent = new Event {type=EventType.ScrollWheel, mousePosition=checkButtonCenter.Value, delta=new Vector2(0,5)};
            yield return new WaitForEndOfFrame();
            yield return null;
        }
        bool scrolled = foundingFirstRow > 0;
        yield return ClickCampaignButton("Hard");
        yield return ClickCampaignButton("Normal");
        bool fixedDifficulty = difficultyPosition.HasValue && checkButtonCenter == difficultyPosition && difficulty == "Normal";
        yield return FindCampaignButton("Found City");
        bool fixedFooter = footerPosition.HasValue && checkButtonCenter == footerPosition;
        yield return ClickCampaignButton("Close");
        report.steps.Add(new TestStep("title with an empty save slot",emptySlot && defaults && page == "welcome",
            $"Empty slot disabled {emptySlot}, default campaign and difficulty {defaults}, returned to title {page == "welcome"}."));
        report.steps.Add(new TestStep("independent founding list scroll",scrolled && fixedDifficulty && fixedFooter,
            $"Overflowing list scrolled {scrolled}, fixed difficulty {fixedDifficulty}, fixed footer {fixedFooter}."));

        foreach (var entry in CampaignCatalogue.Current.starts) {
            atTitle = true;
            page = "welcome";
            string previousSave = File.Exists(savePath) ? File.ReadAllText(savePath) : null;
            bool tutorial = entry.mode == "tutorial";
            string level = tutorial ? "Normal" : "Hard";
            bool preview = true;
            if (tutorial) {
                yield return ClickCampaignButton("Tutorial");
            } else {
                yield return ClickCampaignButton("New Game");
                yield return ClickCampaignButton(level);
                yield return ClickCampaignButton(entry.title);
                preview = page == "new" && foundingCampaign == entry.id && difficulty == level;
                yield return ClickCampaignButton("Found City");
            }
            var original = sim;
            bool founded = !atTitle && sim.Start == entry && sim.data.difficulty == level &&
                (!tutorial || page == "adventure");
            bool untouched = previousSave == (File.Exists(savePath) ? File.ReadAllText(savePath) : null);
            bool saved = SaveGame();
            string disk = saved ? File.ReadAllText(savePath) : "";
            bool confirm = true, cancel = true, replaced = true;
            if (!tutorial) {
                sim.data.coins += 11;
                int liveCoins = sim.data.coins;
                yield return ClickCampaignButton("Menu");
                yield return ClickCampaignButton("Found a city");
                yield return ClickCampaignButton("Found City");
                confirm = startNewConfirm && sim == original;
                yield return ClickCampaignButton("Close");
                cancel = page == "menu" && sim == original && sim.data.coins == liveCoins && !startNewConfirm;
                yield return ClickCampaignButton("Found a city");
                yield return ClickCampaignButton("Found City");
                yield return ClickCampaignButton("Replace current city");
                replaced = sim != original && sim.Start == entry && sim.data.difficulty == level;
            }
            bool preserved = saved && disk == File.ReadAllText(savePath);
            var expansion = entry.layout.expansion.First(p => p.key == "house");
            bool housing = sim.Place("house",expansion.x,expansion.z,expansion.rotated,out _);
            var home = sim.At(expansion.x,expansion.z);
            if (housing && home.net < 0) {
                foreach (var tile in sim.Perimeter(home)) {
                    if (sim.Place("road",tile.x,tile.y,false,out _)) break;
                }
            }
            Inspect(new Vector2Int(expansion.x,expansion.z));
            var cart = sim.data.households.FirstOrDefault(t => t.homeX == expansion.x && t.homeZ == expansion.z);
            housing &= selected?.key == "house" && cart != null && cart.tiles.Count > 0 &&
                sim.land.arrivals.Any(a => sim.land.Index(a.x,a.y)==cart.tiles[0]);
            string outcome = tutorial ? $"Opened first lesson directly {founded}" :
                $"Selection {preview}, founded {founded}, confirmation {confirm}, cancel {cancel}, replacement {replaced}";
            report.steps.Add(new TestStep("found " + entry.id,preview && founded && untouched && confirm && cancel && replaced && preserved && housing,
                $"{outcome}, disk slot preserved {untouched && preserved}, arriving household {housing}."));
            RememberCampaign(entry.id + "-town");
        }

        // Exercise backup-only availability and recovery through the title button.
        string previousSlot = savePath;
        try {
            savePath = Path.Combine(Path.GetDirectoryName(previousSlot),"menu-recovery.json");
            File.WriteAllText(savePath + ".bak",CaptureCity());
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
            StartCity(catalogue.Start("broken-route").NewCity("Normal"),true);
            Screen.SetResolution(size.x,size.y,FullScreenMode.Windowed);
            for (int i=0;i<30 && (Screen.width!=size.x || Screen.height!=size.y);i++) yield return null;
            if (Screen.width!=size.x || Screen.height!=size.y) {
                // The macOS work area can be shorter than a supported fullscreen preset.
                Screen.SetResolution(size.x,size.y,FullScreenMode.FullScreenWindow);
                for (int i=0;i<120 && (Screen.width!=size.x || Screen.height!=size.y);i++) yield return null;
            }
            if (Screen.width!=size.x || Screen.height!=size.y) {
                failures.Add($"Requested {size.x}x{size.y}, got {Screen.width}x{Screen.height}");
                continue;
            }
            foreach (string panel in new[]{"welcome","new","town","adventure","ledger"}) {
                atTitle=panel=="welcome" || panel=="new";
                if (panel == "new") {
                    OpenFounding();
                    SelectCampaign("open-play");
                } else page=panel=="town" ? "" : panel;
                paused=true;
                yield return null;
                yield return new WaitForEndOfFrame();
                var frame=ScreenCapture.CaptureScreenshotAsTexture();
                Write(Path.Combine(directory,$"{size.x}x{size.y}-{panel}.png"),frame.EncodeToPNG());
                Destroy(frame);
            }
            var shop=sim.data.sites.First(b=>b.key=="trade");
            var center=shop.Center;
            var screen=cam.WorldToScreenPoint(new Vector3(center.x,sim.land.Y(shop.x,shop.z),center.y));
            Inspect(view.Pick(screen));
            if (selected!=shop) failures.Add($"Trading-post picking at {size.x}x{size.y}");
            if (catalogue.Stage == "ga") {
                StartCity(catalogue.Start("coastal-watch").NewCity("Normal"),true);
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
            failures.Count==0 ? "Captured the title, founding menu, town, objectives and ledger at all four supported sizes; picked the trading post at each size." : string.Join(", ",failures)));
    }

    IEnumerator TestSimulationRateAcrossRenderTargets(Report report) {
        var samples = new System.Collections.Generic.List<double>();
        var rates = new System.Collections.Generic.List<double>();
        var details = new System.Collections.Generic.List<string>();
        var old = Application.targetFrameRate;
        StartCity(CampaignCatalogue.Current.Start("broken-route").NewCity("Normal"),true);
        string snapshot = CaptureCity();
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
