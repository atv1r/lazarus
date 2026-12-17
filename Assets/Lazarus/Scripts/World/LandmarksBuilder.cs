using UnityEngine;

namespace Lazarus
{
    /// <summary>
    /// Две главные достопримечательности карты: старая церковь на юго-западе
    /// и водонапорная башня на северо-востоке. Со дворами, деталями и скудным лутом.
    /// </summary>
    public static class LandmarksBuilder
    {
        // =====================================================================
        //  Церковь
        // =====================================================================
        public static void Church(WorldGenerator w, Vector3 center)
        {
            MaterialLibrary M = w.M;
            Material stone = M.Colored(new Color(0.66f, 0.62f, 0.54f));
            Material stoneDark = M.Colored(new Color(0.48f, 0.45f, 0.39f));
            Material trim = M.Colored(new Color(0.77f, 0.73f, 0.64f));
            Material slate = M.Colored(new Color(0.25f, 0.26f, 0.3f));
            Material glassBlue = M.Mat("stained_blue", new Color(0.22f, 0.42f, 0.62f), true);
            Material glassGold = M.Mat("stained_gold", new Color(0.8f, 0.56f, 0.22f), true);
            Material glassRed = M.Mat("stained_red", new Color(0.66f, 0.22f, 0.24f), true);
            Material glassViolet = M.Mat("stained_violet", new Color(0.46f, 0.28f, 0.6f), true);
            Material woodDark = M.Colored(new Color(0.34f, 0.2f, 0.12f));
            Material woodRed = M.Colored(new Color(0.43f, 0.2f, 0.14f));
            Material cloth = M.Colored(new Color(0.82f, 0.78f, 0.66f));
            Material candle = M.Colored(new Color(0.9f, 0.87f, 0.75f));
            Material flame = M.Mat("candle_flame", new Color(1f, 0.72f, 0.3f), true);

            var church = new GameObject("Landmark · Церковь").transform;
            church.SetParent(w.Root, false);
            church.position = center;
            w.Reserve(center.x, center.z, 14f, 15.5f);

            const float hw = 7f, hd = 10f, wallT = 0.5f, baseY = 0.14f, wallH = 6.8f;
            float topY = baseY + wallH;
            float roofRise = 4.9f;

            // Фундамент и пол.
            w.Prim("ChurchPlinth", new Vector3(0f, 0.16f, 0f), new Vector3(hw * 2f + 0.8f, 0.32f, hd * 2f + 0.8f), M.Concrete, church, true);
            w.Prim("ChurchFloor", new Vector3(0f, 0.155f, 0f), new Vector3(hw * 2f - 0.2f, 0.03f, hd * 2f - 0.2f), M.Colored(new Color(0.5f, 0.46f, 0.4f)), church, false);

            // Боковые и задняя стены.
            for (int side = -1; side <= 1; side += 2)
            {
                w.Prim("ChurchSideWall", new Vector3(side * hw, baseY + wallH * 0.5f, 0f), new Vector3(wallT, wallH, hd * 2f), stone, church, true);
                w.Prim("ChurchSidePlinth", new Vector3(side * (hw + 0.08f), 0.5f, 0f), new Vector3(0.35f, 1.0f, hd * 2f + 0.4f), stoneDark, church, false);

                // Контрфорсы вдоль стен.
                for (int i = -2; i <= 2; i++)
                {
                    float z = i * 3.9f;
                    w.Prim("Buttress", new Vector3(side * (hw + 0.38f), baseY + wallH * 0.35f, z), new Vector3(0.7f, wallH * 0.7f, 0.62f), stoneDark, church, false);
                    w.Prim("ButtressCap", new Vector3(side * (hw + 0.38f), baseY + wallH * 0.7f, z), new Vector3(0.78f, 0.2f, 0.7f), trim, church, false);
                }

                // Три высоких витражных окна с каждой стороны.
                Material[] sideGlass = { glassBlue, glassGold, glassRed };
                for (int k = 0; k < 3; k++)
                {
                    float wz = -5.3f + k * 5.3f;
                    ChurchWindow(w, church, new Vector3(side * (hw + 0.28f), 3.95f, wz), true, 1.35f, 3.5f, sideGlass[k], trim, stoneDark);
                }
            }

            w.Prim("ChurchBackWall", new Vector3(0f, baseY + wallH * 0.5f, -hd), new Vector3(hw * 2f, wallH, wallT), stone, church, true);
            w.Prim("ChurchBackPlinth", new Vector3(0f, 0.5f, -hd - 0.08f), new Vector3(hw * 2f + 0.4f, 1.0f, 0.35f), stoneDark, church, false);
            ChurchWindow(w, church, new Vector3(0f, 4.1f, -hd - 0.28f), false, 2.4f, 3.8f, glassViolet, trim, stoneDark);

            // Передняя стена с дверным проёмом.
            const float doorHalf = 1.3f;
            float frontSide = hw - doorHalf;
            w.Prim("ChurchFrontL", new Vector3(-hw + frontSide * 0.5f, baseY + wallH * 0.5f, hd), new Vector3(frontSide, wallH, wallT), stone, church, true);
            w.Prim("ChurchFrontR", new Vector3(hw - frontSide * 0.5f, baseY + wallH * 0.5f, hd), new Vector3(frontSide, wallH, wallT), stone, church, true);
            w.Prim("ChurchDoorLintel", new Vector3(0f, 3.64f + (topY - 3.64f) * 0.5f, hd), new Vector3(doorHalf * 2f, topY - 3.64f, wallT), stone, church, true);
            w.Prim("ChurchFrontPlinthL", new Vector3(-hw + frontSide * 0.5f, 0.5f, hd + 0.08f), new Vector3(frontSide, 1.0f, 0.35f), stoneDark, church, false);
            w.Prim("ChurchFrontPlinthR", new Vector3(hw - frontSide * 0.5f, 0.5f, hd + 0.08f), new Vector3(frontSide, 1.0f, 0.35f), stoneDark, church, false);

            // Розетка над входом.
            var rose = w.Shape(PrimitiveType.Cylinder, "RoseWindow", new Vector3(0f, 5.55f, hd + 0.27f), new Vector3(2.0f, 0.07f, 2.0f), glassBlue, church, false);
            rose.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            var roseRing = w.Shape(PrimitiveType.Cylinder, "RoseRing", new Vector3(0f, 5.55f, hd + 0.2f), new Vector3(2.38f, 0.12f, 2.38f), stoneDark, church, false);
            roseRing.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            w.Prim("RoseV", new Vector3(0f, 5.55f, hd + 0.35f), new Vector3(0.12f, 2.0f, 0.08f), stoneDark, church, false);
            w.Prim("RoseH", new Vector3(0f, 5.55f, hd + 0.35f), new Vector3(2.0f, 0.12f, 0.08f), stoneDark, church, false);
            for (int i = 0; i < 4; i++)
            {
                float a = (i * 90f + 45f) * Mathf.Deg2Rad;
                var petal = w.Shape(PrimitiveType.Cylinder, "RosePetal",
                    new Vector3(Mathf.Cos(a) * 0.56f, 5.55f + Mathf.Sin(a) * 0.56f, hd + 0.33f),
                    new Vector3(0.44f, 0.04f, 0.44f), i % 2 == 0 ? glassGold : glassViolet, church, false);
                petal.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            }

            // Двустворчатые двери на петлях.
            AddDoubleDoor(w, church, new Vector3(0f, baseY, hd), doorHalf, 3.5f, woodDark, M.Brass, M.Door);
            w.Prim("DoorSurroundL", new Vector3(-doorHalf - 0.16f, baseY + 1.85f, hd + 0.2f), new Vector3(0.32f, 3.75f, 0.4f), trim, church, false);
            w.Prim("DoorSurroundR", new Vector3(doorHalf + 0.16f, baseY + 1.85f, hd + 0.2f), new Vector3(0.32f, 3.75f, 0.4f), trim, church, false);
            w.Prim("DoorArch", new Vector3(0f, baseY + 3.68f, hd + 0.2f), new Vector3(doorHalf * 2f + 0.9f, 0.36f, 0.42f), trim, church, false);

            // Крыльцо, ступени и портик с колоннами.
            w.Prim("ChurchPorch", new Vector3(0f, 0.07f, hd + 0.95f), new Vector3(4.6f, 0.14f, 1.7f), M.Concrete, church, true);
            w.Prim("ChurchStep", new Vector3(0f, 0.035f, hd + 1.95f), new Vector3(5.0f, 0.07f, 0.6f), trim, church, true);
            for (int side = -1; side <= 1; side += 2)
            {
                float cx = side * 1.85f;
                w.Prim("PorchColumnPlinth", new Vector3(cx, 0.32f, hd + 1.55f), new Vector3(0.56f, 0.64f, 0.56f), trim, church, true);
                w.Prim("PorchColumn", new Vector3(cx, 2.35f, hd + 1.55f), new Vector3(0.38f, 3.6f, 0.38f), stone, church, true);
                w.Prim("PorchColumnCap", new Vector3(cx, 4.22f, hd + 1.55f), new Vector3(0.58f, 0.22f, 0.58f), trim, church, false);
            }
            w.Prim("PorticoBeam", new Vector3(0f, 4.42f, hd + 1.55f), new Vector3(4.8f, 0.3f, 0.5f), trim, church, false);
            WorldMeshes.Gable("PorticoPediment", church, new Vector3(0f, 4.58f, hd + 1.55f), 0.5f, 1.15f, 4.9f, trim, 90f);
            w.PrimEuler("PorticoRoofL", new Vector3(0f, 4.66f, hd + 2.08f), new Vector3(4.96f, 0.14f, 1.38f), new Vector3(37f, 0f, 0f), slate, church, false);
            w.PrimEuler("PorticoRoofBack", new Vector3(0f, 4.66f, hd + 1.02f), new Vector3(4.96f, 0.14f, 1.38f), new Vector3(-37f, 0f, 0f), slate, church, false);

            // Основная крыша: конёк вдоль Z.
            float span = hw + 0.55f;
            float slope = Mathf.Sqrt(span * span + roofRise * roofRise);
            float angle = Mathf.Atan2(roofRise, span) * Mathf.Rad2Deg;
            float roofLen = hd * 2f + 1.5f;
            for (int side = -1; side <= 1; side += 2)
            {
                w.PrimEuler("ChurchRoof", new Vector3(side * span * 0.5f, topY + roofRise * 0.5f, 0f),
                    new Vector3(slope + 0.16f, 0.24f, roofLen), new Vector3(0f, 0f, -side * angle), slate, church, false);
                // Гребни кровли.
                for (int i = -3; i <= 3; i++)
                {
                    float t = i / 7.5f;
                    float px = side * span * t;
                    float py = topY + roofRise * (1f - t) + 0.14f;
                    w.PrimEuler("RoofRib", new Vector3(px, py, 0f), new Vector3(0.1f, 0.07f, roofLen - 0.2f), new Vector3(0f, 0f, -side * angle), stoneDark, church, false);
                }
            }
            w.Prim("ChurchRidge", new Vector3(0f, topY + roofRise + 0.14f, 0f), new Vector3(0.34f, 0.22f, roofLen + 0.2f), stoneDark, church, false);
            WorldMeshes.Gable("ChurchGableFront", church, new Vector3(0f, topY, hd - 0.2f), 0.5f, roofRise - 0.08f, hw * 2f + 0.3f, stone, 90f);
            WorldMeshes.Gable("ChurchGableBack", church, new Vector3(0f, topY, -hd + 0.2f), 0.5f, roofRise - 0.08f, hw * 2f + 0.3f, stone, 90f);

            // Крест на фронтоне.
            Cross(w, church, new Vector3(0f, topY + roofRise + 0.75f, hd - 0.05f), 1.55f, 0.75f, 0.14f, slate, 0f);

            // ================================================================
            //  Колокольня слева от входа
            // ================================================================
            float tx = -8.7f, tz = 8.3f, tw = 4.5f, th = 12.6f;
            w.Prim("TowerBase", new Vector3(tx, 0.25f, tz), new Vector3(tw + 0.9f, 0.5f, tw + 0.9f), stoneDark, church, true);
            w.Prim("TowerBody", new Vector3(tx, baseY + th * 0.5f, tz), new Vector3(tw, th, tw), stone, church, true);
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    w.Prim("TowerQuoin", new Vector3(tx + sx * (tw * 0.5f - 0.05f), baseY + th * 0.5f, tz + sz * (tw * 0.5f - 0.05f)),
                        new Vector3(0.46f, th + 0.1f, 0.46f), trim, church, false);
            for (int b = 0; b < 3; b++)
            {
                float by = 3.1f + b * 3.1f;
                w.Prim("TowerBand", new Vector3(tx, by, tz), new Vector3(tw + 0.24f, 0.16f, tw + 0.24f), trim, church, false);
            }
            w.Prim("TowerCornice", new Vector3(tx, baseY + th + 0.16f, tz), new Vector3(tw + 0.85f, 0.36f, tw + 0.85f), trim, church, false);
            w.Prim("TowerCornice2", new Vector3(tx, baseY + th - 0.2f, tz), new Vector3(tw + 0.5f, 0.22f, tw + 0.5f), stoneDark, church, false);

            // Звонница: проёмы с жалюзи на все четыре стороны.
            float belfryY = baseY + th - 1.65f;
            for (int side = 0; side < 4; side++)
            {
                float yaw = side * 90f;
                var bay = new GameObject("BelfryBay").transform;
                bay.SetParent(church, false);
                bay.localPosition = new Vector3(tx, belfryY, tz);
                bay.localRotation = Quaternion.Euler(0f, yaw, 0f);
                w.Prim("BelfryOpening", new Vector3(0f, 0f, tw * 0.5f + 0.06f), new Vector3(1.55f, 2.25f, 0.12f), M.Colored(new Color(0.09f, 0.1f, 0.12f)), bay, false);
                w.Prim("BelfryJambL", new Vector3(-0.84f, 0f, tw * 0.5f + 0.14f), new Vector3(0.2f, 2.5f, 0.26f), trim, bay, false);
                w.Prim("BelfryJambR", new Vector3(0.84f, 0f, tw * 0.5f + 0.14f), new Vector3(0.2f, 2.5f, 0.26f), trim, bay, false);
                w.Prim("BelfryTop", new Vector3(0f, 1.25f, tw * 0.5f + 0.14f), new Vector3(1.9f, 0.22f, 0.28f), trim, bay, false);
                w.Prim("BelfrySill", new Vector3(0f, -1.25f, tw * 0.5f + 0.16f), new Vector3(1.95f, 0.22f, 0.34f), trim, bay, false);
                for (int s = 0; s < 4; s++)
                    w.PrimEuler("Louver", new Vector3(0f, -0.75f + s * 0.48f, tw * 0.5f + 0.2f), new Vector3(1.42f, 0.08f, 0.26f),
                        new Vector3(24f, 0f, 0f), woodDark, bay, false);
            }
            // Колокол внутри звонницы (виден в проёмах).
            w.Shape(PrimitiveType.Sphere, "Bell", new Vector3(tx, belfryY - 0.25f, tz), new Vector3(0.82f, 1.0f, 0.82f), M.Brass, church, false);
            w.Prim("BellYoke", new Vector3(tx, belfryY + 0.32f, tz), new Vector3(1.9f, 0.18f, 0.22f), woodDark, church, false);

            // Шпиль.
            WorldMeshes.Cone("TowerSpire", new Vector3(tx, baseY + th + 0.35f, tz), 3.55f, 7.0f, slate, church);
            w.Shape(PrimitiveType.Sphere, "SpireFinial", new Vector3(tx, baseY + th + 7.42f, tz), Vector3.one * 0.32f, M.Brass, church, false);
            Cross(w, church, new Vector3(tx, baseY + th + 8.55f, tz), 1.25f, 0.62f, 0.12f, M.Brass, 0f);

            // Узкая дверца и табличка на колокольне.
            w.Prim("TowerDoor", new Vector3(tx, 1.25f, tz + tw * 0.5f + 0.055f), new Vector3(0.95f, 2.05f, 0.1f), woodDark, church, false);
            w.Prim("TowerDoorFrameT", new Vector3(tx, 2.36f, tz + tw * 0.5f + 0.07f), new Vector3(1.2f, 0.16f, 0.16f), trim, church, false);
            w.Prim("TowerPlaque", new Vector3(tx, 2.95f, tz + tw * 0.5f + 0.07f), new Vector3(1.05f, 0.42f, 0.08f), M.Colored(new Color(0.3f, 0.28f, 0.25f)), church, false);
            w.Prim("TowerPlaqueLine", new Vector3(tx, 2.95f, tz + tw * 0.5f + 0.12f), new Vector3(0.78f, 0.08f, 0.03f), M.Brass, church, false);

            // ================================================================
            //  Внутри: скамьи, алтарь, свечи, свет
            // ================================================================
            for (int row = 0; row < 6; row++)
            {
                float pz = -4.9f + row * 1.82f;
                for (int side = -1; side <= 1; side += 2)
                    Pew(w, church, new Vector3(side * 2.95f, 0.16f, pz), 3.3f, woodDark, woodRed);
            }

            // Алтарное возвышение.
            w.Prim("AltarDais", new Vector3(0f, 0.22f, -8.2f), new Vector3(6.2f, 0.24f, 2.8f), M.Colored(new Color(0.56f, 0.52f, 0.46f)), church, true);
            w.Prim("AltarStep", new Vector3(0f, 0.11f, -6.4f), new Vector3(3.2f, 0.12f, 0.8f), trim, church, true);
            w.Prim("AltarTable", new Vector3(0f, 0.86f, -8.5f), new Vector3(2.9f, 1.04f, 0.95f), woodDark, church, true);
            w.Prim("AltarCloth", new Vector3(0f, 1.4f, -8.5f), new Vector3(1.5f, 0.06f, 1.06f), cloth, church, false);
            w.Prim("AltarClothHang", new Vector3(0f, 1.02f, -8.0f), new Vector3(1.5f, 0.76f, 0.04f), cloth, church, false);
            w.Prim("AltarClothGold", new Vector3(0f, 1.02f, -7.97f), new Vector3(0.26f, 0.76f, 0.03f), M.Colored(new Color(0.75f, 0.58f, 0.24f)), church, false);
            w.Prim("AltarBook", new Vector3(0.38f, 1.48f, -8.48f), new Vector3(0.55f, 0.1f, 0.4f), M.Colored(new Color(0.28f, 0.16f, 0.12f)), church, false);

            // Распятие на восточной стене.
            Cross(w, church, new Vector3(0f, 4.7f, -hd + 0.35f), 2.6f, 1.35f, 0.2f, woodDark, 0f);
            w.Shape(PrimitiveType.Sphere, "CandleFlame", new Vector3(0f, 4.7f, -hd + 0.5f), Vector3.one * 0.01f, flame, church, false).SetActive(false);

            for (int side = -1; side <= 1; side += 2)
            {
                float cx = side * 1.15f;
                w.Shape(PrimitiveType.Cylinder, "Candlestick", new Vector3(cx, 0.55f, -8.45f), new Vector3(0.16f, 0.2f, 0.16f), M.Brass, church, false);
                w.Shape(PrimitiveType.Cylinder, "Candle", new Vector3(cx, 0.92f, -8.45f), new Vector3(0.085f, 0.24f, 0.085f), candle, church, false);
                w.Shape(PrimitiveType.Sphere, "CandleFlame", new Vector3(cx, 1.21f, -8.45f), new Vector3(0.09f, 0.19f, 0.09f), flame, church, false);
            }
            w.Prim("CandleStandPost", new Vector3(-4.9f, 0.8f, -7.2f), new Vector3(0.14f, 1.5f, 0.14f), M.Brass, church, true);
            w.Prim("CandleStandBase", new Vector3(-4.9f, 0.13f, -7.2f), new Vector3(0.6f, 0.08f, 0.6f), M.Brass, church, false);
            w.Prim("CandleStandTop", new Vector3(-4.9f, 1.58f, -7.2f), new Vector3(0.62f, 0.08f, 0.62f), M.Brass, church, false);
            for (int i = 0; i < 4; i++)
            {
                float ox = -0.21f + (i % 2) * 0.42f;
                float oz = -0.21f + (i / 2) * 0.42f;
                w.Shape(PrimitiveType.Cylinder, "Candle", new Vector3(-4.9f + ox, 1.75f, -7.2f + oz), new Vector3(0.06f, 0.14f, 0.06f), candle, church, false);
                w.Shape(PrimitiveType.Sphere, "CandleFlame", new Vector3(-4.9f + ox, 1.93f, -7.2f + oz), new Vector3(0.07f, 0.15f, 0.07f), flame, church, false);
            }

            // Тёплый свет в нефе.
            AddLight(church, new Vector3(0f, 4.2f, -3.5f), new Color(1f, 0.76f, 0.5f), 1.55f, 11f);
            AddLight(church, new Vector3(0f, 4.2f, 3.6f), new Color(1f, 0.76f, 0.5f), 1.4f, 10f);
            AddLight(church, new Vector3(0f, 2.6f, -9.0f), new Color(1f, 0.62f, 0.34f), 1.5f, 7f);
            AddLight(church, new Vector3(-1.3f, 2.9f, 12.6f), new Color(1f, 0.76f, 0.48f), 1.15f, 8f);

            // ================================================================
            //  Погост, дорожка и скудный лут
            // ================================================================
            Vector3[] graves =
            {
                new Vector3(-10.6f, 0f, 2.4f), new Vector3(-11.1f, 0f, 4.1f), new Vector3(-10.3f, 0f, 0.8f),
                new Vector3(-9.2f, 0f, -2.6f), new Vector3(9.6f, 0f, 5.2f), new Vector3(10.4f, 0f, 3.3f),
                new Vector3(9.5f, 0f, -1.8f), new Vector3(10.5f, 0f, -5.4f), new Vector3(-9.8f, 0f, -7.0f),
                new Vector3(-3.6f, 0f, 12.5f), new Vector3(3.7f, 0f, 12.9f)
            };
            for (int i = 0; i < graves.Length; i++)
                Gravestone(w, church, graves[i], Random.Range(-14f, 14f), i);

            Vector3 pathFrom = new Vector3(0f, 0f, 11.9f);
            Vector3 pathTo = new Vector3(0f, 0f, 32.5f);
            w.MakePath(pathFrom, pathTo, 3.5f, M.Colored(new Color(0.56f, 0.53f, 0.47f)), 1.4f, 12);

            // Фонари у дорожки.
            PathLantern(w, church, new Vector3(2.4f, 0f, 14.2f));
            PathLantern(w, church, new Vector3(-2.4f, 0f, 25.8f));

            // Лут: немного патронов, лом и редкое оружие.
            Vector3[] loot =
            {
                new Vector3(0f, 1.45f, -8.7f),
                new Vector3(-4.9f, 1.64f, -7.2f),
                new Vector3(2.6f, 0.67f, 1.4f),
                new Vector3(-3.2f, 0.67f, -1.86f),
                new Vector3(4.7f, 0.26f, 7.8f),
                new Vector3(-11.3f, 0.22f, 5.6f),
                new Vector3(8.8f, 0.22f, -4.6f)
            };
            if (Random.value < 0.28f)
                WeaponPickup.Create(church.TransformPoint(loot[0]), WeaponDatabase.RandomWeapon());
            int idx = Random.Range(1, loot.Length);
            if (Random.value < 0.5f)
            {
                WeaponDef def = WeaponDatabase.RandomWeapon();
                WeaponPickup.Create(church.TransformPoint(loot[idx]), def, true, Mathf.Max(6, def.ammoPerPickup / 3));
            }
            if (Random.value < 0.32f)
            {
                WeaponDef def = WeaponDatabase.RandomWeapon();
                WeaponPickup.Create(church.TransformPoint(loot[(idx + 2) % loot.Length]), def, true, Mathf.Max(6, def.ammoPerPickup / 3));
            }
            for (int i = 0; i < 2; i++)
            {
                if (Random.value < 0.65f)
                    ScrapPickup.Create(church.TransformPoint(loot[(idx + 3 + i) % loot.Length]), Random.Range(9, 16));
            }

            Debug.Log("[Lazarus] Построена церковь с колокольней и погостом.");
        }

