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

    static string TrialKallipolis(string difficulty, int seed, bool reload) {
        var start = CampaignCatalogue.Current.Start("kallipolis");
        Random.InitState(seed);
        var city = new CitySimulation(start.NewCity(difficulty),true);
        int initial = city.Population, count = city.data.sites.Count, funds = city.data.coins;
        ExpectCampaign(initial >= 500 && initial <= 600 && city.HasTemple(1) &&
            city.data.sites.All(s => s.net >= 0 && s.workers == CitySimulation.JobsNeeded(s)), "Opening population or staffing");
        var homes = city.data.sites.Where(s => s.people > 0).Select(s => new Vector2Int(s.x,s.z)).ToArray();
        var openingStock = city.data.goods.ToArray();
        var served = new HashSet<Vector2Int>();
        int gaps = 0, festivals = 0, lessons = 0;
        for (int month = 1; month <= 60; month++) {
            if (reload && month == 31)
                city = new CitySimulation(JsonUtility.FromJson<CitySave>(JsonUtility.ToJson(city.data)),false);
            for (int frame = 0; frame < 240; frame++) city.Walk(1f/30);
            int before = city.data.coins;
            city.TickMonth();
            ExpectCampaign(city.Population >= 500 && city.Employed == city.Jobs && city.data.coins >= before &&
                city.data.sites.Count == count && city.Food > 0, "Lost population, staff, income, buildings or food in month "+month);
            if (month <= 30) continue;
            foreach (var tile in homes) {
                var home = city.At(tile.x,tile.y);
                ExpectCampaign(home.people > 0 && home.health >= 80, "Unhealthy or vacant home at "+tile);
                if (home.food > 0 && home.water > 0 && home.oil > 0 && home.fleece > 0) served.Add(tile);
                if (home.food == 0 || home.water == 0) gaps++;
                if (home.athletics > 0 && home.theater > 0 && home.level >= 4) festivals++;
                if (home.philosophy > 0) lessons++;
            }
        }
        ExpectCampaign(served.Count == homes.Length && gaps < homes.Length && festivals >= 60 && lessons >= 12,
            $"Served {served.Count}/{homes.Length}, {gaps} gaps, {festivals} festival and {lessons} philosophy observations");
        foreach (string good in new[]{"Fish","Fleece","Olive oil","Wine","Armor","Sculpture","Horses"}) {
            int index = System.Array.IndexOf(CitySimulation.Goods,good);
            ExpectCampaign(city.data.goods[index] > openingStock[index], "Missing surplus of "+good);
        }
        return $"{initial} to {city.Population} residents, +{city.data.coins-funds} drachmas, {served.Count} supplied homes, {gaps} monthly food or water gaps";
    }

    void TestKallipolisGrowth(Report report) {
        var state = Random.state;
        try {
            int seed = 1200;
            foreach (string difficulty in RulesFile.Difficulties) {
                CampaignCheck(report,"Five years in Kallipolis on "+difficulty,() =>
                    TrialKallipolis(difficulty,seed++,false)+" / with reload: "+TrialKallipolis(difficulty,seed++,true));
            }
        } finally { Random.state = state; }

        CampaignCheck(report,"Kallipolis service and occupied expansion",()=>{
            StartCity(CampaignCatalogue.Current.Start("kallipolis").NewCity("Normal"),true);
            CheckUnguidedTown("kallipolis");
            var plot = sim.Start.layout.expansion.First(p => p.key == "house");
            ExpectCampaign(sim.Place("road",21,7,false,out var why),"Extend northern street: "+why);
            ExpectCampaign(sim.Place("house",plot.x,plot.z,false,out why),"New housing: "+why);
            var house = sim.At(plot.x,plot.z);
            ExpectCampaign(house.awaitingHousehold && sim.ReservedPlaces(house) > 0,"No arriving household");
            for (int month = 0; month < 10 && house.people == 0; month++) RunCityMonth();
            Inspect(new Vector2Int(house.x,house.z));
            ExpectCampaign(selected == house && page == "inspect" && house.people > 0 && !house.awaitingHousehold,"New household inspection");
            CheckUnguidedTown("kallipolis");
            RememberCampaign("kallipolis-grown");
            return $"Extended the street and inspected {house.people} new residents.";
        });
        CampaignCheck(report,"Kallipolis management and guide changes",()=>{
            StartCity(CampaignCatalogue.Current.Start("kallipolis").NewCity("Normal"),true);
            int coins = sim.data.coins;
            ExpectCampaign(sim.Trade(12,false) && sim.data.coins > coins,"Fish export");
            sim.Pray(GuideExample("god1"));
            ExpectCampaign(sim.data.goods[17] == 5,"Poseidon prayer");
            int labor = sim.Workforce;
            sim.SetWages(1);
            ExpectCampaign(sim.Workforce > labor,"Wage change");
            sim.SetWages(0);
            var presses = sim.data.sites.Where(s => s.key == "press").ToArray();
            var first = GuideExample("press");
            ExpectCampaign(sim.Place("clear",first.x,first.z,false,out _),"Clear first press");
            var other = presses.Single(p => p != first);
            ExpectCampaign(GuideExample("press") == other,"Did not find the remaining press");
            ExpectCampaign(sim.Place("clear",other.x,other.z,false,out _),"Clear second press");
            ExpectCampaign(GuideExample("press") == null,"Stale press");
            var replacement = other;
            ExpectCampaign(sim.Place("press",replacement.x,replacement.z,false,out _),"Rebuild press");
            var current = GuideExample("press");
            ExpectCampaign(current != null && current != replacement && sim.GuideNeed(current) == null,"Replacement press");
            var gates = sim.Perimeter(current).Where(p => sim.OpenRoad(p.x,p.y)).ToArray();
            foreach (var gate in gates) ExpectCampaign(sim.Place("clear",gate.x,gate.y,false,out _),"Remove road");
            ExpectCampaign(sim.GuideNeed(current) == "Needs road access","Disconnected press");
            foreach (var gate in gates) ExpectCampaign(sim.Place("road",gate.x,gate.y,false,out _),"Reconnect press");
            current.workers = 0;
            ExpectCampaign(sim.GuideNeed(GuideExample("press")) == "Needs workers","Idle press");
            sim.Refresh();
            StartCity(JsonUtility.FromJson<CitySave>(CaptureCity()),false);
            ExpectCampaign(GuideExample("press") == sim.At(replacement.x,replacement.z) && GuideExample("press").workers > 0,
                "Guide did not find rebuilt press after reload");
            return "Sold fish, prayed for seafood, changed wages and checked missing, idle and rebuilt presses after reload.";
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
