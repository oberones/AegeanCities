using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable] public class IslandOrder {
    public string type,label,target;
    public int quantity;
}
[Serializable] public class IslandEpisode {
    public int era;
    public string title,brief;
    public IslandOrder[] goals;
}
[Serializable] public class AtlantisBook {
    public string[] campaigns,districts,maps;
    public IslandEpisode[] episodes;
    static AtlantisBook book;
    public static AtlantisBook Current => book ?? (book=CampaignCatalogue.Read<AtlantisBook>("Campaigns/Atlantis"));
    public StartDefinition Start(int map) {
        string id=maps[map];
        return new StartDefinition {
            id="isle-"+id, title=map==8?"New Atlantis":id, mode=map==8?"refuge":"saga",
            layoutId=id,landscapeId=id,landscapeRevision=1,layout=CampaignCatalogue.Read<CampaignLayout>("Layouts/"+id),
            ruleset=RulesFile.Identifier,difficulties=RulesFile.Difficulties
        };
    }
    public void Validate() {
        CampaignCatalogue.Require(campaigns.Length==6 && districts.Length==6 && episodes.Length==18 &&
            maps.Length==9 && maps.Distinct().Count()==9,"Atlantis catalogue");
        var kinds=new[]{"population","building","cargo","hero","return","sail","ports","dedicate","escort","monuments","olympus","pledge","fishers","prepare","rescue"};
        foreach(var e in episodes) foreach(var g in e.goals)
            CampaignCatalogue.Require(e.era>=0 && e.era<6 && g.quantity>0 && kinds.Contains(g.type) &&
                (g.type!="cargo" || CitySimulation.Goods.Contains(g.target)) &&
                (g.type!="building" || RulesFile.Current.buildings.Any(r=>r.key==g.target)),e.title);
    }
}

// City-local worship lives on CitySave. Only this history travels between islands.
[Serializable] public class AtlantisRun {
    public int chapter,order,settled,ports,firstPatron=-1,escort,pledge,ships,era;
    public int[] standing=new int[14];
    public List<string> history=new List<string>();
    public string home,departure,preparation,disaster;
    public int elapsed,mission,heroTime,heroLength,taskChoice;
    public string hero;
    public bool failed,ended,cleared,atoned,bridgeGuard,quayGuard;
    public int stage,rescued,grain,treasures,aboard,cargo,destination,lost;
    public int[] arrivals=new int[4];
    public List<Vector3> ruins=new List<Vector3>();
    public IslandEpisode Episode => AtlantisBook.Current.episodes[chapter];
    public IslandOrder Goal => Episode.goals[order];
    public bool Landing => chapter==1 || chapter==2 || chapter==9 || chapter==10 || chapter==12 || chapter==15;
    public bool Flood => chapter==17;
    public static readonly string[] Ports={"Sheltered inlet","Terraced fields","Cedar headland","Copper anchorage"};
    public static readonly string[] Havens={"Knossos","Salamis","Thera","Evenestus"};
    public void Log(string text) => history.Add(Episode.title+"  ·  "+text);
    public bool Done(int n) => (settled & (1<<n))!=0;
    public int PortCount => Enumerable.Range(0,4).Count(n=>Port(n));
    public bool Port(int n) => (ports & (1<<n))!=0;
    public void Deed(int god,int value,string text) {
        standing[god]=Mathf.Clamp(standing[god]+value,-2,2);
        Log(CitySimulation.Gods[god]+"  ·  "+text);
    }
}

