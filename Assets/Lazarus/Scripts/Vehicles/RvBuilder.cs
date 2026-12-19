using UnityEngine;

namespace Lazarus
{
    /// <summary>
    /// Процедурная сборка дома на колёсах: кабина водителя, жилой отсек с кухней, диванчиками, кроватью,
    /// маленьким туалетом, лестницей на крышу, дверьми, освещением, колёсами и визуалом апгрейдов.
    /// Локальные оси: +Z — вперёд, +X — правый борт, Y = 0 — уровень земли под корпусом.
    /// </summary>
    public static class RvBuilder
    {
        private const float FloorY = 0.78f;
        private const float CeilY = 4.00f;
        private const float WallT = 0.12f;
        private const float HalfW = 1.65f;               // внутренняя полуширина жилого отсека
        private const float SideX = HalfW + WallT * 0.5f; // центр боковой стены
        private const float ExtW = HalfW + WallT;         // наружная полуширина
        private const float RearExt = -5.16f;
        private const float FrontExt = 5.06f;
        private const float FrontAxleZ = 3.65f;
        private const float RearAxleZ = -3.25f;
        private const float WheelRadius = 0.54f;
        private const float SeatLift = 0.62f;            // подъём передних сидений
        private const float HatchX0 = -HalfW;
        private const float HatchX1 = 0.05f;
        private const float HatchZ0 = -1.95f;
        private const float HatchZ1 = 1.10f;

