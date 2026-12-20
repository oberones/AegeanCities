using System;
using System.IO;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    void RefreshSaveAvailability() {
        hasSave = File.Exists(savePath) || File.Exists(savePath + ".bak");
    }

    void ClosePanel() {
        if (page=="history") { page=noteReturn; return; }
        if (page=="places") { page="adventure"; return; }
        if (sim.Defeated) { page="defeat"; return; }
        if(page=="inspect"){selectedCharacter=null;selected=null;}
        fileMessage = "";
        if (page == "new") { startNewConfirm=false; page=atTitle ? "welcome" : "menu"; }
        else if (page == "quit" || page == "load") page = atTitle ? "welcome" : "menu";
        else page = atTitle ? "welcome" : "";
        drag = rightPressedOnMap = false;
    }

    void WelcomePanel() {
        float x = screenW - rail;
        Fill(new Rect(x, 0, rail, screenH), Paper);
        Fill(new Rect(x, 0, 3, screenH), Brass);
        float left = x + 20, width = rail - 40;
        float y = Mathf.Max(40, (screenH - 445) * .46f);
        Fill(new Rect(x + 3, 0, rail - 3, y + 115), Ink);
        Emblem(left, y, 49);
        T(new Rect(left, y + 52, width, 47), "Aegean Cities", 32, Bone, true);
        y += 138;
        if (B(new Rect(left, y, width, 39), "New Game", true)) OpenFounding();
        y += 46;
        bool titleEnabled = GUI.enabled;
        GUI.enabled = titleEnabled && hasSave;
        if (B(new Rect(left, y, width, 39), "Load Saved Game")) LoadGame();
        GUI.enabled = titleEnabled;
        y += 46;
        var tutorial = CampaignCatalogue.Current.starts.FirstOrDefault(start => start.mode == "tutorial");
        if (tutorial != null && B(new Rect(left, y, width, 39), "Tutorial"))
            StartCity(tutorial.NewCity("Normal"), true);
        y += 46;
        if (fileMessage.Length > 0)
            T(new Rect(left, y, width, 65), fileMessage, 13, Ink, false, false, TextAnchor.UpperLeft, true);
        if (B(new Rect(left, screenH - 58, width, 31), "Quit game")) QuitGame();
    }

    void RequestLoad() {
        RefreshSaveAvailability();
        fileMessage = "";
        if (hasSave) page = "load";
        else Say("Save a city first to load it here.");
    }

    string CaptureCity() {
        sim.data.version = CitySave.Schema;
        sim.data.cx = view.center.x;
        sim.data.cz = view.center.y;
        sim.data.zoom = view.zoom;
        sim.data.monthSeconds = Mathf.Min((float)tick,7.9999995f);
        sim.data.stepSeconds = Mathf.Min((float)walkDebt,.03333333f);
        return JsonUtility.ToJson(sim.data);
    }

    string observedPath, observedRevision;
    SequenceRun savedOverview;

    CitySimulation ValidGeneration(string path) {
        if (!File.Exists(path)) return null;
        try { return ReadValidatedCity(path); }
        catch (InvalidDataException) { return null; }
        catch (UnavailableCityContent) { return null; }
        catch (ArgumentException) { return null; }
        catch (InvalidOperationException) { return null; }
        catch (NullReferenceException) { return null; }
        catch (IndexOutOfRangeException) { return null; }
    }

    void ObserveSlot() {
        var valid = ValidGeneration(savePath) ?? ValidGeneration(savePath + ".bak");
        observedRevision = valid?.data.slotRevision;
        savedOverview = valid?.data.run;
        observedPath = savePath;
    }

    bool SaveGame() {
        var candidate = JsonUtility.FromJson<CitySave>(CaptureCity());
        if (!WriteCandidate(candidate)) return false;
        sim.data.slotRevision = candidate.slotRevision;
        page = "";
        Say("City saved.");
        return true;
    }

    bool WriteCandidate(CitySave candidate) {
        try {
            Directory.CreateDirectory(Path.GetDirectoryName(savePath));
            using (var slotLock = new FileStream(savePath + ".lock",FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.ReadWrite)) {
                slotLock.Lock(0,1);
                var primary = ValidGeneration(savePath);
                var current = primary ?? ValidGeneration(savePath + ".bak");
                string expected = observedPath == savePath ? observedRevision : null;
                if (expected != current?.data.slotRevision) {
                    fileMessage = "Newer progress is available. Load the saved city to continue from it.";
                    page = "load";
                    return false;
                }
                string temp = savePath + ".tmp";
                try {
                    candidate.slotRevision = Guid.NewGuid().ToString("N");
                    File.WriteAllText(temp,JsonUtility.ToJson(candidate));
                    ReadValidatedCity(temp);
                    if (File.Exists(savePath)) File.Replace(temp,savePath,primary == null ? null : savePath + ".bak");
                    else File.Move(temp,savePath);
                } finally {
                    if (File.Exists(temp)) File.Delete(temp);
                }
            }
            observedPath = savePath;
            observedRevision = candidate.slotRevision;
            savedOverview = candidate.run;
            hasSave = true;
            fileMessage = "";
            return true;
        } catch (Exception e) {
            Debug.LogWarning("Saving a city failed. " + e.Message);
            fileMessage = "Your city is still open. Try saving again.";
            if (page != "quit") page = "saveError";
            return false;
        }
    }

    bool CommitEpisodeResult() {
        var catalogue = CampaignCatalogue.Current;
        var state = JsonUtility.FromJson<CitySave>(CaptureCity());
        var run = state.run;
        if (run.lifecycle != "active" || sim.Start.episode.objectives.Any(g => !run.active.fulfilled.Contains(g.id))) return false;
        var ordered = catalogue.EpisodeOrderIds();
        int index = Array.IndexOf(ordered,run.episodeId);
        run.outcomes.Add(new EpisodeOutcome { episodeId=run.episodeId, narrative=sim.Start.episode.closing,
            choices=run.active.choices, receipts=run.active.receipts });
        run.nextEpisode = index+1 < ordered.Length ? ordered[index+1] : "";
        run.lifecycle = string.IsNullOrEmpty(run.nextEpisode) ? "ending" : "result";
        if (run.lifecycle == "ending") {
            run.finalAccount = sim.HouseholdAccount();
            run.outcomes.Last().narrative = run.finalAccount;
        }
        if (!InstallCheckpoint(new CitySimulation(state,false))) return false;
        page = "adventure";
        return true;
    }

    bool ResumeEpisode() {
        var run = sim.data.run;
        if (run == null || run.lifecycle != "result" && run.lifecycle != "failed") return false;
        string episode = run.lifecycle == "failed" ? run.episodeId : run.nextEpisode;
        var candidate = CampaignCatalogue.Current.OpenEpisode(episode,run.difficulty,run);
        if (!InstallCheckpoint(candidate)) return false;
        page = "adventure";
        return true;
    }

    bool InstallCheckpoint(CitySimulation candidate) {
        if (!WriteCandidate(candidate.data)) return false;
        InstallCity(candidate,false);
        return true;
    }

    [Serializable] class SaveHeader { public string edition; public int version; }
    CitySave ReadCandidate(string json) {
        var header = JsonUtility.FromJson<SaveHeader>(json);
        if (header == null || header.edition != CitySave.Edition || header.version != CitySave.Schema)
            throw new UnavailableCityContent("edition or save format");
        var s = JsonUtility.FromJson<CitySave>(json);
        var start = CampaignCatalogue.Current.Resolve(s);
        if (s.sites == null || s.goods?.Length != CitySimulation.Goods.Length || s.cleared == null ||
            s.households == null || s.companies == null || s.goods.Any(n => n < 0) ||
            s.month < 0 || s.month >= Months.Length || s.tax < 0 || s.tax >= CitySimulation.TaxLabels.Length ||
            s.speed < 10 || s.speed > 100 || s.episode < 0 || s.episode >= (start.adventure?.episodes.Length ?? 1) ||
            !(s.monthSeconds >= 0 && s.monthSeconds < 8 && s.stepSeconds >= 0 && s.stepSeconds < 1f/30) ||
            !(s.zoom >= 5 && s.zoom <= 28) || float.IsNaN(s.cx) || float.IsNaN(s.cz))
            throw new InvalidDataException("Invalid city record.");
        return s;
    }

    CitySimulation ReadValidatedCity(string path) {
        var city = new CitySimulation(ReadCandidate(File.ReadAllText(path)),false);
        if (city.Adventure != null) city.ValidateCampaign();
        if (!Guid.TryParseExact(city.data.slotRevision,"N",out _)) throw new InvalidDataException("Invalid save revision.");
        return city;
    }

    enum LoadOutcome { Opened, Damaged, Unavailable }
    LoadOutcome TryOpenCity(string path) {
        try {
            if (!File.Exists(path)) return LoadOutcome.Damaged;
            var candidate = ReadValidatedCity(path);
            InstallCity(candidate,false);
            observedPath = savePath;
            observedRevision = candidate.data.slotRevision;
            savedOverview = candidate.data.run;
            return LoadOutcome.Opened;
        } catch (UnavailableCityContent e) {
            fileMessage = e.Message;
            Say(fileMessage);
            return LoadOutcome.Unavailable;
        } catch (Exception e) {
            Debug.LogWarning("Reading a city failed. " + e.Message);
            return LoadOutcome.Damaged;
        }
    }

    bool LoadGame() {
        var latest = TryOpenCity(savePath);
        if (latest == LoadOutcome.Opened) {
            Say("City restored.");
            return true;
        }
        var previous = TryOpenCity(savePath + ".bak");
        if (previous == LoadOutcome.Unavailable) return false;
        if (previous == LoadOutcome.Opened) {
            Say("Restored the previous save. The latest save could not be read.");
            return true;
        }
        if (latest == LoadOutcome.Unavailable) return false;
        fileMessage = File.Exists(savePath) || File.Exists(savePath + ".bak")
            ? "The saved city could not be opened." : "There is no saved city to open.";
        Say(fileMessage);
        return false;
    }

    bool CanQuit() {
        if (allowQuit || atTitle || sim.Defeated) return true;
        if (page != "quit") fileMessage = "";
        page = "quit";
        drag = rightPressedOnMap = false;
        return false;
    }

    void QuitGame(int exitCode = 0) {
        allowQuit = true;
        Application.Quit(exitCode);
    }

    void OnDestroy() {
        Application.wantsToQuit -= CanQuit;
    }

    void FilePanel(float x, float y, float w) {
        bool quitting = page == "quit";
        bool saving = page == "saveError";
        string prompt = quitting ? "Save your city before leaving?" : "Loading replaces the city on screen with your last save.";
        T(new Rect(x, y, w, 54), fileMessage.Length > 0 ? fileMessage : prompt, 16, Ink, false, false, TextAnchor.UpperLeft, true);
        y += 62;
        if (quitting) {
            if (B(new Rect(x, y, w, 33), "Save and quit", true) && SaveGame()) QuitGame();
            y += 40;
            if (B(new Rect(x, y, w, 30), "Quit without saving")) QuitGame();
            y += 37;
        } else {
            if (B(new Rect(x, y, w, 33), saving ? "Try saving again" : "Load saved city", true)) {
                if (saving) SaveGame();
                else LoadGame();
            }
            y += 40;
        }
        if (B(new Rect(x, y, w, 30), "Keep playing")) { fileMessage = ""; page = ""; }
    }
}
