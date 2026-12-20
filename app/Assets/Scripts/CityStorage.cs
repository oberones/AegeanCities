using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections.Generic;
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
        if (IsFeast) {
            if (market.workers==0 || market.net<0 || market.net!=house.net || Withdraw(0,1,market.net)!=1) return false;
            house.feastFoodMarket=land.Index(market.x,market.z)+1;
            return true;
        }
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

    bool LoadEpisodeCargo(CampaignPlace origin,string cargo,int quantity,Site loadingSite=null) {
        if (IsFeast && loadingSite!=null && (cargo=="Mutton" || cargo=="Bronze cups")) {
            if (FeastStock(loadingSite,cargo)<quantity) return false;
            if (cargo=="Mutton") loadingSite.feastMutton-=quantity;
            else loadingSite.feastCups-=quantity;
            return true;
        }
        var batch = data.run.active.stocks.FirstOrDefault(b => b.place == origin.id && b.cargo == cargo);
        if (batch != null && batch.quantity >= quantity) { batch.quantity -= quantity; return true; }
        var source = loadingSite ?? PlaceSite(origin);
        int good = Array.IndexOf(Goods,cargo);
        if (good < 0 || source == null || !IsStorage(source) || source.net < 0 || source.workers <= 0 ||
            source.stored[good] < quantity) { News = "Staff and stock the named store before dispatch."; return false; }
        source.stored[good] -= quantity;
        data.goods[good] -= quantity;
        return true;
    }

    // Resolve the buildings that the player actually connected within this neighborhood.
    // Suggested lots remain inspectable before construction. Once settled, assignments follow the saved coordinates.
    bool AssignWinterDistrict(string district) {
        var planned=Start.layout.expansion.Where(p=>p.id.StartsWith(district+"-",StringComparison.Ordinal)).ToArray();
        var bindings=new List<WinterSite>();
        foreach (var plot in planned) {
            var reference=new Vector2Int(plot.x,plot.z);
            var selected=data.sites.Where(s=>s.key==plot.key && s.net>=0 &&
                !Start.layout.sites.Any(p=>p.x==s.x && p.z==s.z) &&
                !bindings.Any(b=>b.x==s.x && b.z==s.z) && (district=="field"?s.x<29:s.x>=29))
                .OrderBy(s=>(new Vector2Int(s.x,s.z)-reference).sqrMagnitude).FirstOrDefault();
            if (selected==null) return Explain("Connect two homes, a food store, a wheat field and an oven in the same neighborhood.");
            bindings.Add(new WinterSite { place=plot.id, key=selected.key, x=selected.x, z=selected.z });
        }
        if (planned.Length!=5) return false;
        Active.assignments=bindings;
        Active.neighborhood=district;
        return true;
    }

    bool WinterAction(string action,string target) {
        string district=Active.neighborhood;
        if (action=="settle") {
            if (!string.IsNullOrEmpty(district) || target!="field" && target!="upper") return false;
            return AssignWinterDistrict(target);
        }
        if (string.IsNullOrEmpty(district)) return Explain("Choose the neighborhood after building its workplaces and homes.");
        var field=PlaceSite(FindPlace(district+"-field"));
        var oven=PlaceSite(FindPlace(district+"-oven"));
        var shelf=PlaceSite(FindPlace(district+"-store"));
        switch (action) {
            case "carriers":
                if (Active.carriers || !AssignStoryWorkers(EpisodeBalance.upperCarriers)) return false;
                Active.carriers=true; return SetCorridorClosed("upper-road",false);
            case "provision":
                if (target!=district || shelf==null) return false;
                return DispatchEpisodeOrder("winter-stock","supply train",ArrivalGate,district+"-store","Winter grain",8);
            case "exchange-seed":
                if (data.run.entry.cart!="millstones" || Active.seedExchange || data.coins<25) return false;
                data.coins-=25; Active.seedExchange=true; AddStock(ArrivalGate,"Seed jars",1); return true;
            case "sow":
                if (field==null || field.workers<1 || Active.sown || StoryStock(ArrivalGate,"Seed jars")==0) return Explain("Obtain seed and staff the field before sowing.");
                AddStock(ArrivalGate,"Seed jars",-1); Active.sown=true; return true;
            case "hire-mill":
                if (data.run.entry.cart!="seed" || Active.milling || data.coins<20) return false;
                data.coins-=20; Active.milling=true; return true;
            case "mill":
                if (Active.ground || oven==null || oven.workers==0 || !Active.milling && data.run.entry.cart!="millstones") return Explain("Staff the oven and obtain milling time or the inherited stones.");
                if (StoryStock(ArrivalGate,"Arrival ration")<1) return false;
                AddStock(ArrivalGate,"Arrival ration",-1); AddStock(ArrivalGate,"Flour",1); Active.ground=true; return true;
            case "oven":
                return oven!=null && DispatchEpisodeOrder("oven-flour","miller",ArrivalGate,district+"-oven","Flour",1);
            case "winter-meal":
                if (target!="millers" && target!="keepers") return false;
                if (shelf==null || shelf.workers==0) return Explain("Connect the neighborhood granary and give storage workers hiring priority.");
                int period=Active.elapsed/EpisodeBalance.winterInterval;
                if (period>1) return Explain("Both winter ration periods have closed.");
                string recipient=district+(target=="millers"?"-house-a":"-house-b");
                if (PlaceSite(FindPlace(recipient))==null) return Explain("The household needs its home on the neighborhood road.");
                if (Active.orders.Any(o=>o.id=="winter-"+target+"-"+period))
                    return Explain("This household already has a ration ordered for this period.");
                return DispatchEpisodeOrder("winter-"+target+"-"+period,target+" porter",district+"-store",recipient,"Winter grain",1);
            default: return false;
        }
    }

    void ResolveWinter() {
        if (!Active.sown || !DoneOrder("oven-flour") || Active.elapsed<Start.episode.objectives[0].endTick ||
            Active.closed.Contains("field-crossing") || !Active.events.Contains("water-falls")) return;
        string district=Active.neighborhood;
        foreach (var family in new[]{"millers","keepers"}) {
            var house=PlaceSite(FindPlace(district+(family=="millers"?"-house-a":"-house-b")));
            if (house==null || house.people==0 || !DoneOrder("winter-"+family+"-0") || !DoneOrder("winter-"+family+"-1")) return;
        }
        CreditObjective("winter");
    }

    public string HouseholdAccount() {
        string relief=data.run.entry.relief=="grain"
            ? "Doro thanks the millers whose relief grain fed the cove families."
            : "Doro thanks the smiths whose bronze tools lit the watch beacon.";
        string cart=data.run.entry.cart=="seed"
            ? "The seed keepers’ seed jars gave the lower town its first sowing."
            : "The millers’ millstones ground the arrival ration for the communal oven.";
        return Start.episode.closing+" "+relief+" "+cart;
    }

    void RemoveSite(Site site) {
        if (IsFeast && site.key=="market") {
            int market=land.Index(site.x,site.z)+1;
            foreach (var home in data.sites.Where(s=>s.feastFoodMarket==market)) home.feastFoodMarket=0;
        }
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
