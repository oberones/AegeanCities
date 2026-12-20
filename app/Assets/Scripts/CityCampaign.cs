using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class CitySimulation {
    void StepEpisode() {
        var run = data.run;
        if (run.lifecycle != "active") return;
        var active = run.active;
        active.elapsed++;
        foreach (var e in Start.episode.events) {
            if (e.trigger != "clock" || EventTick(e) > active.elapsed || active.events.Contains(e.id)) continue;
            active.events.Add(e.id);
            if (!string.IsNullOrEmpty(e.corridor)) SetCorridorClosed(e.corridor,e.effect != "open");
            News = e.sign;
            if (e.id=="wind-turn" && string.IsNullOrEmpty(active.choices.departure)) {
                active.failure="The evening wind turned before the relief ship left Tiryns.";
                run.lifecycle="failed"; News=active.failure; return;
            }
        }
        if (Start.episode.id=="place-at-table" && active.elapsed==Start.episode.objectives[0].endTick) ResolveWinter();
        foreach (var goal in Start.episode.objectives) {
            int deadline = goal.id=="escape" ? EpisodeBalance.escapeDeadline : goal.endTick;
            if (deadline > 0 && active.elapsed >= deadline && !active.fulfilled.Contains(goal.id)) {
                run.lifecycle = "failed";
                News = active.failure = goal.loss;
                return;
            }
        }
        if (Start.episode.id=="two-sails" && active.events.Contains("landing") && active.elapsed<=720 &&
            active.watchCrew<EpisodeBalance.watchCrew && --active.integrity<=0) {
            run.lifecycle="failed"; News=active.failure="The landing watch fell before the turning tide."; return;
        }
        if (Start.episode.id=="lion-road" && active.creature=="lured" && active.elapsed>=active.lureUntil) {
            active.creature="at the spring"; SetCorridorClosed("goat-track",true);
            News="The lion has finished feeding. Staff the ridge to bring any remaining travelers through.";
        }
        foreach (var order in active.orders) AdvanceOrder(order);
        ResolveStory();
        foreach (var goal in Start.episode.objectives) {
            if (goal.condition != "receipt" || active.fulfilled.Contains(goal.id) || active.elapsed < goal.startTick) continue;
            if (goal.recipients.All(id => active.receipts.Where(r => r.recipient == id && r.cargo == goal.good &&
                r.tick >= goal.startTick && active.orders.Any(o => o.id == r.orderId && goal.sources.Contains(o.source)))
                .Sum(r => (long)r.quantity) >= goal.quantity)) {
                active.fulfilled.Add(goal.id);
                if (goal.payment>0) {
                    data.coins+=goal.payment;
                    News="Iasos received the "+goal.good.ToLowerInvariant()+" order and paid "+goal.payment+" dr.";
                }
            }
        }
    }

    void ValidateEpisodeState() {
        var run = data.run;
        var e = Start.episode;
        CampaignCatalogue.Require(run != null && !string.IsNullOrEmpty(run.sequenceId) && data.layoutId == e.layoutId &&
            run.episodeId == e.id && run.campaignId == e.campaignId && run.difficulty == data.difficulty &&
            new[] { "active","result","failed","ending" }.Contains(run.lifecycle),"Episode identity");
        var state = run.active;
        CampaignCatalogue.Require(state != null && state.elapsed >= 0 && state.orders != null && state.receipts != null &&
            state.events.Distinct().Count() == state.events.Count && state.events.All(id => e.events.Any(ev => ev.id == id)) &&
            state.closed.Distinct().Count() == state.closed.Count && state.closed.All(id => Start.layout.corridors.Any(c => c.id == id)) &&
            state.fulfilled.Distinct().Count() == state.fulfilled.Count && state.fulfilled.All(id => e.objectives.Any(g => g.id == id)) &&
            state.orders.Select(o => o.id).Distinct().Count() == state.orders.Count &&
            state.receipts.Select(r => r.orderId).Distinct().Count() == state.receipts.Count,"Episode clock, events and orders");
        void Check(bool valid,string detail) => CampaignCatalogue.Require(valid,"Episode save: "+detail);
        Check(state.stocks!=null && state.stocks.All(b=>b!=null && FindPlace(b.place)!=null && !string.IsNullOrEmpty(b.cargo) && b.quantity>=0) &&
            state.stocks.Select(b=>(b.place,b.cargo)).Distinct().Count()==state.stocks.Count,"local stores");
        Check(state.fedCrews!=null && state.fedCrews.Distinct().Count()==state.fedCrews.Count &&
            state.fedCrews.All(id=>(id=="crew-one" || id=="crew-two") && state.receipts.Any(r=>r.orderId==id && r.recipient=="cove")),"crew meal receipts");
        Check(state.assignedWorkers>=0 && state.assignedWorkers<=12 && state.watchCrew>=0 && state.watchCrew<=state.assignedWorkers &&
            state.integrity>=0 && state.integrity<=120,"watch workers and integrity");
        if (e.id=="two-sails") {
            long supplied=state.receipts.Where(r=>r.recipient=="cove" && (r.cargo=="Relief grain" || r.cargo=="Wheat")).Sum(r=>(long)r.quantity);
            Check(supplied==StoryStock("cove","Crew food")+(long)state.fedCrews.Count*EpisodeBalance.crewRation,"cove ration balance");
        }
        Check(state.events.All(id=> {
            var ev=e.events.First(x=>x.id==id);
            return ev.trigger!="clock" || EventTick(ev)<=state.elapsed;
        }),"future clock event");
        Check(state.assignments!=null && state.assignments.All(b=>b!=null && land.Contains(b.x,b.z) &&
            Start.layout.expansion.Any(p=>p.id==b.place && p.key==b.key)) &&
            state.assignments.Select(b=>(b.x,b.z)).Distinct().Count()==state.assignments.Count &&
            state.assignments.Select(b=>b.place).Distinct().Count()==state.assignments.Count,"winter addresses");
        if (IsFeast) {
            bool priorDelivered=true;
            foreach (var goal in e.objectives) {
                int packed=state.orders.Where(o=>o.cargo==goal.good).Sum(o=>o.quantity);
                int received=FeastReceived(goal);
                Check(packed<=goal.quantity && (priorDelivered || packed==0) &&
                    state.fulfilled.Contains(goal.id)==(received==goal.quantity),"feast commission "+goal.id);
                priorDelivered=received==goal.quantity;
            }
            Check(state.orders.All(o=>o.source=="grain" && o.destination=="court" &&
                e.objectives.Any(g=>g.good==o.cargo)) && state.orders.Count(o=>o.phase!="delivered")<=1,"feast carts");
            Check(state.feastHousingTier>=0 && state.feastHousingTier<=2,"feast housing unlocks");
            Check(StoryStock("court","Bronze cups")==FeastReceived(e.objectives.Last()),"cups at the table");
        }
        if (e.id=="empty-berth") {
            var ship=state.orders.FirstOrDefault(o=>o.id=="relief-voyage");
            Check(ship==null ? string.IsNullOrEmpty(state.choices.relief) && string.IsNullOrEmpty(state.choices.departure) :
                ship.source==state.choices.departure && ship.destination=="landing" && ship.mode=="water" &&
                (ship.cargo=="Relief grain" ? state.choices.relief=="grain" : ship.cargo=="Bronze tools" && state.choices.relief=="tools"),"relief commitment");
        }
        if (e.id=="last-cart") {
            var cart=state.orders.FirstOrDefault(o=>o.id=="last-cart");
            Check(cart==null ? string.IsNullOrEmpty(state.choices.cart) :
                cart.cargo==(state.choices.cart=="seed"?"Seed jars":"Millstones") && (state.choices.cart=="seed" || state.choices.cart=="millstones"),"last cart commitment");
        }
        foreach (var o in state.orders) {
            CampaignCatalogue.Require(!string.IsNullOrEmpty(o.id) && !string.IsNullOrEmpty(o.actor) && o.quantity > 0 &&
                FindPlace(o.source) != null && FindPlace(o.destination) != null && (o.mode == "road" || o.mode == "water") &&
                new[]{"traveling","blocked","staged","delivered"}.Contains(o.phase) && o.route != null &&
                o.index >= 0 && o.index < o.route.Count && o.ticksPerCell > 0 && o.travelTicks >= 0 &&
                o.travelTicks < o.ticksPerCell && o.route.All(i => i >= 0 && i < grid.Length), "Episode traveler");
            for (int i=1;i<o.route.Count;i++) {
                int a=o.route[i-1], b=o.route[i];
                CampaignCatalogue.Require(Math.Abs(a%land.width-b%land.width)+Math.Abs(a/land.width-b/land.width)==1,"Traveler route");
            }
            var receipt = state.receipts.FirstOrDefault(r => r.orderId == o.id);
            CampaignCatalogue.Require((receipt != null) == (o.phase == "delivered") && (receipt == null ||
                receipt.recipient == o.destination && receipt.quantity == o.quantity && receipt.cargo == o.cargo &&
                receipt.tick >= 0 && receipt.tick <= state.elapsed),"Episode delivery receipt");
        }
        CampaignCatalogue.Require(state.receipts.All(r => state.orders.Any(o => o.id == r.orderId)),"Unknown receipt order");
    }

    public EpisodeDifficulty EpisodeBalance => CampaignCatalogue.Current.sequence.balance.First(b => b.id==data.difficulty);
    EpisodeState Active => data.run.active;
    public int StoryStock(string place,string cargo) => Active.stocks.FirstOrDefault(b=>b.place==place && b.cargo==cargo)?.quantity ?? 0;
    void AddStock(string place,string cargo,int delta) {
        var batch=Active.stocks.FirstOrDefault(b=>b.place==place && b.cargo==cargo);
        if (batch==null) { batch=new EpisodeBatch { place=place,cargo=cargo }; Active.stocks.Add(batch); }
        CampaignCatalogue.Require((long)batch.quantity+delta>=0 && (long)batch.quantity+delta<=int.MaxValue,"Local stock "+place);
        batch.quantity+=delta;
    }
    bool Explain(string reason) { News=reason; return false; }
    bool DoneOrder(string id) => Active.receipts.Any(r=>r.orderId==id);
    void CreditObjective(string id) { if (!Active.fulfilled.Contains(id)) Active.fulfilled.Add(id); }
    public int EventTick(EpisodeEvent e) {
        if (e.id=="sight") return Math.Max(1,300-EpisodeBalance.warningTicks*(Active.beacon?2:1));
        return e.tick;
    }

    void FoundStory() {
        switch (Start.episode.id) {
            case "five-cups": Active.vow="offered"; Active.feastHousingStarted=true; break;
            case "empty-berth":
                AddStock("grain","Relief grain",EpisodeBalance.foodReserve);
                AddStock("tools","Bronze tools",1);
                AddStock("customs","Offering oil",2);
                AddStock("customs","Palace jars",2);
                DispatchEpisodeOrder("palace-jars","customs porter","customs","gate","Palace jars",2);
                Active.vow="offered"; Active.creature="wake";
                break;
            case "two-sails":
                Active.beacon=data.run.entry.relief=="tools";
                if (!Active.beacon) AddStock("granary","Relief grain",EpisodeBalance.foodReserve);
                Active.integrity=120; break;
            case "last-cart":
                AddStock("yard","Seed jars",1); AddStock("yard","Millstones",1);
                Active.lamps=data.run.entry.hera=="honored";
                SetCorridorClosed("burning-yard",true);
                SetCorridorClosed("service-lane",!Active.lamps); break;
            case "lion-road":
                AddStock("flock",CartGood,1); AddStock("flock","Goats",3);
                SetCorridorClosed("goat-track",true); SetCorridorClosed("dry-ridge",true);
                Active.creature="scattered flock"; break;
            case "place-at-table":
                AddStock(ArrivalGate,"Winter grain",8);
                AddStock(ArrivalGate,"Arrival ration",1);
                AddStock(ArrivalGate,CartGood,1);
                SetCorridorClosed("upper-road",true);
                break;
        }
    }
    string CartGood => data.run.entry.cart=="seed" ? "Seed jars" : "Millstones";
    string ArrivalGate => data.run.entry.departure=="beach" ? "beach" : "quay";

    public bool StoryAction(string action,string target="") {
        if (Start.episode==null || data.run.lifecycle!="active") return false;
        switch (Start.episode.id) {
            case "empty-berth": return HarborAction(action,target);
            case "two-sails": return CoastAction(action,target);
            case "last-cart": return EscapeAction(action,target);
            case "lion-road": return PassAction(action,target);
            case "place-at-table": return WinterAction(action,target);
            default: return false;
        }
    }

    void ResolveStory() {
        switch (Start.episode.id) {
            case "empty-berth":
                if (DoneOrder("relief-voyage")) CreditObjective("relief-arrival");
                break;
            case "two-sails":
                foreach (var crew in new[]{"crew-one","crew-two"}) {
                    int ration=EpisodeBalance.crewRation;
                    if (DoneOrder(crew) && !Active.fedCrews.Contains(crew) && StoryStock("cove","Crew food")>=ration) {
                        AddStock("cove","Crew food",-ration);
                        Active.fedCrews.Add(crew);
                    }
                }
                if (Active.fedCrews.Count==2) CreditObjective("rescue");
                if (Active.events.Contains("tide") && Active.integrity>0) CreditObjective("hold");
                break;
            case "last-cart":
                if (DoneOrder("millers") && DoneOrder("keepers") && DoneOrder("last-cart")) CreditObjective("escape");
                break;
            case "lion-road":
                if (new[]{"keepers","millers","inheritance","meal"}.All(DoneOrder)) CreditObjective("camp");
                break;
            case "place-at-table": ResolveWinter(); break;
        }
    }

    bool HarborAction(string action,string target) {
        if (action=="pledge" || action=="oil" || action=="sell-oil") return HarborVow(action);
        if (target!="quay" && target!="beach") return false;
        if (target=="quay" && Active.vow!="safe" && Active.vow!="restored") return Explain("The pilot needs a safe inner channel or the outer beach.");
        if (action=="sail") {
            var haul=Active.receipts.FirstOrDefault(r=>r.orderId=="quay-haul" && r.recipient==target);
            if (haul==null) return Explain("Bring the selected load to this departure first.");
            if (data.coins<EpisodeBalance.shipmentCost) return Explain("The pilot needs "+EpisodeBalance.shipmentCost+" drachmas for the crossing.");
            if (!DispatchEpisodeOrder("relief-voyage","relief ship",target,"landing",haul.cargo,haul.quantity,"water")) return false;
            data.coins-=EpisodeBalance.shipmentCost;
            Active.choices.relief=haul.cargo=="Relief grain"?"grain":"tools";
            Active.choices.departure=target;
            return true;
        }
        if (action!="haul-grain" && action!="haul-tools") return false;
        bool grain=action=="haul-grain";
        return DispatchEpisodeOrder("quay-haul","quay carter",grain?"grain":"tools",target,
            grain?"Relief grain":"Bronze tools",grain?EpisodeBalance.foodReserve:1);
    }

    bool CoastAction(string action,string target) {
        switch (action) {
            case "repair":
                if (Active.beacon || data.coins<45 || PlaceSite(FindPlace("beacon"))?.workers<=0) return Explain("Staff the beacon and spend 45 drachmas on repairs.");
                data.coins-=45; Active.beacon=true; return true;
            case "watch":
                if (Active.watchCrew>0 || !Active.beacon || AvailableLoads(0,null)<1 || !AssignStoryWorkers(EpisodeBalance.watchCrew)) return Explain("Repair the beacon and assign its watch crew.");
                Withdraw(0,1); Active.watchCrew=EpisodeBalance.watchCrew; return true;
            case "rescue":
                return (target=="crew-one" || target=="crew-two") && DispatchEpisodeOrder(target,target,target,"cove","",1,"water");
            case "one-ration":
            case "cove-food":
                int needed=(action=="one-ration"?1:2)*EpisodeBalance.crewRation;
                string cargo=StoryStock("granary","Relief grain")>=needed ? "Relief grain" : "Wheat";
                return DispatchEpisodeOrder("cove-provisions-"+Active.orders.Count,"cove porter","granary","cove",cargo,needed);
            default: return false;
        }
    }

    bool EscapeAction(string action,string target) {
        if (action=="scout") {
            if (Active.lamps || Active.scouted || data.coins<20) return false;
            data.coins-=20; Active.scouted=true; return SetCorridorClosed("service-lane",false);
        }
        if (target!="staging" && target!="exit") return false;
        bool first=!Active.orders.Any(o=>o.id=="millers" || o.id=="keepers");
        if (action=="keepers" && first && !Active.scouted) {
            Active.lamps=true; SetCorridorClosed("service-lane",false);
        }
        if (action=="millers" || action=="keepers") {
            if (Active.orders.Any(o=>o.id==action)) return RedirectEpisodeOrder(action,target);
            // A miller can start for the staging yard while the carter scouts.
            return DispatchEpisodeOrder(action,action,action,target,"",1);
        }
        if (action!="cart-seed" && action!="cart-millstones") return false;
        if (Active.orders.Any(o=>o.id=="last-cart")) return RedirectEpisodeOrder("last-cart",target);
        bool seed=action=="cart-seed";
        if (!DispatchEpisodeOrder("last-cart","last carter","yard",target,seed?"Seed jars":"Millstones",1)) return false;
        Active.choices.cart=seed?"seed":"millstones"; return true;
    }

    bool PassAction(string action,string target) {
        if (action=="ridge") {
            if (Active.ridge || Active.creature=="lured" || !AssignStoryWorkers(2)) return Explain("Assign two workers to the ridge relay.");
            if (Withdraw(0,1)<1) { ReleaseStoryWorkers(2); return Explain("The water stop crew needs one load of wheat."); }
            Active.ridge=true; return SetCorridorClosed("dry-ridge",false);
        }
        if (action=="lure") {
            if (Active.ridge || StoryStock("flock","Goats")<2) return false;
            AddStock("flock","Goats",-2); Active.creature="lured"; Active.lureUntil=Active.elapsed+900; return SetCorridorClosed("goat-track",false);
        }
        if (target!="camp" || !Active.ridge && Active.creature!="lured") return false;
        if (action=="meal") return DispatchEpisodeOrder(action,"provision carter","provisions",target,"Wheat",2);
        if (action=="inheritance") return DispatchEpisodeOrder(action,"inheritance carter","flock",target,CartGood,1);
        return (action=="millers" || action=="keepers") && DispatchEpisodeOrder(action,action,action,target,"",1);
    }

    public string DescribePlace(CampaignPlace place) {
        var active=Active;
        var approaches=Start.layout.corridors.Where(c=>c.cells.Any(p=>p.x==place.gate.x && p.y==place.gate.y));
        string closed=string.Join(", ",approaches.Where(c=>active.closed.Contains(c.id)).Select(c=>c.id));
        if (closed.Length>0) return "Closed route · "+closed+". "+Start.episode.objectives[0].remedy;
        if (IsFeast && place.id=="grain") return FeastAvailable("Wheat")+" wheat · "+FeastAvailable("Mutton")+" mutton · "+
            FeastAvailable("Bronze cups")+" bronze cups ready for collection.";
        if (IsFeast && place.id=="court") return StoryStock("court","Bronze cups")+"/5 bronze cups at the table. "+(FeastOrder?.label ?? "All five guests can drink.");
        if (place.id=="cove")
            return active.receipts.Count(r=>r.recipient=="cove" && r.cargo=="")+"/2 crews ashore · "+active.fedCrews.Count+
                "/2 fed. "+StoryStock("cove","Crew food")+" loads at the cove. Each crew needs "+EpisodeBalance.crewRation+".";
        if (Start.episode.id=="place-at-table") {
            var batches=active.stocks.Where(b=>b.place==place.id && b.quantity>0).Select(b=>b.quantity+" "+b.cargo).ToArray();
            if (batches.Length>0) return string.Join(", ",batches)+". "+(PlaceSite(place) is Site store ? store.workers+" workers assigned." : "Ready to dispatch.");
        }
        var goal=Start.episode.objectives.FirstOrDefault(g=>g.recipients.Contains(place.id));
        var delivery=active.orders.LastOrDefault(o=>o.destination==place.id);
        if (goal!=null && goal.condition=="receipt") {
            int credited=active.receipts.Where(r=>r.recipient==place.id && r.cargo==goal.good).Sum(r=>r.quantity);
            return credited+"/"+goal.quantity+" "+goal.unit+". "+(delivery?.phase=="blocked" ? goal.remedy : delivery?.kitchen ?? goal.remedy);
        }
        if (delivery!=null) return delivery.actor+" · "+delivery.quantity+" "+delivery.cargo+" · "+delivery.phase+".";
        if (place.id=="quay" && Start.episode.id=="empty-berth")
            return Active.vow=="safe" || Active.vow=="restored" ? "Safe passage to Doro’s coast." : "The kētos circles the channel. Offer oil or take the beach road.";
        if (place.id=="watch") return "Watch strength "+active.integrity+"/120. "+Math.Max(0,720-active.elapsed)+" steps to the tide.";
        if (place.plot!="" && Start.layout.expansion.Any(p=>p.id==place.plot)) {
            var plot=Start.layout.expansion.First(p=>p.id==place.plot);
            return PlaceSite(place)==null?"Build "+rules[plot.key].label+" here at "+plot.x+", "+plot.z+".":"Connected "+rules[plot.key].label+".";
        }
        return goal?.remedy ?? "Road entrance at "+place.gate.x+", "+place.gate.y+".";
    }

    public string NamedSite(Site site) => Start.episode?.layout.places.FirstOrDefault(p => PlaceSite(p) == site)?.name;

    public bool IsFeast => Start.episode?.id=="five-cups";
    public EpisodeObjective FeastOrder => IsFeast ? Start.episode.objectives.FirstOrDefault(g=>!Active.fulfilled.Contains(g.id)) : null;
    public int FeastReceived(EpisodeObjective goal) => Active.receipts.Where(r=>r.recipient=="court" && r.cargo==goal.good).Sum(r=>r.quantity);
    public Site FeastGranary => stores.FirstOrDefault(s=>s.key=="granary");

    // Retain stock and earned industries when reopening the previous Five Cups opening.
    void RestoreFeastHousing() {
        if (Active.feastHousingStarted) return;
        var shelf=FeastGranary;
        if (shelf!=null) {
            shelf.feastMutton=StoryStock("grain","Mutton");
            shelf.feastCups=StoryStock("grain","Bronze cups");
            Active.stocks.RemoveAll(b=>b.place=="grain" && (b.cargo=="Mutton" || b.cargo=="Bronze cups"));
        }
        int built=data.sites.Max(s=>FeastBuildingTier(s.key));
        int paid=Active.fulfilled.Contains("feast-mutton")?2:Active.fulfilled.Contains("feast-wheat")?1:0;
        Active.feastHousingTier=Math.Max(built,paid);
        Active.feastHousingStarted=true;
    }

    static int FeastBuildingTier(string key) {
        switch (key) {
            case "pasture": case "sheep": return 1;
            case "store": case "bronze": case "sculpture": return 2;
            default: return 0;
        }
    }

    public const int FeastBronzePopulation=125;
    public bool HasPalaceCompound => IsFeast && Start.layoutId=="PalaceVillage";

    public int FeastHouseholds(int level) {
        return Start.layout.sites.Count(p=>p.key=="house" && At(p.x,p.z) is Site home &&
            home.key=="house" && home.people>0 && home.level>=level);
    }

    void UpdateFeastHousing() {
        int next=Active.feastHousingTier+1;
        if (next>2 || (next==2 && HasPalaceCompound && Population<FeastBronzePopulation) || FeastHouseholds(next)<3) return;
        Active.feastHousingTier=next;
        News=next==1 ? "Three households live in shacks. Sheep pasture and the shepherd’s shed are available."
            : "The town can now support a foundry, a bronze storehouse and a cup workshop.";
    }

    bool FeastHomeCanGrow(Site home) {
        if (home.people==0 || home.food==0 || home.water==0 || home.feastFoodMarket<=0) return false;
        int tile=home.feastFoodMarket-1;
        var market=grid[tile];
        if (market?.key!="market" || !(market.workers>0 && market.net==home.net && (market.vendors&1)!=0)) return false;
        return home.level==0 || market.feastMuttonStocked;
    }

    void StockFeastAgora(Site market) {
        if (market.feastMuttonStocked || (market.vendors&1)==0 || market.workers==0 || market.net<0) return;
        var granary=FeastShelf(market.net,"Mutton");
        if (granary==null || granary.feastMutton==0) return;
        granary.feastMutton--;
        market.feastMuttonStocked=true;
        News="Mutton has reached the agora. The shacks it supplies can now become hovels.";
    }

    static int FeastStock(Site shelf,string cargo) {
        return cargo=="Wheat" ? shelf.stored[0] : cargo=="Mutton" ? shelf.feastMutton : shelf.feastCups;
    }

    // A cart loads at one staffed granary on the recipient's road network.
    Site FeastShelf(int network,string cargo) {
        Site best=null;
        foreach (var shelf in stores) {
            if (shelf.key!="granary" || shelf.net!=network || !CanDeliverTo(shelf,network)) continue;
            if (best==null || FeastStock(shelf,cargo)>FeastStock(best,cargo)) best=shelf;
        }
        return best;
    }

    Site PalaceShelf(string cargo) => FeastShelf(PlaceSite(FindPlace("court"))?.net ?? -1,cargo);
    public int FeastAvailable(string cargo) {
        var shelf=PalaceShelf(cargo);
        return shelf==null ? 0 : FeastStock(shelf,cargo);
    }
    public bool FeastCartMoving => Active.orders.Any(o=>o.actor=="feast carter" && o.phase!="delivered");

    bool FeastBatchReady(string cargo,Site shelf) {
        var commission=Start.episode.objectives.First(g=>g.good==cargo);
        int packed=Active.orders.Where(o=>o.cargo==cargo).Sum(o=>o.quantity);
        int remaining=commission.quantity-packed;
        // A fed palace can still leave an agora waiting for its first mutton.
        if (cargo=="Mutton") remaining=Math.Max(1,remaining);
        return FeastStock(shelf,cargo)>=remaining;
    }

    public bool ReserveFeastWheat() {
        if (!IsFeast || data.run.lifecycle!="active" || Active.vow!="promised" || Active.feastReserved) return false;
        var shelf=PalaceShelf("Wheat");
        if (shelf==null || !LoadEpisodeCargo(FindPlace("grain"),"Wheat",5,shelf)) return Explain("Bring five wheat loads to the staffed feast granary first.");
        Active.feastReserved=true;
        News="One wheat load is set aside for each invited household.";
        return true;
    }

    public bool SendFeastCart() {
        var goal=FeastOrder;
        if (goal==null || data.run.lifecycle!="active" || FeastCartMoving) return false;
        var shelf=PalaceShelf(goal.good);
        if (shelf==null || shelf.net<0 || shelf.workers==0) return Explain("Staff the feast granary and connect it to the Lion Gate.");
        int quantity=Math.Min(FeastStock(shelf,goal.good),goal.quantity-FeastReceived(goal));
        if (quantity<=0) return Explain("The granary has no "+goal.good.ToLowerInvariant()+" ready to send.");
        if (!DispatchLoadedOrder(goal.id+"-"+Active.orders.Count,"feast carter","grain","court",goal.good,quantity,"road",shelf)) return false;
        if (goal.good=="Wheat") ResolveFeastDeparture();
        News=quantity+" "+goal.good.ToLowerInvariant()+" on the road to the feast.";
        return true;
    }

    public string FeastWorkStatus(Site site) {
        bool sheep=site.key=="sheep";
        string cargo=sheep?"Mutton":"Bronze cups";
        var shelf=FeastShelf(site.net,cargo);
        if (shelf==null) return "Needs staffed granary";
        if (site.workers==0) return "Needs workers";
        if (FeastBatchReady(cargo,shelf)) return "Feast order produced";
        if (sheep && !Nearby(site,"pasture",8)) return "Needs pasture";
        if (!sheep && !HasBronze(site)) return "Needs stored bronze";
        int months=(int)Math.Ceiling(((sheep?3:4)-site.progress)*JobsNeeded(site)/site.workers);
        return months+" city months";
    }

    // These two workshops pack their feast orders at the connected granary.
    void WorkFeastOrder(Site site,float labor) {
        bool sheep=site.key=="sheep";
        string cargo=sheep?"Mutton":"Bronze cups";
        var shelf=FeastShelf(site.net,cargo);
        if (shelf==null || FeastBatchReady(cargo,shelf)) return;
        if (sheep ? !Nearby(site,"pasture",8) : !HasBronze(site)) return;
        site.progress+=labor;
        int months=sheep?3:4;
        if (site.progress<months) return;
        if (!sheep && Withdraw(6,1,site.net)!=1) return;
        site.progress-=months;
        if (sheep) shelf.feastMutton++;
        else shelf.feastCups++;
        News=site.rule.label+" delivered "+(sheep?"mutton":"a bronze cup")+" to the feast granary.";
    }

    public readonly CampaignAdventure Adventure;
    public CampaignProgress ProgressRecord => data.progress;
    public CampaignChapter Chapter => Adventure?.episodes[data.episode];
    public bool Defeated => Adventure != null && ProgressRecord.lifecycle == "defeated";
    public static readonly string[] CampaignGoalKinds = {
        "route", "oil", "bronze", "armor", "receipt", "shipment", "food", "population", "fish", "wheat", "settled", "defense"
    };
    public int GoalAmount(CampaignGoal goal) {
        var p = ProgressRecord;
        switch (goal.kind) {
            case "route": return p.routes.Contains(goal.partner) ? 1 : 0;
            case "oil": return p.oilSold;
            case "bronze": return p.bronzeBought;
            case "armor": return p.armorMade;
            case "receipt": return p.kytheraReceived;
            case "shipment": return p.armorSent;
            case "food": return Food;
            case "population": return Population;
            case "fish": return p.fishServed;
            case "wheat": return p.wheatBought;
            case "settled": return Adventure.arrivals - p.waiting;
            case "defense": return p.raid == "repelled" ? 1 : 0;
            default: throw new ArgumentException(goal.kind);
        }
    }
    CampaignGoal Outstanding => Chapter.goals.FirstOrDefault(g => GoalAmount(g) < g.target);
    public bool CampaignReady => ProgressRecord.lifecycle == "active" && Outstanding == null;
    public bool BargainDue => Adventure?.id == "coastal-watch" && data.episode == 1;
    public double CityMonths => -(double)data.year * 12 + data.month + data.monthSeconds / 8.0;

    internal int MoveResidents(Site house, int capacity, int rate) {
        if (BargainDue) {
            int lost = Math.Min(house.displaced, Math.Max(0, house.people - capacity));
            house.displaced -= lost;
            house.people -= lost;
            ProgressRecord.waiting += lost;
            AssignDisplacedPassengers();
        }
        if (house.key == "house") {
            TrimReservations(house, Math.Max(0, capacity - house.people));
            if (capacity > house.people) return DispatchHousehold(house, capacity, rate);
        }
        int previous = house.people;
        if (BargainDue && house.key == "elite") {
            int admitted = Math.Min(UnreservedDisplaced, Math.Max(0, capacity - house.people));
            house.people += admitted;
            house.displaced += admitted;
            ProgressRecord.waiting -= admitted;
        }
        house.people = (int)Mathf.MoveTowards(house.people, capacity, rate);
        return Math.Max(0, house.people - previous);
    }

    public bool CoastalBattle => Adventure?.id == "coastal-watch" && ProgressRecord.raid == "fighting";

    public void CheckRaidDeadline() {
        if (Adventure?.id != "coastal-watch" || ProgressRecord.raid != "preparing" || CityMonths < ProgressRecord.deadline) return;
        var layout = Adventure.layout;
        ProgressRecord.raid = "fighting";
        data.raiders = Adventure.raiders;
        data.enemyHp = data.raiders * figures["Raider"].hp;
        data.combatTime = 0;
        data.invaderPlaced = true;
        data.invaderX = layout.landing.x;
        data.invaderZ = layout.landing.y;
        if (ProgressRecord.bargain == "sent" && !ProgressRecord.reliefDelivered) {
            data.companies.Add(new Company { id=29, affiliation="arcadian", kind="Hoplite", size=Adventure.reliefSize,
                hp=Adventure.reliefSize*figures["Hoplite"].hp, x=layout.inland.x, z=layout.inland.y,
                tx=layout.target.x, tz=layout.target.y });
            ProgressRecord.reliefDelivered = true;
            data.armyHp = data.companies.Sum(c => c.hp);
        }
        News = "The Sea Peoples have landed. Defend the harbor.";
    }

    void FinishRaid(string result) {
        ProgressRecord.raid = result;
        if (result == "repelled") {
            News = "The Sea Peoples have withdrawn. Restore food and housing at the harbor.";
        } else {
            ProgressRecord.lifecycle = "defeated";
            News = result == "sacked" ? "The Sea Peoples sacked the harbor." : "The last defending company fell.";
        }
    }

    void FoundStart() {
        var layout = Start.layout;
        data.progress = Adventure == null ? null : new CampaignProgress {
            lifecycle = "active", bargain = "undecided", raid = "dormant"
        };
        data.year = layout.year;
        data.month = layout.month;
        data.coins = IsFeast ? (layout.funds*balance.constructionPercent+50)/100 : layout.funds;
        data.cx = layout.cameraX;
        data.cz = layout.cameraZ;
        var omitted = new HashSet<Vector2Int>();
        if (Start.episode != null) {
            foreach (var corridor in layout.corridors.Where(c => !string.IsNullOrEmpty(c.variant) && c.variant != data.run.entry.departure)) {
                data.run.active.closed.Add(corridor.id);
                omitted.UnionWith(corridor.cells.Select(p => (Vector2Int)p));
            }
        }
        foreach (var road in layout.roads) {
            CampaignCatalogue.Require(Math.Abs(road.dx) + Math.Abs(road.dz) == 1 && road.length > 0, "Road direction");
            for (int i = 0; i < road.length; i++) {
                var tile = new Vector2Int(road.x+i*road.dx,road.z+i*road.dz);
                if (!omitted.Contains(tile)) PlaceFoundingSite("road",tile.x,tile.y);
            }
        }
        foreach (var plot in layout.sites) {
            var site = PlaceFoundingSite(plot.key, plot.x, plot.z, plot.rotated);
            site.people = plot.people;
            site.level = plot.level;
            site.vendors = plot.vendors;
            site.health = 100;
            if (plot.key == "house") {
                CampaignCatalogue.Require(plot.people >= 0 && plot.people <= housing[plot.level].capacity, "Founding occupants");
                site.awaitingHousehold = plot.people == 0;
                site.water = plot.people > 0 && !IsFeast ? 12 : 0;
            }
        }
        foreach (var stock in layout.stock) data.goods[Array.IndexOf(Goods,stock.good)] = stock.loads;
        Refresh();
        if (Start.episode != null) FoundStory();
        if (Adventure == null) return;
        CampaignCatalogue.Require(data.sites.All(s => s.net == data.sites[0].net), Adventure.id + " road access");
        string[] essential=Adventure.id=="broken-route" ?
            new[]{"house","wheat","granary","trade","store","armor","olive","grower","press","maintenance","tax"} :
            new[]{"house","granary","fish","market","palace","trade","store","well","gym","maintenance"};
        CampaignCatalogue.Require(essential.All(key=>data.sites.Any(s=>s.key==key)) &&
            layout.expansion.Any(s=>s.key=="house") && data.sites.Where(s=>s.key=="trade" || IsStorage(s)).All(s=>s.workers>0),
            Adventure.id+" municipal services");
        if(Adventure.id=="broken-route")CampaignCatalogue.Require(data.sites.Any(s=>s.key=="grower" && Nearby(s,"olive",8)) &&
            !data.sites.Any(s=>s.key=="bronze") && data.goods[7]==0,"Argolid metal and oil sources");
        if (Adventure.id == "coastal-watch") {
            CampaignCatalogue.Require(Population<40 && data.goods[12]==0 && layout.landing.x!=layout.inland.x &&
                data.sites.Any(s=>s.key=="fish" && s.workers>0) && data.sites.Any(s=>s.key=="market" && s.workers>0),
                "Messenian harbor sources");
        }
    }
    Site PlaceFoundingSite(string key, int x, int z, bool rotated = false) {
        CampaignCatalogue.Require(CanPlace(key,x,z,rotated,out var why), Start.id + " " + key + " " + why);
        return Add(key,x,z,rotated);
    }

    public bool AdvanceCampaign(string bargain = null) {
        if (Adventure == null || !CampaignReady) return false;
        var p = ProgressRecord;
        if (BargainDue) {
            if (bargain != "sent" && bargain != "kept") return false;
            if (bargain == "sent") WithdrawFood(Chapter.goals.Single(g => g.kind == "food").target);
            p.bargain = bargain;
            p.settled = Adventure.arrivals - p.waiting;
            foreach (var house in data.sites) house.displaced = 0;
        }
        if (data.episode == Adventure.episodes.Length - 1) {
            p.ending = new CampaignResult { adventureId=Adventure.id, armor=p.armorSent, food=Food, housed=Population,
                bargain=p.bargain, defense=p.raid, relief=p.reliefDelivered };
            p.lifecycle = "victorious";
            data.won = true;
            sound?.Invoke(CityCue.Ending);
        } else {
            data.episode++;
            p.oilSold = p.bronzeBought = p.armorMade = p.wheatBought = p.fishServed = 0;
            if (Chapter.entry == "arrivals") {
                p.waiting = Adventure.arrivals;
                AssignDisplacedPassengers();
            }
            if (Chapter.entry == "warning") {
                p.raid = "preparing";
                p.integrity = Adventure.integrity;
                p.deadline = CityMonths + Adventure.warningMonths;
            }
            sound?.Invoke(CityCue.Chapter);
        }
        return true;
    }

    public bool DispatchArmor() {
        if (Adventure?.id!="broken-route" || data.episode!=2 || ProgressRecord.lifecycle!="active") return false;
        int target=Chapter.goals.Single(g=>g.kind=="shipment").target;
        if (ProgressRecord.armorSent==target) { News="The harbor already received its armor."; return false; }
        if (ProgressRecord.localArmorProduced < target) { News="Produce "+target+" armor in this city before dispatch."; return false; }
        if (data.goods[7]<target) { News="The harbor needs "+target+" armor. The city holds "+data.goods[7]+"."; return false; }
        ProgressRecord.armorSent=Withdraw(7,target);
        News="Dispatched "+target+" armor to the allied harbor.";
        return true;
    }

    internal void ValidateCampaign() {
        var p = data.progress;
        CampaignCatalogue.Require(p != null && p.routes != null && p.routes.Distinct().Count() == p.routes.Count &&
            p.routes.All(id => Adventure.partners.Any(partner => partner.id == id && partner.reveal <= data.episode)) &&
            (p.lifecycle == "active" || p.lifecycle == "victorious" || p.lifecycle == "defeated") &&
            data.won == (p.lifecycle == "victorious") && (!data.won || (data.episode == 2 && p.ending?.adventureId == Adventure.id)),
            "Inconsistent campaign progress");
        void Require(bool ok,string field) => CampaignCatalogue.Require(ok,"Inconsistent saved "+field);
        int episode=data.episode;
        bool coastal=Adventure.id=="coastal-watch";
        Require(new[]{p.oilSold,p.bronzeBought,p.armorMade,p.kytheraReceived,p.armorSent,p.wheatBought,p.fishServed,
                p.waiting,p.settled}.All(n=>n>=0),"campaign counters");
        Require(data.goods.All(n=>n>=0) && data.sites.All(h=>h.people>=0 && h.displaced>=0 && h.displaced<=h.people &&
            (h.displaced==0 || h.key=="house" || h.key=="elite")),"residents and goods");
        Require(!p.routes.Contains("arcadia") && (episode==0 || p.routes.Contains(coastal?"methone":"alashiya")),"opened trade partners");
        Require(p.kytheraReceived==0 || !coastal && episode==2 && p.routes.Contains("kythera"),"replacement trade");
        Require(coastal ? p.localArmorProduced == 0 :
            p.localArmorProduced >= p.armorMade && (long)p.armorSent + data.goods[7] <= p.localArmorProduced, "local armor receipts");
        Require(p.armorSent==0 || !coastal && episode==2 && p.armorSent==4,"armor dispatch");
        Require((episode==0 && !coastal || p.oilSold==0) && (!coastal && episode<2 || p.bronzeBought==0) &&
            (!coastal && episode==1 || p.armorMade==0) && (coastal && episode==0 || p.fishServed==0 && p.wheatBought==0),"episode receipts");
        Require(coastal ? p.fishLanded>=(long)data.goods[12]+p.fishServed : p.fishLanded==0,"local fish receipts");
        long displaced=data.sites.Sum(h=>(long)h.displaced);
        Require(BargainDue ? p.waiting+displaced==Adventure.arrivals : p.waiting==0 && displaced==0,"resettlement queue");
        bool finalCoast=coastal && episode==2;
        Require(finalCoast ? p.settled==Adventure.arrivals && (p.bargain=="sent" || p.bargain=="kept") :
            p.settled==0 && p.bargain=="undecided","provisions bargain");
        Require(data.companies.Select(c=>c.id).Distinct().Count()==data.companies.Count &&
            data.companies.All(c=>c.id>=0 && c.id<30 && figures.ContainsKey(c.kind) && c.size>0 && c.hp>0 &&
                c.hp<=(long)c.size*figures[c.kind].hp && WithinMap(c.x,c.z) && WithinMap(c.tx,c.tz) &&
                (c.id==29 ? c.affiliation=="arcadian" && p.reliefDelivered : string.IsNullOrEmpty(c.affiliation) || c.affiliation=="local")),"companies");
        Require(finalCoast ? new[]{"preparing","fighting","repelled","sacked","defenders-lost"}.Contains(p.raid) :
            p.raid=="dormant","raid stage");
        bool landed=finalCoast && p.raid!="preparing";
        Require(p.reliefDelivered==(landed && p.bargain=="sent") && (!p.engaged || landed) &&
            (!p.alliesEngaged || p.reliefDelivered && p.engaged) &&
            Defeated==(p.raid=="sacked" || p.raid=="defenders-lost"),"defense outcome");
        Require(finalCoast ? !double.IsNaN(p.deadline) && !double.IsInfinity(p.deadline) &&
            (landed ? p.deadline<=CityMonths+.00001 : p.deadline>=CityMonths-.00001 && p.deadline<=CityMonths+Adventure.warningMonths+.00001)
            && p.integrity>=0 && p.integrity<=Adventure.integrity : p.deadline==0 && p.integrity==0,"warning and harbor");
        bool attackers=landed && p.raid!="repelled";
        Require(attackers ? data.raiders==Adventure.raiders && data.enemyHp>0 &&
            data.enemyHp<=data.raiders*figures["Raider"].hp && data.invaderPlaced && WithinMap(data.invaderX,data.invaderZ) :
            data.raiders==0 && data.enemyHp==0 && !data.invaderPlaced,"invaders");
        Require(!finalCoast || ((p.integrity==0)==(p.raid=="sacked") &&
            (p.raid!="defenders-lost" || p.engaged && data.companies.Count==0)),"harbor loss");
        if(data.won){
            var e=p.ending;
            Require(e.food>=4 && (coastal ? p.raid=="repelled" && e.defense==p.raid && e.housed>=60 &&
                e.bargain==p.bargain && e.relief==p.reliefDelivered : e.armor==p.armorSent && p.armorSent==4 && p.kytheraReceived>0),"ending");
        }else Require(string.IsNullOrEmpty(p.ending?.adventureId),"unearned ending");
    }

    bool WithinMap(float x,float z) => x>=0 && z>=0 && x<land.width && z<land.depth;
}