        public static RvController Build(WorldGenerator w, Vector3 worldPos, float yaw, Transform parent)
        {
            MaterialLibrary M = w.M;

            // Палитра под референс: кремово-серый кемпер с серебристо-серым низом,
            // тёмными стёклами и полосами беж/коричневый.
            Material paint = M.Colored(new Color(0.86f, 0.83f, 0.75f));
            Material paintShade = M.Colored(new Color(0.75f, 0.71f, 0.63f));
            Material stripe = M.Colored(new Color(0.76f, 0.65f, 0.48f));      // беж
            Material stripeDark = M.Colored(new Color(0.4f, 0.27f, 0.18f));    // коричневый
            Material roofMat = M.Colored(new Color(0.82f, 0.8f, 0.74f));
            Material silverLow = M.Colored(new Color(0.55f, 0.58f, 0.61f));    // серебристо-серый низ
            Material blackTrim = M.Colored(new Color(0.055f, 0.06f, 0.065f));  // чёрный бампер/кенгурятник/молдинги
            Material inner = M.Colored(new Color(0.9f, 0.86f, 0.76f));
            Material innerAccent = M.Colored(new Color(0.72f, 0.62f, 0.48f));
            Material floorMat = M.Colored(new Color(0.5f, 0.36f, 0.23f));
            Material floorDark = M.Colored(new Color(0.35f, 0.25f, 0.16f));
            Material wood = M.Wood;
            Material darkWood = M.Colored(new Color(0.33f, 0.22f, 0.13f));
            Material metal = M.DarkMetal;
            Material chrome = M.Colored(new Color(0.7f, 0.72f, 0.75f));
            Material rubber = M.Colored(new Color(0.08f, 0.08f, 0.09f));
            Material counter = M.Colored(new Color(0.36f, 0.38f, 0.4f));
            Material white = M.Colored(new Color(0.92f, 0.92f, 0.88f));
            Material cushion = M.Sofa;
            Material cushionBeige = M.Colored(new Color(0.78f, 0.7f, 0.56f));
            Material cushionDark = M.Colored(new Color(0.22f, 0.26f, 0.35f));
            Material blanket = M.Colored(new Color(0.52f, 0.2f, 0.17f));
            Material frame = M.Colored(new Color(0.2f, 0.17f, 0.14f));
            Material tile = M.Colored(new Color(0.8f, 0.82f, 0.8f));
            Material sinkMetal = M.Colored(new Color(0.62f, 0.64f, 0.66f));
            Material lampWarm = M.Lamp;
            Material lampRed = M.Mat("rvtaillight", new Color(0.9f, 0.14f, 0.1f), true);
            Material lampWhite = M.Mat("rvheadlight", new Color(1f, 0.94f, 0.78f), true);
            Material lampAmber = M.Mat("rvamber", new Color(1f, 0.62f, 0.16f), true);
            Material sawOrange = M.Colored(new Color(0.86f, 0.38f, 0.1f));
            // Тёмные тонированные стёкла кемпера.
            Material glass = M.TransparentGlass("rv_dark", new Color(0.06f, 0.09f, 0.12f), 0.68f);
            Material glassHi = M.TransparentGlass("rv_dark_hi", new Color(0.32f, 0.4f, 0.48f), 0.34f);
            Material floorPlankA = M.Colored(new Color(0.58f, 0.42f, 0.27f));
            Material floorPlankB = M.Colored(new Color(0.49f, 0.34f, 0.21f));
            Material towel = M.Colored(new Color(0.86f, 0.83f, 0.74f));
            Material towelBlue = M.Colored(new Color(0.35f, 0.5f, 0.62f));
            Material plantGreen = M.Colored(new Color(0.22f, 0.46f, 0.22f));
            Material terracotta = M.Colored(new Color(0.62f, 0.32f, 0.2f));
            Material screenDark = M.Colored(new Color(0.03f, 0.04f, 0.05f));
            Material bookRed = M.Colored(new Color(0.55f, 0.16f, 0.14f));
            Material bookBlue = M.Colored(new Color(0.16f, 0.3f, 0.5f));
            Material tileDark = M.Colored(new Color(0.52f, 0.56f, 0.55f));
            Material tarp = M.Colored(new Color(0.32f, 0.38f, 0.34f));

            var rvGo = new GameObject("RV · Дом на колёсах");
            Transform rvRoot = rvGo.transform;
            rvRoot.SetParent(parent, false);
            rvRoot.position = worldPos;
            rvRoot.rotation = Quaternion.Euler(0f, yaw, 0f);

            var body = new GameObject("Body").transform;
            body.SetParent(rvRoot, false);

            var controller = rvGo.AddComponent<RvController>();
            controller.body = body;
            controller.wheelBase = FrontAxleZ - RearAxleZ;
            controller.wheelRadius = WheelRadius;
            controller.frontAxleZ = FrontAxleZ;
            controller.rearAxleZ = RearAxleZ;
            var upgrades = rvGo.AddComponent<RvUpgrades>();
            upgrades.Controller = controller;

            // ================================================================
            //  Пол, рама, крыша
            // ================================================================
            float centerZ = (RearExt + FrontExt) * 0.5f;
            float lengthZ = FrontExt - RearExt;
            // Пол с вырезами под четыре колёсные арки: колесо (x 1.38..1.78) не должно проходить сквозь пол.
            float wellInX = 1.30f;          // внутренняя грань колёсной ниши
            float wellHalfZ = 0.63f;        // половина длины ниши вдоль Z
            float slabY = FloorY - 0.09f;
            float innerY = FloorY + 0.006f;
            float[] segZ0 = { RearExt, RearAxleZ + wellHalfZ, FrontAxleZ + wellHalfZ };
            float[] segZ1 = { RearAxleZ - wellHalfZ, FrontAxleZ - wellHalfZ, FrontExt };
            Box(w, body, "FloorSlab", new Vector3(0f, slabY, centerZ), new Vector3(wellInX * 2f, 0.18f, lengthZ), floorMat, true);
            for (int s = -1; s <= 1; s += 2)
            {
                float cx = s * (wellInX + ExtW) * 0.5f;
                float cw = ExtW - wellInX;
                for (int i = 0; i < 3; i++)
                {
                    float len = segZ1[i] - segZ0[i];
                    if (len < 0.02f) continue;
                    Box(w, body, "FloorSlab", new Vector3(cx, slabY, (segZ0[i] + segZ1[i]) * 0.5f),
                        new Vector3(cw, 0.18f, len), floorMat, true);
                }
            }
            float innerZ0 = RearExt + 0.08f, innerZ1 = FrontExt - 0.08f;
            Box(w, body, "FloorInner", new Vector3(0f, innerY, (innerZ0 + innerZ1) * 0.5f),
                new Vector3(wellInX * 2f, 0.012f, innerZ1 - innerZ0), floorMat, false);
            for (int s = -1; s <= 1; s += 2)
            {
                float cx = s * (wellInX + (HalfW - 0.02f)) * 0.5f;
                float cw = (HalfW - 0.02f) - wellInX;
                for (int i = 0; i < 3; i++)
                {
                    float z0 = Mathf.Max(segZ0[i], innerZ0);
                    float z1 = Mathf.Min(segZ1[i], innerZ1);
                    if (z1 - z0 < 0.02f) continue;
                    Box(w, body, "FloorInner", new Vector3(cx, innerY, (z0 + z1) * 0.5f),
                        new Vector3(cw, 0.012f, z1 - z0), floorMat, false);
                }
            }
            // Деревянный настил из чередующихся досок в жилом отсеке (в кабине остаётся коврик).
            for (int i = 0; i < 6; i++)
            {
                float px = -1.0f + i * 0.4f;
                Box(w, body, "FloorPlank", new Vector3(px, FloorY + 0.014f, -1.44f),
                    new Vector3(0.386f, 0.012f, 7.06f), i % 2 == 0 ? floorPlankA : floorPlankB, false);
            }
            // Колёсные ниши: полукруглые кожухи вокруг колёс (видны из салона как округлые арки)
            // и невидимые коллайдеры, чтобы игрок не проваливался в вырез пола.
            for (int s = -1; s <= 1; s += 2)
            {
                for (int a = 0; a < 2; a++)
                {
                    float az = a == 0 ? FrontAxleZ : RearAxleZ;
                    float archR = WheelRadius + 0.08f;
                    Cyl(w, body, "WheelWellArch", new Vector3(s * (wellInX + 0.0375f), WheelRadius, az),
                        new Vector3(archR * 2f, 0.0375f, archR * 2f), floorDark, false, new Vector3(0f, 0f, 90f));
                    // Тёмный кант по верхней дуге внутри салона.
                    for (int k = -4; k <= 4; k++)
                    {
                        float deg = k * 20f;
                        float rad = deg * Mathf.Deg2Rad;
                        BoxRot(w, body, "WheelWellTrim",
                            new Vector3(s * (wellInX - 0.004f), WheelRadius + Mathf.Cos(rad) * (archR + 0.012f),
                                az + Mathf.Sin(rad) * (archR + 0.012f)),
                            new Vector3(0.02f, 0.06f, 0.145f), new Vector3(deg, 0f, 0f), frame, false);
                    }
                    var wellBlock = new GameObject("WheelWellBlock");
                    wellBlock.transform.SetParent(body, false);
                    wellBlock.transform.localPosition = new Vector3(s * (wellInX + ExtW) * 0.5f, 0.855f, az);
                    var wellBox = wellBlock.AddComponent<BoxCollider>();
                    wellBox.size = new Vector3(ExtW - wellInX, 0.61f, wellHalfZ * 2f);
                }
            }
            Box(w, body, "Chassis", new Vector3(0f, 0.47f, centerZ), new Vector3(2.7f, 0.26f, 9.55f), metal, true);
            Box(w, body, "ChassisRailL", new Vector3(-1.16f, 0.58f, centerZ), new Vector3(0.16f, 0.2f, 9.8f), metal, false);
            Box(w, body, "ChassisRailR", new Vector3(1.16f, 0.58f, centerZ), new Vector3(0.16f, 0.2f, 9.8f), metal, false);
            // Массивные чёрные бамперы (передний — с кенгурятником, см. BuildFrontBullBar).
            Box(w, body, "RearBumper", new Vector3(0f, 0.62f, RearExt - 0.12f), new Vector3(3.58f, 0.32f, 0.3f), blackTrim, true);
            Box(w, body, "FrontBumper", new Vector3(0f, 0.66f, FrontExt + 0.16f), new Vector3(3.64f, 0.46f, 0.46f), blackTrim, true);

            // Большой проём под лестницу на крышу: x [-1.65..0.05], z [-1.95..1.10].
            float hatchX0 = HatchX0, hatchX1 = HatchX1, hatchZ0 = HatchZ0, hatchZ1 = HatchZ1;
            float roofH = CeilY + 0.14f;
            float roofCenterY = CeilY + 0.07f;
            float roofLen = FrontExt - RearExt;
            float roofCenterZ = centerZ;
            float rightW = ExtW - hatchX1;
            Box(w, body, "RoofRight", new Vector3(hatchX1 + rightW * 0.5f, roofCenterY, roofCenterZ),
                new Vector3(rightW, 0.14f, roofLen), roofMat, true);
            // Крыша левее люка: сплошные участки спереди и сзади люка + узкая полоса вдоль борта.
            float leftW = hatchX1 - (-ExtW);
            float leftCenterX = (-ExtW + hatchX1) * 0.5f;
            float frontLen = FrontExt - hatchZ1;
            Box(w, body, "RoofLeftFront", new Vector3(leftCenterX, roofCenterY, hatchZ1 + frontLen * 0.5f),
                new Vector3(leftW, 0.14f, frontLen), roofMat, true);
            float backLen = hatchZ0 - RearExt;
            Box(w, body, "RoofLeftRear", new Vector3(leftCenterX, roofCenterY, RearExt + backLen * 0.5f),
                new Vector3(leftW, 0.14f, backLen), roofMat, true);
            float edgeW = hatchX0 - (-ExtW);
            Box(w, body, "RoofLeftEdge", new Vector3(-ExtW + edgeW * 0.5f, roofCenterY, (hatchZ0 + hatchZ1) * 0.5f),
                new Vector3(edgeW, 0.14f, hatchZ1 - hatchZ0), roofMat, true);
            // Обшивка потолка в жилом отсеке (с большим проёмом под лестницу) и кабине (декор).
            float ceilCx = (hatchX0 + hatchX1) * 0.5f;
            float ceilW = hatchX1 - hatchX0;
            Box(w, body, "CeilingPanelLivingRight", new Vector3((hatchX1 + HalfW) * 0.5f, CeilY - 0.02f, -1.44f),
                new Vector3(HalfW - hatchX1, 0.03f, 7.20f), inner, false);
            Box(w, body, "CeilingPanelLivingLeftRear", new Vector3(ceilCx, CeilY - 0.02f, (-5.04f + hatchZ0) * 0.5f),
                new Vector3(ceilW, 0.03f, hatchZ0 + 5.04f), inner, false);
            Box(w, body, "CeilingPanelLivingLeftFront", new Vector3(ceilCx, CeilY - 0.02f, (hatchZ1 + 2.16f) * 0.5f),
                new Vector3(ceilW, 0.03f, 2.16f - hatchZ1), inner, false);
            Box(w, body, "CeilingPanelCab", new Vector3(0f, CeilY - 0.02f, 3.55f), new Vector3(HalfW * 2f, 0.03f, 2.78f), inner, false);
            // Люк: приподнятая крышка и рама.
            Box(w, body, "HatchFrameFront", new Vector3(ceilCx, roofH + 0.02f, hatchZ1 + 0.03f), new Vector3(ceilW + 0.06f, 0.05f, 0.08f), metal, false);
            Box(w, body, "HatchFrameSide", new Vector3(hatchX1 + 0.03f, roofH + 0.02f, (hatchZ0 + hatchZ1) * 0.5f), new Vector3(0.08f, 0.05f, hatchZ1 - hatchZ0), metal, false);
            BoxRot(w, body, "HatchLid", new Vector3(ceilCx, roofH + 0.52f, hatchZ1 + 0.34f),
                new Vector3(ceilW - 0.12f, 0.06f, 1.15f), new Vector3(-68f, 0f, 0f), roofMat, false);

            // ================================================================
            //  Наружные стены
            // ================================================================

            // --- Левый борт, жилой отсек: окно z -3.95..-2.55, y 2.0..3.05 ---
            const float sideX = SideX;
            WallSegZ(w, body, "WallL", -sideX, -5.10f, -3.95f, 0.60f, CeilY, paint);
            WallSegZ(w, body, "WallL", -sideX, -2.55f, 2.16f, 0.60f, CeilY, paint);
            WallSegZ(w, body, "WallL", -sideX, -3.95f, -2.55f, 0.60f, 2.00f, paint);
            WallSegZ(w, body, "WallL", -sideX, -3.95f, -2.55f, 3.05f, CeilY, paint);
            WindowX(w, body, -sideX, 2.525f, -3.25f, 1.40f, 1.05f, glass, frame);
            // Левая стена кабины: окно z 2.75..4.35, y 1.95..3.25.
            WallSegZ(w, body, "WallCabL", -sideX, 2.28f, 2.75f, 0.60f, CeilY, paint);
            WallSegZ(w, body, "WallCabL", -sideX, 4.35f, 4.94f, 0.60f, CeilY, paint);
            WallSegZ(w, body, "WallCabL", -sideX, 2.75f, 4.35f, 0.60f, 1.95f, paint);
            WallSegZ(w, body, "WallCabL", -sideX, 2.75f, 4.35f, 3.25f, CeilY, paint);
            WindowX(w, body, -sideX, 2.60f, 3.55f, 1.60f, 1.30f, glass, frame);

            // --- Правый борт, жилой отсек: окно кухни z -1.85..-0.45, y 2.05..3.05; дверь z 0.40..1.34 ---
            WallSegZ(w, body, "WallR", sideX, -5.10f, -1.85f, 0.60f, CeilY, paint);
            WallSegZ(w, body, "WallR", sideX, -1.85f, -0.45f, 0.60f, 2.05f, paint);
            WallSegZ(w, body, "WallR", sideX, -1.85f, -0.45f, 3.05f, CeilY, paint);
            WallSegZ(w, body, "WallR", sideX, -0.45f, 0.40f, 0.60f, CeilY, paint);
            WallSegZ(w, body, "WallR", sideX, 0.40f, 1.34f, 2.98f, CeilY, paint);
            WallSegZ(w, body, "WallR", sideX, 1.34f, 2.16f, 0.60f, CeilY, paint);
            WindowX(w, body, sideX, 2.55f, -1.15f, 1.40f, 1.00f, glass, frame);
            // Правая стена кабины.
            WallSegZ(w, body, "WallCabR", sideX, 2.28f, 2.75f, 0.60f, CeilY, paint);
            WallSegZ(w, body, "WallCabR", sideX, 4.35f, 4.94f, 0.60f, CeilY, paint);
            WallSegZ(w, body, "WallCabR", sideX, 2.75f, 4.35f, 0.60f, 1.95f, paint);
            WallSegZ(w, body, "WallCabR", sideX, 2.75f, 4.35f, 3.25f, CeilY, paint);
            WindowX(w, body, sideX, 2.60f, 3.55f, 1.60f, 1.30f, glass, frame);

            // --- Задняя стена: окно x -1.05..-0.25, y 2.05..3.05 ---
            float rearZ = -5.10f;
            WallSegX(w, body, "WallRear", rearZ, -ExtW, -1.05f, 0.60f, CeilY, paint);
            WallSegX(w, body, "WallRear", rearZ, -0.25f, ExtW, 0.60f, CeilY, paint);
            WallSegX(w, body, "WallRear", rearZ, -1.05f, -0.25f, 0.60f, 2.05f, paint);
            WallSegX(w, body, "WallRear", rearZ, -1.05f, -0.25f, 3.05f, CeilY, paint);
            WindowZ(w, body, rearZ, 2.55f, -0.65f, 0.80f, 1.00f, glass, frame);

            // --- Передняя стена кабины: лобовое стекло ---
            float frontZ = 5.00f;
            Box(w, body, "FrontLower", new Vector3(0f, 1.275f, frontZ), new Vector3(ExtW * 2f, 1.35f, WallT), paint, true);
            Box(w, body, "FrontTopBand", new Vector3(0f, 3.775f, frontZ), new Vector3(ExtW * 2f, 0.45f, WallT), paint, true);
            Box(w, body, "FrontPillarL", new Vector3(-SideX, 2.75f, frontZ), new Vector3(WallT, 1.60f, WallT), paint, true);
            Box(w, body, "FrontPillarR", new Vector3(SideX, 2.75f, frontZ), new Vector3(WallT, 1.60f, WallT), paint, true);
            Box(w, body, "Windshield", new Vector3(0f, 2.75f, frontZ), new Vector3(HalfW * 2f, 1.60f, 0.07f), glass, true);
            Box(w, body, "WindshieldDivider", new Vector3(0f, 2.75f, frontZ - 0.02f), new Vector3(0.05f, 1.6f, 0.06f), frame, false);

            // --- Перегородка кабина/жилой отсек с дверью ---
            float partZ = 2.22f;
            WallSegX(w, body, "Partition", partZ, -HalfW, -0.52f, FloorY, CeilY, inner);
            WallSegX(w, body, "Partition", partZ, 0.52f, HalfW, FloorY, CeilY, inner);
            WallSegX(w, body, "Partition", partZ, -0.52f, 0.52f, 3.03f, CeilY, inner);
            Box(w, body, "PartTrimL", new Vector3(-0.55f, 1.905f, partZ), new Vector3(0.07f, 2.25f, 0.19f), frame, false);
            Box(w, body, "PartTrimR", new Vector3(0.55f, 1.905f, partZ), new Vector3(0.07f, 2.25f, 0.19f), frame, false);
            Box(w, body, "PartTrimTop", new Vector3(0f, 3.06f, partZ), new Vector3(1.17f, 0.07f, 0.19f), frame, false);
            CreateDoor(w, body, "CabDoor", new Vector3(0f, FloorY, partZ), true, 1.04f, 2.25f, -100f,
                darkWood, innerAccent, M.Brass, false);

            // ================================================================
            //  Внутренняя отделка: панели-вагонка по стенам, плинтусы, коврики
            // ================================================================
            Box(w, body, "WainscotL", new Vector3(-HalfW + 0.016f, FloorY + 0.54f, -1.44f), new Vector3(0.03f, 1.06f, 7.08f), innerAccent, false);
            Box(w, body, "WainscotRailL", new Vector3(-HalfW + 0.034f, FloorY + 1.10f, -1.44f), new Vector3(0.05f, 0.07f, 7.08f), darkWood, false);
            Box(w, body, "WainscotBaseL", new Vector3(-HalfW + 0.03f, FloorY + 0.07f, -1.44f), new Vector3(0.06f, 0.12f, 7.08f), darkWood, false);
            Box(w, body, "WainscotR", new Vector3(HalfW - 0.016f, FloorY + 0.54f, -3.66f), new Vector3(0.03f, 1.06f, 2.76f), innerAccent, false);
            Box(w, body, "WainscotRailR", new Vector3(HalfW - 0.034f, FloorY + 1.10f, -3.66f), new Vector3(0.05f, 0.07f, 2.76f), darkWood, false);
            Box(w, body, "WainscotBaseR", new Vector3(HalfW - 0.03f, FloorY + 0.07f, -3.66f), new Vector3(0.06f, 0.12f, 2.76f), darkWood, false);
            Box(w, body, "WainscotRear", new Vector3(0f, FloorY + 0.54f, rearZ + 0.076f), new Vector3(HalfW * 2f - 0.06f, 1.06f, 0.028f), innerAccent, false);
            Box(w, body, "WainscotRailRear", new Vector3(0f, FloorY + 1.10f, rearZ + 0.10f), new Vector3(HalfW * 2f - 0.06f, 0.07f, 0.05f), darkWood, false);
            // Коврик у входа и полка для обуви.
            Box(w, body, "EntryMat", new Vector3(0.86f, FloorY + 0.03f, 0.87f), new Vector3(0.95f, 0.02f, 0.8f), frame, false);
            // Крючки для одежды на перегородке со стороны салона.
            Box(w, body, "CoatBoard", new Vector3(0.98f, 2.12f, partZ - 0.075f), new Vector3(0.8f, 0.12f, 0.035f), darkWood, false);
            for (int i = 0; i < 4; i++)
            {
                float hx = 0.68f + i * 0.2f;
                Cyl(w, body, "CoatHook", new Vector3(hx, 2.07f, partZ - 0.10f), new Vector3(0.035f, 0.06f, 0.035f), M.Brass, false);
                Box(w, body, "CoatHookTip", new Vector3(hx, 2.02f, partZ - 0.135f), new Vector3(0.03f, 0.03f, 0.09f), M.Brass, false);
            }
            // Настенный термометр/щиток у двери.
            Box(w, body, "WallSwitch", new Vector3(0.9f, 2.6f, partZ - 0.075f), new Vector3(0.14f, 0.18f, 0.03f), white, false);
            Box(w, body, "WallSwitchRocker", new Vector3(0.9f, 2.6f, partZ - 0.095f), new Vector3(0.06f, 0.1f, 0.02f), frame, false);

            // ================================================================
            //  Входная дверь с правого борта и ступеньки
            // ================================================================
            Box(w, body, "EntryTrimTop", new Vector3(sideX, 2.99f, 0.87f), new Vector3(0.19f, 0.08f, 1.05f), frame, false);
            Box(w, body, "EntryTrimA", new Vector3(sideX, 1.88f, 0.38f), new Vector3(0.19f, 2.22f, 0.07f), frame, false);
            Box(w, body, "EntryTrimB", new Vector3(sideX, 1.88f, 1.36f), new Vector3(0.19f, 2.22f, 0.07f), frame, false);
            Box(w, body, "EntryThreshold", new Vector3(sideX, FloorY + 0.01f, 0.87f), new Vector3(0.2f, 0.03f, 0.97f), metal, false);
            CreateDoor(w, body, "EntryDoor", new Vector3(sideX, FloorY, 0.87f), false, 0.94f, 2.20f, -100f,
                paintShade, stripe, M.Brass, true);
            // Ступеньки: 0.52 -> 0.26 -> пол 0.78.
            float stepUpperX = ExtW + 0.225f;
            float stepLowerX = ExtW + 0.675f;
            Box(w, body, "StepUpper", new Vector3(stepUpperX, 0.47f, 0.87f), new Vector3(0.45f, 0.10f, 1.04f), metal, true);
            Box(w, body, "StepUpperGrip", new Vector3(stepUpperX + 0.005f, 0.522f, 0.87f), new Vector3(0.4f, 0.012f, 0.94f), stripeDark, false);
            Box(w, body, "StepLower", new Vector3(stepLowerX, 0.21f, 0.87f), new Vector3(0.45f, 0.10f, 1.04f), metal, true);
            Box(w, body, "StepLowerGrip", new Vector3(stepLowerX + 0.005f, 0.262f, 0.87f), new Vector3(0.4f, 0.012f, 0.94f), stripeDark, false);
            Box(w, body, "StepBracketA", new Vector3(ExtW + 0.06f, 0.34f, 0.5f), new Vector3(0.06f, 0.22f, 0.08f), metal, false);
            Box(w, body, "StepBracketB", new Vector3(ExtW + 0.06f, 0.34f, 1.24f), new Vector3(0.06f, 0.22f, 0.08f), metal, false);

            // ================================================================
            //  Туалетная комната в задней правой части
            // ================================================================
            // Стена между кроватью и туалетом.
            Box(w, body, "ToiletWallSide", new Vector3(0.22f, 2.39f, -4.295f), new Vector3(0.08f, 3.22f, 1.57f), inner, true);
            // Передняя стена туалета с дверным проёмом x 0.44..1.30, y 0.78..2.93.
            float toiletDoorX = 0.87f;
            Box(w, body, "ToiletWallFrontL", new Vector3(0.31f, 2.39f, -3.55f), new Vector3(0.26f, 3.22f, 0.08f), inner, true);
            Box(w, body, "ToiletWallFrontR", new Vector3(1.475f, 2.39f, -3.55f), new Vector3(0.35f, 3.22f, 0.08f), inner, true);
            Box(w, body, "ToiletWallTop", new Vector3(0.87f, 3.465f, -3.55f), new Vector3(0.86f, 1.07f, 0.08f), inner, true);
            Box(w, body, "ToiletTrimA", new Vector3(0.43f, 1.88f, -3.55f), new Vector3(0.06f, 2.18f, 0.14f), frame, false);
            Box(w, body, "ToiletTrimB", new Vector3(1.31f, 1.88f, -3.55f), new Vector3(0.06f, 2.18f, 0.14f), frame, false);
            Box(w, body, "ToiletTrimTop", new Vector3(0.87f, 2.95f, -3.55f), new Vector3(0.94f, 0.06f, 0.14f), frame, false);
            CreateDoor(w, body, "ToiletDoor", new Vector3(toiletDoorX, FloorY, -3.55f), true, 0.86f, 2.15f, -100f,
                wood, darkWood, M.Brass, false);
            // Унитаз.
            Box(w, body, "ToiletPedestal", new Vector3(0.77f, 0.94f, -4.78f), new Vector3(0.34f, 0.32f, 0.36f), white, true);
            Box(w, body, "ToiletBowl", new Vector3(0.77f, 1.16f, -4.68f), new Vector3(0.44f, 0.14f, 0.54f), white, true);
            Box(w, body, "ToiletTank", new Vector3(0.77f, 1.47f, -4.95f), new Vector3(0.46f, 0.5f, 0.15f), white, true);
            Box(w, body, "ToiletLid", new Vector3(0.77f, 1.245f, -4.68f), new Vector3(0.4f, 0.035f, 0.48f), tile, false);
            Box(w, body, "ToiletButton", new Vector3(0.77f, 1.73f, -4.9f), new Vector3(0.12f, 0.03f, 0.08f), chrome, false);
            // Крошечная раковина, зеркало, бумага, светильник.
            Box(w, body, "ToiletSink", new Vector3(1.49f, 1.5f, -4.05f), new Vector3(0.28f, 0.13f, 0.36f), white, true);
            Cyl(w, body, "ToiletFaucet", new Vector3(1.57f, 1.66f, -4.05f), new Vector3(0.05f, 0.1f, 0.05f), chrome, false);
            Box(w, body, "ToiletMirror", new Vector3(1.612f, 2.1f, -4.05f), new Vector3(0.02f, 0.66f, 0.48f), M.Glass, false);
            Cyl(w, body, "ToiletPaper", new Vector3(0.29f, 1.32f, -4.25f), new Vector3(0.13f, 0.07f, 0.13f), white, false,
                new Vector3(0f, 0f, 90f));
            // Кафель на стенах санузла, плитка на полу, коврик, полотенце и полочка с флаконами.
            Box(w, body, "ToiletTileFloor", new Vector3(0.78f, FloorY + 0.024f, -4.31f), new Vector3(1.0f, 0.012f, 1.42f), tileDark, false);
            Box(w, body, "ToiletMat", new Vector3(0.72f, FloorY + 0.036f, -4.02f), new Vector3(0.6f, 0.014f, 0.42f), towelBlue, false);
            Box(w, body, "ToiletTileBack", new Vector3(0.96f, 2.05f, -5.03f), new Vector3(1.36f, 1.7f, 0.02f), tile, false);
            Box(w, body, "ToiletTileRight", new Vector3(1.632f, 2.05f, -4.31f), new Vector3(0.02f, 1.7f, 1.4f), tile, false);
            Box(w, body, "ToiletTileLeft", new Vector3(0.268f, 2.05f, -4.31f), new Vector3(0.02f, 1.7f, 1.4f), tile, false);
            // Бортик кафеля — вертикальные планки по нижнему краю плитки на стенах (а не плита в воздухе).
            Box(w, body, "ToiletTileTrimBack", new Vector3(0.96f, 1.215f, -5.015f), new Vector3(1.36f, 0.05f, 0.03f), frame, false);
            Box(w, body, "ToiletTileTrimRight", new Vector3(1.618f, 1.215f, -4.31f), new Vector3(0.03f, 0.05f, 1.4f), frame, false);
            Box(w, body, "ToiletTileTrimLeft", new Vector3(0.282f, 1.215f, -4.31f), new Vector3(0.03f, 0.05f, 1.4f), frame, false);
            // Полотенце на кольце у раковины.
            Cyl(w, body, "TowelRing", new Vector3(0.29f, 2.32f, -4.6f), new Vector3(0.04f, 0.04f, 0.04f), chrome, false, new Vector3(0f, 0f, 90f));
            Box(w, body, "Towel", new Vector3(0.33f, 2.02f, -4.6f), new Vector3(0.07f, 0.56f, 0.3f), towelBlue, false);
            // Полочка над бачком с флаконами.
            Box(w, body, "ToiletShelf", new Vector3(0.77f, 2.12f, -4.94f), new Vector3(0.56f, 0.035f, 0.16f), darkWood, false);
            for (int i = 0; i < 3; i++)
            {
                Material bottleMat = i == 0 ? towelBlue : (i == 1 ? terracotta : white);
                // Полка: верх 2.1375. Флакон стоит на полке (низ 2.1375), крышка — на горлышке флакона.
                Cyl(w, body, "ToiletBottle", new Vector3(0.6f + i * 0.16f, 2.1825f, -4.94f), new Vector3(0.075f, 0.09f, 0.075f), bottleMat, false);
                Cyl(w, body, "ToiletBottleCap", new Vector3(0.6f + i * 0.16f, 2.2425f, -4.94f), new Vector3(0.035f, 0.03f, 0.035f), frame, false);
            }
            Box(w, body, "ToiletVent", new Vector3(0.96f, 3.90f, -4.31f), new Vector3(0.34f, 0.12f, 0.34f), white, false);
            AddRoomLight(w, body, "ToiletLight", new Vector3(0.92f, 3.80f, -4.2f), new Color(1f, 0.88f, 0.68f), 0.9f, 4.2f);

            // ================================================================
            //  Лестница на крышу (левая сторона, подъём от кабины к корме)
            // ================================================================
            // Широкая лестница: нижняя ступень на z = 1.17, верхняя вровень с задней кромкой люка (z = -1.95).
            const int steps = 12;
            float rise = (roofH - FloorY) / steps; // 0.28
            const float run = 0.26f;
            float stairX = -0.85f;
            float stairW = 1.5f;
            float stairStart = hatchZ0 + steps * run; // 1.17
            for (int i = 0; i < steps; i++)
            {
                float top = FloorY + (i + 1) * rise;
                float zc = stairStart - (i + 0.5f) * run;
                float h = top - FloorY;
                Box(w, body, "RvStairStep", new Vector3(stairX, FloorY + h * 0.5f, zc),
                    new Vector3(stairW, h, run + 0.015f), i % 2 == 0 ? wood : floorDark, true);
            }
            // Поручень вдоль правого края лестницы (декор).
            float railX = stairX + stairW * 0.5f + 0.02f;
            float railZ0 = stairStart - 0.12f, railZ1 = hatchZ0;
            float railY0 = 1.55f, railY1 = roofH + 0.56f;
            float railDy = railY1 - railY0, railDz = railZ0 - railZ1;
            float railLen = Mathf.Sqrt(railDy * railDy + railDz * railDz);
            float railAngle = Mathf.Atan2(railDy, railDz) * Mathf.Rad2Deg;
            BoxRot(w, body, "StairRail", new Vector3(railX, (railY0 + railY1) * 0.5f, (railZ0 + railZ1) * 0.5f),
                new Vector3(0.06f, 0.07f, railLen), new Vector3(railAngle, 0f, 0f), darkWood, false);
            for (int i = 0; i < steps; i += 3)
            {
                float zc = stairStart - (i + 0.5f) * run;
                float stepTop = FloorY + (i + 1) * rise;
                float t = Mathf.InverseLerp(railZ0, railZ1, zc);
                float railY = Mathf.Lerp(railY0, railY1, t);
                float postH = Mathf.Max(0.1f, railY - stepTop);
                Box(w, body, "StairRailPost", new Vector3(railX, stepTop + postH * 0.5f, zc),
                    new Vector3(0.05f, postH, 0.05f), darkWood, false);
            }

            // Ограждение на крыше по периметру жилого отсека и вокруг люка (сзади люк открыт для выхода с лестницы).
            // Переднюю часть крыши занимает высокая надстройка над кабиной (alpine shell).
            float roofRailX = ExtW - 0.07f;
            AddRoofRail(w, body, new Vector3(-roofRailX, roofH, -4.98f), new Vector3(-roofRailX, roofH, 1.66f), roofMat, 4);
            AddRoofRail(w, body, new Vector3(roofRailX, roofH, -4.98f), new Vector3(roofRailX, roofH, 1.66f), roofMat, 4);
            AddRoofRail(w, body, new Vector3(-roofRailX, roofH, -4.98f), new Vector3(roofRailX, roofH, -4.98f), roofMat, 3);
            AddRoofRail(w, body, new Vector3(-roofRailX, roofH, 1.66f), new Vector3(roofRailX, roofH, 1.66f), roofMat, 3);
            AddRoofRail(w, body, new Vector3(hatchX1 + 0.07f, roofH, hatchZ0), new Vector3(hatchX1 + 0.07f, roofH, hatchZ1), roofMat, 3);
            AddRoofRail(w, body, new Vector3(hatchX0, roofH, hatchZ1 + 0.02f), new Vector3(hatchX1 + 0.07f, roofH, hatchZ1 + 0.02f), roofMat, 2);
            // Кондиционер и вентиляция на крыше.
            // Кондиционер стоит на крыше надстройки (её верх — roofH + 0.60).
            Box(w, body, "RoofAC", new Vector3(0.45f, roofH + 0.74f, 2.75f), new Vector3(0.8f, 0.28f, 1.05f), white, true);
            Box(w, body, "RoofACGrille", new Vector3(0.45f, roofH + 0.89f, 2.75f), new Vector3(0.62f, 0.02f, 0.8f), metal, false);
            Box(w, body, "RoofVent", new Vector3(0.95f, roofH + 0.08f, -1.35f), new Vector3(0.55f, 0.16f, 0.55f), roofMat, true);
            // Высокая надстройка над кабиной (alpine shell) и багажник с боксом и баком на крыше.
            BuildAlpineShell(w, body, roofH, paint, glass, frame, blackTrim, chrome);
            BuildRoofRack(w, body, roofH, cream: paint, black: blackTrim, alloy: chrome);

            // ================================================================
            //  Кабина: сиденья, панель, руль, рычаг
            // ================================================================
            // Панель (поднята под высокие сиденья и уровень глаз посередине лобового стекла).
            Box(w, body, "Dashboard", new Vector3(0f, 1.62f, 4.78f), new Vector3(HalfW * 2f - 0.06f, 1.50f, 0.32f), metal, true);
            Box(w, body, "DashboardTop", new Vector3(0f, 2.40f, 4.76f), new Vector3(HalfW * 2f - 0.04f, 0.08f, 0.4f), frame, false);
            Box(w, body, "DashboardCluster", new Vector3(-0.72f, 2.46f, 4.74f), new Vector3(0.5f, 0.18f, 0.24f), frame, false);
            for (int i = 0; i < 2; i++)
            {
                Cyl(w, body, "Gauge", new Vector3(-0.86f + i * 0.26f, 2.06f, 4.605f), new Vector3(0.15f, 0.015f, 0.15f),
                    M.Mat("rvgauge", new Color(0.45f, 0.85f, 0.9f), true), false, new Vector3(90f, 0f, 0f));
            }
            Box(w, body, "DashVents", new Vector3(0.6f, 2.08f, 4.605f), new Vector3(0.8f, 0.16f, 0.03f), frame, false);
            Box(w, body, "GloveBox", new Vector3(0.72f, 1.38f, 4.605f), new Vector3(0.8f, 0.28f, 0.03f), innerAccent, false);
            // Руль.
            var steer = new GameObject("SteeringWheel").transform;
            steer.SetParent(body, false);
            steer.localPosition = new Vector3(-0.72f, 2.20f, 4.12f);
            steer.localRotation = Quaternion.Euler(64f, 0f, 0f);
            Cyl(w, steer, "Rim", Vector3.zero, new Vector3(0.46f, 0.028f, 0.46f), frame, false);
            Cyl(w, steer, "RimInner", Vector3.zero, new Vector3(0.34f, 0.032f, 0.34f), metal, false);
            for (int i = 0; i < 3; i++)
            {
                BoxRot(w, steer, "Spoke", new Vector3(0f, 0f, 0f), new Vector3(0.42f, 0.035f, 0.055f),
                    new Vector3(0f, i * 60f, 0f), chrome, false);
            }
            Cyl(w, steer, "Hub", Vector3.zero, new Vector3(0.14f, 0.055f, 0.14f), chrome, false);
            controller.steeringWheel = steer;
            Cyl(w, body, "SteerColumn", new Vector3(-0.72f, 2.10f, 4.39f), new Vector3(0.09f, 0.24f, 0.09f), metal, false,
                new Vector3(64f, 0f, 0f));

            // Сиденья и посадочные точки. Выход — рядом с сиденьем внутри салона:
            // свободное место на полу кабины перед водительским/пассажирским местом (впереди перегородки).
            RvSeat driverSeat = BuildSeat(w, body, controller, "DriverSeat", -0.72f, 3.42f, RvSeatKind.Driver,
                new Vector3(-0.72f, FloorY + 0.03f, 2.72f), cushion, cushionDark, frame, metal);
            RvSeat passengerSeat = BuildSeat(w, body, controller, "PassengerSeat", 0.72f, 3.42f, RvSeatKind.Passenger,
                new Vector3(0.72f, FloorY + 0.03f, 2.72f), cushion, cushionDark, frame, metal);
            controller.driverSeat = driverSeat;
            controller.passengerSeat = passengerSeat;
            // Центральная консоль с рычагом.
            Box(w, body, "CenterConsole", new Vector3(0f, 0.96f, 3.8f), new Vector3(0.22f, 0.36f, 1.1f), frame, true);
            Cyl(w, body, "GearLever", new Vector3(0f, 1.24f, 4.0f), new Vector3(0.04f, 0.16f, 0.04f), chrome, false);
            w.Shape(PrimitiveType.Sphere, "GearKnob", new Vector3(0f, 1.42f, 4.0f), Vector3.one * 0.1f, M.Brass, body, false);
            // Коврик кабины.
            Box(w, body, "CabMat", new Vector3(0f, FloorY + 0.015f, 3.6f), new Vector3(1.7f, 0.02f, 2.0f), frame, false);
            // Внутренние дверные карты с подлокотниками, ручками и стеклоподъёмниками.
            for (int s = -1; s <= 1; s += 2)
            {
                Box(w, body, "CabDoorCard", new Vector3(s * (HalfW - 0.022f), 1.56f, 3.55f), new Vector3(0.04f, 0.72f, 1.5f), innerAccent, false);
                Box(w, body, "CabDoorCardTop", new Vector3(s * (HalfW - 0.03f), 1.93f, 3.55f), new Vector3(0.06f, 0.05f, 1.54f), darkWood, false);
                Box(w, body, "CabDoorArmrest", new Vector3(s * (HalfW - 0.075f), 1.78f, 3.42f), new Vector3(0.11f, 0.07f, 0.5f), frame, false);
                Box(w, body, "CabDoorHandle", new Vector3(s * (HalfW - 0.07f), 1.86f, 4.02f), new Vector3(0.035f, 0.04f, 0.16f), chrome, false);
                Cyl(w, body, "CabWindowCrank", new Vector3(s * (HalfW - 0.06f), 2.04f, 3.02f), new Vector3(0.1f, 0.025f, 0.1f), chrome, false,
                    new Vector3(0f, 0f, 90f));
                Box(w, body, "CabDoorPocket", new Vector3(s * (HalfW - 0.05f), 1.36f, 3.15f), new Vector3(0.025f, 0.2f, 0.36f), frame, false);
                // Солнцезащитный козырёк над лобовым стеклом.
                BoxRot(w, body, "SunVisor", new Vector3(s * 0.76f, 3.48f, 4.8f), new Vector3(0.62f, 0.04f, 0.3f),
                    new Vector3(18f, 0f, 0f), innerAccent, false);
                // Ремень безопасности на стойке перегородки.
                Box(w, body, "SeatBelt", new Vector3(s * 0.8f, 2.56f, partZ + 0.075f), new Vector3(0.085f, 0.78f, 0.025f), frame, false);
                Box(w, body, "SeatBeltBuckle", new Vector3(s * 0.8f, 2.2f, partZ + 0.09f), new Vector3(0.06f, 0.1f, 0.04f), metal, false);
            }
            // Салонное зеркало заднего вида.
            Box(w, body, "RearViewMirrorFrame", new Vector3(0f, 3.4f, 4.84f), new Vector3(0.36f, 0.12f, 0.035f), frame, false);
            Box(w, body, "RearViewMirrorGlass", new Vector3(0f, 3.4f, 4.86f), new Vector3(0.3f, 0.075f, 0.012f), M.Glass, false);
            // Магнитола с экраном и ручками на передней панели.
            Box(w, body, "DashRadio", new Vector3(0f, 2.12f, 4.605f), new Vector3(0.38f, 0.2f, 0.03f), frame, false);
            Box(w, body, "DashRadioScreen", new Vector3(0f, 2.13f, 4.588f), new Vector3(0.22f, 0.11f, 0.015f),
                M.Mat("rvradio", new Color(0.3f, 0.72f, 0.82f), true), false);
            for (int i = -1; i <= 1; i += 2)
                Cyl(w, body, "DashRadioKnob", new Vector3(i * 0.145f, 2.12f, 4.585f), new Vector3(0.055f, 0.02f, 0.055f), chrome, false,
                    new Vector3(90f, 0f, 0f));
            // Подстаканники и ручник на центральной консоли.
            for (int i = 0; i < 2; i++)
            {
                Cyl(w, body, "CupHolder", new Vector3(0f, 1.15f, 3.38f + i * 0.16f), new Vector3(0.1f, 0.02f, 0.1f), frame, false);
                Cyl(w, body, "CupHolderInner", new Vector3(0f, 1.16f, 3.38f + i * 0.16f), new Vector3(0.075f, 0.022f, 0.075f), metal, false);
            }
            BoxRot(w, body, "Handbrake", new Vector3(0f, 1.25f, 3.72f), new Vector3(0.045f, 0.045f, 0.24f), new Vector3(-24f, 0f, 0f), metal, false);
            Box(w, body, "HandbrakeGrip", new Vector3(0f, 1.33f, 3.62f), new Vector3(0.06f, 0.06f, 0.1f), frame, false);
            // Педали в ногах водителя.
            for (int i = 0; i < 3; i++)
            {
                BoxRot(w, body, "Pedal", new Vector3(-0.92f + i * 0.17f, 1.06f, 4.5f), new Vector3(0.11f, 0.2f, 0.035f),
                    new Vector3(18f, 0f, 0f), metal, false);
            }

            // ================================================================
            //  Кухня у правого борта
            // ================================================================
            float kitX0 = 1.02f, kitX1 = HalfW;
            float kitCX = (kitX0 + kitX1) * 0.5f;
            float kitW = kitX1 - kitX0;
            float kitZ0 = -2.25f, kitZ1 = 0.25f;
            float kitLen = kitZ1 - kitZ0;
            float kitCZ = (kitZ0 + kitZ1) * 0.5f;
            Box(w, body, "KitchenBase", new Vector3(kitCX, FloorY + 0.45f, kitCZ), new Vector3(kitW, 0.9f, kitLen), innerAccent, true);
            Box(w, body, "KitchenKick", new Vector3(kitCX - 0.01f, FloorY + 0.06f, kitCZ), new Vector3(kitW - 0.04f, 0.12f, kitLen), frame, false);
            Box(w, body, "KitchenTop", new Vector3(kitCX - 0.02f, FloorY + 0.935f, kitCZ), new Vector3(kitW + 0.04f, 0.07f, kitLen + 0.08f), counter, true);
            Box(w, body, "KitchenBacksplash", new Vector3(HalfW - 0.025f, FloorY + 1.12f, kitCZ), new Vector3(0.03f, 0.3f, kitLen), tile, false);
            for (int i = 0; i < 6; i++)
                Box(w, body, "BacksplashTileLine", new Vector3(HalfW - 0.042f, FloorY + 1.12f, kitZ0 + 0.2f + i * 0.42f),
                    new Vector3(0.01f, 0.28f, 0.018f), tileDark, false);
            // Дверцы и ручки (за духовкой; секция под мойкой и столом — три дверцы).
            for (int i = 0; i < 3; i++)
            {
                float z = -1.38f + i * 0.6f;
                Box(w, body, "KitchenDoor", new Vector3(kitX0 - 0.015f, FloorY + 0.46f, z), new Vector3(0.025f, 0.7f, 0.56f), wood, false);
                Box(w, body, "KitchenHandle", new Vector3(kitX0 - 0.04f, FloorY + 0.68f, z), new Vector3(0.03f, 0.04f, 0.2f), chrome, false);
            }
            // Мойка под окном.
            float sinkZ = -1.1f;
            Box(w, body, "SinkBasin", new Vector3(kitCX - 0.03f, FloorY + 0.975f, sinkZ), new Vector3(0.38f, 0.035f, 0.56f), sinkMetal, false);
            Box(w, body, "SinkInner", new Vector3(kitCX - 0.03f, FloorY + 0.985f, sinkZ), new Vector3(0.3f, 0.03f, 0.48f), frame, false);
            Cyl(w, body, "FaucetStem", new Vector3(HalfW - 0.08f, FloorY + 1.16f, sinkZ), new Vector3(0.045f, 0.17f, 0.045f), chrome, false);
            BoxRot(w, body, "FaucetSpout", new Vector3(HalfW - 0.14f, FloorY + 1.33f, sinkZ), new Vector3(0.2f, 0.045f, 0.045f),
                new Vector3(0f, 0f, 0f), chrome, false);
            Cyl(w, body, "FaucetTip", new Vector3(HalfW - 0.235f, FloorY + 1.30f, sinkZ), new Vector3(0.04f, 0.05f, 0.04f), chrome, false);
            Box(w, body, "Sponge", new Vector3(kitCX + 0.08f, FloorY + 0.995f, sinkZ + 0.28f), new Vector3(0.1f, 0.04f, 0.07f), lampAmber, false);
            // Плита у задней стенки кухни.
            float stoveZ = -1.97f;
            Box(w, body, "StoveTop", new Vector3(kitCX - 0.02f, FloorY + 0.978f, stoveZ), new Vector3(0.52f, 0.03f, 0.54f), frame, false);
            for (int i = 0; i < 2; i++)
                Cyl(w, body, "Burner", new Vector3(kitCX - 0.02f, FloorY + 0.998f, stoveZ - 0.13f + i * 0.26f),
                    new Vector3(0.22f, 0.012f, 0.22f), metal, false);
            for (int i = 0; i < 3; i++)
                Cyl(w, body, "StoveKnob", new Vector3(kitX0 - 0.035f, FloorY + 0.84f, stoveZ - 0.15f + i * 0.15f),
                    new Vector3(0.055f, 0.02f, 0.055f), chrome, false, new Vector3(0f, 0f, 90f));
            Box(w, body, "OvenFront", new Vector3(kitX0 - 0.015f, FloorY + 0.42f, stoveZ), new Vector3(0.025f, 0.6f, 0.54f), frame, false);
            Box(w, body, "OvenHandle", new Vector3(kitX0 - 0.045f, FloorY + 0.66f, stoveZ), new Vector3(0.03f, 0.04f, 0.44f), chrome, false);
            Box(w, body, "OvenGlass", new Vector3(kitX0 - 0.03f, FloorY + 0.4f, stoveZ), new Vector3(0.012f, 0.3f, 0.36f), screenDark, false);
            Box(w, body, "OvenTowel", new Vector3(kitX0 - 0.065f, FloorY + 0.45f, stoveZ + 0.06f), new Vector3(0.025f, 0.36f, 0.18f), towel, false);
            // Чайник и кастрюля на плите.
            Cyl(w, body, "Kettle", new Vector3(kitCX - 0.02f, FloorY + 1.105f, stoveZ + 0.13f), new Vector3(0.2f, 0.115f, 0.2f), chrome, false);
            Cyl(w, body, "KettleLid", new Vector3(kitCX - 0.02f, FloorY + 1.245f, stoveZ + 0.13f), new Vector3(0.12f, 0.025f, 0.12f), frame, false);
            BoxRot(w, body, "KettleHandle", new Vector3(kitCX - 0.02f, FloorY + 1.285f, stoveZ + 0.13f), new Vector3(0.03f, 0.03f, 0.18f),
                new Vector3(0f, 0f, 90f), frame, false);
            Cyl(w, body, "Pot", new Vector3(kitCX - 0.02f, FloorY + 1.078f, stoveZ - 0.13f), new Vector3(0.24f, 0.085f, 0.24f), metal, false);
            Cyl(w, body, "PotLid", new Vector3(kitCX - 0.02f, FloorY + 1.173f, stoveZ - 0.13f), new Vector3(0.25f, 0.015f, 0.25f), chrome, false);
            Cyl(w, body, "PotKnob", new Vector3(kitCX - 0.02f, FloorY + 1.208f, stoveZ - 0.13f), new Vector3(0.06f, 0.02f, 0.06f), frame, false);
            // Разделочная доска, сушилка с тарелками, чашки и полка со специями у окна.
            Box(w, body, "CuttingBoard", new Vector3(kitCX + 0.02f, FloorY + 0.983f, 0.04f), new Vector3(0.34f, 0.025f, 0.36f), wood, false);
            Cyl(w, body, "BreadLoaf", new Vector3(kitCX + 0.02f, FloorY + 1.043f, 0.06f), new Vector3(0.15f, 0.05f, 0.24f), stripe, false);
            Box(w, body, "DishRack", new Vector3(kitCX + 0.04f, FloorY + 0.975f, -0.5f), new Vector3(0.32f, 0.035f, 0.32f), metal, false);
            for (int i = 0; i < 3; i++)
                Cyl(w, body, "Plate", new Vector3(kitCX + 0.04f, FloorY + 1.1f, -0.58f + i * 0.07f), new Vector3(0.22f, 0.012f, 0.22f), white, false,
                    new Vector3(90f, 0f, 0f));
            for (int i = 0; i < 2; i++)
                Cyl(w, body, "Mug", new Vector3(kitCX - 0.08f + i * 0.2f, FloorY + 1.03f, -0.28f), new Vector3(0.09f, 0.055f, 0.09f),
                    i == 0 ? white : bookBlue, false);
            Box(w, body, "SpiceShelf", new Vector3(HalfW - 0.09f, FloorY + 1.52f, -0.12f), new Vector3(0.18f, 0.035f, 0.46f), darkWood, false);
            for (int i = 0; i < 4; i++)
            {
                Cyl(w, body, "SpiceJar", new Vector3(HalfW - 0.09f, FloorY + 1.6f, -0.29f + i * 0.11f), new Vector3(0.075f, 0.06f, 0.075f),
                    i % 2 == 0 ? terracotta : (i == 1 ? lampAmber : plantGreen), false);
            }
            // Верхние шкафчики над окном и компактная вытяжка над плитой.
            float upperY = 3.55f;
            Box(w, body, "UpperCabinet", new Vector3(HalfW - 0.16f, upperY, kitCZ), new Vector3(0.32f, 0.56f, kitLen), wood, true);
            for (int i = 0; i < 4; i++)
            {
                float z = kitZ0 + 0.34f + i * 0.6f;
                Box(w, body, "UpperDoor", new Vector3(HalfW - 0.325f, upperY, z), new Vector3(0.02f, 0.47f, 0.55f), innerAccent, false);
                Box(w, body, "UpperHandle", new Vector3(HalfW - 0.345f, upperY - 0.16f, z), new Vector3(0.03f, 0.1f, 0.035f), chrome, false);
            }
            Box(w, body, "UpperCornice", new Vector3(HalfW - 0.14f, upperY + 0.3f, kitCZ), new Vector3(0.36f, 0.055f, kitLen + 0.04f), darkWood, false);
            Box(w, body, "RangeHood", new Vector3(HalfW - 0.18f, 2.5f, stoveZ - 0.07f), new Vector3(0.36f, 0.16f, 0.4f), counter, false);
            // Короб вытяжки доведён до нижней кромки верхнего шкафчика (3.27) и примыкает к стене.
            Box(w, body, "RangeHoodDuct", new Vector3(HalfW - 0.08f, 2.92f, stoveZ - 0.07f), new Vector3(0.16f, 0.70f, 0.24f), counter, false);
            Box(w, body, "UnderCabinetGlow", new Vector3(HalfW - 0.18f, upperY - 0.3f, kitCZ), new Vector3(0.06f, 0.03f, kitLen - 0.24f), lampWarm, false);

            // Холодильник в переднем правом углу.
            float fridgeX = HalfW - 0.34f;
            Box(w, body, "Fridge", new Vector3(fridgeX, FloorY + 0.92f, 1.79f), new Vector3(0.64f, 1.84f, 0.68f), tile, true);
            Box(w, body, "FridgeDoor", new Vector3(fridgeX - 0.325f, FloorY + 0.92f, 1.79f), new Vector3(0.03f, 1.72f, 0.6f), white, false);
            Box(w, body, "FridgeHandle", new Vector3(fridgeX - 0.35f, FloorY + 1.1f, 1.53f), new Vector3(0.03f, 0.5f, 0.04f), chrome, false);
            Box(w, body, "FridgeSeam", new Vector3(fridgeX - 0.34f, FloorY + 1.3f, 1.79f), new Vector3(0.03f, 0.025f, 0.6f), frame, false);
            for (int i = 0; i < 4; i++)
                Box(w, body, "FridgeMagnet", new Vector3(fridgeX - 0.348f, FloorY + 1.52f - (i % 2) * 0.2f, 1.66f + (i / 2) * 0.2f),
                    new Vector3(0.02f, 0.06f, 0.06f), i % 2 == 0 ? lampAmber : bookBlue, false);
            Box(w, body, "FridgeNote", new Vector3(fridgeX - 0.346f, FloorY + 0.78f, 1.68f), new Vector3(0.012f, 0.2f, 0.16f), white, false);

            // ================================================================
            //  Диванчики, столик, кровать, ковёр
            // ================================================================
            // Диванчик у левого борта перед кроватью (не заходит на лестницу и на кожух задней арки).
            Box(w, body, "SofaBase", new Vector3(-1.31f, FloorY + 0.22f, -2.26f), new Vector3(0.62f, 0.44f, 0.72f), frame, true);
            Box(w, body, "SofaSeat", new Vector3(-1.27f, FloorY + 0.5f, -2.26f), new Vector3(0.58f, 0.14f, 0.68f), cushion, false);
            Box(w, body, "SofaBack", new Vector3(-1.59f, FloorY + 0.78f, -2.26f), new Vector3(0.12f, 0.66f, 0.72f), cushionDark, false);
            Box(w, body, "SofaArmA", new Vector3(-1.29f, FloorY + 0.6f, -1.96f), new Vector3(0.62f, 0.36f, 0.12f), frame, false);
            Box(w, body, "SofaArmB", new Vector3(-1.29f, FloorY + 0.6f, -2.56f), new Vector3(0.62f, 0.36f, 0.12f), frame, false);
            Box(w, body, "SofaPillow", new Vector3(-1.39f, FloorY + 0.76f, -2.15f), new Vector3(0.12f, 0.34f, 0.34f), blanket, false);
            Box(w, body, "SofaPillow2", new Vector3(-1.4f, FloorY + 0.73f, -2.4f), new Vector3(0.12f, 0.3f, 0.3f), cushionBeige, false);
            Box(w, body, "SofaThrow", new Vector3(-1.26f, FloorY + 0.585f, -2.34f), new Vector3(0.5f, 0.035f, 0.42f), towelBlue, false);
            // Маленький столик перед диванчиком: чашка, книга и растения.
            Box(w, body, "CoffeeTableTop", new Vector3(-0.69f, FloorY + 0.46f, -2.31f), new Vector3(0.34f, 0.05f, 0.62f), wood, true);
            Box(w, body, "CoffeeTableLeg", new Vector3(-0.69f, FloorY + 0.23f, -2.31f), new Vector3(0.1f, 0.46f, 0.1f), frame, false);
            Box(w, body, "CoffeeTableShelf", new Vector3(-0.69f, FloorY + 0.16f, -2.31f), new Vector3(0.26f, 0.03f, 0.5f), darkWood, false);
            Box(w, body, "TableBook", new Vector3(-0.68f, FloorY + 0.51f, -2.46f), new Vector3(0.2f, 0.045f, 0.28f), bookRed, false);
            Box(w, body, "TableBookPages", new Vector3(-0.68f, FloorY + 0.51f, -2.46f), new Vector3(0.19f, 0.02f, 0.25f), white, false);
            Cyl(w, body, "TableMug", new Vector3(-0.74f, FloorY + 0.53f, -2.16f), new Vector3(0.08f, 0.05f, 0.08f), white, false);
            Cyl(w, body, "TablePlantPot", new Vector3(-0.62f, FloorY + 0.53f, -2.14f), new Vector3(0.11f, 0.05f, 0.11f), terracotta, false);
            w.Shape(PrimitiveType.Sphere, "TablePlantLeaves", new Vector3(-0.62f, FloorY + 0.64f, -2.14f), new Vector3(0.18f, 0.15f, 0.18f),
                plantGreen, body, false);
            // Шторки на окнах жилой зоны и кухни.
            AddCurtainsX(w, body, -HalfW + 0.037f, 3.12f, -3.25f, 1.7f, 1.2f, towel, darkWood);
            AddCurtainsX(w, body, HalfW - 0.037f, 3.12f, -1.15f, 1.7f, 1.2f, towel, darkWood);
            AddCurtainsX(w, body, -HalfW + 0.037f, 3.26f, 3.55f, 1.9f, 1.25f, towel, darkWood);
            AddCurtainsX(w, body, HalfW - 0.037f, 3.26f, 3.55f, 1.9f, 1.25f, towel, darkWood);
            Box(w, body, "RearCurtainRod", new Vector3(-0.65f, 3.12f, rearZ + 0.11f), new Vector3(1.12f, 0.035f, 0.035f), darkWood, false);
            Box(w, body, "RearCurtainL", new Vector3(-1.13f, 2.56f, rearZ + 0.11f), new Vector3(0.22f, 1.15f, 0.05f), towel, false);
            Box(w, body, "RearCurtainR", new Vector3(-0.17f, 2.56f, rearZ + 0.11f), new Vector3(0.22f, 1.15f, 0.05f), towel, false);
            // Книжная полка над диванчиком.
            Box(w, body, "WallShelf", new Vector3(-HalfW + 0.09f, 3.62f, -2.2f), new Vector3(0.18f, 0.04f, 0.9f), darkWood, false);
            for (int i = 0; i < 5; i++)
                BoxRot(w, body, "ShelfBook", new Vector3(-HalfW + 0.1f, 3.77f, -2.55f + i * 0.17f), new Vector3(0.14f, 0.26f, 0.05f),
                    new Vector3(0f, 0f, i == 4 ? 12f : 0f), i % 3 == 0 ? bookRed : (i % 3 == 1 ? bookBlue : plantGreen), false);
            // Пространство у перегородки слева свободно для подхода к широкой лестнице на крышу.
            // Ковёр в проходе.
            Box(w, body, "Rug", new Vector3(0.35f, FloorY + 0.018f, -0.85f), new Vector3(0.9f, 0.018f, 1.7f), M.Rug, false);
            Box(w, body, "RugStripe", new Vector3(0.35f, FloorY + 0.03f, -0.85f), new Vector3(0.3f, 0.014f, 1.5f), innerAccent, false);

            // Кровать у левого борта в корме; слева подрезана под кожух задней арки (x >= -1.29).
            float bedX = -0.69f, bedW = 1.20f;
            Box(w, body, "BedBase", new Vector3(bedX, FloorY + 0.18f, -3.9f), new Vector3(bedW, 0.36f, 2.2f), darkWood, true);
            Box(w, body, "BedMattress", new Vector3(bedX, FloorY + 0.46f, -3.9f), new Vector3(bedW - 0.06f, 0.2f, 2.12f), white, true);
            Box(w, body, "BedBlanket", new Vector3(bedX + 0.02f, FloorY + 0.57f, -4.15f), new Vector3(bedW - 0.08f, 0.06f, 1.45f), blanket, false);
            Box(w, body, "BedPillow", new Vector3(bedX - 0.01f, FloorY + 0.63f, -3.02f), new Vector3(0.80f, 0.14f, 0.36f), white, false);
            Box(w, body, "BedPillow2", new Vector3(bedX + 0.33f, FloorY + 0.65f, -3.06f), new Vector3(0.46f, 0.12f, 0.32f), towelBlue, false);
            Box(w, body, "BedBlanketFold", new Vector3(bedX + 0.02f, FloorY + 0.615f, -3.5f), new Vector3(bedW - 0.1f, 0.05f, 0.36f), white, false);
            Box(w, body, "BedHeadboard", new Vector3(bedX, FloorY + 0.62f, -2.78f), new Vector3(bedW, 0.7f, 0.07f), darkWood, false);
            // Ящики под кроватью со стороны прохода.
            for (int i = 0; i < 3; i++)
            {
                float dz = -4.45f + i * 0.55f;
                Box(w, body, "BedDrawer", new Vector3(bedX + bedW * 0.5f + 0.002f, FloorY + 0.2f, dz), new Vector3(0.025f, 0.26f, 0.48f), innerAccent, false);
                Box(w, body, "BedDrawerHandle", new Vector3(bedX + bedW * 0.5f + 0.022f, FloorY + 0.22f, dz), new Vector3(0.03f, 0.035f, 0.16f), chrome, false);
            }
            // Полка с книгами и ночник над кроватью.
            Box(w, body, "BedShelf", new Vector3(-HalfW + 0.09f, 2.62f, -4.45f), new Vector3(0.18f, 0.04f, 0.86f), darkWood, false);
            for (int i = 0; i < 4; i++)
                Box(w, body, "BedBook", new Vector3(-HalfW + 0.1f, 2.76f, -4.76f + i * 0.16f), new Vector3(0.13f, 0.24f, 0.05f),
                    i % 2 == 0 ? bookBlue : bookRed, false);
            Box(w, body, "BedSconceBase", new Vector3(-HalfW + 0.03f, 2.75f, -4.95f), new Vector3(0.06f, 0.16f, 0.16f), M.Brass, false);
            Cyl(w, body, "BedSconceShade", new Vector3(-HalfW + 0.16f, 2.8f, -4.95f), new Vector3(0.24f, 0.1f, 0.24f), lampWarm, false,
                new Vector3(0f, 0f, 90f));

            // Декор: картина, часы, растение на полке.
            Box(w, body, "WallArt", new Vector3(-1.635f, 2.25f, -2.1f), new Vector3(0.03f, 0.54f, 0.72f), stripeDark, false);
            Box(w, body, "WallArtInner", new Vector3(-1.612f, 2.25f, -2.1f), new Vector3(0.02f, 0.42f, 0.6f), innerAccent, false);
            // Часы висят на внутренней поверхности задней стены (z = -5.04).
            Cyl(w, body, "WallClock", new Vector3(0.2f, 3.0f, -5.03f), new Vector3(0.34f, 0.02f, 0.34f), white, false,
                new Vector3(90f, 0f, 0f));
            // Передний светильник полностью под правой панелью потолка (x >= 0.05), не над проёмом люка.
            Box(w, body, "CeilingLightLivingFront", new Vector3(0.85f, CeilY - 0.06f, -0.5f), new Vector3(0.9f, 0.05f, 0.22f), lampWarm, false);
            Box(w, body, "CeilingLightLivingRear", new Vector3(0.3f, CeilY - 0.06f, -3.2f), new Vector3(0.8f, 0.05f, 0.22f), lampWarm, false);
            Box(w, body, "CeilingLightCab", new Vector3(0f, CeilY - 0.06f, 3.3f), new Vector3(0.5f, 0.05f, 0.2f), lampWarm, false);
            AddRoomLight(w, body, "LivingLightFront", new Vector3(0.85f, 3.45f, -0.6f), new Color(1f, 0.87f, 0.68f), 1.5f, 6.5f);
            AddRoomLight(w, body, "LivingLightRear", new Vector3(0.25f, 3.45f, -3.3f), new Color(1f, 0.84f, 0.62f), 1.3f, 6.0f);
            AddRoomLight(w, body, "CabLight", new Vector3(0f, 3.45f, 3.5f), new Color(1f, 0.88f, 0.7f), 1.2f, 5.5f);

            // ================================================================
            //  Внешний декор под референс: серебристо-серый низ, молдинги, полосы беж/коричневый,
            //  зеркала, решётка радиатора, круглые/прямоугольные фары, массивный бампер с кенгурятником
            // ================================================================
            BuildLowerCladding(w, body, silverLow, blackTrim);
            BuildMoldings(w, body, blackTrim, silverLow);
            BuildStripes(w, body, stripe, stripeDark);
            // Зеркала боковые: кронштейн, корпус, тёмное стекло.
            for (int s = -1; s <= 1; s += 2)
            {
                Box(w, body, "MirrorArm", new Vector3(s * (ExtW + 0.17f), 2.42f, 4.62f), new Vector3(0.34f, 0.05f, 0.05f), blackTrim, false);
                Box(w, body, "MirrorArmDrop", new Vector3(s * (ExtW + 0.33f), 2.34f, 4.62f), new Vector3(0.05f, 0.16f, 0.05f), blackTrim, false);
                Box(w, body, "MirrorHousing", new Vector3(s * (ExtW + 0.34f), 2.42f, 4.62f), new Vector3(0.09f, 0.36f, 0.22f), blackTrim, false);
                Box(w, body, "MirrorGlass", new Vector3(s * (ExtW + 0.295f), 2.42f, 4.62f), new Vector3(0.015f, 0.29f, 0.16f), M.Glass, false);
            }
            // Круглые основные фары и прямоугольные поворотники/габариты.
            for (int s = -1; s <= 1; s += 2)
            {
                Cyl(w, body, "HeadlightBezel", new Vector3(s * 1.18f, 1.30f, FrontExt + 0.045f), new Vector3(0.36f, 0.025f, 0.36f), chrome, false,
                    new Vector3(90f, 0f, 0f));
                Cyl(w, body, "Headlight", new Vector3(s * 1.18f, 1.30f, FrontExt + 0.065f), new Vector3(0.28f, 0.02f, 0.28f), lampWhite, false,
                    new Vector3(90f, 0f, 0f));
                Box(w, body, "TurnSignal", new Vector3(s * 1.18f, 1.04f, FrontExt + 0.04f), new Vector3(0.32f, 0.08f, 0.035f), lampAmber, false);
                // Задние фонари: вертикальные красные + оранжевые секции.
                Box(w, body, "TailLight", new Vector3(s * 1.48f, 1.25f, RearExt - 0.035f), new Vector3(0.2f, 0.42f, 0.05f), lampRed, false);
                Box(w, body, "TailIndicator", new Vector3(s * 1.48f, 0.99f, RearExt - 0.035f), new Vector3(0.2f, 0.09f, 0.05f), lampAmber, false);
                // Прямоугольные противотуманки в массивном бампере.
                Box(w, body, "FogBezel", new Vector3(s * 1.18f, 0.67f, FrontExt + 0.395f), new Vector3(0.32f, 0.17f, 0.045f), chrome, false);
                Box(w, body, "FogLight", new Vector3(s * 1.18f, 0.67f, FrontExt + 0.42f), new Vector3(0.25f, 0.11f, 0.02f), lampWhite, false);
            }
            // Решётка радиатора между фарами: чёрная вставка с хромированными ламелями.
            Box(w, body, "FrontGrille", new Vector3(0f, 1.30f, FrontExt + 0.03f), new Vector3(1.5f, 0.36f, 0.05f), blackTrim, false);
            for (int i = 0; i < 4; i++)
                Box(w, body, "GrilleBar", new Vector3(0f, 1.185f + i * 0.078f, FrontExt + 0.06f), new Vector3(1.44f, 0.024f, 0.03f), chrome, false);
            Box(w, body, "GrilleSurroundTop", new Vector3(0f, 1.495f, FrontExt + 0.05f), new Vector3(1.56f, 0.03f, 0.035f), chrome, false);
            Box(w, body, "GrilleSurroundBottom", new Vector3(0f, 1.105f, FrontExt + 0.05f), new Vector3(1.56f, 0.03f, 0.035f), chrome, false);
            Box(w, body, "FrontPlate", new Vector3(0f, 0.67f, FrontExt + 0.405f), new Vector3(0.62f, 0.16f, 0.03f), white, false);
            Box(w, body, "RearPlate", new Vector3(0f, 1.10f, RearExt - 0.03f), new Vector3(0.62f, 0.16f, 0.03f), white, false);
            // Кенгурятник на переднем бампере (чёрные трубы, всегда виден).
            BuildFrontBullBar(w, body, blackTrim, metal);
            // Деталировка экстерьера: дворники, козырёк, решётка, маркеры, маркиза, лестница на крышу, лючки.
            BuildExteriorDetails(w, body, paintShade, paint, stripe, blackTrim, chrome, metal, glassHi, lampAmber, lampRed, lampWarm, stripeDark);
            // Маркиза над входом.
            Cyl(w, body, "AwningRoll", new Vector3(ExtW + 0.12f, 3.62f, 0.9f), new Vector3(0.16f, 1.45f, 0.16f), stripe, false,
                new Vector3(90f, 0f, 0f));
            Box(w, body, "Exhaust", new Vector3(1.5f, 0.45f, -4.2f), new Vector3(0.08f, 0.08f, 1.6f), metal, false);
            // Фара-прожектор (реальный источник света).
            var headGo = new GameObject("RvHeadlightLight");
            headGo.transform.SetParent(body, false);
            headGo.transform.localPosition = new Vector3(0f, 1.3f, 5.55f);
            headGo.transform.localRotation = Quaternion.Euler(6f, 0f, 0f);
            var headLight = headGo.AddComponent<Light>();
            headLight.type = LightType.Spot;
            headLight.color = new Color(1f, 0.9f, 0.72f);
            headLight.intensity = 2.4f;
            headLight.range = 28f;
            headLight.spotAngle = 66f;
            headLight.shadows = LightShadows.None;

            // ================================================================
            //  Колёса
            // ================================================================
            float wheelX = ExtW - 0.19f;
            Transform spinFL, spinFR, spinRL, spinRR;
            controller.wheelFL = BuildWheel(w, rvRoot, "WheelFL", new Vector3(-wheelX, WheelRadius, FrontAxleZ), rubber, metal, chrome, out spinFL);
            controller.wheelFR = BuildWheel(w, rvRoot, "WheelFR", new Vector3(wheelX, WheelRadius, FrontAxleZ), rubber, metal, chrome, out spinFR);
            Transform rearL = BuildWheel(w, rvRoot, "WheelRL", new Vector3(-wheelX, WheelRadius, RearAxleZ), rubber, metal, chrome, out spinRL);
            Transform rearR = BuildWheel(w, rvRoot, "WheelRR", new Vector3(wheelX, WheelRadius, RearAxleZ), rubber, metal, chrome, out spinRR);
            rearL.localRotation = Quaternion.identity;
            rearR.localRotation = Quaternion.identity;
            controller.spinFL = spinFL;
            controller.spinFR = spinFR;
            controller.spinRL = spinRL;
            controller.spinRR = spinRR;

            // ================================================================
            //  Визуал апгрейдов
            // ================================================================
            BuildBullBar(w, body, controller, metal, chrome, stripeDark);
            BuildWindowBoards(w, body, controller, wood, darkWood);
            BuildChainsaw(w, body, controller, sawOrange, metal, chrome, frame);

            return controller;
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

        private static void WallSegZ(WorldGenerator w, Transform parent, string name, float x, float z0, float z1,
            float y0, float y1, Material mat)
        {
            if (z1 - z0 < 0.01f || y1 - y0 < 0.01f) return;
            Box(w, parent, name, new Vector3(x, (y0 + y1) * 0.5f, (z0 + z1) * 0.5f),
                new Vector3(WallT, y1 - y0, z1 - z0), mat, true);
        }

        private static void WallSegX(WorldGenerator w, Transform parent, string name, float z, float x0, float x1,
            float y0, float y1, Material mat)
        {
            if (x1 - x0 < 0.01f || y1 - y0 < 0.01f) return;
            Box(w, parent, name, new Vector3((x0 + x1) * 0.5f, (y0 + y1) * 0.5f, z),
                new Vector3(x1 - x0, y1 - y0, WallT), mat, true);
        }

        /// <summary>Окно в стене вдоль Z (борта). Простеклённый коллайдер не даёт выпасть из транспорта.</summary>
        private static void WindowX(WorldGenerator w, Transform parent, float x, float yCenter, float zCenter,
            float widthZ, float height, Material glass, Material frame)
        {
            Box(w, parent, "WindowGlass", new Vector3(x, yCenter, zCenter), new Vector3(0.06f, height, widthZ), glass, true);
            Box(w, parent, "WinTop", new Vector3(x, yCenter + height * 0.5f + 0.04f, zCenter), new Vector3(0.11f, 0.07f, widthZ + 0.16f), frame, false);
            Box(w, parent, "WinBottom", new Vector3(x, yCenter - height * 0.5f - 0.04f, zCenter), new Vector3(0.11f, 0.07f, widthZ + 0.16f), frame, false);
            Box(w, parent, "WinL", new Vector3(x, yCenter, zCenter - widthZ * 0.5f - 0.035f), new Vector3(0.11f, height + 0.14f, 0.07f), frame, false);
            Box(w, parent, "WinR", new Vector3(x, yCenter, zCenter + widthZ * 0.5f + 0.035f), new Vector3(0.11f, height + 0.14f, 0.07f), frame, false);
        }

        /// <summary>Окно в стене вдоль X (задняя стенка, лобовое).</summary>
        private static void WindowZ(WorldGenerator w, Transform parent, float z, float yCenter, float xCenter,
            float widthX, float height, Material glass, Material frame)
        {
            Box(w, parent, "WindowGlass", new Vector3(xCenter, yCenter, z), new Vector3(widthX, height, 0.06f), glass, true);
            Box(w, parent, "WinTop", new Vector3(xCenter, yCenter + height * 0.5f + 0.04f, z), new Vector3(widthX + 0.16f, 0.07f, 0.11f), frame, false);
            Box(w, parent, "WinBottom", new Vector3(xCenter, yCenter - height * 0.5f - 0.04f, z), new Vector3(widthX + 0.16f, 0.07f, 0.11f), frame, false);
            Box(w, parent, "WinL", new Vector3(xCenter - widthX * 0.5f - 0.035f, yCenter, z), new Vector3(0.07f, height + 0.14f, 0.11f), frame, false);
            Box(w, parent, "WinR", new Vector3(xCenter + widthX * 0.5f + 0.035f, yCenter, z), new Vector3(0.07f, height + 0.14f, 0.11f), frame, false);
        }

        private static void AddRoomLight(WorldGenerator w, Transform parent, string name, Vector3 localPos,
            Color color, float intensity, float range)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
        }

