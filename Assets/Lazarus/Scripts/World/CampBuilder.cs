using UnityEngine;

namespace Lazarus
{
    /// <summary>
    /// Лесной лагерь у костра: палатки, верстак, место отдыха, флаг, ящики и металлолом.
    /// Спавн игрока — в паре метров южнее костра, вход с восточной тропинки.
    /// </summary>
    public static class CampBuilder
    {
        public static void Build(WorldGenerator w, Transform camp)
        {
            MaterialLibrary M = w.M;

            // Палатки.
            Tent(w, camp, new Vector3(-1.8f, 0f, -9.2f), 0f, 5.2f, 4.3f, 2.75f, M.Canvas, M.CanvasDark, new Color(0.55f, 0.2f, 0.18f));
            Tent(w, camp, new Vector3(7.4f, 0f, -8.0f), -28f, 4.1f, 3.6f, 2.25f, M.CanvasDark, M.Colored(new Color(0.28f, 0.27f, 0.2f)), new Color(0.25f, 0.35f, 0.45f));
            Tent(w, camp, new Vector3(-8.8f, 0f, -7.0f), 26f, 3.9f, 3.5f, 2.15f, M.Colored(new Color(0.42f, 0.5f, 0.36f)), M.Colored(new Color(0.32f, 0.38f, 0.27f)), new Color(0.5f, 0.42f, 0.26f));

            // Костёр с камнями, брёвнами и живым светом.
            var fire = new GameObject("Campfire").transform;
            fire.SetParent(camp, false);
            fire.localPosition = new Vector3(0f, 0f, -1.7f);

            int stones = 10;
            for (int i = 0; i < stones; i++)
            {
                float a = i * Mathf.PI * 2f / stones;
                float r = 0.98f + (i % 2) * 0.08f;
                w.Shape(PrimitiveType.Sphere, "FireStone", new Vector3(Mathf.Cos(a) * r, 0.11f, Mathf.Sin(a) * r),
                    new Vector3(0.42f, 0.26f, 0.36f), i % 2 == 0 ? M.Concrete : M.Colored(new Color(0.42f, 0.42f, 0.4f)), fire, false)
                    .transform.localRotation = Quaternion.Euler(0f, i * 37f, 0f);
            }

            Material embers = M.Mat("embers", new Color(1f, 0.45f, 0.12f), true);
            w.Shape(PrimitiveType.Cylinder, "AshBed", new Vector3(0f, 0.045f, 0f), new Vector3(1.45f, 0.045f, 1.45f),
                M.Colored(new Color(0.14f, 0.12f, 0.11f)), fire, false);
            w.Prim("Embers", new Vector3(0f, 0.1f, 0f), new Vector3(0.95f, 0.05f, 0.95f), embers, fire, false);

            for (int i = 0; i < 5; i++)
            {
                float a = i * 72f + 15f;
                w.ShapeEuler(PrimitiveType.Cylinder, "FireLog",
                    new Vector3(Mathf.Sin(a * Mathf.Deg2Rad) * 0.28f, 0.25f, Mathf.Cos(a * Mathf.Deg2Rad) * 0.28f),
                    new Vector3(0.2f, 0.55f, 0.2f), new Vector3(62f, a, 0f), i % 2 == 0 ? M.TreeTrunk : M.Colored(new Color(0.22f, 0.15f, 0.1f)), fire, false);
            }

            Material flameOrange = M.Mat("flame_orange", new Color(1f, 0.5f, 0.12f), true);
            Material flameYellow = M.Mat("flame_yellow", new Color(1f, 0.82f, 0.3f), true);
            WorldMeshes.Cone("FlameCore", new Vector3(0.02f, 0.24f, 0.02f), 0.38f, 1.05f, flameOrange, fire);
            WorldMeshes.Cone("FlameMid", new Vector3(-0.16f, 0.26f, 0.1f), 0.25f, 0.78f, flameYellow, fire).transform.localRotation = Quaternion.Euler(8f, 40f, -10f);
            WorldMeshes.Cone("FlameSide", new Vector3(0.2f, 0.24f, -0.08f), 0.22f, 0.66f, flameOrange, fire).transform.localRotation = Quaternion.Euler(-12f, 10f, 12f);
            w.Shape(PrimitiveType.Sphere, "FlameTip", new Vector3(0.08f, 0.95f, 0.02f), new Vector3(0.18f, 0.3f, 0.18f), flameYellow, fire, false);

            var lightGo = new GameObject("FireLight");
            lightGo.transform.SetParent(fire, false);
            lightGo.transform.localPosition = new Vector3(0f, 1.15f, 0f);
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.62f, 0.3f);
            light.intensity = 3.6f;
            light.range = 17f;
            light.shadows = LightShadows.None;
            var flicker = lightGo.AddComponent<CampfireFlicker>();
            flicker.target = light;
            flicker.baseIntensity = 3.3f;
            flicker.amplitude = 0.65f;

