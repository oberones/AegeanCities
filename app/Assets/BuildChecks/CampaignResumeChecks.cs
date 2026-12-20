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
    string CaptureCheckpoint() {
        var state = JsonUtility.FromJson<CitySave>(CaptureCity());
        state.slotRevision = Guid.NewGuid().ToString("N");
        return JsonUtility.ToJson(state);
    }
    void RememberCampaign(string label) { campaignSaves[label]=CaptureCheckpoint(); }

    string NextEpisodeObservation() {
        if (sim.Start.episode==null) return "";
        var snapshot=JsonUtility.FromJson<CitySave>(CaptureCity());
        var copy=new CitySimulation(snapshot,false);
        var active=snapshot.run.active;
        int events=active.events.Count, receipts=active.receipts.Count;
        for (int i=0;i<1600 && snapshot.run.lifecycle=="active" && active.events.Count==events && active.receipts.Count==receipts;i++) {
            copy.Walk(1f/30);
            snapshot.monthSeconds+=1f/30;
            if (snapshot.monthSeconds>=8) { snapshot.monthSeconds-=8; copy.TickMonth(); }
            if (!active.orders.Any(o=>o.phase=="traveling") && !copy.Start.episode.events.Any(e=>e.trigger=="clock" && copy.EventTick(e)>active.elapsed)) break;
        }
        return JsonUtility.ToJson(active);
    }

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
            s.pendingBlessings.ToString(),string.Join(",",s.prayerMonths),s.layoutId,
            sim.Start.episode == null ? "" : JsonUtility.ToJson(s.run)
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

    IEnumerator TestCompetingContinue(Report report) {
        if (!campaignSaves.TryGetValue("between-campaigns",out var result)) {
            report.steps.Add(new TestStep("competing campaign Continue",false,"No earned coast result.")); yield break;
        }
        var dir=Path.Combine(Path.GetTempPath(),"AegeanContinue-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        var slot=Path.Combine(dir,"city.json");
        File.WriteAllText(slot,result);
        string binary=VerificationBinary();
        using (var a=LaunchReplay(binary,slot,"advance-a"))
        using (var b=LaunchReplay(binary,slot,"advance-b")) {
            float until=Time.realtimeSinceStartup+70;
            while ((!File.Exists(slot+".advance-a") || !File.Exists(slot+".advance-b")) && Time.realtimeSinceStartup<until)
                yield return null;
            File.WriteAllText(slot+".go-a","go");
            while (!a.HasExited && Time.realtimeSinceStartup<until) yield return null;
            byte[] primary=File.ReadAllBytes(slot), backup=File.Exists(slot+".bak")?File.ReadAllBytes(slot+".bak"):Array.Empty<byte>();
            File.WriteAllText(slot+".go-b","go");
            while (!b.HasExited && Time.realtimeSinceStartup<until) yield return null;
            bool success=a.HasExited && b.HasExited && a.ExitCode==0 && b.ExitCode==0 &&
                primary.SequenceEqual(File.ReadAllBytes(slot)) && File.Exists(slot+".bak") && backup.SequenceEqual(File.ReadAllBytes(slot+".bak"));
            if (!a.HasExited) a.Kill();
            if (!b.HasExited) b.Kill();
            using (var reopened=LaunchReplay(binary,slot,"verify-successor")) {
                until=Time.realtimeSinceStartup+35;
                while (!reopened.HasExited && Time.realtimeSinceStartup<until) yield return null;
                success &= reopened.HasExited && reopened.ExitCode==0;
                if (!reopened.HasExited) reopened.Kill();
            }
            report.steps.Add(new TestStep("competing campaign Continue",success,
                success?"The stale process offered the newer city. Both generations were byte-identical and the saved successor reopened once.":dir));
            if (success) Directory.Delete(dir,true);
        }
    }

    static System.Diagnostics.Process LaunchReplay(string binary,string slot,string action) {
        string args="-screen-fullscreen 0 -screen-width 960 -screen-height 720 --campaign-replay "+action+
            " --campaign-slot \""+slot+"\" -logFile \""+slot+"."+action+".log\"";
        return System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(binary,args){UseShellExecute=false});
    }
    static string VerificationBinary() {
        var data = new DirectoryInfo(Application.dataPath);
#if UNITY_STANDALONE_WIN
        return Path.Combine(data.Parent.FullName,Application.productName+".exe");
#else
        while (data!=null && !data.Name.EndsWith(".app",StringComparison.OrdinalIgnoreCase)) data=data.Parent;
        return Path.Combine(data.FullName,"Contents","MacOS",Application.productName);
#endif
    }

    IEnumerator ReplaySave() {
        yield return null;
        yield return ClickCampaignButton("Load Saved Game");
        if(atTitle){QuitGame(2);yield break;}
        if (replayAction == "transfer" || replayAction == "restore") {
            File.WriteAllText(savePath + ".loaded", CaptureCity());
            File.WriteAllText(savePath + ".population", sim.Population.ToString());
            if (replayAction == "restore") {
                File.WriteAllText(savePath + ".observed", CampaignSignature() + "\n" + NextEpisodeObservation());
                QuitGame();
                yield break;
            }
            if (sim.Start.episode != null && sim.data.run.lifecycle == "result" && !ResumeEpisode()) {
                QuitGame(10);
                yield break;
            }
            if (page == "adventure") yield return ClickCampaignButton("Close");
            AdvanceCityTime(1f);
            File.WriteAllText(savePath + ".expected", CampaignSignature() + "\n" + NextEpisodeObservation());
            File.WriteAllText(savePath + ".advanced", CaptureCity());
            File.WriteAllText(savePath + ".residents", sim.Population.ToString());
            QuitGame(SaveGame() ? 0 : 11);
            yield break;
        }
        if (replayAction=="advance-a" || replayAction=="advance-b") {
            bool first=replayAction=="advance-a";
            File.WriteAllText(savePath+"."+replayAction,"loaded");
            string signal=savePath+(first?".go-a":".go-b");
            float until=Time.realtimeSinceStartup+60;
            while (!File.Exists(signal) && Time.realtimeSinceStartup<until) yield return null;
            if (!File.Exists(signal)) { QuitGame(5); yield break; }
            yield return ClickCampaignButton("Continue to Messenian watch coast");
            if (first) {
                if (sim.Start.episode?.id!="two-sails") { QuitGame(6); yield break; }
                sim.SetWages(2);
                QuitGame(SaveGame()?0:7);
            } else QuitGame(page=="load" && fileMessage.Contains("Newer progress") && sim.data.run.lifecycle=="result"?0:8);
            yield break;
        }
        if (replayAction=="verify-successor") {
            bool match=sim.Start.episode?.id=="two-sails" && sim.data.wageAdjustment==2 && sim.data.run.outcomes.Count==2 &&
                sim.StoryStock("granary","Relief grain")==sim.EpisodeBalance.foodReserve;
            QuitGame(match?0:9); yield break;
        }
        if(replayAction=="save"){
            if (page=="adventure") yield return ClickCampaignButton("Close");
            yield return ClickCampaignButton("Menu");
            yield return ClickCampaignButton("Quit game");
            yield return ClickCampaignButton("Save and quit");
            if(!allowQuit)QuitGame(3);
        }else{
            File.WriteAllText(savePath+".observed",CampaignSignature()+"\n"+NextEpisodeObservation());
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
        string binary=VerificationBinary();
        var saves=new Dictionary<string,string>(campaignSaves);
        var failures=new List<string>();
        var requiredSaves = CampaignCatalogue.Current.starts.Select(start => start.id + "-town")
            .Concat(new[]{"tutorial-incoming","tutorial-fed","kallipolis-grown","open-play-fed","feast-wheat-moving","feast-wheat-paid","coast-warning","relief-under-sail","last-cart-moving","between-campaigns","final-feast","broken-vow","beast-response","high-water","coincident-warning"});
        foreach (string required in requiredSaves)
            if (!saves.ContainsKey(required)) failures.Add("Missing "+required);
        foreach(var entry in saves.Where(s=>requiredSaves.Contains(s.Key))){
            File.WriteAllText(slot,entry.Value);
            if(File.Exists(slot+".observed"))File.Delete(slot+".observed");
            StartCity(ReadCandidate(entry.Value),false);
            string expected=CampaignSignature()+"\n"+NextEpisodeObservation();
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
            failures.Count==0?requiredSaves.Count()+" checkpoints opened in separate verification players through the title and quit menus.":string.Join(", ",failures)));
        if(failures.Count==0)Directory.Delete(dir,true);
        else Debug.LogWarning("Relaunch evidence: "+dir);
    }
}
#endif
