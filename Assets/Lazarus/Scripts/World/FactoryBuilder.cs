using UnityEngine;

namespace Lazarus
{
    /// <summary>
    /// Завод: кирпично-бетонный цех с пилообразной крышей и окнами верхнего света,
    /// трубы с дымом, резервуары и трубы, огороженный двор с контейнерами и скудным лутом.
    /// </summary>
    public static class FactoryBuilder
    {
        public static void Build(WorldGenerator w, Vector3 center, int index)
        {
            MaterialLibrary M = w.M;
            bool second = index % 2 == 1;
            string title = second ? "Завод «Восток»" : "Завод «Заря»";

            Color wallColor = second ? new Color(0.36f, 0.41f, 0.45f) : new Color(0.46f, 0.46f, 0.44f);
            Color trimColor = second ? new Color(0.16f, 0.19f, 0.22f) : new Color(0.3f, 0.27f, 0.24f);
            Material wall = M.Colored(wallColor);
            Material trim = M.Colored(trimColor);
            Material roof = M.Colored(new Color(0.25f, 0.26f, 0.28f));
            Material pipe = M.Colored(new Color(0.48f, 0.44f, 0.36f));
            Material floor = M.Colored(new Color(0.36f, 0.37f, 0.36f));
            Material machineGreen = M.Colored(new Color(0.22f, 0.33f, 0.27f));
            Material machineRed = M.Colored(new Color(0.46f, 0.2f, 0.17f));
            Material glassDark = M.Mat("factoryglass", new Color(0.32f, 0.45f, 0.5f), true);
            Material lampWarm = M.Mat("factorylamp", new Color(1f, 0.82f, 0.5f), true);

            var factory = new GameObject("Factory · " + title).transform;
            factory.SetParent(w.Root, false);
            factory.position = new Vector3(center.x, 0f, center.z);
            w.Reserve(center.x, center.z, 31f, 32.8f);

            // ================================================================
            //  Цех: 34 × 24 м, вход с юга (z = +8), задняя стена z = -16
            // ================================================================
            const float hw = 17f, hd = 12f, cz = -4f, wallT = 0.5f, baseY = 0.14f, wallH = 9.2f;
            float topY = baseY + wallH;

            w.Prim("HallFloor", new Vector3(0f, 0.07f, cz), new Vector3(hw * 2f - 0.4f, 0.14f, hd * 2f - 0.4f), floor, factory, true);
            w.Prim("HallPlinth", new Vector3(0f, 0.16f, cz), new Vector3(hw * 2f + 0.5f, 0.32f, hd * 2f + 0.5f), M.Concrete, factory, true);

            // Передняя стена с широким проёмом ворот (7.2 м).
            const float gateHalf = 3.6f;
            float sideW = hw - gateHalf;
            w.Prim("FrontWallL", new Vector3(-hw + sideW * 0.5f, baseY + wallH * 0.5f, hd + cz), new Vector3(sideW, wallH, wallT), wall, factory, true);
            w.Prim("FrontWallR", new Vector3(hw - sideW * 0.5f, baseY + wallH * 0.5f, hd + cz), new Vector3(sideW, wallH, wallT), wall, factory, true);
            w.Prim("FrontLintel", new Vector3(0f, baseY + 6.2f + (wallH - 6.2f) * 0.5f, hd + cz), new Vector3(gateHalf * 2f, wallH - 6.2f, wallT), wall, factory, true);

            for (int side = -1; side <= 1; side += 2)
            {
                // Боковые и задняя стены.
                w.Prim("SideWall", new Vector3(side * hw, baseY + wallH * 0.5f, cz), new Vector3(wallT, wallH, hd * 2f), wall, factory, true);
                w.Prim("CornerColumn", new Vector3(side * (hw + 0.05f), baseY + wallH * 0.5f, hd + cz), new Vector3(0.85f, wallH + 0.3f, 0.85f), trim, factory, true);
                w.Prim("BackCornerColumn", new Vector3(side * (hw + 0.05f), baseY + wallH * 0.5f, -hd + cz), new Vector3(0.85f, wallH + 0.3f, 0.85f), trim, factory, true);

                // Пилястры вдоль боковой стены.
                for (int p = -1; p <= 1; p++)
                    w.Prim("Pilaster", new Vector3(side * (hw + 0.2f), baseY + wallH * 0.5f, cz + p * 7.6f), new Vector3(0.5f, wallH, 0.8f), trim, factory, false);

                // Окна верхнего света на боковых стенах.
                for (int k = -2; k <= 2; k++)
                {
                    float wz = cz + k * 4.5f;
                    WindowPanel(w, factory, new Vector3(side * (hw + 0.27f), 7.2f, wz), new Vector3(0.07f, 2.1f, 3.3f), glassDark, trim, side > 0);
                }

                // Ворота-ставни по бокам проёма: рёбра жёсткости.
                for (int r = 0; r < 5; r++)
                {
                    w.Prim("GateRib", new Vector3(side * (gateHalf + 0.22f), baseY + 0.6f + r * 1.25f, hd + cz + 0.3f),
                        new Vector3(0.36f, 0.18f, 0.08f), M.DarkMetal, factory, false);
                }
            }
            w.Prim("RollupHousing", new Vector3(0f, 6.25f + baseY, hd + cz + 0.35f), new Vector3(gateHalf * 2f + 0.7f, 0.55f, 0.65f), M.DarkMetal, factory, false);
            w.Prim("GateLintelTrim", new Vector3(0f, baseY + 6.05f, hd + cz + 0.3f), new Vector3(gateHalf * 2f + 1.0f, 0.14f, 0.14f), M.RoadMark, factory, false);

            // Задняя стена с тремя высокими окнами.
            w.Prim("BackWall", new Vector3(0f, baseY + wallH * 0.5f, -hd + cz), new Vector3(hw * 2f, wallH, wallT), wall, factory, true);
            for (int k = -1; k <= 1; k++)
                WindowPanel(w, factory, new Vector3(k * 9.5f, 6.9f, -hd + cz - 0.28f), new Vector3(4.2f, 2.6f, 0.07f), glassDark, trim, true);

            // Крупные окна на фасаде по обе стороны ворот.
            for (int side = -1; side <= 1; side += 2)
            {
                for (int k = 0; k < 2; k++)
                {
                    float wx = side * (6.4f + k * 6.2f);
                    WindowPanel(w, factory, new Vector3(wx, 4.3f, hd + cz + 0.27f), new Vector3(3.6f, 2.4f, 0.07f), glassDark, trim, true);
                }
            }

            // ================================================================
            //  Пилообразная крыша: 4 пролёта с ленточным остеклением
            // ================================================================
            const int bays = 4;
            float bayW = hw * 2f / bays;
            float rise = 2.75f;
            float slopeAngle = Mathf.Atan2(rise, bayW) * Mathf.Rad2Deg;
            float slopeLen = Mathf.Sqrt(bayW * bayW + rise * rise);
            float roofMidY = topY + rise * 0.5f;

            for (int b = 0; b < bays; b++)
            {
                float x0 = -hw + b * bayW;
                float x1 = x0 + bayW;
                float xc = (x0 + x1) * 0.5f;

                w.PrimEuler("SawRoof", new Vector3(xc, roofMidY, cz), new Vector3(slopeLen + 0.12f, 0.22f, hd * 2f + 0.9f),
                    new Vector3(0f, 0f, slopeAngle), roof, factory, false);

                // Фальцы кровли.
                for (int s = 0; s < 5; s++)
                {
                    float fz = cz - hd - 0.2f + s * (hd * 2f + 0.4f) / 4f;
                    w.PrimEuler("RoofSeam", new Vector3(xc, roofMidY + 0.14f, fz), new Vector3(slopeLen + 0.1f, 0.06f, 0.09f),
                        new Vector3(0f, 0f, slopeAngle), M.DarkMetal, factory, false);
                }

                // Вертикальный фонарь на высоком краю пролёта.
                float fx = x1 - 0.15f;
                float fh = rise - 0.15f;
                w.Prim("SawGlow", new Vector3(fx, topY + fh * 0.5f + 0.05f, cz), new Vector3(0.1f, fh, hd * 2f - 2.4f), glassDark, factory, false);
                w.Prim("SawGlowTop", new Vector3(fx, topY + fh + 0.08f, cz), new Vector3(0.24f, 0.14f, hd * 2f - 2.0f), trim, factory, false);
                w.Prim("SawGlowBottom", new Vector3(fx, topY + 0.08f, cz), new Vector3(0.24f, 0.14f, hd * 2f - 2.0f), trim, factory, false);
                for (int m = -2; m <= 2; m++)
                    w.Prim("SawMullion", new Vector3(fx, topY + fh * 0.5f + 0.05f, cz + m * 4.4f), new Vector3(0.16f, fh, 0.12f), trim, factory, false);
            }

            // Торцевые стенки под скатами.
            for (int side = -1; side <= 1; side += 2)
            {
                w.Prim("SawEndCap", new Vector3(side * (hw + 0.08f), topY + rise * 0.48f, cz), new Vector3(0.3f, rise, hd * 2f + 0.8f), trim, factory, false);
                w.Prim("SawEndCapLower", new Vector3(side * (hw + 0.12f), topY - 0.35f, cz), new Vector3(0.42f, 0.65f, hd * 2f + 1.0f), wall, factory, false);
            }

            // Водосточные трубы по углам.
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                {
                    float px = sx * (hw + 0.38f);
                    float pz = sz > 0 ? cz + hd + 0.38f : cz - hd - 0.38f;
                    w.Shape(PrimitiveType.Cylinder, "Downpipe", new Vector3(px, baseY + wallH * 0.5f + 0.2f, pz), new Vector3(0.22f, wallH * 0.5f + 0.1f, 0.22f), M.DarkMetal, factory, false);
                }

            // ================================================================
            //  Трубы с дымом
            // ================================================================
            Chimney(w, factory, new Vector3(-21.5f, 0f, -13f), 23f, 3.9f, 2.8f, M.Brick, index);
            Chimney(w, factory, new Vector3(21.5f, 0f, -13f), 18.5f, 3.5f, 2.5f, second ? wall : M.Brick, index + 1);

            // ================================================================
            //  Двор, ограда и ворота
            // ================================================================
            w.Prim("YardSlab", new Vector3(0f, 0.03f, 6.5f), new Vector3(55.2f, 0.06f, 43.6f), floor, factory, false);
            Material fenceBase = M.Concrete;
            Material fenceMetal = M.DarkMetal;

            float fy = 0f;
            FenceSection(w, factory, new Vector3(-27.6f, fy, -18.2f), new Vector3(27.6f, fy, -18.2f), fenceBase, fenceMetal);
            FenceSection(w, factory, new Vector3(-27.6f, fy, -18.2f), new Vector3(-27.6f, fy, 30f), fenceBase, fenceMetal);
            FenceSection(w, factory, new Vector3(27.6f, fy, -18.2f), new Vector3(27.6f, fy, 30f), fenceBase, fenceMetal);
            FenceSection(w, factory, new Vector3(-27.6f, fy, 30f), new Vector3(-4.0f, fy, 30f), fenceBase, fenceMetal);
            FenceSection(w, factory, new Vector3(4.0f, fy, 30f), new Vector3(27.6f, fy, 30f), fenceBase, fenceMetal);

            // Въездные ворота: массивные столбы, перекладина с вывеской и фонарь.
            Material signMat = M.Colored(second ? new Color(0.2f, 0.3f, 0.38f) : new Color(0.42f, 0.2f, 0.17f));
            for (int side = -1; side <= 1; side += 2)
            {
                w.Prim("GatePillar", new Vector3(side * 4.15f, 2.25f, 30f), new Vector3(0.85f, 4.5f, 0.85f), M.Brick, factory, true);
                w.Prim("GatePillarCap", new Vector3(side * 4.15f, 4.56f, 30f), new Vector3(1.05f, 0.16f, 1.05f), M.Concrete, factory, false);
                w.Prim("GatePillarBase", new Vector3(side * 4.15f, 0.3f, 30f), new Vector3(1.1f, 0.6f, 1.1f), M.Concrete, factory, true);
            }
            w.Prim("GateBeam", new Vector3(0f, 4.35f, 30f), new Vector3(9.4f, 0.38f, 0.42f), M.DarkMetal, factory, false);
            w.Prim("GateSign", new Vector3(0f, 4.35f, 30.24f), new Vector3(5.6f, 0.95f, 0.1f), signMat, factory, false);
            w.Prim("GateSignLine", new Vector3(0f, 4.35f, 30.3f), new Vector3(5.0f, 0.1f, 0.03f), M.RoadMark, factory, false);
            w.Prim("GateSignMarkL", new Vector3(-2.2f, 4.35f, 30.3f), new Vector3(0.28f, 0.52f, 0.03f), M.Brass, factory, false);
            w.Prim("GateSignMarkR", new Vector3(2.2f, 4.35f, 30.3f), new Vector3(0.28f, 0.52f, 0.03f), M.Brass, factory, false);
            AddLamp(w, factory, new Vector3(0f, 3.85f, 30.35f), lampWarm, 1.35f, 12f);

            // Дорожка от ворот к тротуару.
            Vector3 from = factory.TransformPoint(new Vector3(0f, 0f, 30.6f));
            Vector3 to = factory.TransformPoint(new Vector3(0f, 0f, 34.6f));
            w.MakePath(new Vector3(from.x, 0f, from.z), new Vector3(to.x, 0f, to.z), 5.2f, M.Concrete, 0f, 4);

            // ================================================================
            //  Резервуары и трубы во дворе
            // ================================================================
            Tank(w, factory, new Vector3(22.4f, 0f, -8.0f), 2.25f, 7.8f, pipe, trim, 1);
            Tank(w, factory, new Vector3(22.4f, 0f, -1.4f), 2.0f, 6.2f, pipe, trim, 2);
            PipeRun(w, factory, new Vector3(18.2f, 6.4f, -8.0f), new Vector3(21.0f, 6.4f, -8.0f), 0.26f, pipe);
            PipeRun(w, factory, new Vector3(20.3f, 4.9f, -1.4f), new Vector3(20.3f, 4.9f, -4.8f), 0.24f, pipe);
            PipeRun(w, factory, new Vector3(20.3f, 4.9f, -4.8f), new Vector3(20.3f, 6.4f, -8.0f), 0.24f, pipe);

            // ================================================================
            //  Контейнеры, паллеты, бочки и трубы на складе под открытым небом
            // ================================================================
            Container(w, factory, new Vector3(-15.5f, 0f, 20.4f), 14f, second ? new Color(0.22f, 0.32f, 0.42f) : new Color(0.48f, 0.24f, 0.18f));
            Container(w, factory, new Vector3(14.8f, 0f, 21.4f), -11f, second ? new Color(0.46f, 0.33f, 0.18f) : new Color(0.23f, 0.34f, 0.4f));
            Container(w, factory, new Vector3(-15.5f, 2.62f, 20.4f), 14f, new Color(0.27f, 0.35f, 0.27f));

            for (int i = 0; i < 3; i++)
                Pallet(w, factory, new Vector3(-5.5f + i * 2.1f, 0f, 13.5f + (i % 2) * 1.2f), 6f * i, i);

            for (int i = 0; i < 5; i++)
            {
                float px = -24.5f + i * 0.65f;
                w.ShapeEuler(PrimitiveType.Cylinder, "YardPipe", new Vector3(px, 0.32f + (i / 3) * 0.56f, 20.6f),
                    new Vector3(0.5f, 2.7f, 0.5f), new Vector3(0f, 0f, 90f), pipe, factory, true);
            }
            HouseFurniture.Crate(w, factory, -6.8f, 26.2f, 12f, 0.88f);
            HouseFurniture.Crate(w, factory, -7.75f, 26.4f, -6f, 0.74f);
            HouseFurniture.Crate(w, factory, 8.2f, 14.6f, 18f, 0.86f);
            HouseFurniture.Crate(w, factory, 9.1f, 15.1f, -10f, 0.7f);
            HouseFurniture.Barrel(w, factory, -9.4f, 15.2f, true);
            HouseFurniture.Barrel(w, factory, -10.15f, 15.6f, true);
            HouseFurniture.Barrel(w, factory, 24.8f, 16.2f, true);

            // ================================================================
            //  Внутри цеха: станки, конвейер, стеллажи, свет
            // ================================================================
            Machine(w, factory, new Vector3(-10.2f, 0.14f, -11.4f), 0f, machineGreen, trim, 0);
            Machine(w, factory, new Vector3(-4.8f, 0.14f, -11.8f), 0f, machineRed, trim, 1);
            Machine(w, factory, new Vector3(-12.6f, 0.14f, -5.4f), 90f, machineGreen, trim, 2);

            // Конвейер вдоль правой стены.
            float convX = 11.2f, convZ = -2.6f, convLen = 15.5f;
            w.Prim("ConveyorBelt", new Vector3(convX, 0.96f, convZ), new Vector3(1.9f, 0.12f, convLen), M.DarkMetal, factory, true);
            w.Prim("ConveyorFrameL", new Vector3(convX - 0.86f, 0.86f, convZ), new Vector3(0.14f, 0.3f, convLen + 0.2f), machineGreen, factory, false);
            w.Prim("ConveyorFrameR", new Vector3(convX + 0.86f, 0.86f, convZ), new Vector3(0.14f, 0.3f, convLen + 0.2f), machineGreen, factory, false);
            for (int i = 0; i < 5; i++)
                w.Prim("ConveyorLeg", new Vector3(convX, 0.48f, convZ - convLen * 0.5f + 0.6f + i * (convLen - 1.2f) / 4f),
                    new Vector3(1.7f, 0.72f, 0.14f), machineGreen, factory, false);
            for (int i = 0; i < 9; i++)
                w.ShapeEuler(PrimitiveType.Cylinder, "Roller", new Vector3(convX, 1.06f, convZ - convLen * 0.5f + 0.85f + i * 1.72f),
                    new Vector3(0.18f, 0.8f, 0.18f), new Vector3(0f, 0f, 90f), M.Colored(new Color(0.55f, 0.56f, 0.58f)), factory, false);
            for (int i = 0; i < 4; i++)
            {
                float boxX = convX + (i % 2 == 0 ? -0.24f : 0.22f);
                float boxZ = convZ - 5f + i * 3.2f;
                Material boxMat = i % 2 == 0 ? M.Wood : M.Colored(new Color(0.4f, 0.42f, 0.34f));
                w.PrimEuler("BeltCrate", new Vector3(boxX, 1.33f, boxZ), new Vector3(0.56f, 0.56f, 0.56f), new Vector3(0f, 14f * i, 0f), boxMat, factory, false);
                w.PrimEuler("BeltCrateStrap", new Vector3(boxX, 1.33f, boxZ), new Vector3(0.6f, 0.1f, 0.6f), new Vector3(0f, 14f * i, 0f), M.Colored(new Color(0.28f, 0.2f, 0.12f)), factory, false);
            }

            // Стеллажи вдоль левой стены.
            Rack(w, factory, new Vector3(-15.3f, 0.14f, -0.8f), 0f, trim, M.Wood);
            Rack(w, factory, new Vector3(-15.3f, 0.14f, 3.6f), 0f, trim, M.Wood);
            Rack(w, factory, new Vector3(5.8f, 0.14f, -14.6f), 90f, trim, M.Wood);

            HouseFurniture.Crate(w, factory, 3.8f, -3.2f, 8f, 0.82f);
            HouseFurniture.Crate(w, factory, 4.7f, -2.7f, -14f, 0.66f);
            HouseFurniture.Crate(w, factory, 3.6f, -2.2f, 22f, 0.58f);
            HouseFurniture.Barrel(w, factory, -2.8f, 4.6f, true);
            HouseFurniture.Barrel(w, factory, -3.5f, 4.9f, true);
            HouseFurniture.Crate(w, factory, 0.2f, -13.3f, 4f, 0.9f);
            HouseFurniture.Crate(w, factory, 1.2f, -13.2f, -9f, 0.72f);

            // Подвесные светильники.
            for (int i = 0; i < 4; i++)
            {
                Vector3 lp = new Vector3(i < 2 ? -8f : 5.5f, 8.6f, i % 2 == 0 ? -9f : 0.8f);
                w.Prim("HangingLampCord", lp + Vector3.up * 0.3f, new Vector3(0.05f, 0.7f, 0.05f), M.DarkMetal, factory, false);
                w.PrimEuler("HangingLampShade", lp, new Vector3(1.5f, 0.34f, 1.0f), new Vector3(0f, 0f, 0f), M.DarkMetal, factory, false);
                w.Prim("HangingLampGlow", lp + Vector3.down * 0.19f, new Vector3(1.15f, 0.05f, 0.7f), lampWarm, factory, false);
                AddLamp(w, factory, lp + Vector3.down * 0.55f, lampWarm, 1.55f, 16f);
            }

            // ================================================================
            //  Скудный, но заслуженный лут
            // ================================================================
            Vector3[] inside =
            {
                new Vector3(-10.2f, 0.86f, -10.1f),
                new Vector3(-12.9f, 0.76f, -5.4f),
                new Vector3(11.2f, 1.24f, 3.2f),
                new Vector3(3.9f, 0.28f, -3.0f),
                new Vector3(0.6f, 0.28f, -12.6f),
                new Vector3(-6.6f, 0.32f, 2.6f),
                new Vector3(7.8f, 0.32f, 5.4f)
            };
            Vector3[] yard =
            {
                new Vector3(-6.8f, 0.3f, 25.2f),
                new Vector3(-13.8f, 0.3f, 17.4f),
                new Vector3(14.2f, 0.3f, 18.3f),
                new Vector3(24.2f, 0.3f, 13.8f),
                new Vector3(1.8f, 0.3f, 20.6f),
                new Vector3(-22.8f, 0.3f, 22.8f)
            };

            int spot = Random.Range(0, inside.Length);
            if (Random.value < 0.42f)
                WeaponPickup.Create(factory.TransformPoint(inside[spot]), WeaponDatabase.RandomWeapon());
            spot = (spot + 1) % inside.Length;
            if (Random.value < 0.62f)
            {
                WeaponDef def = WeaponDatabase.RandomWeapon();
                WeaponPickup.Create(factory.TransformPoint(inside[spot]), def, true, Mathf.Max(6, def.ammoPerPickup / 3));
            }
            if (Random.value < 0.38f)
            {
                WeaponDef def = WeaponDatabase.RandomWeapon();
                WeaponPickup.Create(factory.TransformPoint(inside[(spot + 2) % inside.Length]), def, true, Mathf.Max(6, def.ammoPerPickup / 3));
            }
            for (int i = 0; i < 2; i++)
            {
                if (Random.value < 0.62f)
                    ScrapPickup.Create(factory.TransformPoint(inside[(spot + 3 + i * 2) % inside.Length]), Random.Range(10, 18));
            }

            int ys = Random.Range(0, yard.Length);
            if (Random.value < 0.18f)
                WeaponPickup.Create(factory.TransformPoint(yard[ys]), WeaponDatabase.RandomWeapon());
            if (Random.value < 0.34f)
            {
                WeaponDef def = WeaponDatabase.RandomWeapon();
                WeaponPickup.Create(factory.TransformPoint(yard[(ys + 1) % yard.Length]), def, true, Mathf.Max(6, def.ammoPerPickup / 3));
            }
            for (int i = 0; i < 2; i++)
            {
                if (Random.value < 0.7f)
                    ScrapPickup.Create(factory.TransformPoint(yard[(ys + 2 + i) % yard.Length]), Random.Range(9, 17));
            }

            Debug.Log("[Lazarus] Построен завод: " + title);
        }

