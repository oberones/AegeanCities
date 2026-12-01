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
        var trip = sim.data.households.Single();
        int startPopulation = sim.Population;
        view.SyncSites();
        view.center = hut.Center;
        Inspect(new Vector2Int(hut.x,hut.z));
        yield return CaptureCampaignFrame("waiting-plot-street");
        view.zoom = 5;
        yield return CaptureCampaignFrame("waiting-plot-detail");
        bool reserved = hut.awaitingHousehold && hut.people == 0 && sim.ReservedPlaces(hut) == trip.members;
        int start = trip.Cell, size = sim.land.size;
        bool fromEdge = start % size == 0 || start % size == size-1 || start / size == 0 || start / size == size-1;
        bool inland = sim.grid[start] == null && trip.tiles.Any(i => sim.grid[i]?.Road == true);
        sim.StepHouseholds(1f/30);
        string traveling = JsonUtility.ToJson(trip);
        bool resumed = SaveGame() && LoadGame() && JsonUtility.ToJson(sim.data.households.Single()) == traveling;
        paused = true;
        hut = sim.At(32,32);
        trip = sim.data.households.Single();
        for (int i=0;i<12000 && trip.tiles.Count - trip.index > 3;i++) sim.StepHouseholds(1f/30);
        view.center = trip.Position(size);
        view.zoom = 12.3f;
        Choose("house");
        yield return CaptureCampaignFrame("moving-cart-street");
        view.zoom = 5;
        yield return CaptureCampaignFrame("moving-cart-detail");
        string arrivalSnapshot = CaptureCity();
        Vector2 pos = trip.Position(size);
        var pointer = cam.WorldToScreenPoint(new Vector3(pos.x,sim.land.height[trip.Cell]+.47f,pos.y));
        var figure = view.PickCharacter(pointer,1);
        bool pulling = figure != null && figure.Walking && figure.Action == "Pull cart";
        for (int i=0;i<12000 && !trip.AtDestination;i++) sim.StepHouseholds(1f/30);
        sim.StepHouseholds(.4f);
        string unloading = JsonUtility.ToJson(trip);
        resumed &= hut.awaitingHousehold && sim.Population == startPopulation && SaveGame() && LoadGame()
            && JsonUtility.ToJson(sim.data.households.Single()) == unloading;
        paused = true;
        hut = sim.At(32,32);
        view.center = hut.Center;
        yield return CaptureCampaignFrame("cart-unloading");
        FinishIncoming(sim);
        view.SyncSites();
        bool settled = !hut.awaitingHousehold && hut.people == trip.members && sim.Population == startPopulation+trip.members;
        report.steps.Add(new TestStep("household journey",fromEdge && inland && reserved && pulling && resumed && settled,
            $"Boundary and overland approach: {fromEdge && inland}. Reserved plot: {reserved}. Custom pulling motion: {pulling}. Travel and unloading resumed: {resumed}. Settled once: {settled}."));
        view.zoom = 12.3f;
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
        string frames = System.Environment.GetEnvironmentVariable("AEGEAN_ARRIVAL_FRAMES");
        if (!string.IsNullOrEmpty(frames)) yield return CaptureArrivalMotion(frames,arrivalSnapshot);
    }

    IEnumerator CaptureArrivalMotion(string directory, string snapshot) {
        StartCity(ReadCandidate(snapshot),false);
        var trip = sim.data.households.Single();
        var lot = sim.At(trip.homeX,trip.homeZ);
        view.center = (lot.Center + trip.Position(sim.land.size)) * .5f;
        view.zoom = 5;
        paused = true;
        yield return null;
        System.IO.Directory.CreateDirectory(directory);
        int w = Screen.width * 2 / 5, h = Screen.height * 2 / 5;
        var rect = new Rect((cam.pixelWidth-w)/2, (Screen.height-h)/2,w,h);
        var frame = new Texture2D(w,h,TextureFormat.RGB24,false);
        int settledFrames = 0;
        for (int i=0; i<120 && settledFrames<10; i++) {
            if (i>=5) {
                paused = false;
                AdvanceCityTime(1f/12);
                paused = true;
            }
            yield return null;
            yield return new WaitForEndOfFrame();
            frame.ReadPixels(rect,0,0);
            Write(System.IO.Path.Combine(directory,$"frame-{i:D3}.png"),frame.EncodeToPNG());
            if (!lot.awaitingHousehold) settledFrames++;
        }
        Destroy(frame);
    }
}
#endif