        // =====================================================================
        //  Водонапорная башня
        // =====================================================================
        public static void WaterTower(WorldGenerator w, Vector3 center)
        {
            MaterialLibrary M = w.M;
            Material steel = M.Colored(new Color(0.22f, 0.24f, 0.26f));
            Material steelLight = M.Colored(new Color(0.42f, 0.45f, 0.47f));
            Material pipeMat = M.Colored(new Color(0.46f, 0.42f, 0.34f));
            Material tankBody = M.Colored(new Color(0.62f, 0.68f, 0.7f));
            Material tankBand = M.Colored(new Color(0.33f, 0.4f, 0.45f));
            Material roofMat = M.Colored(new Color(0.32f, 0.25f, 0.23f));
            Material blue = M.Colored(new Color(0.16f, 0.38f, 0.6f));
            Material concrete = M.Concrete;
            Material lampMat = M.Mat("lamp", new Color(1f, 0.86f, 0.5f), true);

            var tower = new GameObject("Landmark · Водонапорная башня").transform;
            tower.SetParent(w.Root, false);
            tower.position = center;
            w.Reserve(center.x, center.z, 11f, 11.5f);

            // Бетонная площадка и фундаменты ног.
            w.Shape(PrimitiveType.Cylinder, "TowerPad", new Vector3(0f, 0.06f, 0f), new Vector3(19f, 0.06f, 19f), concrete, tower, false);
            w.Prim("PumpHouse", new Vector3(6.5f, 1.5f, 4.3f), new Vector3(3.6f, 2.7f, 3.0f), M.Brick, tower, true);
            w.Prim("PumpHouseRoof", new Vector3(6.5f, 2.94f, 4.3f), new Vector3(4.1f, 0.22f, 3.5f), M.FactoryDark, tower, false);
            w.Prim("PumpHouseDoor", new Vector3(6.0f, 1.22f, 5.83f), new Vector3(1.0f, 2.0f, 0.08f), M.DarkMetal, tower, false);
            w.Prim("PumpHouseDoorFrame", new Vector3(6.0f, 2.28f, 5.86f), new Vector3(1.2f, 0.12f, 0.12f), M.Concrete, tower, false);
            w.Prim("PumpHouseWindow", new Vector3(7.45f, 1.75f, 5.82f), new Vector3(0.7f, 0.65f, 0.08f), M.Mat("factoryglass", new Color(0.32f, 0.45f, 0.5f), true), tower, false);
            w.Prim("PumpHouseVent", new Vector3(6.5f, 3.2f, 4.3f), new Vector3(0.42f, 0.4f, 0.42f), M.DarkMetal, tower, false);
            AddLight(tower, new Vector3(6.0f, 2.5f, 6.1f), new Color(1f, 0.8f, 0.5f), 1.3f, 9f);
            PipeBeam(w, tower, new Vector3(5.8f, 1.8f, 5.0f), new Vector3(0.6f, 1.8f, 0.6f), 0.3f, pipeMat, false);
            PipeBeam(w, tower, new Vector3(0.6f, 1.8f, 0.6f), new Vector3(0.6f, 3.4f, 0.6f), 0.3f, pipeMat, false);
            w.Prim("PumpValve", new Vector3(3.0f, 1.8f, 2.8f), new Vector3(0.34f, 0.34f, 0.5f), blue, tower, false);

            // Шесть наклонных опор.
            const int legs = 6;
            float topR = 4.55f, bottomR = 5.9f, legTop = 13.7f;
            Vector3[] topPts = new Vector3[legs];
            Vector3[] basePts = new Vector3[legs];
            for (int i = 0; i < legs; i++)
            {
                float a = (i * 360f / legs + 30f) * Mathf.Deg2Rad;
                Vector3 top = new Vector3(Mathf.Cos(a) * topR, legTop, Mathf.Sin(a) * topR);
                Vector3 foot = new Vector3(Mathf.Cos(a) * bottomR, 0.3f, Mathf.Sin(a) * bottomR);
                topPts[i] = top;
                basePts[i] = foot;

                w.Prim("TowerFooting", new Vector3(foot.x, 0.27f, foot.z), new Vector3(1.25f, 0.54f, 1.25f), concrete, tower, true);
                PipeBeam(w, tower, foot + Vector3.up * 0.15f, top, 0.44f, steel, true);
                w.Prim("LegCollarTop", top + new Vector3(0f, -0.5f, 0f), new Vector3(0.64f, 0.22f, 0.64f), steelLight, tower, false);
                w.Prim("LegCollarMid", Vector3.Lerp(foot, top, 0.35f), new Vector3(0.6f, 0.18f, 0.6f), steelLight, tower, false);
            }

            // Кольцевые связи и крестовые раскосы между соседними опорами.
            for (int ring = 0; ring < 3; ring++)
            {
                float t = ring == 0 ? 0.3f : ring == 1 ? 0.62f : 0.93f;
                float thick = ring == 2 ? 0.28f : 0.2f;
                for (int i = 0; i < legs; i++)
                {
                    Vector3 a = Vector3.Lerp(basePts[i], topPts[i], t);
                    Vector3 b = Vector3.Lerp(basePts[(i + 1) % legs], topPts[(i + 1) % legs], t);
                    PipeBeam(w, tower, a, b, thick, steel, ring == 1 || ring == 2);
                }
            }
            for (int band = 0; band < 2; band++)
            {
                float t0 = band == 0 ? 0.3f : 0.62f;
                float t1 = band == 0 ? 0.62f : 0.93f;
                for (int i = 0; i < legs; i++)
                {
                    int j = (i + 1) % legs;
                    Vector3 a = Vector3.Lerp(basePts[i], topPts[i], t0);
                    Vector3 b = Vector3.Lerp(basePts[j], topPts[j], t1);
                    PipeBeam(w, tower, a, b, 0.12f, steelLight, false);
                    Vector3 c = Vector3.Lerp(basePts[j], topPts[j], t0);
                    Vector3 d = Vector3.Lerp(basePts[i], topPts[i], t1);
                    PipeBeam(w, tower, c, d, 0.12f, steelLight, false);
                }
            }

            // Центральный стояк.
            w.Shape(PrimitiveType.Cylinder, "RiserPipe", new Vector3(0f, 7.2f, 0f), new Vector3(1.0f, 7.2f, 1.0f), pipeMat, tower, true);
            for (int i = 0; i < 4; i++)
                w.Shape(PrimitiveType.Cylinder, "RiserFlange", new Vector3(0f, 2.2f + i * 3.2f, 0f), new Vector3(1.24f, 0.12f, 1.24f), steel, tower, false);

            // Площадка и ограждение вокруг бака.
            w.Shape(PrimitiveType.Cylinder, "TowerPlatform", new Vector3(0f, legTop + 0.1f, 0f), new Vector3(11.9f, 0.2f, 11.9f), steel, tower, false);
            w.Shape(PrimitiveType.Cylinder, "TowerPlatformTrim", new Vector3(0f, legTop + 0.03f, 0f), new Vector3(12.25f, 0.12f, 12.25f), steelLight, tower, false);
            const int posts = 16;
            for (int i = 0; i < posts; i++)
            {
                float a0 = i * 360f / posts * Mathf.Deg2Rad;
                float a1 = (i + 1) * 360f / posts * Mathf.Deg2Rad;
                float rr = 5.72f;
                Vector3 p0 = new Vector3(Mathf.Cos(a0) * rr, legTop + 0.68f, Mathf.Sin(a0) * rr);
                Vector3 p1 = new Vector3(Mathf.Cos(a1) * rr, legTop + 0.68f, Mathf.Sin(a1) * rr);
                w.Prim("RailPost", p0 - new Vector3(0f, 0.16f, 0f), new Vector3(0.09f, 1.1f, 0.09f), steel, tower, false);
                PipeBeam(w, tower, p0 + Vector3.up * 0.42f, p1 + Vector3.up * 0.42f, 0.075f, steel, false);
                PipeBeam(w, tower, p0 - Vector3.up * 0.12f, p1 - Vector3.up * 0.12f, 0.06f, steel, false);
            }

            // Бак: цилиндр с рёбрами, клёпками и куполом.
            float tankBottom = legTop + 0.32f, tankH = 6.6f;
            float tankC = tankBottom + tankH * 0.5f;
            w.Shape(PrimitiveType.Cylinder, "TankShell", new Vector3(0f, tankC, 0f), new Vector3(10.6f, tankH * 0.5f, 10.6f), tankBody, tower, true);
            float[] bands = { tankBottom + 0.12f, tankBottom + tankH * 0.35f, tankBottom + tankH * 0.68f, tankBottom + tankH - 0.12f };
            foreach (float by in bands)
                w.Shape(PrimitiveType.Cylinder, "TankBand", new Vector3(0f, by, 0f), new Vector3(10.82f, 0.13f, 10.82f), tankBand, tower, false);
            for (int i = 0; i < 12; i++)
            {
                float a = i * 30f * Mathf.Deg2Rad;
                Vector3 p = new Vector3(Mathf.Cos(a) * 5.33f, tankC, Mathf.Sin(a) * 5.33f);
                w.PrimEuler("TankSeam", p, new Vector3(0.08f, tankH - 0.3f, 0.12f), new Vector3(0f, -i * 30f, 0f), tankBand, tower, false);
            }

            // Нарисованная эмблема «вода» на южной стороне бака.
            w.Prim("TankStripe", new Vector3(0f, tankBottom + tankH * 0.5f, 0f), new Vector3(10.7f, 0.001f, 0.001f), tankBand, tower, false).SetActive(false);
            var signDisc = w.Shape(PrimitiveType.Cylinder, "TankSignRing", new Vector3(0f, tankC + 0.15f, 5.34f), new Vector3(3.4f, 0.06f, 3.4f), M.Colored(new Color(0.84f, 0.84f, 0.78f)), tower, false);
            signDisc.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            var signInner = w.Shape(PrimitiveType.Cylinder, "TankSignInner", new Vector3(0f, tankC + 0.15f, 5.4f), new Vector3(2.75f, 0.05f, 2.75f), blue, tower, false);
            signInner.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            var drop = w.Shape(PrimitiveType.Sphere, "TankDrop", new Vector3(0f, tankC + 0.1f, 5.46f), new Vector3(1.1f, 1.4f, 0.08f), M.Colored(new Color(0.84f, 0.9f, 0.94f)), tower, false);
            WorldMeshes.Cone("TankDropTip", new Vector3(0f, tankC + 0.92f, 5.44f), 0.55f, 0.9f, M.Colored(new Color(0.84f, 0.9f, 0.94f)), tower);

            // Коническая крыша с рёбрами и флюгером.
            float roofBase = tankBottom + tankH;
            WorldMeshes.Cone("TankRoof", new Vector3(0f, roofBase, 0f), 6.15f, 3.25f, roofMat, tower);
            for (int i = 0; i < 12; i++)
            {
                float a = i * 30f * Mathf.Deg2Rad;
                Vector3 edge = new Vector3(Mathf.Cos(a) * 6.08f, roofBase + 0.05f, Mathf.Sin(a) * 6.08f);
                PipeBeam(w, tower, edge, new Vector3(0f, roofBase + 3.22f, 0f), 0.09f, tankBand, false);
            }
            w.Shape(PrimitiveType.Sphere, "RoofFinialBall", new Vector3(0f, roofBase + 3.38f, 0f), Vector3.one * 0.44f, M.Brass, tower, false);
            w.Shape(PrimitiveType.Cylinder, "LightningRod", new Vector3(0f, roofBase + 4.3f, 0f), new Vector3(0.07f, 0.85f, 0.07f), M.DarkMetal, tower, false);

            // Лестница с площадки до верха бака.
            float ladderX = -5.62f;
            for (int side = -1; side <= 1; side += 2)
                w.Prim("LadderRail", new Vector3(ladderX, (legTop + roofBase) * 0.5f, side * 0.3f), new Vector3(0.07f, roofBase - legTop + 1.0f, 0.07f), M.DarkMetal, tower, false);
            int rungs = Mathf.RoundToInt((roofBase - legTop) / 0.45f);
            for (int i = 0; i < rungs; i++)
                w.Prim("LadderRung", new Vector3(ladderX, legTop + 0.5f + i * 0.45f, 0f), new Vector3(0.055f, 0.055f, 0.62f), M.DarkMetal, tower, false);

            // Лестница с земли до площадки (вдоль юго-западной опоры).
            Vector3 lb = basePts[3], lt = topPts[3];
            Vector3 ladDir = (lt - lb);
            float ladLen = ladDir.magnitude;
            Vector3 ladSide = new Vector3(0.32f, 0f, 0f);
            PipeBeam(w, tower, lb + ladSide, lt + ladSide, 0.075f, M.DarkMetal, false);
            PipeBeam(w, tower, lb - ladSide, lt - ladSide, 0.075f, M.DarkMetal, false);
            int lowRungs = Mathf.RoundToInt(ladLen / 0.42f);
            for (int i = 1; i < lowRungs; i++)
            {
                Vector3 p = Vector3.Lerp(lb, lt, i / (float)lowRungs);
                PipeBeam(w, tower, p - ladSide, p + ladSide, 0.055f, M.DarkMetal, false);
            }

            // Припасы у насосной и под башней.
            HouseFurniture.Crate(w, tower, 8.9f, 5.6f, 12f, 0.86f);
            HouseFurniture.Crate(w, tower, 9.75f, 5.9f, -8f, 0.66f);
            HouseFurniture.Barrel(w, tower, 4.0f, 6.0f, true);
            HouseFurniture.Barrel(w, tower, 3.3f, 6.3f, true);
            HouseFurniture.Crate(w, tower, -5.5f, 5.2f, 24f, 0.84f);
            w.Prim("Bollard1", new Vector3(-5.2f, 0.5f, 9.4f), new Vector3(0.42f, 1.0f, 0.42f), steel, tower, true);
            w.Prim("Bollard2", new Vector3(5.2f, 0.5f, 9.4f), new Vector3(0.42f, 1.0f, 0.42f), steel, tower, true);

            // Дорожка к южной дороге.
            Vector3 from = new Vector3(0f, 0f, 8.8f);
            Vector3 to = new Vector3(0f, 0f, 32.5f);
            w.MakePath(from, to, 3.2f, M.Colored(new Color(0.52f, 0.52f, 0.48f)), -1.8f, 12);
            PathLantern(w, tower, new Vector3(2.3f, 0f, 14.0f));
            PathLantern(w, tower, new Vector3(-2.3f, 0f, 26.0f));

            // Лут.
            Vector3[] loot =
            {
                new Vector3(4.1f, 0.94f, 6.0f),
                new Vector3(-5.5f, 0.98f, 5.2f),
                new Vector3(-1.2f, 0.2f, 3.2f),
                new Vector3(2.4f, 0.2f, 9.4f),
                new Vector3(8.8f, 1.04f, 5.6f),
                new Vector3(-8.8f, 0.2f, -1.2f)
            };
            int idx = Random.Range(0, loot.Length);
            if (Random.value < 0.2f)
                WeaponPickup.Create(tower.TransformPoint(loot[idx]), WeaponDatabase.RandomWeapon());
            if (Random.value < 0.5f)
            {
                WeaponDef def = WeaponDatabase.RandomWeapon();
                WeaponPickup.Create(tower.TransformPoint(loot[(idx + 1) % loot.Length]), def, true, Mathf.Max(6, def.ammoPerPickup / 3));
            }
            for (int i = 0; i < 2; i++)
            {
                if (Random.value < 0.7f)
                    ScrapPickup.Create(tower.TransformPoint(loot[(idx + 2 + i) % loot.Length]), Random.Range(9, 18));
            }

            Debug.Log("[Lazarus] Построена водонапорная башня.");
        }

