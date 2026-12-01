#if AEGEAN_BUILD_CHECK
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    static void ExpectCampaign(bool condition, string failure) {
        if (!condition) throw new System.InvalidOperationException(failure);
    }
    void CampaignCheck(Report report, string name, System.Func<string> run) {
        try { report.steps.Add(new TestStep(name,true,run())); }
        catch (System.Exception e) { report.steps.Add(new TestStep(name,false,e.ToString())); }
    }
    void RunCityMonth() {
        for (int i=0;i<240;i++) sim.Walk(1f/30);
        sim.TickMonth();
    }
    void TestBronzeRouteClosure(Report r) {
        CampaignCheck(r,"bronze route closure",()=>{
            StartCity(CampaignCatalogue.Current.adventures.Single(a=>a.id=="broken-route").NewCity("Normal"),true);
            bool Buy(string id,int expected) {
                int before=sim.data.coins;
                bool paid=sim.Quote(id,6,true)==expected && sim.OrderTrade(id,6,true,expected) && sim.data.coins==before-expected;
                string key=id=="kythera"?"Replacement bronze":sim.data.episode==0?"Opening bronze":"Shortage bronze";
                if(paid && !r.measurements.Any(m=>m.group==CampaignMechanics && m.name==key))r.Measure(CampaignMechanics,key,before-sim.data.coins,"drachmas/load");
                return paid;
            }
            var kythera=sim.Adventure.partners.Single(p=>p.id=="kythera");
            ExpectCampaign(!sim.Visible(kythera) && sim.OpenRoute("alashiya") && sim.OrderTrade("alashiya",3,false,145)
                && Buy("alashiya",110) && Buy("alashiya",110),"Opening route or price");
            for(int n=0;n<16 && sim.data.goods[7]==0;n++)RunCityMonth();
            int oldArmor=sim.data.goods[7], oldMetal=sim.data.goods[6];
            ExpectCampaign(oldArmor==1 && oldMetal==1 && sim.AdvanceCampaign() && sim.data.goods[6]==oldMetal &&
                sim.ProgressRecord.armorMade==0,"Prior armor or remaining bronze lost at transition");
            int coins=sim.data.coins;
            ExpectCampaign(!sim.OrderTrade("alashiya",6,true,110) && sim.data.coins==coins && Buy("alashiya",130),"Stale or higher quote");
            int year=sim.data.year;
            for(int n=0;n<24 && (sim.data.year==year || sim.data.goods[6]!=0);n++)RunCityMonth();
            var stocked=new CitySimulation(JsonUtility.FromJson<CitySave>(JsonUtility.ToJson(sim.data)),false);
            ExpectCampaign(stocked.OrderTrade("alashiya",6,true,130) && stocked.AdvanceCampaign() &&
                stocked.data.goods[6]>=1 && stocked.ProgressRecord.kytheraReceived==0,"Stockpiled bronze across closure");
            for(int n=0;n<12 && stocked.data.goods[7]<4;n++)stocked.TickMonth();
            ExpectCampaign(stocked.DispatchArmor() && stocked.Food>=4 && !stocked.AdvanceCampaign(),"Stockpiled bronze bypassed Kytheran receipt");
            ExpectCampaign(sim.data.year<year && sim.ProgressRecord.bronzeBought==1 && sim.ProgressRecord.armorMade==2 &&
                sim.AdvanceCampaign() && sim.Visible(kythera) && sim.RouteState(kythera)=="Unopened","Shortage credit or closure");
            RememberCampaign("closure");
            var armory=sim.data.sites.Single(s=>s.key=="armor");
            ExpectCampaign(armory.workers>0 && !sim.HasBronze(armory) && sim.Quote("alashiya",6,true)==0,"Workshop stall");
            ExpectCampaign(SaveGame() && LoadGame() && sim.RouteState(kythera)=="Unopened","Closure resume");
            // Give the expedition a force above its strength threshold to exercise the simulation guard.
            var probe=new CitySimulation(JsonUtility.FromJson<CitySave>(JsonUtility.ToJson(sim.data)),false);
            probe.data.companies.Add(new Company{id=0,hp=10000,size=8,kind="Hoplite"});
            probe.data.armyHp=10000;
            string before=JsonUtility.ToJson(probe.data);
            probe.Expedition(1);
            ExpectCampaign(JsonUtility.ToJson(probe.data)==before && !probe.OrderTrade("kythera",6,true,130) &&
                JsonUtility.ToJson(probe.data)==before,"Expedition changed campaign or permitted a closed order");
            ExpectCampaign(!sim.OrderTrade("alashiya",6,true,130) && !sim.OrderTrade("kythera",6,true,130) &&
                sim.ProgressRecord.kytheraReceived==0 && sim.OpenRoute("kythera") && Buy("kythera",130) &&
                sim.OrderTrade("kythera",3,false,145) && sim.OrderTrade("kythera",0,false,30),"Replacement orders");
            int armor=sim.data.goods[7];
            for(int n=0;n<12 && sim.data.goods[7]==armor;n++)RunCityMonth();
            ExpectCampaign(sim.data.goods[7]==armor+1 && sim.ProgressRecord.kytheraReceived==1,"Armory failed to restart");
            var greek=new CitySimulation(new CitySave{map=0,campaign=true},true);
            greek.data.companies.Add(new Company{id=0,hp=10000,kind="Hoplite",size=8});greek.data.armyHp=10000;
            greek.Expedition(1);
            ExpectCampaign(greek.data.subjects.Contains(1),"Greek expedition control");
            return "Paid 110 then 130 dr. Armor and remaining bronze carried over. Kythera reopened at 130 dr and the staffed armory resumed.";
        });
    }
    void TestOpeningTrade(Report r) {
        var a = CampaignCatalogue.Current.adventures.Single(d => d.id=="broken-route");
        StartCity(a.NewCity("Normal"),true);
        var store=sim.data.sites.First(s=>s.key=="store");
        var post=sim.data.sites.First(s=>s.key=="trade");
        var p=a.partners.Single(n=>n.id=="alashiya");
        int money=sim.data.coins, oil=store.stored[3];
        bool opened=sim.OpenRoute(p.id) && sim.OpenRoute(p.id) && sim.ProgressRecord.routes.Count==1;
        int sale=sim.Quote(p.id,3,false), buy=sim.Quote(p.id,6,true);
        bool paid=sim.OrderTrade(p.id,3,false,sale) && sim.data.coins==money+sale && store.stored[3]==oil-1 &&
            sim.OrderTrade(p.id,6,true,buy) && buy==110 && sim.data.coins==money+sale-buy && store.stored[6]==1;
        int stock=sim.data.goods[6]; Inspect(new Vector2Int(store.x,store.z)); Inspect(new Vector2Int(post.x,post.z));
        bool inspected=sim.data.goods[6]==stock && sim.LastTransfer?.shelf==store;
        money=sim.data.coins;
        sim.data.coins=0;
        bool refused=!sim.OrderTrade(p.id,6,true,buy);
        sim.data.coins=money;
        sim.SetStorageOrder(store,6,false); refused &= !sim.OrderTrade(p.id,6,true,buy);
        sim.SetStorageOrder(store,6,true);
        int network=store.net;store.net=-1;refused &= !sim.OrderTrade(p.id,6,true,buy);store.net=network;
        int workers=post.workers;post.workers=0;refused &= !sim.OrderTrade(p.id,6,true,buy);post.workers=workers;
        sim.Deliver(6,CitySimulation.StorageLimit);refused &= !sim.OrderTrade(p.id,6,true,buy);
        sim.Withdraw(6,1);
        bool retry=sim.data.coins==money && sim.ProgressRecord.bronzeBought==1 && sim.OrderTrade(p.id,6,true,buy);
        FinishEpisode();
        var press=sim.data.sites.Single(s=>s.key=="press");
        for(int month=0;month<24 && sim.DeliveryAt(press)==null;month++)sim.TickMonth();
        var produced=sim.DeliveryAt(press);
        bool traced=produced!=null && produced.origin==press && produced.good==3 && produced.shelf==store;
        if(traced){int before=store.stored[3];Inspect(new Vector2Int(press.x,press.z));traced &= store.stored[3]==before;}
        r.steps.Add(new TestStep("campaign opening trade",opened&&paid&&inspected&&refused&&retry&&traced&&sim.Chapter.title=="Fewer Sails",
            $"Route {opened}, settled quotes {sale}/{buy}: {paid}, inspected shelf {inspected}, failed orders {refused}, retry {retry}, traced pressed oil {traced}."));
    }
}
#endif
