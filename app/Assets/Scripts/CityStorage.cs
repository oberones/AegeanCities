using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class CitySimulation {
    public static int StorageLimit => RulesFile.Current.storageLimit;
    readonly List<Site> stores = new List<Site>();
    readonly int[] unassigned = new int[Goods.Length];

    public static bool IsStorage(Site site) => site.key == "granary" || site.key == "store";
    public static bool Handles(Site site, int good) => site.key == (IsFood(good) ? "granary" : "store");
    public static bool Accepts(Site site, int good) => Handles(site, good) && (site.refusedGoods & (1 << good)) == 0;

    public void SetStorageOrder(Site site, int good, bool accept) {
        if (!Handles(site, good)) return;
        if (accept) site.refusedGoods &= ~(1 << good);
        else site.refusedGoods |= 1 << good;
        if (accept) AssignSurplus(good);
    }

    public void SetAllStorageOrders(Site site, bool accept) {
        for (int good = 0; good < Goods.Length; good++) SetStorageOrder(site, good, accept);
    }

    // Older saves and returning colonies may have more goods than the city can shelve.
    // Keep those loads in the city total until a suitable warehouse can take them.
    void RefreshStorage() {
        stores.Clear();
        Array.Copy(data.goods, unassigned, Goods.Length);
        foreach (var site in data.sites) {
            if (!IsStorage(site)) continue;
            stores.Add(site);
            Array.Resize(ref site.stored, Goods.Length);
            for (int i = 0; i < Goods.Length; i++) unassigned[i] -= site.stored[i];
        }
        for (int i = 0; i < Goods.Length; i++) AssignSurplus(i);
    }

    void AssignSurplus(int good) {
        if (unassigned[good] > 0) unassigned[good] -= Shelve(good, unassigned[good], null);
    }

    static bool CanDeliverTo(Site site, int? network) =>
        site.net >= 0 && site.workers > 0 && (!network.HasValue || site.net == network.Value);

    int Shelve(int good, int requested, int? network, Action<Site,int> moved = null) {
        int remaining = requested;
        foreach (var site in stores) {
            if (!CanDeliverTo(site, network) || !Accepts(site, good)) continue;
            int amount = Math.Min(remaining, Math.Max(0, StorageLimit - site.stored[good]));
            site.stored[good] += amount;
            if (amount > 0) moved?.Invoke(site,amount);
            remaining -= amount;
            if (remaining == 0) break;
        }
        return requested - remaining;
    }

    public int Deliver(int good, int requested, int? network = null, Action<Site,int> moved = null) {
        int delivered = Shelve(good, requested, network, moved);
        data.goods[good] += delivered;
        return delivered;
    }

    public bool HasBronze(Site site) => AvailableLoads(6,site.net)>0;

    int AvailableLoads(int good, int? network) {
        if (!network.HasValue) return data.goods[good];
        return stores.Where(s => CanDeliverTo(s, network)).Sum(s => s.stored[good]);
    }

    public int Withdraw(int good, int requested, int? network = null, Action<Site,int> moved = null) {
        int remaining = requested;
        if (!network.HasValue) {
            int loose = Math.Min(unassigned[good], remaining);
            unassigned[good] -= loose;
            remaining -= loose;
        }
        foreach (var site in stores) {
            if (remaining == 0) break;
            if (network.HasValue && !CanDeliverTo(site, network)) continue;
            int amount = Math.Min(remaining, site.stored[good]);
            site.stored[good] -= amount;
            if (amount > 0) moved?.Invoke(site,amount);
            remaining -= amount;
        }
        int taken = requested - remaining;
        data.goods[good] -= taken;
        return taken;
    }

    int WithdrawFood(int requested, int? network = null, Action<Site,int,int> moved = null) {
        int taken = 0;
        foreach (int good in FoodIds) {
            Action<Site,int> record = null;
            if (moved != null) record = (shelf, loads) => moved(shelf, good, loads);
            taken += Withdraw(good, requested - taken, network, record);
            if (taken == requested) break;
        }
        return taken;
    }

    bool ServeHouseholdFood(Site market, Site house) {
        if ((market.vendors & 1) == 0 || house.food >= 3) return false;
        if (Lesson!=null) {
            if (house.people==0 || market.workers==0 || market.net<0 || house.net!=market.net || WithdrawFood(1,market.net)!=1) return false;
            ObserveTutorialDelivery(house);
            return true;
        }
        if (Adventure?.id != "coastal-watch") return WithdrawFood(1, market.net) == 1;
        if (house.people == 0 || market.workers == 0 || market.net < 0 || house.net != market.net) return false;
        void Served(Site shelf, int good, int loads) {
            RecordTransfer(market, shelf, good, loads, market.rule.label, false, house);
            if (good == 12 && data.episode == 0) ProgressRecord.fishServed += loads;
        }
        return WithdrawFood(1, market.net, Served) == 1;
    }

    void RemoveSite(Site site) {
        if (BargainDue) ProgressRecord.waiting += site.displaced;
        if (stores.Remove(site)) {
            for (int i = 0; i < Goods.Length; i++) data.goods[i] -= site.stored[i];
        }
        arrivalMapDirty = true;
        if (site.key == "house") data.households.RemoveAll(trip => trip.homeX == site.x && trip.homeZ == site.z);
        Mark(site, null);
        data.sites.Remove(site);
        changed.Add(site);
        walkers.RemoveAll(w => w.source == site);
    }
}