            // Брёвна-скамейки вокруг костра.
            LogSeat(w, camp, new Vector3(-2.7f, 0f, -1.2f), 8f, 2.5f);
            LogSeat(w, camp, new Vector3(2.7f, 0f, -1.9f), -12f, 2.4f);
            LogSeat(w, camp, new Vector3(-0.2f, 0f, 1.25f), 90f, 1.9f);

            // Место отдыха: «перекантоваться» — подлечиться и начать волну раньше.
            var restGo = new GameObject("RestSpot");
            restGo.transform.SetParent(camp, false);
            restGo.transform.localPosition = new Vector3(0.9f, 0.1f, 0.85f);
            restGo.AddComponent<RestSpot>();

            Workbench(w, camp, new Vector3(-6.0f, 0f, -2.2f), 52f);
            WorkbenchProps(w, camp, new Vector3(5.1f, 0f, 2.7f), 14f);

            // Флаг лагеря.
            var flag = new GameObject("CampFlag").transform;
            flag.SetParent(camp, false);
            flag.localPosition = new Vector3(-10.2f, 0f, 3.2f);
            w.Shape(PrimitiveType.Cylinder, "FlagPole", new Vector3(0f, 4.1f, 0f), new Vector3(0.16f, 4.1f, 0.16f), M.DarkMetal, flag, true);
            w.Shape(PrimitiveType.Sphere, "FlagTop", new Vector3(0f, 8.25f, 0f), Vector3.one * 0.26f, M.Brass, flag, false);
            w.Shape(PrimitiveType.Cylinder, "FlagBase", new Vector3(0f, 0.15f, 0f), new Vector3(0.6f, 0.15f, 0.6f), M.Concrete, flag, false);
            Material flagRed = M.Colored(new Color(0.68f, 0.2f, 0.16f));
            Material flagCream = M.Colored(new Color(0.86f, 0.8f, 0.62f));
            w.PrimEuler("FlagCloth", new Vector3(1.1f, 7.25f, 0.04f), new Vector3(2.1f, 0.95f, 0.05f), new Vector3(0f, 0f, -5f), flagRed, flag, false);
            w.PrimEuler("FlagStripe", new Vector3(1.1f, 7.25f, 0.07f), new Vector3(2.1f, 0.24f, 0.03f), new Vector3(0f, 0f, -5f), flagCream, flag, false);
            w.Shape(PrimitiveType.Sphere, "FlagEmblem", new Vector3(1.0f, 7.42f, 0.1f), new Vector3(0.32f, 0.32f, 0.05f), flagCream, flag, false);

            // Припасы и лом.
            ScrapPickup.Create(camp.TransformPoint(new Vector3(-4.75f, 0.03f, -0.9f)), 12);
            ScrapPickup.Create(camp.TransformPoint(new Vector3(4.1f, 0.03f, -3.4f)), 10);
            ScrapPickup.Create(camp.TransformPoint(new Vector3(9.6f, 0.03f, -5.3f)), 8);

            // Фонарь у входа в лагерь.
            LanternPost(w, camp, new Vector3(6.4f, 0f, 2.2f), true);
            LanternPost(w, camp, new Vector3(-3.4f, 0f, -5.4f), false);

            // Поленница у главной палатки.
            for (int i = 0; i < 7; i++)
            {
                float x = 2.05f + (i % 4) * 0.26f;
                float y = 0.15f + (i / 4) * 0.26f + (i % 4) * 0.02f;
                w.ShapeEuler(PrimitiveType.Cylinder, "Firewood", new Vector3(x, y, -8.2f),
                    new Vector3(0.22f, 0.5f, 0.22f), new Vector3(0f, 0f, 90f), M.TreeTrunk, camp, false);
            }
        }

