#if AEGEAN_BUILD_CHECK
using System;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    // Keep the balance probes independent of the playable city's industries and bonuses.
    static StartDefinition BalanceTown() {
        var town = JsonUtility.FromJson<StartDefinition>(JsonUtility.ToJson(CampaignCatalogue.Current.Start("kallipolis")));
        town.layout = new CampaignLayout {
            year=1196, funds=2450, cameraX=26, cameraZ=25,
            roads=new[]{new CampaignRoad { x=16, z=25, dx=1, length=18 }},
            sites=new[]{16,18,26,28}.Select(x => new CampaignPlot { key="house", x=x, z=23, level=1, people=12 }).ToArray(),
            expansion=new[]{new CampaignPlot { key="house", x=30, z=23 }},
            stock=Array.Empty<CampaignStock>()
        };
        return town;
    }

    static void TestStandaloneBalance(Report report) {
        var start = BalanceTown();
        foreach (string difficulty in start.difficulties) {
            try {
                var city = new CitySimulation(start.NewCity(difficulty),true,start);
                void Observe(string group,string name,int value,string unit) {
                    report.Measure(group,name,value,unit,difficulty);
                }
                var plot = start.layout.expansion.First(s => s.key == "house");
                if (!city.Place("house",plot.x,plot.z,plot.rotated,out var problem))
                    throw new InvalidOperationException("Test household plot: " + problem);
                var home = city.At(plot.x,plot.z);
                for (int step = 0; step < 4000 && home.awaitingHousehold; step++)
                    city.StepHouseholds(1f/30);
                if (home.awaitingHousehold) throw new InvalidOperationException("Cart failed to unload at the test house.");
                Observe("housing","First household",home.people,"people");

                for (int x=15;x>=8;x--) city.Place("road",x,25,false,out _);
                for (int x=34;x<=45;x++) city.Place("road",x,25,false,out _);
                BuildConnected(city,"store");
                BuildConnected(city,"trade");
                BuildConnected(city,"armor");
                int cash = city.data.coins;
                int bronze = Array.IndexOf(CitySimulation.Goods,"Bronze");
                if (!city.Trade(bronze,true))
                    throw new InvalidOperationException(city.News);
                Observe("trade","Kallipolis bronze purchase",cash-city.data.coins,"drachmas/load");
                var armory = city.data.sites.First(s => s.key == "armor");
                int risk = armory.risk, armor = city.data.goods[7];
                city.TickMonth();
                Observe("hazards","Unpatrolled armory fire gain",armory.risk-risk,"risk/month");
                for (int i = 0; i < 12 && city.data.goods[7] == armor; i++) city.TickMonth();
                Observe("production","First bronze conversion",city.data.goods[7]-armor,"loads");
                if (city.data.goods[bronze] != 0) throw new InvalidOperationException("Armory retained its input.");

                // Replace the test district with a measured district of ordinary, unserviced huts.
                // Keep the original roads and immigration entries. Reserve palace access before filling the lots.
                foreach (var site in city.data.sites.Where(s => !s.Road).ToArray())
                    if (!city.Place("clear",site.x,site.z,false,out problem)) throw new InvalidOperationException(problem);
                BuildConnected(city,"palace");
                for (int i = 0; i < 10; i++) BuildConnected(city,"house");
                for (int month = 0; month < 36 && city.Population < 100; month++) {
                    for (int step = 0; step < 240; step++) city.Walk(1f/30);
                    city.TickMonth();
                }
                if (city.Population != 100) throw new InvalidOperationException("Ten unserviced homes housed " + city.Population);
                city.SetWages(1);
                city.SetWages(0);
                Observe("workforce","Workers from 100 residents",city.Workforce,"people");
                int connectedDemand = city.data.sites.Where(s => s.net >= 0).Sum(CitySimulation.JobsNeeded);
                if (city.Employed != Math.Min(connectedDemand,city.Workforce))
                    throw new InvalidOperationException("Connected workplaces did not receive their share of workers.");
                city.Muster();
                Observe("defense","Muster from 100 residents",city.data.companies.Sum(c => c.size),"soldiers");
                report.steps.Add(new TestStep("Standalone balance on " + difficulty,true,"Completed six city operations."));
            } catch (Exception error) {
                report.steps.Add(new TestStep("Standalone balance on " + difficulty,false,error.ToString()));
            }
        }
    }
    static void BuildConnected(CitySimulation city, string key) {
        var rule = city.rules[key];
        for (int z = 0; z <= city.land.depth-rule.h; z++) {
            for (int x = 0; x <= city.land.width-rule.w; x++) {
                var candidate = new Site {key=key,rule=rule,x=x,z=z};
                if (city.Gate(candidate).x >= 0 && city.Place(key,x,z,false,out _)) return;
            }
        }
        throw new InvalidOperationException("No connected building plot for " + key);
    }

}
#endif