        // =====================================================================
        //  Общие детали
        // =====================================================================

        private static GameObject PipeBeam(WorldGenerator w, Transform parent, Vector3 a, Vector3 b, float thickness,
            Material mat, bool collider)
        {
            Vector3 d = b - a;
            float len = d.magnitude;
            if (len < 0.02f) return null;
            var go = w.Shape(PrimitiveType.Cylinder, "Beam", (a + b) * 0.5f, new Vector3(thickness, len * 0.5f, thickness),
                mat, parent, collider);
            go.transform.localRotation = Quaternion.FromToRotation(Vector3.up, d / len);
            return go;
        }

        private static void AddLight(Transform parent, Vector3 localPos, Color color, float intensity, float range)
        {
            var go = new GameObject("LandmarkLight");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
        }

        private static void Cross(WorldGenerator w, Transform parent, Vector3 localPos, float height, float width, float thick,
            Material mat, float yaw)
        {
            var c = new GameObject("Cross").transform;
            c.SetParent(parent, false);
            c.localPosition = localPos;
            c.localRotation = Quaternion.Euler(0f, yaw, 0f);
            w.Prim("CrossV", new Vector3(0f, 0f, 0f), new Vector3(thick, height, thick), mat, c, false);
            w.Prim("CrossH", new Vector3(0f, height * 0.16f, 0f), new Vector3(width, thick, thick), mat, c, false);
        }