        /// <summary>Карниз и две собранные шторки по краям окна на борту вдоль Z.</summary>
        private static void AddCurtainsX(WorldGenerator w, Transform body, float x, float rodY, float zCenter,
            float rodLen, float panelH, Material fabric, Material rodMat)
        {
            Cyl(w, body, "CurtainRod", new Vector3(x, rodY, zCenter), new Vector3(0.035f, rodLen * 0.5f, 0.035f), rodMat, false,
                new Vector3(90f, 0f, 0f));
            for (int s = -1; s <= 1; s += 2)
            {
                float pz = zCenter + s * (rodLen * 0.5f - 0.13f);
                Box(w, body, "CurtainPanel", new Vector3(x, rodY - panelH * 0.5f - 0.02f, pz), new Vector3(0.07f, panelH, 0.24f), fabric, false);
                Box(w, body, "CurtainTie", new Vector3(x, rodY - panelH * 0.62f, pz), new Vector3(0.09f, 0.06f, 0.26f), rodMat, false);
            }
            for (int s = -1; s <= 1; s += 2)
                Cyl(w, body, "CurtainFinial", new Vector3(x, rodY, zCenter + s * (rodLen * 0.5f + 0.02f)),
                    new Vector3(0.07f, 0.025f, 0.07f), rodMat, false, new Vector3(90f, 0f, 0f));
        }

