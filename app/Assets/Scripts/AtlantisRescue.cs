using System;
using System.Linq;
using UnityEngine;

public partial class CitySimulation {
    public bool SeaBlocked => Saga?.chapter==6 && Saga.order<2;
    public bool Chimera => Saga?.chapter==12 && Saga.order<=2 && !(Saga.heroLength>0 && Saga.heroTime==0);
    public int Shoreline => Saga?.Flood==true ? (Saga.stage==0?12:Saga.stage==1?14:Saga.stage==2?17:44) : 12;
    public int RescueShips => 2 + Saga.ships + (Saga.escort==1?1:0) + (Saga.Port(0)?1:0) +
        (Saga.pledge==3 || Saga.atoned?1:0);
    public int Seats => 10*RescueShips;
    public int FleetCapacity => Seats*3;
    public int HullCost => Saga.Port(2)?1:2;
    public bool BuildHull() {
        if(Saga?.Goal.type!="prepare" || data.goods[4]<HullCost || Saga.ships>=8 || StaffedCount("wharf")==0)return false;
        Withdraw(4,HullCost);
        Saga.ships++;
        return true;
    }
    public int HavenRoom(int i) {
        int[] berths={50,45,35,Saga.escort==2?40:20};
        return berths[i]-Saga.arrivals[i];
    }
    public bool InDistrict(int x,int z) {
        if(Saga==null || Start.title!="Atlantis")return true;
        if(x<19 && Saga.era<1 || x>=54 && Saga.era<2 || z>45 && Saga.era<4)return false;
        if(z<16 && x<26 && Saga.era<3 || z<16 && x>=45 && Saga.era<5)return false;
        return true;
    }
    bool Submerged(int x,int z) {
        var a=Saga;
        if(a==null || !a.Flood || a.stage==0)return false;
        if(a.stage<=2 && z==20 && x==31 && !a.bridgeGuard)return true;
        if(a.stage==3)return true;
        if(a.stage==2 && z<17 && x>=32 && x<=38 && a.quayGuard)return z<14;
        return z<Shoreline;
    }
    void RestoreCoast() {
        if(Saga==null)return;
        if(Start.title=="Straits" && Saga.cleared) {
            for(int z=1;z<=7;z++)for(int x=40;x<=42;x++)land.cells[land.Index(x,z)]=Land.Water;
        }
        if(!Saga.Flood || Saga.stage==0)return;
        for(int z=0;z<land.depth;z++)for(int x=0;x<land.width;x++) {
            if(!Submerged(x,z))continue;
            int tile=land.Index(x,z);
            land.cells[tile]=Land.Water;
            land.height[tile]=-.18f;
        }
    }
    // Pick a quarter first. Only residents on roads leading to the evacuation spine can board.
    public int ReachableResidents => data.sites.Where(CanBoard).Sum(s=>s.people);
    bool CanBoard(Site s) => s.people>0 && s.net>=0 && s.net==At(35,20)?.net;
    public int Passage(int port,int cargo) => Math.Min(ReachableResidents,Math.Min(HavenRoom(port),Seats-(cargo==0?0:10)));
    public bool Launch(int port,int cargo,bool west) {
        var a=Saga;
        if(a==null || !a.Flood || a.failed || a.ended || a.mission!=0 || port<0 || port>=4 || cargo<0 || cargo>2)return false;
        int count=Passage(port,cargo);
        if(count<=0 || cargo==1 && data.goods[0]<3 || cargo==2 && data.goods[10]<1)return false;
        if(cargo==1)Withdraw(0,3);
        if(cargo==2)Withdraw(10,1);
        a.destination=port;
        a.aboard=count;
        a.cargo=cargo;
        a.taskChoice=west?0:1;
        foreach(var s in data.sites.Where(CanBoard).OrderBy(s=>west?s.x:-s.x)) {
            int n=Math.Min(count,s.people);
            s.people-=n;
            s.displaced=Math.Min(s.people,s.displaced);
            count-=n;
            if(count==0)break;
        }
        a.mission=270;
        Refresh();
        return true;
    }
    CitySimulation LandRescue() {
        var a=Saga;
        a.rescued+=a.aboard;
        a.arrivals[a.destination]+=a.aboard;
        if(a.cargo==1)a.grain+=3;
        if(a.cargo==2)a.treasures++;
        a.Log(a.aboard+" reached "+AtlantisRun.Havens[a.destination]+(a.cargo==1?" with grain.":a.cargo==2?" with a sacred bronze.":"."));
        a.aboard=a.cargo=0;
        a.stage++;
        if(ReachableResidents==0)a.stage=3;
        ApplyWave(a);
        if(a.stage<3 && ReachableResidents==0) {
            a.stage=3;
            ApplyWave(a);
        }
        if(a.stage==3 || a.rescued+ReachableResidents<RescueTarget) {
            a.failed=a.rescued<RescueTarget;
            a.ended=!a.failed;
            if(a.ended) {
                a.settled|=1<<a.chapter;
                a.Log("Atlantis sank. "+a.rescued+" people reached safety. "+a.lost+" were lost.");
                a.preparation=a.disaster="";
            }
        }
        return this;
    }
    void ApplyWave(AtlantisRun a) {
        foreach(var s in data.sites.ToArray()) {
            bool gone=false;
            for(int z=s.z;z<s.z+s.H;z++)for(int x=s.x;x<s.x+s.W;x++)gone|=Submerged(x,z);
            if(!gone)continue;
            int ruin=MonumentKey(s.key) || IsSanctuary(s.key)?2:s.key=="wharf" || s.key=="fish"?1:
                s.Road && s.x==31 && s.z==20?0:-1;
            if(ruin>=0)a.ruins.Add(new Vector3(s.Center.x,ruin,s.Center.y));
            a.lost+=s.people;
            RemoveSite(s);
        }
        data.cleared.RemoveAll(i=>Submerged(i%land.width,i/land.width));
        RestoreCoast();
        Refresh();
        if(a.stage==3) {
            data.households.Clear();
            data.companies.Clear();
            data.armyHp=0;
        }
    }
    public string WaveWarning => Saga.stage==0 ?
        (Saga.bridgeGuard?"I    Earthquake   ·   Atlas holds the west crossing. Clear the low shore.":"I    Earthquake   ·   The western crossing will break. Clear west homes first.") :
        Saga.stage==1 ? (Saga.quayGuard?"II    Flood   ·   Hera shields the middle quay. Evacuate the outer docks.":"II    Flood   ·   The harbor roads will be submerged.") :
        "III    Last sailing   ·   All remaining districts will be lost.";
    public int Founders => Mathf.Clamp(Saga.rescued/3,16,45);
    public int Provisions => Math.Min(12,Saga.grain+(Saga.Port(1)?3:0));
    public CitySimulation NewHomeland(string difficulty) {
        if(Saga==null || !Saga.ended || Saga.rescued<RescueTarget)throw new InvalidOperationException("Rescue incomplete");
        var start=AtlantisBook.Current.Start(8);
        var city=new CitySimulation(start.NewCity(difficulty),true,start);
        city.data.settlers=Founders;
        city.data.heirlooms=Saga.treasures;
        city.data.goods[0]+=Provisions;
        city.data.coins+=100*Saga.treasures;
        city.Refresh();
        return city;
    }
}
