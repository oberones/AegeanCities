using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Each side shares one route search across its homes until the terrain or road network changes.
internal sealed class HouseholdRoads {
    readonly CitySimulation city;
    readonly CityLand land;
    BoundarySide[] sides;

    sealed class BoundarySide {
        public readonly List<int> boundary = new List<int>();
        public readonly Dictionary<int, int> approaches = new Dictionary<int, int>();
        public int[] parent, distance;


        public float DistanceSquared(Vector2 home, int size) {
            float best = float.PositiveInfinity;
            foreach (int tile in boundary) {
                float dx = tile % size - home.x, dz = tile / size - home.y;
                best = Mathf.Min(best, dx * dx + dz * dz);
            }
            return best;
        }
    }

    public HouseholdRoads(CitySimulation city) {
        this.city = city;
        land = city.land;
    }

    BoundarySide[] FindSides() {
        return land.arrivals.Select(point => {
            var side = new BoundarySide();
            side.boundary.Add(land.Index(point.x, point.y));
            return side;
        }).ToArray();
    }

    void BuildRoutes(BoundarySide side) {
        var parent = side.parent = new int[land.cells.Length];
        var distance = side.distance = new int[parent.Length];
        var approaches = side.approaches;
        Array.Fill(parent, -2);
        var open = new Queue<int>();
        foreach (int tile in side.boundary) {
            if (!Passable(tile)) continue;
            parent[tile] = -1;
            open.Enqueue(tile);
        }

        // Cross open ground only up to the first road. Keep the shortest approach for each network.
        while (open.Count > 0) {
            int current = open.Dequeue();
            var site = city.grid[current];
            if (site != null) {
                if (!approaches.ContainsKey(site.net)) approaches.Add(site.net, distance[current]);
                continue;
            }
            foreach (var dir in CitySimulation.Dirs) {
                int next = Neighbor(current, dir);
                if (next < 0 || parent[next] != -2 || !CanStep(current, next)) continue;
                parent[next] = current;
                distance[next] = distance[current] + 1;
                open.Enqueue(next);
            }
        }
        foreach (var site in city.data.sites) {
            if (!city.OpenRoad(site.x,site.z)) continue;
            int i = land.Index(site.x,site.z);
            if (parent[i] != -2 && distance[i] == approaches[site.net]) open.Enqueue(i);
            else parent[i] = -2;
        }
        // Multiple entrances at the same overland distance share the network by road distance.
        while (open.Count > 0) {
            int current = open.Dequeue();
            foreach (var dir in CitySimulation.Dirs) {
                int next = Neighbor(current, dir);
                if (next < 0 || parent[next] != -2 || !city.OpenRoad(next % land.width,next / land.width)) continue;
                parent[next] = current;
                distance[next] = distance[current] + 1;
                open.Enqueue(next);
            }
        }
    }

    int Neighbor(int tile, Vector2Int direction) {
        int x = tile % land.width + direction.x, z = tile / land.width + direction.y;
        return x >= 0 && z >= 0 && x < land.width && z < land.depth ? land.Index(x,z) : -1;
    }

    bool Passable(int tile) {
        if (!city.PassableCell(tile)) return false;
        var site = city.grid[tile];
        return site != null ? site.Road : land.Buildable(tile % land.width,tile / land.width);
    }

    bool CanStep(int a, int b) => Passable(b) &&
        (city.grid[a]?.Road == true && city.grid[b]?.Road == true || Mathf.Abs(land.height[a] - land.height[b]) <= .5f);

    public List<int> FromBoundary(Site home) {
        if (sides == null) sides = FindSides();
        var gates = new List<int>();
        foreach (var p in city.Perimeter(home))
            if (city.OpenRoad(p.x,p.y)) gates.Add(land.Index(p.x,p.y));

        BoundarySide entrance = null;
        int gate = -1, bestApproach = int.MaxValue, bestTravel = int.MaxValue;
        float bestSide = float.PositiveInfinity;
        var center = home.Center;
        var ranked = sides.Select(side => (side, proximity: side.DistanceSquared(center,land.width)))
            .OrderBy(entry => entry.proximity);
        foreach (var (side, proximity) in ranked) {
            if (proximity > bestSide) break;
            if (side.parent == null) BuildRoutes(side);
            foreach (int tile in gates) {
                if (side.parent[tile] == -2) continue;
                int approach = side.approaches[city.grid[tile].net], travel = side.distance[tile];
                if (approach > bestApproach || (approach == bestApproach && travel >= bestTravel)) continue;
                entrance = side;
                gate = tile;
                bestSide = proximity;
                bestApproach = approach;
                bestTravel = travel;
            }
        }
        if (gate < 0) return null;
        var route = new List<int>();
        for (int i = gate; i >= 0; i = entrance.parent[i]) route.Add(i);
        route.Reverse();
        return route;
    }

    public bool StillOpen(HouseholdJourney trip, Site home) {
        bool onRoad = trip.onRoad;
        for (int i = trip.index; i < trip.tiles.Count; i++) {
            int tile = trip.tiles[i];
            if (!Passable(tile) || (onRoad && city.grid[tile]?.Road != true)) return false;
            if (i > trip.index && !CanStep(trip.tiles[i-1],tile)) return false;
            onRoad |= city.grid[tile]?.Road == true;
        }
        int end = trip.tiles[trip.tiles.Count - 1];
        return city.grid[end]?.Road == true && AtGate(end,home);
    }

    bool AtGate(int tile, Site home) {
        foreach (var dir in CitySimulation.Dirs) {
            int next = Neighbor(tile,dir);
            if (next >= 0 && city.grid[next] == home) return true;
        }
        return false;
    }

    // A cart already on a road follows that network. An approaching cart can still cross open ground.
    List<int> FromTile(int start, bool onRoad, Site home) {
        var open = new Queue<int>();
        var previous = new Dictionary<int,int> { [start] = -1 };
        open.Enqueue(start);
        while (open.Count > 0) {
            int current = open.Dequeue();
            bool road = city.grid[current]?.Road == true;
            if (road && Passable(current) && AtGate(current,home)) {
                var result = new List<int>();
                for (int i = current; i >= 0; i = previous[i]) result.Add(i);
                result.Reverse();
                return result;
            }
            foreach (var dir in CitySimulation.Dirs) {
                int next = Neighbor(current,dir);
                if (next < 0 || previous.ContainsKey(next) || !CanStep(current,next)) continue;
                if ((onRoad || road) && city.grid[next]?.Road != true) continue;
                previous.Add(next,current);
                open.Enqueue(next);
            }
        }
        return null;
    }

    public bool Reroute(HouseholdJourney trip, Site home) {
        int current = trip.Cell, next = trip.Next;
        List<int> route = null;
        if (trip.phase > 0 && CanStep(current,next) && (!trip.onRoad || city.grid[next]?.Road == true)) {
            route = FromTile(next, trip.onRoad || city.grid[current]?.Road == true, home);
            if (route != null) route.Insert(0,current);
        }
        if (route == null) {
            route = FromTile(current,trip.onRoad,home);
            if (route == null) return false;
            if (trip.phase > 0) {
                route.Insert(0,next);
                trip.phase = 1 - trip.phase;
            }
        }
        trip.tiles = route;
        trip.index = 0;
        trip.unloading = 0;
        return true;
    }
}
