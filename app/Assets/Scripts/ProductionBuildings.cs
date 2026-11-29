using UnityEngine;

public partial class CityMesh {
    // Square-cut timber between two points, also used for the smaller poles and rigging.
    void Beam(Vector3 start, Vector3 end, float width, float depth, Color color) {
        Vector3 span = end - start;
        Vector3 axis = span.normalized;
        Vector3 reference = Mathf.Abs(axis.y) > .98f ? Vector3.forward : Vector3.up;
        Vector3 right = Vector3.Cross(reference, axis).normalized * (width * .5f);
        Vector3 up = Vector3.Cross(axis, right.normalized) * (depth * .5f);
        Vector3 a = start - right - up, b = start - right + up;
        Vector3 c = start + right + up, d = start + right - up;
        Face(a, b, c, color, d);
        Face(d + span, c + span, b + span, color, a + span);
        Face(a, a + span, b + span, color, b);
        Face(b, b + span, c + span, color, c);
        Face(c, c + span, d + span, color, d);
        Face(d, d + span, a + span, color, a);
    }

    void WickerBasket(float x, float y, float z, float radius, float height) {
        Color reed = C("b88049");
        Ring(x, y, z, radius * .70f, radius, height, reed, 10);
        Ring(x, y + height * .47f, z, radius * .86f, radius * .91f, height * .12f, Sand, 10);
        Ring(x, y + height * .90f, z, radius, radius * 1.04f, height * .10f, Gold, 10);
        Oval(x, y + height + .002f, z, radius * .87f, radius * .87f, Wood);
    }

    void CardingShed() {
        // An open-fronted shed with a low reed roof and a boarded back wall.
        Color straw = C("c6a357"), honey = C("e0c581"), fleece = C("fff0ce");
        for (int i = 0; i < 8; i++)
            Box(-.77f + i * .185f, .09f, .70f, .18f, 1.04f, .08f,
                Color.Lerp(Wood, Bronze, .16f * (i % 3)));
        foreach (float x in new[] { -.80f, .56f }) {
            Box(x, .09f, -.15f, .085f, .81f, .085f, Wood);
            Box(x, .09f, .73f, .085f, 1.08f, .085f, Wood);
            Beam(new Vector3(x, .62f, -.15f), new Vector3(x, .94f, .16f), .055f, .07f, Bronze);
        }
        Box(-.12f, .82f, -.15f, 1.58f, .10f, .105f, Wood);
        for (int i = 0; i < 11; i++) {
            float x = -.864f + i * .148f;
            Beam(new Vector3(x, .89f, -.28f - .016f * (i % 2)), new Vector3(x, 1.20f, .86f),
                .150f, .085f, Color.Lerp(straw, honey, (i % 3) * .22f));
        }
        foreach (float z in new[] { -.14f, .57f })
            Box(-.12f, .94f + (z + .28f) * .272f, z, 1.64f, .035f, .04f, Wood);

        // The workbench carries a toothed hand card and a tuft ready for combing.
        foreach (float x in new[] { -.50f, .19f })
            Box(x, .09f, .13f, .085f, .27f, .29f, Wood);
        Box(-.155f, .36f, .13f, .90f, .065f, .36f, Bronze);
        Box(.09f, .425f, .12f, .17f, .045f, .19f, Sand);
        Box(.09f, .425f, -.015f, .055f, .035f, .13f, Wood);
        for (int i = 0; i < 4; i++)
            Box(.03f + i * .038f, .47f, .12f, .016f, .022f, .14f, Dark);
        Stone(-.30f, .425f, .12f, .15f, .085f, fleece, 3);

        // Fleece hangs over the front rail in three heavy, uneven folds.
        foreach (float x in new[] { -.81f, .02f })
            Box(x, .09f, -.59f, .055f, .55f, .055f, Wood);
        Box(-.395f, .60f, -.59f, .96f, .055f, .055f, Bronze);
        for (int i = 0; i < 3; i++) {
            float x = -.76f + .245f * i, drop = i == 1 ? .31f : .39f;
            var left = new Vector3(x, .66f, -.57f);
            var lip = new Vector3(x, .625f, -.65f);
            var hem = new Vector3(x + .025f, drop, -.67f);
            Vector3 across = Vector3.right * .24f;
            Face(lip, left, left + across, fleece, lip + across);
            Face(lip, lip + across, hem + across * .82f, Cream, hem);
            Face(hem, hem + across * .82f, hem + across * .42f - Vector3.up * .055f, fleece);
        }
        WickerBasket(.52f, .09f, -.48f, .29f, .27f);
        Stone(.47f, .34f, -.52f, .17f, .16f, fleece, 3);
        Stone(.63f, .35f, -.43f, .13f, .14f, Cream, 5);
        Stone(.45f, .43f, -.41f, .13f, .12f, fleece, 1);
    }