        /// <summary>Функциональная дверь на петле: створка с филёнками, ручкой и, при желании, окошком.</summary>
        private static Door CreateDoor(WorldGenerator w, Transform parent, string name, Vector3 rootLocalPos,
            bool alongX, float openingWidth, float leafH, float openAngle, Material doorMat, Material panelMat,
            Material knobMat, bool withWindow)
        {
            float half = openingWidth * 0.5f - 0.015f;
            float leafW = openingWidth - 0.03f;

            var doorGo = new GameObject(name);
            doorGo.transform.SetParent(parent, false);
            doorGo.transform.localPosition = rootLocalPos;
            var door = doorGo.AddComponent<Door>();

            var hinge = new GameObject("Hinge").transform;
            hinge.SetParent(doorGo.transform, false);
            // Петля справа (atStart = false): для alongX -> +X, для alongZ -> +Z.
            hinge.localPosition = alongX ? new Vector3(half, 0f, 0f) : new Vector3(0f, 0f, half);
            door.AddHinge(hinge, openAngle);

            float dir = -1f;
            Vector3 leafPos = alongX ? new Vector3(dir * leafW * 0.5f, leafH * 0.5f, 0f) : new Vector3(0f, leafH * 0.5f, dir * leafW * 0.5f);
            Vector3 leafScale = alongX ? new Vector3(leafW, leafH, 0.06f) : new Vector3(0.06f, leafH, leafW);
            Box(w, hinge, "Leaf", leafPos, leafScale, doorMat, true);

            for (int side = -1; side <= 1; side += 2)
            {
                float off = 0.035f * side;
                Vector3 top = alongX
                    ? new Vector3(dir * leafW * 0.5f, leafH * 0.68f, off)
                    : new Vector3(off, leafH * 0.68f, dir * leafW * 0.5f);
                Vector3 bot = alongX
                    ? new Vector3(dir * leafW * 0.5f, leafH * 0.27f, off)
                    : new Vector3(off, leafH * 0.27f, dir * leafW * 0.5f);
                Vector3 sTop = alongX ? new Vector3(leafW * 0.64f, leafH * 0.38f, 0.018f) : new Vector3(0.018f, leafH * 0.38f, leafW * 0.64f);
                Vector3 sBot = alongX ? new Vector3(leafW * 0.64f, leafH * 0.3f, 0.018f) : new Vector3(0.018f, leafH * 0.3f, leafW * 0.64f);
                Box(w, hinge, "Panel", top, sTop, panelMat, false);
                Box(w, hinge, "Panel", bot, sBot, panelMat, false);

                Vector3 knob = alongX
                    ? new Vector3(dir * (leafW - 0.14f), 1.0f, off * 1.9f)
                    : new Vector3(off * 1.9f, 1.0f, dir * (leafW - 0.14f));
                w.Shape(PrimitiveType.Sphere, "Knob", knob, Vector3.one * 0.085f, knobMat, hinge, false);
            }

            if (withWindow)
            {
                Vector3 pos = alongX
                    ? new Vector3(dir * leafW * 0.5f, leafH * 0.68f, 0f)
                    : new Vector3(0f, leafH * 0.68f, dir * leafW * 0.5f);
                Vector3 size = alongX ? new Vector3(leafW * 0.5f, leafH * 0.26f, 0.07f) : new Vector3(0.07f, leafH * 0.26f, leafW * 0.5f);
                Box(w, hinge, "DoorWindow", pos, size, w.M.TransparentGlass("rv_dark", new Color(0.06f, 0.09f, 0.12f), 0.68f), false);
            }

            return door;
        }