public partial class CitySimulation {
    public AtlantisRun Saga => Start.mode=="saga"?data.atlantis:null;
    public bool Atlantean => Start.mode=="saga" || Start.mode=="refuge";
    public int IslandDifficulty => Array.IndexOf(RulesFile.Difficulties,data.difficulty);
    public int RescueTarget => 60+IslandDifficulty*10;
    public int IslandLimit => 30*(360-40*IslandDifficulty+(Saga.taskChoice==2?60:0));
    public bool IslandBusy => Saga!=null && Saga.mission>0;
    public string IslandObjective => Saga.ended?"Read the final Chronicle":Saga.failed?"Retry or prepare again":Saga.Goal.label;
    public int StaffedCount(string key) => data.sites.Count(s=>s.key==key && s.net>=0 && (JobsNeeded(s)==0 || s.workers>0));
    public static CitySimulation BeginAtlantis(string difficulty) {
        var start=AtlantisBook.Current.Start(0);
        var state=start.NewCity(difficulty);
        state.atlantis=new AtlantisRun();
        return new CitySimulation(state,true,start);
    }
    public void CheckAtlantis() {
        var a=Saga;
        if(a==null)return;
        CampaignCatalogue.Require(a.chapter>=0 && a.chapter<18 && a.order>=0 && a.order<a.Episode.goals.Length &&
            a.era==a.Episode.era && a.ruins!=null && a.standing?.Length==14 && a.standing.All(v=>v>=-2 && v<=2) &&
            data.devotion?.Length==14 && a.history!=null && a.ports>=0 && a.ports<16 && a.PortCount<=3 &&
            a.arrivals?.Length==4 && a.arrivals.All(n=>n>=0 && n<=50) && a.arrivals.Sum()==a.rescued &&
            a.ships>=0 && a.ships<=8 && a.aboard>=0 && a.aboard<=50 && a.cargo>=0 && a.cargo<=2 &&
            data.devotion.All(n=>n>=0 && n<=2) && a.pledge>=0 && a.pledge<=4 &&
            (!a.Landing || !string.IsNullOrEmpty(a.departure)) &&
            (!a.failed || a.Landing || a.Flood) &&
            (!a.Flood || a.ended || !string.IsNullOrEmpty(a.preparation)) &&
            (a.stage<3 || a.failed || a.ended) &&
            a.stage>=0 && a.stage<=3 && a.destination>=0 && a.destination<4 && a.mission>=-1 &&
            a.heroTime>=0 && a.heroTime<=a.heroLength && (!a.ended || (a.Flood && a.rescued>=RescueTarget && !a.failed)),
            "Atlantis progress");
        int map=MapFor(a.chapter);
        CampaignCatalogue.Require(Start.landscapeId==AtlantisBook.Current.maps[map] &&
            (map==0)==string.IsNullOrEmpty(a.home),"Atlantis homecoming");
    }
    static int MapFor(int episode) {
        switch(episode) {
            case 1:return 1; case 2:return 2; case 6:case 7:return 3; case 9:return 4;
            case 10:return 5; case 12:return 6; case 15:return 7; default:return 0;
        }
    }
    static CitySave Copy(string json) => JsonUtility.FromJson<CitySave>(json);
    string HomeSnapshot() {
        var snapshot=Copy(JsonUtility.ToJson(data));
        snapshot.atlantis=null;
        return JsonUtility.ToJson(snapshot);
    }
    public CitySimulation RetryIsland(bool prepare) {
        var a=Saga;
        if(!a.failed)throw new InvalidOperationException("No failed journey");
        if(a.Flood){
            var restored=Copy(prepare?a.preparation:a.disaster);
            if(!prepare)restored.atlantis.disaster=a.disaster;
            return new CitySimulation(restored,false);
        }
        var before=new CitySimulation(Copy(a.departure),false);
        if(prepare)return before;
        return before.Sail(a.chapter,a.taskChoice==2);
    }
    public int Freight => 2+IslandDifficulty/2;
    public CitySimulation Sail(int chapter,bool reinforced=false) {
        var a=Saga;
        int cargo=Freight+(reinforced?2:0);
        if(a.Goal.type!="sail" || !Destinations.Contains(chapter) || a.Done(chapter) ||
           data.goods[4]<cargo || StaffedCount("trade")==0)return null;
        a.departure=JsonUtility.ToJson(data);
        Withdraw(4,cargo);
        a.taskChoice=reinforced?2:1;
        return EnterIsland(chapter);
    }
    public int[] Destinations => Saga.chapter==0?new[]{1,2}:Saga.chapter==8?new[]{9,10}:Saga.chapter==11?new[]{12}:new[]{15};
    CitySimulation EnterIsland(int next) {
        var a=Saga;
        int from=MapFor(a.chapter),to=MapFor(next);
        var state=data;
        int era=AtlantisBook.Current.episodes[next].era;
        if(from==0 && to!=0 && era!=a.era) {
            OpenDistrict(state,era);
            a.era=era;
        }
        if(to!=from) {
            if(from==0) {
                a.home=HomeSnapshot();
                var start=AtlantisBook.Current.Start(to);
                state=start.NewCity(data.difficulty);
                state.saveName=data.saveName;
                state.atlantis=a;
                for(int i=0;i<14;i++) if(LocalWorship(i)>=3)state.devotion[i]=1;
            } else {
                state=Copy(a.home);
                state.atlantis=a;
                a.home=a.departure="";
                state.coins+=240;
                a.taskChoice=0;
                if(from==1)state.goods[5]+=8;
                if(from==3)state.goods[6]+=6;
                if(from==4)a.ships++;
            }
        }
        a.chapter=next;
        a.order=a.elapsed=a.heroLength=a.heroTime=a.mission=0;
        a.hero="";
        if(a.era!=a.Episode.era) {
            a.era=a.Episode.era;
            OpenDistrict(state,a.era);
        }
        bool founding=from==0 && to!=0;
        var sim=new CitySimulation(state,founding);
        if(founding) {
            state.year=data.year;
            state.month=data.month;
        }
        if(next==17)a.disaster=JsonUtility.ToJson(state);
        return sim;
    }
    void OpenDistrict(CitySave state,int era) {
        state.year=Math.Max(1,state.year-32);
        state.settlers+=8+4*era;
        state.coins+=600;
        Saga.Log(AtlantisBook.Current.districts[era]+" opens. New households seek homes.");
    }
    // Resolve a completed objective on a candidate save. Only install after the write succeeds.
    public CitySimulation AdvanceIsland() {
        var a=Saga;
        if(!IslandReady)return null;
        a.mission=0;
        var g=a.Goal;
        if(g.type=="cargo") {
            a.Log(g.label+".");
            if(a.chapter==6)a.cleared=true;
            if(a.chapter==8 && g.target=="Armor")a.Deed(5,1,"Argos yielded to the fleet.");
        }
        if(g.type=="return") {
            int god=a.chapter==3?13:a.chapter==4?2:a.chapter==6?1:a.chapter==11?(a.hero=="Jason"?12:5):a.chapter==12?3:7;
            a.Deed(god,1,g.label);
            if(a.chapter==4)Deliver(0,8);
            a.hero="";
            a.heroLength=0;
        }
        if(a.chapter==13 && g.type=="cargo" && a.order==2)a.Deed(12,1,"The upland households received their harvest.");
        if(g.type=="prepare") {
            a.preparation=JsonUtility.ToJson(data);
            a.bridgeGuard=a.firstPatron==13 || LocalWorship(13)>=3;
            a.quayGuard=a.standing[12]>=2 || HasTemple(12);
            a.Log("Perseus brought the warning. The rescue fleet is ready.");
        }
        if(g.type=="rescue")return LandRescue();
        if(a.order+1<a.Episode.goals.Length) {
            a.order++;
            return this;
        }
        a.settled|=1<<a.chapter;
        a.Log("Completed in "+Start.title+".");
        int next=a.chapter+1;
        if(a.chapter==1 || a.chapter==2)next=a.Done(1)&&a.Done(2)?3:0;
        if(a.chapter==9 || a.chapter==10)next=a.Done(9)&&a.Done(10)?11:8;
        bool second=next==0 || next==8 && a.Landing;
        var city=EnterIsland(next);
        if(second)a.order=a.Episode.goals.Length-1;
        return city;
    }