        // =====================================================================
        //  Вспомогательные элементы
        // =====================================================================

        private static void WindowPanel(WorldGenerator w, Transform parent, Vector3 pos, Vector3 size,
            Material glass, Material frame, bool mullionsAlongX)
        {
            w.Prim("FactoryGlass", pos, size, glass, parent, false);
            float hx = size.x * 0.5f + 0.06f, hy = size.y * 0.5f + 0.07f, hz = size.z * 0.5f + 0.06f;
            w.Prim("WinTop", pos + Vector3.up * hy, new Vector3(size.x + 0.24f, 0.14f, size.z + 0.24f), frame, parent, false);
            w.Prim("WinBottom", pos - Vector3.up * hy, new Vector3(size.x + 0.32f, 0.16f, size.z + 0.32f), frame, parent, false);
            if (mullionsAlongX)
            {
                int count = Mathf.Max(1, Mathf.RoundToInt(size.x / 0.9f));
                for (int i = 0; i <= count; i++)
                {
                    float x = pos.x - size.x * 0.5f + size.x * i / count;
                    w.Prim("WinMullion", new Vector3(x, pos.y, pos.z), new Vector3(0.09f, size.y, size.z + 0.08f), frame, parent, false);
                }
                w.Prim("WinCross", pos, new Vector3(size.x, 0.08f, size.z + 0.08f), frame, parent, false);
            }
            else
            {
                int count = Mathf.Max(1, Mathf.RoundToInt(size.z / 0.9f));
                for (int i = 0; i <= count; i++)
                {
                    float z = pos.z - size.z * 0.5f + size.z * i / count;
                    w.Prim("WinMullion", new Vector3(pos.x, pos.y, z), new Vector3(size.x + 0.08f, size.y, 0.09f), frame, parent, false);
                }
                w.Prim("WinCross", pos, new Vector3(size.x + 0.08f, 0.08f, size.z), frame, parent, false);
            }
        }

