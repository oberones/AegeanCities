#if AEGEAN_BUILD_CHECK
using System.Collections;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    IEnumerator TestHousingModels(Report report) {
        StartCity(new CitySave(), true);
        paused = true;
        sim.Place("clear",32,32,false,out _);
        if (!sim.Place("house",32,32,false,out var reason)) {
            report.steps.Add(new TestStep("early housing models",false,reason));
            yield break;
        }

        // Keep four neighbors together for a comparison at gameplay and inspection scales.
        var hut = sim.At(32,32);
        var shack = sim.At(34,32);
        var hovel = sim.At(36,32);
        var homestead = sim.At(30,32);
        shack.level = 1;
        shack.rotated = true;
        hovel.level = 2;
        homestead.level = 3;
        foreach (var home in new[] { shack, hovel, homestead }) sim.changed.Add(home);
        view.SyncSites();
        view.center = (hut.Center + shack.Center) * .5f;
        Choose("house");
        yield return CaptureCampaignFrame("early-housing-street");
        view.zoom = 5;
        yield return CaptureCampaignFrame("early-housing-detail");

        bool Shows(Site site, string name) {
            if (sim.housing[site.level].label != name) return false;
            var source = Resources.Load<GameObject>("Buildings/" + name).GetComponentInChildren<MeshFilter>().sharedMesh;
            var center = site.Center;
            var above = new Vector3(center.x,sim.land.Y(site.x,site.z) + 4,center.y);
            Physics.SyncTransforms();
            if (!Physics.Raycast(above,Vector3.down,out var hit,5) || !(hit.collider is MeshCollider collider)) return false;
            var mesh = collider.sharedMesh;
            var bounds = collider.bounds;
            var screen = cam.WorldToScreenPoint(new Vector3(site.x,sim.land.Y(site.x,site.z),site.z));
            Inspect(view.Pick(screen));
            return selected == site && page == "inspect" && mesh == collider.GetComponent<MeshFilter>().sharedMesh
                && bounds.size.y > .6f && bounds.min.x >= center.x - 1 && bounds.max.x <= center.x + 1
                && bounds.min.z >= center.y - 1 && bounds.max.z <= center.y + 1
                && mesh.colors32.Skip(mesh.vertexCount - source.vertexCount).SequenceEqual(source.colors32);
        }

        bool placed = Shows(hut,"Hut") && Shows(shack,"Shack") && Shows(hovel,"Hovel");
        bool loaded = SaveGame() && LoadGame();
        hut = sim.At(32,32);
        loaded &= Shows(hut,"Hut") && Shows(sim.At(34,32),"Shack") && Shows(sim.At(36,32),"Hovel");
        hut.food = hut.water = hut.culture = 30;
        bool AdvanceTo(string name) {
            sim.TickMonth();
            view.SyncSites();
            return Shows(hut,name);
        }
        bool upgraded = AdvanceTo("Shack") && AdvanceTo("Hovel");
        sim.ClearLand(new Vector2Int(32,31),new Vector2Int(33,31),out _,out _);
        bool downgraded = AdvanceTo("Shack") && AdvanceTo("Hut");
        report.steps.Add(new TestStep("early housing models",placed && loaded && upgraded && downgraded,
            $"Placed, fitted and inspected all three models: {placed}. Restored from save: {loaded}. Upgraded: {upgraded}. Downgraded: {downgraded}."));
    }
}
#endif