        private static void Tent(WorldGenerator w, Transform parent, Vector3 localPos, float yaw,
            float width, float depth, float height, Material canvas, Material canvasDark, Color bedColor)
        {
            var tent = new GameObject("Tent").transform;
            tent.SetParent(parent, false);
            tent.localPosition = localPos;
            tent.localRotation = Quaternion.Euler(0f, yaw, 0f);

            float half = width * 0.5f;
            float angle = Mathf.Atan2(height, half) * Mathf.Rad2Deg;
            float slope = Mathf.Sqrt(half * half + height * height);
            Material pole = w.M.Wood;

            // Полог-подстилка и двухскатный тент.
            w.Prim("TentFloor", new Vector3(0f, 0.035f, 0f), new Vector3(width, 0.07f, depth), canvasDark, tent, false);
            for (int side = -1; side <= 1; side += 2)
            {
                w.PrimEuler("CanvasSlope", new Vector3(side * half * 0.5f, height * 0.5f, 0f),
                    new Vector3(slope + 0.12f, 0.07f, depth + 0.28f), new Vector3(0f, 0f, -side * angle), canvas, tent, false);
            }

            // Задняя стенка-фронтон.
            WorldMeshes.Gable("TentBack", tent, new Vector3(0f, 0.02f, -depth * 0.5f + 0.06f),
                0.1f, height * 0.98f, width, canvasDark, 90f);

            // Коньковый шест и А-образные стойки входа.
            w.ShapeEuler(PrimitiveType.Cylinder, "RidgePole", new Vector3(0f, height + 0.05f, 0f),
                new Vector3(0.09f, (depth + 0.7f) * 0.5f, 0.09f), new Vector3(90f, 0f, 0f), pole, tent, false);

            float zFront = depth * 0.5f;
            float poleLen = Mathf.Sqrt(half * half + height * height);
            float poleTilt = Mathf.Atan2(half, height) * Mathf.Rad2Deg;
            for (int side = -1; side <= 1; side += 2)
            {
                w.ShapeEuler(PrimitiveType.Cylinder, "FrontPole", new Vector3(side * half * 0.5f, height * 0.5f, zFront),
                    new Vector3(0.085f, poleLen * 0.5f, 0.085f), new Vector3(0f, 0f, side * poleTilt), pole, tent, false);

                // Откинутые в стороны полотнища входа.
                w.PrimEuler("TentFlap", new Vector3(side * half * 0.62f, height * 0.43f, zFront + 0.18f),
                    new Vector3(half * 0.6f, height * 0.82f, 0.06f), new Vector3(0f, side * 28f, side * -4f), canvas, tent, false);

                // Верёвка от конька к колышку.
                if (side < 0)
                {
                    Vector3 peg = new Vector3(side * (half + 0.55f), 0.06f, zFront + 0.75f);
                    Vector3 ridgePoint = new Vector3(0f, height + 0.05f, zFront + 0.45f);
                    Vector3 mid = (peg + ridgePoint) * 0.5f;
                    Vector3 delta = ridgePoint - peg;
                    float len = delta.magnitude;
                    float tilt = Mathf.Atan2(-delta.x, delta.y) * Mathf.Rad2Deg;
                    float pitch = Mathf.Atan2(delta.z, Mathf.Sqrt(delta.x * delta.x + delta.y * delta.y)) * Mathf.Rad2Deg;
                    w.ShapeEuler(PrimitiveType.Cylinder, "GuyRope", mid, new Vector3(0.025f, len * 0.5f, 0.025f),
                        new Vector3(pitch, 0f, tilt), w.M.CanvasDark, tent, false);
                    w.Prim("TentPeg", peg, new Vector3(0.07f, 0.24f, 0.07f), pole, tent, false);
                }
            }

            // Внутри: спальник, подушка, рюкзак и фонарь.
            w.Prim("Bedroll", new Vector3(-half * 0.32f, 0.11f, -depth * 0.08f), new Vector3(1.05f, 0.12f, depth * 0.58f),
                w.M.Colored(bedColor), tent, false);
            w.Prim("BedrollPillow", new Vector3(-half * 0.32f, 0.2f, -depth * 0.08f + depth * 0.2f), new Vector3(0.72f, 0.12f, 0.36f),
                w.M.Colored(new Color(0.86f, 0.83f, 0.74f)), tent, false);
            w.Prim("TentCrate", new Vector3(half * 0.38f, 0.3f, -depth * 0.22f), new Vector3(0.62f, 0.52f, 0.62f), w.M.Wood, tent, false);
            w.Prim("TentCrateLid", new Vector3(half * 0.38f, 0.58f, -depth * 0.22f), new Vector3(0.68f, 0.07f, 0.68f), w.M.Colored(new Color(0.3f, 0.21f, 0.13f)), tent, false);
        }

