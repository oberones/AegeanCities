#if AEGEAN_BUILD_CHECK
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    readonly Dictionary<string,string> campaignSaves=new Dictionary<string,string>();
    string replayAction;
    void RememberCampaign(string label) { campaignSaves[label]=CaptureCity(); }

    string CampaignSignature() {
        var s=sim.data;
        var fields=new List<string> {
            s.edition,s.startId,s.landscapeId,s.landscapeRevision.ToString(),s.lessonId,s.civilizationId,s.adventureId,s.episode.ToString(),s.won.ToString(),s.year.ToString(),s.month.ToString(),
            view.center.x.ToString("R"),view.center.y.ToString("R"),view.zoom.ToString("R"),
            s.monthSeconds.ToString("R"),s.stepSeconds.ToString("R"),s.coins.ToString(),string.Join(",",s.goods),
            sim.Adventure==null?"":JsonUtility.ToJson(s.progress),s.raiders.ToString(),s.enemyHp.ToString(),s.armyHp.ToString(),
            s.invaderPlaced.ToString(),s.invaderX.ToString("R"),s.invaderZ.ToString("R"),s.combatTime.ToString("R"),
            string.Join(",",s.bindings),s.tutorialStep.ToString(),s.tutorialRoadConnected.ToString(),
            s.tutorialHouseholdArrived.ToString(),s.tutorialFoodDelivered.ToString(),s.tutorialCompleted.ToString(),
            s.pendingBlessings.ToString(),string.Join(",",s.prayerMonths)
        };
        fields.AddRange(s.sites.Select(h=>JsonUtility.ToJson(h)));
        fields.AddRange(s.households.Select(t=>JsonUtility.ToJson(t)));
        fields.AddRange(s.companies.Select(c=>JsonUtility.ToJson(c)));
        if(sim.Adventure!=null)foreach(var partner in sim.Adventure.partners){
            fields.Add(sim.RouteState(partner));
            fields.AddRange(partner.offers.Select(o=>sim.Quote(partner.id,o.Good,o.buy).ToString()));
        }
        return string.Join("\n",fields);
    }

    IEnumerator ReplaySave() {
        yield return null;
        yield return ClickCampaignButton("Continue saved city");
        if(atTitle){QuitGame(2);yield break;}
        if(replayAction=="save"){
            yield return ClickCampaignButton("Menu");
            yield return ClickCampaignButton("Quit game");
            yield return ClickCampaignButton("Save and quit");
            if(!allowQuit)QuitGame(3);
        }else{
            File.WriteAllText(savePath+".observed",CampaignSignature());
            if (sim.Start.id == "open-play" && sim.Population > 0 && sim.data.goods[12] > 0 && !ResumedOpenPlayProducesFood()) {
                QuitGame(4);
                yield break;
            }
            QuitGame();
        }
    }

    IEnumerator TestProcessResume(Report report) {
        string dir=Path.Combine(Path.GetTempPath(),"AegeanRelaunch-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        string slot=Path.Combine(dir,"city.json");
        // Unity can change the working directory after a relative command-line launch.
        var data = new DirectoryInfo(Application.dataPath);
#if UNITY_STANDALONE_WIN
        string binary = Path.Combine(data.Parent.FullName, Application.productName + ".exe");
#else
        while (data != null && !data.Name.EndsWith(".app",StringComparison.OrdinalIgnoreCase)) data = data.Parent;
        string binary = Path.Combine(data.FullName, "Contents", "MacOS", Application.productName);
#endif
        var saves=new Dictionary<string,string>(campaignSaves);
        var failures=new List<string>();
        var requiredSaves = CampaignCatalogue.Current.starts.Select(start => start.id + "-town")
            .Concat(new[]{"closure","dispatch","argolid-ending"});
        if (CampaignCatalogue.Current.Stage == "ga") {
            requiredSaves = requiredSaves.Concat(new[]{"tutorial-incoming","tutorial-fed","kallipolis-grown","open-play-fed",
                "coastal-bargain","coastal-sent","coastal-kept","coastal-warning-sent","coastal-warning-kept",
                "coastal-raid-sent","coastal-raid-kept","coastal-ending-sent","coastal-ending-kept"});
        }
        foreach (string required in requiredSaves)
            if (!saves.ContainsKey(required)) failures.Add("Missing "+required);
        foreach(var entry in saves){
            File.WriteAllText(slot,entry.Value);
            if(File.Exists(slot+".observed"))File.Delete(slot+".observed");
            StartCity(ReadCandidate(entry.Value),false);
            string expected=CampaignSignature();
            foreach(string action in new[]{"save","continue"}){
                string args="-screen-fullscreen 0 -screen-width 960 -screen-height 720 --campaign-replay "+action+
                    " --campaign-slot \""+slot+"\" -logFile \""+Path.Combine(dir,"child.log")+"\"";
                System.Diagnostics.Process child=null;
                try{child=System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(binary,args){UseShellExecute=false});}
                catch(Exception e){failures.Add(entry.Key+" launch "+e.Message);}
                if(child==null)break;
                using(child){
                    float until=Time.realtimeSinceStartup+40;
                    while(!child.HasExited && Time.realtimeSinceStartup<until)yield return null;
                    if(!child.HasExited){child.Kill();failures.Add(entry.Key+" timed out");break;}
                    if(child.ExitCode!=0){failures.Add(entry.Key+" "+action+" exit "+child.ExitCode);break;}
                }
            }
            string observed=File.Exists(slot+".observed")?File.ReadAllText(slot+".observed"):"";
            if(expected!=observed || ReadCandidate(File.ReadAllText(slot)).version!=CitySave.Schema){
                var a=expected.Split('\n');var b=observed.Split('\n');
                int line=0;
                while(line<a.Length && line<b.Length && a[line]==b[line])line++;
                failures.Add(entry.Key+" differed at saved field "+line);
            }
            if(failures.Any())break;
            if (CampaignCatalogue.Current.Stage == "ga") {
                var archive = Path.Combine(CheckEvidenceDirectory,"saves");
                Directory.CreateDirectory(archive);
                File.Copy(slot,Path.Combine(archive,entry.Key+".json"),true);
            }
        }
        report.steps.Add(new TestStep("save and quit, relaunch and continue",failures.Count==0,
            failures.Count==0?saves.Count+" checkpoints opened in separate verification players through the title and quit menus.":string.Join(", ",failures)));
        if(failures.Count==0)Directory.Delete(dir,true);
        else Debug.LogWarning("Relaunch evidence: "+dir);
    }
}
#endif