    void Dairy() {
        // A round, whitewashed cheese room with a blue limewash band and a tiled cap.
        const float x = -.27f, z = .24f, radius = .60f;
        Color lime = C("fff1d5"), blue = C("528e9b"), cheese = C("edc46f");
        Ring(x, .09f, z, .64f, .63f, .15f, Rock, 16);
        Ring(x, .24f, z, radius, radius, .68f, lime, 16);
        Ring(x, .78f, z, .606f, .606f, .08f, blue, 16);
        for (int i = 0; i < 4; i++) {
            float r = .71f - i * .146f;
            Ring(x, .92f + i * .085f, z, r, r - .16f, .088f,
                Color.Lerp(Roof, Tile, .18f + i * .19f), 16);
        }
        Ring(x, 1.26f, z, .12f, .065f, .08f, Tile);
        Box(x, .10f, -.35f, .32f, .60f, .10f, blue);
        Box(x, .10f, -.408f, .21f, .49f, .025f, Dark);
        Box(x, .10f, -.50f, .40f, .09f, .23f, Marble);
        Box(x, .69f, -.37f, .42f, .07f, .14f, Cream);

        // Two levels of ripening cheeses face the street.
        foreach (float px in new[] { .26f, .82f })
            foreach (float pz in new[] { -.66f, -.25f })
                Box(px, .09f, pz, .045f, .53f, .045f, Wood);
        foreach (float shelf in new[] { .19f, .51f }) {
            Box(.54f, shelf, -.46f, .72f, .055f, .51f, Bronze);
            foreach (float px in new[] { .37f, .70f }) {
                Ring(px, shelf + .055f, -.46f, .139f, .15f, .07f, cheese, 12);
                Ring(px, shelf + .125f, -.46f, .15f, .136f, .035f, C("ffe1a2"), 12);
            }
        }
        // A two-handled milk crock outside the door.
        Ring(-.64f, .09f, -.60f, .11f, .16f, .18f, Tile);
        Ring(-.64f, .27f, -.60f, .16f, .097f, .09f, Tile);
        Ring(-.64f, .36f, -.60f, .10f, .117f, .035f, Cream);
        foreach (float side in new[] { -1f, 1f })
            Beam(new Vector3(-.64f + side * .15f, .22f, -.60f),
                new Vector3(-.64f + side * .12f, .35f, -.60f), .042f, .042f, Bronze);
    }

    void HuntingLodge() {
        // A steep shingled cabin on a rubble sill. The gable faces the path.
        const float x = -.30f, front = -.43f, back = .72f;
        Color bark = C("765a42"), shingle = C("536657"), hide = C("d69757");
        Box(x, .09f, .15f, 1.10f, .24f, 1.14f, Rock);
        for (int i = 0; i < 5; i++)
            Box(x, .33f + .09f * i, .15f, 1.04f + .045f * (i % 2), .093f,
                1.12f + .05f * ((i + 1) % 2), Color.Lerp(bark, Bronze, .13f * (i % 3)));
        var apex = new Vector3(x, 1.45f, front);
        var left = new Vector3(x - .55f, .78f, front);
        var right = new Vector3(x + .55f, .78f, front);
        var ridge = Vector3.forward * (back - front);
        Face(left, apex, right, bark);
        Face(right + ridge, apex + ridge, left + ridge, bark);
        for (int side = -1; side <= 1; side += 2) {
            for (int row = 0; row < 4; row++) {
                float t = row * .25f;
                var eave = new Vector3(x + side * (.64f * (1 - t)), .73f + .74f * t, front - .09f);
                var crown = eave + new Vector3(-side * .163f, .208f, 0);
                var length = ridge + Vector3.forward * .18f;
                Color tone = Color.Lerp(shingle, Leaf, row * .13f);
                if (side > 0) Face(eave, crown, crown + length, tone, eave + length);
                else Face(eave + length, crown + length, crown, tone, eave);
                Beam(eave, eave + length, .045f, .045f, shingle);
            }
            Beam(new Vector3(x + side * .64f, .73f, front - .095f),
                new Vector3(x, 1.49f, front - .095f), .062f, .055f, Bronze);
        }
        Box(x, .20f, front - .009f, .33f, .50f, .05f, Dark);
        Box(x, .09f, front - .14f, .42f, .12f, .27f, Sand);
        Box(.105f, .78f, .50f, .26f, .67f, .28f, Rock);
        Box(.105f, 1.44f, .50f, .32f, .09f, .34f, Sand);
        Box(.105f, 1.535f, .50f, .16f, .008f, .16f, Dark);

        // A splayed hide stretched on an open frame leaves gaps around its outline.
        const float rackX = .47f, rackZ = -.50f;
        foreach (float px in new[] { .11f, .83f })
            Box(px, .09f, rackZ, .060f, .90f, .065f, Wood);
        Box(rackX, .88f, rackZ, .84f, .064f, .065f, Bronze);
        Box(rackX, .25f, rackZ, .78f, .05f, .055f, Wood);
        Vector2[] outline = { new Vector2(-.31f,.85f), new Vector2(-.13f,.77f),
            new Vector2(0,.84f), new Vector2(.14f,.77f), new Vector2(.31f,.85f),
            new Vector2(.20f,.65f), new Vector2(.16f,.49f), new Vector2(.29f,.31f),
            new Vector2(.10f,.38f), new Vector2(0,.32f), new Vector2(-.13f,.40f),
            new Vector2(-.29f,.31f), new Vector2(-.19f,.52f), new Vector2(-.20f,.67f) };
        var center = new Vector3(rackX, .57f, rackZ - .08f);
        for (int i = 0; i < outline.Length; i++) {
            Vector2 p = outline[i], q = outline[(i + 1) % outline.Length];
            var a = new Vector3(rackX + p.x, p.y, rackZ);
            var b = new Vector3(rackX + q.x, q.y, rackZ);
            Face(center, a, b, hide);
            Face(b, a, center, Sand);
        }
        foreach (float side in new[] { -1f, 1f }) {
            Beam(new Vector3(rackX + side * .31f, .85f, rackZ),
                new Vector3(rackX + side * .36f, .90f, rackZ), .027f, .027f, Gold);
            Beam(new Vector3(rackX + side * .29f, .31f, rackZ),
                new Vector3(rackX + side * .36f, .26f, rackZ), .027f, .027f, Gold);
        }
    }

