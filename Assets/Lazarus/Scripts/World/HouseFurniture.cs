using UnityEngine;

namespace Lazarus
{
    /// <summary>Мебель для домов и избушек: кровати, столы, диваны, кухни, шкафы, светильники и мелочи.</summary>
    public static class HouseFurniture
    {
        private const float Floor = 0.14f;

        private static Transform Group(WorldGenerator w, Transform parent, string name, float x, float z, float rot)
        {
            var go = new GameObject(name).transform;
            go.SetParent(parent, false);
            go.localPosition = new Vector3(x, Floor, z);
            go.localRotation = Quaternion.Euler(0f, rot, 0f);
            return go;
        }

        private static void Box(WorldGenerator w, Transform parent, string name, Vector3 pos, Vector3 scale, Material mat, bool collider = false)
        {
            w.Prim(name, pos, scale, mat, parent, collider);
        }

        public static void AddLight(Transform parent, Vector3 localPos, Color color, float intensity, float range)
        {
            var go = new GameObject("RoomLight");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
        }

        // ------------------------------------------------------------------ спальня

        public static void Bed(WorldGenerator w, Transform parent, float x, float z, float rot)
        {
            Transform g = Group(w, parent, "Bed", x, z, rot);
            Material wood = w.M.Wood;
            Material blanket = w.M.Colored(BlanketColor());
            Box(w, g, "Frame", new Vector3(0f, 0.18f, 0f), new Vector3(1.55f, 0.3f, 2.1f), wood, true);
            Box(w, g, "Headboard", new Vector3(0f, 0.62f, 1.06f), new Vector3(1.62f, 0.95f, 0.12f), wood, true);
            Box(w, g, "Mattress", new Vector3(0f, 0.43f, 0f), new Vector3(1.42f, 0.22f, 1.98f), w.M.Colored(new Color(0.86f, 0.84f, 0.78f)));
            Box(w, g, "Pillow", new Vector3(0f, 0.59f, 0.72f), new Vector3(1.02f, 0.15f, 0.42f), w.M.Colored(new Color(0.93f, 0.92f, 0.88f)));
            Box(w, g, "Blanket", new Vector3(0f, 0.56f, -0.28f), new Vector3(1.48f, 0.09f, 1.34f), blanket);
        }

        private static Color BlanketColor()
        {
            Color[] colors =
            {
                new Color(0.55f, 0.2f, 0.2f), new Color(0.22f, 0.35f, 0.52f),
                new Color(0.3f, 0.45f, 0.3f), new Color(0.62f, 0.52f, 0.32f),
                new Color(0.45f, 0.3f, 0.5f)
            };
            return colors[Random.Range(0, colors.Length)];
        }

        public static void BunkBed(WorldGenerator w, Transform parent, float x, float z, float rot)
        {
            Transform g = Group(w, parent, "BunkBed", x, z, rot);
            Material wood = w.M.Wood;
            Box(w, g, "PostL", new Vector3(-0.72f, 0.9f, 1.0f), new Vector3(0.12f, 1.8f, 0.12f), wood, true);
            Box(w, g, "PostR", new Vector3(0.72f, 0.9f, 1.0f), new Vector3(0.12f, 1.8f, 0.12f), wood, true);
            Box(w, g, "PostL2", new Vector3(-0.72f, 0.9f, -1.0f), new Vector3(0.12f, 1.8f, 0.12f), wood, true);
            Box(w, g, "PostR2", new Vector3(0.72f, 0.9f, -1.0f), new Vector3(0.12f, 1.8f, 0.12f), wood, true);
            Box(w, g, "Bottom", new Vector3(0f, 0.42f, 0f), new Vector3(1.45f, 0.14f, 2.0f), wood);
            Box(w, g, "Top", new Vector3(0f, 1.42f, 0f), new Vector3(1.45f, 0.14f, 2.0f), wood);
            Box(w, g, "BeddingLow", new Vector3(0f, 0.55f, 0f), new Vector3(1.3f, 0.12f, 1.8f), w.M.Colored(BlanketColor()));
            Box(w, g, "BeddingHigh", new Vector3(0f, 1.55f, 0f), new Vector3(1.3f, 0.12f, 1.8f), w.M.Colored(BlanketColor()));
        }