        private static void ChurchWindow(WorldGenerator w, Transform parent, Vector3 pos, bool alongZSide,
            float width, float height, Material glass, Material frame, Material sillMat)
        {
            // alongZSide = true: окно на боковой стене (нормаль X), иначе на торце (нормаль Z).
            float y = pos.y;
            w.Prim("StainedGlass", pos, alongZSide ? new Vector3(0.08f, height, width) : new Vector3(width, height, 0.08f), glass, parent, false);
            Vector3 top = pos + Vector3.up * (height * 0.5f + 0.06f);
            Vector3 bottom = pos - Vector3.up * (height * 0.5f + 0.08f);
            if (alongZSide)
            {
                w.Prim("WinFrameTop", top, new Vector3(0.26f, 0.2f, width + 0.4f), frame, parent, false);
                w.Prim("WinFrameBottom", bottom, new Vector3(0.32f, 0.22f, width + 0.56f), frame, parent, false);
                w.Prim("WinFrameL", pos + new Vector3(0f, 0f, -width * 0.5f - 0.1f), new Vector3(0.26f, height, 0.2f), frame, parent, false);
                w.Prim("WinFrameR", pos + new Vector3(0f, 0f, width * 0.5f + 0.1f), new Vector3(0.26f, height, 0.2f), frame, parent, false);
                w.Prim("WinMullionV", pos, new Vector3(0.18f, height, 0.09f), frame, parent, false);
                w.Prim("WinMullionH1", pos + Vector3.up * (height * 0.18f), new Vector3(0.18f, 0.09f, width), frame, parent, false);
                w.Prim("WinMullionH2", pos - Vector3.up * (height * 0.2f), new Vector3(0.18f, 0.09f, width), frame, parent, false);
                w.Prim("WinSillStone", bottom - Vector3.up * 0.14f, new Vector3(0.46f, 0.14f, width + 0.7f), sillMat, parent, false);
            }
            else
            {
                w.Prim("WinFrameTop", top, new Vector3(width + 0.4f, 0.2f, 0.26f), frame, parent, false);
                w.Prim("WinFrameBottom", bottom, new Vector3(width + 0.56f, 0.22f, 0.32f), frame, parent, false);
                w.Prim("WinFrameL", pos + new Vector3(-width * 0.5f - 0.1f, 0f, 0f), new Vector3(0.2f, height, 0.26f), frame, parent, false);
                w.Prim("WinFrameR", pos + new Vector3(width * 0.5f + 0.1f, 0f, 0f), new Vector3(0.2f, height, 0.26f), frame, parent, false);
                w.Prim("WinMullionV", pos, new Vector3(0.09f, height, 0.18f), frame, parent, false);
                w.Prim("WinMullionH1", pos + Vector3.up * (height * 0.18f), new Vector3(width, 0.09f, 0.18f), frame, parent, false);
                w.Prim("WinMullionH2", pos - Vector3.up * (height * 0.2f), new Vector3(width, 0.09f, 0.18f), frame, parent, false);
                w.Prim("WinSillStone", bottom - Vector3.up * 0.14f, new Vector3(width + 0.7f, 0.14f, 0.46f), sillMat, parent, false);
            }
            // Небольшой остроконечный навершник.
            if (alongZSide)
                WorldMeshes.Gable("WinHood", parent, pos + new Vector3(0f, height * 0.5f + 0.15f, 0f), 0.36f, 0.55f, width + 0.5f, frame, 90f);
            else
                WorldMeshes.Gable("WinHood", parent, pos + new Vector3(0f, height * 0.5f + 0.15f, 0f), 0.36f, 0.55f, width + 0.5f, frame, 0f);
        }

