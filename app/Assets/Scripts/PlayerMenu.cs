using System;
using System.IO;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    void RefreshSaveAvailability() {
        hasSave = File.Exists(savePath) || File.Exists(savePath + ".bak");
    }

    void EnterPort() {
        atTitle = false;
        page = "";
        fileMessage = "";
        Say("Drag from the end of a road to extend it. Choose housing to welcome new families.");
    }

    void ClosePanel() {
        if (sim.Defeated) { page="defeat"; return; }
        if(page=="inspect"){selectedCharacter=null;selected=null;}
        fileMessage = "";
        if (page == "new") { startNewConfirm=false; page=atTitle ? "welcome" : "menu"; }
        else if (page == "quit" || page == "load") page = atTitle ? "welcome" : "menu";
        else if (page == "tutorials") page = catalogOrigin;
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
        T(new Rect(left, y, width, 45), "Extend the roads of Kallipolis, or found a city of your own.", 15, Ink, false, false, TextAnchor.UpperLeft, true);
        y += 61;
        if (hasSave) {
            if (B(new Rect(left, y, width, 39), "Continue saved city", true)) LoadGame();
            y += 46;
        }
        if (B(new Rect(left, y, width, 39), "Enter Kallipolis", !hasSave)) EnterPort();
        y += 46;
        if (B(new Rect(left, y, width, 35), "Tutorials")) OpenTutorials("welcome");
        y += 42;
        if (B(new Rect(left, y, width, 35), "Found a city")) OpenFounding();
        y += 42;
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
        sim.data.version = 2;
        sim.data.cx = view.center.x;
        sim.data.cz = view.center.y;
        sim.data.zoom = view.zoom;
        sim.data.monthSeconds = Mathf.Min((float)tick,7.9999995f);
        sim.data.stepSeconds = Mathf.Min((float)walkDebt,.03333333f);
        return JsonUtility.ToJson(sim.data);
    }

    bool SaveGame() {
        try {
            Directory.CreateDirectory(Path.GetDirectoryName(savePath));
            string temp = savePath + ".tmp";
            File.WriteAllText(temp, CaptureCity());
            if (File.Exists(savePath)) File.Replace(temp, savePath, recoveredBackup ? null : savePath + ".bak");
            else File.Move(temp, savePath);
            recoveredBackup = false;
            hasSave = true;
            fileMessage = "";
            page = "";
            Say("City saved.");
            return true;
        } catch (Exception e) {
            Debug.LogWarning("Saving a city failed. " + e.Message);
            fileMessage = "Your city is still open. Check the available space on your Mac and try saving again.";
            if (page != "quit") page = "saveError";
            return false;
        }
    }

    [Serializable] class SaveHeader { public int version; }
    CitySave ReadCandidate(string json) {
        int version = JsonUtility.FromJson<SaveHeader>(json)?.version ?? 0;
        if (version != 1 && version != 2) throw new InvalidDataException("Unrecognized city format.");
        var s = JsonUtility.FromJson<CitySave>(json);
        if (s.sites == null || s.goods == null || s.cleared == null || s.month < 0 || s.month >= Months.Length ||
            s.tax < 0 || s.tax >= CitySimulation.TaxRates.Length || !new[]{"VeryEasy","Easy","Normal","Hard","Impossible"}.Contains(s.difficulty))
            throw new InvalidDataException("Invalid city record.");
        if (version == 2 && (string.IsNullOrEmpty(s.civilizationId) || string.IsNullOrEmpty(s.adventureId)))
            throw new InvalidDataException("Missing city identity.");
        var catalogue = CampaignCatalogue.Current;
        var adventure = catalogue.Resolve(s, version == 1);
        int episodes = adventure != null ? adventure.episodes.Length :
            s.map >= 0 && s.campaign ? catalogue.greek[s.map].episodes.Length : 0;
        bool victoryIndex = adventure == null && s.won && s.episode == episodes;
        if (s.episode < 0 || (episodes > 0 && s.episode >= episodes && !victoryIndex))
            throw new InvalidDataException("Invalid saved episode.");
        if (version == 1) {
            if(adventure!=null)throw new InvalidDataException("Unexpected campaign in a legacy city.");
            s.monthSeconds = s.stepSeconds = 0;
            s.progress = null;
        } else if (!(s.monthSeconds >= 0 && s.monthSeconds < 8 && s.stepSeconds >= 0 && s.stepSeconds < 1f/30))
            throw new InvalidDataException("Invalid saved clock.");
        return s;
    }

    CitySimulation PrepareReturn(string snapshot) {
        try {
            var candidate=new CitySimulation(ReadCandidate(snapshot),false);
            if(candidate.Adventure!=null)candidate.ValidateCampaign();
            return candidate;
        } catch (Exception e) {
            fileMessage=e is UnavailableCityContent ? e.Message : "The saved return city could not be opened.";
            Say(fileMessage);
            Debug.LogWarning("Reading the return city failed. "+e.Message);
            return null;
        }
    }

    enum LoadOutcome { Opened, Damaged, Unavailable }
    LoadOutcome TryOpenCity(string path) {
        try {
            if (!File.Exists(path)) return LoadOutcome.Damaged;
            var state = ReadCandidate(File.ReadAllText(path));
            var candidate = new CitySimulation(state,false);
            InstallCity(candidate,false);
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
        if (latest == LoadOutcome.Unavailable) return false;
        if (latest == LoadOutcome.Opened) {
            recoveredBackup = false;
            Say("City restored.");
            return true;
        }
        var previous = TryOpenCity(savePath + ".bak");
        if (previous == LoadOutcome.Unavailable) return false;
        if (previous == LoadOutcome.Opened) {
            recoveredBackup = true;
            Say("Restored the previous save. The latest save could not be read.");
            return true;
        }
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