        public static void Wardrobe(WorldGenerator w, Transform parent, float x, float z, float rot)
        {
            Transform g = Group(w, parent, "Wardrobe", x, z, rot);
            Material wood = w.M.Wood;
            Box(w, g, "Body", new Vector3(0f, 1.05f, 0f), new Vector3(1.55f, 2.1f, 0.62f), wood, true);
            Box(w, g, "DoorL", new Vector3(-0.37f, 1.05f, 0.325f), new Vector3(0.7f, 1.95f, 0.04f), w.M.Colored(new Color(0.52f, 0.36f, 0.22f)));
            Box(w, g, "DoorR", new Vector3(0.37f, 1.05f, 0.325f), new Vector3(0.7f, 1.95f, 0.04f), w.M.Colored(new Color(0.52f, 0.36f, 0.22f)));
            Box(w, g, "HandleL", new Vector3(-0.05f, 1.05f, 0.36f), new Vector3(0.05f, 0.22f, 0.05f), w.M.Brass);
            Box(w, g, "HandleR", new Vector3(0.05f, 1.05f, 0.36f), new Vector3(0.05f, 0.22f, 0.05f), w.M.Brass);
            Box(w, g, "Top", new Vector3(0f, 2.14f, 0f), new Vector3(1.65f, 0.08f, 0.7f), wood);
        }

        // ------------------------------------------------------------------ гостиная

        public static void Sofa(WorldGenerator w, Transform parent, float x, float z, float rot)
        {
            Transform g = Group(w, parent, "Sofa", x, z, rot);
            Material cloth = w.M.Sofa;
            Box(w, g, "Base", new Vector3(0f, 0.26f, 0f), new Vector3(2.15f, 0.42f, 0.88f), cloth, true);
            Box(w, g, "Back", new Vector3(0f, 0.72f, -0.36f), new Vector3(2.15f, 0.72f, 0.22f), cloth, true);
            Box(w, g, "ArmL", new Vector3(-1.0f, 0.44f, 0.02f), new Vector3(0.22f, 0.62f, 0.9f), cloth);
            Box(w, g, "ArmR", new Vector3(1.0f, 0.44f, 0.02f), new Vector3(0.22f, 0.62f, 0.9f), cloth);
            Material cushion = w.M.Colored(new Color(0.36f, 0.42f, 0.53f));
            Box(w, g, "CushionL", new Vector3(-0.64f, 0.53f, 0.05f), new Vector3(0.62f, 0.14f, 0.7f), cushion);
            Box(w, g, "CushionM", new Vector3(0f, 0.53f, 0.05f), new Vector3(0.62f, 0.14f, 0.7f), cushion);
            Box(w, g, "CushionR", new Vector3(0.64f, 0.53f, 0.05f), new Vector3(0.62f, 0.14f, 0.7f), cushion);
            Box(w, g, "Pillow", new Vector3(-0.72f, 0.76f, -0.16f), new Vector3(0.42f, 0.4f, 0.16f), w.M.Rug);
        }

        public static void TV(WorldGenerator w, Transform parent, float x, float z, float rot)
        {
            Transform g = Group(w, parent, "TV", x, z, rot);
            Box(w, g, "Stand", new Vector3(0f, 0.27f, 0f), new Vector3(1.55f, 0.54f, 0.42f), w.M.Wood, true);
            Box(w, g, "StandTop", new Vector3(0f, 0.56f, 0f), new Vector3(1.62f, 0.05f, 0.46f), w.M.DarkMetal);
            Box(w, g, "Body", new Vector3(0f, 1.06f, -0.08f), new Vector3(1.38f, 0.82f, 0.09f), w.M.DarkMetal);
            Box(w, g, "Screen", new Vector3(0f, 1.06f, -0.025f), new Vector3(1.24f, 0.68f, 0.025f), w.M.Mat("tv_screen", new Color(0.08f, 0.12f, 0.18f), true));
            Box(w, g, "Bezel", new Vector3(0f, 0.62f, -0.08f), new Vector3(0.5f, 0.04f, 0.2f), w.M.DarkMetal);
        }