        private static void AddLamp(WorldGenerator w, Transform parent, Vector3 localPos, Material glow, float intensity, float range)
        {
            var go = new GameObject("FactoryLight");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.8f, 0.52f);
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
        }

        private static void Chimney(WorldGenerator w, Transform parent, Vector3 localPos, float height,
            float baseDiam, float topDiam, Material brick, int variant)
        {
            MaterialLibrary M = w.M;
            Material band = w.M.Colored(new Color(0.72f, 0.7f, 0.66f));
            float baseH = 5.2f;
            w.Shape(PrimitiveType.Cylinder, "ChimneyBase", localPos + new Vector3(0f, baseH * 0.5f, 0f),
                new Vector3(baseDiam, baseH * 0.5f, baseDiam), brick, parent, true);
            w.Shape(PrimitiveType.Cylinder, "ChimneyFoot", localPos + new Vector3(0f, 0.35f, 0f),
                new Vector3(baseDiam + 0.5f, 0.35f, baseDiam + 0.5f), w.M.Concrete, parent, true);
            float shaftH = height - baseH;
            w.Shape(PrimitiveType.Cylinder, "ChimneyShaft", localPos + new Vector3(0f, baseH + shaftH * 0.5f, 0f),
                new Vector3(topDiam, shaftH * 0.5f, topDiam), brick, parent, true);

            // Светлые кольца и тёмная обойма сверху.
            for (int i = 0; i < 2; i++)
            {
                float y = baseH + 0.5f + i * (shaftH * 0.42f);
                float d = Mathf.Lerp(topDiam, topDiam + 0.16f, i == 0 ? 1f : 0f);
                w.Shape(PrimitiveType.Cylinder, "ChimneyRing", localPos + new Vector3(0f, y, 0f),
                    new Vector3(d, 0.16f, d), band, parent, false);
            }
            w.Shape(PrimitiveType.Cylinder, "ChimneyCrown", localPos + new Vector3(0f, height - 0.45f, 0f),
                new Vector3(topDiam + 0.3f, 0.5f, topDiam + 0.3f), M.DarkMetal, parent, false);
            w.Shape(PrimitiveType.Cylinder, "ChimneyBand", localPos + new Vector3(0f, height - 2.0f, 0f),
                new Vector3(topDiam + 0.2f, 0.22f, topDiam + 0.2f), band, parent, false);

            // Дым: несколько шаров, поднимающихся вверх и растворяющихся в воздухе.
            var plumeGo = new GameObject("SmokePlume");
            plumeGo.transform.SetParent(parent, false);
            plumeGo.transform.localPosition = localPos + new Vector3(0f, height + 0.2f, 0f);
            var plume = plumeGo.AddComponent<SmokePlume>();
            int puffs = 9;
            plume.puffs = new Transform[puffs];
            plume.startScales = new float[puffs];
            Material smoke = w.M.Colored(new Color(0.62f, 0.62f, 0.6f));
            for (int i = 0; i < puffs; i++)
            {
                float s = Random.Range(1.15f, 1.75f);
                plume.startScales[i] = s;
                var puff = w.Shape(PrimitiveType.Sphere, "SmokePuff", Vector3.zero, Vector3.one * s, smoke, plumeGo.transform, false);
                plume.puffs[i] = puff.transform;
            }
            plume.rise = 10.5f + variant * 0.8f;
            plume.speed = 0.1f + 0.012f * variant;
            plume.drift = variant % 2 == 0 ? 2.2f : -1.8f;
        }

