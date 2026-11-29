using System;
using System.Collections.Generic;
using System.Linq;

public partial class CitySimulation {
    public const int StorageLimit = 32;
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

    int Shelve(int good, int requested, int? network) {
        int remaining = requested;
        foreach (var site in stores) {
            if (!CanDeliverTo(site, network) || !Accepts(site, good)) continue;
            int amount = Math.Min(remaining, Math.Max(0, StorageLimit - site.stored[good]));
            site.stored[good] += amount;
            remaining -= amount;
            if (remaining == 0) break;
        }
        return requested - remaining;
    }

    public int Deliver(int good, int requested, int? network = null) {
        int delivered = Shelve(good, requested, network);
        data.goods[good] += delivered;
        return delivered;
    }

    int AvailableLoads(int good, int? network) {
        if (!network.HasValue) return data.goods[good];
        return stores.Where(s => CanDeliverTo(s, network)).Sum(s => s.stored[good]);
    }

    public int Withdraw(int good, int requested, int? network = null) {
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
            remaining -= amount;
        }
        int taken = requested - remaining;
        data.goods[good] -= taken;
        return taken;
    }

    int WithdrawFood(int requested, int? network = null) {
        int taken = 0;
        foreach (int good in FoodIds) {
            taken += Withdraw(good, requested - taken, network);
            if (taken == requested) break;
        }
        return taken;
    }

    void RemoveSite(Site site) {
        if (stores.Remove(site)) {
            for (int i = 0; i < Goods.Length; i++) data.goods[i] -= site.stored[i];
        }
        Mark(site, null);
        data.sites.Remove(site);
        changed.Add(site);
        walkers.RemoveAll(w => w.source == site);
    }
}