        public static void Rug(WorldGenerator w, Transform parent, float x, float z, float rot, float wdt = 2.7f, float dep = 1.8f)
        {
            Transform g = Group(w, parent, "Rug", x, z, rot);
            Box(w, g, "RugBase", new Vector3(0f, 0.016f, 0f), new Vector3(wdt, 0.03f, dep), w.M.Rug);
            Box(w, g, "RugTrim", new Vector3(0f, 0.021f, 0f), new Vector3(wdt * 0.78f, 0.03f, dep * 0.72f), w.M.Colored(new Color(0.66f, 0.5f, 0.34f)));
            Box(w, g, "RugInner", new Vector3(0f, 0.026f, 0f), new Vector3(wdt * 0.56f, 0.03f, dep * 0.48f), w.M.Rug);
        }

        public static void FloorLamp(WorldGenerator w, Transform parent, float x, float z, bool lit = true)
        {
            Transform g = Group(w, parent, "FloorLamp", x, z, 0f);
            w.Shape(PrimitiveType.Cylinder, "LampBase", new Vector3(0f, 0.06f, 0f), new Vector3(0.42f, 0.06f, 0.42f), w.M.DarkMetal, g, false);
            w.Shape(PrimitiveType.Cylinder, "LampPole", new Vector3(0f, 0.8f, 0f), new Vector3(0.06f, 0.78f, 0.06f), w.M.Brass, g, false);
            w.Shape(PrimitiveType.Cylinder, "LampShade", new Vector3(0f, 1.58f, 0f), new Vector3(0.52f, 0.24f, 0.52f), w.M.Lamp, g, false);
            if (lit) AddLight(g, new Vector3(0f, 1.5f, 0f), new Color(1f, 0.82f, 0.55f), 1.9f, 7.5f);
        }

        public static void Table(WorldGenerator w, Transform parent, float x, float z, float rot, float width = 1.8f, float depth = 0.95f)
        {
            Transform g = Group(w, parent, "Table", x, z, rot);
            Material wood = w.M.Wood;
            Box(w, g, "Top", new Vector3(0f, 0.76f, 0f), new Vector3(width, 0.09f, depth), wood, true);
            Box(w, g, "Apron", new Vector3(0f, 0.69f, 0f), new Vector3(width - 0.24f, 0.1f, depth - 0.22f), w.M.Colored(new Color(0.38f, 0.25f, 0.15f)));
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    Box(w, g, "Leg", new Vector3(sx * (width * 0.5f - 0.1f), 0.36f, sz * (depth * 0.5f - 0.1f)),
                        new Vector3(0.09f, 0.72f, 0.09f), wood);
        }

        public static void Chair(WorldGenerator w, Transform parent, float x, float z, float rot)
        {
            Transform g = Group(w, parent, "Chair", x, z, rot);
            Material wood = w.M.Wood;
            Box(w, g, "Seat", new Vector3(0f, 0.46f, 0f), new Vector3(0.46f, 0.07f, 0.46f), wood);
            Box(w, g, "Back", new Vector3(0f, 0.75f, -0.2f), new Vector3(0.46f, 0.55f, 0.06f), wood);
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    Box(w, g, "Leg", new Vector3(sx * 0.18f, 0.23f, sz * 0.18f), new Vector3(0.055f, 0.46f, 0.055f), wood);
        }

