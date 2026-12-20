#if AEGEAN_BUILD_CHECK
using System.Linq;
using System;
using UnityEngine;

public partial class AegeanGame {
    void AdvanceUntil(Func<bool> condition,int budget,string reason) {
        page=""; paused=false;
        for (int i=0;i<budget && !condition();i++) {
            if (page!="" || sim.data.run.lifecycle!="active") break;
            AdvanceCityTime(1f/30);
        }
        ExpectCampaign(condition(),reason+" · "+sim.News+" · "+sim.data.run.episodeId+" "+sim.data.run.active.elapsed);
    }

    void Act(string action,string target="") {
        ExpectCampaign(sim.StoryAction(action,target),sim.Start.episode.id+" "+action+" "+target+" · "+sim.News);
    }

    System.Collections.IEnumerator BeginSweepCity(string level) {
        atTitle=true; page="welcome"; RefreshSaveAvailability();
        yield return ClickCampaignButton("New Game");
        yield return ClickCampaignButton("Campaigns");
        yield return ClickCampaignButton("Mycenaeans");
        yield return ClickCampaignButton(CampaignCatalogue.Current.campaigns[0].title);
        yield return ClickCampaignButton(level=="VeryEasy"?"Very easy":level);
        yield return ClickCampaignButton("Start episode");
        if (startNewConfirm) yield return ClickCampaignButton("Replace current city");
    }

    void PlayInheritance(Report report,string relief,string cart,bool record,string level="Normal") {
        bool measure=relief=="grain" && cart=="seed";
        CampaignCheck(report,level=="Normal" ? "inheritance "+relief+" and "+cart : "six episodes on "+level,() => {
            ExpectCampaign(!atTitle && sim.Start.episode?.id=="five-cups" && sim.data.difficulty==level && sim.data.run.outcomes.Count==0,"Found the selected difficulty through New Game");
            string verdict=relief=="tools" ? cart=="seed"?"honored":"broken" : "declined";
            PlayFeast(verdict);
            ExpectCampaign(ResumeEpisode(),"Enter Tiryns");
            if (record) RememberCampaign("harbor-opening");
            string departure=(relief=="grain")== (cart=="seed")?"quay":"beach";
            if (departure=="quay") { Act("pledge"); Act("oil"); }
            Act("haul-"+relief,departure);
            AdvanceUntil(()=>sim.data.run.active.orders.Any(o=>o.id=="quay-haul" && o.phase=="delivered"),700,"Quayside haul");
            int departureStep=sim.data.run.active.elapsed;
            int before=sim.data.coins;
            Act("sail",departure);
            int fare=before-sim.data.coins;
            if (record) RememberCampaign("relief-under-sail");
            ExpectCampaign(sim.data.run.active.choices.relief==relief && sim.data.run.active.choices.departure==departure &&
                sim.StoryStock(relief=="grain"?"tools":"grain",relief=="grain"?"Bronze tools":"Relief grain")>0,"One hold left ashore");
            AdvanceUntil(()=>sim.data.run.lifecycle=="result",900,"Coast landing");
            if (record) RememberCampaign("between-campaigns");
            ExpectCampaign(ResumeEpisode(),"Enter Two Sails");
            var active=sim.data.run.active;
            ExpectCampaign(active.beacon==(relief=="tools") && sim.StoryStock("granary","Relief grain")==
                (relief=="grain"?sim.EpisodeBalance.foodReserve:0),"Inherited relief delivered once");
            if (!active.beacon) Act("repair");
            Act("watch"); Act("rescue","crew-one"); Act("rescue","crew-two");
            Act("cove-food");
            AdvanceUntil(()=>active.events.Contains("sight"),300,"Warned at the coast");
            int sighted=active.elapsed;
            if (record) RememberCampaign("coast-warning");
            AdvanceUntil(()=>active.events.Contains("landing"),400,"Approach reaches the coast");
            int warning=active.elapsed-sighted;
            AdvanceUntil(()=>sim.data.run.lifecycle=="result",1300,"Hold watch and feed crews");
            ExpectCampaign(active.fedCrews.Distinct().Count()==2 && sim.data.run.outcomes.Count==3,"Two individual crew meals");
            int coveReady=active.receipts.Max(r=>r.tick);
            int ration=active.receipts.Where(r=>r.recipient=="cove" && r.cargo!="").Sum(r=>r.quantity)/active.fedCrews.Count;
            ExpectCampaign(ResumeEpisode(),"Enter Pylos");
            if (level=="Normal") RememberCampaign("pylos-"+verdict);
            int fire=0;
            if (measure) {
                Act("scout");
                AdvanceUntil(()=>sim.data.run.lifecycle=="failed",1800,"Miss fire cutoff");
                fire=sim.data.run.active.elapsed;
                ExpectCampaign(ResumeEpisode() && sim.data.run.active.elapsed==0 && sim.data.run.entry.relief==relief &&
                    sim.data.run.active.orders.Count==0,"Retry from inherited Pylos opening");
            }
            Act("keepers","exit"); Act("millers","exit"); Act("cart-"+cart,"exit");
            if (record) RememberCampaign("last-cart-moving");
            AdvanceUntil(()=>sim.data.run.lifecycle=="result",1300,"Two groups and loaded cart escape");
            int escaped=sim.data.run.active.elapsed;
            ExpectCampaign(ResumeEpisode(),"Enter Argolid pass");
            if (record) RememberCampaign("pass-opening");
            Act("ridge");
            foreach (var id in new[]{"keepers","millers","inheritance","meal"}) Act(id,"camp");
            AdvanceUntil(()=>sim.data.run.lifecycle=="result",1800,"Travelers and next meal reach camp");
            ExpectCampaign(ResumeEpisode(),"Return to lower Tiryns");
            if (record) RememberCampaign("winter-opening");
            int interval=GovernWinter(false,record);
            if (measure) MeasureCampaign(report,level,fare,warning,ration,fire,sim.data.run.active.assignedWorkers,interval);
            var haul=sim.data.run.active.orders.First(o=>o.id=="winter-stock");
            var trace=sim.Start.layout.corridors.First(c=>c.variant==departure);
            ExpectCampaign(haul.route.Any(tile=>trace.cells.Any(p=>sim.land.Index(p.x,p.y)==tile)), "Inherited approach carried the winter provisions");
            ExpectCampaign(sim.data.run.lifecycle=="ending" && sim.data.run.outcomes.Count==6 &&
                sim.data.run.finalAccount.Contains(relief=="grain"?"grain":"tools") &&
                sim.data.run.finalAccount.Contains(cart=="seed"?"seed jars":"millstones"),"Household credits");
            if (record) RememberCampaign("final-feast");
            int lastMeal=sim.data.run.active.receipts.Where(r=>r.orderId.StartsWith("winter-keepers-") || r.orderId.StartsWith("winter-millers-")).Max(r=>r.tick);
            return $"{level}, {departure}. Relief sailed at step {departureStep} before wind at 1050. The cove was supplied by {coveReady} before tide at 720. Both parties and the cart cleared Pylos at {escaped} before {sim.EpisodeBalance.escapeDeadline}. The last household meal arrived at {lastMeal} before winter ended at 2400. "+sim.data.run.finalAccount;
        });
    }

