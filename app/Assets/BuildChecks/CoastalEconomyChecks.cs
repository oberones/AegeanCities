#if AEGEAN_BUILD_CHECK
using System.Linq;

public partial class AegeanGame {
    void TestCoastalEconomy(Report report) {
        CampaignCheck(report,"coincident warning and strict fire cutoff",() => {
            RestoreTrial("between-campaigns");
            ExpectCampaign(ResumeEpisode(),"Open the watch coast");
            Act("repair"); Act("watch");
            var coast=sim.data.run.active;
            int sight=sim.EventTick(sim.Start.episode.events.First(e=>e.id=="sight"));
            string trial=CaptureCheckpoint();
            Act("rescue","crew-one");
            AdvanceUntil(()=>coast.receipts.Any(r=>r.orderId=="crew-one"),120,"Measure the first crew’s voyage");
            int sailTime=coast.receipts.Single(r=>r.orderId=="crew-one").tick;
            StartCity(ReadCandidate(trial),false); coast=sim.data.run.active;
            AdvanceUntil(()=>coast.elapsed==sight-sailTime,120,"Reach crew launch time");
            Act("rescue","crew-one");
            AdvanceUntil(()=>coast.elapsed==sight-1,120,"One step before arrival and warning");
            RememberCampaign("coincident-warning");
            AdvanceUntil(()=>coast.events.Contains("sight"),2,"Beacon sighting");
            ExpectCampaign(coast.receipts.Single(r=>r.orderId=="crew-one").tick==sight,"Crew lands on warning step");
            Act("rescue","crew-two");
            AdvanceUntil(()=>coast.events.Contains("tide"),800,"Both parties ashore at tide");
            ExpectCampaign(coast.fedCrews.Count==0 && sim.data.run.lifecycle=="active","Unfed crews still wait");
            Act("one-ration");
            AdvanceUntil(()=>coast.fedCrews.Count==1,400,"First individual ration");
            string rationSnapshot=CaptureCheckpoint();
            StartCity(ReadCandidate(rationSnapshot),false); coast=sim.data.run.active;
            ExpectCampaign(coast.fedCrews.SequenceEqual(new[]{"crew-one"}) && sim.StoryStock("cove","Crew food")==0,"Retain the first crew’s ration after reload");
            Act("one-ration");
            AdvanceUntil(()=>sim.data.run.lifecycle=="result",500,"Second crew fed after tide");

            int trip=0;
            foreach (int offset in new[]{0,-1,0}) {
                RestoreTrial("pylos-declined");
                var active=sim.data.run.active;
                int deadline=sim.EpisodeBalance.escapeDeadline;
                if (trip>0) AdvanceUntil(()=>active.elapsed==deadline-trip+offset,deadline,"Wait to dispatch the final party");
                Act("keepers","exit"); Act("millers","exit"); Act("cart-seed","exit");
                AdvanceUntil(()=>sim.data.run.lifecycle!="active",deadline,"Resolve the evacuation");
                if (trip==0) { trip=active.elapsed; continue; }
                ExpectCampaign(offset==-1 ? sim.data.run.lifecycle=="result" && active.elapsed==deadline-1 :
                    sim.data.run.lifecycle=="failed" && active.elapsed==deadline && !active.fulfilled.Contains("escape"),
                    "Apply the strict fire cutoff before a same-step delivery");
            }
            return "A crew landed as the beacon signaled. Two crews waited past tide and consumed separate rations across a reload. Pylos accepted the last safe step and refused the cutoff step.";
        });
    }
}
#endif
