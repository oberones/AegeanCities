#if AEGEAN_BUILD_CHECK
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    void BuildForFeast(string key,int x,int z) {
        ExpectCampaign(sim.Place(key,x,z,false,out var why),key+" at "+x+", "+z+" · "+why);
    }

    void PlantFeastWheat() {
        ExpectCampaign(!sim.Available("pasture") && !sim.Available("sheep") && !sim.Available("bronze"),"Industries locked at founding");
        for (int x=9;x<=13;x++) BuildForFeast("road",x,20);
        BuildForFeast("granary",16,21);
        BuildForFeast("market",20,21);
        BuildForFeast("well",26,21);
        ExpectCampaign(sim.InstallVendor(sim.At(20,21),1),"Open the agora food vendor");
        BuildForFeast("wheat",8,17);
        BuildForFeast("wheat",11,17);
        AdvanceUntil(()=>sim.Available("sheep") && sim.FeastAvailable("Wheat")>=25,14000,"Grow three shacks and harvest wheat for both the homes and the palace");
        ExpectCampaign(sim.FeastHouseholds(1)>=3 && sim.FeastHouseholds(2)==0 && !sim.Available("store"),"Wheat and water unlock sheep before the palace pays");
    }

    void RaiseFeastSheep() {
        BuildForFeast("pasture",16,16);
        BuildForFeast("sheep",14,21);
        BuildForFeast("house",28,18);
        AdvanceUntil(()=>sim.FeastHouseholds(2)>=3 && sim.At(28,18).people>0 && sim.FeastAvailable("Mutton")>=4,14000,"Supply mutton and settle the first new household");
        ExpectCampaign(sim.At(20,21).feastMuttonStocked && !sim.Available("bronze") && sim.Population<=120,"Six occupied houses and three hovels still need another home for bronze");
    }

    void ExpandForFeastBronze() {
        BuildForFeast("house",23,21);
        ExpectCampaign(!sim.Available("bronze") && sim.At(23,21).people==0,"An empty plot adds no residents");
        AdvanceUntil(()=>sim.Available("bronze"),17000,"New arrivals bring the town to the bronze population");
        ExpectCampaign(sim.Population>=CitySimulation.FeastBronzePopulation && sim.At(23,21).people>0,"Count actual arrivals for bronze");
    }

    void BuildFeastWorkshops() {
        BuildForFeast("store",10,21);
        BuildForFeast("road",28,21);
        for (int z=22;z<=24;z++) BuildForFeast("road",28,z);
        BuildForFeast("road",29,24);
        BuildForFeast("bronze",29,25);
        BuildForFeast("sculpture",8,21);
    }

    void DeliverFeastStage(string id) {
        ExpectCampaign(sim.FeastOrder?.id==id && sim.SendFeastCart(),id+" · "+sim.News);
        AdvanceUntil(()=>sim.data.run.active.fulfilled.Contains(id),350,"Receive and pay "+id);
    }

    void PlayFeast(string verdict) {
        sim.OfferFeastVow(verdict!="declined");
        PlantFeastWheat();
        if (verdict=="honored") ExpectCampaign(sim.ReserveFeastWheat(),"Reserve the five household shares");
        DeliverFeastStage("feast-wheat");
        ExpectCampaign(sim.data.run.active.choices.hera==verdict,"Record the first-harvest promise");
        if (verdict=="broken") RememberCampaign("broken-vow");
        RaiseFeastSheep();
        DeliverFeastStage("feast-mutton");
        ExpandForFeastBronze();
        BuildFeastWorkshops();
        AdvanceUntil(()=>sim.FeastAvailable("Bronze cups")==5,13000,"Local foundry and cup workshop");
        DeliverFeastStage("feast-cups");
    }

    IEnumerator CaptureFeast(string name) {
        yield return null;
        yield return new WaitForEndOfFrame();
        var frame=ScreenCapture.CaptureScreenshotAsTexture();
        Write(Path.Combine(CheckEvidenceDirectory,"feast",name+".png"),frame.EncodeToPNG());
        Destroy(frame);
    }

    void CheckEarlyFeastCart() {
        ExpectCampaign(InstallCheckpoint(CampaignCatalogue.Current.OpenEpisode("five-cups","Normal")),"Open first-harvest trial");
        for (int x=9;x<=13;x++) BuildForFeast("road",x,20);
        BuildForFeast("wheat",11,17);
        BuildForFeast("granary",16,21);
        BuildForFeast("market",12,21);
        BuildForFeast("well",10,21);
        AdvanceUntil(()=>sim.FeastAvailable("Wheat")>0,4000,"First harvest ready for dispatch");
        int harvest=sim.FeastAvailable("Wheat");
        ExpectCampaign(sim.SendFeastCart() && sim.FeastAvailable("Wheat")==0,"The cart can take the whole first harvest");
        AdvanceUntil(()=>!sim.FeastCartMoving,350,"First cart reaches the gate");
        ExpectCampaign(sim.FeastReceived(sim.FeastOrder)==harvest && harvest<sim.FeastOrder.quantity,"A partial wheat order still awaits its payment");
        ExpectCampaign(sim.InstallVendor(sim.At(12,21),1),"Open the food vendor after dispatch");
        BuildForFeast("clear",19,20);
        AdvanceCityTime(32);
        ExpectCampaign(sim.FeastHouseholds(1)==0,"The agora cannot feed huts from an empty granary");
        AdvanceUntil(()=>sim.FeastHouseholds(1)==2,10000,"Supply the first two huts on the granary road");
        ExpectCampaign(!sim.Available("sheep") && !sim.CanPlace("pasture",16,16,false,out _),"Two households leave sheep farming locked");
        BuildForFeast("road",19,20);
        AdvanceUntil(()=>sim.Available("sheep"),11000,"Restore service to a third household");
        ExpectCampaign(sim.FeastHouseholds(1)>=3 && sim.data.run.active.fulfilled.Count==0,"Three shacks can unlock sheep before the first palace payment");
    }

    IEnumerator TestFeast(Report report) {
        CheckEarlyFeastCart();
        ExpectCampaign(InstallCheckpoint(CampaignCatalogue.Current.OpenEpisode("five-cups","Normal")),"Open feast");
        var opening=sim;
        page="adventure";
        yield return FindCampaignButton("Hint");
        ExpectCampaign(checkButtonCenter.HasValue,"Feast hint starts collapsed");
        yield return CaptureFeast("opening");
        page="";
        yield return CaptureFeast("palace-village");
        var gate=sim.At(30,20);
        ExpectCampaign(gate?.key=="mycenae-palace" && sim.At(29,20)?.Road==true && sim.At(29,19)==null && sim.At(29,21)==null &&
            !sim.CanPlace("road",31,20,false,out _) && !sim.CanPlace("mycenae-palace",1,1,false,out _),
            "The main street ends at the reserved palace enclosure");
        AdvanceCityTime(96);
        bool basic=sim.Population>0 && sim.data.sites.All(s=>s.Road || s.key=="house" || s.key=="mycenae-palace") &&
            sim.data.sites.Count(s=>s.key=="house" && s.level==0 && s.people>0)==5 && sim.FeastGranary==null && sim.FeastAvailable("Wheat")==0 && sim.data.run.active.orders.Count==0 && !sim.SendFeastCart();
        page="adventure";
        yield return ClickCampaignButton("Accept Hera’s vow");
        string selectedTool=tool;
        yield return ClickCampaignButton("Hint");
        yield return FindCampaignButton("Hide hint");
        ExpectCampaign(checkButtonCenter.HasValue && page=="adventure" && tool==selectedTool,"Read the wheat hint in the ledger");
        yield return CaptureFeast("wheat-hint");
        yield return ClickCampaignButton("Hide hint");
        yield return FindCampaignButton("Hint");
        ExpectCampaign(checkButtonCenter.HasValue,"Collapse the wheat hint");
        PlantFeastWheat();
        page="adventure";
        yield return ClickCampaignButton("Reserve 5 wheat for the households");
        int treasury=sim.data.coins;
        yield return ClickCampaignButton("Send wheat to the feast");
        ExpectCampaign(sim.FeastCartMoving && sim.data.coins==treasury && sim.data.run.active.feastReserved,"Load the palace cart before payment");
        ExpectCampaign(sim.data.run.active.orders.Last().route.Last()==sim.land.Index(29,20),"Feast cart stops at the arch");
        RememberCampaign("feast-wheat-moving");
        ExpectCampaign(SaveGame() && LoadGame() && sim!=opening && !sim.SendFeastCart(),"Restore the loaded wheat cart");
        AdvanceUntil(()=>sim.FeastOrder.id=="feast-mutton",350,"Wheat payment");
        ExpectCampaign(sim.data.coins==treasury+235 && SaveGame() && LoadGame() && sim.data.coins==treasury+235,"One payment across relaunch");
        RememberCampaign("feast-wheat-paid");
        page="adventure";
        yield return ClickCampaignButton("Hint");
        ExpectCampaign(feastHintOrder==sim.FeastOrder.id,"Read the shepherd hint");
        RaiseFeastSheep();
        DeliverFeastStage("feast-mutton");
        ExpandForFeastBronze();
        page="adventure";
        yield return FindCampaignButton("Hint");
        ExpectCampaign(checkButtonCenter.HasValue,"The next order starts with its own hint collapsed");
        ExpectCampaign(SaveGame() && LoadGame() && sim.Available("store") && sim.Available("bronze") &&
            sim.At(20,21).feastMuttonStocked,"Restore the stocked agora and unlocked bronze industry");
        BuildFeastWorkshops();
        AdvanceUntil(()=>sim.FeastAvailable("Bronze cups")==4,12000,"Make four cups");
        ExpectCampaign(sim.SendFeastCart(),"Send first four cups");
        AdvanceUntil(()=>!sim.FeastCartMoving,350,"Four cups at table");
        ExpectCampaign(sim.data.run.lifecycle=="active" && sim.FeastReceived(sim.FeastOrder)==4,"The fifth household still needs its cup");
        AdvanceUntil(()=>sim.FeastAvailable("Bronze cups")==1,3000,"Make last cup");
        DeliverFeastStage("feast-cups");
        var cups=UnityEngine.Resources.Load<UnityEngine.GameObject>("Buildings/MycenaePalace").GetComponentsInChildren<UnityEngine.MeshFilter>();
        ExpectCampaign(cups.Count(f=>f.sharedMesh.name.StartsWith("FeastCup"))==5,"Five separate cups on the gate table");
        var portal=cups.Single(f=>f.sharedMesh.name=="GateAndTable").sharedMesh.bounds;
        ExpectCampaign(portal.center.x < -3 && Mathf.Abs(portal.center.z-1)<.6f,
            "Gate mesh faces the end of the street: "+portal.center);
        view.center=new Vector2(33,19); view.zoom=6.5f;
        page=""; yield return CaptureFeast("palace-table");
        bool toast=sim.data.run.lifecycle=="result" && sim.data.run.outcomes[0].choices.hera=="honored";
        page="adventure";
        yield return CaptureFeast("toast");
        yield return ClickCampaignButton("Continue to Tiryns");
        report.steps.Add(new TestStep("Five Cups meal and port",basic && toast && sim.Start.episode?.id=="empty-berth",
            "Five huts, a player-built granary and staffed agora, three shacks for sheep and three hovels and 125 residents for bronze, separate paid carts, one cup per guest."));
    }
}
#endif