    void UrchinQuay() {
        // A masonry landing ends in broad tide steps beside the lifting basket.
        Color limestone = C("b9b59a"), wetStone = C("768e87");
        Box(0, .02f, .30f, 1.86f, .32f, 1.22f, wetStone);
        for (int row = 0; row < 3; row++)
            for (int i = 0; i < 4; i++)
                Box(-.70f + .465f * i, .32f, -.10f + row * .406f, .455f, .075f, .398f,
                    Color.Lerp(limestone, Marble, .15f * ((row + i) % 3)));
        for (int i = 0; i < 4; i++)
            Box(-.49f, .012f, -.84f + .158f * i, .86f, .082f * (i + 1), .164f,
                Color.Lerp(wetStone, limestone, i * .28f));

        // The jib reaches over the open water. Two slings carry a wicker creel.
        const float postX = .26f;
        Ring(postX, .395f, .29f, .17f, .145f, .17f, Rock, 8);
        Box(postX, .56f, .29f, .116f, .91f, .12f, Wood);
        Beam(new Vector3(postX, 1.36f, .43f), new Vector3(postX, 1.54f, -.63f), .10f, .097f, Bronze);
        Beam(new Vector3(postX, .83f, .29f), new Vector3(postX, 1.49f, -.38f), .07f, .08f, Wood);
        Box(postX, .84f, .29f, .13f, .06f, .135f, Sand);
        var hook = new Vector3(postX, .78f, -.58f);
        Beam(new Vector3(postX, 1.54f, -.58f), hook, .029f, .029f, Gold);
        foreach (float side in new[] { -1f, 1f })
            Beam(hook, new Vector3(postX + side * .18f, .61f, -.58f), .023f, .023f, Sand);
        WickerBasket(postX, .37f, -.58f, .20f, .24f);

        // The catch goes into a shallow sorting tray on the quay.
        Box(.69f, .395f, .30f, .41f, .15f, .99f, Wood);
        Box(.69f, .545f, .30f, .46f, .045f, 1.02f, Sand);
        foreach (float z in new[] { -.03f, .28f, .59f })
            SeaUrchin(.69f, .59f, z);
    }

    void SeaUrchin(float x, float y, float z) {
        Color shell = C("512e54"), spine = C("744369");
        Ring(x, y, z, .083f, .111f, .07f, shell, 8);
        Ring(x, y + .07f, z, .111f, .042f, .065f, spine, 8);
        for (int i = 0; i < 8; i++) {
            float a = i * Mathf.PI / 4f;
            var outward = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            var foot = new Vector3(x, y + .060f, z) + outward * .088f;
            var across = new Vector3(-outward.z, 0, outward.x) * .028f;
            var tip = foot + outward * .062f + Vector3.up * (.091f + .022f * (i % 2));
            var inner = foot - outward * .047f + Vector3.up * .042f;
            Face(foot - across, tip, foot + across, shell);
            Face(foot + across, tip, inner, spine);
            Face(inner, tip, foot - across, spine);
        }
    }
}
