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
            s.civilizationId,s.adventureId,s.episode.ToString(),s.won.ToString(),s.year.ToString(),s.month.ToString(),
            s.monthSeconds.ToString("R"),s.stepSeconds.ToString("R"),s.coins.ToString(),string.Join(",",s.goods),
            sim.Adventure==null?"":JsonUtility.ToJson(s.progress),s.raiders.ToString(),s.enemyHp.ToString(),s.armyHp.ToString(),
            s.invaderPlaced.ToString(),s.invaderX.ToString("R"),s.invaderZ.ToString("R"),s.combatTime.ToString("R"),
            string.Join(",",s.bindings),s.tutorialStep.ToString(),s.tutorialReturn,s.motherSave,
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

    void TestCampaignResume(Report report) {
        CampaignCheck(report,"campaign checkpoint round trips",()=>{
            foreach(string key in new[]{"closure","dispatch","partial-resettlement","bargain-sent","bargain-kept","warning",
                "combat","recovery","argolid-ending","coastal-ending-sent","coastal-ending-kept"}) {
                StartCity(ReadCandidate(campaignSaves[key]),false);
                string expected=CampaignSignature();
                ExpectCampaign(SaveGame() && LoadGame() && expected==CampaignSignature(),key+" changed on disk round trip");
                if(key=="combat"){
                    StartLesson(0,sim.data.difficulty);
                    sim.data.tutorialStep=2;
                    ExpectCampaign(SaveGame() && LoadGame() && sim.data.tutorialStep==2,"Tutorial step");
                    ExitTutorial();
                    ExpectCampaign(expected==CampaignSignature(),"Tutorial return to the active raid");
                }
            }
            var invalid=ReadCandidate(campaignSaves["combat"]);
            invalid.progress.reliefDelivered=false;
            bool rejected=false;
            try{new CitySimulation(invalid,false).ValidateCampaign();}catch(InvalidDataException){rejected=true;}
            ExpectCampaign(rejected,"Accepted inconsistent relief record");
            return "Eleven campaign checkpoints preserved the city, companies, offers, commitments and original endings, including a tutorial excursion.";
        });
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
        foreach(string name in new[]{"greek-v1","greek-v1-won"})
            saves[name]=File.ReadAllText(Path.Combine(Application.streamingAssetsPath,"Fixtures",name+".json"));
        var failures=new List<string>();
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
            if(expected!=observed || ReadCandidate(File.ReadAllText(slot)).version!=2){
                var a=expected.Split('\n');var b=observed.Split('\n');
                int line=0;
                while(line<a.Length && line<b.Length && a[line]==b[line])line++;
                failures.Add(entry.Key+" differed at saved field "+line);
            }
            if(failures.Any())break;
        }
        report.steps.Add(new TestStep("save and quit, relaunch and continue",failures.Count==0,
            failures.Count==0?saves.Count+" checkpoints opened in separate verification players through the title and quit menus.":string.Join(", ",failures)));
        if(failures.Count==0)Directory.Delete(dir,true);
        else Debug.LogWarning("Relaunch evidence: "+dir);
    }
}
#endif