        private static void FenceSection(WorldGenerator w, Transform parent, Vector3 a, Vector3 b, Material baseMat, Material metal)
        {
            Vector3 d = b - a;
            float len = d.magnitude;
            if (len < 0.5f) return;
            Vector3 dir = d / len;
            float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
            Vector3 mid = (a + b) * 0.5f;

            w.PrimEuler("FenceBase", mid + new Vector3(0f, 0.28f, 0f), new Vector3(0.34f, 0.56f, len), new Vector3(0f, yaw, 0f), baseMat, parent, true);
            int sections = Mathf.Max(1, Mathf.RoundToInt(len / 3.4f));
            for (int i = 0; i <= sections; i++)
            {
                Vector3 p = a + dir * (len * i / sections);
                w.Prim("FencePost", p + new Vector3(0f, 1.25f, 0f), new Vector3(0.14f, 2.0f, 0.14f), metal, parent, true);
                w.Prim("FencePostTip", p + new Vector3(0f, 2.3f, 0f), new Vector3(0.2f, 0.1f, 0.2f), metal, parent, false);
            }
            w.PrimEuler("FenceRailTop", mid + new Vector3(0f, 2.12f, 0f), new Vector3(0.08f, 0.09f, len), new Vector3(0f, yaw, 0f), metal, parent, true);
            w.PrimEuler("FenceRailMid", mid + new Vector3(0f, 1.42f, 0f), new Vector3(0.06f, 0.07f, len), new Vector3(0f, yaw, 0f), metal, parent, false);
            w.PrimEuler("FenceRailLow", mid + new Vector3(0f, 0.78f, 0f), new Vector3(0.06f, 0.07f, len), new Vector3(0f, yaw, 0f), metal, parent, false);

            // Прутья решётки.
            int bars = Mathf.Max(2, Mathf.RoundToInt(len / 0.52f));
            for (int i = 1; i < bars; i++)
            {
                Vector3 p = a + dir * (len * i / bars);
                w.Prim("FenceBar", p + new Vector3(0f, 1.42f, 0f), new Vector3(0.04f, 1.34f, 0.04f), metal, parent, false);
            }
        }

