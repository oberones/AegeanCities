#if AEGEAN_BUILD_CHECK
using System;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    void RestoreTrial(string label) {
        var state=ReadCandidate(campaignSaves[label]);
        StartCity(state,false);
        page=""; paused=false;
    }

    void TestTideAndRescue(Report report) {
        CampaignCheck(report,"turning tide and civilian meals",() => {
            RestoreTrial("between-campaigns");
            ExpectCampaign(ResumeEpisode(),"Coast opening");
            var city=sim;
            int warning=city.EventTick(city.Start.episode.events.First(e=>e.id=="sight"));
            Act("repair");
            ExpectCampaign(city.EventTick(city.Start.episode.events.First(e=>e.id=="sight"))<warning,"Beacon advances sighting");
            Act("watch"); Act("cove-food");
            Act("rescue","crew-one");
            AdvanceUntil(()=>city.data.run.active.events.Contains("tide"),900,"Tide");
            var active=city.data.run.active;
            ExpectCampaign(active.fulfilled.Contains("hold") && city.data.run.lifecycle=="active" &&
                active.fedCrews.SequenceEqual(new[]{"crew-one"}) && city.StoryStock("cove","Crew food")==city.EpisodeBalance.crewRation,
                "After tide the second crew and one complete ration remain");
            Act("rescue","crew-two");
            AdvanceUntil(()=>sim.data.run.lifecycle=="result",500,"Late crew lands and eats after tide");
            RestoreTrial("between-campaigns");
            ExpectCampaign(ResumeEpisode(),"Replay coast");
            city=sim; active=city.data.run.active;
            Act("rescue","crew-one"); Act("rescue","crew-two");
            AdvanceUntil(()=>active.receipts.Count(r=>r.recipient=="cove")==2,280,"Both crews ashore before provisioning");
            ExpectCampaign(active.fedCrews.Count==0,"Cove landings cannot pay for a meal");
            Act("cove-food");
            AdvanceUntil(()=>active.fedCrews.Count==2,550,"Both crews ate");
            AdvanceUntil(()=>active.integrity==0,600,"Unstaffed watch fell");
            ExpectCampaign(city.data.run.lifecycle=="failed" && !active.events.Contains("tide"),"Rescue cannot win a failed watch");
            ExpectCampaign(ResumeEpisode() && sim.data.run.entry.relief=="grain" && sim.data.run.active.fedCrews.Count==0,
                "Coast retry reinstalls the single incoming reserve");
            return "A late crew ate after the tide, early arrivals waited for food, and a fully fed cove still lost an unstaffed watch.";
        });
    }
}
#endif