        private static void LogSeat(WorldGenerator w, Transform parent, Vector3 localPos, float yaw, float length)
        {
            var seat = w.ShapeEuler(PrimitiveType.Cylinder, "LogSeat", localPos + new Vector3(0f, 0.29f, 0f),
                new Vector3(0.56f, length * 0.5f, 0.56f), new Vector3(0f, 0f, 90f), w.M.TreeTrunk, parent, true);
            seat.transform.localRotation = Quaternion.Euler(0f, yaw, 90f);
            w.PrimEuler("LogCut", localPos + new Vector3(0f, 0.0f, 0f), Vector3.one * 0.01f, Vector3.zero, w.M.Wood, parent, false).SetActive(false);
        }

        private static void Workbench(WorldGenerator w, Transform parent, Vector3 localPos, float yaw)
        {
            MaterialLibrary M = w.M;
            var bench = new GameObject("Workbench").transform;
            bench.SetParent(parent, false);
            bench.localPosition = localPos;
            bench.localRotation = Quaternion.Euler(0f, yaw, 0f);

            // Верстак: массивная столешница, ножки, полка.
            w.Prim("BenchTop", new Vector3(0f, 0.94f, 0f), new Vector3(3.0f, 0.14f, 1.08f), M.Colored(new Color(0.42f, 0.3f, 0.19f)), bench, true);
            w.Prim("BenchEdge", new Vector3(0f, 0.86f, 0.46f), new Vector3(3.08f, 0.12f, 0.16f), M.DarkMetal, bench, false);
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    w.Prim("BenchLeg", new Vector3(sx * 1.35f, 0.44f, sz * 0.4f), new Vector3(0.17f, 0.88f, 0.17f), M.Wood, bench, true);
            w.Prim("BenchShelf", new Vector3(0f, 0.3f, 0f), new Vector3(2.7f, 0.08f, 0.72f), M.Colored(new Color(0.35f, 0.25f, 0.16f)), bench, false);

            // Щит с инструментами.
            w.Prim("ToolBoard", new Vector3(0f, 1.95f, -0.44f), new Vector3(3.0f, 1.3f, 0.09f), M.Colored(new Color(0.32f, 0.26f, 0.19f)), bench, false);
            w.Prim("ToolBoardFrameL", new Vector3(-1.53f, 1.95f, -0.42f), new Vector3(0.1f, 1.46f, 0.14f), M.Wood, bench, false);
            w.Prim("ToolBoardFrameR", new Vector3(1.53f, 1.95f, -0.42f), new Vector3(0.1f, 1.46f, 0.14f), M.Wood, bench, false);
            w.Prim("ToolBoardFrameT", new Vector3(0f, 2.68f, -0.42f), new Vector3(3.16f, 0.12f, 0.14f), M.Wood, bench, false);

            // Развешенные инструменты: молоток, пила, ключи, отвёртки.
            w.Prim("HammerHandle", new Vector3(-1.05f, 2.15f, -0.36f), new Vector3(0.07f, 0.62f, 0.06f), M.Wood, bench, false);
            w.Prim("HammerHead", new Vector3(-1.05f, 2.44f, -0.35f), new Vector3(0.34f, 0.14f, 0.12f), M.DarkMetal, bench, false);
            w.Prim("SawBlade", new Vector3(-0.45f, 2.05f, -0.37f), new Vector3(0.62f, 0.24f, 0.03f), M.Colored(new Color(0.62f, 0.64f, 0.66f)), bench, false);
            w.Prim("SawHandle", new Vector3(-0.84f, 2.05f, -0.36f), new Vector3(0.22f, 0.34f, 0.1f), M.Wood, bench, false);
            w.Prim("Wrench", new Vector3(0.15f, 2.15f, -0.36f), new Vector3(0.1f, 0.56f, 0.06f), M.Brass, bench, false);
            w.Prim("WrenchJaw", new Vector3(0.15f, 2.42f, -0.36f), new Vector3(0.26f, 0.14f, 0.07f), M.Brass, bench, false);
            for (int i = 0; i < 3; i++)
            {
                w.Prim("Screwdriver", new Vector3(0.62f + i * 0.17f, 2.12f, -0.36f), new Vector3(0.05f, 0.46f, 0.05f), M.Colored(new Color(0.75f, 0.3f, 0.2f)), bench, false);
                w.Prim("ScrewdriverTip", new Vector3(0.62f + i * 0.17f, 1.86f, -0.36f), new Vector3(0.03f, 0.12f, 0.03f), M.DarkMetal, bench, false);
            }
            w.Prim("PliersL", new Vector3(1.12f, 2.08f, -0.36f), new Vector3(0.045f, 0.42f, 0.05f), M.DarkMetal, bench, false).transform.localRotation = Quaternion.Euler(0f, 0f, 14f);
            w.Prim("PliersR", new Vector3(1.2f, 2.08f, -0.36f), new Vector3(0.045f, 0.42f, 0.05f), M.DarkMetal, bench, false).transform.localRotation = Quaternion.Euler(0f, 0f, -14f);

            // Тиски, наковальня, банка с гвоздями, керосиновая лампа.
            w.Prim("ViseBase", new Vector3(1.05f, 1.06f, 0.18f), new Vector3(0.36f, 0.12f, 0.3f), M.DarkMetal, bench, false);
            w.Prim("ViseJaw1", new Vector3(0.95f, 1.2f, 0.18f), new Vector3(0.13f, 0.22f, 0.32f), M.DarkMetal, bench, false);
            w.Prim("ViseJaw2", new Vector3(1.17f, 1.2f, 0.18f), new Vector3(0.13f, 0.22f, 0.32f), M.Colored(new Color(0.3f, 0.32f, 0.34f)), bench, false);
            w.ShapeEuler(PrimitiveType.Cylinder, "ViseScrew", new Vector3(1.0f, 1.16f, 0.18f), new Vector3(0.07f, 0.2f, 0.07f), new Vector3(0f, 0f, 90f), M.Brass, bench, false);
            w.Prim("AnvilBase", new Vector3(-0.85f, 1.07f, 0.12f), new Vector3(0.5f, 0.14f, 0.34f), M.DarkMetal, bench, false);
            w.Prim("AnvilTop", new Vector3(-0.88f, 1.25f, 0.12f), new Vector3(0.66f, 0.22f, 0.26f), M.Colored(new Color(0.2f, 0.21f, 0.23f)), bench, false);
            w.Prim("AnvilHorn", new Vector3(-1.31f, 1.26f, 0.12f), new Vector3(0.32f, 0.12f, 0.16f), M.Colored(new Color(0.2f, 0.21f, 0.23f)), bench, false);
            w.Shape(PrimitiveType.Cylinder, "NailJar", new Vector3(-0.2f, 1.08f, 0.26f), new Vector3(0.2f, 0.16f, 0.2f), M.Glass, bench, false);
            w.Shape(PrimitiveType.Sphere, "Nails", new Vector3(-0.2f, 1.17f, 0.26f), new Vector3(0.17f, 0.12f, 0.17f), M.Brass, bench, false);

            w.Prim("LanternBase", new Vector3(-0.32f, 1.06f, -0.15f), new Vector3(0.24f, 0.1f, 0.24f), M.DarkMetal, bench, false);
            w.Prim("LanternGlass", new Vector3(-0.32f, 1.25f, -0.15f), new Vector3(0.2f, 0.3f, 0.2f), M.Lamp, bench, false);
            w.Prim("LanternTop", new Vector3(-0.32f, 1.45f, -0.15f), new Vector3(0.26f, 0.08f, 0.26f), M.DarkMetal, bench, false);
            var lanternLight = new GameObject("LanternLight").transform;
            lanternLight.SetParent(bench, false);
            lanternLight.localPosition = new Vector3(-0.32f, 1.4f, -0.08f);
            var l = lanternLight.gameObject.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = new Color(1f, 0.78f, 0.46f);
            l.intensity = 1.9f;
            l.range = 8.5f;
            l.shadows = LightShadows.None;

            // Точка взаимодействия E.
            var stationGo = new GameObject("WorkbenchStation");
            stationGo.transform.SetParent(bench, false);
            stationGo.transform.localPosition = new Vector3(0f, 0.95f, 0.25f);
            stationGo.AddComponent<WorkbenchStation>();

            // Коробка с патронами на столе.
            w.Prim("CampAmmoBox", new Vector3(-1.15f, 1.08f, -0.18f), new Vector3(0.44f, 0.16f, 0.3f), M.Wood, bench, false);
            WeaponPickup.Create(bench.TransformPoint(new Vector3(-1.15f, 1.17f, -0.18f)), WeaponDatabase.ById("pistol"), true, 12);

            // Ящик и бочка рядом с верстаком.
            HouseFurniture.Crate(w, parent, -4.05f, -0.55f, 24f, 0.78f);
            HouseFurniture.Crate(w, parent, -3.35f, 0.25f, -8f, 0.6f);
            HouseFurniture.Barrel(w, parent, -4.35f, 0.65f, true);
        }