        private static void Tank(WorldGenerator w, Transform parent, Vector3 localPos, float radius, float height,
            Material body, Material trim, int variant)
        {
            Material ring = w.M.Colored(new Color(0.3f, 0.31f, 0.32f));
            Material hatch = w.M.Colored(new Color(0.6f, 0.42f, 0.2f));
            w.Shape(PrimitiveType.Cylinder, "TankPad", localPos + new Vector3(0f, 0.22f, 0f),
                new Vector3(radius * 2.5f, 0.22f, radius * 2.5f), w.M.Concrete, parent, true);
            w.Shape(PrimitiveType.Cylinder, "TankBody", localPos + new Vector3(0f, 0.4f + height * 0.5f, 0f),
                new Vector3(radius * 2f, height * 0.5f, radius * 2f), body, parent, true);
            for (int i = 0; i < 3; i++)
            {
                float y = 0.8f + i * (height - 1.4f) / 2f;
                w.Shape(PrimitiveType.Cylinder, "TankBand", localPos + new Vector3(0f, y, 0f),
                    new Vector3(radius * 2f + 0.14f, 0.12f, radius * 2f + 0.14f), trim, parent, false);
            }
            // Купол.
            w.Shape(PrimitiveType.Sphere, "TankDome", localPos + new Vector3(0f, 0.4f + height, 0f),
                new Vector3(radius * 2f, radius * 0.95f, radius * 2f), body, parent, false);
            w.Shape(PrimitiveType.Cylinder, "TankHatch", localPos + new Vector3(0f, 0.4f + height + radius * 0.42f, 0f),
                new Vector3(radius * 0.55f, 0.12f, radius * 0.55f), hatch, parent, false);
            // Лестница с поручнями.
            float lx = radius + 0.12f;
            for (int side = -1; side <= 1; side += 2)
                w.Prim("TankLadderRail", localPos + new Vector3(lx, 0.4f + height * 0.5f, side * 0.28f),
                    new Vector3(0.06f, height + 0.9f, 0.06f), ring, parent, false);
            int rungs = Mathf.RoundToInt((height + 0.6f) / 0.42f);
            for (int i = 0; i < rungs; i++)
                w.Prim("TankRung", localPos + new Vector3(lx, 0.85f + i * 0.42f, 0f),
                    new Vector3(0.055f, 0.055f, 0.58f), ring, parent, false);
            // Табличка с номером.
            Material plate = variant == 1 ? w.M.Colored(new Color(0.68f, 0.32f, 0.18f)) : w.M.Colored(new Color(0.32f, 0.44f, 0.56f));
            w.Prim("TankPlate", localPos + new Vector3(-radius - 0.02f, 0.4f + height * 0.68f, 0f),
                new Vector3(0.06f, 0.75f, 0.95f), plate, parent, false);
        }

