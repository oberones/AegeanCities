#if AEGEAN_BUILD_CHECK
using System;
using System.Collections;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    static void SettleHomes(CitySimulation city,int target) {
        if (target==5000) {
            int needed=(target-city.Population+9)/10;
            for (int road=28;road<=81 && needed>0;road+=6)
                foreach (int z in new[]{road-2,road+1})
                    for (int x=5;x<=103 && needed>0;x+=2) {
                        if (city.Place("house",x,z,false,out _)) {
                            needed--;
                            city.StepHouseholds(300);
                        }
                    }
            ExpectCampaign(needed==0,"Athens buildable space");
        } else {
            int houses=(target-city.Population+9)/10;
            for (int i=0;i<houses;i++) BuildConnected(city,"house");
        }
        for (int month=0;month<12 && city.Population<target;month++) {
            city.TickMonth();
            city.StepHouseholds(300);
        }
        ExpectCampaign(city.Population>=target,city.Start.id+" population "+city.Population+" / "+target);
    }

    IEnumerator TestGrandCampaign(Report report) {
        StartCity(CampaignCatalogue.Current.Start("mycenaean").NewCity("Normal"),true);
        paused=true;
        SettleHomes(sim,80);
        sim.Walk(1f/30);
        string order=CaptureCheckpoint();
        foreach (bool map in new[]{true,false}) {
            StartCity(ReadCandidate(order),false);
            paused=true;
            page="adventure";
            if (map) yield return ClickCampaignButton("Aegean map");
            int cash=sim.data.coins;
            yield return ClickCampaignButton("Dispatch to Thebes");
            page=map?"adventure":"world";
            yield return new WaitForEndOfFrame();
            bool dispatched=sim.data.run.active.remaining>0 && !sim.Dispatch("serpent") && sim.data.coins==cash-sim.MissionFare;
            if (!dispatched) {
                report.steps.Add(new TestStep("Regional orders in both views",false,"Dispatch from "+(map?"map":"ledger")));
                break;
            }
            if (!map) report.steps.Add(new TestStep("Regional orders in both views",true,"Both views dispatched the guard and rejected duplicate charges."));
        }
        foreach (string level in RulesFile.Difficulties) {
            CampaignCheck(report,"Road to Troy on "+level,()=>PlayChronicle(report,level,false));
            yield return null;
        }
        CampaignCheck(report,"Alternative treaties",()=>PlayChronicle(report,"Normal",true));
        if (campaignSaves.TryGetValue("retreat",out var home)) {
            StartCity(ReadCandidate(home),false);
            paused=true;
            page="adventure";
            yield return ClickCampaignButton("Depart for Amphipolis");
            bool locked=CheckpointLocked && sim.data.run.lifecycle=="result";
            yield return ClickCampaignButton("Close");
            string before=CampaignSignature();
            paused=false;
            AdvanceCityTime(10);
            yield return FindCampaignButton("City ledger");
            locked &= page=="" && !checkButtonCenter.HasValue && before==CampaignSignature();
            yield return ClickCampaignButton("Campaign panel");
            yield return ClickCampaignButton("Continue to Amphipolis");
            report.steps.Add(new TestStep("Departure checkpoint",locked && !CheckpointLocked &&
                sim.Start.episode?.id=="crossing","Closed the result, checked the cargo and clock, then continued to Amphipolis."));
        }
        paused=false;
    }

    string PlayChronicle(Report report,string level,bool alternate) {
        var catalogue=CampaignCatalogue.Current;
        var city=catalogue.OpenEpisode("cadmus",level);
        bool record=level=="Normal" && !alternate;
        void Remember(string name) {
            if (!record) return;
            city.data.slotRevision=Guid.NewGuid().ToString("N");
            campaignSaves[name]=JsonUtility.ToJson(city.data);
        }
        var seen=new System.Collections.Generic.HashSet<string>();
        foreach (string id in catalogue.EpisodeOrderIds()) {
            var episode=city.Start.episode;
            ExpectCampaign(id==episode.id,"Unexpected successor "+episode.id);
            seen.Add(city.data.layoutId);
            if (episode.landing) {
                string checkpoint=JsonUtility.ToJson(city.data);
                if (id=="crossing") {
                    Remember("colony");
                    while (city.data.run.lifecycle=="active") city.Walk(1f/30);
                    if (!alternate) report.Measure("landing","Supply fleet departure",city.data.run.active.elapsed,"steps",level);
                    var failed=new CitySimulation(ReadCandidate(JsonUtility.ToJson(city.data)),false);
                    var retreat=catalogue.Retreat(failed.data);
                    ExpectCampaign(retreat.data.landscapeId=="Athens" && retreat.data.run.outcomes.Any(o=>o.episodeId=="charter")
                        && retreat.CurrentGoal.id=="sail" && retreat.data.goods[6]>=2,"Retreat to Athens");
                    city=retreat;
                    Remember("retreat");
                    ExpectCampaign(city.Dispatch("sail",true) && catalogue.RecordResult(city.data),"Prepare again");
                    var second=catalogue.OpenEpisode(id,level,city.data);
                    city=catalogue.OpenEpisode(id,level,failed.data);
                    ExpectCampaign(second.LandingLimit==city.LandingLimit+CitySimulation.ReserveSteps,"Retreat and reinforce");
                    ExpectCampaign(city.data.run.active.elapsed==0 && second.data.goods.SequenceEqual(city.data.goods) &&
                        city.data.goods.SequenceEqual(ReadCandidate(checkpoint).goods),"Retry with original cargo");
                }
            }
            if (id=="cadmus") {
                city.TickMonth();
                ExpectCampaign(city.data.goods[5]==0 && city.QuarryBlocked,"Closed marble spring");
                for (int x=city.Start.layout.cameraX-16;x>=0;x--)
                    if (city.land.Buildable(x,city.Start.layout.cameraZ))
                        city.Place("road",x,city.Start.layout.cameraZ,false,out _);
            }
            foreach (var goal in episode.objectives) {
                ExpectCampaign(city.CurrentGoal==goal,id+" / "+goal.id);
                if (goal.condition=="population") SettleHomes(city,goal.quantity);
                else if (goal.condition=="building") {
                    int missing=goal.quantity-city.ProgressFor(goal);
                    for (int i=0;i<missing;i++) BuildConnected(city,goal.target);
                } else if (goal.condition=="sanctuary") {
                    foreach (string key in new[]{"god0","god1","god3","god4"}) BuildConnected(city,key);
                } else {
                    if (goal.condition=="branch") ExpectCampaign(city.Alternate(goal)==alternate,"Inherited route "+goal.id);
                    if (goal.id=="crete") {
                        ExpectCampaign(!city.QuarryBlocked,"Serpent removed");
                        for (int i=0;i<8 && city.data.goods[5]<2;i++) city.TickMonth();
                        ExpectCampaign(city.data.goods[5]>=2,"Cut marble");
                    }
                    if (goal.id=="hydra") {
                        for (int i=0;i<5;i++) city.TickMonth();
                        ExpectCampaign(city.data.goods[7]>=3,"Forge armor");
                    }
                    int good=Array.IndexOf(CitySimulation.Goods,city.OrderGood(goal));
                    while (good>=0 && city.data.goods[good]<goal.quantity)
                        ExpectCampaign(city.Trade(good,true),"Purchase "+goal.good+" "+city.News);
                    int cash=city.data.coins;
                    ExpectCampaign(city.Dispatch(goal.id,alternate && goal.condition=="choice"),id+" dispatch "+goal.id+" "+city.OrderBlock(goal));
                    ExpectCampaign(!city.Dispatch(goal.id),"Duplicate order");
                    if (goal.id=="serpent") {
                        Remember("envoys");
                        if (!alternate) report.Measure("voyage","Expedition fee",cash-city.data.coins,"drachmas",level);
                        city=new CitySimulation(ReadCandidate(JsonUtility.ToJson(city.data)),false);
                    }
                    int steps=0;
                    while (city.data.run.active.remaining>0 && steps<600) { city.Walk(1f/30); steps++; }
                    if (goal.id=="serpent" && !alternate) report.Measure("travel","Expedition duration",steps,"steps",level);
                    if (goal.id=="crete") ExpectCampaign(city.data.goods[4]==4 && city.data.goods[9]==4,"Cretan cargo");
                }
                city.Walk(1f/30);
                ExpectCampaign(city.data.run.active.fulfilled.Contains(goal.id),id+" credit "+goal.id);
            }
            ExpectCampaign(catalogue.RecordResult(city.data) && !catalogue.RecordResult(city.data),"Single result "+id);
            city=new CitySimulation(ReadCandidate(JsonUtility.ToJson(city.data)),false);
            if (id=="cadmus") Remember("between-campaigns");
            if (city.data.run.lifecycle=="ending") break;
            city=catalogue.OpenEpisode(city.data.run.nextEpisode,level,city.data);
        }
        ExpectCampaign(seen.Count==11 && city.data.run.outcomes.Count==14 && city.data.run.lifecycle=="ending" &&
            city.Start.episode.id=="horse","Shared victory");
        Remember("victory");
        return "Played 14 episodes on 11 maps, returned from both colonies, grew Athens to 5,000 and took Troy.";
    }
}
#endif
