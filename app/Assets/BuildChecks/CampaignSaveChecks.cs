#if AEGEAN_BUILD_CHECK
using System;
using System.IO;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    void TestTransitionProtection(Report report) {
        CampaignCheck(report,"interrupted and repeated episode transition",() => {
            StartCity(ReadCandidate(campaignSaves["between-campaigns"]),false);
            var result=sim;
            byte[] primary=File.ReadAllBytes(savePath);
            byte[] backup=File.ReadAllBytes(savePath+".bak");
            Directory.CreateDirectory(savePath+".tmp");
            try {
                ExpectCampaign(!ResumeEpisode() && sim==result && sim.data.run.lifecycle=="result" &&
                    primary.SequenceEqual(File.ReadAllBytes(savePath)) && backup.SequenceEqual(File.ReadAllBytes(savePath+".bak")),
                    "A failed write changed the result or a generation");
            } finally { Directory.Delete(savePath+".tmp"); }
            ExpectCampaign(ResumeEpisode() && !ResumeEpisode() && sim.data.run.outcomes.Count==1 && sim.Start.episode.id=="perseus","Retry continued exactly once");
            return "An interrupted transition preserved both generations. Retrying installed the Argos successor once.";
        });
    }

    void TestStandaloneSaveProtection(Report report) {
        CampaignCheck(report,"standalone save protection",()=>{
            string originalSlot = savePath;
            var priorObservation = (observedPath,observedRevision);
            string profile = Path.Combine(Path.GetTempPath(),"AegeanProfile-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(profile);
            string historical = Path.Combine(profile,"city-v1.json");
            try {
                File.WriteAllText(historical,"private primary sentinel");
                File.WriteAllText(historical+".bak","private backup sentinel");
                savePath = Path.Combine(profile,"standalone","city.json");
                StartCity(CampaignCatalogue.Current.Start("kallipolis").NewCity("Normal"),true);
                int first=sim.data.coins;
                ExpectCampaign(SaveGame(),"First generation");
                string firstRevision = observedRevision;
                var named=Path.Combine(CityDirectory,"city-"+Guid.NewGuid().ToString("N")+".json");
                File.WriteAllText(named,campaignSaves["victory"]);
                var overview=SavedCampaignOverview();
                ExpectCampaign(overview?.lifecycle=="ending" && observedRevision==firstRevision &&
                    sim.Start.id=="kallipolis","Named chapter progress changed the active slot or was missed");
                sim.data.coins+=17;
                ExpectCampaign(SaveGame(),"Second generation");
                var currentPrimary = File.ReadAllBytes(savePath);
                var currentBackup = File.ReadAllBytes(savePath + ".bak");
                observedRevision = firstRevision;
                ExpectCampaign(!SaveGame() && page == "load" && fileMessage.Contains("Newer progress") &&
                    currentPrimary.SequenceEqual(File.ReadAllBytes(savePath)) &&
                    currentBackup.SequenceEqual(File.ReadAllBytes(savePath + ".bak")), "Stale writer changed a saved generation");
                ExpectCampaign(LoadGame() && sim.data.coins == first + 17, "Load the newer generation");
                File.WriteAllText(savePath,"damaged");
                ExpectCampaign(LoadGame() && sim.data.coins==first,"Recover predecessor");
                sim.data.coins+=31;
                ExpectCampaign(SaveGame(),"Save following recovery");
                File.WriteAllText(savePath,"damaged again");
                ExpectCampaign(LoadGame() && sim.data.coins==first,"Preserve predecessor after recovery");
                string recovered = File.ReadAllText(savePath + ".bak");
                var live=sim;
                string before=CampaignSignature();
                var unknown=JsonUtility.FromJson<CitySave>(CaptureCity());
                unknown.landscapeId="missing-coast";
                File.WriteAllText(savePath,JsonUtility.ToJson(unknown));
                File.WriteAllText(savePath+".bak","damaged");
                ExpectCampaign(!LoadGame() && sim==live && CampaignSignature()==before,"Unavailable landscape replaced running city");
                void RejectDamage(Action<CitySave> damage,string name) {
                    var state = JsonUtility.FromJson<CitySave>(CaptureCity());
                    damage(state);
                    File.WriteAllText(savePath,JsonUtility.ToJson(state));
                    ExpectCampaign(!LoadGame() && sim==live && CampaignSignature()==before,"Invalid "+name+" replaced running city");
                }
                RejectDamage(state => state.sites.First(site => site.key=="house").people=int.MaxValue,"occupancy");
                RejectDamage(state => {
                    state.goods[7]++;
                    state.sites.First(site=>site.key=="granary").stored[7]++;
                },"warehouse commodity");
                RejectDamage(state => state.laborPriorities[0]=-1,"labor priority");
                File.WriteAllText(savePath,"damaged");
                ExpectCampaign(!LoadGame() && sim==live && CampaignSignature()==before,"Two damaged generations replaced running city");
                File.WriteAllText(savePath + ".bak",recovered);
                var plot=sim.Start.layout.expansion.First(s=>s.key=="house");
                ExpectCampaign(sim.Place("house",plot.x,plot.z,plot.rotated,out _),"Place a house for an arriving cart");
                var cart=sim.data.households.Single(t=>t.homeX==plot.x && t.homeZ==plot.z);
                for (int frame=0; frame<4000 && cart.unloading<.25f; frame++) sim.StepHouseholds(1f/30);
                ExpectCampaign(cart.AtDestination && cart.unloading>=.25f && sim.At(plot.x,plot.z).people==0,"Cart reached the home");
                ExpectCampaign(SaveGame() && LoadGame(),"Save and continue while a cart unloads");
                var restored=sim.data.households.Single(t=>t.homeX==plot.x && t.homeZ==plot.z);
                ExpectCampaign(restored.AtDestination && Math.Abs(restored.unloading-cart.unloading)<.001f,"Restore unloading progress");
                for (int frame=0; frame<60; frame++) sim.StepHouseholds(1f/30);
                ExpectCampaign(sim.At(plot.x,plot.z).people==cart.members,"Arriving household counted exactly once");
                ExpectCampaign(File.ReadAllText(historical)=="private primary sentinel" &&
                    File.ReadAllText(historical+".bak")=="private backup sentinel","Private files changed");
                return "Recovered the previous city twice, preserved the running city and private files, and resumed a household while its cart unloaded.";
            } finally {
                savePath=originalSlot;
                (observedPath,observedRevision) = priorObservation;
                Directory.Delete(profile,true);
                RefreshSaveAvailability();
            }
        });
    }
}
#endif
