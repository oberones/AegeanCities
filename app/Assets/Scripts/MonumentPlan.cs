using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

[Serializable] public class MonumentPlan {
    public string key;
    public string[] rows;
}

[Serializable] public class MonumentCatalog {
    public MonumentPlan[] items;
    static Dictionary<string,MonumentPlan> plans;

    public static void ValidateFootprints(BuildingRule[] buildings) {
        var source = Resources.Load<TextAsset>("MonumentPlans");
        if (source == null) throw new InvalidDataException("Missing MonumentPlans.json");
        var definitions = JsonUtility.FromJson<MonumentCatalog>(source.text).items.ToDictionary(p => p.key);
        var monuments = buildings.Where(b => b.key == "palace" || CitySimulation.IsSanctuary(b.key));
        foreach (var rule in monuments) {
            if (!definitions.TryGetValue(rule.key,out var plan) || plan.rows?.Length != rule.h ||
                plan.rows.Any(row => row?.Length != rule.w || row.Any(tile => !".hacwt".Contains(tile))))
                throw new InvalidDataException("Invalid monument footprint for " + rule.key);
            var halls = new List<Vector2Int>();
            for (int z = 0; z < rule.h; z++)
                for (int x = 0; x < rule.w; x++)
                    if (plan.rows[z][x] == 'h') halls.Add(new Vector2Int(x,z));
            if (halls.Count == 0 || halls.Count !=
                (halls.Max(t => t.x)-halls.Min(t => t.x)+1) * (halls.Max(t => t.y)-halls.Min(t => t.y)+1))
                throw new InvalidDataException("Invalid hall in " + rule.key);
        }
        if (definitions.Count != monuments.Count()) throw new InvalidDataException("Unused monument plan");
        plans = definitions;
    }

    public static MonumentPlan Get(string key) => plans[key];
}

public partial class CityMesh {
    void Courtyard(string key) {
        var plan = MonumentCatalog.Get(key);
        int depth = plan.rows.Length, width = plan.rows[0].Length;
        float left = (width - 1) * -.5f, front = (depth - 1) * -.5f;
        int west = width, east = -1, south = depth, north = -1;
        for (int z = 0; z < depth; z++) {
            for (int x = 0; x < width; x++) {
                float px = left + x, pz = front + z;
                char mark = plan.rows[z][x];
                Box(px,.085f,pz,.97f,.045f,.97f,mark == 't' ? Leaf : Marble);
                switch (mark) {
                    case 'h':
                        west = Math.Min(west,x); east = Math.Max(east,x);
                        south = Math.Min(south,z); north = Math.Max(north,z);
                        break;
                    case 'a':
                        Box(px,.13f,pz,.7f,.28f,.58f,Sand);
                        Ring(px,.41f,pz,.22f,.31f,.13f,Bronze);
                        break;
                    case 'c': Column(px,.13f,pz,.14f,1.15f); break;
                    case 'w': Villa(px,pz,.72f,.8f,.65f,x+z); break;
                    case 't': Tree(px,.13f,pz,1.18f,x%2==0,z*width+x); break;
                }
            }
        }
        var saved = origin;
        origin += new Vector3(left + (east+west)*.5f,.05f,front + (north+south)*.5f);
        Temple(east-west+1f,north-south+1f,key=="palace");
        origin = saved;
    }
}
