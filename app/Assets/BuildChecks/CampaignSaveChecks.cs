#if AEGEAN_BUILD_CHECK
using System;
using System.IO;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    void TestStandaloneSaveProtection(Report report) {
        CampaignCheck(report,"standalone save protection",()=>{
            string originalSlot = savePath;
            string profile = Path.Combine(Path.GetTempPath(),"AegeanProfile-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(profile);
            string historical = Path.Combine(profile,"city-v1.json");
            try {
                File.WriteAllText(historical,"private primary sentinel");
                File.WriteAllText(historical+".bak","private backup sentinel");
                savePath = Path.Combine(profile,"standalone","city.json");
                StartCity(CampaignCatalogue.Current.Start("broken-route").NewCity("Normal"),true);
                int first=sim.data.coins;
                ExpectCampaign(SaveGame(),"First generation");
                sim.data.coins+=17;
                ExpectCampaign(SaveGame(),"Second generation");
                File.WriteAllText(savePath,"damaged");
                ExpectCampaign(LoadGame() && sim.data.coins==first,"Recover predecessor");
                sim.data.coins+=31;
                ExpectCampaign(SaveGame(),"Save following recovery");
                File.WriteAllText(savePath,"damaged again");
                ExpectCampaign(LoadGame() && sim.data.coins==first,"Preserve predecessor after recovery");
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
                Directory.Delete(profile,true);
                RefreshSaveAvailability();
            }
        });
    }
}
#endif
