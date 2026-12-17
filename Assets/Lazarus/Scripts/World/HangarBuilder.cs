using UnityEngine;

namespace Lazarus
{
    /// <summary>
    /// Ангар-автомастерская у дороги через дорогу от лагеря: широкие ворота под дом на колёсах,
    /// высокие фермы, подвесные лампы, верстак с инструментами, стеллажи, покрышки и механик
    /// (NPC в духе торговца из ларька), который ставит обвес на дом на колёсах.
    /// Локальные оси: +Z — ворота/въезд, +X — правый борт, Y=0 — уровень земли.
    /// </summary>
    public static class HangarBuilder
    {
        private const float HalfW = 11.45f;   // половина ширины (по X)
        private const float HalfD = 13.45f;   // половина глубины (по Z)
        private const float WallH = 8.2f;
        private const float WallT = 0.45f;
        private const float GateHalf = 4.6f;
        private const float GateH = 5.7f;

        public static void Build(WorldGenerator w, Vector3 center)
        {
            MaterialLibrary M = w.M;
            float yaw = WorldLayout.HangarYaw;

            // Резерв под ангар и подъездную площадку (до травы, деревьев и тайников).
            w.Reserve(center.x, center.z, 14.3f, 12.5f);

            Material wall = M.FactoryWall;
            Material wallDark = M.FactoryDark;
            Material trim = M.DarkMetal;
            Material concrete = M.Concrete;
            Material floorMat = M.Colored(new Color(0.34f, 0.35f, 0.35f));
            Material floorOld = M.Colored(new Color(0.28f, 0.29f, 0.29f));
            Material roofMat = M.Colored(new Color(0.22f, 0.24f, 0.27f));
            Material accent = M.Colored(new Color(0.68f, 0.24f, 0.16f));
            Material yellow = M.Colored(new Color(0.88f, 0.71f, 0.2f));
            Material signNavy = M.Colored(new Color(0.13f, 0.19f, 0.24f));
            Material signCream = M.Colored(new Color(0.88f, 0.82f, 0.63f));
            Material doorSteel = M.Colored(new Color(0.27f, 0.34f, 0.38f));
            Material doorSteelDark = M.Colored(new Color(0.18f, 0.23f, 0.26f));
            Material wood = M.Wood;
            Material darkWood = M.Colored(new Color(0.3f, 0.2f, 0.12f));
            Material benchTop = M.Colored(new Color(0.4f, 0.42f, 0.41f));
            Material toolboxRed = M.Colored(new Color(0.62f, 0.17f, 0.13f));
            Material rubber = M.Colored(new Color(0.09f, 0.09f, 0.1f));
            Material glass = M.Glass;
            Material lampWarm = M.Lamp;

            var hangar = new GameObject("Hangar · Автомастерская").transform;
            hangar.SetParent(w.Root, false);
            hangar.position = new Vector3(center.x, w.Ground(center.x, center.z), center.z);
            hangar.rotation = Quaternion.Euler(0f, yaw, 0f);

            // ================================================================
            //  Подъезд от дороги и пол
            // ================================================================
            Vector3 from = new Vector3(7.0f, 0f, WorldLayout.Hangar.z);
            Vector3 to = new Vector3(27.2f, 0f, WorldLayout.Hangar.z);
            w.MakePath(from, to, 10.0f, concrete, 0f, 6);

            // Пол ангара (верх на 0.06 — игрок свободно заходит, колёса визуально на бетоне).
            Box(w, hangar, "HangarFloor", new Vector3(0f, 0.03f, 0f), new Vector3(HalfW * 2f + 0.2f, 0.06f, HalfD * 2f + 0.2f),
                floorMat, true);
            Box(w, hangar, "FloorStainA", new Vector3(-1.8f, 0.064f, -4.6f), new Vector3(2.6f, 0.012f, 3.4f), floorOld, false)
                .transform.localRotation = Quaternion.Euler(0f, 14f, 0f);
            Box(w, hangar, "FloorStainB", new Vector3(1.6f, 0.064f, 5.2f), new Vector3(3.0f, 0.012f, 2.2f), floorOld, false)
                .transform.localRotation = Quaternion.Euler(0f, -9f, 0f);
            // Жёлтые линии въездной полосы и разметка парковки.
            for (int s = -1; s <= 1; s += 2)
            {
                Box(w, hangar, "LaneLine", new Vector3(s * 4.95f, 0.068f, -0.2f), new Vector3(0.16f, 0.014f, 25.2f), yellow, false);
                Box(w, hangar, "BollardLine", new Vector3(s * 4.95f, 0.068f, HalfD + 1.7f), new Vector3(0.16f, 0.014f, 3.4f), yellow, false);
            }
            Box(w, hangar, "LaneCenterDash", new Vector3(0f, 0.068f, 0f), new Vector3(0.14f, 0.014f, 23.5f), M.RoadMark, false);

            // ================================================================
            //  Стены, ворота, крыша
            // ================================================================
            float cy = WallH * 0.5f;
            // Боковые стены и задняя стена.
            Box(w, hangar, "WallLeft", new Vector3(-(HalfW - WallT * 0.5f), cy, 0f), new Vector3(WallT, WallH, HalfD * 2f), wall, true);
            Box(w, hangar, "WallRight", new Vector3(HalfW - WallT * 0.5f, cy, 0f), new Vector3(WallT, WallH, HalfD * 2f), wall, true);
            Box(w, hangar, "WallBack", new Vector3(0f, cy, -(HalfD - WallT * 0.5f)), new Vector3(HalfW * 2f, WallH, WallT), wall, true);

            // Передняя стена с широким проёмом ворот.
            float frontSideW = HalfW - GateHalf;
            float frontSideCX = GateHalf + frontSideW * 0.5f;
            Box(w, hangar, "FrontWallL", new Vector3(-frontSideCX, cy, HalfD - WallT * 0.5f),
                new Vector3(frontSideW, WallH, WallT), wall, true);
            Box(w, hangar, "FrontWallR", new Vector3(frontSideCX, cy, HalfD - WallT * 0.5f),
                new Vector3(frontSideW, WallH, WallT), wall, true);
            Box(w, hangar, "FrontLintel", new Vector3(0f, (GateH + WallH) * 0.5f, HalfD - WallT * 0.5f),
                new Vector3(GateHalf * 2f, WallH - GateH, WallT), wall, true);

            // Внешние рёбра-пилястры и горизонтальный пояс по периметру.
            for (int s = -1; s <= 1; s += 2)
            {
                for (int i = -2; i <= 2; i++)
                {
                    float z = i * 5.05f;
                    Box(w, hangar, "SidePilaster", new Vector3(s * (HalfW + 0.06f), cy, z),
                        new Vector3(0.32f, WallH + 0.05f, 0.62f), wallDark, false);
                }
                Box(w, hangar, "SideStripe", new Vector3(s * (HalfW + 0.04f), 3.55f, 0f),
                    new Vector3(0.06f, 0.34f, HalfD * 2f), accent, false);
                // Высокие окна-ленты верхнего света на боковых стенах.
                for (int i = 0; i < 3; i++)
                {
                    float z = -8.2f + i * 7.4f;
                    Box(w, hangar, "SideWindowFrame", new Vector3(s * (HalfW + 0.04f), 5.85f, z),
                        new Vector3(0.08f, 1.5f, 3.4f), trim, false);
                    Box(w, hangar, "SideWindowGlass", new Vector3(s * (HalfW + 0.075f), 5.85f, z),
                        new Vector3(0.04f, 1.25f, 3.1f), glass, false);
                    Box(w, hangar, "SideWindowMullion", new Vector3(s * (HalfW + 0.09f), 5.85f, z),
                        new Vector3(0.04f, 1.25f, 0.1f), trim, false);
                }
            }
            for (int i = -2; i <= 2; i++)
            {
                Box(w, hangar, "BackPilaster", new Vector3(i * 4.5f, cy, -(HalfD + 0.06f)),
                    new Vector3(0.62f, WallH + 0.05f, 0.32f), wallDark, false);
            }
            Box(w, hangar, "BackStripe", new Vector3(0f, 3.55f, -(HalfD + 0.04f)),
                new Vector3(HalfW * 2f, 0.34f, 0.06f), accent, false);
            for (int s = -1; s <= 1; s += 2)
            {
                Box(w, hangar, "FrontStripe", new Vector3(s * frontSideCX, 3.55f, HalfD + 0.04f),
                    new Vector3(frontSideW, 0.34f, 0.06f), accent, false);
            }
            // Угловые металлические колонны.
            for (int sx = -1; sx <= 1; sx += 2)
            {
                for (int sz = -1; sz <= 1; sz += 2)
                {
                    Box(w, hangar, "CornerColumn", new Vector3(sx * HalfW, cy, sz * HalfD),
                        new Vector3(0.66f, WallH + 0.1f, 0.66f), trim, false);
                }
            }

            // Рама ворот: тёмный металл + жёлто-чёрные полосы.
            for (int s = -1; s <= 1; s += 2)
            {
                Box(w, hangar, "GateFrameColumn", new Vector3(s * (GateHalf + 0.28f), GateH * 0.5f, HalfD + 0.06f),
                    new Vector3(0.56f, GateH, 0.72f), trim, true);
                for (int k = 0; k < 9; k++)
                {
                    float y = 0.42f + k * 0.6f;
                    Box(w, hangar, "GateHazardStripe", new Vector3(s * (GateHalf + 0.28f), y, HalfD + 0.43f),
                        new Vector3(0.46f, 0.24f, 0.04f), k % 2 == 0 ? yellow : trim, false);
                }
            }
            Box(w, hangar, "GateFrameBeam", new Vector3(0f, GateH + 0.12f, HalfD + 0.06f),
                new Vector3(GateHalf * 2f + 1.2f, 0.52f, 0.78f), trim, true);

            // Раздвижные створки ворот, отодвинутые в стороны (проём свободен для дома на колёсах).
            for (int s = -1; s <= 1; s += 2)
            {
                float lx = s * 8.05f;
                float lz = HalfD + 0.62f;
                Box(w, hangar, "GateLeaf", new Vector3(lx, GateH * 0.5f, lz), new Vector3(2.55f, GateH - 0.1f, 0.24f), doorSteel, true);
                for (int k = 0; k < 4; k++)
                {
                    Box(w, hangar, "GateLeafRib", new Vector3(lx, 0.85f + k * 1.3f, lz + 0.14f),
                        new Vector3(2.55f, 0.16f, 0.08f), doorSteelDark, false);
                }
                Box(w, hangar, "GateLeafEdge", new Vector3(lx - s * 1.12f, GateH * 0.5f, lz + 0.15f),
                    new Vector3(0.24f, GateH - 0.2f, 0.08f), yellow, false);
                Box(w, hangar, "GateLeafHazard", new Vector3(lx - s * 1.12f, 0.55f, lz + 0.2f),
                    new Vector3(0.26f, 0.7f, 0.04f), trim, false);
            }
            Box(w, hangar, "GateSliderRail", new Vector3(0f, GateH + 0.52f, HalfD + 0.66f),
                new Vector3(19.4f, 0.24f, 0.22f), trim, false);

            // Вывеска над воротами.
            float signY = 7.08f;
            Box(w, hangar, "HangarSignBoard", new Vector3(0f, signY, HalfD + 0.08f), new Vector3(7.8f, 1.12f, 0.14f), signNavy, false);
            Box(w, hangar, "HangarSignPanel", new Vector3(0f, signY, HalfD + 0.16f), new Vector3(7.3f, 0.82f, 0.05f), signCream, false);
            Box(w, hangar, "HangarSignTrimT", new Vector3(0f, signY + 0.47f, HalfD + 0.14f), new Vector3(8.0f, 0.09f, 0.1f), M.Brass, false);
            Box(w, hangar, "HangarSignTrimB", new Vector3(0f, signY - 0.47f, HalfD + 0.14f), new Vector3(8.0f, 0.09f, 0.1f), M.Brass, false);
            // Эмблема на вывеске: шестерня и гаечный ключ.
            Cyl(w, hangar, "SignGear", new Vector3(-2.85f, signY, HalfD + 0.19f), new Vector3(0.56f, 0.02f, 0.56f), trim, false,
                new Vector3(90f, 0f, 0f));
            Cyl(w, hangar, "SignGearHub", new Vector3(-2.85f, signY, HalfD + 0.205f), new Vector3(0.24f, 0.02f, 0.24f), M.Brass, false,
                new Vector3(90f, 0f, 0f));
            for (int i = 0; i < 6; i++)
            {
                float a = i * 60f;
                Vector3 pos = new Vector3(-2.85f + Mathf.Sin(a * Mathf.Deg2Rad) * 0.34f, signY + Mathf.Cos(a * Mathf.Deg2Rad) * 0.34f, HalfD + 0.195f);
                BoxRot(w, hangar, "SignGearTooth", pos, new Vector3(0.2f, 0.12f, 0.025f), new Vector3(0f, 0f, -a), trim, false);
            }
            BoxRot(w, hangar, "SignWrenchShaft", new Vector3(1.6f, signY, HalfD + 0.195f), new Vector3(2.5f, 0.16f, 0.03f),
                new Vector3(0f, 0f, -24f), trim, false);
            BoxRot(w, hangar, "SignWrenchHead", new Vector3(2.72f, signY + 0.46f, HalfD + 0.195f), new Vector3(0.55f, 0.46f, 0.035f),
                new Vector3(0f, 0f, -24f), trim, false);
            BoxRot(w, hangar, "SignWrenchJaw", new Vector3(2.95f, signY + 0.58f, HalfD + 0.21f), new Vector3(0.24f, 0.28f, 0.04f),
                new Vector3(0f, 0f, -24f), signCream, false);
            BoxRot(w, hangar, "SignWrenchTail", new Vector3(0.9f, signY - 0.19f, HalfD + 0.195f), new Vector3(0.48f, 0.42f, 0.035f),
                new Vector3(0f, 0f, -24f), trim, false);
            // Три акцентные полоски на вывеске.
            for (int i = 0; i < 3; i++)
                Box(w, hangar, "SignStripe", new Vector3(-0.85f + i * 0.36f, signY, HalfD + 0.195f),
                    new Vector3(0.22f, 0.52f, 0.03f), i == 0 ? accent : (i == 1 ? yellow : doorSteel), false);

            // Двускатная крыша и фронтоны.
            float eaveY = 8.25f;
            float rise = 1.85f;
            float halfSpan = HalfW + 0.35f;
            float slopeDeg = Mathf.Atan2(rise, halfSpan) * Mathf.Rad2Deg;
            float panelLen = Mathf.Sqrt(halfSpan * halfSpan + rise * rise) + 0.05f;
            for (int s = -1; s <= 1; s += 2)
            {
                BoxRot(w, hangar, "RoofPanel", new Vector3(s * halfSpan * 0.5f, eaveY + rise * 0.5f, 0f),
                    new Vector3(panelLen, 0.22f, HalfD * 2f + 0.9f), new Vector3(0f, 0f, -s * slopeDeg), roofMat, true);
            }
            Box(w, hangar, "RoofRidge", new Vector3(0f, eaveY + rise + 0.06f, 0f), new Vector3(0.6f, 0.26f, HalfD * 2f + 1.0f), trim, true);
            WorldMeshes.Gable("GableFront", hangar, new Vector3(0f, WallH - 0.02f, HalfD - 0.06f), 0.42f, rise, HalfW * 2f + 0.5f, wall, 90f);
            WorldMeshes.Gable("GableBack", hangar, new Vector3(0f, WallH - 0.02f, -(HalfD - 0.06f)), 0.42f, rise, HalfW * 2f + 0.5f, wall, 90f);
            // Небольшая вентиляционная надстройка на коньке.
            Box(w, hangar, "RidgeVentBase", new Vector3(0f, eaveY + rise + 0.4f, -4.5f), new Vector3(1.8f, 0.5f, 2.6f), wallDark, false);
            Box(w, hangar, "RidgeVentCap", new Vector3(0f, eaveY + rise + 0.7f, -4.5f), new Vector3(2.1f, 0.12f, 2.9f), trim, false);

            // Внутренние фермы и балки под крышей.
            float trussTop = eaveY + rise - 0.25f;
            for (int i = -2; i <= 2; i++)
            {
                float z = i * 5.0f;
                Box(w, hangar, "RoofTruss", new Vector3(0f, 7.72f, z), new Vector3(HalfW * 2f - 0.2f, 0.22f, 0.22f), trim, false);
                for (int s = -1; s <= 1; s += 2)
                {
                    BoxRot(w, hangar, "RoofRafter", new Vector3(s * halfSpan * 0.5f, eaveY + rise * 0.5f - 0.16f, z),
                        new Vector3(panelLen - 0.3f, 0.18f, 0.18f), new Vector3(0f, 0f, -s * slopeDeg), trim, false);
                    BoxRot(w, hangar, "RoofStrut", new Vector3(s * 5.6f, 7.2f, z), new Vector3(0.14f, 3.4f, 0.14f),
                        new Vector3(0f, 0f, s * 42f), wallDark, false);
                }
                Box(w, hangar, "RoofKingPost", new Vector3(0f, (7.72f + trussTop) * 0.5f, z),
                    new Vector3(0.18f, trussTop - 7.72f, 0.18f), trim, false);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                Box(w, hangar, "RoofPurlin", new Vector3(s * 7.6f, 8.9f, 0f), new Vector3(0.16f, 0.2f, HalfD * 2f - 0.5f), trim, false);
            }

            // ================================================================
            //  Освещение
            // ================================================================
            Vector3[] lampPositions =
            {
                new Vector3(-5.2f, 6.35f, -8.4f),
                new Vector3(5.2f, 6.35f, -8.4f),
                new Vector3(0f, 6.35f, -0.4f),
                new Vector3(-5.2f, 6.35f, 7.6f),
                new Vector3(5.2f, 6.35f, 7.6f)
            };
            for (int i = 0; i < lampPositions.Length; i++)
            {
                Vector3 lp = lampPositions[i];
                Box(w, hangar, "HangingLampCord", lp + Vector3.up * 0.78f, new Vector3(0.05f, 1.5f, 0.05f), trim, false);
                Box(w, hangar, "HangingLampShade", lp + Vector3.up * 0.1f, new Vector3(1.55f, 0.28f, 0.92f), trim, false);
                Box(w, hangar, "HangingLampGlow", lp + Vector3.down * 0.08f, new Vector3(1.18f, 0.06f, 0.66f), lampWarm, false);
                AddLight(w, hangar, lp + Vector3.down * 0.55f, new Color(1f, 0.86f, 0.64f), 1.75f, 16f);
            }

            // Наружные фонари над воротами и у вывески.
            for (int s = -1; s <= 1; s += 2)
            {
                Vector3 fp = new Vector3(s * 5.7f, 5.55f, HalfD + 0.48f);
                Box(w, hangar, "GateLampArm", fp + new Vector3(0f, 0.2f, -0.22f), new Vector3(0.12f, 0.12f, 0.5f), trim, false);
                Box(w, hangar, "GateLampHousing", fp, new Vector3(0.52f, 0.22f, 0.34f), trim, false);
                Box(w, hangar, "GateLampGlow", fp + new Vector3(0f, -0.12f, 0f), new Vector3(0.42f, 0.05f, 0.26f), lampWarm, false);
                AddLight(w, hangar, fp + new Vector3(0f, -0.45f, 0.35f), new Color(1f, 0.82f, 0.55f), 1.7f, 15f);
            }
            Vector3 signLamp = new Vector3(0f, 8.0f, HalfD + 0.65f);
            Box(w, hangar, "SignLampArm", signLamp + new Vector3(0f, 0.22f, -0.4f), new Vector3(0.12f, 0.12f, 0.85f), trim, false);
            Box(w, hangar, "SignLampHousing", signLamp, new Vector3(0.62f, 0.2f, 0.36f), trim, false);
            Box(w, hangar, "SignLampGlow", signLamp + new Vector3(0f, -0.11f, 0f), new Vector3(0.5f, 0.05f, 0.26f), lampWarm, false);
            AddLight(w, hangar, signLamp + new Vector3(0f, -0.42f, 0.3f), new Color(1f, 0.86f, 0.62f), 1.45f, 14f);

            // ================================================================
            //  Мастерская у правой стены: верстак, инструменты, механик
            // ================================================================
            float benchX = 10.25f;
            float benchZ = 3.0f;
            // Верстак.
            Box(w, hangar, "WorkbenchBase", new Vector3(10.4f, 0.52f, benchZ), new Vector3(0.95f, 0.9f, 4.6f), wallDark, true);
            Box(w, hangar, "WorkbenchTop", new Vector3(benchX, 1.01f, benchZ), new Vector3(1.16f, 0.12f, 4.8f), benchTop, true);
            Box(w, hangar, "WorkbenchEdge", new Vector3(9.66f, 1.01f, benchZ), new Vector3(0.06f, 0.16f, 4.84f), accent, false);
            for (int i = 0; i < 4; i++)
            {
                float z = benchZ - 1.65f + i * 1.1f;
                Box(w, hangar, "WorkbenchDrawer", new Vector3(9.91f, 0.62f, z), new Vector3(0.04f, 0.52f, 0.92f), M.Colored(new Color(0.22f, 0.29f, 0.3f)), false);
                Box(w, hangar, "WorkbenchHandle", new Vector3(9.88f, 0.8f, z), new Vector3(0.06f, 0.05f, 0.42f), M.Brass, false);
            }
            // Тиски, ящик с инструментами, подносы и детали на столе.
            Box(w, hangar, "BenchViceBase", new Vector3(9.88f, 1.15f, 1.05f), new Vector3(0.32f, 0.16f, 0.42f), trim, false);
            Box(w, hangar, "BenchViceJawA", new Vector3(9.8f, 1.3f, 1.05f), new Vector3(0.16f, 0.26f, 0.44f), trim, false);
            Box(w, hangar, "BenchViceJawB", new Vector3(9.98f, 1.3f, 1.05f), new Vector3(0.12f, 0.22f, 0.36f), M.Colored(new Color(0.5f, 0.52f, 0.54f)), false);
            Box(w, hangar, "Toolbox", new Vector3(10.25f, 1.22f, 3.9f), new Vector3(0.62f, 0.3f, 1.35f), toolboxRed, false);
            Box(w, hangar, "ToolboxLid", new Vector3(10.25f, 1.38f, 3.9f), new Vector3(0.66f, 0.05f, 1.39f), toolboxRed, false);
            Box(w, hangar, "ToolboxLatch", new Vector3(9.93f, 1.25f, 3.9f), new Vector3(0.04f, 0.16f, 0.28f), M.Brass, false);
            Box(w, hangar, "BenchPartsTray", new Vector3(10.1f, 1.09f, 2.2f), new Vector3(0.6f, 0.06f, 0.85f), trim, false);
            for (int i = 0; i < 5; i++)
            {
                Cyl(w, hangar, "TrayBolt", new Vector3(9.92f + (i % 2) * 0.2f, 1.15f, 1.95f + i * 0.14f),
                    new Vector3(0.09f, 0.045f, 0.09f), i % 2 == 0 ? M.Brass : M.Colored(new Color(0.6f, 0.62f, 0.64f)), false);
            }
            Cyl(w, hangar, "BenchOilCan", new Vector3(10.25f, 1.2f, 5.05f), new Vector3(0.24f, 0.14f, 0.24f), M.Colored(new Color(0.2f, 0.42f, 0.28f)), false);
            Cyl(w, hangar, "BenchOilCanSpout", new Vector3(10.2f, 1.35f, 4.98f), new Vector3(0.06f, 0.16f, 0.06f), M.Brass, false,
                new Vector3(28f, 0f, 0f));
            BoxRot(w, hangar, "BenchWrench", new Vector3(10.05f, 1.09f, 2.55f), new Vector3(0.52f, 0.05f, 0.1f),
                new Vector3(0f, 18f, 0f), M.Colored(new Color(0.66f, 0.68f, 0.7f)), false);
            // Настольная лампа над верстаком.
            Cyl(w, hangar, "BenchLampStem", new Vector3(10.55f, 1.35f, 0.85f), new Vector3(0.06f, 0.25f, 0.06f), trim, false);
            BoxRot(w, hangar, "BenchLampArm", new Vector3(10.38f, 1.62f, 0.9f), new Vector3(0.5f, 0.06f, 0.06f),
                new Vector3(0f, 0f, 22f), trim, false);
            Box(w, hangar, "BenchLampShade", new Vector3(10.12f, 1.64f, 0.95f), new Vector3(0.34f, 0.18f, 0.34f), accent, false);
            Box(w, hangar, "BenchLampGlow", new Vector3(10.12f, 1.54f, 0.95f), new Vector3(0.26f, 0.04f, 0.26f), lampWarm, false);
            AddLight(w, hangar, new Vector3(9.9f, 1.9f, 2.9f), new Color(1f, 0.84f, 0.58f), 1.35f, 7.2f);

            // Инструментальная стенка (перфорированный щит с инструментами).
            Box(w, hangar, "ToolWallBoard", new Vector3(HalfW - WallT - 0.04f, 2.7f, benchZ),
                new Vector3(0.08f, 1.9f, 4.9f), darkWood, false);
            Box(w, hangar, "ToolWallFrameT", new Vector3(HalfW - WallT - 0.07f, 3.68f, benchZ),
                new Vector3(0.06f, 0.12f, 5.05f), trim, false);
            Box(w, hangar, "ToolWallFrameB", new Vector3(HalfW - WallT - 0.07f, 1.72f, benchZ),
                new Vector3(0.06f, 0.12f, 5.05f), trim, false);
            Box(w, hangar, "ToolWallFrameL", new Vector3(HalfW - WallT - 0.07f, 2.7f, benchZ - 2.47f),
                new Vector3(0.06f, 1.96f, 0.12f), trim, false);
            Box(w, hangar, "ToolWallFrameR", new Vector3(HalfW - WallT - 0.07f, 2.7f, benchZ + 2.47f),
                new Vector3(0.06f, 1.96f, 0.12f), trim, false);
            // Висящие ключи и молотки.
            float toolX = HalfW - WallT - 0.11f;
            for (int i = 0; i < 5; i++)
            {
                float tz = 1.0f + i * 0.44f;
                float len = 0.55f + (i % 3) * 0.16f;
                Box(w, hangar, "HangingWrench", new Vector3(toolX, 3.05f - len * 0.5f, tz),
                    new Vector3(0.05f, len, 0.09f), M.Colored(new Color(0.68f, 0.7f, 0.72f)), false);
                Box(w, hangar, "HangingWrenchHead", new Vector3(toolX, 3.05f - len, tz),
                    new Vector3(0.06f, 0.16f, 0.2f), M.Colored(new Color(0.68f, 0.7f, 0.72f)), false);
            }
            Box(w, hangar, "HangingHammerHead", new Vector3(toolX, 2.85f, 3.55f), new Vector3(0.16f, 0.2f, 0.42f), trim, false);
            Box(w, hangar, "HangingHammerHandle", new Vector3(toolX, 2.5f, 3.55f), new Vector3(0.06f, 0.56f, 0.1f), wood, false);
            Box(w, hangar, "HangingSawBlade", new Vector3(toolX + 0.02f, 2.95f, 4.45f), new Vector3(0.03f, 0.5f, 0.72f), M.Colored(new Color(0.72f, 0.74f, 0.76f)), false);
            Box(w, hangar, "HangingSawHandle", new Vector3(toolX + 0.03f, 2.64f, 4.12f), new Vector3(0.07f, 0.3f, 0.24f), darkWood, false);
            Box(w, hangar, "WallShelf", new Vector3(HalfW - WallT - 0.28f, 4.0f, benchZ), new Vector3(0.48f, 0.07f, 4.4f), wood, false);
            for (int i = 0; i < 4; i++)
            {
                Cyl(w, hangar, "ShelfCan", new Vector3(HalfW - WallT - 0.3f, 4.16f, 1.3f + i * 1.05f),
                    new Vector3(0.24f, 0.12f, 0.24f), i % 2 == 0 ? accent : doorSteel, false);
            }

            // Механик стоит перед верстаком, лицом к въездной полосе.
            CampNpc npc = CampNpc.Create(w, hangar, new Vector3(8.25f, 0.062f, 3.05f), -90f);
            npc.gameObject.AddComponent<HangarMechanic>();

            // ================================================================
            //  Стеллажи, покрышки, бочки, подъёмник и запчасти
            // ================================================================
            // Стеллаж вдоль правой стены в глубине ангара.
            Box(w, hangar, "RackFrame", new Vector3(10.55f, 1.35f, -5.6f), new Vector3(1.0f, 2.6f, 4.4f), wallDark, true);
            for (int i = 0; i < 3; i++)
            {
                float sy = 0.72f + i * 0.78f;
                Box(w, hangar, "RackShelf", new Vector3(10.5f, sy, -5.6f), new Vector3(1.08f, 0.08f, 4.5f), benchTop, false);
                for (int k = 0; k < 4; k++)
                {
                    float sz = -7.3f + k * 1.12f;
                    if ((i + k) % 3 == 0)
                        Cyl(w, hangar, "RackDrum", new Vector3(10.48f, sy + 0.26f, sz), new Vector3(0.42f, 0.22f, 0.42f),
                            k % 2 == 0 ? accent : doorSteel, false);
                    else
                        Box(w, hangar, "RackCrate", new Vector3(10.45f, sy + 0.22f, sz), new Vector3(0.62f, 0.36f, 0.8f),
                            (i + k) % 2 == 0 ? wood : darkWood, false);
                }
            }
            // Стеллаж/шкаф вдоль левой стены у ворот (вне полосы въезда).
            Box(w, hangar, "SideCabinet", new Vector3(-10.45f, 1.05f, 5.2f), new Vector3(1.05f, 2.0f, 2.8f),
                M.Colored(new Color(0.24f, 0.3f, 0.3f)), true);
            Box(w, hangar, "SideCabinetTop", new Vector3(-10.4f, 2.08f, 5.2f), new Vector3(1.15f, 0.1f, 2.9f), benchTop, false);
            Box(w, hangar, "SideCabinetBottleA", new Vector3(-10.42f, 2.28f, 4.6f), new Vector3(0.26f, 0.3f, 0.26f), accent, false);
            Box(w, hangar, "SideCabinetBottleB", new Vector3(-10.42f, 2.33f, 5.0f), new Vector3(0.22f, 0.4f, 0.22f), doorSteel, false);
            Box(w, hangar, "SideCabinetBox", new Vector3(-10.42f, 2.24f, 5.8f), new Vector3(0.5f, 0.24f, 0.6f), wood, false);

            // Стопка покрышек.
            for (int i = 0; i < 5; i++)
            {
                float ty = 0.21f + i * 0.29f;
                Cyl(w, hangar, "TireStack", new Vector3(9.55f, ty, -10.6f), new Vector3(1.08f, 0.145f, 1.08f), rubber, i == 0);
                Cyl(w, hangar, "TireStackHub", new Vector3(9.55f, ty + 0.01f, -10.6f), new Vector3(0.52f, 0.15f, 0.52f), trim, false);
            }
            for (int i = 0; i < 3; i++)
            {
                float ty = 0.21f + i * 0.29f;
                Cyl(w, hangar, "TireStackB", new Vector3(8.15f, ty, -11.0f), new Vector3(1.02f, 0.145f, 1.02f), rubber, i == 0);
                Cyl(w, hangar, "TireStackBHub", new Vector3(8.15f, ty + 0.01f, -11.0f), new Vector3(0.5f, 0.15f, 0.5f), trim, false);
            }
            // Бочки.
            Cyl(w, hangar, "BarrelRed", new Vector3(-9.85f, 0.52f, -11.8f), new Vector3(0.64f, 0.46f, 0.64f), accent, true);
            Cyl(w, hangar, "BarrelRedRim", new Vector3(-9.85f, 0.72f, -11.8f), new Vector3(0.68f, 0.04f, 0.68f), trim, false);
            Cyl(w, hangar, "BarrelBlue", new Vector3(-9.05f, 0.52f, -12.15f), new Vector3(0.62f, 0.46f, 0.62f), doorSteel, true);
            Cyl(w, hangar, "BarrelBlueRim", new Vector3(-9.05f, 0.72f, -12.15f), new Vector3(0.66f, 0.04f, 0.66f), trim, false);
            Cyl(w, hangar, "GasTank", new Vector3(-10.3f, 0.95f, -3.6f), new Vector3(0.5f, 0.86f, 0.5f), M.Colored(new Color(0.28f, 0.45f, 0.36f)), true);
            Cyl(w, hangar, "GasTankCap", new Vector3(-10.3f, 1.88f, -3.6f), new Vector3(0.2f, 0.1f, 0.2f), M.Brass, false);
            // Кран-балка / подъёмник в глубине (вне полосы).
            Box(w, hangar, "HoistPost", new Vector3(-8.3f, 1.75f, -10.8f), new Vector3(0.34f, 3.4f, 0.34f), accent, true);
            Box(w, hangar, "HoistArm", new Vector3(-7.0f, 3.35f, -10.8f), new Vector3(2.9f, 0.26f, 0.3f), accent, false);
            BoxRot(w, hangar, "HoistBrace", new Vector3(-7.85f, 2.95f, -10.8f), new Vector3(1.6f, 0.14f, 0.14f),
                new Vector3(0f, 0f, 36f), accent, false);
            Box(w, hangar, "HoistChain", new Vector3(-5.75f, 2.4f, -10.8f), new Vector3(0.05f, 1.6f, 0.05f), trim, false);
            Box(w, hangar, "HoistHook", new Vector3(-5.75f, 1.6f, -10.8f), new Vector3(0.3f, 0.28f, 0.1f), trim, false);
            Box(w, hangar, "HoistCrate", new Vector3(-5.65f, 0.95f, -10.8f), new Vector3(0.95f, 0.7f, 0.95f), wood, true);

            // Ящики и запчасти вдоль стен (полоса въезда x -4.6..4.6 свободна).
            HouseFurniture.Crate(w, hangar, -9.3f, 1.2f, 8f, 0.82f);
            HouseFurniture.Crate(w, hangar, -8.4f, 1.75f, -10f, 0.72f);
            HouseFurniture.Crate(w, hangar, 9.2f, 1.8f, 9.2f, 0.76f);
            HouseFurniture.Barrel(w, hangar, -9.45f, 9.25f, true);
            HouseFurniture.Barrel(w, hangar, 9.7f, -8.4f, true);
            // Канистры и коробки у верстака.
            Box(w, hangar, "JerryCanA", new Vector3(9.7f, 0.32f, 5.9f), new Vector3(0.42f, 0.52f, 0.26f), accent, true);
            Box(w, hangar, "JerryCanB", new Vector3(9.72f, 0.32f, 6.3f), new Vector3(0.42f, 0.52f, 0.26f), doorSteel, true);
            Box(w, hangar, "PartsPile", new Vector3(-9.8f, 0.35f, 0.3f), new Vector3(0.8f, 0.58f, 0.7f), trim, true);
            Box(w, hangar, "PartsPileTop", new Vector3(-9.8f, 0.72f, 0.3f), new Vector3(0.55f, 0.18f, 0.5f), M.Colored(new Color(0.55f, 0.57f, 0.6f)), false);

            // Полезный лом в ангаре.
            ScrapPickup.Create(hangar.TransformPoint(new Vector3(-8.4f, 0.13f, -0.35f)), 12);
            ScrapPickup.Create(hangar.TransformPoint(new Vector3(9.0f, 0.13f, -7.2f)), 10);
            ScrapPickup.Create(hangar.TransformPoint(new Vector3(9.8f, 0.13f, 8.7f)), 9);

            // Уличные столбики-ограничители у въезда (вне полосы).
            for (int s = -1; s <= 1; s += 2)
            {
                Cyl(w, hangar, "DriveBollard", new Vector3(s * 5.75f, 0.55f, HalfD + 3.4f), new Vector3(0.38f, 0.55f, 0.38f), concrete, true);
                Cyl(w, hangar, "DriveBollardBand", new Vector3(s * 5.75f, 0.82f, HalfD + 3.4f), new Vector3(0.4f, 0.08f, 0.4f), yellow, false);
                Cyl(w, hangar, "DriveBollardBand2", new Vector3(s * 5.75f, 0.42f, HalfD + 3.4f), new Vector3(0.4f, 0.08f, 0.4f), trim, false);
            }

            Debug.Log("[Lazarus] Построен ангар-автомастерская у дороги: ворота " + (GateHalf * 2f) + "×" + GateH + " м, механик на месте.");
        }

        // =====================================================================
        //  Вспомогательные элементы
        // =====================================================================

        private static GameObject Box(WorldGenerator w, Transform parent, string name, Vector3 pos, Vector3 size,
            Material mat, bool collider)
        {
            return w.Prim(name, pos, size, mat, parent, collider);
        }

        private static GameObject BoxRot(WorldGenerator w, Transform parent, string name, Vector3 pos, Vector3 size,
            Vector3 euler, Material mat, bool collider)
        {
            return w.PrimEuler(name, pos, size, euler, mat, parent, collider);
        }

        private static GameObject Cyl(WorldGenerator w, Transform parent, string name, Vector3 pos, Vector3 scale,
            Material mat, bool collider, Vector3? euler = null)
        {
            return w.ShapeEuler(PrimitiveType.Cylinder, name, pos, scale, euler ?? Vector3.zero, mat, parent, collider);
        }

        private static void AddLight(WorldGenerator w, Transform parent, Vector3 localPos, Color color,
            float intensity, float range)
        {
            var go = new GameObject("HangarLight");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
        }
    }
}
