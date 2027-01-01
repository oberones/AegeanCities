#if AEGEAN_BUILD_CHECK
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    void CheckUnguidedTown(string id) {
        ExpectCampaign(sim.Start.id == id && sim.Adventure == null && sim.Lesson == null && sim.GoalTarget == 0 &&
            string.IsNullOrEmpty(sim.data.lessonId) && string.IsNullOrEmpty(sim.data.adventureId) &&
            sim.data.tutorialStep == 0 && !sim.data.won && !sim.Defeated && page != "adventure", id + " showed an objective or ended");
    }

    void TestKallipolisGrowth(Report report) {
        CampaignCheck(report,"Kallipolis service and occupied expansion",()=>{
            StartCity(CampaignCatalogue.Current.Start("kallipolis").NewCity("Normal"),true);
            CheckUnguidedTown("kallipolis");
            var town = sim.data.sites;
            var originalHomes = town.Where(s => s.key == "house" && s.people > 0).ToArray();
            var market = town.Single(s => s.key == "market");
            var well = town.Single(s => s.key == "well");
            var fishery = town.Single(s => s.key == "fish");
            var granary = town.Single(s => s.key == "granary");
            ExpectCampaign(originalHomes.Length > 0 && sim.Food > 0 && (market.vendors & 1) != 0 &&
                new[]{well,market,fishery,granary}.All(s => s.workers > 0 && s.net == originalHomes[0].net),
                "The founding homes, services and food chain need a staffed common road network");
            for (int month = 0; month < 6 && !originalHomes.Any(s => s.food > 0); month++) RunCityMonth();
            ExpectCampaign(originalHomes.Any(s => s.food > 0),"Founding food vendor did not serve an occupied household");

            const int x = 34, roadZ = 25;
            ExpectCampaign(sim.At(x - 1,roadZ)?.Road == true && sim.At(x,roadZ) == null,"East end of quay road");
            ExpectCampaign(sim.Place("road",x,roadZ,false,out var reason),"Road extension: " + reason);
            ExpectCampaign(sim.Place("house",x,roadZ - 2,false,out reason),"Housing beside extension: " + reason);
            var house = sim.At(x,roadZ - 2);
            ExpectCampaign(house.awaitingHousehold && sim.data.households.Any(t => t.homeX == x && t.homeZ == roadZ - 2),
                "No household took the extended road");
            for (int month = 0; month < 10 && house.people == 0; month++) RunCityMonth();
            Inspect(new Vector2Int(house.x,house.z));
            ExpectCampaign(selected == house && page == "inspect" && house.people > 0 && !house.awaitingHousehold &&
                town.Count(s => s.key == "house" && s.people > 0) > originalHomes.Length,"The new occupied home could not be inspected");
            CheckUnguidedTown("kallipolis");
            RememberCampaign("kallipolis-grown");
            return $"{originalHomes.Length} founding households. Food vendor served an occupied home. Quay road extended to ({x},{roadZ}), new home at ({house.x},{house.z}) inspected with {house.people} residents.";
        });
    }

    int ObserveFishHarvests(int months) {
        var granary = sim.data.sites.Single(s => s.key == "granary");
        int harvests = 0;
        for (int month = 0; month < months; month++) {
            for (int step = 0; step < 240; step++) sim.Walk(1f / 30);
            int before = granary.stored[12];
            sim.TickMonth();
            if (granary.stored[12] > before) harvests++;
        }
        return harvests;
    }

    bool ResumedOpenPlayProducesFood() {
        return ObserveFishHarvests(4) > 0 && sim.Population > 0 && !sim.data.won && sim.GoalTarget == 0;
    }

    void TestOpenPlayFood(Report report) {
        CampaignCheck(report,"Open play neighborhoods and food",()=>{
            var start = CampaignCatalogue.Current.Start("open-play");
            foreach (var level in RulesFile.Difficulties) {
                var city = new CitySimulation(start.NewCity(level),true);
                var entrance = city.At(31,0);
                ExpectCampaign(city.land.arrivals.Contains(new Vector2Int(31,0)) && entrance?.key == "road" &&
                    city.data.sites.Count == 37 && city.data.sites.All(s => s.key == "road" && s.net == entrance.net) &&
                    Enumerable.Range(19,15).All(z => city.At(34,z)?.key == "road"),
                    level + ": expected one road from the boundary entrance to the waterfront");
                ExpectCampaign(city.Population == 0 && city.data.households.Count == 0 && city.Food == 0 && city.data.coins == 2600,
                    level + ": unexpected starting households, food or funds");
            }
            var choices = start.layout.expansion.Where(p => p.key == "house").ToArray();
            ExpectCampaign(choices.Length >= 2 && Mathf.Abs(choices[0].x - choices[1].x) +
                Mathf.Abs(choices[0].z - choices[1].z) >= 8,"Two distinct neighborhoods required");
            var neighborhoods = new List<string>();
            foreach (var choice in choices.Take(2)) {
                StartCity(start.NewCity("Normal"),true);
                CheckUnguidedTown("open-play");
                ExpectCampaign(sim.Place("house",choice.x,choice.z,false,out var reason),"Housing: " + reason);
                var house = sim.At(choice.x,choice.z);
                ExpectCampaign(sim.data.households.Any(t => t.homeX == choice.x && t.homeZ == choice.z),"Unreachable neighborhood");
                for (int month = 0; month < 10 && house.people == 0; month++) RunCityMonth();
                ExpectCampaign(house.people > 0 && !house.awaitingHousehold,"Household did not arrive");
                neighborhoods.Add($"({choice.x},{choice.z})");
            }
            // Build the waterfront in the second city using the same purchases as the player.
            ExpectCampaign(sim.Place("house",choices[0].x,choices[0].z,false,out var why),"Second occupied neighborhood: " + why);
            ExpectCampaign(sim.Place("fish",35,26,false,out why),"Fishing wharf: " + why);
            ExpectCampaign(sim.Place("granary",31,22,false,out why),"Granary: " + why);
            ExpectCampaign(sim.Place("market",31,25,false,out why),"Market: " + why);
            ExpectCampaign(sim.InstallVendor(sim.At(31,25),1),"Food vendor could not open");
            ExpectCampaign(sim.Place("well",32,28,false,out why),"Well: " + why);
            int harvests = ObserveFishHarvests(9);
            var shelf = sim.data.sites.Single(s => s.key == "granary");
            var homes = sim.data.sites.Where(s => s.key == "house").ToArray();
            ExpectCampaign(harvests >= 3 && shelf.stored[12] > 0 && homes.All(s => s.people > 0) && homes.Any(s => s.food > 0),
                "Fish must be landed in several months, stored, and served to the new households");
            CheckUnguidedTown("open-play");
            RememberCampaign("open-play-fed");
            return $"All five difficulties began with one road from the map edge. First homes at {string.Join(" and ",neighborhoods)} both attracted residents. Player-built services supplied {harvests} catches in nine months, {shelf.stored[12]} fish loads in the granary and {sim.Population} residents.";
        });
    }
}
#endif
