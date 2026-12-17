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

            Material paint = M.Colored(new Color(0.87f, 0.84f, 0.76f));
            Material paintShade = M.Colored(new Color(0.78f, 0.75f, 0.67f));
            Material stripe = M.Colored(new Color(0.62f, 0.27f, 0.13f));
            Material stripeDark = M.Colored(new Color(0.3f, 0.19f, 0.12f));
            Material roofMat = M.Colored(new Color(0.72f, 0.72f, 0.68f));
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
            Material cushionDark = M.Colored(new Color(0.22f, 0.26f, 0.35f));
            Material blanket = M.Colored(new Color(0.52f, 0.2f, 0.17f));
            Material frame = M.Colored(new Color(0.2f, 0.17f, 0.14f));
            Material tile = M.Colored(new Color(0.8f, 0.82f, 0.8f));
            Material sinkMetal = M.Colored(new Color(0.62f, 0.64f, 0.66f));
            Material lampWarm = M.Lamp;
            Material lampRed = M.Mat("rvtaillight", new Color(0.9f, 0.14f, 0.1f), true);
            Material lampWhite = M.Mat("rvheadlight", new Color(1f, 0.94f, 0.78f), true);
            Material sawOrange = M.Colored(new Color(0.86f, 0.38f, 0.1f));
            Material glass = M.TransparentGlass("rv", new Color(0.58f, 0.76f, 0.86f), 0.16f);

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
            Box(w, body, "FloorSlab", new Vector3(0f, FloorY - 0.09f, centerZ), new Vector3(ExtW * 2f, 0.18f, lengthZ), floorMat, true);
            Box(w, body, "FloorInner", new Vector3(0f, FloorY + 0.006f, centerZ), new Vector3(HalfW * 2f - 0.04f, 0.012f, lengthZ - 0.16f), floorMat, false);
            Box(w, body, "Chassis", new Vector3(0f, 0.47f, centerZ), new Vector3(2.7f, 0.26f, 9.55f), metal, true);
            Box(w, body, "ChassisRailL", new Vector3(-1.16f, 0.58f, centerZ), new Vector3(0.16f, 0.2f, 9.8f), metal, false);
            Box(w, body, "ChassisRailR", new Vector3(1.16f, 0.58f, centerZ), new Vector3(0.16f, 0.2f, 9.8f), metal, false);
            Box(w, body, "RearBumper", new Vector3(0f, 0.62f, RearExt - 0.1f), new Vector3(3.5f, 0.26f, 0.24f), metal, true);
            Box(w, body, "FrontBumper", new Vector3(0f, 0.62f, FrontExt + 0.08f), new Vector3(3.5f, 0.26f, 0.24f), metal, true);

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
            Box(w, body, "ToiletMirror", new Vector3(1.635f, 2.1f, -4.05f), new Vector3(0.03f, 0.66f, 0.48f), M.Glass, false);
            Cyl(w, body, "ToiletPaper", new Vector3(0.29f, 1.32f, -4.25f), new Vector3(0.13f, 0.07f, 0.13f), white, false,
                new Vector3(0f, 0f, 90f));
            AddRoomLight(w, body, "ToiletLight", new Vector3(0.92f, 3.72f, -4.2f), new Color(1f, 0.88f, 0.68f), 0.9f, 4.2f);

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

            // Ограждение на крыше по периметру и вокруг люка (сзади люк открыт для выхода с лестницы).
            float roofRailX = ExtW - 0.07f;
            AddRoofRail(w, body, new Vector3(-roofRailX, roofH, -4.98f), new Vector3(-roofRailX, roofH, 4.96f), roofMat, 6);
            AddRoofRail(w, body, new Vector3(roofRailX, roofH, -4.98f), new Vector3(roofRailX, roofH, 4.96f), roofMat, 6);
            AddRoofRail(w, body, new Vector3(-roofRailX, roofH, -4.98f), new Vector3(roofRailX, roofH, -4.98f), roofMat, 3);
            AddRoofRail(w, body, new Vector3(-roofRailX, roofH, 4.96f), new Vector3(roofRailX, roofH, 4.96f), roofMat, 3);
            AddRoofRail(w, body, new Vector3(hatchX1 + 0.07f, roofH, hatchZ0), new Vector3(hatchX1 + 0.07f, roofH, hatchZ1), roofMat, 3);
            AddRoofRail(w, body, new Vector3(hatchX0, roofH, hatchZ1 + 0.02f), new Vector3(hatchX1 + 0.07f, roofH, hatchZ1 + 0.02f), roofMat, 2);
            // Кондиционер и вентиляция на крыше.
            Box(w, body, "RoofAC", new Vector3(0.62f, roofH + 0.14f, 2.5f), new Vector3(0.8f, 0.28f, 1.05f), white, true);
            Box(w, body, "RoofACGrille", new Vector3(0.62f, roofH + 0.285f, 2.5f), new Vector3(0.62f, 0.02f, 0.8f), metal, false);
            Box(w, body, "RoofVent", new Vector3(0.35f, roofH + 0.08f, -3.6f), new Vector3(0.55f, 0.16f, 0.55f), roofMat, true);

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

            // Сиденья и посадочные точки.
            float seatExitX = ExtW + 1.28f;
            RvSeat driverSeat = BuildSeat(w, body, controller, "DriverSeat", -0.72f, 3.42f, RvSeatKind.Driver,
                new Vector3(seatExitX, 0f, 3.42f), cushion, cushionDark, frame, metal);
            RvSeat passengerSeat = BuildSeat(w, body, controller, "PassengerSeat", 0.72f, 3.42f, RvSeatKind.Passenger,
                new Vector3(seatExitX, 0f, 3.42f), cushion, cushionDark, frame, metal);
            controller.driverSeat = driverSeat;
            controller.passengerSeat = passengerSeat;
            // Центральная консоль с рычагом.
            Box(w, body, "CenterConsole", new Vector3(0f, 0.96f, 3.8f), new Vector3(0.22f, 0.36f, 1.1f), frame, true);
            Cyl(w, body, "GearLever", new Vector3(0f, 1.24f, 4.0f), new Vector3(0.04f, 0.16f, 0.04f), chrome, false);
            w.Shape(PrimitiveType.Sphere, "GearKnob", new Vector3(0f, 1.42f, 4.0f), Vector3.one * 0.1f, M.Brass, body, false);
            // Коврик кабины.
            Box(w, body, "CabMat", new Vector3(0f, FloorY + 0.015f, 3.6f), new Vector3(1.7f, 0.02f, 2.0f), frame, false);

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
            Box(w, body, "KitchenBacksplash", new Vector3(HalfW - 0.025f, FloorY + 1.25f, kitCZ), new Vector3(0.03f, 0.55f, kitLen), tile, false);
            // Дверцы и ручки.
            for (int i = 0; i < 4; i++)
            {
                float z = kitZ0 + 0.34f + i * 0.55f;
                Box(w, body, "KitchenDoor", new Vector3(kitX0 - 0.015f, FloorY + 0.46f, z), new Vector3(0.025f, 0.7f, 0.46f), wood, false);
                Box(w, body, "KitchenHandle", new Vector3(kitX0 - 0.04f, FloorY + 0.68f, z), new Vector3(0.03f, 0.04f, 0.2f), chrome, false);
            }
            // Мойка.
            Box(w, body, "SinkBasin", new Vector3(kitCX - 0.03f, FloorY + 0.975f, -0.55f), new Vector3(0.36f, 0.035f, 0.5f), sinkMetal, false);
            Box(w, body, "SinkInner", new Vector3(kitCX - 0.03f, FloorY + 0.985f, -0.55f), new Vector3(0.28f, 0.03f, 0.42f), frame, false);
            Cyl(w, body, "FaucetStem", new Vector3(HalfW - 0.08f, FloorY + 1.16f, -0.55f), new Vector3(0.045f, 0.17f, 0.045f), chrome, false);
            BoxRot(w, body, "FaucetSpout", new Vector3(HalfW - 0.14f, FloorY + 1.33f, -0.55f), new Vector3(0.2f, 0.045f, 0.045f),
                new Vector3(0f, 0f, 0f), chrome, false);
            // Плита.
            Box(w, body, "StoveTop", new Vector3(kitCX - 0.02f, FloorY + 0.978f, -1.65f), new Vector3(0.52f, 0.03f, 0.62f), frame, false);
            for (int i = 0; i < 2; i++)
                Cyl(w, body, "Burner", new Vector3(kitCX - 0.02f, FloorY + 0.998f, -1.82f + i * 0.34f),
                    new Vector3(0.26f, 0.012f, 0.26f), metal, false);
            Box(w, body, "OvenFront", new Vector3(kitX0 - 0.015f, FloorY + 0.44f, -1.65f), new Vector3(0.025f, 0.62f, 0.56f), frame, false);
            Box(w, body, "OvenHandle", new Vector3(kitX0 - 0.045f, FloorY + 0.7f, -1.65f), new Vector3(0.03f, 0.04f, 0.44f), chrome, false);
            // Чайник и разделочная доска.
            Cyl(w, body, "Kettle", new Vector3(kitCX, FloorY + 1.1f, -1.32f), new Vector3(0.2f, 0.115f, 0.2f), chrome, false);
            Cyl(w, body, "KettleLid", new Vector3(kitCX, FloorY + 1.245f, -1.32f), new Vector3(0.12f, 0.025f, 0.12f), frame, false);
            Box(w, body, "CuttingBoard", new Vector3(kitCX + 0.02f, FloorY + 0.99f, 0.02f), new Vector3(0.34f, 0.025f, 0.44f), wood, false);
            // Верхние шкафчики и вытяжка.
            Box(w, body, "UpperCabinet", new Vector3(HalfW - 0.16f, 3.0f, kitCZ), new Vector3(0.32f, 0.68f, kitLen), wood, true);
            for (int i = 0; i < 3; i++)
            {
                float z = kitZ0 + 0.45f + i * 0.72f;
                Box(w, body, "UpperDoor", new Vector3(HalfW - 0.325f, 3.0f, z), new Vector3(0.02f, 0.58f, 0.64f), innerAccent, false);
                Box(w, body, "UpperHandle", new Vector3(HalfW - 0.345f, 2.78f, z), new Vector3(0.03f, 0.1f, 0.035f), chrome, false);
            }
            Box(w, body, "RangeHood", new Vector3(HalfW - 0.22f, 2.42f, -1.65f), new Vector3(0.42f, 0.24f, 0.66f), counter, false);
            Box(w, body, "UnderCabinetGlow", new Vector3(HalfW - 0.18f, 2.63f, kitCZ), new Vector3(0.06f, 0.035f, kitLen - 0.2f), lampWarm, false);

            // Холодильник в переднем правом углу.
            float fridgeX = HalfW - 0.34f;
            Box(w, body, "Fridge", new Vector3(fridgeX, FloorY + 0.92f, 1.79f), new Vector3(0.64f, 1.84f, 0.68f), tile, true);
            Box(w, body, "FridgeDoor", new Vector3(fridgeX - 0.325f, FloorY + 0.92f, 1.79f), new Vector3(0.03f, 1.72f, 0.6f), white, false);
            Box(w, body, "FridgeHandle", new Vector3(fridgeX - 0.35f, FloorY + 1.1f, 1.53f), new Vector3(0.03f, 0.5f, 0.04f), chrome, false);
            Box(w, body, "FridgeSeam", new Vector3(fridgeX - 0.34f, FloorY + 1.3f, 1.79f), new Vector3(0.03f, 0.025f, 0.6f), frame, false);

            // ================================================================
            //  Диванчики, столик, кровать, ковёр
            // ================================================================
            // Диванчик у левого борта перед кроватью (не заходит на лестницу).
            Box(w, body, "SofaBase", new Vector3(-1.31f, FloorY + 0.22f, -2.36f), new Vector3(0.62f, 0.44f, 0.72f), frame, true);
            Box(w, body, "SofaSeat", new Vector3(-1.27f, FloorY + 0.5f, -2.36f), new Vector3(0.58f, 0.14f, 0.68f), cushion, false);
            Box(w, body, "SofaBack", new Vector3(-1.59f, FloorY + 0.78f, -2.36f), new Vector3(0.12f, 0.66f, 0.72f), cushionDark, false);
            Box(w, body, "SofaArmA", new Vector3(-1.29f, FloorY + 0.6f, -2.06f), new Vector3(0.62f, 0.36f, 0.12f), frame, false);
            Box(w, body, "SofaArmB", new Vector3(-1.29f, FloorY + 0.6f, -2.66f), new Vector3(0.62f, 0.36f, 0.12f), frame, false);
            Box(w, body, "SofaPillow", new Vector3(-1.39f, FloorY + 0.76f, -2.25f), new Vector3(0.12f, 0.34f, 0.34f), blanket, false);
            // Маленький столик перед диванчиком.
            Box(w, body, "CoffeeTableTop", new Vector3(-0.69f, FloorY + 0.46f, -2.31f), new Vector3(0.34f, 0.05f, 0.62f), wood, true);
            Box(w, body, "CoffeeTableLeg", new Vector3(-0.69f, FloorY + 0.23f, -2.31f), new Vector3(0.1f, 0.46f, 0.1f), frame, false);
            // Пространство у перегородки слева свободно для подхода к широкой лестнице на крышу.
            // Ковёр в проходе.
            Box(w, body, "Rug", new Vector3(0.35f, FloorY + 0.018f, -0.85f), new Vector3(0.9f, 0.018f, 1.7f), M.Rug, false);
            Box(w, body, "RugStripe", new Vector3(0.35f, FloorY + 0.03f, -0.85f), new Vector3(0.3f, 0.014f, 1.5f), innerAccent, false);

            // Кровать у левого борта в корме (шире под расширенный корпус).
            Box(w, body, "BedBase", new Vector3(-0.86f, FloorY + 0.18f, -3.9f), new Vector3(1.54f, 0.36f, 2.2f), darkWood, true);
            Box(w, body, "BedMattress", new Vector3(-0.86f, FloorY + 0.46f, -3.9f), new Vector3(1.48f, 0.2f, 2.12f), white, true);
            Box(w, body, "BedBlanket", new Vector3(-0.83f, FloorY + 0.57f, -4.15f), new Vector3(1.46f, 0.06f, 1.45f), blanket, false);
            Box(w, body, "BedPillow", new Vector3(-0.86f, FloorY + 0.63f, -3.02f), new Vector3(0.86f, 0.14f, 0.36f), white, false);
            Box(w, body, "BedHeadboard", new Vector3(-0.86f, FloorY + 0.62f, -2.78f), new Vector3(1.54f, 0.7f, 0.07f), darkWood, false);

            // Декор: картина, часы, растение на полке.
            Box(w, body, "WallArt", new Vector3(-1.63f, 2.25f, -2.1f), new Vector3(0.03f, 0.54f, 0.72f), stripeDark, false);
            Box(w, body, "WallArtInner", new Vector3(-1.61f, 2.25f, -2.1f), new Vector3(0.02f, 0.42f, 0.6f), innerAccent, false);
            Cyl(w, body, "WallClock", new Vector3(0.2f, 3.0f, -5.02f), new Vector3(0.34f, 0.02f, 0.34f), white, false,
                new Vector3(90f, 0f, 0f));
            Box(w, body, "CeilingLightLivingFront", new Vector3(0.2f, CeilY - 0.06f, -0.5f), new Vector3(1.0f, 0.05f, 0.22f), lampWarm, false);
            Box(w, body, "CeilingLightLivingRear", new Vector3(0.3f, CeilY - 0.06f, -3.2f), new Vector3(0.8f, 0.05f, 0.22f), lampWarm, false);
            Box(w, body, "CeilingLightCab", new Vector3(0f, CeilY - 0.06f, 3.3f), new Vector3(0.5f, 0.05f, 0.2f), lampWarm, false);
            AddRoomLight(w, body, "LivingLightFront", new Vector3(0.2f, 3.45f, -0.6f), new Color(1f, 0.87f, 0.68f), 1.5f, 6.5f);
            AddRoomLight(w, body, "LivingLightRear", new Vector3(0.25f, 3.45f, -3.3f), new Color(1f, 0.84f, 0.62f), 1.3f, 6.0f);
            AddRoomLight(w, body, "CabLight", new Vector3(0f, 3.45f, 3.5f), new Color(1f, 0.88f, 0.7f), 1.2f, 5.5f);

            // ================================================================
            //  Внешний декор: полосы, зеркала, фары, маркиза
            // ================================================================
            Box(w, body, "StripeL", new Vector3(-ExtW - 0.015f, 1.38f, -0.05f), new Vector3(0.03f, 0.62f, 10.0f), stripe, false);
            Box(w, body, "StripeR", new Vector3(ExtW + 0.015f, 1.38f, -3.05f), new Vector3(0.03f, 0.62f, 4.1f), stripe, false);
            Box(w, body, "StripeR2", new Vector3(ExtW + 0.015f, 1.38f, 3.25f), new Vector3(0.03f, 0.62f, 3.5f), stripe, false);
            Box(w, body, "StripeL2", new Vector3(-ExtW - 0.015f, 1.82f, -0.05f), new Vector3(0.03f, 0.1f, 10.0f), stripeDark, false);
            Box(w, body, "StripeR2b", new Vector3(ExtW + 0.015f, 1.82f, -3.05f), new Vector3(0.03f, 0.1f, 4.1f), stripeDark, false);
            Box(w, body, "StripeR3", new Vector3(ExtW + 0.015f, 1.82f, 3.25f), new Vector3(0.03f, 0.1f, 3.5f), stripeDark, false);
            Box(w, body, "StripeFront", new Vector3(0f, 1.38f, FrontExt + 0.015f), new Vector3(ExtW * 2f, 0.5f, 0.03f), stripe, false);
            Box(w, body, "StripeRear", new Vector3(0f, 1.38f, RearExt - 0.015f), new Vector3(ExtW * 2f, 0.5f, 0.03f), stripe, false);
            // Зеркала боковые.
            for (int s = -1; s <= 1; s += 2)
            {
                Box(w, body, "MirrorArm", new Vector3(s * (ExtW + 0.18f), 2.45f, 4.62f), new Vector3(0.3f, 0.05f, 0.05f), metal, false);
                Box(w, body, "MirrorHousing", new Vector3(s * (ExtW + 0.34f), 2.42f, 4.62f), new Vector3(0.07f, 0.34f, 0.2f), frame, false);
                Box(w, body, "MirrorGlass", new Vector3(s * (ExtW + 0.305f), 2.42f, 4.62f), new Vector3(0.015f, 0.28f, 0.15f), M.Glass, false);
            }
            // Фары и задние фонари.
            for (int s = -1; s <= 1; s += 2)
            {
                Cyl(w, body, "HeadlightBezel", new Vector3(s * 1.16f, 1.05f, FrontExt + 0.02f), new Vector3(0.3f, 0.02f, 0.3f), metal, false,
                    new Vector3(90f, 0f, 0f));
                Cyl(w, body, "Headlight", new Vector3(s * 1.16f, 1.05f, FrontExt + 0.035f), new Vector3(0.24f, 0.02f, 0.24f), lampWhite, false,
                    new Vector3(90f, 0f, 0f));
                Box(w, body, "TailLight", new Vector3(s * 1.18f, 1.05f, RearExt - 0.02f), new Vector3(0.34f, 0.18f, 0.04f), lampRed, false);
            }
            Box(w, body, "FrontGrille", new Vector3(0f, 1.05f, FrontExt + 0.02f), new Vector3(1.2f, 0.3f, 0.04f), metal, false);
            Box(w, body, "FrontPlate", new Vector3(0f, 0.62f, FrontExt + 0.21f), new Vector3(0.6f, 0.16f, 0.03f), white, false);
            Box(w, body, "RearPlate", new Vector3(0.5f, 0.9f, RearExt - 0.03f), new Vector3(0.6f, 0.16f, 0.03f), white, false);
            // Маркиза над входом.
            Cyl(w, body, "AwningRoll", new Vector3(ExtW + 0.12f, 3.62f, 0.9f), new Vector3(0.16f, 1.45f, 0.16f), stripe, false,
                new Vector3(90f, 0f, 0f));
            Box(w, body, "Exhaust", new Vector3(1.5f, 0.45f, -4.2f), new Vector3(0.08f, 0.08f, 1.6f), metal, false);
            // Фара-прожектор (реальный источник света).
            var headGo = new GameObject("RvHeadlightLight");
            headGo.transform.SetParent(body, false);
            headGo.transform.localPosition = new Vector3(0f, 1.15f, 5.25f);
            headGo.transform.localRotation = Quaternion.Euler(7f, 0f, 0f);
            var headLight = headGo.AddComponent<Light>();
            headLight.type = LightType.Spot;
            headLight.color = new Color(1f, 0.9f, 0.72f);
            headLight.intensity = 2.4f;
            headLight.range = 28f;
            headLight.spotAngle = 66f;
            headLight.shadows = LightShadows.None;

            // Брызговики / накладки арок.
            for (int s = -1; s <= 1; s += 2)
            {
                for (int a = 0; a < 2; a++)
                {
                    float az = a == 0 ? FrontAxleZ : RearAxleZ;
                    Box(w, body, "WheelArchTop", new Vector3(s * (ExtW - 0.04f), 1.12f, az), new Vector3(0.1f, 0.08f, 1.26f), stripeDark, false);
                }
            }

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
                Box(w, hinge, "DoorWindow", pos, size, w.M.TransparentGlass("rv", new Color(0.58f, 0.76f, 0.86f), 0.16f), false);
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
            Cyl(w, spinT, "Tire", Vector3.zero, new Vector3(WheelRadius * 2f, 0.19f, WheelRadius * 2f), rubber, true,
                new Vector3(0f, 0f, 90f));
            for (int s = -1; s <= 1; s += 2)
            {
                Cyl(w, spinT, "Hub", new Vector3(s * 0.2f, 0f, 0f), new Vector3(0.56f, 0.015f, 0.56f), metal, false,
                    new Vector3(0f, 0f, 90f));
                Cyl(w, spinT, "HubCap", new Vector3(s * 0.218f, 0f, 0f), new Vector3(0.24f, 0.012f, 0.24f), chrome, false,
                    new Vector3(0f, 0f, 90f));
                // Спицы-болты, чтобы вращение было заметно.
                for (int b = 0; b < 4; b++)
                {
                    float a = b * Mathf.PI * 0.5f;
                    BoxRot(w, spinT, "Lug", new Vector3(s * 0.228f, Mathf.Sin(a) * 0.17f, Mathf.Cos(a) * 0.17f),
                        new Vector3(0.03f, 0.055f, 0.055f), Vector3.zero, chrome, false);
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
        //  Визуал апгрейдов
        // =====================================================================

        private static void BuildBullBar(WorldGenerator w, Transform body, RvController controller,
            Material metal, Material chrome, Material stripeDark)
        {
            var root = new GameObject("BullBarUpgrade").transform;
            root.SetParent(body, false);
            float z = 5.32f;
            for (int s = -1; s <= 1; s += 2)
            {
                Cyl(w, root, "BullUpright", new Vector3(s * 1.05f, 1.12f, z), new Vector3(0.11f, 0.62f, 0.11f), metal, false);
                Cyl(w, root, "BullWrap", new Vector3(s * 1.15f, 1.12f, 5.08f), new Vector3(0.09f, 0.2f, 0.09f), metal, false,
                    new Vector3(90f, 0f, 0f));
                BoxRot(w, root, "BullSideTube", new Vector3(s * 1.2f, 1.12f, 5.18f), new Vector3(0.09f, 0.09f, 0.44f),
                    new Vector3(0f, s * 28f, 0f), metal, false);
            }
            Box(w, root, "BullTopTube", new Vector3(0f, 1.72f, z), new Vector3(2.3f, 0.1f, 0.1f), chrome, false);
            Box(w, root, "BullMidTube", new Vector3(0f, 1.22f, z + 0.02f), new Vector3(2.3f, 0.1f, 0.1f), metal, false);
            Box(w, root, "BullLowTube", new Vector3(0f, 0.72f, z), new Vector3(2.3f, 0.1f, 0.1f), metal, false);
            for (int i = -1; i <= 1; i++)
                Box(w, root, "BullGrilleBar", new Vector3(i * 0.32f, 1.15f, z + 0.08f), new Vector3(0.09f, 1.08f, 0.09f), stripeDark, false);
            Box(w, root, "BullCenterPlate", new Vector3(0f, 1.22f, z + 0.14f), new Vector3(0.56f, 0.34f, 0.05f), stripeDark, false);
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
