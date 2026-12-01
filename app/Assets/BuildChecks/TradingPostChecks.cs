#if AEGEAN_BUILD_CHECK
using System.Collections;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    IEnumerator TestTradingPostModel(Report report) {
        // Clear the granary beside the starter agora to compare the two buildings from the city camera.
        StartCity(new CitySave(), true);
        var agora = sim.At(39,34);
        sim.Place("clear",44,34,false,out _);
        bool placed = sim.Place("trade",43,34,false,out var reason);
        if (!placed) {
            report.steps.Add(new TestStep("trading post model",false,reason));
            yield break;
        }
        view.SyncSites();
        var post = sim.At(43,34);
        view.center = (agora.Center + post.Center) / 2;
        view.CameraMove(rail * scale);
        Choose("trade");
        yield return CaptureCampaignFrame("trading-post-and-agora");
        Inspect(new Vector2Int(post.x,post.z));
        view.zoom = 5;
        yield return CaptureCampaignFrame("trading-post-detail");

        MeshCollider ColliderAt(Site site) {
            Physics.SyncTransforms();
            var center = site.Center;
            var above = new Vector3(center.x,sim.land.Y(site.x,site.z) + 5,center.y);
            return Physics.Raycast(above,Vector3.down,out var hit,6) ? hit.collider as MeshCollider : null;
        }
        bool Fits(Site site, MeshCollider collider) {
            if (collider == null || collider.sharedMesh != collider.GetComponent<MeshFilter>().sharedMesh) return false;
            var bounds = collider.bounds;
            var center = site.Center;
            return bounds.min.x >= center.x - site.W / 2f && bounds.max.x <= center.x + site.W / 2f
                && bounds.min.z >= center.y - site.H / 2f && bounds.max.z <= center.y + site.H / 2f;
        }
        var full = ColliderAt(post);
        var market = ColliderAt(agora);
        bool distinct = full != null && market != null && market.sharedMesh.vertexCount != full.sharedMesh.vertexCount;
        bool fits = Fits(post,full);
        float fullTop = full != null ? full.sharedMesh.bounds.max.y : 0;
        sim.Place("clear",post.x,post.z,false,out _);
        bool rotated = sim.Place("trade",post.x,post.z,true,out _);
        view.SyncSites();
        yield return null;
        var turned = sim.At(43,34);
        var turnedCollider = rotated ? ColliderAt(turned) : null;
        rotated &= turnedCollider != null && Fits(turned,turnedCollider)
            && Vector3.Dot(turnedCollider.transform.forward,Vector3.right) > .99f;

        StartCity(new CitySave {map=maps.First(m=>m.adventure=="interface" && m.colony==0).id,campaign=true},true);
        yield return null;
        var small = sim.data.sites.First(s=>s.key=="trade");
        view.center = small.Center;
        view.CameraMove(rail * scale);
        var tutorial = ColliderAt(small);
        bool scaled = small.W==1 && small.H==1 && Fits(small,tutorial)
            && Mathf.Abs((tutorial.sharedMesh.bounds.max.y - .09f) * 3 - (fullTop - .09f)) < .01f;
        page = tool = "";
        var screen = cam.WorldToScreenPoint(new Vector3(small.x,sim.land.Y(small.x,small.z),small.z));
        cell = view.Pick(screen);
        var pointer = new Vector2(screen.x / scale,(Screen.height - screen.y) / scale);
        HandleMapGesture(pointer,true,true,false);
        HandleMapGesture(pointer,false,false,true);
        bool inspected = page=="inspect" && selected==small;
        report.steps.Add(new TestStep("trading post model",distinct && fits && rotated && scaled && inspected,
            $"Distinct from agora: {distinct}. Fits 3×3: {fits}. Fits quarter-turn: {rotated}. Scaled to tutorial 1×1: {scaled}. Click opened trading post: {inspected}."));
    }
}
#endif