        private static void AddDoubleDoor(WorldGenerator w, Transform parent, Vector3 localPos, float halfOpening,
            float height, Material darkWood, Material brass, Material panel)
        {
            MaterialLibrary M = w.M;
            var doorGo = new GameObject("ChurchDoor");
            doorGo.transform.SetParent(parent, false);
            doorGo.transform.localPosition = localPos;
            var door = doorGo.AddComponent<Door>();

            float gap = 0.025f;
            float leafW = halfOpening - gap;
            for (int side = -1; side <= 1; side += 2)
            {
                var hinge = new GameObject("Hinge").transform;
                hinge.SetParent(doorGo.transform, false);
                hinge.localPosition = new Vector3(side * (halfOpening - 0.04f), 0f, 0f);
                door.AddHinge(hinge, side < 0 ? 102f : -102f);

                float dir = -side; // левая створка открывается вправо, правая — влево (внутрь).
                Vector3 leafPos = new Vector3(dir * leafW * 0.5f, height * 0.5f, 0f);
                w.Prim("Leaf", leafPos, new Vector3(leafW, height, 0.1f), darkWood, hinge, true);

                for (int face = -1; face <= 1; face += 2)
                {
                    float off = face * 0.056f;
                    w.Prim("DoorPanelTop", new Vector3(dir * leafW * 0.5f, height * 0.7f, off), new Vector3(leafW * 0.68f, height * 0.28f, 0.025f), panel, hinge, false);
                    w.Prim("DoorPanelMid", new Vector3(dir * leafW * 0.5f, height * 0.43f, off), new Vector3(leafW * 0.68f, height * 0.2f, 0.025f), panel, hinge, false);
                    w.Prim("DoorPanelLow", new Vector3(dir * leafW * 0.5f, height * 0.18f, off), new Vector3(leafW * 0.68f, height * 0.24f, 0.025f), panel, hinge, false);
                    w.Shape(PrimitiveType.Sphere, "DoorKnob", new Vector3(dir * (leafW - 0.15f), height * 0.48f, off * 2.0f), Vector3.one * 0.11f, brass, hinge, false);
                }
                w.Prim("DoorHingeBandTop", new Vector3(dir * 0.22f, height - 0.35f, 0f), new Vector3(0.44f, 0.1f, 0.13f), brass, hinge, false);
                w.Prim("DoorHingeBandBottom", new Vector3(dir * 0.22f, 0.35f, 0f), new Vector3(0.44f, 0.1f, 0.13f), brass, hinge, false);
            }
            w.Prim("ChurchThreshold", new Vector3(0f, 0.015f, 0.05f), new Vector3(halfOpening * 2f + 0.2f, 0.035f, 0.5f), M.Concrete, parent, false);
        }

