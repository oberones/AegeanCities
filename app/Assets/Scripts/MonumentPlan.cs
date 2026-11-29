using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

[Serializable] public class PlanTile { public int x,z,type,lift; }
[Serializable] public class MonumentPlan { public string key; public int w,h; public PlanTile[] tiles; }
[Serializable] public class MonumentCatalog { public MonumentPlan[] items; }

public partial class CityMesh {
    static Dictionary<string,MonumentPlan> plans;
    void Sanctuary(string key, float w, float d) {
        if (plans == null) {
            var catalog = JsonUtility.FromJson<MonumentCatalog>(Resources.Load<TextAsset>("MonumentPlans").text);
            plans = catalog.items.ToDictionary(p => p.key);
        }
        var plan = plans[key];
        if (w != plan.w || d != plan.h) { Temple(w, d, false); return; }
        var originalOrigin = origin;
        var front = plan.tiles.First(t => t.type == 0 || t.type == 110);
        var back = plan.tiles.FirstOrDefault(t => t.type == 1);
        foreach (var tile in plan.tiles) {
            float x = tile.x - (w-1)*.5f, z = tile.z - (d-1)*.5f;
            float y = .10f + tile.lift * .09f;
            int t = tile.type;
            if (t == 0 || t == 1 || t == 110) continue;
            if (t == 1000) { Box(x,.09f,z,.99f,.018f,.99f,Leaf); continue; }
            if (t >= 1001) {
                if (t==1002 || t==1004) Tree(x,.1f,z,1.1f,t==1004,tile.x);
                else Stone(x,.1f,z,.35f,.32f,t==1003?Bronze:Rock,tile.z);
                continue;
            }
            Box(x,.09f,z,.978f,.044f+tile.lift*.09f,.978f,t>=55&&t<=60?Color.Lerp(Sand,Marble,(t-55)/5f):Marble);
            if (t==2) { Box(x,y+.06f,z,.72f,.24f,.66f,Marble); Ring(x,y+.30f,z,.17f,.30f,.12f,Bronze); }
            else if ((t>=7&&t<55)||(t>=61&&t<=108)) {
                Box(x,y+.05f,z,.68f,.22f,.68f,Marble); Ring(x,y+.27f,z,.24f,.155f,.65f,Bronze);
                Stone(x,y+.91f,z,.14f,.24f,Bronze,t); Box(x-.16f,y+.63f,z,.055f,.61f,.055f,Gold);
            } else if (t>=109) { Column(x,y+.05f,z,.14f,.85f); Ring(x,y+.90f,z,.18f,.10f,.18f,Bronze,8); }
        }
        float centerX = front.x + 1.5f - (w-1)*.5f;
        float centerZ = ((front.z+(back?.z??front.z))*.5f)+1.5f-(d-1)*.5f;
        origin += new Vector3(centerX,.12f+front.lift*.09f,centerZ);
        Temple(4.1f,back==null?4.1f:4+Math.Abs(front.z-back.z),false);
        origin=originalOrigin;
    }
}
