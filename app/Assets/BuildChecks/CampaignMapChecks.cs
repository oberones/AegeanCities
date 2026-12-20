#if AEGEAN_BUILD_CHECK
using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    IEnumerator TestEpisodeGeography(Report report) {
        var directory=Path.Combine(Path.GetDirectoryName(testPath),"maps");
        var failures=new System.Collections.Generic.List<string>();
        foreach (var pair in new[]{("mycenaean-town","five-cups"),("relief-under-sail","empty-berth"),
            ("coast-warning","two-sails"),("last-cart-moving","last-cart"),("pass-opening","lion-road"),("winter-opening","place-at-table")}) {
            if (!campaignSaves.ContainsKey(pair.Item1)) { failures.Add(pair.Item2); continue; }
            RestoreTrial(pair.Item1);
            paused=true; page="";
            var episode=sim.Start.episode;
            var place=episode.layout.places.First(p=>IsCrisisPlace(episode.id,p.id));
            Locate(place);
            yield return null; yield return new WaitForEndOfFrame();
            var capture=ScreenCapture.CaptureScreenshotAsTexture();
            Write(Path.Combine(directory,pair.Item2+".png"),capture.EncodeToPNG()); Destroy(capture);
            if (mapFocus!=place || view.center!=(Vector2)place.gate || sim.DescribePlace(place).Length==0) failures.Add(place.id);
        }
        CampaignCheck(report,"two winter neighborhoods",() => {
            RestoreTrial("winter-opening");
            string original=JsonUtility.ToJson(sim.data.run.entry);
            GovernWinter(true);
            bool supplied=sim.data.run.lifecycle=="ending" && sim.data.run.active.receipts.Any(r=>r.orderId=="winter-millers-1" && r.tick>720 && r.tick<1440);
            RestoreTrial("winter-opening");
            ExpectCampaign(JsonUtility.ToJson(sim.data.run.entry)==original,"Changed the inherited opening");
            GovernWinter(false);
            ExpectCampaign(supplied && sim.data.run.active.carriers && sim.data.run.active.receipts.Any(r=>r.orderId=="winter-keepers-1" && r.tick>720 && r.tick<1440),
                "Both households need real food during the flood");
            return "Both neighborhoods housed the two families and delivered a second winter ration during high water.";
        });
        report.steps.Add(new TestStep("six campaign maps and landmarks",failures.Count==0,string.Join(", ",failures)));
    }
}
#endif
