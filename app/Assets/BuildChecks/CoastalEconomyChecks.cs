#if AEGEAN_BUILD_CHECK
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    string coastalBargainSave;

    void TestCoastalStoresAndResettlement(Report report) {
        CampaignCheck(report,"coastal resettlement",()=>{
            ExpectCampaign(sim.BargainDue && sim.ProgressRecord.waiting==20 && sim.Quote("methone",0,true)==0 &&
                sim.Quote("methone",1,true)==60 && !sim.AdvanceCampaign("kept"),"Poor harvest and arrival");
            report.Measure(CampaignMechanics,"Displaced wave",sim.ProgressRecord.waiting,"residents");
            var houses=sim.data.sites.Where(s=>s.key=="house").ToArray();
            string entry=JsonUtility.ToJson(sim.data);
            foreach(var h in houses) {
                h.people=sim.housing[h.level].capacity;
                sim.MoveResidents(h,h.people,4);
            }
            var shrine=new Site{key="god6",workers=1};
            sim.Pray(shrine);
            ExpectCampaign((sim.data.pendingBlessings & 64)!=0 && sim.ProgressRecord.waiting==20,"Immigration blessing should wait");
            houses[0].people-=6;
            sim.data.prayerMonths[6]=0;
            sim.Pray(shrine);
            ExpectCampaign(houses[0].displaced==0 && sim.ProgressRecord.waiting==20 &&
                sim.data.households.Sum(t=>t.displaced)==6,"Blessing must reserve the six places before settlement");
            FinishIncoming(sim);
            ExpectCampaign(houses[0].displaced==6 && sim.ProgressRecord.waiting==14,"Six vacancies at the sanctuary");
            ExpectCampaign(SaveGame() && LoadGame() && sim.ProgressRecord.waiting==14,"Partial settlement on disk");
            RememberCampaign("partial-resettlement");
            // At monthly blessing time a reloaded pending prayer uses the same queue as the direct prayer.
            var retry=new CitySimulation(ReadCandidate(campaignSaves["partial-resettlement"]),false);
            var vacancy=retry.data.sites.First(h=>h.key=="house" && h.displaced==0);
            vacancy.people-=6;
            retry.data.pendingBlessings|=64;
            retry.MonthOfFaith();
            FinishIncoming(retry);
            ExpectCampaign(vacancy.displaced==6 && retry.ProgressRecord.waiting==8 && (retry.data.pendingBlessings&64)==0,"Pending blessing allocation");
            var reduced=new CitySimulation(JsonUtility.FromJson<CitySave>(JsonUtility.ToJson(sim.data)),false);
            var home=reduced.data.sites.Single(h=>h.displaced==6);
            reduced.MoveResidents(home,home.people-2,4);
            ExpectCampaign(home.displaced==4 && reduced.ProgressRecord.waiting==16,"Displaced occupants after capacity loss");
            var occupied=sim.data.sites.Single(h=>h.displaced==6);
            var tile=new Vector2Int(occupied.x,occupied.z);
            ExpectCampaign(sim.ClearLand(tile,tile,out _,out _) && sim.ProgressRecord.waiting==20,"Displacement after demolition");
            StartCity(JsonUtility.FromJson<CitySave>(entry),false);
            foreach(var plot in sim.Adventure.layout.expansion)
                ExpectCampaign(sim.Place(plot.key,plot.x,plot.z,false,out _),"Expansion plot");
            // A reload can leave a previously requested immigration blessing pending.
            sim.data.pendingBlessings |= 64;
            ExpectCampaign(SaveGame() && LoadGame(),"Pending immigration save");
            for(int n=0;n<36 && !sim.CampaignReady;n++)RunCityMonth();
            ExpectCampaign(sim.ProgressRecord.waiting==0 && sim.data.sites.Sum(h=>h.displaced)==20 &&
                sim.data.sites.All(h=>h.displaced<=h.people) && sim.Population>=60 && sim.Food>=4 &&
                (sim.data.pendingBlessings & 64)==0,"Resettlement or provisions: "+sim.Population+" housed, "+sim.Food+" food, "+sim.ProgressRecord.waiting+" waiting, "+
                sim.data.sites.Sum(h=>h.displaced)+" displaced residents housed, pending blessings "+sim.data.pendingBlessings);
            // Replay the actual port without the sanctuary probe for the two defenses.
            StartCity(JsonUtility.FromJson<CitySave>(entry),false);
            foreach(var plot in sim.Adventure.layout.expansion)sim.Place(plot.key,plot.x,plot.z,false,out _);
            for(int n=0;n<36 && (!sim.CampaignReady || sim.Recruitable(false)<8);n++)RunCityMonth();
            ExpectCampaign(sim.CampaignReady && sim.Recruitable(false)>=8,"Ordinary housing and local muster");
            coastalBargainSave=JsonUtility.ToJson(sim.data);
            return "Six spaces housed six of twenty. Demolition returned them to the queue. At the bargain, "+sim.Population+" residents held "+sim.Food+" food.";
        });
    }

    void TestProvisionsChoice(Report report) {
        CampaignCheck(report,"coastal provisions bargain",()=>{
            foreach(string choice in new[]{"sent","kept"}) {
                StartCity(JsonUtility.FromJson<CitySave>(coastalBargainSave),false);
                int food=sim.Food;
                ExpectCampaign(sim.AdvanceCampaign(choice) && sim.Food==food-(choice=="sent"?4:0) &&
                    sim.ProgressRecord.settled==20 && sim.ProgressRecord.bargain==choice &&
                    !sim.AdvanceCampaign(choice) && SaveGame() && LoadGame() && sim.ProgressRecord.bargain==choice,
                    "Bargain commit or retry: "+choice);
                if(choice=="sent")report.Measure(CampaignMechanics,"Provisions sent",food-sim.Food,"loads");
            }
            return "Both choices required 20 newcomers, 60 residents and four food. Sending spent four once. Keeping spent zero.";
        });
    }

    void TestCoastalFishService(Report report) {
        var randomState = Random.state;
        try {
            Random.InitState(1200);
            var adventure = CampaignCatalogue.Current.adventures.Single(a => a.id == "coastal-watch");
            StartCity(adventure.NewCity("Normal"), true);
            Site SiteOf(string key) => sim.data.sites.Single(s => s.key == key);

            const int wheat = 0, fish = 12;
            var granary = SiteOf("granary");
            for (int month = 0; month < 24 && granary.stored[fish] == 0; month++) sim.TickMonth();
            bool catchStored = granary.stored[fish] > 0 && sim.DeliveryAt(SiteOf("fish"))?.shelf == granary &&
                sim.ProgressRecord.fishServed == 0;
            bool imported = sim.OpenRoute("methone") && sim.OrderTrade("methone", wheat, true, sim.Quote("methone", wheat, true));
            bool resumed = SaveGame() && LoadGame() && sim.ProgressRecord.fishServed == 0;
            var agora = SiteOf("market");
            granary = SiteOf("granary");
            bool installed = sim.InstallVendor(agora, 1);
            bool wheatServed = false, countedActualFish = true, traced = false;
            for (int step = 0; step < 240 * 36 && !traced; step++) {
                int oldWheat = granary.stored[wheat], oldFish = granary.stored[fish], credit = sim.ProgressRecord.fishServed;
                sim.Walk(1f / 30);
                wheatServed |= granary.stored[wheat] < oldWheat;
                int fishTaken = oldFish - granary.stored[fish];
                countedActualFish &= sim.ProgressRecord.fishServed == credit + fishTaken;
                if (fishTaken > 0) {
                    var receipt = sim.DeliveryAt(agora);
                    traced = receipt?.good == fish && receipt.shelf == granary && receipt.household?.food == 12 &&
                        sim.DeliveryAt(receipt.household) == receipt && granary.stored[wheat] == 0;
                }
                if ((step+1) % 240 == 0) sim.TickMonth();
            }
            int served = sim.ProgressRecord.fishServed;
            bool reopened = SaveGame() && LoadGame() && sim.ProgressRecord.fishServed == served;
            for (int month=0; month<36 && !sim.CampaignReady; month++) RunCityMonth();
            bool advanced = sim.CampaignReady && sim.AdvanceCampaign() && sim.Chapter.title == "More Mouths to Feed";
            report.steps.Add(new TestStep("coastal fish served by the agora",
                catchStored && imported && resumed && installed && wheatServed && countedActualFish && traced && reopened && advanced,
                $"Catch on shelf {catchStored}, wheat imported {imported}, resumed {resumed}, vendor installed {installed}, " +
                $"wheat served {wheatServed}, fish loads credited {served}, matched withdrawals {countedActualFish}, " +
                $"traced to home {traced}, credit reopened {reopened}, episode advanced {advanced}."));
        } finally {
            Random.state = randomState;
        }
    }
}
#endif