        public static void Bookshelf(WorldGenerator w, Transform parent, float x, float z, float rot)
        {
            Transform g = Group(w, parent, "Bookshelf", x, z, rot);
            Material wood = w.M.Wood;
            Box(w, g, "Back", new Vector3(0f, 1.0f, -0.14f), new Vector3(1.3f, 2.0f, 0.05f), wood, true);
            Box(w, g, "SideL", new Vector3(-0.63f, 1.0f, 0f), new Vector3(0.07f, 2.0f, 0.36f), wood);
            Box(w, g, "SideR", new Vector3(0.63f, 1.0f, 0f), new Vector3(0.07f, 2.0f, 0.36f), wood);
            Color[] bookColors =
            {
                new Color(0.55f, 0.2f, 0.18f), new Color(0.2f, 0.34f, 0.48f), new Color(0.3f, 0.45f, 0.25f),
                new Color(0.62f, 0.5f, 0.25f), new Color(0.42f, 0.26f, 0.45f), new Color(0.75f, 0.7f, 0.58f)
            };
            for (int shelf = 0; shelf < 4; shelf++)
            {
                float y = 0.12f + shelf * 0.5f;
                Box(w, g, "Shelf", new Vector3(0f, y, 0f), new Vector3(1.3f, 0.05f, 0.38f), wood);
                if (shelf == 3) continue;
                int books = 5 + (shelf * 3 + (shelf % 2)) % 3;
                for (int b = 0; b < books; b++)
                {
                    float bx = -0.5f + b * 0.2f + Random.Range(-0.02f, 0.02f);
                    float bh = 0.28f + Random.Range(0f, 0.1f);
                    Box(w, g, "Book", new Vector3(bx, y + 0.03f + bh * 0.5f, 0.02f),
                        new Vector3(0.11f, bh, 0.24f), w.M.Colored(bookColors[(shelf + b) % bookColors.Length]));
                }
            }
        }

        // ------------------------------------------------------------------ кухня

        public static void Kitchen(WorldGenerator w, Transform parent, float x, float z, float rot, float width = 2.8f, bool stove = true)
        {
            Transform g = Group(w, parent, "Kitchen", x, z, rot);
            Material cabinet = w.M.Colored(new Color(0.5f, 0.42f, 0.32f));
            Material top = w.M.Concrete;
            Box(w, g, "Cabinets", new Vector3(0f, 0.44f, 0f), new Vector3(width, 0.82f, 0.62f), cabinet, true);
            Box(w, g, "Counter", new Vector3(0f, 0.89f, 0.02f), new Vector3(width + 0.06f, 0.07f, 0.68f), top);
            int doors = Mathf.Max(2, Mathf.RoundToInt(width / 0.7f));
            for (int i = 0; i < doors; i++)
            {
                float dx = -width * 0.5f + (i + 0.5f) * width / doors;
                Box(w, g, "Door", new Vector3(dx, 0.44f, 0.32f), new Vector3(width / doors - 0.08f, 0.72f, 0.035f), w.M.Colored(new Color(0.56f, 0.47f, 0.36f)));
                Box(w, g, "Handle", new Vector3(dx + (i % 2 == 0 ? 1f : -1f) * (width / doors * 0.3f), 0.68f, 0.35f),
                    new Vector3(0.035f, 0.14f, 0.035f), w.M.Brass);
            }

            // Мойка.
            Box(w, g, "Sink", new Vector3(-width * 0.28f, 0.93f, 0.04f), new Vector3(0.56f, 0.04f, 0.44f), w.M.DarkMetal);
            Box(w, g, "Faucet", new Vector3(-width * 0.28f, 1.08f, -0.2f), new Vector3(0.04f, 0.28f, 0.04f), w.M.Brass);
            Box(w, g, "FaucetTop", new Vector3(-width * 0.28f, 1.21f, -0.13f), new Vector3(0.04f, 0.04f, 0.18f), w.M.Brass);

            if (stove)
            {
                float sx = width * 0.26f;
                Box(w, g, "Cooktop", new Vector3(sx, 0.935f, 0.02f), new Vector3(0.62f, 0.035f, 0.56f), w.M.DarkMetal);
                for (int bx = -1; bx <= 1; bx += 2)
                    for (int bz = -1; bz <= 1; bz += 2)
                        w.Shape(PrimitiveType.Cylinder, "Burner", new Vector3(sx + bx * 0.15f, 0.96f, 0.02f + bz * 0.14f),
                            new Vector3(0.2f, 0.02f, 0.2f), w.M.Colored(new Color(0.08f, 0.08f, 0.09f)), g, false);
            }
        }

