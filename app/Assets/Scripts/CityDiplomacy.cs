using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

public partial class CitySimulation {
    public const int MoneyGift = -1;
    public const int AidFavor = 65;
    void InitDiplomacy() {
        Array.Resize(ref data.favorChange, Adventure?.partners.Length ?? 0);
    }

    public bool IsPartner(int city) => Adventure != null && city >= 0 && city < Adventure.partners.Length && Visible(Adventure.partners[city]);
    public int Favor(int city) => Mathf.Clamp(50 + data.favorChange[city], 0, 100);
    void ChangeFavor(int city, int change) {
        data.favorChange[city] = Mathf.Clamp(Favor(city) + change, 0, 100) - 50;
    }
    public bool PrefersGift(int city, int good) => IsPartner(city) && Quote(Adventure.partners[city].id,good,false) > 0;
    public bool OffersAid(int city,int good) => IsPartner(city) && Quote(Adventure.partners[city].id,good,true) > 0;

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
        var post = CampaignPost(city);
        if (post == null || (!money && !PrefersGift(city,good))) return false;
        if (amount > (money ? data.coins : AvailableLoads(good,post.net))) {
            News = money ? "The treasury cannot cover this gift." : "You need more goods for this gift.";
            return false;
        }
        if (money) data.coins -= amount;
        else Withdraw(good, amount,post.net);
        int gain = money ? Mathf.Clamp(amount / 25, 1, 20) : Math.Min(amount, 10) * (PrefersGift(city, good) ? 2 : 1);
        ChangeFavor(city, gain);
        string gift = money ? amount + " drachmas" : amount + " loads of " + Goods[good].ToLowerInvariant();
        News = NameOf(city) + " received " + gift + ". Favor is now " + Favor(city) + " / 100.";
        return true;
    }

    public bool RequestAid(int city, int good) {
        if (!IsPartner(city) || good < 0 || good >= Goods.Length || !OffersAid(city,good)) return false;
        var post = CampaignPost(city);
        if (post == null) return false;
        if (Favor(city) < AidFavor) { News = NameOf(city) + " needs at least " + AidFavor + " favor to send aid."; return false; }
        int received = Deliver(good, 4, post.net);
        if (received == 0) { News = "Connect and staff storage that accepts " + Goods[good].ToLowerInvariant() + "."; return false; }
        ChangeFavor(city, -received * 2);
        News = NameOf(city) + " sent " + received + " loads of " + Goods[good].ToLowerInvariant() + ".";
        return true;
    }

}
