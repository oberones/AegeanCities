using System;
using System.Linq;
using UnityEngine;

public partial class CitySimulation {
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
        data.prayerMonths[patron] = 12;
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
            case 1:
                if (Adventure?.id=="coastal-watch") return false;
                if (Deliver(12, 12) == 0) return false;
                effect = "brought fresh fish to the granaries."; break;
            case 2:
                if (Deliver(0, 32) == 0) return false;
                effect = "filled the granaries with wheat."; break;
            case 3:
                if (!data.sites.Any(s => s.people > 0 && s.health < 100)) return false;
                foreach (var s in data.sites.Where(s => s.people > 0)) s.health = 100;
                effect = "restored the health of the city."; break;
            case 4:
                if (Deliver(16, 12) == 0) return false;
                effect = "sent meat to the granaries."; break;
            case 5: return false; // Reserved for the next expedition.
            case 6:
                int arrivals = 0;
                foreach (var s in data.sites.Where(s => s.net >= 0 && (s.key == "house" || s.key == "elite" && s.level > 0))) {
                    int capacity = housing[s.key == "house" ? s.level : 6 + s.level].capacity;
                    int immigrants = Math.Max(0, capacity - s.people);
                    if (immigrants > 0) MoveResidents(s, capacity, immigrants);
                    arrivals += immigrants;
                }
                if (arrivals == 0) return false;
                Staff(); effect = "welcomed " + arrivals + " residents."; break;
            case 7:
                if (data.requestQty == 0) return false;
                CompleteRequest(); effect = "fulfilled the city's outstanding request."; break;
            case 8:
                if (Deliver(2, 12) + Deliver(3, 12) == 0) return false;
                effect = "brought olives and oil to storage."; break;
            case 10:
                if (Deliver(9, 12) == 0) return false;
                effect = "filled the wine casks."; break;
            default: data.coins += 500; effect = "added 500 drachmas to the treasury."; break;
        }
        data.pendingBlessings &= ~(1 << patron);
        var sanctuary=data.sites.FirstOrDefault(s=>IsSanctuary(s.key)&&God(s.key)==patron);
        if(sanctuary!=null)blessingShown?.Invoke(patron,sanctuary);
        sound?.Invoke("g_"+Gods[patron].ToLowerInvariant()+"_sanctify");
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
