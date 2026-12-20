using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

[Serializable] public class HouseholdJourney {
    public int homeX, homeZ, members, displaced;
    public List<int> tiles;
    public int index, facingX, facingZ;
    public float phase, distance, unloading;
    public bool onRoad;
    public int Cell => tiles[index];
    public int Next => AtDestination ? Cell : tiles[index + 1];
    public bool AtDestination => index == tiles.Count - 1;
    public Vector2 Position(int size) => Vector2.Lerp(new Vector2(Cell % size, Cell / size),
        new Vector2(Next % size, Next / size), phase);
}

public partial class CitySimulation {
    CampaignPlace FindPlace(string id) {
        var place=Start.episode?.layout.places.FirstOrDefault(p => p.id==id);
        var binding=data.run?.active?.assignments?.FirstOrDefault(b=>b.place==id);
        if (place==null) return null;
        Site site;
        if (IsFeast && id=="grain") site=FeastGranary;
        else {
            if (binding==null) return place;
            site=At(binding.x,binding.z);
            if (site?.key!=binding.key) return place;
        }
        if (site==null) return place;
        var gate=Gate(site);
        if (gate.x<0) return place;
        return new CampaignPlace { id=id,name=place.name,plot=place.plot,gate=new CampaignPoint { x=gate.x,y=gate.y } };
    }

    Site PlaceSite(CampaignPlace place) {
        if (place == null || string.IsNullOrEmpty(place.plot)) return null;
        if (IsFeast && place.id=="grain") return FeastGranary;
        var binding=data.run?.active?.assignments?.FirstOrDefault(b=>b.place==place.plot);
        if (binding!=null) {
            var assigned=At(binding.x,binding.z);
            return assigned?.key==binding.key && assigned.x==binding.x && assigned.z==binding.z ? assigned : null;
        }
        var plot = Start.layout.sites.Concat(Start.layout.expansion).First(p => p.id == place.plot);
        var site = At(plot.x,plot.z);
        return site?.key == plot.key && site.x == plot.x && site.z == plot.z ? site : null;
    }

    bool IsFixedPlot(Site site) {
        return site != null && Start.episode != null && Start.layout.places.Any(p => p.landmark && !(IsFeast && p.id=="grain") && PlaceSite(p) == site);
    }

    List<int> EpisodeRoute(int from,CampaignPlace destination,string mode) {
        if (destination == null || !string.IsNullOrEmpty(destination.plot) && PlaceSite(destination) == null) return null;
        int goal = land.Index(destination.gate.x,destination.gate.y);
        bool Allowed(int tile) => PassableCell(tile) && (mode == "water"
            ? land.cells[tile] == Land.Water || tile == goal || tile == from
            : grid[tile]?.Road == true);
        if (!Allowed(goal)) return null;
        var previous = new Dictionary<int,int> { [from] = -1 };
        var queue = new Queue<int>();
        queue.Enqueue(from);
        while (queue.Count > 0 && !previous.ContainsKey(goal)) {
            int current = queue.Dequeue();
            foreach (var dir in Dirs) {
                int x = current % land.width + dir.x, z = current / land.width + dir.y;
                if (!land.Contains(x,z)) continue;
                int next = land.Index(x,z);
                if (!Allowed(next) || previous.ContainsKey(next)) continue;
                previous.Add(next,current);
                queue.Enqueue(next);
            }
        }
        if (!previous.ContainsKey(goal)) return null;
        var path = new List<int>();
        for (int i = goal; i >= 0; i = previous[i]) path.Add(i);
        path.Reverse();
        return path;
    }

    public bool DispatchEpisodeOrder(string id,string actor,string source,string destination,string cargo,int quantity,string mode="road") {
        return DispatchLoadedOrder(id,actor,source,destination,cargo,quantity,mode,null);
    }

