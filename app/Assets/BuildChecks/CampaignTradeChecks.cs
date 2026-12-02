#if AEGEAN_BUILD_CHECK
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    static void ExpectCampaign(bool condition, string failure) {
        if (!condition) throw new System.InvalidOperationException(failure);
    }
    void CampaignCheck(Report report, string name, System.Func<string> run) {
        try { report.steps.Add(new TestStep(name,true,run())); }
        catch (System.Exception e) { report.steps.Add(new TestStep(name,false,e.ToString())); }
    }
    void RunCityMonth() {
        for (int i=0;i<240;i++) sim.Walk(1f/30);
        sim.TickMonth();
    }
    void TestOpeningTrade(Report r) {
        CampaignCheck(r,"opening trade and refused shipments",()=>{
            StartCity(CampaignCatalogue.Current.Start("broken-route").NewCity("Normal"),true);
            var store=sim.data.sites.Single(s=>s.key=="store");
            var post=sim.data.sites.Single(s=>s.key=="trade");
            int oil=sim.data.goods[3], coins=sim.data.coins;
            ExpectCampaign(sim.OpenRoute("alashiya") && sim.OpenRoute("alashiya") &&
                sim.ProgressRecord.routes.Count==1 && sim.Quote("alashiya",3,false)==51 &&
                sim.OrderTrade("alashiya",3,false,51) && sim.data.coins==coins+51 && sim.data.goods[3]==oil-1,"Oil sale");
            coins=sim.data.coins;
            sim.data.coins=75;
            bool refused=!sim.OrderTrade("alashiya",6,true,76);
            sim.data.coins=coins;
            sim.SetStorageOrder(store,6,false);
            refused &= !sim.OrderTrade("alashiya",6,true,76);
            sim.SetStorageOrder(store,6,true);
            int workers=post.workers;post.workers=0;
            refused &= !sim.OrderTrade("alashiya",6,true,76);post.workers=workers;
            int filled=sim.Deliver(6,CitySimulation.StorageLimit);
            refused &= filled==CitySimulation.StorageLimit && !sim.OrderTrade("alashiya",6,true,76);
            sim.Withdraw(6,filled);
            ExpectCampaign(refused && sim.ProgressRecord.bronzeBought==0 && sim.data.coins==coins, "Blocked shipments");
            ExpectCampaign(sim.OrderTrade("alashiya",6,true,76) && sim.data.coins==coins-76 &&
                sim.data.goods[6]==1 && sim.CampaignReady,"Paid receipt");
            return "Sold one load of oil for 51 and bought one load of bronze for 76. Refused orders earned no credit.";
        });
    }
    void TestBronzeRouteClosure(Report r) {
        CampaignCheck(r,"bronze route closure",()=>{
            StartCity(CampaignCatalogue.Current.Start("broken-route").NewCity("Normal"),true);
            var kythera=sim.Adventure.partners.Single(p=>p.id=="kythera");
            ExpectCampaign(!sim.Visible(kythera) && sim.OpenRoute("alashiya") &&
                sim.OrderTrade("alashiya",3,false,51) && sim.OrderTrade("alashiya",6,true,76) && sim.AdvanceCampaign(),"Open episode");
            ExpectCampaign(!sim.OrderTrade("alashiya",6,true,76) && sim.Quote("alashiya",6,true)==112 &&
                sim.OrderTrade("alashiya",6,true,112),"Increased price and stale quote");
            for (int i=0;i<18 && sim.data.goods[6]>0;i++) RunCityMonth();
            ExpectCampaign(sim.ProgressRecord.armorMade>=1 && sim.AdvanceCampaign() &&
                sim.Visible(kythera) && sim.RouteState(kythera)=="Unopened","Closure");
            var workshop=sim.data.sites.Single(s=>s.key=="armor");
            int armor=sim.data.goods[7];
            RunCityMonth();
            ExpectCampaign(!sim.HasBronze(workshop) && sim.data.goods[7]==armor &&
                sim.Quote("alashiya",6,true)==0 && !sim.OrderTrade("kythera",6,true,98),"Closed route and workshop shortage");
            RememberCampaign("closure");
            ExpectCampaign(SaveGame() && LoadGame() && sim.RouteState(kythera)=="Unopened" && sim.OpenRoute("kythera"),"Resume closed port");
            for (int i=0;i<4;i++) ExpectCampaign(sim.OrderTrade("kythera",6,true,98),"Replacement receipt");
            for (int i=0;i<24 && sim.data.goods[7]<4;i++) RunCityMonth();
            ExpectCampaign(sim.data.goods[7]>=4 && sim.ProgressRecord.kytheraReceived==4 && sim.Quote("kythera",0,false)==22 &&
                sim.Quote("kythera",3,false)==57,"Replacement production and export offers");
            return "Alashiya closed after the shortage purchase at 112. Kythera supplied bronze at 98 and the local armory resumed.";
        });
    }
}
#endif
