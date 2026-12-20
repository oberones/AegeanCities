using System;
using System.Linq;
using UnityEngine;

public partial class CitySimulation {
    bool HarborVow(string action) {
        if (action=="pledge") {
            if (Active.vow!="offered") return false;
            Active.vow="promised"; return true;
        }
        if (action=="sell-oil") {
            if (StoryStock("customs","Offering oil")<1 || Active.vow=="surge") return false;
            AddStock("customs","Offering oil",-1); data.coins+=Price(3);
            if (Active.vow=="promised") {
                Active.vow="surge"; SetCorridorClosed("inner-channel",true); SetCorridorClosed("quay-ramp",true);
                News="A surge closes the inner quay. Offer a replacement oil jar or carry the hold to the outer beach.";
            } else Active.vow="declined";
            return true;
        }
        if (Active.vow!="promised" && Active.vow!="surge" || StoryStock("customs","Offering oil")<1) return false;
        AddStock("customs","Offering oil",-1);
        Active.vow=Active.vow=="surge"?"restored":"safe";
        SetCorridorClosed("inner-channel",false); SetCorridorClosed("quay-ramp",false); return true;
    }

    public bool OfferFeastVow(bool accept) {
        var active = data.run?.active;
        if (Start.episode?.id != "five-cups" || active.vow != "offered") return false;
        active.vow = accept ? "promised" : "declined";
        if (!accept) active.choices.hera = "declined";
        return true;
    }

    void ResolveFeastDeparture() {
        var active = data.run.active;
        if (active.vow == "offered") OfferFeastVow(false);
        if (active.vow != "promised") return;
        bool kept = active.feastReserved;
        active.choices.hera = kept ? "honored" : "broken";
        active.vow = kept ? "honored" : "cold";
        if (kept) active.orders.Last().kitchen = "Hera’s shrine bread";
    }

    public Action<int,Site> blessingShown;
    public string PrayerLabel(Site shrine) => "Pray to " + Gods[God(shrine.key)];

    public void Pray(Site shrine) {
        int patron = God(shrine.key);
        if (CoastalBattle && (patron == 0 || patron == 9)) { News = "The harbor must be defended by its companies."; return; }
        if (shrine.workers == 0) { News = "The sanctuary needs priests."; return; }
        if (data.prayerMonths[patron] > 0) {
            News = Gods[patron] + " asks you to wait " + data.prayerMonths[patron] + " months.";
            return;
        }
        data.pendingBlessings |= 1 << patron;
        data.prayerMonths[patron] = 9;
        if (!Grant(patron)) News = Gods[patron] + " heard your prayer and will help when the city needs it.";
    }

    bool Grant(int patron) {
        string effect;
        switch (patron) {
            case 0: case 9:
                if (CoastalBattle || data.raiders <= 0) return false;
                data.raiders = data.enemyHp = 0;
                data.invaderPlaced = false;
                effect = patron == 0 ? "drove the invaders away." : "sent Talos to drive away the invaders.";
                break;
            case 1: case 10:
                int seaGood = patron == 1 ? 17 : 9;
                if (Deliver(seaGood,5) == 0) return false;
                effect = "brought " + Goods[seaGood].ToLowerInvariant() + " to the port."; break;
            case 2: case 4:
                int landGood = patron == 2 ? 0 : 16;
                if (Deliver(landGood,6) == 0) return false;
                effect = "brought " + Goods[landGood].ToLowerInvariant() + " to the granaries."; break;
            case 3: case 5:
                var weary = data.sites.Where(site => site.people > 0 && site.health < 100).ToArray();
                if (weary.Length == 0) return false;
                foreach (var home in weary) home.health = Math.Min(100, home.health + 30);
                effect = "restored strength to the neighborhood."; break;
            case 6:
                int arrivals = 0;
                foreach (var s in data.sites.Where(s => s.net >= 0 && (s.key == "house" || s.key == "elite" && s.level > 0))) {
                    int capacity = housing[s.key == "house" ? s.level : 6 + s.level].capacity;
                    int immigrants = Math.Max(0, capacity - s.people);
                    if (immigrants > 0) arrivals += MoveResidents(s, capacity, immigrants);
                }
                if (arrivals == 0) return false;
                Staff(); effect = "found homes for " + arrivals + " residents."; break;
            case 7: case 8:
                foreach (var site in data.sites) { site.risk /= 2; site.wear /= 2; }
                effect = "brought craftspeople to repair the town."; break;
            default:
                data.coins += 145;
                effect = "sent 145 drachmas to the treasury."; break;
        }
        data.pendingBlessings &= ~(1 << patron);
        var sanctuary=data.sites.FirstOrDefault(s=>IsSanctuary(s.key)&&God(s.key)==patron);
        if(sanctuary!=null)blessingShown?.Invoke(patron,sanctuary);
        sound?.Invoke(CityCue.Blessing);
        News = Gods[patron] + " " + effect;
        return true;
    }

    internal void MonthOfFaith() {
        for (int patron = 0; patron < Gods.Length; patron++) {
            if (data.prayerMonths[patron] > 0) data.prayerMonths[patron]--;
            if ((data.pendingBlessings & (1 << patron)) != 0) Grant(patron);
        }
    }
}