        private static RvSeat BuildSeat(WorldGenerator w, Transform body, RvController controller, string name,
            float x, float z, RvSeatKind kind, Vector3 exitLocal, Material cushion, Material cushionDark,
            Material frame, Material metal)
        {
            // Лифт сиденья: глаза на y = FloorY + 1.97 = 2.75 — ровно середина лобового стекла (1.95..3.55).
            float lift = SeatLift;
            Box(w, body, name + "Pedestal", new Vector3(x, FloorY + lift * 0.5f, z), new Vector3(0.54f, lift, 0.48f), frame, true);
            Box(w, body, name + "Base", new Vector3(x, FloorY + 0.2f + lift, z), new Vector3(0.62f, 0.4f, 0.54f), frame, true);
            Box(w, body, name + "Cushion", new Vector3(x, FloorY + 0.47f + lift, z), new Vector3(0.62f, 0.14f, 0.56f), cushion, false);
            Box(w, body, name + "Back", new Vector3(x, FloorY + 0.9f + lift, z - 0.24f), new Vector3(0.62f, 0.8f, 0.13f), cushionDark, false);
            Box(w, body, name + "Headrest", new Vector3(x, FloorY + 1.42f + lift, z - 0.25f), new Vector3(0.4f, 0.24f, 0.11f), cushion, false);
            Box(w, body, name + "ArmL", new Vector3(x - 0.32f, FloorY + 0.66f + lift, z - 0.02f), new Vector3(0.07f, 0.24f, 0.46f), frame, false);
            Box(w, body, name + "ArmR", new Vector3(x + 0.32f, FloorY + 0.66f + lift, z - 0.02f), new Vector3(0.07f, 0.24f, 0.46f), frame, false);

            var anchor = new GameObject(name + "Anchor");
            anchor.transform.SetParent(body, false);
            anchor.transform.localPosition = new Vector3(x, FloorY, z);
            var seat = anchor.AddComponent<RvSeat>();
            seat.rv = controller;
            seat.kind = kind;
            seat.eyeOffset = new Vector3(0f, 1.97f, -0.08f);
            seat.exitLocal = exitLocal;
            seat.exitYawOffset = 180f; // выходим лицом в салон, к перегородке и двери
            return seat;
        }

