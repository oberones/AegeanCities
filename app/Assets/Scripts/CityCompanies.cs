using System;
using System.Linq;
using UnityEngine;

public partial class CitySimulation {
    static readonly float[] SpeedRatio={0,.25f,1f/3,.5f,2f/3,.75f,1,1.25f,4f/3,1.5f,5f/3,1.75f,2,2.25f,7f/3,2.5f,8f/3,2.75f,3};
    static float FigureSpeed(FigureRule f)=>1.12f*SpeedRatio[Mathf.Clamp(f.speed,0,SpeedRatio.Length-1)];
    public int Recruitable(bool elite)=>data.sites.Where(s=>s.key==(elite?"elite":"house")&&(!elite||s.level>0)).Sum(s=>s.people*housing[elite?6+s.level:s.level].soldiers)/100;
    public void Muster(){
        if(data.monthsUntilReturn>0){News="Your relief expedition returns in "+data.monthsUntilReturn+" months.";return;}
        var palace=data.sites.FirstOrDefault(s=>s.key=="palace");if(palace==null){News="Build a palace to muster defenders.";return;}
        if(data.companies.Any(c=>c.affiliation!="arcadian" && !c.home) || (CoastalBattle && ProgressRecord.engaged)){News="Your companies are already in the field.";return;}
        data.companies.RemoveAll(c=>c.affiliation!="arcadian");int nextId=0;int elite=Recruitable(true),rabble=Recruitable(false);int horse=Math.Min(elite,Math.Min(data.goods[7],data.goods[11]));int hop=Math.Min(elite-horse,Math.Max(0,data.goods[7]-horse));int remaining=horse+hop+rabble;
        foreach(var type in new[]{("Horseman",horse),("Hoplite",hop),("Rabble",remaining-hop-horse)}){
            for(int n=0;n<type.Item2;n+=8){
                if(Adventure!=null && nextId>=29)break;
                int id=nextId++,count=Math.Min(8,type.Item2-n);var gate=Gate(palace);if(gate.x<0)gate=new Vector2Int(palace.x,palace.z);
                data.companies.Add(new Company{id=id,affiliation=Adventure!=null?"local":null,kind=type.Item1,size=count,hp=count*figures[type.Item1].hp,x=gate.x+(id%3)*.25f,z=gate.y,tx=gate.x+(id%3),tz=gate.y+(id/3)});
            }
        }
        data.armyHp=data.companies.Sum(c=>c.hp);News="Mustered "+remaining+" defenders in "+data.companies.Count+" companies.";
    }
    Vector2 Travel(Vector2 from,Vector2 target,float speed){
        var result=Vector2.MoveTowards(from,target,speed);Land type=land.Get(Mathf.RoundToInt(result.x),Mathf.RoundToInt(result.y));
        if(type!=Land.Water&&type!=Land.Outside&&type!=Land.Cliff)return result;
        foreach(var d in Dirs.OrderBy(d=>(from+new Vector2(d.x,d.y)-target).sqrMagnitude)){
            Vector2 v=from+new Vector2(d.x,d.y);type=land.Get(Mathf.RoundToInt(v.x),Mathf.RoundToInt(v.y));
            if(type!=Land.Water&&type!=Land.Outside&&type!=Land.Cliff)return Vector2.MoveTowards(from,v,speed);
        }return from;
    }
    public void Order(int mask,Vector2Int pos,bool home=false){
        if(Adventure!=null && !home && !WithinMap(pos.x,pos.y)){News="Choose a destination inside the city.";return;}
        foreach(var u in data.companies.Where(u=>u.id<30&&(mask&(1<<u.id))!=0)){
            u.tx=pos.x;u.tz=pos.y;u.home=home;
            if(home){var palace=data.sites.FirstOrDefault(s=>s.key=="palace");if(palace!=null){u.tx=palace.x;u.tz=palace.z;}}
        }
        News=home?"The company is returning to the palace.":"The company is marching to its standard.";
    }
    public Vector2 invaderHeading;public bool invaderMarching,invaderAttacking;
    public void StepCompanies(float dt){
        if(Defeated || (data.companies.Count==0 && data.raiders<=0))return;
        var goal=data.sites.FirstOrDefault(s=>s.key=="palace")??data.sites.FirstOrDefault(s=>s.key=="house");
        if(data.raiders>0&&!data.invaderPlaced&&goal!=null){
            var entry=data.sites.Where(s=>s.Road&&Mathf.Abs(s.x-goal.x)+Mathf.Abs(s.z-goal.z)<40).OrderByDescending(s=>Mathf.Abs(s.x-goal.x)+Mathf.Abs(s.z-goal.z)).FirstOrDefault();
            data.invaderX=entry?.x??goal.x+3;data.invaderZ=entry?.z??goal.z+2;data.invaderPlaced=true;
        }
        var enemies=new Vector2(data.invaderX,data.invaderZ);bool engaged=false;int damage=0;
        foreach(var u in data.companies){
            var rating=figures[u.kind];var current=new Vector2(u.x,u.z);var target=new Vector2(u.tx,u.tz);
            float distance=Vector2.Distance(current,enemies);bool incoming=data.raiders>0&&distance<6&&!u.home;
            bool ranged=rating.missile>0;float range=ranged?rating.range:1.4f;
            u.marching=false;u.engaged=incoming&&distance<=range;
            if(u.engaged){u.heading=enemies-current;engaged=true;int living=Math.Max(1,(u.hp+rating.hp-1)/rating.hp);
                damage+=living*Math.Max(1,(ranged?rating.missile:rating.attack)-(ranged?figures["Non Player Greek Hoplite"].missileArmor:figures["Non Player Greek Hoplite"].armor));}
            else {if(incoming)target=enemies;var p=Travel(current,target,dt*FigureSpeed(rating));u.marching=(p-current).sqrMagnitude>.0000001f;if(u.marching)u.heading=p-current;u.x=p.x;u.z=p.y;}
        }
        if(data.raiders<=0 || (!CoastalBattle && goal==null))return;
        if(CoastalBattle && engaged)ProgressRecord.engaged=true;
        var enemyRating=figures["Non Player Greek Hoplite"];
        var previous=enemies;Vector2 enemyTarget=CoastalBattle?(Vector2)Adventure.layout.target:new Vector2(goal.x,goal.z);if(!engaged){enemies=Travel(enemies,enemyTarget,dt*FigureSpeed(enemyRating));data.invaderX=enemies.x;data.invaderZ=enemies.y;}
        invaderAttacking=engaged||Vector2.Distance(enemies,enemyTarget)<1.8f;
        invaderMarching=!invaderAttacking&&(enemies-previous).sqrMagnitude>.0000001f;
        if(invaderMarching)invaderHeading=enemies-previous;
        if(invaderAttacking){
            var defender=data.companies.FirstOrDefault(u=>u.engaged);
            invaderHeading=defender!=null?new Vector2(defender.x,defender.z)-enemies:enemyTarget-enemies;
        }
        data.combatTime+=dt;if(data.combatTime<1)return;data.combatTime-=1;
        damage+=data.sites.Count(s=>s.key=="tower"&&s.workers>0&&Vector2.Distance(enemies,new Vector2(s.x,s.z))<=7)*12;
        data.enemyHp-=damage;if(data.enemyHp<=0){data.enemyHp=0;data.raiders=0;data.invaderPlaced=false;News="Your defenders drove the invaders from the city.";if(CoastalBattle)FinishRaid("repelled");return;}
        if(engaged){var closest=data.companies.Where(c=>!c.home).OrderBy(c=>Vector2.Distance(enemies,new Vector2(c.x,c.z))).FirstOrDefault();
            if(closest!=null&&Vector2.Distance(enemies,new Vector2(closest.x,closest.z))<=2){closest.hp-=Math.Max(1,enemyRating.attack-figures[closest.kind].armor)*Math.Max(1,data.enemyHp/enemyRating.hp);data.companies.RemoveAll(c=>c.hp<=0);}}
        data.armyHp=data.companies.Sum(c=>c.hp);
        if(CoastalBattle){
            if(Vector2.Distance(enemies,enemyTarget)<1.8f){
                int hit=enemyRating.attack*Math.Max(1,data.enemyHp/enemyRating.hp);
                ProgressRecord.integrity=Math.Max(0,ProgressRecord.integrity-hit);
                if(ProgressRecord.integrity==0){FinishRaid("sacked");return;}
            }
            if(ProgressRecord.engaged && data.companies.Count==0)FinishRaid("defenders-lost");
            return;
        }
        if(Vector2.Distance(enemies,enemyTarget)<1.8f){goal.health-=enemyRating.attack*Math.Max(1,data.enemyHp/enemyRating.hp);if(goal.health<=0){
            RemoveSite(goal);
            if(goal.key=="palace"){data.coins/=2;News="The palace fell. The city paid tribute.";}else News="The raiders sacked the settlement.";
            data.raiders=0;data.invaderPlaced=false;Refresh();}}
    }
}
