using UnityEngine;

public partial class CityMesh {
    void GrowersLodge() {
        Color ochre = C("dcb678"), vine = C("66824a"), grape = C("64415f");

        // A fieldstone cottage opens onto a leafy pergola at harvest time.
        Box(-.40f, .09f, .29f, .97f, .19f, 1.02f, Rock);
        Front(-.40f, .28f, .29f, .89f, .62f, .96f, ochre, 2);
        Gable(-.40f, .90f, .29f, 1.04f, 1.12f, .32f, Tile);
        foreach (float x in new[] { -.76f, .46f }) {
            foreach (float z in new[] { -.73f, -.15f })
                Box(x, .09f, z, .071f, .63f, .071f, Wood);
            Box(x, .72f, -.44f, .08f, .083f, .82f, Wood);
        }
        for (int i = 0; i < 4; i++) {
            float z = -.77f + i * .215f;
            Box(-.15f, .80f, z, 1.40f, .052f, .056f, Bronze);
        }
        for (int i = 0; i < 5; i++) {
            float x = -.72f + .285f * i, z = -.67f + .10f * (i % 2);
            Color leaves = Color.Lerp(vine, Leaf, .24f * (i % 3));
            Stone(x, .81f, z, .225f, .15f, leaves, 11 + i);
            if (i % 2 == 0) {
                Stone(x + .045f, .81f, z + .23f, .19f, .14f, vine, i + 4);
                Ring(x, .59f, z - .13f, .025f, .082f, .095f, grape, 7);
                Ring(x, .685f, z - .13f, .082f, .047f, .077f, grape, 7);
            }
        }
        // A crooked olive tree and filled picking baskets occupy the side yard.
        Beam(new Vector3(.55f,.09f,.38f), new Vector3(.48f,.47f,.38f), .11f,.13f,Wood);
        Beam(new Vector3(.48f,.43f,.38f), new Vector3(.34f,.69f,.29f), .08f,.085f,Wood);
        Beam(new Vector3(.48f,.43f,.38f), new Vector3(.65f,.74f,.49f), .07f,.073f,Wood);
        Stone(.34f,.60f,.29f,.26f,.29f, C("819363"),7);
        Stone(.63f,.65f,.49f,.28f,.32f, C("96a477"),4);
        Stone(.52f,.70f,.27f,.24f,.32f, C("74865d"),1);
        foreach (float z in new[] { -.55f, -.10f }) {
            WickerBasket(.71f,.09f,z,.18f,.19f);
            Stone(.71f,.28f,z,.145f,.094f,z < -.3f ? grape : Green,3);
        }
    }

