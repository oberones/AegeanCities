using System;
using System.IO;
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
        if(page=="inspect"){selectedCharacter=null;selected=null;}
        fileMessage = "";
        if (page == "quit" || page == "load") page = atTitle ? "welcome" : "menu";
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
        if (B(new Rect(left, y, width, 35), "Found a city")) page = "new";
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

    bool SaveGame() {
        try {
            var state = sim.data;
            state.cx = view.center.x;
            state.cz = view.center.y;
            state.zoom = view.zoom;
            Directory.CreateDirectory(Path.GetDirectoryName(savePath));
            string temp = savePath + ".tmp";
            File.WriteAllText(temp, JsonUtility.ToJson(state));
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

    bool TryLoadCity(string path) {
        if (!File.Exists(path)) return false;
        try {
            var state = JsonUtility.FromJson<CitySave>(File.ReadAllText(path));
            if (state == null || state.version != 1 || state.sites == null || state.month < 0 || state.month >= Months.Length
                || state.map < -1 || state.map >= maps.Length || state.tax < 0 || state.tax >= CitySimulation.TaxRates.Length)
                throw new InvalidDataException("Invalid city record.");
            StartCity(state, false);
            return true;
        } catch (Exception e) {
            Debug.LogWarning("Reading a city failed. " + e.Message);
            return false;
        }
    }

    bool LoadGame() {
        if (TryLoadCity(savePath)) {
            recoveredBackup = false;
            Say("City restored.");
            return true;
        }
        if (TryLoadCity(savePath + ".bak")) {
            recoveredBackup = true;
            Say("Restored the previous save. The latest save could not be read.");
            return true;
        }
        fileMessage = "The saved city could not be opened.";
        return false;
    }

    bool CanQuit() {
        if (allowQuit || atTitle) return true;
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
