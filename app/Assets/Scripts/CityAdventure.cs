using System;
using System.Linq;
using UnityEngine;

public partial class CitySimulation {
    public static readonly string[] Gods={"Zeus","Poseidon","Demeter","Apollo","Artemis","Ares","Aphrodite","Hermes","Athena","Hephaestus","Dionysus","Hades"};
    public static readonly string[] TaxLabels={"None","Very low","Low","Normal","High","Very high","Outrageous"};
    public static int[] TaxRates => RulesFile.Current.taxRates;
    public int TaxSentiment() => 3 - data.tax;
    public static bool IsFood(int good) => Array.IndexOf(FoodIds,good) >= 0;
    public static bool IsSanctuary(string key) => key == "temple" || key.StartsWith("god",StringComparison.Ordinal);
    public static int God(string key) => key == "temple" ? 2 : int.Parse(key.Substring(3));
    public int Price(int good) => RulesFile.Current.marketPrices[good];
    public int BuyPrice(int good) => Price(good) + Math.Max(2,Price(good) / 5);
    public bool CanTrade(int good,bool buy) => Adventure == null && good >= 0 && good < Goods.Length;
    public bool Available(string key) => rules.ContainsKey(key) && (key == "clear" || (Start.episode != null
        ? Start.episode.buildings.Contains(key) && (!IsFeast || FeastBuildingTier(key)<=Active.feastHousingTier) : !rules[key].episodeOnly && (Adventure == null || Chapter.buildings.Contains(key))));
    public string NameOf(int partner) => Adventure.partners[partner].name;
    public bool EpisodeReady => Adventure != null && CampaignReady;
}

public partial class CitySimulation {
    public sealed class Transfer {
        public Site origin, shelf, household;
        public int good, loads;
        public string source;
        public bool inbound;
        public string Description => household != null
            ? source + " served " + Goods[good].ToLowerInvariant() + " from " + shelf.rule.label + " (" + shelf.x + ", " + shelf.z +
                ") to the home at (" + household.x + ", " + household.z + ")."
            : loads + " " + Goods[good].ToLowerInvariant() + (inbound ? " from " : " sent to ") + source +
            (inbound ? " to " : " from ") + shelf.rule.label + " (" + shelf.x + ", " + shelf.z + ")";
    }
    public Transfer LastTransfer { get; private set; }
    readonly System.Collections.Generic.Dictionary<Site,Transfer> deliveries = new System.Collections.Generic.Dictionary<Site,Transfer>();
    public Transfer DeliveryAt(Site site) => deliveries.TryGetValue(site, out var transfer) ? transfer : null;
    void RecordTransfer(Site origin, Site shelf, int good, int loads, string source, bool inbound, Site household = null) {
        LastTransfer = new Transfer { origin=origin, shelf=shelf, good=good, loads=loads, source=source, inbound=inbound, household=household };
        deliveries[origin] = deliveries[shelf] = LastTransfer;
        if (household != null) deliveries[household] = LastTransfer;
    }
    public bool Visible(CampaignPartner p) => Adventure != null && data.episode >= p.reveal;
    public string RouteState(CampaignPartner p) {
        if (!Visible(p)) return "Undiscovered";
        if (p.transport=="land") return "Overland";
        if (!p.offers.Any(o => o.prices[data.episode] > 0)) return "Closed";
        if (ProgressRecord.raid=="fighting") return "Suspended during raid";
        return ProgressRecord.routes.Contains(p.id) ? "Open" : "Unopened";
    }
    public bool OpenRoute(string id) {
        var p = Adventure?.partners.FirstOrDefault(n => n.id==id);
        if (p == null || !Visible(p) || Defeated) return false;
        string state = RouteState(p);
        if (state == "Open") { News = p.name + " is already open."; return true; }
        if (state != "Unopened") { News = p.name + " · " + state; return false; }
        if (!data.sites.Any(s=>s.key=="trade" && s.net>=0)) { News="Connect a trading post to the city roads."; return false; }
        ProgressRecord.routes.Add(id);
        News = "Opened trade with " + p.name + ".";
        return true;
    }
    public int Quote(string id, int good, bool buy) {
        var p = Adventure?.partners.FirstOrDefault(n => n.id == id);
        if (p == null || !Visible(p) || Defeated || p.transport != "sea" || ProgressRecord.raid=="fighting") return 0;
        var offer = p.offers.FirstOrDefault(o => o.Good==good && o.buy==buy);
        return offer?.prices[data.episode] ?? 0;
    }
    public bool OrderTrade(string id, int good, bool buy, int displayed) {
        var partner = Adventure?.partners.FirstOrDefault(n => n.id==id);
        if (partner == null || !Visible(partner)) return false;
        int price = Quote(id,good,buy);
        if (price <= 0 || price != displayed) { News="Offer changed. Review the current quote for " + partner.name + "."; return false; }
        if (RouteState(partner)!="Open") { News="Open trade with " + partner.name + " first."; return false; }
        if (buy && data.coins<price) { News="Insufficient drachmas for this order."; return false; }
        var posts = data.sites.Where(s => s.key=="trade" && s.workers>0 && s.net>=0);
        News="Connect and staff a trading post.";
        foreach (var post in posts) {
            void Moved(Site shelf, int n) => RecordTransfer(post,shelf,good,n,partner.name,buy);
            int moved = buy ? Deliver(good,1,post.net,Moved) : Withdraw(good,1,post.net,Moved);
            if (moved == 0) {
                News = buy ? "The post needs connected, staffed storage accepting this load." : "No stock on this post’s road network.";
                continue;
            }
            int payment = buy ? -price : price;
            data.coins += payment;
            if (id=="alashiya" && buy && good==6 && data.episode<=1) ProgressRecord.bronzeBought++;
            if (id=="alashiya" && !buy && good==3 && data.episode==0) ProgressRecord.oilSold++;
            if (id=="kythera" && buy && good==6 && data.episode==2) ProgressRecord.kytheraReceived++;
            if (id=="methone" && buy && good==0 && data.episode==0) ProgressRecord.wheatBought++;
            News = LastTransfer.Description + " · treasury " + (payment>0 ? "+" : "") + payment + " dr.";
            return true;
        }
        return false;
    }
}