    public int IslandProgress {
        get {
            var a=Saga;
            var g=a.Goal;
            switch(g.type) {
                case "population": return Population;
                case "building":return StaffedCount(g.target);
                case "ports":return a.PortCount;
                case "monuments":return Finished("pyramid")+Finished("hippodrome");
                case "olympus":return Finished("olympus");
                case "return":return a.heroLength>0 && a.heroTime==0?1:0;
                case "prepare":return ReachableResidents>=RescueTarget && FleetCapacity>=RescueTarget?1:0;
                default:return 0;
            }
        }
    }
    public bool IslandReady {
        get {
            var a=Saga;
            if(a==null || a.ended || a.failed || a.mission>0)return false;
            if(a.mission==-1)return true;
            return IslandProgress>=a.Goal.quantity;
        }
    }
    public int CostGood => Array.IndexOf(Goods,Saga.Goal.target);
    public int CrewGood => Saga.chapter==11 && Saga.order==0?7:4;
    public int CrewCost {
        get {
            int patron=Saga.chapter==6?1:Saga.chapter==12?3:Saga.chapter==11?(CrewGood==7?5:12):Saga.chapter==16?7:Saga.chapter==4?2:13;
            if(Saga.standing[patron]<0)return 3;
            if(LocalWorship(patron)>=2 || Saga.standing[patron]>0 || (patron==1 && HasTemple(1)))return 1;
            return 2;
        }
    }
    public static readonly int[] PortGoods={4,0,5,6};
    public bool IslandAction(int option=0) {
        var a=Saga;
        if(a==null || a.failed || a.ended || a.mission!=0)return false;
        var g=a.Goal;
        switch(g.type) {
            case "dedicate":
                if((option!=1 && option!=13) || !HasTemple(option))return false;
                a.firstPatron=option;
                a.Deed(option,1,"The first stone was dedicated.");
                break;
            case "escort":
                a.escort=option==0?1:2;
                a.Deed(option==0?1:12,1,option==0?"An escort joined the rescue fleet.":"An escort stayed to guard Evenestus.");
                break;
            case "pledge":
                a.pledge=option==0?1:2;
                a.Log(option==0?"Promised Poseidon an escort.":"Declined the escort vow.");
                if(option==0)a.Deed(1,1,"Poseidon will help Jason cross the straits.");
                break;
            case "fishers":
                if(option==0) {
                    if(data.goods[4]<2)return false;
                    Withdraw(4,2);
                    a.pledge=3;
                    a.Deed(1,1,"The fishing convoy sailed safely.");
                } else {
                    data.goods[6]+=4; RefreshStorage();
                    if(a.pledge==1) {
                        a.pledge=4;
                        a.Deed(12,-1,"The fishing families were left behind.");
                        a.standing[1]=-2;
                        a.Log("Broke the escort vow. Poseidon withholds rescue ships.");
                    } else {
                        a.standing[1]=-1;
                        a.Log("Poseidon mourns the abandoned fishers. Make an offering to reconcile.");
                    }
                }
                break;
            case "hero":
                int supply=CrewGood;
                int cost=CrewCost+(a.chapter==6 && option==1?2:0);
                if(data.goods[supply]<cost)return false;
                Withdraw(supply,cost);
                a.hero=g.target;
                a.heroTime=a.heroLength=450+IslandDifficulty*45;
                if(a.chapter==6 && option==1) {
                    a.heroTime=a.heroLength=240;
                    a.Log("Extra ships drew Scylla away from Jason.");
                }
                break;
            case "ports":
                if(option<0 || option>=4 || a.Port(option) || a.PortCount>=3 || data.goods[PortGoods[option]]<3)return false;
                Withdraw(PortGoods[option],3);
                a.taskChoice=option;
                a.mission=100+IslandDifficulty*20;
                return true;
            case "cargo":
                int count=IslandCost;
                if(data.goods[CostGood]<count || StaffedCount("trade")==0)return false;
                Withdraw(CostGood,count);
                if(data.hermesGift)data.hermesGift=false;
                a.mission=HasTemple(7)?60:120+IslandDifficulty*20;
                return true;
            default:return false;
        }
        a.mission=-1;
        return true;
    }
    public int IslandCost => data.hermesGift?0:Math.Max(1,Saga.Goal.quantity-
        (CostGood==7 && (HasTemple(5)||data.aresAid>0)?1:0));
    public bool IslandComplete => Saga!=null && !Saga.ended && !Saga.failed && (Saga.mission==-1 || IslandReady && Saga.Goal.type=="ports");
    public void StepIsland() {
        var a=Saga;
        if(a.ended || a.failed || a.mission==-1)return;
        a.elapsed++;
        if(a.heroTime>0 && --a.heroTime==0)News=a.hero+" has returned. Open the campaign panel.";
        if(a.mission>0 && --a.mission==0) {
            if(a.Goal.type=="ports") {
                a.ports|=1<<a.taskChoice;
                if(a.taskChoice==3){data.goods[6]+=5;RefreshStorage();}
                a.Log("Founded "+AtlantisRun.Ports[a.taskChoice]+".");
                if(a.PortCount<3)return;
            }
            a.mission=-1;
        }
        if(a.Landing && a.elapsed>=IslandLimit && a.mission!=-1 && !IslandReady) {
            a.failed=true;
            News="The fleet has left. Retry the landing or return home.";
        }
    }
}