    bool DispatchLoadedOrder(string id,string actor,string source,string destination,string cargo,int quantity,string mode,Site loadingSite) {
        if (Start.episode == null || data.run.lifecycle != "active" || string.IsNullOrEmpty(id) ||
            string.IsNullOrEmpty(actor) || quantity <= 0 || (mode != "road" && mode != "water")) return false;
        var active = data.run.active;
        var origin = FindPlace(source);
        var target = FindPlace(destination);
        if (origin == null || target == null || active.orders.Any(o => o.id == id ||
            o.actor == actor && o.phase != "delivered" && o.phase != "staged")) return false;
        var last = active.orders.LastOrDefault(o => o.actor == actor);
        if (last != null && last.phase == "staged") return RedirectEpisodeOrder(last.id,destination);
        var departure=loadingSite==null ? (Vector2Int)origin.gate : Gate(loadingSite);
        var path = EpisodeRoute(land.Index(departure.x,departure.y),target,mode);
        if (path == null) { News = "Open the route to " + target.name + " before departure."; return false; }
        if (!string.IsNullOrEmpty(cargo) && !LoadEpisodeCargo(origin,cargo,quantity,loadingSite)) return false;
        active.orders.Add(new EpisodeOrder { id=id, actor=actor, cargo=cargo, quantity=quantity,
            source=source, destination=destination, mode=mode, route=path, phase="traveling", ticksPerCell=CampaignCatalogue.Current.sequence.balance.First(d => d.id==data.difficulty).travelTicks });
        return true;
    }

    public bool RedirectEpisodeOrder(string id,string destination) {
        var order = data.run?.active.orders.FirstOrDefault(o => o.id == id);
        if (order == null || data.run.lifecycle != "active" || (order.phase != "blocked" && order.phase != "staged")) return false;
        var path = EpisodeRoute(order.Cell,FindPlace(destination),order.mode);
        if (path == null) return false;
        order.destination = destination;
        order.route = path;
        order.index = order.travelTicks = 0;
        order.phase = "traveling";
        return true;
    }

    void AdvanceOrder(EpisodeOrder order) {
        if (order.phase == "delivered" || order.phase == "staged") return;
        var target = FindPlace(order.destination);
        int next = order.index+1 < order.route.Count ? order.route[order.index+1] : order.Cell;
        if (order.phase == "blocked" || !PassableCell(next) || order.mode == "road" && grid[next]?.Road != true ||
            !string.IsNullOrEmpty(target.plot) && PlaceSite(target) == null) {
            var path = EpisodeRoute(order.Cell,target,order.mode);
            if (path == null) { order.phase = "blocked"; return; }
            order.route = path;
            order.index = order.travelTicks = 0;
            order.phase = "traveling";
        }
        if (order.index+1 < order.route.Count) {
            int step = order.route[order.index+1];
            foreach (var corridor in Start.layout.corridors) {
                if (corridor.capacity == 0 || !corridor.cells.Any(p => land.Index(p.x,p.y) == step)) continue;
                int others = data.run.active.orders.Count(o => o != order && (o.phase == "traveling" || o.phase == "blocked") &&
                    corridor.cells.Any(p => land.Index(p.x,p.y) == o.Cell));
                if (others >= corridor.capacity) return;
            }
            if (++order.travelTicks < order.ticksPerCell) return;
            order.travelTicks = 0;
            order.index++;
        }
        if (order.index+1 < order.route.Count) return;
        order.phase = target.staging ? "staged" : "delivered";
        if (order.phase=="delivered" && Start.episode != null && !string.IsNullOrEmpty(order.cargo)) {
            string cargo = Start.episode.id=="two-sails" && target.id=="cove" ? "Crew food" : order.cargo;
            if (Array.IndexOf(Goods,cargo)<0) AddStock(target.id,cargo,order.quantity);
            if (IsFeast && cargo=="Bronze cups" && target.id=="court") changed.Add(PlaceSite(target));
        }
        if (order.phase=="delivered" && PlaceSite(target) is Site shelf && IsStorage(shelf)) {
            int good = Array.IndexOf(Goods,order.cargo);
            if (good >= 0) {
                if (!Accepts(shelf,good) || shelf.stored[good]+order.quantity>StorageLimit) { order.phase="blocked"; return; }
                shelf.stored[good]+=order.quantity;
                data.goods[good]+=order.quantity;
            }
        }
        if (!target.staging) data.run.active.receipts.Add(new EpisodeReceipt { orderId=order.id, recipient=target.id,
            cargo=order.cargo, quantity=order.quantity, tick=data.run.active.elapsed });
    }

