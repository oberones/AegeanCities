#if AEGEAN_BUILD_CHECK
using System;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    static CitySimulation ReloadForCheck(CitySimulation city) =>
        new CitySimulation(JsonUtility.FromJson<CitySave>(JsonUtility.ToJson(city.data)), false);

    static void TestStorageOrders(Report report) {
        var old = new CitySave { month = 5 };
        old.goods[0] = 11;
        var city = new CitySimulation(old, false);
        for (int x = 30; x <= 50; x++) city.Add("road", x, 35);
        for (int x = 30; x <= 36; x += 2) {
            var home = city.Add("house", x, 36);
            home.level = 6; home.people = 60;
        }
        var first = city.Add("granary", 34, 32);
        var second = city.Add("granary", 38, 32);
        city.Add("wheat", 42, 32);
        city.Add("trade", 46, 32);
        city.Add("road", 60, 35);
        var remote = city.Add("granary", 60, 32);
        city.Refresh();
        bool migrated = first.stored[0] == 11 && city.data.goods[0] == 11;
        city.SetAllStorageOrders(first, false);
        city.SetAllStorageOrders(second, false);
        city.SetStorageOrder(second, 0, true);
        city.TickMonth();
        report.steps.Add(new TestStep("harvest storage orders", migrated && first.stored[0] == 11 &&
            second.stored[0] == 12 && remote.stored[0] == 0 && city.data.goods[0] == 23,
            "Preserved 11 existing loads. The July harvest delivered " + second.stored[0] + " loads to the accepting granary on the farm road."));

        city.SetStorageOrder(second, 0, false);
        int cash = city.data.coins;
        bool refused = !city.Trade(0, true) && city.data.coins == cash && city.data.goods[0] == 23;
        bool exported = city.Trade(0, false) && first.stored[0] == 10;
        city.SetStorageOrder(second, 12, true);
        bool imported = city.Trade(12, true) && second.stored[12] == 1;
        city = ReloadForCheck(city);
        var restored = city.At(second.x, second.z);
        bool orders = !CitySimulation.Accepts(restored, 0) && CitySimulation.Accepts(restored, 12);
        bool stock = restored.stored[0] == 12 && restored.stored[12] == 1 && city.data.goods[0] == 22;
        bool removed = city.Place("clear", first.x, first.z, false, out _) && city.data.goods[0] == 12;
        report.steps.Add(new TestStep("trade and saved storage", refused && exported && imported && orders && stock && removed,
            "Checked refusal across separate roads, sale of retained stock, fish imports, saved orders and goods lost with a cleared granary."));
    }

    static void TestDiplomacy(Report report) {
        var state = new CitySave { map = 0, campaign = true, goods = new int[CitySimulation.Goods.Length] };
        state.goods[9] = 12;
        state.goods[4] = 4;
        var city = new CitySimulation(state, false);
        for (int x = 30; x < 44; x++) city.Add("road", x, 35);
        var home = city.Add("house", 30, 33);
        home.people = 40; home.level = 4;
        var warehouse = city.Add("store", 34, 32);
        city.Add("palace", 38, 26);
        city.Refresh();
        int partner = Array.FindIndex(city.Scenario.neighbors, n => n.name == "Argos");
        int startingFavor = city.Favor(partner), cash = city.data.coins;
        bool ordinary = city.SendGift(partner, 4, 4);
        int afterOrdinary = city.Favor(partner);
        bool preferred = city.SendGift(partner, 9, 4);
        int afterPreferred = city.Favor(partner);
        bool cashGift = city.SendGift(partner, CitySimulation.MoneyGift, 100);
        int afterGifts = city.Favor(partner);
        bool declined = !city.SendGift(partner, 4, 1) && !city.SendGift(partner, CitySimulation.MoneyGift, cash + 1);
        report.steps.Add(new TestStep("diplomatic gifts", ordinary && preferred && cashGift && declined &&
            city.data.coins == cash - 100 && warehouse.stored[9] == 8 && city.data.goods[4] == 0 &&
            afterPreferred - afterOrdinary > afterOrdinary - startingFavor && city.Favor(partner) == afterGifts,
            "Argos favor moved from " + startingFavor + " to " + afterOrdinary + " with timber, to " + afterPreferred +
            " with preferred wine, and to " + afterGifts + " with money. Unaffordable gifts were declined."));
        city = ReloadForCheck(city);
        warehouse = city.At(warehouse.x, warehouse.z);
        city.SetStorageOrder(warehouse, 1, false);
        bool blocked = !city.RequestAid(partner, 1) && city.Favor(partner) == afterGifts;
        city.SetStorageOrder(warehouse, 1, true);
        bool supplied = city.RequestAid(partner, 1);
        report.steps.Add(new TestStep("aid from a neighboring city", blocked && supplied && warehouse.stored[1] == 4 &&
            city.Favor(partner) < afterGifts && !city.RequestAid(partner, 1),
            "After reloading, Argos delivered four loads of fleece once the warehouse accepted it and spent the favor once."));

        city.data.requestSenderPlusOne = partner + 1;
        city.data.requestKind = 20; city.data.requestQty = 5;
        city.Muster();
        int strength = city.data.armyHp;
        city.FulfillRequest();
        int awayStrength = city.data.armyHp;
        city = ReloadForCheck(city);
        city.Muster();
        bool away = city.data.monthsUntilReturn == 3 && city.data.loanedCompanies.Count > 0 && city.data.armyHp == awayStrength;
        for (int month = 0; month < 3; month++) city.AdvanceCalendar();
        report.steps.Add(new TestStep("relief expedition", away && strength > awayStrength && city.data.armyHp == strength &&
            city.data.loanedCompanies.Count == 0 && city.data.monthsUntilReturn == 0,
            "A neighbor requested five troops. The dispatched company stayed away across a save and returned after three months."));
    }
}
#endif