        private static void Pew(WorldGenerator w, Transform parent, Vector3 localPos, float width, Material wood, Material cushion)
        {
            var p = new GameObject("Pew").transform;
            p.SetParent(parent, false);
            p.localPosition = localPos;

            w.Prim("PewSeat", new Vector3(0f, 0.46f, 0f), new Vector3(width, 0.1f, 0.5f), wood, p, true);
            w.Prim("PewBack", new Vector3(0f, 0.82f, -0.25f), new Vector3(width, 0.72f, 0.1f), wood, p, true);
            w.Prim("PewBackTop", new Vector3(0f, 1.2f, -0.25f), new Vector3(width + 0.08f, 0.09f, 0.17f), wood, p, false);
            w.Prim("PewKneeler", new Vector3(0f, 0.16f, 0.42f), new Vector3(width - 0.1f, 0.07f, 0.2f), cushion, p, false);
            for (int side = -1; side <= 1; side += 2)
            {
                float ex = side * (width * 0.5f - 0.08f);
                w.Prim("PewEnd", new Vector3(ex, 0.62f, -0.02f), new Vector3(0.1f, 1.24f, 0.68f), wood, p, true);
                w.Prim("PewEndCap", new Vector3(ex, 1.27f, -0.02f), new Vector3(0.16f, 0.08f, 0.76f), wood, p, false);
            }
        }

