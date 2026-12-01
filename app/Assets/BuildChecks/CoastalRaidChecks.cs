#if AEGEAN_BUILD_CHECK
using System;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    string coastalBattleSave, sackedHarbor, lostDefenders;
    void TestCoastalRaid(Report report) {
        foreach(string choice in new[]{"sent","kept"}) {
            CampaignCheck(report,"coastal defense · "+choice,()=>{
                StartCity(JsonUtility.FromJson<CitySave>(coastalBargainSave),false);
                // Isolate the BC rollover boundary from each ordinary-play branch.
                var rollover=new CitySimulation(ReadCandidate(coastalBargainSave),false);
                rollover.data.month=10;
                rollover.data.monthSeconds=4;
                ExpectCampaign(rollover.AdvanceCampaign(choice),"Rollover warning");
                int openingYear=rollover.data.year;
                for(int m=0;m<3;m++)rollover.TickMonth();
                rollover.data.monthSeconds=3.99f;
                rollover.CheckRaidDeadline();
                ExpectCampaign(rollover.ProgressRecord.raid=="preparing","Early landing across BC year");
                rollover.data.monthSeconds=4;
                rollover.CheckRaidDeadline();
                ExpectCampaign(rollover.CoastalBattle && rollover.data.year==openingYear-1,"BC rollover landing");
                page="";
                AdvanceCityTime(4);
                for(int n=0;n<12 && !sim.CampaignReady;n++)AdvanceCityTime(8);
                sim.Muster();
                var target=sim.Adventure.layout.target;
                int locals=sim.data.companies.Sum(c=>c.size);
                ExpectCampaign(locals>0,"No local levy at "+sim.Population+" residents");
                sim.Order(-1,target);
                ExpectCampaign(sim.AdvanceCampaign(choice),"Entering warning");
                double start=sim.CityMonths;
                RememberCampaign("bargain-"+choice);
                page="";paused=true;
                AdvanceCityTime(1);
                ExpectCampaign(sim.CityMonths==start,"Clock moved on pause");
                paused=false;
                for(int n=0;n<95;n++)AdvanceCityTime(.25f);
                ExpectCampaign(sim.ProgressRecord.raid=="preparing" &&
                    sim.Quote("methone",1,true)==60 && SaveGame() && LoadGame(),"Fractional warning reload");
                if(choice=="sent")RememberCampaign("warning");
                AdvanceCityTime(.25f);
                var p=sim.ProgressRecord;
                ExpectCampaign(Math.Abs(sim.CityMonths-start-3)<.0001 && p.raid=="fighting" && p.integrity==100 &&
                    p.reliefDelivered==(choice=="sent") && sim.data.raiders==2 && sim.data.invaderPlaced &&
                    !sim.OrderTrade("methone",1,true,60) && !sim.OrderTrade("methone",3,false,145),"Landing or sea orders");
                if(choice=="sent"){
                    report.Measure(CampaignMechanics,"Lookout warning",(int)Math.Round(sim.CityMonths-start),"city months");
                    report.Measure(CampaignMechanics,"Sea Peoples landing",sim.data.raiders,"soldiers");
                    report.Measure(CampaignMechanics,"Harbor integrity",p.integrity,"points");
                }
                var ally=sim.data.companies.SingleOrDefault(c=>c.affiliation=="arcadian");
                ExpectCampaign((ally!=null)==(choice=="sent"),"Arcadian promise");
                if(ally!=null) {
                    ExpectCampaign(ally.size==4 && ally.x==sim.Adventure.layout.inland.x,"Overland arrival");
                    report.Measure(CampaignMechanics,"Inland relief",ally.size,"soldiers");
                    sim.Order(1<<ally.id,target);
                    sim.Muster();
                    ExpectCampaign(sim.data.companies.Contains(ally) && ally.tx==target.x,"Muster lost allied orders");
                }
                sim.data.pendingBlessings |= 1 | (1<<9);
                ExpectCampaign(SaveGame() && LoadGame(),"Combat reload");
                int hp=sim.data.enemyHp;
                foreach(int god in new[]{0,9})sim.Pray(new Site{key="god"+god,workers=1});
                ExpectCampaign(sim.data.enemyHp==hp && sim.data.prayerMonths[0]==0 && sim.data.prayerMonths[9]==0,"Direct prayer");
                if(choice=="sent"){coastalBattleSave=CaptureCity();RememberCampaign("combat");}
                int catchBefore=sim.data.produced[12];
                sim.TickMonth();
                ExpectCampaign(sim.ProgressRecord.raid=="fighting" && sim.data.enemyHp==hp && sim.data.pendingBlessings!=0 &&
                    sim.data.produced[12]>catchBefore,"Pending prayer or fishing");
                for(int n=0;n<3600 && sim.ProgressRecord.raid=="fighting";n++)sim.Walk(1f/30);
                ExpectCampaign(sim.ProgressRecord.raid=="repelled","Raid result "+sim.ProgressRecord.raid+" with "+locals+" levy");
                ExpectCampaign(sim.Quote("methone",1,true)==60 && sim.Quote("methone",0,true)==0,"Recovery market");
                if(choice=="sent"){
                    RememberCampaign("recovery");
                    var recovery=CaptureCity();
                    foreach(int id in CitySimulation.FoodIds)sim.Withdraw(id,sim.data.goods[id]);
                    ExpectCampaign(!sim.AdvanceCampaign(),"Repulse completed city without food");
                    StartCity(JsonUtility.FromJson<CitySave>(recovery),false);
                }
                for(int n=0;n<24 && !sim.CampaignReady;n++)RunCityMonth();
                ExpectCampaign(sim.AdvanceCampaign() && sim.data.won,"Recovery goals");
                var end=sim.ProgressRecord.ending;
                string record=JsonUtility.ToJson(end);
                sim.Withdraw(12,2);
                var garden=sim.data.sites.First(s=>s.key=="garden");
                var tile=new Vector2Int(garden.x,garden.z);
                ExpectCampaign(sim.ClearLand(tile,tile,out _,out _) && SaveGame() && LoadGame() &&
                    record==JsonUtility.ToJson(sim.ProgressRecord.ending),"Coastal governance snapshot");
                RememberCampaign("coastal-ending-"+choice);
                return locals+" local defenders, "+(choice=="sent"?4:0)+" Arcadians, "+end.housed+" residents and "+end.food+" food at victory.";
            });
        }
        CampaignCheck(report,"coastal defeat and recovery",()=>{
            StartCity(JsonUtility.FromJson<CitySave>(coastalBattleSave),false);
            sim.data.companies.RemoveAll(c=>c.affiliation=="arcadian");
            ExpectCampaign(SaveGame() && LoadGame() && sim.ProgressRecord.reliefDelivered &&
                sim.data.companies.All(c=>c.affiliation!="arcadian"),"Dead relief reappeared");
            sim.Order(-1,sim.Adventure.layout.inland,true);
            for(int n=0;n<3600 && !sim.Defeated;n++)sim.Walk(1f/30);
            ExpectCampaign(sim.ProgressRecord.raid=="sacked" && sim.data.companies.Count>0,"Undefended target");
            sackedHarbor=CaptureCity();
            string saved=System.IO.File.ReadAllText(savePath);
            RestartCoastalCity();
            ExpectCampaign(sim.data.episode==0 && sim.ProgressRecord.raid=="dormant" &&
                System.IO.File.ReadAllText(savePath)==saved && LoadGame(),"Restart or return to save");
            var defender=sim.data.companies.First();
            sim.data.companies.RemoveAll(c=>c!=defender);
            defender.hp=1;defender.x=sim.data.invaderX;defender.z=sim.data.invaderZ;
            sim.Order(-1,sim.Adventure.layout.landing);
            for(int n=0;n<90 && !sim.Defeated;n++)sim.Walk(1f/30);
            ExpectCampaign(sim.ProgressRecord.raid=="defenders-lost" && sim.data.enemyHp>0,"Last company defeated");
            lostDefenders=CaptureCity();
            var greek=new CitySimulation(new CitySave{map=0,military=true},true);
            foreach(int god in new[]{0,9}) {
                greek.data.raiders=1;greek.data.enemyHp=20;
                greek.Pray(new Site{key="god"+god,workers=1});
                ExpectCampaign(greek.data.raiders==0 && greek.data.enemyHp==0,"Greek prayer control");
            }
            return "A sack with survivors and loss of the last engaged defender each ended play. Restart preserved the saved battle.";
        });
    }
}
#endif
