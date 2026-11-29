using System;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    Site inspectedStorage;
    Vector2 storageScroll, giftScroll;
    int diplomaticCity, giftSize;
    static readonly int[] GiftLoads = { 1, 4, 8 };

    void StorageOrders(Site site, float x, float y, float w) {
        if (inspectedStorage != site) { inspectedStorage = site; storageScroll = Vector2.zero; }
        T(new Rect(x, y, w, 24), "Storage orders", 17, Ink, true);
        y += 28;
        if (B(new Rect(x, y, w / 2 - 3, 27), "Accept all")) sim.SetAllStorageOrders(site, true);
        if (B(new Rect(x + w / 2 + 3, y, w / 2 - 3, 27), "Refuse all")) sim.SetAllStorageOrders(site, false);
        y += 33;
        float available = Mathf.Max(48, screenH - 200 - y);
        int rows = site.key == "granary" ? CitySimulation.FoodIds.Length : CitySimulation.Goods.Length - CitySimulation.FoodIds.Length;
        float contentWidth = w - 19;
        storageScroll = GUI.BeginScrollView(new Rect(x, y, w, Mathf.Min(available, rows * 30)), storageScroll,
            new Rect(0, 0, contentWidth, rows * 30));
        int row = 0;
        for (int good = 0; good < CitySimulation.Goods.Length; good++) {
            if (!CitySimulation.Handles(site, good)) continue;
            float top = row++ * 30;
            T(new Rect(0, top, contentWidth * .40f, 26), CitySimulation.Goods[good], 13, Ink);
            T(new Rect(contentWidth * .40f, top, contentWidth * .20f, 26), site.stored[good] + "/" + CitySimulation.StorageLimit, 12, Muted);
            bool accepts = CitySimulation.Accepts(site, good);
            if (B(new Rect(contentWidth * .61f, top, contentWidth * .39f, 25), accepts ? "Accepting" : "Refusing", false, accepts))
                sim.SetStorageOrder(site, good, !accepts);
        }
        GUI.EndScrollView();
    }

    void DiplomacyPanel(float x, float y, float w) {
        var partner = sim.Scenario.neighbors[diplomaticCity];
        T(new Rect(x, y, w * .5f, 28), "Favor   " + sim.Favor(diplomaticCity) + " / 100", 19, Ink, true);
        T(new Rect(x + w * .50f, y, w * .50f, 28), "Treasury   " + sim.data.coins.ToString("N0") + " drachmas", 15, Ink, false, true, TextAnchor.MiddleRight);
        y += 34;
        T(new Rect(x, y, w, 25), "Preferred goods earn more favor. At " + CitySimulation.AidFavor + " favor you can ask for up to 4 loads of an export.", 14, Muted);
        y += 32;
        T(new Rect(x, y, 80, 27), "Gift size", 15, Ink, true);
        for (int i = 0; i < GiftLoads.Length; i++) {
            int loads = GiftLoads[i];
            if (B(new Rect(x + 85 + i * 90, y, 84, 26), loads == 1 ? "1 load" : loads + " loads", false, giftSize == i)) giftSize = i;
        }
        y += 34;
        int amount = GiftLoads[giftSize], drachmas = amount * 50;
        int[] goods = Enumerable.Range(0, CitySimulation.Goods.Length).Where(i => sim.data.goods[i] > 0 ||
            sim.PrefersGift(diplomaticCity, i) || partner.sells.Contains(CitySimulation.Codes[i])).ToArray();
        float rowWidth = w - 21;
        giftScroll = GUI.BeginScrollView(new Rect(x, y, w, 267), giftScroll, new Rect(0, 0, rowWidth, (goods.Length + 1) * 35));
        T(new Rect(0, 0, rowWidth * .46f, 29), "Drachmas", 15, Ink);
        if (B(new Rect(rowWidth * .48f, 1, rowWidth * .25f, 27), "Give " + drachmas + " dr"))
            sim.SendGift(diplomaticCity, CitySimulation.MoneyGift, drachmas);
        for (int i = 0; i < goods.Length; i++) {
            int good = goods[i];
            float top = (i + 1) * 35;
            Line(0, top - 2, rowWidth, Rule);
            T(new Rect(0, top, rowWidth * .29f, 28), CitySimulation.Goods[good] + "   (" + sim.data.goods[good] + ")", 15, Ink);
            if (sim.PrefersGift(diplomaticCity, good)) T(new Rect(rowWidth * .29f, top, rowWidth * .18f, 28), "Preferred", 13, TealInk);
            if (B(new Rect(rowWidth * .48f, top, rowWidth * .25f, 27), "Give " + amount))
                sim.SendGift(diplomaticCity, good, amount);
            if (partner.sells.Contains(CitySimulation.Codes[good]) && B(new Rect(rowWidth * .75f, top, rowWidth * .25f, 27), "Request aid"))
                sim.RequestAid(diplomaticCity, good);
        }
        GUI.EndScrollView();
        y += 276;
        T(new Rect(x, y, w, 38), sim.News, 14, Muted, false, false, TextAnchor.MiddleLeft, true);
        if (B(new Rect(x, y + 43, w * .48f, 29), "Other cities")) page = "world";
    }
}