        public static void Fridge(WorldGenerator w, Transform parent, float x, float z, float rot)
        {
            Transform g = Group(w, parent, "Fridge", x, z, rot);
            Material body = w.M.Colored(new Color(0.78f, 0.8f, 0.78f));
            Box(w, g, "Body", new Vector3(0f, 0.92f, 0f), new Vector3(0.78f, 1.84f, 0.72f), body, true);
            Box(w, g, "Split", new Vector3(0f, 1.17f, 0.365f), new Vector3(0.8f, 0.035f, 0.03f), w.M.DarkMetal);
            Box(w, g, "HandleTop", new Vector3(-0.29f, 1.45f, 0.39f), new Vector3(0.05f, 0.42f, 0.05f), w.M.Brass);
            Box(w, g, "HandleBottom", new Vector3(-0.29f, 0.9f, 0.39f), new Vector3(0.05f, 0.34f, 0.05f), w.M.Brass);
            Box(w, g, "Vent", new Vector3(0f, 0.08f, 0.37f), new Vector3(0.6f, 0.07f, 0.02f), w.M.DarkMetal);
        }

        public static void Crate(WorldGenerator w, Transform parent, float x, float z, float rot, float size = 0.72f, bool collider = true)
        {
            Transform g = Group(w, parent, "Crate", x, z, rot);
            Material wood = w.M.Wood;
            Box(w, g, "Body", new Vector3(0f, size * 0.5f, 0f), new Vector3(size, size, size), wood, collider);
            Box(w, g, "BandTop", new Vector3(0f, size - 0.04f, 0f), new Vector3(size + 0.04f, 0.08f, size + 0.04f), w.M.Colored(new Color(0.3f, 0.22f, 0.14f)));
            Box(w, g, "BandBottom", new Vector3(0f, 0.05f, 0f), new Vector3(size + 0.04f, 0.08f, size + 0.04f), w.M.Colored(new Color(0.3f, 0.22f, 0.14f)));
            Box(w, g, "Brace", new Vector3(0f, size * 0.5f, size * 0.5f + 0.01f), new Vector3(size * 0.9f, 0.07f, 0.03f), w.M.Colored(new Color(0.32f, 0.23f, 0.15f)));
        }

        public static void Barrel(WorldGenerator w, Transform parent, float x, float z, bool collider = true)
        {
            Transform g = Group(w, parent, "Barrel", x, z, 0f);
            w.Shape(PrimitiveType.Cylinder, "Body", new Vector3(0f, 0.46f, 0f), new Vector3(0.62f, 0.46f, 0.62f), w.M.Wood, g, collider);
            w.Shape(PrimitiveType.Cylinder, "HoopTop", new Vector3(0f, 0.8f, 0f), new Vector3(0.66f, 0.035f, 0.66f), w.M.DarkMetal, g, false);
            w.Shape(PrimitiveType.Cylinder, "HoopBottom", new Vector3(0f, 0.14f, 0f), new Vector3(0.66f, 0.035f, 0.66f), w.M.DarkMetal, g, false);
        }