        private static void Gravestone(WorldGenerator w, Transform parent, Vector3 localPos, float yaw, int variant)
        {
            MaterialLibrary M = w.M;
            var g = new GameObject("Gravestone").transform;
            g.SetParent(parent, false);
            g.localPosition = localPos;
            g.localRotation = Quaternion.Euler(0f, yaw, 0f);

            Material stone = w.M.Colored(new Color(0.5f + (variant % 3) * 0.04f, 0.5f + (variant % 2) * 0.03f, 0.48f));
            Material stoneDark = w.M.Colored(new Color(0.36f, 0.36f, 0.34f));
            float h = 0.82f + (variant % 4) * 0.14f;

            if (variant % 3 == 0)
            {
                // Крест.
                w.Prim("GraveCrossV", new Vector3(0f, 0.2f + h * 0.5f, 0f), new Vector3(0.17f, h, 0.16f), stone, g, true);
                w.Prim("GraveCrossH", new Vector3(0f, 0.2f + h * 0.7f, 0f), new Vector3(0.62f, 0.16f, 0.16f), stone, g, true);
                w.Prim("GraveBase", new Vector3(0f, 0.1f, 0f), new Vector3(0.8f, 0.2f, 0.42f), stoneDark, g, true);
            }
            else if (variant % 3 == 1)
            {
                // Плита с закруглением.
                w.Prim("GraveSlab", new Vector3(0f, 0.12f + h * 0.5f, 0f), new Vector3(0.66f, h, 0.17f), stone, g, true);
                var top = w.Shape(PrimitiveType.Cylinder, "GraveTop", new Vector3(0f, 0.12f + h, 0f), new Vector3(0.66f, 0.085f, 0.17f), stone, g, false);
                top.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                w.Prim("GraveFoot", new Vector3(0f, 0.1f, 0.62f), new Vector3(0.72f, 0.2f, 0.34f), stoneDark, g, true);
                w.Prim("GraveInset", new Vector3(0f, 0.12f + h * 0.55f, 0.09f), new Vector3(0.42f, h * 0.42f, 0.025f), stoneDark, g, false);
            }
            else
            {
                // Наклонённая старая плита.
                g.localRotation = Quaternion.Euler(8f, yaw, -5f);
                w.Prim("GraveOld", new Vector3(0f, 0.1f + h * 0.42f, 0f), new Vector3(0.72f, h * 0.84f, 0.2f), stone, g, true);
                w.Prim("GraveOldBase", new Vector3(0f, 0.08f, 0f), new Vector3(0.9f, 0.16f, 0.44f), stoneDark, g, true);
                w.Prim("GraveOldCrack", new Vector3(0.1f, 0.1f + h * 0.6f, 0.11f), new Vector3(0.05f, h * 0.45f, 0.02f), stoneDark, g, false).transform.localRotation = Quaternion.Euler(0f, 0f, 18f);
            }
            // Холмик земли.
            w.Shape(PrimitiveType.Sphere, "GraveMound", new Vector3(0f, 0.04f, 0.7f), new Vector3(0.95f, 0.24f, 1.55f), w.M.Colored(new Color(0.29f, 0.28f, 0.2f)), g, false);
        }

        private static void PathLantern(WorldGenerator w, Transform parent, Vector3 localPos)
        {
            MaterialLibrary M = w.M;
            var p = new GameObject("PathLantern").transform;
            p.SetParent(parent, false);
            p.localPosition = localPos;

            w.Prim("LanternPost", new Vector3(0f, 1.6f, 0f), new Vector3(0.14f, 3.2f, 0.14f), M.DarkMetal, p, true);
            w.Prim("LanternBase", new Vector3(0f, 0.16f, 0f), new Vector3(0.36f, 0.32f, 0.36f), M.Concrete, p, false);
            w.Prim("LanternArm", new Vector3(0f, 3.15f, 0f), new Vector3(0.7f, 0.08f, 0.08f), M.DarkMetal, p, false);
            w.Prim("LanternGlow", new Vector3(0f, 2.92f, 0f), new Vector3(0.3f, 0.4f, 0.3f), M.Lamp, p, false);
            w.Prim("LanternCap", new Vector3(0f, 3.17f, 0f), new Vector3(0.42f, 0.08f, 0.42f), M.DarkMetal, p, false);
            AddLight(p, new Vector3(0f, 2.8f, 0f), new Color(1f, 0.78f, 0.48f), 1.3f, 8f);
        }
    }
}