    // Logs run along the sawing bench, with exposed end grain facing the road.
    void SawLog(float x, float y, float front, float length, float radius) {
        Color bark = C("7f573a"), endGrain = C("e3b476");
        Vector3 center = new Vector3(x, y, front), along = Vector3.forward * length;
        for (int i = 0; i < 10; i++) {
            float a = i * Mathf.PI / 5, b = (i + 1) * Mathf.PI / 5;
            Vector3 p = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0) * radius;
            Vector3 q = new Vector3(Mathf.Cos(b), Mathf.Sin(b), 0) * radius;
            Face(center + p, center + q, center + q + along,
                Color.Lerp(bark, Wood, (i % 3) * .30f), center + p + along);
            Face(center + along, center + along + p, center + along + q, endGrain);
            Face(center + q, center + p, center + p * .51f, endGrain, center + q * .51f);
            Face(center + q * .51f, center + p * .51f, center, Bronze);
        }
    }

    void TimberMill() {
        Color hewn = C("ae8256");
        // A roof of split planks covers the back of an open saw pit.
        foreach (float x in new[] { -.80f, .73f }) {
            Box(x, .09f, .77f, .11f, 1.19f, .11f, Wood);
            Box(x, .09f, .13f, .11f, .91f, .11f, Wood);
            Beam(new Vector3(x,.69f,.13f),new Vector3(x,1.12f,.51f),.073f,.078f,hewn);
        }
        Box(-.035f, .97f, .13f, 1.73f, .095f, .11f, Wood);
        Box(-.035f, 1.25f, .77f, 1.73f, .095f, .11f, Wood);
        for (int i = 0; i < 7; i++) {
            float x = -.81f + .256f * i;
            Beam(new Vector3(x,1.055f,.015f),new Vector3(x,1.415f,.92f),
                .254f,.072f,Color.Lerp(hewn, Bronze, (i % 3) * .29f));
        }
        foreach (float z in new[] { -.56f, .11f }) {
            // Crossed trestles cradle the trunk beneath the open frame saw.
            Beam(new Vector3(-.72f,.09f,z),new Vector3(-.23f,.59f,z),.10f,.085f,Wood);
            Beam(new Vector3(-.22f,.09f,z),new Vector3(-.73f,.59f,z),.10f,.085f,hewn);
        }
        SawLog(-.47f,.56f,-.85f,1.51f,.159f);
        var handle = new Vector3(-.83f,.62f,-.32f);
        var farEnd = new Vector3(.10f,.90f,-.32f);
        Vector3 upright = new Vector3(-.065f,.22f,0);
        Beam(handle, farEnd, .021f,.081f, C("acb9b1"));
        Beam(handle + upright, farEnd + upright, .048f,.053f,hewn);
        foreach (Vector3 end in new[] { handle, farEnd })
            Beam(end - upright * .36f,end + upright * 1.18f,.052f,.055f,Wood);

        foreach (float z in new[] { -.62f, .18f })
            Box(.50f,.09f,z,.82f,.075f,.105f,hewn);
        for (int row = 0; row < 3; row++)
            for (int i = 0; i < 3 - row; i++)
                SawLog(.245f + i * .25f + row * .125f, .294f + row * .217f,
                    -.86f + (i % 2) * .09f + row * .035f, 1.16f, .129f);
    }

    void MarbleQuarry() {
        Color stone = C("e4e6dc"), face = C("f4efe2"), vein = C("a5b5ae");
        // Three connected quarry benches expose a stepped, L-shaped working face.
        Box(0,.09f,0,1.86f,.12f,1.86f,C("bcc3b6"));
        for (int tier = 0; tier < 3; tier++) {
            float y = .21f + .216f * tier, front = -.19f + tier * .28f;
            for (int i = 0; i < 4; i++) {
                float x = -.6825f + .455f * i;
                Color slab = Color.Lerp(stone,face,((i + tier) % 3) * .38f);
                Box(x,y,(.91f + front) * .5f,.451f,.216f,.91f - front,slab);
                // A fine diagonal mineral seam follows the freshly cut face.
                float h = y + .044f + (i % 2) * .075f;
                Beam(new Vector3(x-.221f,h,front-.002f),
                    new Vector3(x+.221f,y+.17f-(i%2)*.075f,front-.002f),.009f,.013f,vein);
            }
            float width = .53f - tier * .12f;
            Box(-.91f + width * .5f,y,(front-.82f)*.5f,width,.216f,front+.82f,stone);
        }
        // Twin shear legs and a backstay lift a slung block above the cutting floor.
        var head = new Vector3(.34f,1.49f,-.46f);
        Beam(new Vector3(-.14f,.21f,-.38f),head,.087f,.091f,Wood);
        Beam(new Vector3(.84f,.21f,-.38f),head,.087f,.091f,Bronze);
        Beam(new Vector3(.39f,.858f,.59f),head,.08f,.08f,Wood);
        Box(head.x,1.41f,head.z,.20f,.13f,.14f,Bronze);
        var knot = new Vector3(.34f,.77f,-.46f);
        Beam(head,knot,.028f,.028f,Wood);
        foreach (float x in new[] { .13f, .55f }) {
            Beam(knot,new Vector3(x,.56f,-.46f),.028f,.028f,Bronze);
            Box(x,.342f,-.46f,.034f,.216f,.335f,Bronze);
        }
        Box(.34f,.35f,-.46f,.53f,.20f,.31f,face);
        Box(-.14f,.21f,-.78f,.45f,.12f,.22f,stone);
    }

    void WineAmphora(float x, float z, float size) {
        const float floor = .09f;
        Color clay = C("bd6f48");
        Ring(x,floor,z,.065f*size,.17f*size,.23f*size,clay);
        Ring(x,floor+.23f*size,z,.17f*size,.156f*size,.095f*size,Tile);
        Ring(x,floor+.325f*size,z,.156f*size,.063f*size,.085f*size,clay);
        Ring(x,floor+.41f*size,z,.063f*size,.071f*size,.085f*size,clay);
        Ring(x,floor+.495f*size,z,.076f*size,.080f*size,.027f*size,Sand);
        Oval(x,floor+.523f*size,z,.058f*size,.058f*size,Dark);
        Vector3 foot = new Vector3(x,floor,z);
        foreach (int side in new[] { -1, 1 }) {
            var bend = foot + new Vector3(side * .199f,.41f,0) * size;
            Beam(foot + new Vector3(side*.14f,.29f,0)*size,bend,.032f*size,.034f*size,clay);
            Beam(bend,foot + new Vector3(side*.066f,.46f,0)*size,.032f*size,.034f*size,clay);
        }
    }

    void Winery() {
        Color must = C("783957"), plaster = C("bf7970");
        // A wine-red cellar behind the pressing court.
        Box(-.09f,.09f,.52f,1.51f,.18f,.72f,Rock);
        Front(-.09f,.27f,.52f,1.49f,.55f,.70f,plaster,3);
        Gable(-.09f,.82f,.52f,1.65f,.80f,.30f,C("9e4b46"));
        // The timber lever presses a slatted basket in a wide collecting basin.
        const float x = -.38f, z = -.37f;
        Ring(x,.09f,z,.40f,.43f,.19f,Sand,14);
        Ring(x,.28f,z,.43f,.43f,.087f,Cream,14);
        Oval(x,.369f,z,.37f,.37f,must);
        Ring(x,.37f,z,.256f,.264f,.34f,C("ad7c49"),12);
        for (int i = 0; i < 12; i++) {
            float angle = i * Mathf.PI / 6;
            Box(x+.26f*Mathf.Cos(angle),.38f,z+.26f*Mathf.Sin(angle),.034f,.326f,.034f,Bronze);
        }
        foreach (float y in new[] { .43f, .63f })
            Ring(x,y,z,.273f,.273f,.035f,Wood,12);
        Ring(x,.71f,z,.25f,.24f,.056f,Wood,12);
        Box(x,.766f,z,.145f,.14f,.145f,Bronze);
        foreach (float pz in new[] { -.49f, -.25f })
            Box(-.82f,.09f,pz,.096f,1.04f,.085f,Wood);
        Beam(new Vector3(-.87f,1.04f,z),new Vector3(.30f,.74f,z),.126f,.12f,Wood);
        Box(.25f,.09f,z,.24f,.29f,.24f,Rock);
        Beam(new Vector3(.25f,.38f,z),new Vector3(.25f,.76f,z),.038f,.038f,Bronze);
        WineAmphora(.58f,-.66f,1.08f);
        WineAmphora(.75f,-.24f,.91f);
        WineAmphora(.55f,.08f,.78f);
    }

    void Mint() {
        Color silver = C("cbd9da"), slate = C("576b75"), iron = C("515658");
        // A stepped stone treasury with a silver medallion above the bronze doors.
        Box(-.31f,.09f,.23f,1.16f,.14f,1.20f,Rock);
        Box(-.31f,.23f,.23f,1.07f,.78f,1.13f,Marble);
        Box(-.31f,.94f,.23f,1.12f,.09f,1.18f,Teal);
        Gable(-.31f,1.03f,.20f,1.23f,1.27f,.43f,slate,false);
        Box(-.31f,.23f,-.35f,.39f,.58f,.05f,Bronze);
        Box(-.31f,.24f,-.382f,.018f,.56f,.02f,Wood);
        foreach (float x in new[] { -.73f, .10f })
            Column(x,.23f,-.44f,.064f,.77f);
        Box(-.31f,.98f,-.43f,1.15f,.075f,.18f,Cream);
        Box(-.31f,.09f,-.48f,.74f,.12f,.36f,Marble);
        Box(-.31f,.09f,-.69f,.84f,.064f,.22f,Sand);
        var center = new Vector3(-.31f,1.19f,-.443f);
        for (int i = 0; i < 12; i++) {
            float a = i * Mathf.PI/6, b = (i+1) * Mathf.PI/6;
            var p = new Vector3(Mathf.Cos(a),Mathf.Sin(a),0);
            var q = new Vector3(Mathf.Cos(b),Mathf.Sin(b),0);
            Face(center,center+q*.130f,center+p*.130f,silver);
            Face(center+q*.158f,center+p*.158f,center+p*.130f,Bronze,center+q*.130f);
        }
        // The furnace, open hearth and striking bench face the working yard.
        const float fx = .59f, fz = .39f;
        Ring(fx,.09f,fz,.31f,.29f,.38f,C("947961"),10);
        Ring(fx,.47f,fz,.29f,.162f,.28f,Roof,10);
        Ring(fx,.75f,fz,.162f,.119f,.68f,C("aa7458"),10);
        Ring(fx,1.43f,fz,.138f,.14f,.076f,Sand,10);
        Oval(fx,1.507f,fz,.11f,.11f,Dark);
        Box(fx,.12f,.118f,.21f,.21f,.069f,iron);
        Box(fx,.125f,.081f,.14f,.105f,.014f,C("f4a154"));
        Box(.54f,.09f,-.46f,.56f,.23f,.49f,Wood);
        Box(.54f,.32f,-.46f,.66f,.092f,.55f,slate);
        Ring(.66f,.412f,-.48f,.095f,.078f,.10f,iron,8);
        Beam(new Vector3(.68f,.53f,-.48f),new Vector3(.44f,.50f,-.30f),.031f,.035f,Bronze);
        Box(.67f,.51f,-.49f,.105f,.088f,.13f,iron);
        for (int i = 0; i < 3; i++) {
            float x = .36f + i * .09f, z = -.57f + .085f * (i % 2);
            for (int j = 0; j <= i; j++)
                Ring(x,.412f+.030f*j,z,.059f,.059f,.026f,silver,10);
        }
    }
}
