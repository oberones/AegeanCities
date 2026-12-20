#if AEGEAN_BUILD_CHECK
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    void TestEncounters(Report report) {
        CampaignCheck(report,"Hera’s feast and service lamps",() => {
            foreach (string verdict in new[]{"honored","declined","broken"}) {
                // Replay from the Pylos opening actually earned under each vow in the complete runs.
                if (!campaignSaves.ContainsKey("pylos-"+verdict)) throw new System.InvalidOperationException("Missing earned Pylos opening "+verdict);
                foreach (bool keepersFirst in new[]{true,false}) {
                    RestoreTrial("pylos-"+verdict);
                    var state=sim.data.run.active;
                    ExpectCampaign(state.lamps==(verdict=="honored"),"Initial lamp memory");
                    Act(keepersFirst?"keepers":"millers","staging");
                    ExpectCampaign(state.lamps==(verdict=="honored" || keepersFirst),"First party changes the service lane");
                    if (!state.lamps) Act("scout");
                    string first=keepersFirst?"keepers":"millers", second=keepersFirst?"millers":"keepers";
                    Act(second,"exit");
                    AdvanceUntil(()=>state.orders.First(o=>o.id==first).phase=="staged",600,"Staging party arrived");
                    Act(first,"exit"); Act("cart-seed","exit");
                    AdvanceUntil(()=>sim.data.run.lifecycle=="result",1100,"Evacuate through the chosen lane");
                }
            }
            return "All three feast outcomes survived the trip to Pylos. Both party orders and a staged arrival reached safety.";
        });
        CampaignCheck(report,"Poseidon and both creature routes",() => {
            RestoreTrial("harbor-opening");
            Act("pledge"); Act("sell-oil");
            var state=sim.data.run.active;
            ExpectCampaign(state.vow=="surge" && !sim.StoryAction("haul-grain","quay") &&
                !sim.OpenRoad(6,20),"Surge closes the quay");
            string broken=CaptureCity();
            Act("haul-grain","beach");
            AdvanceUntil(()=>state.receipts.Any(r=>r.orderId=="quay-haul"),550,"Headland haul during surge");
            Act("sail","beach"); AdvanceUntil(()=>sim.data.run.lifecycle=="result",850,"Outer voyage during surge");
            StartCity(ReadCandidate(broken),false); state=sim.data.run.active;
            Act("oil"); Act("haul-tools","quay");
            AdvanceUntil(()=>state.receipts.Any(r=>r.orderId=="quay-haul"),500,"Restored quay haul");
            Act("sail","quay"); AdvanceUntil(()=>sim.data.run.lifecycle=="result",800,"Restored passage");
            foreach (bool lure in new[]{true,false}) {
                RestoreTrial("pass-opening");
                int goats=sim.StoryStock("flock","Goats");
                Act(lure?"lure":"ridge");
                ExpectCampaign(lure ? sim.StoryStock("flock","Goats")==goats-2 : sim.data.run.active.assignedWorkers==2,
                    "Pay for the chosen pass");
                foreach (var id in new[]{"millers","keepers","inheritance","meal"}) Act(id,"camp");
                RememberCampaign("beast-response");
                var route=sim.Start.layout.corridors.First(c=>c.id==(lure?"goat-track":"dry-ridge"));
                ExpectCampaign(sim.data.run.active.orders.All(o=>o.route.Any(tile=>route.cells.Any(p=>sim.land.Index(p.x,p.y)==tile))),
                    "The travelers follow the open road.");
                AdvanceUntil(()=>sim.data.run.lifecycle=="result",1800,"Reach east camp");
            }
            return "The sold and replaced jar changed the channel. Flock animals and staffed water opened different physical crossings.";
        });
    }

    void TestHistoricalNotes(Report report) {
        CampaignCheck(report,"paused historical notes and ending archive",() => {
            RestoreTrial("coast-warning");
            foreach (bool initiallyPaused in new[]{false,true}) {
                page=""; paused=initiallyPaused;
                var city=sim; int before=city.data.run.active.elapsed; double fraction=walkDebt;
                OpenHistoricalNote("two-sails");
                AdvanceCityTime(9);
                ExpectCampaign(page=="history" && city.data.run.active.elapsed==before && walkDebt==fraction,"Reading advanced the warning");
                ClosePanel();
                ExpectCampaign(page=="" && paused==initiallyPaused,"Restore previous pause state");
            }
            RestoreTrial("final-feast");
            foreach (var outcome in sim.data.run.outcomes) {
                page="adventure"; OpenHistoricalNote(outcome.episodeId);
                var note=CampaignCatalogue.Current.Episode(readNote).note;
                ExpectCampaign(page=="history" && note.citations.Length>0 && note.setting.Length>0 && note.inventions.Length>0 && note.limit.Length>0,"Revisit "+outcome.episodeId);
                ClosePanel();
            }
            var last=sim.Start.episode.note;
            ExpectCampaign(last.setting.Contains("five drinking cups") && last.setting.Contains("Medinet Habu") &&
                last.inventions.Contains("Doro") && CampaignCatalogue.Current.Episode("last-cart").note.limit.Contains("unknown"),
                "Evidence limits and paired testimony");
            return "Six offline notes reopened from the final feast. Reading a timed warning preserved its step, fraction and prior pause.";
        });
    }
}
#endif