        private static void WorkbenchProps(WorldGenerator w, Transform parent, Vector3 localPos, float yaw)
        {
            MaterialLibrary M = w.M;
            var props = new GameObject("CampCrates").transform;
            props.SetParent(parent, false);
            props.localPosition = localPos;
            props.localRotation = Quaternion.Euler(0f, yaw, 0f);

            w.Prim("SupplyCrate", new Vector3(0f, 0.45f, 0f), new Vector3(1.15f, 0.78f, 0.78f), M.Wood, props, true);
            w.Prim("SupplyCrateBand", new Vector3(0f, 0.45f, 0f), new Vector3(1.19f, 0.14f, 0.82f), M.DarkMetal, props, false);
            w.Prim("SupplyCrate2", new Vector3(0.08f, 1.1f, 0.04f), new Vector3(0.82f, 0.52f, 0.62f), M.Colored(new Color(0.38f, 0.4f, 0.3f)), props, false);
            w.Prim("SupplyStripe", new Vector3(0.08f, 1.1f, 0.36f), new Vector3(0.66f, 0.14f, 0.03f), M.Colored(new Color(0.85f, 0.72f, 0.3f)), props, false);
            w.Prim("WaterJug", new Vector3(0.75f, 0.24f, 0.18f), new Vector3(0.34f, 0.48f, 0.34f), M.Colored(new Color(0.2f, 0.4f, 0.58f)), props, false);
            w.Prim("WaterJugCap", new Vector3(0.75f, 0.52f, 0.18f), new Vector3(0.14f, 0.1f, 0.14f), M.Colored(new Color(0.9f, 0.82f, 0.3f)), props, false);
        }

