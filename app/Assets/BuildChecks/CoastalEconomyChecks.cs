#if AEGEAN_BUILD_CHECK
using System.Linq;

public partial class AegeanGame {
    void TestCoastalEconomy(Report report) {
        CampaignCheck(report,"Messenian fish, grain and provisions",()=>{
            StartCity(CampaignCatalogue.Current.Start("coastal-watch").NewCity("Normal"),true);
            var market=sim.data.sites.Single(s=>s.key=="market");
            ExpectCampaign(sim.Population<40 && sim.data.goods[12]==0 && sim.ProgressRecord.fishServed==0,"Opening fish and residents");
            var expansion=sim.Start.layout.expansion.Where(p=>p.key=="house").ToArray();
            ExpectCampaign(sim.InstallVendor(market,1) && sim.OpenRoute("methone"),"Open the agora food stall and sea route");
            for(int i=0;i<24 && (sim.ProgressRecord.fishServed==0 || sim.Population<40);i++)RunCityMonth();
            var service=sim.DeliveryAt(market);
            ExpectCampaign(service?.household!=null && service.good==12 && service.shelf.key=="granary" &&
                service.household.people>0 && sim.ProgressRecord.fishServed>0 && sim.Population>=40,"A resident ate local fish");
            int quote=sim.Quote("methone",0,true), coins=sim.data.coins;
            ExpectCampaign(quote==34 && sim.OrderTrade("methone",0,true,quote) && sim.data.coins==coins-quote,"Paid wheat receipt");
            int grain=sim.data.goods[0];
            ExpectCampaign(sim.AdvanceCampaign() && sim.ProgressRecord.waiting==20 && sim.Quote("methone",0,true)==0 &&
                !sim.OrderTrade("methone",0,true,quote) && sim.data.goods[0]==grain && sim.Quote("methone",1,true)>0,
                "Withdrawal preserves wheat and the reduced trade offer");
            foreach(var plot in expansion) ExpectCampaign(sim.Place("house",plot.x,plot.z,plot.rotated,out _),"Build displaced housing");
            var shrine=sim.data.sites.First(s=>s.key=="god6");
            sim.Pray(shrine);
            ExpectCampaign(sim.data.prayerMonths[6]>0 && sim.data.households.Any(t=>t.displaced>0) &&
                sim.data.households.Sum(t=>t.displaced)<=sim.ProgressRecord.waiting,"Prioritize displaced passengers during immigration");
            for(int i=0;i<36 && !sim.CampaignReady;i++)RunCityMonth();
            ExpectCampaign(sim.CampaignReady && sim.Population>=60 && sim.data.sites.Sum(s=>s.displaced)==20 &&
                sim.ProgressRecord.waiting==0 && sim.Food>=4,"Twenty residents housed before bargain");
            RememberCampaign("coastal-bargain");
            foreach(var choice in new[]{"sent","kept"}){
                StartCity(ReadCandidate(campaignSaves["coastal-bargain"]),false);
                int reserve=sim.Food;
                ExpectCampaign(sim.AdvanceCampaign(choice) && sim.ProgressRecord.settled==20 &&
                    sim.Food==reserve-(choice=="sent"?4:0) && sim.ProgressRecord.bargain==choice &&
                    sim.ProgressRecord.raid=="preparing" && System.Math.Abs(sim.ProgressRecord.deadline-sim.CityMonths-3)<.0001,
                    "Exactly one provisions commitment: "+choice);
                RememberCampaign("coastal-"+choice);
            }
            return "Traced wharf fish from granary to household, bought wheat at 34, housed 20 arrivals and exercised both provisions commitments.";
        });
    }
}
#endif
