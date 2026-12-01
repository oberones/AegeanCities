using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

public partial class CitySimulation {
    public const int MoneyGift = -1;
    public const int AidFavor = 65;
    int homeCity;

    void InitDiplomacy() {
        if (Adventure != null) {
            Array.Resize(ref data.favorChange,Adventure.partners.Length);
            return;
        }
        if (Scenario == null) return;
        if (data.loanedCompanies == null) data.loanedCompanies = new List<Company>();
        Array.Resize(ref data.favorChange, Scenario.neighbors.Length);
        int colony = Scenario.map - Scenario.parent;
        homeCity = Array.FindIndex(Scenario.neighbors, n => n.kind == 0);
        if (colony > 0) {
            for (int i = 0; i < Scenario.neighbors.Length; i++)
                if (Scenario.neighbors[i].kind == 1 && --colony == 0) { homeCity = i; break; }
        }
    }

    public bool IsPartner(int city) => Adventure!=null ? city>=0 && city<Adventure.partners.Length && Visible(Adventure.partners[city]) : Scenario != null && city >= 0 && city < Scenario.neighbors.Length && city != homeCity;
    public int Favor(int city) => Mathf.Clamp((Adventure == null ? Scenario.neighbors[city].favor : 50) + data.favorChange[city], 0, 100);

    void ChangeFavor(int city, int change) {
        data.favorChange[city] = Mathf.Clamp(Favor(city) + change, 0, 100) - (Adventure == null ? Scenario.neighbors[city].favor : 50);
    }

    public bool PrefersGift(int city, int good) => Adventure!=null ? IsPartner(city) && Quote(Adventure.partners[city].id,good,false)>0 : good >= 0 && (Scenario.neighbors[city].buys.Contains(Codes[good])
        || (data.requestQty > 0 && data.requestSenderPlusOne == city + 1 &&
            (data.requestKind == Codes[good] || (data.requestKind == 21 && IsFood(good)))));

    public bool OffersAid(int city,int good) => IsPartner(city) && (Adventure==null
        ? Scenario.neighbors[city].sells.Contains(Codes[good]) : Quote(Adventure.partners[city].id,good,true)>0);

    Site CampaignPost(int city) {
        var p=Adventure.partners[city];
        if(RouteState(p)!="Open"){News=p.name+" · "+RouteState(p);return null;}
        var post=data.sites.FirstOrDefault(s=>s.key=="trade" && s.net>=0 && s.workers>0);
        if(post==null)News="Connect and staff a trading post.";
        return post;
    }

    public bool SendGift(int city, int good, int amount) {
        if (!IsPartner(city) || good < MoneyGift || good >= Goods.Length || amount <= 0) return false;
        bool money = good == MoneyGift;
        Site post=null;
        if(Adventure!=null){
            post=CampaignPost(city);
            if(post==null || (!money && !PrefersGift(city,good)))return false;
        }
        if (amount > (money ? data.coins : AvailableLoads(good,post?.net))) {
            News = money ? "The treasury cannot cover this gift." : "You need more goods for this gift.";
            return false;
        }
        if (money) data.coins -= amount;
        else Withdraw(good, amount,post?.net);
        int gain = money ? Mathf.Clamp(amount / 25, 1, 20) : Math.Min(amount, 10) * (PrefersGift(city, good) ? 2 : 1);
        ChangeFavor(city, gain);
        string gift = money ? amount + " drachmas" : amount + " loads of " + Goods[good].ToLowerInvariant();
        News = NameOf(city) + " received " + gift + ". Favor is now " + Favor(city) + " / 100.";
        return true;
    }

    public bool RequestAid(int city, int good) {
        if (!IsPartner(city) || good < 0 || good >= Goods.Length || !OffersAid(city,good)) return false;
        var post=Adventure!=null ? CampaignPost(city) : null;
        if(Adventure!=null && post==null)return false;
        if (Favor(city) < AidFavor) { News = NameOf(city) + " needs at least " + AidFavor + " favor to send aid."; return false; }
        int received = Deliver(good, 4, post?.net);
        if (received == 0) { News = "Connect and staff storage that accepts " + Goods[good].ToLowerInvariant() + "."; return false; }
        ChangeFavor(city, -received * 2);
        News = NameOf(city) + " sent " + received + " loads of " + Goods[good].ToLowerInvariant() + ".";
        return true;
    }

    public string RequestLabel => data.requestKind == 20 ? "troops" : data.requestKind == 21 ? "food" :
        Good(data.requestKind) >= 0 ? Goods[Good(data.requestKind)] : "drachmas";

    int LivingTroops(Company c) => Math.Min(c.size, Mathf.CeilToInt((float)c.hp / figures[c.kind].hp));

    bool DispatchRelief(int needed) {
        if (data.monthsUntilReturn > 0) { News = "Your relief expedition is still away."; return false; }
        if (data.companies.Sum(LivingTroops) < needed) {
            News = "Muster at least " + needed + " troops at the palace."; return false;
        }
        foreach (var company in data.companies.ToArray()) {
            data.loanedCompanies.Add(company);
            data.companies.Remove(company);
            needed -= LivingTroops(company);
            if (needed <= 0) break;
        }
        data.monthsUntilReturn = 3;
        data.armyHp = data.companies.Sum(c => c.hp);
        return true;
    }

    void ReturnRelief() {
        if (data.monthsUntilReturn == 0 || --data.monthsUntilReturn > 0) return;
        var palace = data.sites.FirstOrDefault(s => s.key == "palace");
        foreach (var company in data.loanedCompanies) {
            company.home = true;
            company.tx = palace?.x ?? Mathf.RoundToInt(company.x);
            company.tz = palace?.z ?? Mathf.RoundToInt(company.z);
        }
        data.companies.AddRange(data.loanedCompanies);
        data.loanedCompanies.Clear();
        data.armyHp = data.companies.Sum(c => c.hp);
        News = "Your relief expedition returned to the city.";
    }

    void CompleteRequest() {
        int city = data.requestSenderPlusOne - 1;
        if (IsPartner(city)) ChangeFavor(city, 8);
        data.requestQty = 0;
        data.requestSenderPlusOne = 0;
    }
}