        private static void LanternPost(WorldGenerator w, Transform parent, Vector3 localPos, bool withLight)
        {
            var post = new GameObject("LanternPost").transform;
            post.SetParent(parent, false);
            post.localPosition = localPos;

            w.Shape(PrimitiveType.Cylinder, "Post", new Vector3(0f, 1.25f, 0f), new Vector3(0.14f, 1.25f, 0.14f), w.M.Wood, post, true);
            w.Prim("Arm", new Vector3(0.22f, 2.45f, 0f), new Vector3(0.56f, 0.08f, 0.08f), w.M.DarkMetal, post, false);
            w.Prim("LanternCap", new Vector3(0.48f, 2.3f, 0f), new Vector3(0.26f, 0.07f, 0.26f), w.M.DarkMetal, post, false);
            w.Prim("LanternGlass", new Vector3(0.48f, 2.08f, 0f), new Vector3(0.2f, 0.34f, 0.2f), w.M.Lamp, post, false);
            w.Prim("LanternBottom", new Vector3(0.48f, 1.88f, 0f), new Vector3(0.26f, 0.06f, 0.26f), w.M.DarkMetal, post, false);

            if (withLight)
            {
                var lightGo = new GameObject("LanternLight");
                lightGo.transform.SetParent(post, false);
                lightGo.transform.localPosition = new Vector3(0.48f, 2.05f, 0f);
                var l = lightGo.AddComponent<Light>();
                l.type = LightType.Point;
                l.color = new Color(1f, 0.78f, 0.46f);
                l.intensity = 1.8f;
                l.range = 9f;
                l.shadows = LightShadows.None;
            }
        }
    }

    /// <summary>Лёгкое мерцание огня костра.</summary>
    public class CampfireFlicker : MonoBehaviour
    {
        public Light target;
        public float baseIntensity = 3.3f;
        public float amplitude = 0.6f;
        private float seed;

        private void Start()
        {
            seed = Random.Range(0f, 30f);
            if (target == null) target = GetComponent<Light>();
        }

        private void Update()
        {
            if (target == null) return;
            float n = Mathf.PerlinNoise(Time.time * 5.5f, seed) * 2f - 1f;
            float n2 = Mathf.Sin(Time.time * 13.7f + seed) * 0.25f;
            target.intensity = baseIntensity + (n + n2) * amplitude;
        }
    }
}