    internal const float UnloadSeconds = 1.4f;
    HouseholdRoads arrivalRoads;
    bool arrivalMapDirty = true;
    HouseholdRoads ArrivalRoads => arrivalRoads ?? (arrivalRoads = new HouseholdRoads(this));
    int ImmigrationRate => Math.Max(1, balance.immigration + TaxSentiment());

    bool ForHome(HouseholdJourney trip, Site home) => trip.homeX == home.x && trip.homeZ == home.z;
    internal int ReservedPlaces(Site home) => data.households.Where(t => ForHome(t,home)).Sum(t => t.members);
    int UnreservedDisplaced => BargainDue ? ProgressRecord.waiting - data.households.Sum(t => t.displaced) : 0;

    void MonthlyResidents(Site home, int capacity, int rate) {
        // A pending prayer gets the first chance at newly opened beds, including this month's upgrades.
        if ((data.pendingBlessings & (1 << 6)) != 0 && capacity > home.people + ReservedPlaces(home))
            Grant(6);
        MoveResidents(home,capacity,rate);
    }

    void AssignDisplacedPassengers() {
        int free = UnreservedDisplaced;
        foreach (var trip in data.households) {
            if (free <= 0) break;
            int claim = Math.Min(free,trip.members - trip.displaced);
            trip.displaced += claim;
            free -= claim;
        }
    }

    void TrimReservations(Site home, int vacancies) {
        int excess = ReservedPlaces(home) - vacancies;
        if (excess <= 0) return;
        // Preserve displaced passengers first, then older reservations.
        for (int pass = 0; pass < 2 && excess > 0; pass++) {
            for (int i = data.households.Count - 1; i >= 0 && excess > 0; i--) {
                var trip = data.households[i];
                if (!ForHome(trip,home)) continue;
                int release = Math.Min(excess,pass == 0 ? trip.members - trip.displaced : trip.displaced);
                if (pass == 1) trip.displaced -= release;
                trip.members -= release;
                excess -= release;
                if (trip.members == 0) data.households.RemoveAt(i);
            }
        }
    }

    int DispatchHousehold(Site home, int capacity, int rate) {
        int available = capacity - home.people - ReservedPlaces(home);
        if (available <= 0 || home.net < 0) return 0;
        if (Lesson!=null && home==LessonHome && !ConnectedToLessonStreet(home)) return 0;
        var route = ArrivalRoads.FromBoundary(home);
        if (route == null) return 0;
        int displaced = Math.Min(available,UnreservedDisplaced);
        int count = displaced + Math.Min(available - displaced,rate);
        var trip = new HouseholdJourney { homeX=home.x, homeZ=home.z, members=count,
            displaced=displaced, tiles=route, onRoad=grid[route[0]]?.Road == true };
        SetArrivalFacing(trip);
        data.households.Add(trip);
        return count;
    }

    void SetArrivalFacing(HouseholdJourney trip) {
        int tile = trip.Cell, next = trip.Next;
        if (trip.AtDestination) {
            var home = At(trip.homeX,trip.homeZ);
            var heading = home.Center - new Vector2(tile % land.width,tile / land.width);
            trip.facingX = Mathf.Clamp(Mathf.RoundToInt(heading.x),-1,1);
            trip.facingZ = Mathf.Clamp(Mathf.RoundToInt(heading.y),-1,1);
        } else {
            trip.facingX = next % land.width - tile % land.width;
            trip.facingZ = next / land.width - tile / land.width;
        }
    }

