using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable] public class BuildingRule {
    public string key,label,token,difficulty,desc;
    public int w,h,group,cost,appeal,step,change,reach,jobs,fire,damage;
}
[Serializable] public class HouseRule {
    public string difficulty,label;
    public int capacity,low,high,culture,water,food,fleece,oil,wine,armor,horses,education,soldiers,tax;
}
[Serializable] public class FigureRule {public string difficulty,label;public int hp,attack,armor,missileArmor,missile,range,rate,speed;}
[Serializable] public class RulesFile {public FigureRule[] figures; public BuildingRule[] buildings; public HouseRule[] houses; }
[Serializable] public class MapInfo { public int id,colony,episodes,kind; public string adventure; public string[] titles; }
[Serializable] public class MapList { public MapInfo[] maps; }
[Serializable] public class Site {
    public string key; public int x,z,level,people,water,culture,food,fleece,oil,risk,wear,stock,workers,net=-1,vendors,health;
    public int width,depth;public bool rotated,crewOffDuty; public float progress;
    public int philosophy, athletics, theater;
    public int CulturalServices => (philosophy>0?1:0)+(athletics>0?1:0)+(theater>0?1:0);
    public bool awaitingHousehold;
    public int displaced;
    public int refusedGoods;
    public int[] stored;
    [NonSerialized] public BuildingRule rule;
    public int W => width>0?width:rotated ? rule.h : rule.w;
    public int H => depth>0?depth:rotated ? rule.w : rule.h;
    public Vector2 Center => new Vector2(x+(W-1)*.5f,z+(H-1)*.5f);
    public bool Road => key=="road"||key=="avenue"||key=="block"||key=="bridge";
}
[Serializable] public class CitySave {
    public string civilizationId, adventureId;
    public CampaignProgress progress;
    public float monthSeconds, stepSeconds;
    public int version=1,map=-1,coins=3600,month,year=700,speed=100,tax=3,stage,aid,raidTimer,raiders,armyHp,enemyHp;
    public string difficulty="Normal"; public float cx,cz,zoom=13;
    public int[] goods=new int[7];
    public List<Site> sites=new List<Site>(); public List<int> cleared=new List<int>();
    public List<HouseholdJourney> households = new List<HouseholdJourney>();
    public int tutorialStep; public string tutorialReturn;
    public int wageAdjustment;
    public int[] laborPriorities;
    public int[] favorChange;
    public int requestSenderPlusOne;
    public List<Company> loanedCompanies;
    public int monthsUntilReturn;
    public int episode,episodeMonth,annualProfit,priorProfit,quests,slain,lastColony,armyCompany=-1,requestKind=-1,requestQty,monster,monthsSinceMuster;
    public int[] produced=new int[18],lastProduced=new int[18],priceShift=new int[19],reserved=new int[6];
    public List<int> treaties=new List<int>(),subjects=new List<int>(),eventsSeen=new List<int>();
    public List<Company> companies=new List<Company>();public int[] bindings=new int[5];
    public float invaderX,invaderZ,combatTime;public bool invaderPlaced;
    public int[] prayerMonths = new int[12]; public int pendingBlessings;
    public string monsterFigure,questHero;public string motherSave;public bool campaign,freePlay;
    public bool military,won; public int patrols,tradeBalance;
}
public enum Land { Plain, Grass, Meadow, Wood, Rock, Water, Coast, Cliff, Outside }
public class CityLand {
    public int size; public Land[] cells; public float[] height; public bool[] oldRoad;
    public int Index(int x,int z)=>z*size+x;
    public Land Get(int x,int z)=> x<0||z<0||x>=size||z>=size?Land.Outside:cells[Index(x,z)];
    public float Y(int x,int z)=>x<0||z<0||x>=size||z>=size?0:height[Index(x,z)];
    public bool Buildable(int x,int z) { Land t=Get(x,z); return t==Land.Plain||t==Land.Grass||t==Land.Meadow||t==Land.Coast; }
    public static float Hash(int x,int z,int seed=0) {
        unchecked { uint n=(uint)(x*374761393+z*668265263+seed*1442695); n=(n^(n>>13))*1274126177u;return (n^(n>>16))/4294967296f; }
    }
    public CityLand(int map) {
        size=map<0?80:228;
        cells=new Land[size*size];height=new float[cells.Length];oldRoad=new bool[cells.Length];
        if(map>=0) {
            byte[] b=Resources.Load<TextAsset>("Maps/map"+map).bytes;
            for(int i=0;i<cells.Length;i++){
                uint f=BitConverter.ToUInt32(b,i*4);
                cells[i]=(f&0x80000)!=0?Land.Outside:(f&4)!=0?Land.Water:(f&0x200)!=0?Land.Cliff:(f&2)!=0?Land.Rock:(f&1)!=0?Land.Wood:(f&0x10000)!=0?Land.Coast:(f&0x800)!=0?Land.Meadow:(f&128)!=0?Land.Grass:Land.Plain;
                height[i]=b[4*cells.Length+i]*.48f;oldRoad[i]=(f&64)!=0&&cells[i]!=Land.Outside;
            }
            return;
        }
        for(int z=0;z<size;z++)for(int x=0;x<size;x++){
            int i=Index(x,z);float shore=Mathf.Min(25.8f,26+Mathf.Sin(z*.12f)*2.8f+Mathf.Sin(z*.29f)*1.2f+(z-40)*.1f);
            float wild=Mathf.PerlinNoise(x*.1f,z*.1f);
            bool town=x>=26&&x<=55&&z>=29&&z<=54;
            cells[i]=x<shore?Land.Water:x<shore+1.8f?Land.Coast:
              (!town && (z>61||x>62)&&wild>.49f)?Land.Rock:(!town&&wild>.52f&&Hash(x,z)>.38f)?Land.Wood:
              (x>44&&z>32&&z<56)||wild>.65f?Land.Meadow:Land.Grass;
            height[i]=cells[i]==Land.Water?-.16f:(cells[i]==Land.Rock?Mathf.Max(0,wild-.45f)*3.5f:0);
        }
    }
}

[Serializable] public class Company {public int id,hp,size;public string kind, affiliation;public float x,z;public int tx,tz;public bool home; [NonSerialized] public Vector2 heading; [NonSerialized] public bool marching,engaged;}

[Serializable] public class CampaignProgress {
    public string lifecycle = "active", bargain = "undecided", raid = "dormant";
    public List<string> routes = new List<string>();
    public int oilSold, bronzeBought, armorMade, kytheraReceived, armorSent, wheatBought, fishServed;
    public int waiting, settled, integrity;
    public double deadline;
    public bool engaged, reliefDelivered;
    public CampaignResult ending;
}

[Serializable] public class CampaignResult {
    public string adventureId, bargain, defense;
    public int armor, food, housed;
    public bool relief;
}