        private static Transform BuildWheel(WorldGenerator w, Transform rvRoot, string name, Vector3 localPos,
            Material rubber, Material metal, Material chrome, out Transform spin)
        {
            var root = new GameObject(name).transform;
            root.SetParent(rvRoot, false);
            root.localPosition = localPos;

            var spinT = new GameObject(name + "Spin").transform;
            spinT.SetParent(root, false);
            spin = spinT;

            // Шина (ось цилиндра — локальная X после поворота на 90° вокруг Z).
            Cyl(w, spinT, "Tire", Vector3.zero, new Vector3(WheelRadius * 2f, 0.2f, WheelRadius * 2f), rubber, true,
                new Vector3(0f, 0f, 90f));

            // Грунтозацепы по окружности шины, чтобы вращение было хорошо заметно.
            const int treadCount = 14;
            for (int i = 0; i < treadCount; i++)
            {
                float a = i * (360f / treadCount);
                float rad = a * Mathf.Deg2Rad;
                float r = WheelRadius + 0.006f;
                BoxRot(w, spinT, "Tread", new Vector3(0f, -Mathf.Sin(rad) * r, Mathf.Cos(rad) * r),
                    new Vector3(0.42f, 0.05f, 0.1f), new Vector3(a, 0f, 0f), rubber, false);
            }

            Material alloy = w.M.Colored(new Color(0.8f, 0.82f, 0.85f));
            Material alloyDark = w.M.Colored(new Color(0.42f, 0.45f, 0.48f));
            for (int s = -1; s <= 1; s += 2)
            {
                float face = s * 0.205f;
                // Литой диск с ободом, тёмной чашкой и шестью спицами.
                Cyl(w, spinT, "Hub", new Vector3(face, 0f, 0f), new Vector3(0.62f, 0.02f, 0.62f), alloyDark, false,
                    new Vector3(0f, 0f, 90f));
                Cyl(w, spinT, "RimLip", new Vector3(face + s * 0.008f, 0f, 0f), new Vector3(0.78f, 0.024f, 0.78f), alloy, false,
                    new Vector3(0f, 0f, 90f));
                Cyl(w, spinT, "RimDish", new Vector3(face + s * 0.022f, 0f, 0f), new Vector3(0.56f, 0.02f, 0.56f), alloyDark, false,
                    new Vector3(0f, 0f, 90f));
                Cyl(w, spinT, "HubCap", new Vector3(face + s * 0.048f, 0f, 0f), new Vector3(0.24f, 0.03f, 0.24f), chrome, false,
                    new Vector3(0f, 0f, 90f));
                for (int b = 0; b < 6; b++)
                {
                    float rad = b * 60f * Mathf.Deg2Rad;
                    float r = 0.17f;
                    BoxRot(w, spinT, "Spoke", new Vector3(face + s * 0.036f, -Mathf.Sin(rad) * r, Mathf.Cos(rad) * r),
                        new Vector3(0.035f, 0.075f, 0.26f), new Vector3(b * 60f, 0f, 0f), alloy, false);
                }
                // Болты крепления.
                for (int b = 0; b < 5; b++)
                {
                    float rad = b * 72f * Mathf.Deg2Rad;
                    BoxRot(w, spinT, "Lug", new Vector3(face + s * 0.07f, -Mathf.Sin(rad) * 0.085f, Mathf.Cos(rad) * 0.085f),
                        new Vector3(0.025f, 0.035f, 0.035f), Vector3.zero, chrome, false);
                }
            }
            return root;
        }

        private static void AddRoofRail(WorldGenerator w, Transform body, Vector3 from, Vector3 to,
            Material mat, int posts)
        {
            float height = 0.56f;
            Vector3 mid = (from + to) * 0.5f + Vector3.up * height;
            Vector3 delta = to - from;
            float len = delta.magnitude;
            bool alongZ = Mathf.Abs(delta.z) > Mathf.Abs(delta.x);
            Box(w, body, "RoofRail", mid, alongZ ? new Vector3(0.06f, 0.06f, len) : new Vector3(len, 0.06f, 0.06f),
                mat, true);
            for (int i = 0; i <= posts; i++)
            {
                float t = posts <= 0 ? 0f : (float)i / posts;
                Vector3 p = Vector3.Lerp(from, to, t) + Vector3.up * (height * 0.5f);
                Box(w, body, "RoofRailPost", p, new Vector3(0.05f, height, 0.05f), mat, false);
            }
        }

        // =====================================================================
        //  Экстерьер под референс: alpine shell, багажник, серебристый низ, полосы, кенгурятник
        // =====================================================================

        /// <summary>Высокая надстройка над кабиной (alpine shell) с наклонным носом-альковом и тёмным окном.</summary>
        private static void BuildAlpineShell(WorldGenerator w, Transform body, float roofH,
            Material paint, Material glass, Material frame, Material blackTrim, Material chrome)
        {
            Material shell = w.M.Colored(new Color(0.91f, 0.88f, 0.81f));
            Material shellShade = w.M.Colored(new Color(0.8f, 0.77f, 0.69f));
            Material glassHi = w.M.TransparentGlass("rv_dark_hi", new Color(0.32f, 0.4f, 0.48f), 0.34f);
            Material beige = w.M.Colored(new Color(0.76f, 0.65f, 0.48f));
            Material brown = w.M.Colored(new Color(0.4f, 0.27f, 0.18f));
            Material amber = w.M.Mat("rvamber", new Color(1f, 0.62f, 0.16f), true);

            // Основной объём надстройки над кабиной (от перегородки до передней кромки крыши).
            Box(w, body, "AlpineShell", new Vector3(0f, roofH + 0.30f, 3.34f), new Vector3(3.46f, 0.60f, 3.28f), shell, true);
            Box(w, body, "AlpineRoofCap", new Vector3(0f, roofH + 0.615f, 3.34f), new Vector3(3.4f, 0.05f, 3.16f), shellShade, false);
            // Рёбра жёсткости на крыше надстройки.
            for (int i = -1; i <= 1; i++)
                Box(w, body, "AlpineRoofRib", new Vector3(i * 0.85f, roofH + 0.65f, 3.34f), new Vector3(0.09f, 0.028f, 2.86f), shellShade, false);
            // Габаритные огни на передней кромке надстройки.
            for (int i = -2; i <= 2; i++)
            {
                Box(w, body, "AlpineMarkerBezel", new Vector3(i * 0.6f, roofH + 0.655f, 4.95f), new Vector3(0.16f, 0.05f, 0.08f), blackTrim, false);
                Box(w, body, "AlpineMarker", new Vector3(i * 0.6f, roofH + 0.662f, 4.985f), new Vector3(0.1f, 0.035f, 0.05f), amber, false);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                // Боковые окна надстройки с рамкой и бликом на стекле.
                Box(w, body, "AlpineSideWindowFrame", new Vector3(s * 1.733f, roofH + 0.35f, 3.32f), new Vector3(0.035f, 0.27f, 1.56f), frame, false);
                Box(w, body, "AlpineSideWindow", new Vector3(s * 1.752f, roofH + 0.35f, 3.32f), new Vector3(0.02f, 0.2f, 1.42f), glass, false);
                BoxRot(w, body, "AlpineSideWindowHi", new Vector3(s * 1.772f, roofH + 0.38f, 3.62f), new Vector3(0.014f, 0.035f, 0.62f),
                    new Vector3(14f, 0f, 0f), glassHi, false);
                Box(w, body, "AlpineSideWindowDivider", new Vector3(s * 1.772f, roofH + 0.35f, 3.32f), new Vector3(0.016f, 0.21f, 0.035f), frame, false);
                Box(w, body, "AlpineTrimSide", new Vector3(s * 1.734f, roofH + 0.03f, 3.34f), new Vector3(0.03f, 0.07f, 3.2f), shellShade, false);
                Box(w, body, "AlpineTrimLine", new Vector3(s * 1.742f, roofH + 0.52f, 3.34f), new Vector3(0.025f, 0.035f, 3.12f), paint, false);
                // Продолжение полос беж/коричневый на надстройке.
                Box(w, body, "AlpineStripeBrown", new Vector3(s * 1.737f, roofH + 0.105f, 3.3f), new Vector3(0.022f, 0.055f, 2.9f), brown, false);
                Box(w, body, "AlpineStripeBeige", new Vector3(s * 1.737f, roofH + 0.165f, 3.3f), new Vector3(0.022f, 0.04f, 2.9f), beige, false);
                // Хромированные молдинги по углам наклонного носа.
                BoxRot(w, body, "AlpineNoseTrim", new Vector3(s * 1.62f, roofH + 0.406f, 5.211f), new Vector3(0.075f, 0.07f, 0.74f), new Vector3(22f, 0f, 0f), chrome, false);
                Box(w, body, "AlpineFrontCorner", new Vector3(s * 1.7f, roofH + 0.09f, 5.02f), new Vector3(0.1f, 0.16f, 0.14f), shellShade, false);
            }
            // Наклонный нос-альков, нависающий над лобовым стеклом (перед ниже задней части).
            BoxRot(w, body, "AlpineNose", new Vector3(0f, roofH + 0.23f, 5.14f), new Vector3(3.34f, 0.36f, 0.88f), new Vector3(22f, 0f, 0f), shell, false);
            BoxRot(w, body, "AlpineNoseLip", new Vector3(0f, roofH - 0.015f, 5.47f), new Vector3(3.4f, 0.11f, 0.18f), new Vector3(22f, 0f, 0f), shellShade, false);
            BoxRot(w, body, "AlpineNoseLipDark", new Vector3(0f, roofH - 0.085f, 5.43f), new Vector3(3.42f, 0.05f, 0.1f), new Vector3(22f, 0f, 0f), blackTrim, false);
            // Широкое панорамное окно алькова с рамкой, центральной стойкой и хромированной окантовкой.
            BoxRot(w, body, "AlpineWindowFrame", new Vector3(0f, roofH + 0.412f, 5.213f), new Vector3(2.04f, 0.31f, 0.035f), new Vector3(22f, 0f, 0f), blackTrim, false);
            BoxRot(w, body, "AlpineWindow", new Vector3(0f, roofH + 0.42f, 5.22f), new Vector3(1.92f, 0.22f, 0.03f), new Vector3(22f, 0f, 0f), glass, false);
            BoxRot(w, body, "AlpineWindowHiA", new Vector3(-0.5f, roofH + 0.447f, 5.238f), new Vector3(0.56f, 0.035f, 0.012f), new Vector3(22f, 0f, 0f), glassHi, false);
            BoxRot(w, body, "AlpineWindowHiB", new Vector3(0.55f, roofH + 0.447f, 5.238f), new Vector3(0.3f, 0.035f, 0.012f), new Vector3(22f, 0f, 0f), glassHi, false);
            BoxRot(w, body, "AlpineWindowDivider", new Vector3(0f, roofH + 0.42f, 5.242f), new Vector3(0.045f, 0.23f, 0.022f), new Vector3(22f, 0f, 0f), blackTrim, false);
            BoxRot(w, body, "AlpineWindowChrome", new Vector3(0f, roofH + 0.265f, 5.155f), new Vector3(2.06f, 0.035f, 0.03f), new Vector3(22f, 0f, 0f), chrome, false);
            // Небольшой спойлер над лобовым стеклом у задней кромки алькова.
            Box(w, body, "AlpineSpoiler", new Vector3(0f, roofH + 0.02f, 4.76f), new Vector3(3.2f, 0.07f, 0.14f), shellShade, false);
        }

        /// <summary>Багажник на крыше (вне люка) с герметичным боксом и баком.</summary>
        private static void BuildRoofRack(WorldGenerator w, Transform body, float roofH, Material cream, Material black, Material alloy)
        {
            float y = roofH + 0.0225f; // низ настила багажника лежит на крыше (roofH)
            float x0 = 0.30f, x1 = 1.58f, z0 = -4.78f, z1 = -2.26f;
            float cx = (x0 + x1) * 0.5f, cz = (z0 + z1) * 0.5f;

            Box(w, body, "RoofRackDeck", new Vector3(cx, y, cz), new Vector3(x1 - x0, 0.045f, z1 - z0), black, false);
            for (int i = 0; i < 4; i++)
            {
                float px = Mathf.Lerp(x0 + 0.03f, x1 - 0.03f, i / 3f);
                Box(w, body, "RoofRackBar", new Vector3(px, y + 0.02f, cz), new Vector3(0.05f, 0.035f, z1 - z0 + 0.04f), alloy, false);
            }
            float railH = 0.16f;
            Box(w, body, "RackRailL", new Vector3(x0, y + railH, cz), new Vector3(0.045f, 0.045f, z1 - z0), black, false);
            Box(w, body, "RackRailR", new Vector3(x1, y + railH, cz), new Vector3(0.045f, 0.045f, z1 - z0), black, false);
            Box(w, body, "RackRailBack", new Vector3(cx, y + railH, z0), new Vector3(x1 - x0, 0.045f, 0.045f), black, false);
            Box(w, body, "RackRailFront", new Vector3(cx, y + railH, z1), new Vector3(x1 - x0, 0.045f, 0.045f), black, false);
            for (int ix = 0; ix < 2; ix++)
            {
                for (int iz = 0; iz < 3; iz++)
                {
                    float px = ix == 0 ? x0 : x1;
                    float pz = Mathf.Lerp(z0, z1, iz * 0.5f);
                    Box(w, body, "RackPost", new Vector3(px, y + (railH - 0.0225f) * 0.5f, pz),
                        new Vector3(0.04f, railH - 0.0225f, 0.04f), black, false);
                }
            }

            // Герметичный бокс.
            float boxY = y + 0.0225f + 0.17f;
            Box(w, body, "RoofCargoBox", new Vector3(cx, boxY, -4.2f), new Vector3(0.78f, 0.34f, 0.92f), cream, false);
            Box(w, body, "RoofCargoBoxSeam", new Vector3(cx, boxY + 0.03f, -4.2f), new Vector3(0.8f, 0.025f, 0.94f), black, false);
            for (int s = -1; s <= 1; s += 2)
                Box(w, body, "RoofCargoStrap", new Vector3(cx + s * 0.2f, boxY, -4.2f), new Vector3(0.045f, 0.36f, 0.96f), black, false);

            // Бак (вода/топливо) — цилиндр вдоль оси Z с крышками и стяжками.
            float tankZ = -3.05f;
            float tankY = y + 0.0225f + 0.18f;
            Cyl(w, body, "RoofTank", new Vector3(cx, tankY, tankZ), new Vector3(0.36f, 0.42f, 0.36f), alloy, false, new Vector3(90f, 0f, 0f));
            for (int s = -1; s <= 1; s += 2)
            {
                Cyl(w, body, "RoofTankCap", new Vector3(cx, tankY, tankZ + s * 0.42f), new Vector3(0.14f, 0.025f, 0.14f), black, false, new Vector3(90f, 0f, 0f));
                Box(w, body, "RoofTankStrap", new Vector3(cx, tankY, tankZ + s * 0.24f), new Vector3(0.4f, 0.39f, 0.06f), black, false);
            }
        }

