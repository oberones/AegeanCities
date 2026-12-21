using System;
using System.Linq;
using UnityEngine;

public partial class CitySimulation {
    public static readonly string[] Powers={
        "Warns of danger. A prayer repels the next invading army.",
        "The Kraken guards the bay. Fisheries yield more. Pray for seafood.",
        "Improves harvests. Pray for wheat.",
        "Protects farms from monsters. Pray to heal the sick.",
        "Amazon reinforcements join the muster. Pray for meat.",
        "Sparti join the muster. Pray for aid on a military expedition.",
        "Families stay longer. Pray to attract new residents.",
        "Faster expeditions and cheaper imports. Pray for a free delivery.",
        "Strengthens soldiers and oil presses. Pray for olives and oil.",
        "Prevents fires. Pray for Talos to drive back invaders.",
        "More wine and greater tolerance for taxes. Pray for wine.",
        "Cerberus protects the town. More tax revenue. Pray for silver.",
        "More families arrive. Shields the quay from Zeus. Pray to stock markets.",
        "Quarries yield more. Pray for monument work in Atlantis or marble elsewhere."
    };
    int temples;
    void CountTemples() {
        temples=0;
        foreach(var s in data.sites)if(s.net>=0 && s.workers>0 && IsSanctuary(s.key))temples|=1<<God(s.key);
    }
    public bool HasTemple(int i) => (temples & (1<<i))!=0;
    public static bool MonumentKey(string k) => k=="pyramid" || k=="hippodrome" || k=="olympus";
    public int Finished(string k) => data.sites.Any(s=>s.key==k && s.progress>=3 && s.workers>0)?1:0;
    public Site MonumentForDelivery(string key) => data.sites.FirstOrDefault(s=>s.key==key && s.workers>0 && s.progress<3);
    public bool DeliverStone(Site site) {
        if(site==null || !MonumentKey(site.key) || !data.sites.Contains(site) || site.workers==0 || site.progress>=3)return false;
        int good=site.key=="hippodrome"?4:5;
        int count=HasTemple(13) || Saga?.firstPatron==13?1:2;
        if(data.goods[good]<count)return false;
        Withdraw(good,count);
        site.progress++;
        changed.Add(site);
        return true;
    }
    public int LocalWorship(int i) => (HasTemple(i)?1:0)+data.devotion[i];
    public string LocalLabel(int i) => LocalWorship(i)>=3?"Devoted":LocalWorship(i)>0?"Pleased":"Indifferent";
    public string Relationship(int i) {
        if(i==1 && Saga.pledge==4 && !Saga.atoned)return "Wrathful";
        return new[]{"Wrathful","Offended","Indifferent","Pleased","Devoted"}[Saga.standing[i]+2];
    }
    public bool Honor(int i,int action) {
        if(Saga==null || Saga.failed || Saga.Flood || i<0 || i>=Gods.Length)return false;
        if(action==2) {
            if(i!=1 || Saga.pledge!=4 || Saga.atoned || data.goods[4]<4 || StaffedCount("trade")==0)return false;
            Withdraw(4,4);
            Saga.atoned=true;
            Saga.standing[1]=1;
            Saga.Log("Poseidon accepted four loads of timber for the lost boats. The new escort sailed.");
            return true;
        }
        if((action!=0 && action!=1) || !HasTemple(i) || data.devotion[i]>=2 && Saga.standing[i]!=-1)return false;
        int good=action==0?0:9;
        if(data.goods[good]<2 || action==1 && data.coins<80)return false;
        Withdraw(good,2);
        if(action==1)data.coins-=80;
        data.devotion[i]=Math.Min(2,data.devotion[i]+action+1);
        if(Saga.standing[i]==-1)Saga.standing[i]=0;
        Saga.Log((action==0?"An offering to ":"A festival for ")+Gods[i]+" at "+Start.title+".");
        return true;
    }
    int TempleYield(string key) {
        switch(key) {
            case "fish":case "urchin":case "ranch":return HasTemple(1)?1:0;
            case "wheat":case "carrot":case "onion":return HasTemple(2)?3:0;
            case "hunt":return HasTemple(4)?1:0;
            case "bronze":return HasTemple(11)?1:0;
            case "press":case "grower":return HasTemple(8)?1:0;
            case "wine":return HasTemple(10)?1:0;
            case "quarry":return HasTemple(13)?2:0;
            default:return 0;
        }
    }
}