    void RestoreHouseholds() {
        if (data.households == null) data.households = new List<HouseholdJourney>();
        foreach (var t in data.households) {
            if (t == null || At(t.homeX,t.homeZ)?.key != "house" || t.members <= 0 || t.displaced < 0 ||
                t.displaced > t.members || Math.Abs((long)t.facingX) > 1 || Math.Abs((long)t.facingZ) > 1 ||
                t.tiles == null || t.index < 0 || t.index >= t.tiles.Count ||
                !(t.phase >= 0 && t.phase < 1) || !(t.distance >= 0 && !float.IsInfinity(t.distance)) ||
                !(t.unloading >= 0 && t.unloading < UnloadSeconds) || t.tiles.Any(i => i < 0 || i >= grid.Length))
                throw new InvalidDataException("Invalid saved household journey.");
            for (int i = t.index + 1; i < t.tiles.Count; i++) {
                int a = t.tiles[i-1], b = t.tiles[i];
                if (Math.Abs(a % land.width - b % land.width) + Math.Abs(a / land.width - b / land.width) != 1)
                    throw new InvalidDataException("Invalid saved household route.");
            }
        }
        foreach (var group in data.households.GroupBy(t => (t.homeX,t.homeZ))) {
            var home = At(group.Key.homeX, group.Key.homeZ);
            if (group.Sum(t=>(long)t.members) > Math.Max(0,housing[home.level].capacity-home.people))
                throw new InvalidDataException("Invalid beds reserved for incoming households.");
        }
        if (data.households.Sum(t => (long)t.displaced) > (BargainDue ? ProgressRecord.waiting : 0))
            throw new InvalidDataException("Invalid displaced household reservations.");
    }

    void RefreshArrivalRoutes() {
        if (!arrivalMapDirty) return;
        arrivalMapDirty = false;
        arrivalRoads = null;
        foreach (var trip in data.households.ToArray()) {
            var home = At(trip.homeX,trip.homeZ);
            if (home == null || home.net < 0) data.households.Remove(trip);
            else if (!ArrivalRoads.StillOpen(trip,home)) {
                if (ArrivalRoads.Reroute(trip,home)) SetArrivalFacing(trip);
                else data.households.Remove(trip);
            }
        }
        foreach (var home in data.sites) {
            if (home.awaitingHousehold && home.net >= 0 && ReservedPlaces(home) == 0)
                DispatchHousehold(home,housing[0].capacity,ImmigrationRate);
        }
    }

    internal string PlotStatus(Site home) {
        if (home.net < 0) return "Needs road access";
        if (ReservedPlaces(home) > 0) return "Household on the way";
        return ArrivalRoads.FromBoundary(home) == null ? "No path from the boundary" : "Waiting for a household";
    }

    internal void StepHouseholds(float dt) {
        if (data.households.Count == 0) return;
        bool settled = false;
        float speed = FigureSpeed(figures["Immigrant"]);
        for (int i = 0; i < data.households.Count;) {
            var t = data.households[i];
            float remaining = dt;
            while (!t.AtDestination && remaining > 0) {
                float toNext = 1 - t.phase;
                float travel = remaining * speed;
                if (travel < toNext) {
                    t.distance += travel;
                    t.phase += travel;
                    remaining = 0;
                } else {
                    t.distance += toNext;
                    remaining = Math.Max(0,remaining - toNext / speed);
                    t.index++;
                    t.phase = 0;
                    t.onRoad |= grid[t.Cell]?.Road == true;
                    SetArrivalFacing(t);
                }
            }
            if (!t.AtDestination) { i++; continue; }
            t.unloading += remaining;
            if (t.unloading < UnloadSeconds) { i++; continue; }
            var home = At(t.homeX,t.homeZ);
            data.households.RemoveAt(i);
            if (home?.key != "house" || home.net < 0) continue;
            int available = Math.Max(0,housing[home.level].capacity - home.people);
            int displaced = Math.Min(available,t.displaced);
            available -= displaced;
            int others = Math.Min(t.members - t.displaced,Math.Max(0,available - data.households
                .Where(other => ForHome(other,home)).Sum(other => other.displaced)));
            if (displaced + others == 0) continue;
            if (displaced > 0) {
                ProgressRecord.waiting -= displaced;
                home.displaced += displaced;
            }
            home.people += displaced + others;
            ObserveTutorialArrival(home);
            if (home.awaitingHousehold) { home.awaitingHousehold = false; changed.Add(home); }
            settled = true;
        }
        if (settled) {
            Staff();
            if (IsFeast) UpdateFeastHousing();
        }
    }
}