        /// <summary>Серебристо-серый низ кузова: панели по бортам в обход арок и входной двери, задняя и передняя панели.</summary>
        private static void BuildLowerCladding(WorldGenerator w, Transform body, Material silver, Material dark)
        {
            float x = ExtW + 0.014f;
            AddClad(w, body, -x, -5.12f, -3.88f, silver, dark);
            AddClad(w, body, -x, -2.62f, 2.98f, silver, dark);
            AddClad(w, body, -x, 4.32f, 5.04f, silver, dark);
            AddClad(w, body, x, -5.12f, -3.88f, silver, dark);
            AddClad(w, body, x, -2.62f, 0.32f, silver, dark);
            AddClad(w, body, x, 1.42f, 2.98f, silver, dark);
            AddClad(w, body, x, 4.32f, 5.04f, silver, dark);

            Box(w, body, "RearLowerPanel", new Vector3(0f, 0.99f, RearExt - 0.014f), new Vector3(ExtW * 2f - 0.06f, 0.42f, 0.028f), silver, false);
            Box(w, body, "RearLowerSill", new Vector3(0f, 0.80f, RearExt - 0.03f), new Vector3(ExtW * 2f - 0.04f, 0.05f, 0.03f), dark, false);
            Box(w, body, "FrontLowerPanel", new Vector3(0f, 1.03f, FrontExt + 0.014f), new Vector3(ExtW * 2f - 0.06f, 0.26f, 0.028f), silver, false);
        }

        private static void AddClad(WorldGenerator w, Transform body, float x, float z0, float z1, Material silver, Material dark)
        {
            if (z1 - z0 < 0.05f) return;
            float zc = (z0 + z1) * 0.5f;
            float len = z1 - z0;
            Box(w, body, "LowerClad", new Vector3(x, 0.95f, zc), new Vector3(0.028f, 0.62f, len), silver, false);
            Box(w, body, "LowerCladEdge", new Vector3(x + Mathf.Sign(x) * 0.012f, 0.665f, zc), new Vector3(0.022f, 0.06f, len), dark, false);
            Box(w, body, "LowerCladTop", new Vector3(x + Mathf.Sign(x) * 0.01f, 1.255f, zc), new Vector3(0.02f, 0.025f, len), dark, false);
        }

        /// <summary>Тёмные и хромированные молдинги вдоль бортов, чёрные расширители арок и брызговики.</summary>
        private static void BuildMoldings(WorldGenerator w, Transform body, Material black, Material silver)
        {
            float x = ExtW + 0.034f;
            Box(w, body, "MoldingL", new Vector3(-x, 1.40f, -0.05f), new Vector3(0.03f, 0.055f, 10.1f), black, false);
            Box(w, body, "MoldingR1", new Vector3(x, 1.40f, -2.39f), new Vector3(0.03f, 0.055f, 5.42f), black, false);
            Box(w, body, "MoldingR2", new Vector3(x, 1.40f, 3.21f), new Vector3(0.03f, 0.055f, 3.58f), black, false);

            float cx = ExtW + 0.036f;
            Box(w, body, "MoldingChromeL", new Vector3(-cx, 1.47f, -0.05f), new Vector3(0.022f, 0.03f, 10.1f), silver, false);
            Box(w, body, "MoldingChromeR1", new Vector3(cx, 1.47f, -2.39f), new Vector3(0.022f, 0.03f, 5.42f), silver, false);
            Box(w, body, "MoldingChromeR2", new Vector3(cx, 1.47f, 3.21f), new Vector3(0.022f, 0.03f, 3.58f), silver, false);

            float archX = ExtW + 0.04f;
            for (int s = -1; s <= 1; s += 2)
            {
                for (int a = 0; a < 2; a++)
                {
                    float az = a == 0 ? FrontAxleZ : RearAxleZ;
                    for (int k = -3; k <= 3; k++)
                    {
                        float deg = k * 25f;
                        float rad = deg * Mathf.Deg2Rad;
                        float r = 0.64f;
                        float ay = WheelRadius + 0.03f + Mathf.Cos(rad) * r;
                        float azz = az + Mathf.Sin(rad) * r;
                        BoxRot(w, body, "WheelArchFlare", new Vector3(s * archX, ay, azz),
                            new Vector3(0.1f, 0.11f, 0.27f), new Vector3(deg, 0f, 0f), black, false);
                        if (k > -3)
                        {
                            float degPrev = (k - 0.5f) * 25f;
                            float radPrev = degPrev * Mathf.Deg2Rad;
                            BoxRot(w, body, "WheelArchChrome", new Vector3(s * (archX + 0.012f), WheelRadius + 0.03f + Mathf.Cos(radPrev) * (r + 0.055f),
                                az + Mathf.Sin(radPrev) * (r + 0.055f)), new Vector3(0.04f, 0.045f, 0.24f),
                                new Vector3(degPrev, 0f, 0f), silver, false);
                        }
                    }
                    Box(w, body, "MudFlap", new Vector3(s * (ExtW + 0.03f), 0.48f, az - 0.64f), new Vector3(0.05f, 0.46f, 0.24f), black, false);
                    Box(w, body, "MudFlapRib", new Vector3(s * (ExtW + 0.058f), 0.44f, az - 0.64f), new Vector3(0.015f, 0.24f, 0.16f), silver, false);
                }
            }
        }

        /// <summary>Полосы беж и коричневый вдоль бортов (с разрывом на входной двери), сзади и спереди.</summary>
        private static void BuildStripes(WorldGenerator w, Transform body, Material beige, Material brown)
        {
            float xs = ExtW + 0.022f;
            AddSideStripes(w, body, -xs, -5.10f, 5.00f, beige, brown);
            AddSideStripes(w, body, xs, -5.10f, 0.32f, beige, brown);
            AddSideStripes(w, body, xs, 1.42f, 5.00f, beige, brown);

            float bw = ExtW * 2f - 0.04f;
            Box(w, body, "StripeBrownRear", new Vector3(0f, 1.70f, RearExt - 0.018f), new Vector3(bw, 0.2f, 0.03f), brown, false);
            Box(w, body, "StripeBeigeRear", new Vector3(0f, 1.855f, RearExt - 0.018f), new Vector3(bw, 0.1f, 0.03f), beige, false);
            Box(w, body, "StripeThinRear", new Vector3(0f, 1.52f, RearExt - 0.018f), new Vector3(bw, 0.04f, 0.03f), brown, false);
            Box(w, body, "StripeBrownFront", new Vector3(0f, 1.70f, FrontExt + 0.018f), new Vector3(bw, 0.2f, 0.03f), brown, false);
            Box(w, body, "StripeBeigeFront", new Vector3(0f, 1.855f, FrontExt + 0.018f), new Vector3(bw, 0.1f, 0.03f), beige, false);
            Box(w, body, "StripeThinFront", new Vector3(0f, 1.52f, FrontExt + 0.018f), new Vector3(bw, 0.04f, 0.03f), brown, false);
        }

        private static void AddSideStripes(WorldGenerator w, Transform body, float x, float z0, float z1, Material beige, Material brown)
        {
            if (z1 - z0 < 0.05f) return;
            float zc = (z0 + z1) * 0.5f;
            float len = z1 - z0;
            Box(w, body, "StripeBrown", new Vector3(x, 1.70f, zc), new Vector3(0.03f, 0.2f, len), brown, false);
            Box(w, body, "StripeBeige", new Vector3(x, 1.855f, zc), new Vector3(0.03f, 0.1f, len), beige, false);
            Box(w, body, "StripeThin", new Vector3(x, 1.52f, zc), new Vector3(0.03f, 0.04f, len), brown, false);
        }

        /// <summary>Кенгурятник на массивном переднем бампере: чёрные трубы, центр свободен под лебёдку/бензопилу.</summary>
        private static void BuildFrontBullBar(WorldGenerator w, Transform body, Material black, Material metal)
        {
            var root = new GameObject("FrontBullBar").transform;
            root.SetParent(body, false);
            float z = FrontExt + 0.47f; // 5.53 — впереди бампера (передняя грань 5.45)

            for (int s = -1; s <= 1; s += 2)
            {
                Cyl(w, root, "BullUpright", new Vector3(s * 0.62f, 1.30f, z), new Vector3(0.1f, 0.44f, 0.1f), black, false);
                Cyl(w, root, "BullUprightOuter", new Vector3(s * 1.34f, 1.30f, z), new Vector3(0.1f, 0.44f, 0.1f), black, false);
                Cyl(w, root, "BullFoot", new Vector3(s * 0.62f, 0.76f, FrontExt + 0.36f), new Vector3(0.11f, 0.16f, 0.11f), black, false);
                Cyl(w, root, "BullFootOuter", new Vector3(s * 1.34f, 0.76f, FrontExt + 0.36f), new Vector3(0.11f, 0.16f, 0.11f), black, false);
                Cyl(w, root, "BullConnector", new Vector3(s * 0.62f, 0.92f, FrontExt + 0.44f), new Vector3(0.07f, 0.1f, 0.07f), metal, false, new Vector3(90f, 0f, 0f));
                Cyl(w, root, "BullConnectorOuter", new Vector3(s * 1.34f, 0.92f, FrontExt + 0.44f), new Vector3(0.07f, 0.1f, 0.07f), metal, false, new Vector3(90f, 0f, 0f));
                Cyl(w, root, "BullLowWing", new Vector3(s * 0.98f, 0.90f, z), new Vector3(0.09f, 0.52f, 0.09f), black, false, new Vector3(0f, 0f, 90f));
                Cyl(w, root, "BullCorner", new Vector3(s * 1.52f, 1.64f, z), new Vector3(0.11f, 0.16f, 0.11f), black, false, new Vector3(0f, 0f, s * 45f));
                Cyl(w, root, "BullSideWrap", new Vector3(s * 1.62f, 1.30f, FrontExt + 0.34f), new Vector3(0.09f, 0.28f, 0.09f), black, false, new Vector3(0f, 0f, 90f));
            }
            Cyl(w, root, "BullTopTube", new Vector3(0f, 1.74f, z), new Vector3(0.11f, 1.56f, 0.11f), black, false, new Vector3(0f, 0f, 90f));
            Cyl(w, root, "BullMidTube", new Vector3(0f, 1.38f, z), new Vector3(0.09f, 1.56f, 0.09f), black, false, new Vector3(0f, 0f, 90f));
        }