        private static void PipeRun(WorldGenerator w, Transform parent, Vector3 a, Vector3 b, float radius, Material mat)
        {
            Vector3 mid = (a + b) * 0.5f;
            Vector3 d = b - a;
            float len = d.magnitude;
            if (len < 0.05f) return;
            Vector3 dir = d / len;
            var pipe = w.Shape(PrimitiveType.Cylinder, "PipeRun", mid, new Vector3(radius * 2f, len * 0.5f, radius * 2f),
                mat, parent, false);
            pipe.transform.localRotation = Quaternion.FromToRotation(Vector3.up, dir);
            w.Shape(PrimitiveType.Sphere, "PipeJoint", a, Vector3.one * radius * 2.4f, mat, parent, false);
            w.Shape(PrimitiveType.Sphere, "PipeJoint", b, Vector3.one * radius * 2.4f, mat, parent, false);
        }

        private static void Container(WorldGenerator w, Transform parent, Vector3 localPos, float yaw, Color color)
        {
            MaterialLibrary M = w.M;
            var c = new GameObject("ShippingContainer").transform;
            c.SetParent(parent, false);
            c.localPosition = localPos;
            c.localRotation = Quaternion.Euler(0f, yaw, 0f);
            Material body = w.M.Colored(color);
            Material darker = w.M.Colored(color * 0.72f);
            Material edge = w.M.Colored(color * 1.15f);
            Material metal = w.M.DarkMetal;

            w.Prim("ContainerBody", new Vector3(0f, 1.32f, 0f), new Vector3(6.1f, 2.6f, 2.6f), body, c, true);
            w.Prim("ContainerTop", new Vector3(0f, 2.66f, 0f), new Vector3(6.24f, 0.12f, 2.74f), edge, c, false);
            w.Prim("ContainerBottom", new Vector3(0f, 0.08f, 0f), new Vector3(6.24f, 0.16f, 2.74f), metal, c, false);
            for (int side = -1; side <= 1; side += 2)
            {
                for (int i = 0; i < 11; i++)
                {
                    float x = -2.55f + i * 0.51f;
                    w.Prim("ContainerRib", new Vector3(x, 1.32f, side * 1.32f), new Vector3(0.16f, 2.38f, 0.1f), darker, c, false);
                }
                w.Prim("ContainerCornerV", new Vector3(side * 3.02f, 1.32f, 1.28f), new Vector3(0.16f, 2.6f, 0.16f), edge, c, false);
                w.Prim("ContainerCornerV", new Vector3(side * 3.02f, 1.32f, -1.28f), new Vector3(0.16f, 2.6f, 0.16f), edge, c, false);
            }
            // Двери на торце +X.
            for (int side = -1; side <= 1; side += 2)
            {
                w.Prim("ContainerDoor", new Vector3(3.075f, 1.32f, side * 0.63f), new Vector3(0.08f, 2.38f, 1.2f), darker, c, false);
                w.Prim("ContainerDoorBar", new Vector3(3.14f, 1.32f, side * 0.63f), new Vector3(0.05f, 2.3f, 0.06f), metal, c, false);
                w.Prim("ContainerHandle", new Vector3(3.18f, 1.0f, side * 0.28f), new Vector3(0.06f, 0.3f, 0.08f), metal, c, false);
            }
            w.Prim("ContainerRoofRib", new Vector3(0f, 2.74f, 0f), new Vector3(6.2f, 0.05f, 0.12f), darker, c, false);
        }

