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
    internal const float UnloadSeconds = 1.4f;
    HouseholdRoads arrivalRoads;
    bool arrivalMapDirty = true;
    HouseholdRoads ArrivalRoads => arrivalRoads ?? (arrivalRoads = new HouseholdRoads(this));
    int ImmigrationRate => Math.Max(1, balance.immigration + (HasTemple(10)?Math.Max(0,TaxSentiment()):TaxSentiment()) + (HasTemple(12)?2:0));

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
        int waiting=Math.Max(0,data.settlers-data.households.Sum(t=>t.members));
        int count = displaced + Math.Min(available - displaced,rate+Math.Min(6,waiting));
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
            data.settlers=Math.Max(0,data.settlers-others);
            home.people += displaced + others;
            ObserveTutorialArrival(home);
            if (home.awaitingHousehold) { home.awaitingHousehold = false; changed.Add(home); }
            settled = true;
        }
        if (settled) {
            Staff();
        }
    }
}
