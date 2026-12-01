#if AEGEAN_BUILD_CHECK
using System;
using System.IO;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    void TestLegacyCityAndRecovery(Report r) {
        string previousPath=savePath;
        string folder=Path.Combine(Path.GetTempPath(),"AegeanMigration-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        savePath=Path.Combine(folder,"city-v1.json");
        bool legacy=true, recovery=false, unavailable=false, clock=false;
        try {
            foreach(bool won in new[]{false,true}){
                string name=won ? "greek-v1-won.json" : "greek-v1.json";
                byte[] bytes=File.ReadAllBytes(Path.Combine(Application.streamingAssetsPath,"Fixtures",name));
                File.WriteAllBytes(savePath,bytes);
                bool Expected() => sim.data.civilizationId=="greek" && sim.data.map==1 && sim.data.campaign &&
                    sim.data.won==won && sim.data.episode==(won?1:0) && sim.Episode.title=="The Cretan Princess" &&
                    sim.Population==40 && sim.data.coins==4301 && sim.At(114,101)?.stored[4]==(won?2:32) &&
                    sim.data.goods[9]==(won?2:32) && (!won || sim.CurrentGoal=="Adventure complete");
                legacy &= LoadGame() && Expected() && bytes.SequenceEqual(File.ReadAllBytes(savePath)) && SaveGame();
                StartCity(new CitySave(),true);atTitle=true;page="welcome";
                legacy &= LoadGame() && sim.data.version==2 && Expected();
            }
            // Unassigned goods on an old save remain available when the shelves are full.
            var overflow=sim.data.goods[4]+CitySimulation.StorageLimit+9;
            sim.data.goods[4]=overflow;sim.Refresh();
            legacy &= SaveGame() && LoadGame() && sim.data.goods[4]==overflow && sim.Withdraw(4,overflow)==overflow;
            // Restore the original completed fixture as the predecessor for the mixed-city recovery.
            File.WriteAllBytes(savePath,File.ReadAllBytes(Path.Combine(Application.streamingAssetsPath,"Fixtures","greek-v1-won.json")));
            legacy &= LoadGame();
            var a=CampaignCatalogue.Current.adventures.Single(d=>d.id=="broken-route");
            StartCity(a.NewCity("Normal"),true);tick=3.25f;walkDebt=.015f;
            StartLesson(0,"Normal");ExitTutorial();
            clock=sim.Adventure==a && tick==3.25f && walkDebt==.015f;
            SaveGame();
            byte[] good=File.ReadAllBytes(savePath+".bak");
            string latest=File.ReadAllText(savePath);
            File.WriteAllText(savePath,latest.Replace("\"adventureId\":\"broken-route\"","\"adventureId\":\"lost-port\""));
            byte[] bad=File.ReadAllBytes(savePath);
            var city=sim;var position=view.center;
            unavailable=!LoadGame() && sim==city && view.center==position && fileMessage.Contains("lost-port") &&
                bad.SequenceEqual(File.ReadAllBytes(savePath)) && good.SequenceEqual(File.ReadAllBytes(savePath+".bak"));
            File.WriteAllText(savePath,"{");
            recovery=LoadGame() && recoveredBackup && sim.data.won && sim.data.map==1 && SaveGame() &&
                good.SequenceEqual(File.ReadAllBytes(savePath+".bak"));
            File.Delete(savePath);
            recovery &= LoadGame() && recoveredBackup && sim.data.won;
        } finally {
            Directory.Delete(folder,true);
            savePath=previousPath;recoveredBackup=false;RefreshSaveAvailability();
        }
        r.steps.Add(new TestStep("Greek fixtures and campaign recovery",legacy && recovery && unavailable && clock,
            $"Active and completed v1/v2 round trips {legacy}. Recovered and protected predecessor {recovery}. Named unavailable content {unavailable}. Tutorial return clock {clock}."));
    }
}
#endif