        private static void Pallet(WorldGenerator w, Transform parent, Vector3 localPos, float yaw, int variant)
        {
            MaterialLibrary M = w.M;
            var p = new GameObject("Pallet").transform;
            p.SetParent(parent, false);
            p.localPosition = localPos;
            p.localRotation = Quaternion.Euler(0f, yaw, 0f);
            Material wood = w.M.Colored(new Color(0.52f, 0.4f, 0.25f));
            Material dark = w.M.Colored(new Color(0.36f, 0.27f, 0.16f));
            for (int i = -1; i <= 1; i++)
                w.Prim("PalletRunner", new Vector3(0f, 0.06f, i * 0.42f), new Vector3(1.5f, 0.1f, 0.12f), dark, p, true);
            for (int i = 0; i < 5; i++)
                w.Prim("PalletBoard", new Vector3(-0.66f + i * 0.33f, 0.15f, 0f), new Vector3(0.24f, 0.06f, 1.15f), wood, p, false);

            if (variant == 0)
            {
                HouseFurniture.Crate(w, p, -0.25f, 0f, 8f, 0.72f, true);
                HouseFurniture.Crate(w, p, 0.55f, 0.05f, -12f, 0.6f, true);
                HouseFurniture.Barrel(w, p, 0.1f, 0.15f, true);
            }
            else if (variant == 1)
            {
                for (int i = 0; i < 4; i++)
                    HouseFurniture.Barrel(w, p, -0.45f + (i % 2) * 0.9f, -0.25f + (i / 2) * 0.55f, true);
            }
            else
            {
                HouseFurniture.Crate(w, p, 0f, 0f, 5f, 0.85f, true);
                w.Prim("CrateTop", new Vector3(0.08f, 1.29f, -0.04f), new Vector3(0.6f, 0.6f, 0.6f), wood, p, false);
                w.Prim("CrateTopStrap", new Vector3(0.08f, 1.29f, -0.04f), new Vector3(0.64f, 0.1f, 0.64f), dark, p, false);
            }
        }

