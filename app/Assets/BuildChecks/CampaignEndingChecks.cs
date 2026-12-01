#if AEGEAN_BUILD_CHECK
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    void TestArmorDispatchAndEnding(Report report) {
        CampaignCheck(report,"Argolid shipment and governance",()=>{
            ExpectCampaign(sim.Adventure?.id=="broken-route" && sim.data.episode==2 && sim.data.goods[7]>=4,"Missing earned armor");
            var probe=new CitySimulation(JsonUtility.FromJson<CitySave>(JsonUtility.ToJson(sim.data)),false);
            probe.Withdraw(7,probe.data.goods[7]-3);
            string shortStock=JsonUtility.ToJson(probe.data);
            ExpectCampaign(!probe.DispatchArmor() && shortStock==JsonUtility.ToJson(probe.data),"Partial dispatch");
            // Selling the harvest through Kythera creates the independent reserve shortfall.
            while(sim.data.goods[0]>0)ExpectCampaign(sim.OrderTrade("kythera",0,false,30),"Selling remaining grain");
            int heldArmor=sim.data.goods[7];
            ExpectCampaign(sim.Food<4 && sim.DispatchArmor() && !sim.DispatchArmor() && !sim.AdvanceCampaign() &&
                sim.ProgressRecord.armorSent==4,"Shipment spent twice or bypassed reserve");
            report.Measure(CampaignMechanics,"Armor shipment",heldArmor-sim.data.goods[7],"loads");
            ExpectCampaign(SaveGame() && LoadGame() && !sim.DispatchArmor(),"Reloaded shipment");
            RememberCampaign("dispatch");
            for(int i=0;i<14 && sim.Food<4;i++)RunCityMonth();
            ExpectCampaign(sim.AdvanceCampaign() && sim.data.won && sim.ProgressRecord.ending.armor==4,"Victory conditions");
            int reserve=sim.Food;
            string ending=JsonUtility.ToJson(sim.ProgressRecord.ending);
            var plot=sim.Adventure.layout.expansion.First();
            ExpectCampaign(sim.Place(plot.key,plot.x,plot.z,false,out _) && sim.OrderTrade("kythera",0,false,30),"Governance actions");
            RunCityMonth();
            ExpectCampaign(SaveGame() && LoadGame() && sim.At(plot.x,plot.z)!=null && sim.Quote("alashiya",6,true)==0 &&
                sim.Quote("kythera",6,true)==130 && JsonUtility.ToJson(sim.ProgressRecord.ending)==ending && !sim.AdvanceCampaign(),
                "Changed or repeated ending");
            RememberCampaign("argolid-ending");
            var fresh=new CitySimulation(sim.Adventure.NewCity("Normal"),true);
            ExpectCampaign(fresh.ProgressRecord.armorSent==0 && fresh.ProgressRecord.routes.Count==0 && !fresh.data.won,"Fresh adventure");
            return "Ended with four armor delivered and "+reserve+" food at home. Built a house, traded, and reopened the original ending.";
        });
    }
}
#endif