        public static void Painting(WorldGenerator w, Transform parent, Vector3 localPos, float yaw, int variant)
        {
            Color[][] arts =
            {
                new[] { new Color(0.3f, 0.45f, 0.6f), new Color(0.75f, 0.7f, 0.5f), new Color(0.35f, 0.5f, 0.3f) },
                new[] { new Color(0.6f, 0.3f, 0.25f), new Color(0.8f, 0.65f, 0.35f), new Color(0.25f, 0.3f, 0.4f) },
                new[] { new Color(0.35f, 0.3f, 0.45f), new Color(0.7f, 0.55f, 0.65f), new Color(0.5f, 0.6f, 0.5f) }
            };
            Transform g = new GameObject("Painting").transform;
            g.SetParent(parent, false);
            g.localPosition = localPos;
            g.localRotation = Quaternion.Euler(0f, yaw, 0f);
            Box(w, g, "Frame", Vector3.zero, new Vector3(1.15f, 0.85f, 0.06f), w.M.Colored(new Color(0.25f, 0.17f, 0.1f)));
            Box(w, g, "Canvas", new Vector3(0f, 0f, 0.035f), new Vector3(0.98f, 0.68f, 0.02f), w.M.Colored(arts[variant % arts.Length][0]));
            Box(w, g, "Art1", new Vector3(-0.18f, 0.08f, 0.05f), new Vector3(0.42f, 0.36f, 0.015f), w.M.Colored(arts[variant % arts.Length][1]));
            Box(w, g, "Art2", new Vector3(0.22f, -0.12f, 0.05f), new Vector3(0.4f, 0.28f, 0.015f), w.M.Colored(arts[variant % arts.Length][2]));
        }

        public static void Plant(WorldGenerator w, Transform parent, float x, float z)
        {
            Transform g = Group(w, parent, "Plant", x, z, 0f);
            w.Shape(PrimitiveType.Cylinder, "Pot", new Vector3(0f, 0.22f, 0f), new Vector3(0.36f, 0.22f, 0.36f), w.M.Colored(new Color(0.55f, 0.32f, 0.22f)), g, false);
            w.Shape(PrimitiveType.Sphere, "Leaves", new Vector3(0f, 0.68f, 0f), new Vector3(0.62f, 0.72f, 0.62f), w.M.LeavesLight, g, false);
            w.Shape(PrimitiveType.Sphere, "Leaves2", new Vector3(0.16f, 0.52f, 0.1f), new Vector3(0.42f, 0.46f, 0.42f), w.M.Bush, g, false);
        }

        public static void Fireplace(WorldGenerator w, Transform parent, float x, float z, float rot)
        {
            Transform g = Group(w, parent, "Fireplace", x, z, rot);
            Material stone = w.M.Concrete;
            Material dark = w.M.Colored(new Color(0.18f, 0.15f, 0.14f));
            Box(w, g, "Hearth", new Vector3(0f, 0.08f, 0.1f), new Vector3(1.95f, 0.16f, 0.95f), stone, true);
            Box(w, g, "LeftPillar", new Vector3(-0.68f, 0.82f, 0f), new Vector3(0.5f, 1.32f, 0.62f), stone, true);
            Box(w, g, "RightPillar", new Vector3(0.68f, 0.82f, 0f), new Vector3(0.5f, 1.32f, 0.62f), stone, true);
            Box(w, g, "Lintel", new Vector3(0f, 1.32f, 0f), new Vector3(1.86f, 0.36f, 0.64f), stone, true);
            Box(w, g, "Chimney", new Vector3(0f, 1.8f, -0.12f), new Vector3(1.1f, 1.0f, 0.5f), stone);
            Box(w, g, "Firebox", new Vector3(0f, 0.68f, -0.1f), new Vector3(0.88f, 0.92f, 0.2f), dark);
            Box(w, g, "Embers", new Vector3(0f, 0.36f, 0.02f), new Vector3(0.68f, 0.2f, 0.36f), w.M.Mat("embers", new Color(1f, 0.45f, 0.12f), true));
            Box(w, g, "Mantel", new Vector3(0f, 1.56f, 0.08f), new Vector3(2.1f, 0.1f, 0.9f), w.M.Wood);
            AddLight(g, new Vector3(0f, 0.7f, 0.45f), new Color(1f, 0.55f, 0.25f), 2.4f, 8f);
        }
    }
}
