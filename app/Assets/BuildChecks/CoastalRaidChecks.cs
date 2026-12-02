#if AEGEAN_BUILD_CHECK
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    void RunCoastalSeconds(float seconds) {
        page="";
        paused=false;
        AdvanceCityTime(seconds);
    }

    void TestCoastalDefense(Report report) {
        CampaignCheck(report,"Messenian raids, losses and recovery",()=>{
            var outcomes=new System.Collections.Generic.List<string>();
            foreach(var choice in new[]{"sent","kept"}) {
                StartCity(ReadCandidate(campaignSaves["coastal-"+choice]),false);
                var a=sim.Adventure;
                var p=sim.ProgressRecord;
                var sea=a.partners.Single(c=>c.id=="methone");
                var sanctuary=sim.data.sites.First(s=>s.key=="god0");
                sim.Pray(sanctuary);
                sim.Muster();
                ExpectCampaign(sim.data.companies.Any(c=>c.affiliation=="local") && sim.Quote("methone",1,true)>0 &&
                    sim.Quote("methone",0,true)==0,"Prepare local defense and trade");
                // Hold the local levy at the target. The paid allies receive their own marching order.
                sim.Order(-1,a.layout.target);
                RunCoastalSeconds(23.8f);
                ExpectCampaign(p.raid=="preparing" && !p.reliefDelivered,"Three-month warning");
                RememberCampaign("coastal-warning-"+choice);
                RunCoastalSeconds(.25f);
                ExpectCampaign(sim.CoastalBattle && sim.data.enemyHp>0 && sim.RouteState(sea)=="Suspended during raid" &&
                    sim.Quote("methone",1,true)==0 && !sim.OrderTrade("methone",1,true,sim.Quote("methone",1,true)) &&
                    sim.data.companies.Count(c=>c.affiliation=="arcadian")==(choice=="sent"?1:0),"Landing, sea closure, allied commitment");
                sim.CheckRaidDeadline();
                ExpectCampaign(sim.data.companies.Count(c=>c.affiliation=="arcadian")==(choice=="sent"?1:0),"Relief delivered once");
                sim.Pray(sanctuary);
                ExpectCampaign(sim.CoastalBattle,"Prayer dismissed the attackers");
                if(choice=="sent") sim.Order(1<<29,a.layout.target);
                BuildConnected(sim,"granary");
                int landedFish=sim.ProgressRecord.fishLanded;
                for(int i=0;i<600 && sim.CoastalBattle && !p.engaged;i++)RunCoastalSeconds(.04f);
                ExpectCampaign(sim.CoastalBattle && p.engaged,"Capture an active company engagement");
                RememberCampaign("coastal-raid-"+choice);
                for(int i=0;i<120 && sim.CoastalBattle;i++)RunCoastalSeconds(.5f);
                ExpectCampaign(p.raid=="repelled" && p.engaged && sim.data.companies.Any(c=>c.affiliation=="local") &&
                    (choice=="kept" || p.reliefDelivered && p.alliesEngaged) && p.fishLanded>landedFish &&
                    sim.RouteState(sea)=="Open" && sim.Quote("methone",1,true)>0 && sim.Quote("methone",0,true)==0,
                    "Companies repelled the landing, local crews supplied fish, restricted sea trade resumed: "+choice);
                var granary=sim.data.sites.First(s=>s.key=="granary");
                foreach(var shelf in sim.data.sites.Where(s=>s.key=="granary").ToArray())
                    ExpectCampaign(sim.Place("clear",shelf.x,shelf.z,false,out _),"Clear a granary to exercise recovery");
                foreach(var house in sim.data.sites.Where(s=>s.key=="house").OrderByDescending(s=>s.people).ToArray()){
                    if(sim.Population<60)break;
                    ExpectCampaign(sim.Place("clear",house.x,house.z,false,out _),"Remove a dwelling to exercise recovery");
                }
                ExpectCampaign(sim.Food<4 && sim.Population<60 && !sim.AdvanceCampaign(),"The harbor still needs provisions and homes");
                ExpectCampaign(sim.Place("granary",granary.x,granary.z,false,out _),"Restore the granary");
                for(int i=0;i<4;i++) BuildConnected(sim,"house");
                for(int i=0;i<24 && !sim.CampaignReady;i++)RunCityMonth();
                ExpectCampaign(sim.AdvanceCampaign() && sim.data.won && p.ending.housed>=60 && p.ending.food>=4 &&
                    p.ending.bargain==choice && p.ending.defense=="repelled" && p.ending.relief==(choice=="sent"),"Recovery and ending");
                string ending=JsonUtility.ToJson(p.ending);
                int price=sim.Quote("methone",1,true);
                ExpectCampaign(sim.OrderTrade("methone",1,true,price),"Post-raid fleece order");
                RunCityMonth();
                ExpectCampaign(!sim.AdvanceCampaign() && SaveGame() && LoadGame() &&
                    JsonUtility.ToJson(sim.ProgressRecord.ending)==ending,"Seal the original account after continued play");
                RememberCampaign("coastal-ending-"+choice);
                var result=sim.ProgressRecord.ending;
                outcomes.Add(choice+" won with "+result.housed+" residents and "+result.food+" food");
            }
            foreach (var outcome in new[]{"sacked","defenders-lost"}) {
                StartCity(ReadCandidate(campaignSaves["coastal-kept"]),false);
                var layout=sim.Start.layout;
                if(outcome=="sacked"){
                    int x=layout.target.x-2,z=layout.target.y+1;
                    ExpectCampaign(sim.Place("tower",x,z,false,out _) && sim.At(x,z).workers>0,"Station a supporting tower at the harbor");
                }
                if(outcome=="defenders-lost") {
                    var home=sim.data.sites.Where(h=>h.key=="house" && h.people>=4).OrderBy(h=>h.people).First();
                    foreach(var s in sim.data.sites.Where(h=>h.key=="house" && h!=home).ToArray())
                        ExpectCampaign(sim.Place("clear",s.x,s.z,false,out _),"Reduce the levy to one household");
                }
                sim.Muster();
                sim.Order(-1,outcome=="sacked"?layout.inland:layout.landing);
                ExpectCampaign(sim.data.armyHp>0,"A defending force entered the field");
                RunCoastalSeconds(24.1f);
                for(int i=0;i<100 && !sim.Defeated;i++)RunCoastalSeconds(.5f);
                ExpectCampaign(sim.Defeated && sim.ProgressRecord.raid==outcome && sim.data.enemyHp>0 &&
                    (outcome=="sacked"?sim.data.armyHp>0 && sim.data.enemyHp==sim.Adventure.raiders*sim.figures["Raider"].hp &&
                        sim.ProgressRecord.integrity==0:sim.data.armyHp==0 && sim.ProgressRecord.integrity>0),
                    "Distinct defeat "+outcome);
                sim.ValidateCampaign();
                outcomes.Add(outcome+" with "+sim.data.armyHp+" defender HP, "+sim.data.enemyHp+" attacker HP and "+
                    sim.ProgressRecord.integrity+" harbor integrity");
                if(outcome=="sacked") {
                    RestartCoastalCity();
                    ExpectCampaign(sim.data.episode==0 && !sim.Defeated && sim.ProgressRecord.raid=="dormant","Retry the harbor");
                } else {
                    ExpectCampaign(LoadGame() && sim.data.won && !sim.Defeated,"Load a surviving city after defeat");
                }
            }
            return string.Join(". ",outcomes)+". Reopened both endings and recovered from both defeats.";
        });
    }
}
#endif