        /// <summary>Мелкая экстерьерная деталировка: лобовое стекло, решётка, маркеры, маркиза, лестница, лючки.</summary>
        private static void BuildExteriorDetails(WorldGenerator w, Transform body, Material paintShade, Material paint,
            Material stripe, Material blackTrim, Material chrome, Material metal, Material glassHi, Material lampAmber,
            Material lampRed, Material lampWarm, Material stripeDark)
        {
            // --- Лобовое стекло: рамка, дворники, внешний козырёк, блик ---
            Box(w, body, "WindshieldTrimTop", new Vector3(0f, 3.59f, 5.04f), new Vector3(3.38f, 0.07f, 0.045f), blackTrim, false);
            Box(w, body, "WindshieldTrimBottom", new Vector3(0f, 1.91f, 5.04f), new Vector3(3.38f, 0.07f, 0.045f), blackTrim, false);
            for (int s = -1; s <= 1; s += 2)
            {
                Box(w, body, "WindshieldTrimSide", new Vector3(s * 1.665f, 2.75f, 5.04f), new Vector3(0.055f, 1.7f, 0.045f), blackTrim, false);
                BoxRot(w, body, "Wiper", new Vector3(s * 0.58f, 2.0f, 5.065f), new Vector3(0.68f, 0.035f, 0.035f),
                    new Vector3(0f, 0f, s * 7f), blackTrim, false);
                Cyl(w, body, "WiperPivot", new Vector3(s * 0.88f, 1.96f, 5.06f), new Vector3(0.07f, 0.03f, 0.07f), blackTrim, false,
                    new Vector3(90f, 0f, 0f));
            }
            BoxRot(w, body, "WindshieldVisor", new Vector3(0f, 3.7f, 5.14f), new Vector3(3.14f, 0.06f, 0.28f), new Vector3(14f, 0f, 0f), paintShade, false);
            BoxRot(w, body, "WindshieldVisorTrim", new Vector3(0f, 3.665f, 5.27f), new Vector3(3.14f, 0.025f, 0.04f), new Vector3(14f, 0f, 0f), stripeDark, false);
            BoxRot(w, body, "WindshieldHiA", new Vector3(-0.72f, 2.98f, 5.046f), new Vector3(0.9f, 0.075f, 0.012f), new Vector3(0f, 0f, 24f), glassHi, false);
            BoxRot(w, body, "WindshieldHiB", new Vector3(0.62f, 3.02f, 5.046f), new Vector3(0.4f, 0.06f, 0.012f), new Vector3(0f, 0f, 24f), glassHi, false);

            // --- Капот и передняя часть: выштамповка, эмблема, буксировочные крюки, хром на бампере ---
            Box(w, body, "HoodBulge", new Vector3(0f, 1.93f, 5.09f), new Vector3(2.5f, 0.07f, 0.2f), paintShade, false);
            for (int s = -1; s <= 1; s += 2)
            {
                Box(w, body, "HoodCrease", new Vector3(s * 0.72f, 1.905f, 5.105f), new Vector3(0.07f, 0.045f, 0.16f), paintShade, false);
                Box(w, body, "TowHook", new Vector3(s * 0.86f, 0.47f, 5.48f), new Vector3(0.09f, 0.16f, 0.14f), metal, false);
                Box(w, body, "BumperCornerCap", new Vector3(s * 1.83f, 0.66f, 5.12f), new Vector3(0.12f, 0.38f, 0.36f), blackTrim, false);
            }
            Box(w, body, "GrilleEmblem", new Vector3(0f, 1.31f, 5.14f), new Vector3(0.22f, 0.15f, 0.035f), chrome, false);
            Box(w, body, "GrilleEmblemInner", new Vector3(0f, 1.31f, 5.16f), new Vector3(0.12f, 0.08f, 0.02f), blackTrim, false);
            Box(w, body, "BumperChromeStrip", new Vector3(0f, 0.905f, 5.27f), new Vector3(3.58f, 0.03f, 0.36f), chrome, false);
            Box(w, body, "BumperSkidPlate", new Vector3(0f, 0.46f, 5.22f), new Vector3(2.2f, 0.1f, 0.38f), metal, false);

            // --- Бортовые габариты и повторители ---
            for (int s = -1; s <= 1; s += 2)
            {
                Box(w, body, "SideMarkerFront", new Vector3(s * (ExtW + 0.04f), 1.1f, 4.86f), new Vector3(0.03f, 0.08f, 0.16f), lampAmber, false);
                Box(w, body, "SideMarkerRear", new Vector3(s * (ExtW + 0.04f), 1.1f, -4.95f), new Vector3(0.03f, 0.08f, 0.14f), lampRed, false);
                Box(w, body, "SideMarkerMid", new Vector3(s * (ExtW + 0.04f), 1.13f, 2.55f), new Vector3(0.03f, 0.07f, 0.12f), lampAmber, false);
            }

            // --- Блики на стёклах жилой зоны и заднего окна ---
            BoxRot(w, body, "LivingHiL", new Vector3(-ExtW - 0.028f, 2.74f, -3.48f), new Vector3(0.012f, 0.055f, 0.62f), new Vector3(22f, 0f, 0f), glassHi, false);
            BoxRot(w, body, "LivingHiR", new Vector3(ExtW + 0.028f, 2.74f, -1.42f), new Vector3(0.012f, 0.055f, 0.62f), new Vector3(22f, 0f, 0f), glassHi, false);
            BoxRot(w, body, "RearHi", new Vector3(-0.78f, 2.78f, RearExt - 0.038f), new Vector3(0.5f, 0.055f, 0.012f), new Vector3(0f, 0f, 22f), glassHi, false);
            for (int s = -1; s <= 1; s += 2)
                BoxRot(w, body, "CabWindowHi", new Vector3(s * (ExtW + 0.028f), 2.96f, 3.42f), new Vector3(0.012f, 0.06f, 0.7f), new Vector3(22f, 0f, 0f), glassHi, false);

            // --- Входная дверь: ручка, поручень, навесной фонарь, крыльцо ---
            Box(w, body, "EntryHandlePlate", new Vector3(ExtW + 0.055f, 1.74f, 0.56f), new Vector3(0.03f, 0.16f, 0.07f), chrome, false);
            Box(w, body, "EntryGrabBar", new Vector3(ExtW + 0.07f, 2.05f, 1.47f), new Vector3(0.045f, 0.62f, 0.045f), chrome, false);
            for (int i = -1; i <= 1; i += 2)
                Box(w, body, "EntryGrabStandoff", new Vector3(ExtW + 0.035f, 2.05f + i * 0.26f, 1.47f), new Vector3(0.07f, 0.04f, 0.04f), chrome, false);
            Box(w, body, "PorchLightBase", new Vector3(ExtW + 0.035f, 3.32f, 0.87f), new Vector3(0.07f, 0.17f, 0.26f), blackTrim, false);
            Box(w, body, "PorchLightLens", new Vector3(ExtW + 0.08f, 3.29f, 0.87f), new Vector3(0.05f, 0.1f, 0.18f), lampWarm, false);
            Box(w, body, "EntryDripRail", new Vector3(ExtW + 0.035f, 3.48f, 0.87f), new Vector3(0.07f, 0.035f, 1.3f), paintShade, false);

            // --- Маркиза в собранном виде: кассета, торцевые крышки, направляющие ---
            Box(w, body, "AwningCassette", new Vector3(ExtW + 0.09f, 3.74f, 0.9f), new Vector3(0.24f, 0.2f, 3.04f), paintShade, false);
            Box(w, body, "AwningValance", new Vector3(ExtW + 0.135f, 3.55f, 0.9f), new Vector3(0.18f, 0.14f, 2.94f), stripe, false);
            Box(w, body, "AwningCassetteStrip", new Vector3(ExtW + 0.215f, 3.74f, 0.9f), new Vector3(0.015f, 0.05f, 3.0f), stripeDark, false);
            for (int i = -1; i <= 1; i += 2)
            {
                float az = 0.9f + i * 1.53f;
                Box(w, body, "AwningEndCap", new Vector3(ExtW + 0.09f, 3.72f, az), new Vector3(0.2f, 0.24f, 0.06f), blackTrim, false);
                Box(w, body, "AwningArm", new Vector3(ExtW + 0.065f, 2.9f, az - i * 0.03f), new Vector3(0.04f, 1.42f, 0.055f), stripeDark, false);
                Box(w, body, "AwningArmBracket", new Vector3(ExtW + 0.04f, 2.24f, az - i * 0.03f), new Vector3(0.08f, 0.1f, 0.12f), blackTrim, false);
            }

            // --- Лестница на крышу сзади (справа от окна) ---
            float ladderZ = RearExt - 0.13f;
            float ladderTop = 4.55f, ladderBottom = 1.18f;
            float ladderMid = (ladderTop + ladderBottom) * 0.5f;
            float ladderH = (ladderTop - ladderBottom) * 0.5f;
            for (int i = 0; i < 2; i++)
            {
                float lx = 1.06f + i * 0.3f;
                Cyl(w, body, "RoofLadderRail", new Vector3(lx, ladderMid, ladderZ), new Vector3(0.055f, ladderH, 0.055f), metal, false);
                for (int b = 0; b < 3; b++)
                    Box(w, body, "RoofLadderStandoff", new Vector3(lx, 1.55f + b * 1.2f, RearExt - 0.055f), new Vector3(0.04f, 0.05f, 0.13f), metal, false);
                Box(w, body, "RoofLadderHook", new Vector3(lx, ladderTop, RearExt + 0.02f), new Vector3(0.055f, 0.055f, 0.34f), metal, false);
                Box(w, body, "RoofLadderFoot", new Vector3(lx, 4.31f, RearExt + 0.18f), new Vector3(0.05f, 0.48f, 0.05f), metal, false);
            }
            int rungCount = 10;
            for (int i = 0; i < rungCount; i++)
            {
                float ry = ladderBottom + 0.18f + i * ((ladderTop - ladderBottom - 0.36f) / (rungCount - 1));
                Cyl(w, body, "RoofLadderRung", new Vector3(1.21f, ry, ladderZ), new Vector3(0.045f, 0.15f, 0.045f), metal, false,
                    new Vector3(0f, 0f, 90f));
            }

            // --- Задняя часть: ступенька бампера, светоотражатели, габариты на крыше ---
            Box(w, body, "RearBumperStep", new Vector3(0f, 0.8f, RearExt - 0.27f), new Vector3(1.2f, 0.04f, 0.16f), metal, false);
            for (int s = -1; s <= 1; s += 2)
                Box(w, body, "RearReflector", new Vector3(s * 1.28f, 1.0f, RearExt - 0.045f), new Vector3(0.14f, 0.05f, 0.02f), lampRed, false);
            for (int i = -1; i <= 1; i++)
                Box(w, body, "RoofRearMarker", new Vector3(i * 0.4f, CeilY + 0.185f, RearExt + 0.05f), new Vector3(0.14f, 0.04f, 0.06f), lampRed, false);

            // --- Боковые вентиляционные решётки, лючки и пробка бака ---
            AddLouver(w, body, -ExtW - 0.016f, 2.35f, -4.52f, paintShade, blackTrim);
            AddLouver(w, body, ExtW + 0.016f, 2.32f, 1.8f, paintShade, blackTrim);
            Box(w, body, "WaterFillHatch", new Vector3(-ExtW - 0.02f, 1.42f, 1.9f), new Vector3(0.03f, 0.22f, 0.3f), paintShade, false);
            Cyl(w, body, "WaterFillCap", new Vector3(-ExtW - 0.035f, 1.42f, 1.9f), new Vector3(0.13f, 0.02f, 0.13f), chrome, false, new Vector3(0f, 0f, 90f));
            Box(w, body, "ShorePowerHatch", new Vector3(-ExtW - 0.02f, 1.42f, -4.55f), new Vector3(0.03f, 0.22f, 0.28f), paintShade, false);
            Box(w, body, "ShorePowerLatch", new Vector3(-ExtW - 0.04f, 1.42f, -4.55f), new Vector3(0.02f, 0.06f, 0.08f), chrome, false);
            Box(w, body, "FuelFillerDoor", new Vector3(ExtW + 0.022f, 1.46f, -4.52f), new Vector3(0.035f, 0.32f, 0.36f), paintShade, false);
            Box(w, body, "FuelFillerRing", new Vector3(ExtW + 0.044f, 1.46f, -4.52f), new Vector3(0.02f, 0.16f, 0.16f), blackTrim, false);
            Cyl(w, body, "FuelFillerCap", new Vector3(ExtW + 0.058f, 1.46f, -4.52f), new Vector3(0.11f, 0.014f, 0.11f), chrome, false, new Vector3(0f, 0f, 90f));
        }

        private static void AddLouver(WorldGenerator w, Transform body, float x, float y, float z, Material panel, Material dark)
        {
            Box(w, body, "SideVentPanel", new Vector3(x, y, z), new Vector3(0.025f, 0.34f, 0.54f), panel, false);
            for (int i = 0; i < 5; i++)
                Box(w, body, "SideVentSlat", new Vector3(x + Mathf.Sign(x) * 0.018f, y - 0.12f + i * 0.06f, z),
                    new Vector3(0.016f, 0.025f, 0.44f), dark, false);
        }

        // =====================================================================
        //  Визуал апгрейдов
        // =====================================================================

        private static void BuildBullBar(WorldGenerator w, Transform body, RvController controller,
            Material metal, Material chrome, Material stripeDark)
        {
            var root = new GameObject("BullBarUpgrade").transform;
            root.SetParent(body, false);
            float z = 5.84f; // перед базовым кенгурятником и массивным бампером
            for (int s = -1; s <= 1; s += 2)
            {
                Cyl(w, root, "BullUpright", new Vector3(s * 1.05f, 1.12f, z), new Vector3(0.12f, 0.64f, 0.12f), metal, false);
                Cyl(w, root, "BullWrap", new Vector3(s * 1.15f, 1.12f, 5.62f), new Vector3(0.09f, 0.26f, 0.09f), metal, false,
                    new Vector3(90f, 0f, 0f));
                BoxRot(w, root, "BullSideTube", new Vector3(s * 1.2f, 1.12f, 5.62f), new Vector3(0.09f, 0.09f, 0.52f),
                    new Vector3(0f, s * 18f, 0f), metal, false);
            }
            Box(w, root, "BullTopTube", new Vector3(0f, 1.76f, z), new Vector3(2.34f, 0.11f, 0.11f), chrome, false);
            Box(w, root, "BullMidTube", new Vector3(0f, 1.26f, z + 0.02f), new Vector3(2.34f, 0.1f, 0.1f), metal, false);
            Box(w, root, "BullLowTube", new Vector3(0f, 0.72f, z), new Vector3(2.34f, 0.1f, 0.1f), metal, false);
            // Боковые вертикальные перекладины (центр свободен под лебёдку и бензопилу).
            for (int i = -1; i <= 1; i += 2)
                Box(w, root, "BullGrilleBar", new Vector3(i * 0.34f, 1.19f, z + 0.08f), new Vector3(0.09f, 1.08f, 0.09f), stripeDark, false);
            Box(w, root, "BullCenterPlate", new Vector3(0f, 1.46f, z + 0.1f), new Vector3(0.56f, 0.3f, 0.05f), stripeDark, false);
            controller.bullBarVisual = root;
            root.gameObject.SetActive(false);
        }

        private static void BuildWindowBoards(WorldGenerator w, Transform body, RvController controller,
            Material wood, Material darkWood)
        {
            var root = new GameObject("WindowBoardsUpgrade").transform;
            root.SetParent(body, false);

            // Борта (плоскость YZ): left living, right kitchen, cab left/right.
            float boardX = ExtW + 0.06f;
            AddPlanksSide(w, root, -boardX, 2.55f, -3.25f, 1.66f, wood, darkWood, -1f);
            AddPlanksSide(w, root, boardX, 2.55f, -1.15f, 1.66f, wood, darkWood, 1f);
            AddPlanksSide(w, root, -boardX, 2.60f, 3.55f, 1.84f, wood, darkWood, -1f);
            AddPlanksSide(w, root, boardX, 2.60f, 3.55f, 1.84f, wood, darkWood, 1f);

            // Заднее окно (плоскость XY).
            AddPlanksBack(w, root, -5.215f, 2.55f, -0.65f, 1.06f, wood, darkWood);
            // Лобовое стекло (плоскость XY снаружи).
            AddPlanksFront(w, root, 5.11f, 2.75f, 0f, HalfW * 2f + 0.08f, wood, darkWood);

            controller.boardsVisual = root;
            root.gameObject.SetActive(false);
        }

        private static void AddPlanksSide(WorldGenerator w, Transform parent, float x, float yCenter, float zCenter,
            float width, Material wood, Material dark, float side)
        {
            for (int i = -1; i <= 1; i++)
            {
                float y = yCenter + i * 0.3f;
                float tilt = (i == 0 ? 0f : (i * 5f * side));
                BoxRot(w, parent, "Board", new Vector3(x, y, zCenter), new Vector3(0.04f, 0.17f, width + 0.12f),
                    new Vector3(tilt, 0f, 0f), i == 0 ? dark : wood, false);
            }
        }

        private static void AddPlanksBack(WorldGenerator w, Transform parent, float z, float yCenter, float xCenter,
            float width, Material wood, Material dark)
        {
            for (int i = -1; i <= 1; i++)
            {
                float y = yCenter + i * 0.3f;
                BoxRot(w, parent, "Board", new Vector3(xCenter, y, z), new Vector3(width + 0.16f, 0.17f, 0.04f),
                    new Vector3(0f, 0f, i * 4f), i == 0 ? dark : wood, false);
            }
        }

        private static void AddPlanksFront(WorldGenerator w, Transform parent, float z, float yCenter, float xCenter,
            float width, Material wood, Material dark)
        {
            for (int i = -1; i <= 1; i++)
            {
                float y = yCenter + i * 0.42f;
                BoxRot(w, parent, "Board", new Vector3(xCenter, y, z), new Vector3(width + 0.1f, 0.19f, 0.045f),
                    new Vector3(0f, 0f, i * 3.5f), i == 0 ? dark : wood, false);
            }
            for (int i = -1; i <= 1; i += 2)
            {
                BoxRot(w, parent, "BoardBrace", new Vector3(xCenter + i * 0.55f, yCenter, z + 0.04f),
                    new Vector3(0.14f, 1.36f, 0.035f), new Vector3(0f, 0f, i * 10f), dark, false);
            }
        }

        private static void BuildChainsaw(WorldGenerator w, Transform body, RvController controller,
            Material orange, Material metal, Material chrome, Material frame)
        {
            var root = new GameObject("ChainsawUpgrade").transform;
            root.SetParent(body, false);

            // Корпус пилы на переднем бампере.
            Box(w, root, "SawMotor", new Vector3(0f, 1.0f, 5.46f), new Vector3(0.38f, 0.4f, 0.54f), orange, false);
            Box(w, root, "SawCover", new Vector3(0f, 1.08f, 5.74f), new Vector3(0.28f, 0.28f, 0.12f), metal, false);
            Box(w, root, "SawHandle", new Vector3(0f, 1.26f, 5.4f), new Vector3(0.1f, 0.12f, 0.3f), frame, false);
            Cyl(w, root, "SawCap", new Vector3(0f, 1.225f, 5.55f), new Vector3(0.12f, 0.03f, 0.12f), chrome, false);
            Box(w, root, "SawMountL", new Vector3(-0.24f, 0.82f, 5.3f), new Vector3(0.06f, 0.34f, 0.16f), metal, false);
            Box(w, root, "SawMountR", new Vector3(0.24f, 0.82f, 5.3f), new Vector3(0.06f, 0.34f, 0.16f), metal, false);

            // Вращающаяся звёздочка у основания шины.
            var sprocket = new GameObject("SawSprocket").transform;
            sprocket.SetParent(root, false);
            sprocket.localPosition = new Vector3(0.21f, 1.0f, 5.76f);
            Cyl(w, sprocket, "SprocketDisc", Vector3.zero, new Vector3(0.24f, 0.02f, 0.24f), chrome, false, new Vector3(0f, 0f, 90f));
            Box(w, sprocket, "SprocketMarkA", new Vector3(0f, 0.07f, 0f), new Vector3(0.035f, 0.05f, 0.05f), frame, false);
            Box(w, sprocket, "SprocketMarkB", new Vector3(0f, -0.07f, 0f), new Vector3(0.035f, 0.05f, 0.05f), frame, false);
            controller.chainsawSprocket = sprocket;

            // Шина с зубьями: качается/вибрирует при работе.
            var bar = new GameObject("SawBar").transform;
            bar.SetParent(root, false);
            bar.localPosition = new Vector3(0f, 1.0f, 5.7f);
            Box(w, bar, "SawBlade", new Vector3(0f, 0f, 0.78f), new Vector3(0.07f, 0.3f, 1.5f), chrome, false);
            Box(w, bar, "SawBladeTip", new Vector3(0f, 0f, 1.56f), new Vector3(0.07f, 0.22f, 0.12f), chrome, false);
            Box(w, bar, "SawBladeSpine", new Vector3(0f, 0f, 0.78f), new Vector3(0.085f, 0.08f, 1.5f), metal, false);
            for (int k = 0; k < 9; k++)
            {
                float z = 0.12f + k * 0.165f;
                Box(w, bar, "SawToothTop", new Vector3(0f, 0.172f, z), new Vector3(0.09f, 0.055f, 0.075f), metal, false);
                Box(w, bar, "SawToothBottom", new Vector3(0f, -0.172f, z), new Vector3(0.09f, 0.055f, 0.075f), metal, false);
            }
            Box(w, bar, "SawToothTip", new Vector3(0f, 0f, 1.64f), new Vector3(0.09f, 0.26f, 0.06f), metal, false);
            controller.chainsawBar = bar;

            controller.chainsawVisual = root;
            root.gameObject.SetActive(false);
        }
    }
}