    int GovernWinter(bool low,bool record=false) {
        var city=sim;
        string neighborhood=low ? "field" : "upper";
        if (low) {
            // Extend a side street for a home outside its suggested plot.
            foreach (int x in new[]{13,14}) ExpectCampaign(city.Place("road",x,29,false,out var reason),reason);
        }
        foreach (var plot in city.Start.layout.expansion.Where(p=>p.id.StartsWith(neighborhood,StringComparison.Ordinal))) {
            ExpectCampaign(city.Place(plot.key,plot.x+(low && plot.id=="field-house-a"?2:0),plot.z-(low && plot.id=="field-house-a"?1:0),plot.rotated,out var why),plot.id+" "+why);
        }
        Act("settle",neighborhood);
        if (city.data.difficulty=="Impossible") city.SetWages(2);
        if (!low) Act("carriers");
        Act("provision",neighborhood);
        if (city.data.run.entry.cart=="seed") { Act("sow"); Act("hire-mill"); }
        else { Act("exchange-seed"); Act("sow"); }
        Act("mill"); Act("oven");
        if (city.data.difficulty=="Impossible") city.SetLaborPriority(CitySimulation.Sector.Distribution,5);
        AdvanceUntil(()=>city.StoryStock(neighborhood+"-store","Winter grain")>=4,900,"Local winter reserve");
        Act("winter-meal","keepers"); Act("winter-meal","millers");
        if (record) {
            AdvanceUntil(()=>city.data.run.active.events.Contains("high-water"),850,"High water closed the field crossing");
            RememberCampaign("high-water");
        }
        AdvanceUntil(()=>city.data.run.active.elapsed>=city.EpisodeBalance.winterInterval,1000,"Second household ration period");
        Act("winter-meal","keepers"); Act("winter-meal","millers");
        int interval=city.data.run.active.elapsed;
        AdvanceUntil(()=>sim.data.run.lifecycle=="ending",2400,"House and feed both groups through winter");
        return interval;
    }
}
#endif