        private static void Machine(WorldGenerator w, Transform parent, Vector3 localPos, float yaw,
            Material body, Material trim, int variant)
        {
            MaterialLibrary M = w.M;
            var m = new GameObject("Machine").transform;
            m.SetParent(parent, false);
            m.localPosition = localPos;
            m.localRotation = Quaternion.Euler(0f, yaw, 0f);

            w.Prim("MachineBase", new Vector3(0f, 0.45f, 0f), new Vector3(3.4f, 0.9f, 2.1f), body, m, true);
            w.Prim("MachineBelt", new Vector3(0f, 0.93f, 0f), new Vector3(3.2f, 0.08f, 1.9f), M.DarkMetal, m, false);
            w.Prim("MachineBody", new Vector3(-1.05f, 1.75f, 0f), new Vector3(1.15f, 1.7f, 1.8f), body, m, true);
            w.Prim("MachineHead", new Vector3(-1.05f, 2.74f, 0f), new Vector3(1.3f, 0.28f, 2.0f), trim, m, false);
            w.Prim("MachineWindow", new Vector3(-1.05f, 1.92f, 0.915f), new Vector3(0.68f, 0.56f, 0.04f), M.Mat("factoryglass", new Color(0.32f, 0.45f, 0.5f), true), m, false);
            w.Prim("MachinePanel", new Vector3(-0.1f, 1.55f, 0.98f), new Vector3(1.15f, 0.68f, 0.08f), trim, m, false);
            for (int i = 0; i < 3; i++)
            {
                Material btn = i == 0 ? M.Colored(new Color(0.3f, 0.75f, 0.35f)) : i == 1 ? M.Colored(new Color(0.85f, 0.66f, 0.2f)) : M.Colored(new Color(0.78f, 0.25f, 0.2f));
                w.Shape(PrimitiveType.Cylinder, "MachineButton", new Vector3(-0.42f + i * 0.3f, 1.63f, 1.04f),
                    new Vector3(0.15f, 0.04f, 0.15f), btn, m, false).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            }

            if (variant == 1)
            {
                // Пресс: колонна и ползун.
                w.Prim("PressColumnL", new Vector3(0.48f, 2.2f, -0.72f), new Vector3(0.28f, 2.6f, 0.28f), trim, m, true);
                w.Prim("PressColumnR", new Vector3(0.48f, 2.2f, 0.72f), new Vector3(0.28f, 2.6f, 0.28f), trim, m, true);
                w.Prim("PressTop", new Vector3(0.48f, 3.5f, 0f), new Vector3(1.5f, 0.42f, 1.8f), body, m, true);
                w.Shape(PrimitiveType.Cylinder, "PressRam", new Vector3(0.48f, 2.65f, 0f), new Vector3(0.52f, 0.68f, 0.52f), M.Colored(new Color(0.62f, 0.64f, 0.66f)), m, false);
                w.Prim("PressPlate", new Vector3(0.48f, 1.82f, 0f), new Vector3(1.0f, 0.16f, 1.2f), M.DarkMetal, m, false);
            }
            else if (variant == 2)
            {
                // Длинный токарный станок.
                w.Prim("LatheBed", new Vector3(0.7f, 1.28f, 0f), new Vector3(2.9f, 0.32f, 0.9f), trim, m, true);
                w.ShapeEuler(PrimitiveType.Cylinder, "LatheShaft", new Vector3(0.65f, 1.7f, 0f),
                    new Vector3(0.28f, 1.1f, 0.28f), new Vector3(0f, 0f, 90f), M.Colored(new Color(0.6f, 0.62f, 0.64f)), m, false);
                w.Prim("LatheTail", new Vector3(2.05f, 1.72f, 0f), new Vector3(0.42f, 0.85f, 0.8f), body, m, true);
                w.Prim("LatheChuck", new Vector3(-0.42f, 1.72f, 0f), new Vector3(0.3f, 0.72f, 0.72f), M.DarkMetal, m, false);
            }
            else
            {
                // Стоматологический автомат с маховиком.
                w.ShapeEuler(PrimitiveType.Cylinder, "Flywheel", new Vector3(-0.5f, 1.95f, -1.02f),
                    new Vector3(1.25f, 0.11f, 1.25f), new Vector3(90f, 0f, 0f), M.Colored(new Color(0.55f, 0.46f, 0.3f)), m, false);
                w.ShapeEuler(PrimitiveType.Cylinder, "FlywheelHub", new Vector3(-0.5f, 1.95f, -1.14f),
                    new Vector3(0.42f, 0.14f, 0.42f), new Vector3(90f, 0f, 0f), trim, m, false);
                w.Prim("MachineChute", new Vector3(0.7f, 1.3f, 0.72f), new Vector3(1.1f, 0.2f, 0.7f), M.DarkMetal, m, false).transform.localRotation = Quaternion.Euler(24f, 0f, 0f);
            }
        }

        private static void Rack(WorldGenerator w, Transform parent, Vector3 localPos, float yaw, Material metal, Material wood)
        {
            MaterialLibrary M = w.M;
            var r = new GameObject("Rack").transform;
            r.SetParent(parent, false);
            r.localPosition = localPos;
            r.localRotation = Quaternion.Euler(0f, yaw, 0f);

            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    w.Prim("RackPost", new Vector3(sx * 1.25f, 1.35f, sz * 0.36f), new Vector3(0.1f, 2.7f, 0.1f), metal, r, true);
            for (int level = 0; level < 4; level++)
            {
                float y = 0.25f + level * 0.78f;
                w.Prim("RackShelf", new Vector3(0f, y, 0f), new Vector3(2.6f, 0.08f, 0.8f), wood, r, true);
                int boxes = 2 + (level % 2);
                for (int b = 0; b < boxes; b++)
                {
                    float bx = -0.85f + b * (1.7f / Mathf.Max(1, boxes - 1));
                    float bs = Random.Range(0.42f, 0.58f);
                    Material mat = (b + level) % 3 == 0 ? w.M.Colored(new Color(0.4f, 0.42f, 0.34f)) : wood;
                    w.Prim("RackBox", new Vector3(bx, y + 0.04f + bs * 0.5f, 0f), new Vector3(bs, bs, bs * 0.9f), mat, r, false);
                }
            }
        }
    }

    /// <summary>Дым из заводской трубы: шары всплывают вверх, растут и растворяются в высоте.</summary>
    public class SmokePlume : MonoBehaviour
    {
        public Transform[] puffs;
        public float[] startScales;
        public float rise = 10f;
        public float speed = 0.1f;
        public float drift = 2f;
        private float seed;

        private void Start()
        {
            seed = Random.Range(0f, 20f);
        }

        private void Update()
        {
            if (puffs == null) return;
            int count = puffs.Length;
            for (int i = 0; i < count; i++)
            {
                Transform p = puffs[i];
                if (p == null) continue;
                float t = Mathf.Repeat(Time.time * speed + i / (float)count, 1f);
                float phase = i * 2.13f + seed;
                float sway = Mathf.Sin(t * 4.2f + phase) * (0.35f + t * 0.8f);
                float x = sway + t * t * drift;
                float z = Mathf.Cos(t * 3.1f + phase * 1.3f) * (0.3f + t * 0.7f) + t * drift * 0.3f;
                p.localPosition = new Vector3(x, t * rise, z);
                float appear = Mathf.Clamp01(t / 0.12f);
                float vanish = 1f - Mathf.Clamp01((t - 0.72f) / 0.28f);
                float s = startScales != null && i < startScales.Length ? startScales[i] : 1.4f;
                p.localScale = Vector3.one * s * (0.55f + t * 1.35f) * appear * vanish;
            }
        }
    }
}
