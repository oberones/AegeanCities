#if AEGEAN_BUILD_CHECK
using System;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    static void FinishIncoming(CitySimulation city) {
        for (int i=0; i<30000 && city.data.households.Count>0; i++) city.StepHouseholds(1f/30);
    }

    void TestArrivalSides(Report report) {
        CampaignCheck(report,"nearest household arrival side",() => {
            CitySimulation FlatMap() {
                var city = new CitySimulation(new CitySave(),false);
                Array.Fill(city.land.cells,Land.Outside);
                Array.Clear(city.land.height,0,city.land.height.Length);
                for (int z=8; z<=40; z++) for (int x=4; x<=36; x++)
                    city.land.cells[city.land.Index(x,z)] = Land.Plain;
                return city;
            }
            HouseholdJourney PlaceAndCheck(CitySimulation city, int x, int z, int entryX, int entryZ) {
                ExpectCampaign(city.Place("house",x,z,false,out var reason),reason);
                var cart = city.data.households.Single(t => t.homeX == x && t.homeZ == z);
                ExpectCampaign(cart.Cell == city.land.Index(entryX,entryZ),
                    $"House ({x},{z}) expected entry ({entryX},{entryZ}), got ({cart.Cell % city.land.size},{cart.Cell / city.land.size})");
                return cart;
            }

            var crossroads = FlatMap();
            for (int x=4; x<=36; x++) crossroads.Add("road",x,24);
            for (int z=8; z<=40; z++) if (z != 24) crossroads.Add("road",20,z);
            PlaceAndCheck(crossroads,7,25,4,24);
            PlaceAndCheck(crossroads,32,25,36,24);
            PlaceAndCheck(crossroads,21,11,20,8);
            PlaceAndCheck(crossroads,21,36,20,40);

            var coast = FlatMap();
            for (int x=7; x<=36; x++) coast.Add("road",x,20);
            for (int z=8; z<20; z++) coast.Add("road",26,z);
            for (int z=8; z<=40; z++) coast.land.cells[coast.land.Index(4,z)] = Land.Water;
            coast.land.cells[coast.land.Index(4,12)] = Land.Plain;
            var first = PlaceAndCheck(coast,7,21,4,12);
            ExpectCampaign(!first.onRoad,"Enter over land on the closest side even with roads on other edges");
            FinishIncoming(coast);
            for (int z=8; z<=40; z++) coast.land.cells[coast.land.Index(5,z)] = Land.Water;
            var fallback = PlaceAndCheck(coast,9,21,26,8);
            ExpectCampaign(fallback.onRoad,"Use the next closest reachable edge when the western approach is cut off");

            // Exercise the diagonal perimeter of an imported map with an isolated, flat road fixture.
            var adventure = new CitySimulation(new CitySave { map=0 },false);
            for (int i=0; i<adventure.land.cells.Length; i++)
                if (adventure.land.cells[i] != Land.Outside) adventure.land.cells[i] = Land.Plain;
            Array.Clear(adventure.land.height,0,adventure.land.height.Length);
            int roadX = 54;
            var column = Enumerable.Range(0,adventure.land.size)
                .Where(z => adventure.land.Get(roadX,z) != Land.Outside).ToArray();
            foreach (int z in column) adventure.Add("road",roadX,z);
            PlaceAndCheck(adventure,roadX+1,column.First()+4,roadX,column.First());
            PlaceAndCheck(adventure,roadX+1,column.Last()-5,roadX,column.Last());
            return "Four homes on one road network used four different sides. A coastal lot used its nearest land opening, an isolated edge fell back to the next side, and two lots used opposite ends of a road on a diamond map.";
        });
    }

    void TestArrivalRoads(Report report) {
        CampaignCheck(report,"arrival roads and reservations",() => {
            // The western road reaches the closest side and has a parallel lane for detours.
            var city = new CitySimulation(new CitySave(),false);
            Array.Fill(city.land.cells,Land.Outside);
            Array.Clear(city.land.height,0,city.land.height.Length);
            for (int x=0;x<=36;x++) for (int z=0;z<=38;z++) city.land.cells[city.land.Index(x,z)]=Land.Plain;
            ExpectCampaign(city.Place("house",14,17,false,out _),"Place disconnected plot");
            var lot = city.At(14,17);
            ExpectCampaign(lot.awaitingHousehold && lot.people==0 && city.PlotStatus(lot)=="Needs road access","Disconnected waiting plot");
            for (int x=0;x<=14;x++) city.Add("road",x,16);
            for (int x=4;x<=10;x++) city.Add("road",x,15);
            city.Refresh();
            var first = city.data.households.Single();
            ExpectCampaign(first.onRoad && first.Cell == city.land.Index(0,16) && first.members==4,"Boundary road dispatch");
            city.MoveResidents(lot,8,4);
            city.MoveResidents(lot,8,4);
            ExpectCampaign(city.data.households.Count==2 && city.ReservedPlaces(lot)==8,"Concurrent reservations");
            for (int i=0;i<150;i++) city.StepHouseholds(1f/30);
            Vector2 before = first.Position(city.land.size);
            int missing = city.land.Index(7,16);
            ExpectCampaign(city.Place("clear",7,16,false,out _) && city.data.households.Contains(first) &&
                Vector2.Distance(first.Position(city.land.size),before)<.001f && !first.tiles.Skip(first.index).Contains(missing),
                "Reroute around a missing road from the current position");
            city.MoveResidents(lot,5,4);
            ExpectCampaign(city.ReservedPlaces(lot)==5,"Release excess reserved beds");
            FinishIncoming(city);
            ExpectCampaign(lot.people==5 && city.Population==5 && !lot.awaitingHousehold,"Settle within the reduced reservation");
            city.MoveResidents(lot,0,8);
            ExpectCampaign(lot.people==0 && !lot.awaitingHousehold,"Empty completed home");
            city.MoveResidents(lot,8,4);
            city.Place("clear",14,17,false,out _);
            ExpectCampaign(city.data.households.Count==0,"Demolition cancels the journey");
            city.Place("house",14,17,false,out _);
            city.Place("clear",14,16,false,out _);
            ExpectCampaign(city.data.households.Count==0 && city.At(14,17).awaitingHousehold,"Broken last connection");
            city.Place("road",14,16,false,out _);
            ExpectCampaign(city.data.households.Count==1,"Reconnect waiting lot");
            return "Reached a new plot by boundary road, rerouted without jumping, released reservations on capacity loss and demolition, and dispatched again on reconnection.";
        });
    }
}
#endif
