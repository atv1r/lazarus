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

            TraderStall(w, camp, WorldLayout.CampTraderStall, WorldLayout.CampTraderStallYaw);
            ClothingStall(w, camp, WorldLayout.CampClothingStall, WorldLayout.CampTraderStallYaw);
            WorkbenchProps(w, camp, new Vector3(5.1f, 0f, 2.7f), 14f);

            // Флаг лагеря.
            var flag = new GameObject("CampFlag").transform;
            flag.SetParent(camp, false);
            flag.localPosition = new Vector3(-12.8f, 0f, -1.8f);
            w.Shape(PrimitiveType.Cylinder, "FlagPole", new Vector3(0f, 4.1f, 0f), new Vector3(0.16f, 4.1f, 0.16f), M.DarkMetal, flag, true);
            w.Shape(PrimitiveType.Sphere, "FlagTop", new Vector3(0f, 8.25f, 0f), Vector3.one * 0.26f, M.Brass, flag, false);
            w.Shape(PrimitiveType.Cylinder, "FlagBase", new Vector3(0f, 0.15f, 0f), new Vector3(0.6f, 0.15f, 0.6f), M.Concrete, flag, false);
            Material flagRed = M.Colored(new Color(0.68f, 0.2f, 0.16f));
            Material flagCream = M.Colored(new Color(0.86f, 0.8f, 0.62f));
            w.PrimEuler("FlagCloth", new Vector3(1.1f, 7.25f, 0.04f), new Vector3(2.1f, 0.95f, 0.05f), new Vector3(0f, 0f, -5f), flagRed, flag, false);
            w.PrimEuler("FlagStripe", new Vector3(1.1f, 7.25f, 0.07f), new Vector3(2.1f, 0.24f, 0.03f), new Vector3(0f, 0f, -5f), flagCream, flag, false);
            w.Shape(PrimitiveType.Sphere, "FlagEmblem", new Vector3(1.0f, 7.42f, 0.1f), new Vector3(0.32f, 0.32f, 0.05f), flagCream, flag, false);

            // Припасы и лом.
            ScrapPickup.Create(camp.TransformPoint(new Vector3(4.0f, 0.03f, 2.1f)), 12);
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

        private static void TraderStall(WorldGenerator w, Transform parent, Vector3 localPos, float yaw)
        {
            MaterialLibrary M = w.M;
            Color woodBody = new Color(0.36f, 0.24f, 0.14f);
            Color woodDark = new Color(0.23f, 0.15f, 0.09f);
            Color woodTop = new Color(0.5f, 0.36f, 0.2f);
            Color signCream = new Color(0.85f, 0.79f, 0.62f);
            Material plankA = M.Colored(woodBody);
            Material plankB = M.Colored(new Color(0.3f, 0.2f, 0.12f));
            Material plankDark = M.Colored(woodDark);
            Material counterTop = M.Colored(woodTop);
            Material awningRed = M.Colored(new Color(0.62f, 0.2f, 0.16f));
            Material awningCream = M.Colored(new Color(0.84f, 0.78f, 0.6f));
            Material cream = M.Colored(signCream);
            Material metal = M.DarkMetal;
            Material shade = M.Colored(new Color(0.28f, 0.36f, 0.32f));

            var stall = new GameObject("TraderStall").transform;
            stall.SetParent(parent, false);
            stall.localPosition = localPos;
            stall.localRotation = Quaternion.Euler(0f, yaw, 0f);

            // ---------- Прилавок ----------
            w.Prim("CounterBody", new Vector3(0f, 0.5f, 0.55f), new Vector3(3.6f, 1.0f, 0.6f), plankA, stall, true);
            for (int i = 0; i < 8; i++)
            {
                float x = -1.54f + i * 0.44f;
                w.Prim("CounterPlank" + i, new Vector3(x, 0.5f, 0.858f), new Vector3(0.42f, 0.96f, 0.04f),
                    i % 2 == 0 ? plankA : plankB, stall, false);
            }
            w.Prim("CounterKick", new Vector3(0f, 0.07f, 0.885f), new Vector3(3.72f, 0.14f, 0.05f), plankDark, stall, false);
            w.Prim("CounterTop", new Vector3(0f, 1.05f, 0.55f), new Vector3(3.9f, 0.1f, 0.9f), counterTop, stall, false);
            w.Prim("CounterTopEdge", new Vector3(0f, 1.0f, 1.0f), new Vector3(3.94f, 0.06f, 0.06f), M.Brass, stall, false);
            w.Prim("CounterTopBack", new Vector3(0f, 1.0f, 0.1f), new Vector3(3.94f, 0.06f, 0.05f), plankDark, stall, false);
            // Пара раскрытых ящиков под прилавком для фактуры.
            w.Prim("CounterDrawerA", new Vector3(-1.1f, 0.62f, 0.865f), new Vector3(0.86f, 0.26f, 0.035f), counterTop, stall, false);
            w.Prim("CounterDrawerB", new Vector3(0.9f, 0.62f, 0.865f), new Vector3(0.86f, 0.26f, 0.035f), counterTop, stall, false);
            w.Prim("DrawerHandleA", new Vector3(-1.1f, 0.62f, 0.895f), new Vector3(0.22f, 0.035f, 0.03f), M.Brass, stall, false);
            w.Prim("DrawerHandleB", new Vector3(0.9f, 0.62f, 0.895f), new Vector3(0.22f, 0.035f, 0.03f), M.Brass, stall, false);

            // ---------- Задняя стенка, боковины и стойки ----------
            w.Prim("BackWall", new Vector3(0f, 1.18f, -0.95f), new Vector3(3.8f, 2.36f, 0.1f), plankA, stall, true);
            w.Prim("BackWallPlankA", new Vector3(-1.1f, 1.2f, -0.895f), new Vector3(0.6f, 2.1f, 0.03f), plankB, stall, false);
            w.Prim("BackWallPlankB", new Vector3(1.1f, 1.2f, -0.895f), new Vector3(0.6f, 2.1f, 0.03f), plankB, stall, false);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 1.86f;
                w.Prim("SideWall", new Vector3(x, 1.18f, -0.05f), new Vector3(0.08f, 2.36f, 1.85f), plankB, stall, false);
                w.Prim("SidePanelLow", new Vector3(x, 0.55f, 0.05f), new Vector3(0.12f, 1.0f, 1.7f), plankA, stall, false);
                w.Prim("FrontPost", new Vector3(side * 1.86f, 1.28f, 0.88f), new Vector3(0.11f, 2.56f, 0.11f), plankDark, stall, false);
                w.Prim("FrontPostBase", new Vector3(side * 1.86f, 0.42f, 0.88f), new Vector3(0.2f, 0.84f, 0.2f), plankA, stall, false);
                w.Prim("FrontPostCap", new Vector3(side * 1.86f, 2.56f, 0.88f), new Vector3(0.17f, 0.08f, 0.17f), M.Brass, stall, false);
                // Косынка-подпорка под крышей.
                w.PrimEuler("PostBrace", new Vector3(side * 1.76f, 2.28f, 0.58f), new Vector3(0.07f, 0.82f, 0.07f),
                    new Vector3(-46f, 0f, 0f), plankDark, stall, false);
            }

            // ---------- Крыша-навес в красно-кремовую полоску ----------
            var roof = new GameObject("Awning").transform;
            roof.SetParent(stall, false);
            roof.localPosition = new Vector3(0f, 2.62f, 0.02f);
            roof.localRotation = Quaternion.Euler(11f, 0f, 0f);
            w.Prim("RoofDeck", new Vector3(0f, 0f, 0f), new Vector3(4.32f, 0.08f, 2.7f), plankDark, roof, false);
            const int stripes = 12;
            float stripeW = 4.3f / stripes;
            for (int i = 0; i < stripes; i++)
            {
                float x = -2.15f + stripeW * (i + 0.5f);
                Material mat = i % 2 == 0 ? awningRed : awningCream;
                w.Prim("AwningStripe" + i, new Vector3(x, 0.06f, 0f), new Vector3(stripeW, 0.025f, 2.72f), mat, roof, false);
                // Свисающий зубчатый край навеса.
                w.Prim("AwningValance" + i, new Vector3(x, -0.12f + (i % 2 == 0 ? 0f : 0.03f), 1.37f),
                    new Vector3(stripeW, 0.26f, 0.035f), mat, roof, false);
                w.Prim("AwningValanceTip" + i, new Vector3(x, -0.28f, 1.37f), new Vector3(stripeW * 0.55f, 0.08f, 0.035f), mat, roof, false);
            }
            w.Prim("RoofRidge", new Vector3(0f, 0.12f, -1.3f), new Vector3(4.4f, 0.12f, 0.16f), plankDark, roof, false);

            // ---------- Вывеска над прилавком ----------
            w.Prim("SignBoard", new Vector3(0f, 2.14f, 0.93f), new Vector3(2.5f, 0.46f, 0.07f), plankDark, stall, false);
            w.Prim("SignPanel", new Vector3(0f, 2.14f, 0.97f), new Vector3(2.34f, 0.33f, 0.03f), cream, stall, false);
            w.Prim("SignTrimT", new Vector3(0f, 2.39f, 0.965f), new Vector3(2.56f, 0.05f, 0.09f), M.Brass, stall, false);
            w.Prim("SignTrimB", new Vector3(0f, 1.89f, 0.965f), new Vector3(2.56f, 0.05f, 0.09f), M.Brass, stall, false);
            // Эмблема: три «мазка краски» (скины) и золотая монета.
            Color[] swatches = { new Color(0.24f, 0.78f, 0.95f), new Color(0.92f, 0.26f, 0.18f), new Color(0.96f, 0.74f, 0.2f) };
            for (int i = 0; i < 3; i++)
            {
                w.Prim("SignSwatch" + i, new Vector3(-0.72f + i * 0.36f, 2.14f, 0.99f), new Vector3(0.3f, 0.2f, 0.025f),
                    M.Colored(swatches[i]), stall, false);
                w.Prim("SignSwatchEdge" + i, new Vector3(-0.72f + i * 0.36f, 2.03f, 0.99f), new Vector3(0.3f, 0.03f, 0.025f),
                    plankDark, stall, false);
            }
            w.Prim("SignCrossH", new Vector3(0.62f, 2.15f, 0.99f), new Vector3(0.34f, 0.06f, 0.025f), plankDark, stall, false);
            w.Prim("SignCrossV", new Vector3(0.62f, 2.15f, 0.99f), new Vector3(0.06f, 0.22f, 0.025f), plankDark, stall, false);
            w.PrimEuler("SignWrench", new Vector3(0.9f, 2.15f, 0.99f), new Vector3(0.07f, 0.26f, 0.025f),
                new Vector3(0f, 0f, -30f), plankDark, stall, false);
            w.PrimEuler("SignWrenchHead", new Vector3(0.99f, 2.25f, 0.99f), new Vector3(0.15f, 0.08f, 0.025f),
                new Vector3(0f, 0f, -30f), plankDark, stall, false);

            // ---------- Полки с товаром на задней стенке ----------
            for (int shelf = 0; shelf < 2; shelf++)
            {
                float y = 1.42f + shelf * 0.52f;
                w.Prim("Shelf" + shelf, new Vector3(0f, y, -0.78f), new Vector3(3.5f, 0.06f, 0.28f), counterTop, stall, false);
                w.Prim("ShelfLip" + shelf, new Vector3(0f, y + 0.05f, -0.64f), new Vector3(3.5f, 0.035f, 0.04f), M.Brass, stall, false);
                for (int i = 0; i < 5; i++)
                {
                    float x = -1.45f + i * 0.72f;
                    if (i % 2 == 0)
                    {
                        // Банка с краской для скинов.
                        Material can = M.Colored(swatches[(i + shelf) % 3]);
                        w.Shape(PrimitiveType.Cylinder, "PaintCan" + shelf + i, new Vector3(x, y + 0.14f, -0.78f),
                            new Vector3(0.17f, 0.09f, 0.17f), can, stall, false);
                        w.Shape(PrimitiveType.Cylinder, "PaintCanLid" + shelf + i, new Vector3(x, y + 0.235f, -0.78f),
                            new Vector3(0.185f, 0.015f, 0.185f), metal, stall, false);
                        w.Prim("PaintCanLabel" + shelf + i, new Vector3(x, y + 0.14f, -0.685f),
                            new Vector3(0.1f, 0.07f, 0.01f), cream, stall, false);
                    }
                    else
                    {
                        // Коробка с патронами/запчастями.
                        w.Prim("ShelfCrate" + shelf + i, new Vector3(x, y + 0.12f, -0.78f),
                            new Vector3(0.46f, 0.24f, 0.2f), i == 1 ? shade : plankB, stall, false);
                        w.Prim("ShelfCrateBand" + shelf + i, new Vector3(x, y + 0.12f, -0.675f),
                            new Vector3(0.46f, 0.06f, 0.02f), M.Brass, stall, false);
                    }
                }
            }
            // Гирлянда флажков-образцов скинов под навесом.
            for (int i = 0; i < 7; i++)
            {
                float x = -1.8f + i * 0.6f;
                Material flag = M.Colored(swatches[i % 3]);
                w.PrimEuler("SkinChip" + i, new Vector3(x, 2.42f, 0.2f), new Vector3(0.24f, 0.18f, 0.02f),
                    new Vector3(0f, 0f, (i % 2 == 0 ? 4f : -4f)), flag, stall, false);
            }

            // ---------- Товар на прилавке ----------
            // Баллончики с краской.
            for (int i = 0; i < 3; i++)
            {
                float x = -1.42f + i * 0.2f;
                w.Shape(PrimitiveType.Cylinder, "SprayCan" + i, new Vector3(x, 1.24f, 0.62f),
                    new Vector3(0.11f, 0.14f, 0.11f), M.Colored(swatches[i]), stall, false);
                w.Shape(PrimitiveType.Cylinder, "SprayCap" + i, new Vector3(x, 1.4f, 0.62f),
                    new Vector3(0.075f, 0.035f, 0.075f), metal, stall, false);
            }
            w.Prim("CounterBox", new Vector3(-0.82f, 1.18f, 0.64f), new Vector3(0.42f, 0.16f, 0.28f), plankB, stall, false);
            w.Prim("CounterBoxTape", new Vector3(-0.82f, 1.265f, 0.64f), new Vector3(0.12f, 0.012f, 0.29f), cream, stall, false);
            // Свёрнутая ткань и фляга.
            w.Shape(PrimitiveType.Cylinder, "ClothRoll", new Vector3(1.32f, 1.17f, 0.68f), new Vector3(0.16f, 0.24f, 0.16f), shade, stall, false)
                .transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            w.Shape(PrimitiveType.Cylinder, "Flask", new Vector3(1.5f, 1.24f, 0.42f), new Vector3(0.14f, 0.14f, 0.14f), M.Colored(new Color(0.3f, 0.36f, 0.28f)), stall, false);
            w.Shape(PrimitiveType.Cylinder, "FlaskCap", new Vector3(1.5f, 1.4f, 0.42f), new Vector3(0.07f, 0.04f, 0.07f), M.Brass, stall, false);
            w.PrimEuler("PriceStand", new Vector3(0.95f, 1.16f, 0.84f), new Vector3(0.2f, 0.14f, 0.03f), new Vector3(-16f, 0f, 0f), cream, stall, false);

            // Керосиновая лампа на правом углу прилавка.
            w.Prim("LampBase", new Vector3(1.62f, 1.1f, 0.66f), new Vector3(0.2f, 0.08f, 0.2f), metal, stall, false);
            w.Prim("LampGlass", new Vector3(1.62f, 1.26f, 0.66f), new Vector3(0.17f, 0.26f, 0.17f), M.Lamp, stall, false);
            w.Prim("LampTop", new Vector3(1.62f, 1.43f, 0.66f), new Vector3(0.22f, 0.07f, 0.22f), metal, stall, false);
            var lampGo = new GameObject("StallLight").transform;
            lampGo.SetParent(stall, false);
            lampGo.localPosition = new Vector3(1.3f, 1.75f, 0.6f);
            var lamp = lampGo.gameObject.AddComponent<Light>();
            lamp.type = LightType.Point;
            lamp.color = new Color(1f, 0.78f, 0.46f);
            lamp.intensity = 2.2f;
            lamp.range = 9.5f;
            lamp.shadows = LightShadows.None;

            // ---------- Живой торговец за прилавком ----------
            CampNpc.Create(w, stall, new Vector3(0.06f, 0.02f, -0.38f), 0f);

            // Точка взаимодействия E — перед прилавком.
            var stationGo = new GameObject("TraderStation");
            stationGo.transform.SetParent(stall, false);
            stationGo.transform.localPosition = new Vector3(0f, 0f, 1.18f);
            stationGo.AddComponent<StallTrader>();

            // ---------- Ящики и патроны сбоку от ларька ----------
            var propsRoot = new GameObject("StallProps").transform;
            propsRoot.SetParent(stall, false);
            propsRoot.localPosition = new Vector3(2.5f, 0f, 0.3f);
            propsRoot.localRotation = Quaternion.Euler(0f, 18f, 0f);
            w.Prim("SupplyCrate", new Vector3(0f, 0.42f, 0f), new Vector3(0.95f, 0.78f, 0.75f), M.Wood, propsRoot, true);
            w.Prim("SupplyCrateBand", new Vector3(0f, 0.42f, 0f), new Vector3(0.99f, 0.14f, 0.79f), metal, propsRoot, false);
            w.Prim("SupplyCrateLid", new Vector3(0f, 0.84f, 0f), new Vector3(1.01f, 0.06f, 0.8f),
                M.Colored(new Color(0.33f, 0.22f, 0.13f)), propsRoot, false);
            w.Prim("SupplyCrate2", new Vector3(-0.9f, 0.3f, 0.45f), new Vector3(0.62f, 0.56f, 0.56f), shade, propsRoot, true);
            w.Prim("SupplyCrate2Band", new Vector3(-0.9f, 0.62f, 0.45f), new Vector3(0.65f, 0.08f, 0.59f), M.Brass, propsRoot, false);
            w.Shape(PrimitiveType.Cylinder, "StallBarrel", new Vector3(0.85f, 0.45f, 0.55f), new Vector3(0.62f, 0.45f, 0.62f),
                M.Colored(new Color(0.2f, 0.32f, 0.4f)), propsRoot, true);
            w.Shape(PrimitiveType.Cylinder, "StallBarrelRim", new Vector3(0.85f, 0.86f, 0.55f), new Vector3(0.66f, 0.04f, 0.66f), metal, propsRoot, false);

            // Коробка с патронами на ящике — подобрать можно, подойдя к ящику.
            w.Prim("CampAmmoBox", new Vector3(0f, 0.95f, 0f), new Vector3(0.46f, 0.16f, 0.3f), M.Wood, propsRoot, false);
            WeaponPickup.Create(propsRoot.TransformPoint(new Vector3(0f, 1.04f, 0f)), WeaponDatabase.ById("pistol"), true, 12);
        }

        /// <summary>
        /// Ателье-гардероб: прилавок с тканью и нитками, навес в бирюзово-кремовую полоску,
        /// вывеска с вешалкой, стойка с рубашками и манекен в пальто. За прилавком — портной (CampNpc).
        /// </summary>
        private static void ClothingStall(WorldGenerator w, Transform parent, Vector3 localPos, float yaw)
        {
            MaterialLibrary M = w.M;
            Material plankA = M.Colored(new Color(0.38f, 0.27f, 0.17f));
            Material plankB = M.Colored(new Color(0.3f, 0.21f, 0.13f));
            Material plankDark = M.Colored(new Color(0.22f, 0.15f, 0.09f));
            Material counterTop = M.Colored(new Color(0.52f, 0.38f, 0.22f));
            Material awningTeal = M.Colored(new Color(0.16f, 0.42f, 0.42f));
            Material awningCream = M.Colored(new Color(0.86f, 0.8f, 0.64f));
            Material cream = M.Colored(new Color(0.86f, 0.8f, 0.64f));
            Material fabric = M.Colored(new Color(0.62f, 0.24f, 0.3f));
            Material denim = M.Colored(new Color(0.22f, 0.34f, 0.5f));
            Material khaki = M.Colored(new Color(0.48f, 0.42f, 0.28f));
            Material metal = M.DarkMetal;

            var stall = new GameObject("ClothingStall").transform;
            stall.SetParent(parent, false);
            stall.localPosition = localPos;
            stall.localRotation = Quaternion.Euler(0f, yaw, 0f);

            // ---------- Прилавок ----------
            w.Prim("CounterBody", new Vector3(0f, 0.5f, 0.55f), new Vector3(3.4f, 1.0f, 0.6f), plankA, stall, true);
            for (int i = 0; i < 7; i++)
            {
                float x = -1.44f + i * 0.48f;
                w.Prim("CounterPanel" + i, new Vector3(x, 0.5f, 0.858f), new Vector3(0.46f, 0.94f, 0.04f),
                    i % 2 == 0 ? plankA : plankB, stall, false);
            }
            w.Prim("CounterTop", new Vector3(0f, 1.05f, 0.55f), new Vector3(3.72f, 0.1f, 0.92f), counterTop, stall, false);
            w.Prim("CounterTopEdge", new Vector3(0f, 1.0f, 1.0f), new Vector3(3.76f, 0.06f, 0.06f), M.Brass, stall, false);

            // ---------- Задняя стенка, боковины и стойки ----------
            w.Prim("BackWall", new Vector3(0f, 1.18f, -0.95f), new Vector3(3.6f, 2.36f, 0.1f), plankA, stall, true);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 1.76f;
                w.Prim("SideWall", new Vector3(x, 1.18f, -0.05f), new Vector3(0.08f, 2.36f, 1.85f), plankB, stall, false);
                w.Prim("FrontPost", new Vector3(x, 1.28f, 0.88f), new Vector3(0.11f, 2.56f, 0.11f), plankDark, stall, false);
                w.Prim("FrontPostCap", new Vector3(x, 2.56f, 0.88f), new Vector3(0.17f, 0.08f, 0.17f), M.Brass, stall, false);
                w.PrimEuler("PostBrace", new Vector3(side * 1.66f, 2.28f, 0.58f), new Vector3(0.07f, 0.82f, 0.07f),
                    new Vector3(-46f, 0f, 0f), plankDark, stall, false);
            }

            // ---------- Навес в бирюзово-кремовую полоску ----------
            var roof = new GameObject("Awning").transform;
            roof.SetParent(stall, false);
            roof.localPosition = new Vector3(0f, 2.62f, 0.02f);
            roof.localRotation = Quaternion.Euler(11f, 0f, 0f);
            w.Prim("RoofDeck", new Vector3(0f, 0f, 0f), new Vector3(4.1f, 0.08f, 2.7f), plankDark, roof, false);
            const int stripes = 11;
            float stripeW = 4.08f / stripes;
            for (int i = 0; i < stripes; i++)
            {
                float x = -2.04f + stripeW * (i + 0.5f);
                Material mat = i % 2 == 0 ? awningTeal : awningCream;
                w.Prim("AwningStripe" + i, new Vector3(x, 0.06f, 0f), new Vector3(stripeW, 0.025f, 2.72f), mat, roof, false);
                w.Prim("AwningValance" + i, new Vector3(x, -0.12f + (i % 2 == 0 ? 0f : 0.03f), 1.37f),
                    new Vector3(stripeW, 0.24f, 0.035f), mat, roof, false);
                w.Prim("AwningValanceTip" + i, new Vector3(x, -0.27f, 1.37f), new Vector3(stripeW * 0.55f, 0.08f, 0.035f), mat, roof, false);
            }
            w.Prim("RoofRidge", new Vector3(0f, 0.12f, -1.3f), new Vector3(4.2f, 0.12f, 0.16f), plankDark, roof, false);

            // ---------- Вывеска с вешалкой, пуговицами и стопкой ткани ----------
            w.Prim("SignBoard", new Vector3(0f, 2.14f, 0.93f), new Vector3(2.5f, 0.5f, 0.07f), plankDark, stall, false);
            w.Prim("SignPanel", new Vector3(0f, 2.14f, 0.97f), new Vector3(2.34f, 0.37f, 0.03f), cream, stall, false);
            w.Prim("SignTrimT", new Vector3(0f, 2.4f, 0.965f), new Vector3(2.56f, 0.05f, 0.09f), M.Brass, stall, false);
            w.Prim("SignTrimB", new Vector3(0f, 1.88f, 0.965f), new Vector3(2.56f, 0.05f, 0.09f), M.Brass, stall, false);
            w.Prim("SignHangerHook", new Vector3(-0.78f, 2.27f, 0.99f), new Vector3(0.035f, 0.1f, 0.02f), plankDark, stall, false);
            w.PrimEuler("SignHangerL", new Vector3(-0.86f, 2.16f, 0.99f), new Vector3(0.03f, 0.22f, 0.02f),
                new Vector3(0f, 0f, -52f), plankDark, stall, false);
            w.PrimEuler("SignHangerR", new Vector3(-0.7f, 2.16f, 0.99f), new Vector3(0.03f, 0.22f, 0.02f),
                new Vector3(0f, 0f, 52f), plankDark, stall, false);
            w.Prim("SignHangerBar", new Vector3(-0.78f, 2.09f, 0.99f), new Vector3(0.42f, 0.035f, 0.02f), plankDark, stall, false);
            for (int i = 0; i < 3; i++)
            {
                Color btn = i == 1 ? new Color(0.7f, 0.26f, 0.3f) : new Color(0.2f, 0.45f, 0.48f);
                w.Shape(PrimitiveType.Sphere, "SignButton" + i, new Vector3(-0.12f + i * 0.22f, 2.14f - (i % 2) * 0.05f, 0.99f),
                    new Vector3(0.1f, 0.1f, 0.03f), M.Colored(btn), stall, false);
            }
            w.Prim("SignFoldA", new Vector3(0.66f, 2.1f, 0.99f), new Vector3(0.42f, 0.09f, 0.025f), fabric, stall, false);
            w.Prim("SignFoldB", new Vector3(0.66f, 2.2f, 0.99f), new Vector3(0.36f, 0.09f, 0.025f), denim, stall, false);
            w.Prim("SignFoldC", new Vector3(0.66f, 2.3f, 0.99f), new Vector3(0.4f, 0.08f, 0.025f), khaki, stall, false);

            // ---------- Стойка с рубашками (внутри, справа от портного) ----------
            var rack = new GameObject("ClothesRack").transform;
            rack.SetParent(stall, false);
            rack.localPosition = new Vector3(1.1f, 0f, -0.32f);
            w.ShapeEuler(PrimitiveType.Cylinder, "RackBar", new Vector3(0f, 1.95f, 0f), new Vector3(0.06f, 0.6f, 0.06f),
                new Vector3(0f, 0f, 90f), metal, rack, false);
            for (int side = -1; side <= 1; side += 2)
            {
                w.Shape(PrimitiveType.Cylinder, "RackLeg" + side, new Vector3(side * 0.6f, 1.12f, 0f),
                    new Vector3(0.055f, 1.62f, 0.055f), metal, rack, false);
                w.Shape(PrimitiveType.Cylinder, "RackFoot" + side, new Vector3(side * 0.6f, 0.04f, 0f),
                    new Vector3(0.42f, 0.035f, 0.42f), metal, rack, false);
            }
            Material[] clothes =
            {
                fabric, denim, khaki, awningTeal,
                M.Colored(new Color(0.82f, 0.78f, 0.68f)), M.Colored(new Color(0.32f, 0.3f, 0.36f))
            };
            for (int i = 0; i < 5; i++)
            {
                float x = -0.5f + i * 0.24f;
                Material clothMat = clothes[i % clothes.Length];
                w.PrimEuler("HangerL" + i, new Vector3(x - 0.11f, 1.8f, 0f), new Vector3(0.025f, 0.26f, 0.025f),
                    new Vector3(0f, 0f, -40f), plankDark, rack, false);
                w.PrimEuler("HangerR" + i, new Vector3(x + 0.11f, 1.8f, 0f), new Vector3(0.025f, 0.26f, 0.025f),
                    new Vector3(0f, 0f, 40f), plankDark, rack, false);
                w.Prim("HangerHook" + i, new Vector3(x, 1.94f, 0f), new Vector3(0.022f, 0.08f, 0.022f), metal, rack, false);
                w.Prim("Shirt" + i, new Vector3(x, 1.5f, 0f), new Vector3(0.28f, 0.56f, 0.07f), clothMat, rack, false);
                w.Prim("ShirtSleeveL" + i, new Vector3(x - 0.16f, 1.68f, 0f), new Vector3(0.08f, 0.26f, 0.07f), clothMat, rack, false);
                w.Prim("ShirtSleeveR" + i, new Vector3(x + 0.16f, 1.68f, 0f), new Vector3(0.08f, 0.26f, 0.07f), clothMat, rack, false);
                w.Prim("ShirtCollar" + i, new Vector3(x, 1.76f, 0.015f), new Vector3(0.13f, 0.055f, 0.08f), cream, rack, false);
            }

            // ---------- Товар на прилавке: стопки ткани, шкатулка, катушки, болванка с париком ----------
            for (int i = 0; i < 4; i++)
            {
                float x = -1.34f + i * 0.05f;
                w.Prim("FoldedStack" + i, new Vector3(x, 1.13f + (i % 2) * 0.02f, 0.62f), new Vector3(0.44f, 0.06f, 0.34f),
                    i % 2 == 0 ? denim : khaki, stall, false);
            }
            w.Prim("FoldedStackTop", new Vector3(-1.32f, 1.185f, 0.62f), new Vector3(0.36f, 0.05f, 0.3f), fabric, stall, false);
            w.Prim("FoldedStackTop2", new Vector3(-1.32f, 1.23f, 0.62f), new Vector3(0.3f, 0.04f, 0.26f), awningTeal, stall, false);
            w.Prim("SewingBox", new Vector3(-0.35f, 1.16f, 0.6f), new Vector3(0.36f, 0.14f, 0.26f), plankB, stall, false);
            w.Prim("SewingBoxLid", new Vector3(-0.35f, 1.235f, 0.6f), new Vector3(0.37f, 0.02f, 0.27f), cream, stall, false);
            for (int i = 0; i < 3; i++)
                w.Shape(PrimitiveType.Cylinder, "ThreadSpool" + i, new Vector3(0.08f + i * 0.12f, 1.14f, 0.66f),
                    new Vector3(0.07f, 0.04f, 0.07f), clothes[(i + 3) % clothes.Length], stall, false);
            w.Shape(PrimitiveType.Sphere, "WigHead", new Vector3(0.95f, 1.24f, 0.64f), new Vector3(0.2f, 0.24f, 0.2f),
                M.Colored(new Color(0.84f, 0.8f, 0.72f)), stall, false);
            w.Shape(PrimitiveType.Sphere, "Wig", new Vector3(0.95f, 1.3f, 0.62f), new Vector3(0.23f, 0.2f, 0.23f),
                M.Colored(new Color(0.34f, 0.2f, 0.1f)), stall, false);

            // ---------- Манекен перед стойкой (левый угол) ----------
            var mannequin = new GameObject("Mannequin").transform;
            mannequin.SetParent(stall, false);
            mannequin.localPosition = new Vector3(-2.3f, 0f, 0.45f);
            mannequin.localRotation = Quaternion.Euler(0f, 32f, 0f);
            Material porcelain = M.Colored(new Color(0.84f, 0.8f, 0.72f));
            w.Shape(PrimitiveType.Cylinder, "MannequinStand", new Vector3(0f, 0.05f, 0f), new Vector3(0.7f, 0.03f, 0.7f), plankDark, mannequin, false);
            w.Shape(PrimitiveType.Cylinder, "MannequinPole", new Vector3(0f, 0.55f, 0f), new Vector3(0.08f, 0.55f, 0.08f), metal, mannequin, false);
            w.Shape(PrimitiveType.Cylinder, "MannequinCoat", new Vector3(0f, 1.22f, 0f), new Vector3(0.56f, 0.42f, 0.38f), fabric, mannequin, false);
            w.Shape(PrimitiveType.Cylinder, "MannequinShoulders", new Vector3(0f, 1.64f, 0f), new Vector3(0.52f, 0.08f, 0.34f), porcelain, mannequin, false);
            w.Prim("MannequinCoatBelt", new Vector3(0f, 1.2f, 0f), new Vector3(0.58f, 0.05f, 0.4f), plankDark, mannequin, false);
            w.Prim("MannequinLapelL", new Vector3(-0.07f, 1.55f, 0.195f), new Vector3(0.08f, 0.2f, 0.02f), awningTeal, mannequin, false);
            w.Prim("MannequinLapelR", new Vector3(0.07f, 1.55f, 0.195f), new Vector3(0.08f, 0.2f, 0.02f), awningTeal, mannequin, false);
            w.PrimEuler("MannequinSleeveL", new Vector3(-0.32f, 1.38f, 0f), new Vector3(0.12f, 0.52f, 0.14f), new Vector3(0f, 0f, -7f), fabric, mannequin, false);
            w.PrimEuler("MannequinSleeveR", new Vector3(0.32f, 1.38f, 0f), new Vector3(0.12f, 0.52f, 0.14f), new Vector3(0f, 0f, 7f), fabric, mannequin, false);
            w.Shape(PrimitiveType.Sphere, "MannequinHead", new Vector3(0f, 1.86f, 0f), new Vector3(0.24f, 0.28f, 0.24f), porcelain, mannequin, false);
            w.Shape(PrimitiveType.Cylinder, "MannequinHatBrim", new Vector3(0f, 1.99f, 0f), new Vector3(0.46f, 0.018f, 0.46f), plankDark, mannequin, false);
            w.Shape(PrimitiveType.Cylinder, "MannequinHatCrown", new Vector3(0f, 2.09f, 0f), new Vector3(0.26f, 0.1f, 0.26f), plankDark, mannequin, false);
            w.Shape(PrimitiveType.Cylinder, "MannequinHatBand", new Vector3(0f, 2.02f, 0f), new Vector3(0.272f, 0.03f, 0.272f), awningTeal, mannequin, false);

            // ---------- Лампа ----------
            var lampGo = new GameObject("ClothingStallLight").transform;
            lampGo.SetParent(stall, false);
            lampGo.localPosition = new Vector3(1.0f, 1.85f, 0.6f);
            var lamp = lampGo.gameObject.AddComponent<Light>();
            lamp.type = LightType.Point;
            lamp.color = new Color(1f, 0.84f, 0.62f);
            lamp.intensity = 2.0f;
            lamp.range = 9.5f;
            lamp.shadows = LightShadows.None;

            // ---------- Портной за прилавком ----------
            CampNpc.Create(w, stall, new Vector3(0.06f, 0.02f, -0.38f), 0f);

            // Точка взаимодействия E — перед прилавком.
            var stationGo = new GameObject("ClothingStation");
            stationGo.transform.SetParent(stall, false);
            stationGo.transform.localPosition = new Vector3(0f, 0f, 1.18f);
            stationGo.AddComponent<ClothingStation>();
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
