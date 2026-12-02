#if AEGEAN_BUILD_CHECK
using System.Collections;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    void ClickTutorialTile(Vector2Int tile) {
        var screen = cam.WorldToScreenPoint(new Vector3(tile.x,sim.land.Y(tile.x,tile.y),tile.y));
        var pointer = new Vector2(screen.x/scale,(Screen.height-screen.y)/scale);
        cell = view.Pick(screen);
        HandleMapGesture(pointer,true,true,false);
        HandleMapGesture(pointer,false,false,true);
    }

    IEnumerator TestTutorial(Report report) {
        var entry = CampaignCatalogue.Current.Start("tutorial");
        atTitle=true; page="welcome";
        yield return ClickCampaignButton(entry.title);
        bool preview = page=="new" && foundingCampaign==entry.id;
        yield return ClickCampaignButton("Start city");
        bool guide = page=="adventure" && sim.Start==entry;
        yield return ClickCampaignButton("Return to city");
        paused=true;
        var plot = new Vector2Int(27,23);
        var gap = new Vector2Int(26,23);
        var home = sim.At(plot.x,plot.y);
        var granary = sim.data.sites.Single(s=>s.key=="granary");
        var market = sim.data.sites.Single(s=>s.key=="market");
        CampaignCheck(report,"tutorial disconnected plot and inspected road repair",()=>{
            ExpectCampaign(preview && guide && page=="" && sim.data.tutorialStep==0 && home.awaitingHousehold &&
                sim.PlotStatus(home)=="Needs road access" && granary.stored[0]>0 && home.food==0,"Initial diagnosis and stocked granary");
            ClickTutorialTile(plot);
            ExpectCampaign(selected==home && page=="inspect" && sim.data.tutorialStep==0,"Inspect disconnected plot");
            Choose("road");
            ClickTutorialTile(new Vector2Int(28,24)); // Occupied by the plot. Refusal earns no credit.
            ExpectCampaign(sim.data.tutorialStep==0 && sim.data.households.Count==0,"Refused placement");
            ClickTutorialTile(gap);
            ExpectCampaign(home.net>=0 && market.net==home.net && sim.data.tutorialStep==1 && sim.data.tutorialRoadConnected &&
                home.people==0 && sim.ReservedPlaces(home)>0 && !sim.data.tutorialHouseholdArrived,"Road and incoming journey");
            RememberCampaign("tutorial-incoming");
            return "Inspected the marked plot, observed Needs road access, and joined it to the agora with one road tile. A cart reserved beds before any residents arrived.";
        });
        bool loaded = SaveGame() && LoadGame();
        paused=true;
        home=sim.At(plot.x,plot.y); market=sim.data.sites.Single(s=>s.key=="market");
        CampaignCheck(report,"tutorial household arrival",()=>{
            ExpectCampaign(loaded && sim.data.tutorialStep==1 && sim.ReservedPlaces(home)>0 && home.people==0 &&
                sim.TutorialObjective==sim.Lesson.objectives[1],"Restore the road and incoming household");
            for(int i=0;i<12 && sim.data.tutorialStep==1;i++) RunCityMonth();
            ExpectCampaign(home.people>0 && !home.awaitingHousehold && sim.data.tutorialHouseholdArrived &&
                sim.data.tutorialStep==2 && !sim.data.tutorialFoodDelivered && home.food==0,"Cart unload");
            RunCityMonth();
            ExpectCampaign(sim.Food>0 && home.food==0 && sim.data.tutorialStep==2,"Stored food alone");
            return home.people+" residents in the first home. Wheat remained in the granary while the food stall was closed.";
        });
        ClickTutorialTile(new Vector2Int(market.x+1,market.z+1));
        bool inspected = selected==market && page=="inspect";
        int before = sim.Food;
        yield return ClickCampaignButton("Food vendor  ·  "+sim.VendorCost+" dr");
        CampaignCheck(report,"tutorial actual food delivery",()=>{
            ExpectCampaign(inspected && (market.vendors&1)!=0 && sim.data.tutorialStep==2,"Open food vendor through inspection");
            for(int i=0;i<10 && !sim.data.tutorialCompleted;i++) RunCityMonth();
            ExpectCampaign(sim.data.tutorialStep==3 && sim.data.tutorialCompleted && sim.data.tutorialFoodDelivered &&
                home.people>0 && home.food>0 && sim.Food<before,"Physical food delivery to lesson home");
            RememberCampaign("tutorial-fed");
            return "The agora withdrew wheat from the connected granary and fed the occupied home. The household inspection shows Food supplied.";
        });
        Open("adventure");
        yield return ClickCampaignButton("Restart tutorial");
        bool reset = sim.Start==entry && sim.data.tutorialStep==0 && !sim.data.tutorialCompleted &&
            sim.At(plot.x,plot.y).awaitingHousehold && sim.At(gap.x,gap.y)==null && sim.data.households.Count==0 &&
            sim.data.sites.Single(s=>s.key=="market").vendors==0;
        StartCity(CampaignCatalogue.Current.Start("broken-route").NewCity("Normal"),true);
        report.steps.Add(new TestStep("tutorial restart and mode isolation",reset && string.IsNullOrEmpty(sim.data.lessonId) &&
            sim.data.tutorialStep==0 && !sim.data.tutorialRoadConnected && !sim.data.tutorialHouseholdArrived &&
            !sim.data.tutorialFoodDelivered && !sim.data.tutorialCompleted,"Restart restores the missing road and vacant plot. Founding a campaign clears all lesson progress."));
    }
}
#endif
