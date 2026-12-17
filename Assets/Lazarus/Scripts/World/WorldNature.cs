using System.Collections.Generic;
using UnityEngine;

namespace Lazarus
{
    // Поля, леса, деревья, кусты и придорожная растительность.
    public partial class WorldGenerator
    {
        // =====================================================================
        //  Поля
        // =====================================================================

        private void BuildField(Vector3 center, int index)
        {
            string[] names = { "Пшеничное поле", "Кукурузное поле", "Тыквенное поле", "Вспаханное поле" };
            int type = index % 4;
            const float hx = 24.5f;
            const float hz = 18.2f;
            const float gateHalf = 2.4f;

            var field = new GameObject("Field · " + names[type]).transform;
            field.SetParent(root, false);
            field.position = new Vector3(center.x, Ground(center.x, center.z), center.z);

            Reserve(center.x, center.z, hx + 1.7f, hz + 1.8f);

            Material soil = type == 3 ? M.Colored(new Color(0.24f, 0.16f, 0.11f)) : M.Colored(new Color(0.3f, 0.21f, 0.14f));
            Prim("FieldSoil", new Vector3(0f, 0.03f, 0f), new Vector3(hx * 2f, 0.06f, hz * 2f), soil, field, false);

            float innerHalfX = hx - 2.2f;
            float innerHalfZ = hz - 2.4f;

            if (type == 0)
            {
                Material stalk = M.Colored(new Color(0.68f, 0.6f, 0.28f));
                Material heads = M.Colored(new Color(0.88f, 0.78f, 0.4f));
                for (float z = -innerHalfZ + 0.6f; z <= innerHalfZ - 0.3f; z += 2.55f)
                {
                    Prim("WheatRow", new Vector3(0f, 0.42f, z), new Vector3(innerHalfX * 2f, 0.72f, 0.72f), stalk, field, false);
                    Prim("WheatHeads", new Vector3(0f, 0.84f, z), new Vector3(innerHalfX * 2f - 0.4f, 0.2f, 0.86f), heads, field, false);
                }
            }
            else if (type == 1)
            {
                Material corn = M.Colored(new Color(0.28f, 0.48f, 0.18f));
                Material cornLight = M.Colored(new Color(0.4f, 0.58f, 0.22f));
                for (float z = -innerHalfZ + 0.8f; z <= innerHalfZ - 0.4f; z += 2.85f)
                {
                    Prim("CornRow", new Vector3(0f, 0.88f, z), new Vector3(innerHalfX * 2f, 1.65f, 0.5f), corn, field, false);
                    Prim("CornLeaves", new Vector3(0.6f, 0.72f, z + 0.36f), new Vector3(innerHalfX * 2f - 1.2f, 1.2f, 0.32f), cornLight, field, false);
                    Prim("CornTassels", new Vector3(0f, 1.78f, z), new Vector3(innerHalfX * 2f, 0.16f, 0.38f), M.Wheat, field, false);
                }
            }
            else if (type == 2)
            {
                Material vine = M.Colored(new Color(0.26f, 0.44f, 0.18f));
                for (float z = -innerHalfZ + 0.7f; z <= innerHalfZ - 0.3f; z += 2.35f)
                    Prim("PumpkinVines", new Vector3(0f, 0.13f, z), new Vector3(innerHalfX * 2f, 0.24f, 0.95f), vine, field, false);

                for (int i = 0; i < 54; i++)
                {
                    float px = Random.Range(-innerHalfX + 0.8f, innerHalfX - 0.8f);
                    float pz = Random.Range(-innerHalfZ + 0.6f, innerHalfZ - 0.6f);
                    float s = Random.Range(0.46f, 0.78f);
                    Shape(PrimitiveType.Sphere, "Pumpkin", new Vector3(px, 0.22f + s * 0.3f, pz),
                        new Vector3(s, s * 0.78f, s), i % 7 == 0 ? M.Wheat : M.Pumpkin, field, false);
                }
            }
            else
            {
                Material ridge = M.Colored(new Color(0.33f, 0.22f, 0.14f));
                Material furrow = M.Colored(new Color(0.21f, 0.14f, 0.1f));
                for (float z = -innerHalfZ + 0.5f; z <= innerHalfZ - 0.3f; z += 1.95f)
                {
                    Prim("Furrow", new Vector3(0f, 0.065f, z), new Vector3(innerHalfX * 2f, 0.06f, 0.7f), furrow, field, false);
                    Prim("Ridge", new Vector3(0f, 0.11f, z + 0.95f), new Vector3(innerHalfX * 2f - 0.6f, 0.15f, 0.82f), ridge, field, false);
                }
            }

            // Забор с воротами, обращёнными к южной дороге квартала.
            Material fenceMat = M.Wood;
            FenceSection(field, new Vector3(-hx, 0f, -hz), new Vector3(hx, 0f, -hz), fenceMat, 3.8f);
            FenceSection(field, new Vector3(-hx, 0f, -hz), new Vector3(-hx, 0f, hz), fenceMat, 3.8f);
            FenceSection(field, new Vector3(hx, 0f, -hz), new Vector3(hx, 0f, hz), fenceMat, 3.8f);
            FenceSection(field, new Vector3(-hx, 0f, hz), new Vector3(-gateHalf, 0f, hz), fenceMat, 3.8f);
            FenceSection(field, new Vector3(gateHalf, 0f, hz), new Vector3(hx, 0f, hz), fenceMat, 3.8f);
            Gate(field, gateHalf, hz, type, names[type]);

            // Тропинка от ворот к дороге.
            Vector3 pathFrom = new Vector3(center.x, 0f, center.z + hz + 0.7f);
            Vector3 pathTo = new Vector3(center.x, 0f, center.z + 40f - 7.4f);
            MakePath(pathFrom, pathTo, 3.6f, M.Dirt, Game.Rand(-2.2f, 2.2f), 8);

            // Стожки сена и пугало.
            Material hay = M.Colored(new Color(0.78f, 0.67f, 0.33f));
            Vector3[] bales =
            {
                new Vector3(-hx + 2.1f, 0.55f, -hz + 2.4f),
                new Vector3(-hx + 3.5f, 0.55f, -hz + 2.4f),
                new Vector3(-hx + 2.1f, 1.45f, -hz + 2.4f),
                new Vector3(hx - 2.2f, 0.55f, -hz + 2.5f)
            };
            for (int i = 0; i < bales.Length; i++)
            {
                Shape(PrimitiveType.Cylinder, "HayBale", bales[i],
                    new Vector3(1.25f, 0.55f, 1.25f), hay, field, true);
            }
            Shape(PrimitiveType.Cylinder, "HayBaleLying", new Vector3(hx - 2.2f, 0.55f, -hz + 4.3f),
                new Vector3(1.1f, 0.8f, 1.1f), hay, field, true).transform.localRotation = Quaternion.Euler(90f, 15f, 0f);

            Scarecrow(field, new Vector3(hx - 4.2f, 0f, hz - 4.2f), Random.Range(-20f, 20f));

            // Скудный лут на поле.
            Vector3[] spots =
            {
                new Vector3(hx - 4.2f, 0.25f, hz - 5.2f),
                new Vector3(-hx + 2.1f, 1.15f, -hz + 2.4f),
                new Vector3(hx - 2.2f, 1.15f, -hz + 2.5f),
                new Vector3(-hx + 4.0f, 0.12f, hz - 3.0f),
                new Vector3(3.5f, 0.12f, -hz + 4.0f),
                new Vector3(-5.0f, 0.12f, 2.0f)
            };
            int s1 = Random.Range(0, spots.Length);
            if (Random.value < 0.55f)
            {
                WeaponDef def = WeaponDatabase.RandomWeapon();
                WeaponPickup.Create(field.TransformPoint(spots[s1]), def, true, Mathf.Max(6, def.ammoPerPickup / 3));
            }
            else if (Random.value < 0.45f)
            {
                ScrapPickup.Create(field.TransformPoint(spots[s1]), Random.Range(9, 17));
            }
            int s2 = (s1 + Random.Range(1, spots.Length)) % spots.Length;
            if (Random.value < 0.34f) ScrapPickup.Create(field.TransformPoint(spots[s2]), Random.Range(8, 16));
            if (Random.value < 0.07f) WeaponPickup.Create(field.TransformPoint(spots[(s2 + 1) % spots.Length]), WeaponDatabase.RandomWeapon());

            // Немного дикой травы по краям поля, чтобы почва не выглядела голым куском.
            for (int i = 0; i < 18; i++)
            {
                float t = Random.value;
                Vector3 local = Random.value < 0.5f
                    ? new Vector3(Random.Range(-hx + 0.8f, hx - 0.8f), 0f, i % 2 == 0 ? hz - 0.9f : -hz + 0.9f)
                    : new Vector3(i % 2 == 0 ? hx - 0.9f : -hx + 0.9f, 0f, Random.Range(-hz + 0.8f, hz - 0.8f));
                Vector3 wp = field.TransformPoint(local);
                if (Random.value < 0.7f)
                    BuildBush(new Vector3(wp.x, Ground(wp.x, wp.z), wp.z), field);
                t = 0f;
            }
        }

        private void Gate(Transform parent, float gateHalf, float z, int type, string name)
        {
            Material wood = M.Wood;
            for (int side = -1; side <= 1; side += 2)
            {
                Prim("GatePost", new Vector3(side * gateHalf, 1.15f, z), new Vector3(0.26f, 2.3f, 0.26f), wood, parent, true);
                Prim("GatePostCap", new Vector3(side * gateHalf, 2.34f, z), new Vector3(0.36f, 0.1f, 0.36f), M.Concrete, parent, false);
            }
            Prim("GateArch", new Vector3(0f, 2.5f, z), new Vector3(gateHalf * 2f + 0.7f, 0.24f, 0.2f), wood, parent, false);
            Prim("GateSign", new Vector3(0f, 2.5f, z + 0.12f), new Vector3(2.6f, 0.42f, 0.05f), M.Colored(new Color(0.32f, 0.22f, 0.14f)), parent, false);
            Prim("GateSignStripe", new Vector3(0f, 2.5f, z + 0.16f), new Vector3(2.3f, 0.06f, 0.03f), M.Wheat, parent, false);
        }

        private void Scarecrow(Transform parent, Vector3 localPosition, float yaw)
        {
            var scare = new GameObject("Scarecrow").transform;
            scare.SetParent(parent, false);
            scare.localPosition = localPosition;
            scare.localRotation = Quaternion.Euler(0f, yaw, 0f);

            Prim("Post", new Vector3(0f, 1.35f, 0f), new Vector3(0.14f, 2.7f, 0.14f), M.Wood, scare, false);
            Prim("Cross", new Vector3(0f, 1.95f, 0f), new Vector3(2.15f, 0.13f, 0.13f), M.Wood, scare, false);
            Prim("Shirt", new Vector3(0f, 1.72f, 0f), new Vector3(0.95f, 0.95f, 0.34f), M.Colored(new Color(0.55f, 0.3f, 0.22f)), scare, false);
            Prim("SleeveL", new Vector3(-0.68f, 1.92f, 0f), new Vector3(0.62f, 0.3f, 0.26f), M.Colored(new Color(0.48f, 0.26f, 0.19f)), scare, false);
            Prim("SleeveR", new Vector3(0.68f, 1.92f, 0f), new Vector3(0.62f, 0.3f, 0.26f), M.Colored(new Color(0.48f, 0.26f, 0.19f)), scare, false);
            Shape(PrimitiveType.Sphere, "Head", new Vector3(0f, 2.55f, 0f), new Vector3(0.56f, 0.62f, 0.52f), M.Canvas, scare, false);
            for (int eye = -1; eye <= 1; eye += 2)
                Shape(PrimitiveType.Sphere, "Eye", new Vector3(eye * 0.11f, 2.6f, 0.25f), Vector3.one * 0.09f, M.DarkMetal, scare, false);
            Shape(PrimitiveType.Cylinder, "HatBrim", new Vector3(0f, 2.86f, 0f), new Vector3(0.95f, 0.035f, 0.95f), M.Colored(new Color(0.3f, 0.24f, 0.15f)), scare, false);
            Shape(PrimitiveType.Cylinder, "HatTop", new Vector3(0f, 3.02f, 0f), new Vector3(0.5f, 0.2f, 0.5f), M.Colored(new Color(0.3f, 0.24f, 0.15f)), scare, false);
        }

        public void FenceSection(Transform parent, Vector3 a, Vector3 b, Material mat, float postEvery = 3.6f)
        {
            Vector3 delta = b - a;
            float len = delta.magnitude;
            if (len < 0.3f) return;
            Vector3 dir = delta / len;
            float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
            float posts = Mathf.Max(1f, Mathf.Round(len / postEvery));
            for (int i = 0; i <= Mathf.RoundToInt(posts); i++)
            {
                Vector3 p = a + dir * (len * i / posts);
                Prim("FencePost", new Vector3(p.x, 0.62f, p.z), new Vector3(0.18f, 1.24f, 0.18f), mat, parent, true);
                Prim("FencePostCap", new Vector3(p.x, 1.27f, p.z), new Vector3(0.24f, 0.06f, 0.24f), M.Colored(new Color(0.3f, 0.3f, 0.28f)), parent, false);
            }
            Vector3 mid = (a + b) * 0.5f;
            for (int r = 0; r < 2; r++)
            {
                float y = r == 0 ? 0.46f : 0.98f;
                PrimEuler("FenceRail", new Vector3(mid.x, y, mid.z), new Vector3(0.08f, 0.13f, len),
                    new Vector3(0f, yaw, 0f), mat, parent, true);
            }
        }

        // =====================================================================
        //  Растительность
        // =====================================================================

        private void Vegetation()
        {
            var green = new GameObject("Vegetation").transform;
            green.SetParent(root, false);

            for (int gx = -3; gx <= 2; gx++)
            {
                for (int gz = -3; gz <= 2; gz++)
                {
                    if (WorldLayout.KindOf(gx, gz) != BlockKind.Forest) continue;

                    Vector3 center = WorldLayout.BlockCenter(gx, gz);
                    int target = 34 + Random.Range(0, 10);
                    int placed = 0;
                    for (int attempt = 0; attempt < target * 5 && placed < target; attempt++)
                    {
                        float x = center.x + Random.Range(-34f, 34f);
                        float z = center.z + Random.Range(-34f, 34f);
                        if (!IsFree(x, z, 2.4f)) continue;
                        BuildTree(new Vector3(x, Ground(x, z), z), green, true, placed % 5 + (Random.value < 0.5f ? 0 : 0));
                        placed++;
                    }

                    for (int attempt = 0, placedBush = 0; attempt < 60 && placedBush < 10; attempt++)
                    {
                        float x = center.x + Random.Range(-34f, 34f);
                        float z = center.z + Random.Range(-34f, 34f);
                        if (!IsFree(x, z, 1.2f)) continue;
                        BuildBush(new Vector3(x, Ground(x, z), z), green);
                        placedBush++;
                    }
                }
            }

            // Одиночные деревья по всей карте: пустыри, окраины, склоны.
            float half = size * 0.5f - 16f;
            int scattered = 0;
            for (int attempt = 0; attempt < 900 && scattered < 170; attempt++)
            {
                float x = Random.Range(-half, half);
                float z = Random.Range(-half, half);
                if (!IsFree(x, z, 2.8f)) continue;
                BuildTree(new Vector3(x, Ground(x, z), z), green, false, scattered % 5);
                scattered++;
            }

            // Кусты, цветы и упавшие брёвна.
            for (int i = 0; i < 420; i++)
            {
                float x = Random.Range(-half, half);
                float z = Random.Range(-half, half);
                if (!IsFree(x, z, 1.0f)) continue;
                float y = Ground(x, z);

                if (i % 9 == 0)
                {
                    var log = ShapeEuler(PrimitiveType.Cylinder, "FallenLog", new Vector3(0f, 0f, 0f),
                        new Vector3(Random.Range(0.38f, 0.55f), Random.Range(1.2f, 2.1f), Random.Range(0.38f, 0.55f)),
                        new Vector3(90f, Random.Range(0f, 180f), 0f), M.TreeTrunk, root, true);
                    log.transform.position = new Vector3(x, y + 0.3f, z);
                }
                else
                {
                    BuildBush(new Vector3(x, y, z), green);
                }
            }

            Debug.Log("[Lazarus] Растительность: одиночных деревьев " + scattered + ", плюс лесные кварталы.");
        }

        public void BuildTree(Vector3 position, Transform parent, bool forest, int variant)
        {
            var tree = new GameObject("Tree").transform;
            tree.SetParent(parent, false);
            tree.position = position;
            tree.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

            float scale = forest ? Random.Range(0.95f, 1.35f) : Random.Range(0.8f, 1.2f);
            int type = ((variant % 5) + 5) % 5;

            if (type <= 1)
            {
                // Ель: несколько ярусов конусов.
                float h = Random.Range(7.5f, 10.5f) * scale;
                float trunkD = Random.Range(0.34f, 0.46f) * scale;
                Shape(PrimitiveType.Cylinder, "Trunk", new Vector3(0f, h * 0.38f, 0f),
                    new Vector3(trunkD, h * 0.38f, trunkD), M.TreeTrunk, tree, true);

                Material needles = type == 0 ? M.Colored(new Color(0.1f, 0.26f, 0.14f)) : M.Colored(new Color(0.13f, 0.33f, 0.17f));
                WorldMeshes.Cone("Tier1", new Vector3(0f, h * 0.2f, 0f), 2.45f * scale, h * 0.36f, needles, tree);
                WorldMeshes.Cone("Tier2", new Vector3(0f, h * 0.42f, 0f), 1.95f * scale, h * 0.34f, needles, tree);
                WorldMeshes.Cone("Tier3", new Vector3(0f, h * 0.63f, 0f), 1.4f * scale, h * 0.3f, needles, tree);
                WorldMeshes.Cone("Tier4", new Vector3(0f, h * 0.82f, 0f), 0.85f * scale, h * 0.24f, M.Colored(new Color(0.16f, 0.38f, 0.19f)), tree);
            }
            else if (type == 2)
            {
                // Берёза: белый ствол и светлая листва.
                float h = Random.Range(6.0f, 8.0f) * scale;
                float trunkD = Random.Range(0.25f, 0.33f) * scale;
                Shape(PrimitiveType.Cylinder, "Trunk", new Vector3(0f, h * 0.36f, 0f),
                    new Vector3(trunkD, h * 0.36f, trunkD), M.BirchTrunk, tree, true);
                for (int i = 0; i < 3; i++)
                {
                    Shape(PrimitiveType.Cylinder, "BarkMark", new Vector3(0f, 0.7f + i * 0.65f * scale, 0f),
                        new Vector3(trunkD + 0.015f, 0.035f, trunkD + 0.015f), M.Colored(new Color(0.16f, 0.15f, 0.14f)), tree, false);
                }
                Material leaves = type == 2 ? M.LeavesLight : M.Leaves;
                Shape(PrimitiveType.Sphere, "Crown", new Vector3(0f, h * 0.84f, 0f), new Vector3(2.8f, 3.0f, 2.8f) * scale, leaves, tree, false);
                Shape(PrimitiveType.Sphere, "Crown2", new Vector3(0.95f * scale, h * 0.68f, 0.35f * scale), new Vector3(2.0f, 2.0f, 2.0f) * scale, leaves, tree, false);
                Shape(PrimitiveType.Sphere, "Crown3", new Vector3(-0.8f * scale, h * 0.72f, -0.5f * scale), new Vector3(2.1f, 2.1f, 2.1f) * scale, leaves, tree, false);
            }
            else
            {
                // Дуб/липа: мощный ствол и пышная крона из нескольких шаров.
                float h = Random.Range(5.2f, 7.0f) * scale;
                float trunkD = Random.Range(0.5f, 0.72f) * scale;
                Shape(PrimitiveType.Cylinder, "Trunk", new Vector3(0f, h * 0.36f, 0f),
                    new Vector3(trunkD, h * 0.36f, trunkD), M.TreeTrunk, tree, true);
                Material leaves = type == 3 ? M.Leaves : M.LeavesLight;
                Material leavesDark = M.Leaves;
                Shape(PrimitiveType.Sphere, "Crown", new Vector3(0f, h * 0.86f, 0f), new Vector3(4.2f, 3.2f, 4.2f) * scale, leaves, tree, false);
                Shape(PrimitiveType.Sphere, "Crown2", new Vector3(1.3f * scale, h * 0.68f, 0.5f * scale), new Vector3(2.8f, 2.4f, 2.8f) * scale, leavesDark, tree, false);
                Shape(PrimitiveType.Sphere, "Crown3", new Vector3(-1.2f * scale, h * 0.72f, -0.7f * scale), new Vector3(2.9f, 2.4f, 2.9f) * scale, leaves, tree, false);
                Shape(PrimitiveType.Sphere, "Crown4", new Vector3(0.2f * scale, h * 1.04f, -0.3f * scale), new Vector3(2.6f, 2.0f, 2.6f) * scale, leavesDark, tree, false);
            }
        }

        public void BuildBush(Vector3 position, Transform parent)
        {
            var bush = new GameObject("Bush").transform;
            bush.SetParent(parent, false);
            bush.position = position;

            float r = Random.Range(0.55f, 1.05f);
            Material leaf = Random.value < 0.5f ? M.Bush : M.LeavesLight;
            Shape(PrimitiveType.Sphere, "Leaves", new Vector3(0f, r * 0.62f, 0f), new Vector3(r * 2.1f, r * 1.45f, r * 2.1f), leaf, bush, false);
            Shape(PrimitiveType.Sphere, "Leaves2", new Vector3(r * 0.62f, r * 0.5f, r * 0.2f), new Vector3(r * 1.45f, r * 1.05f, r * 1.45f), leaf, bush, false);

            if (Random.value < 0.34f)
            {
                Material bloom = Random.value < 0.5f ? M.Flower : M.BushFlower;
                for (int i = 0; i < 3; i++)
                {
                    float a = i * 2.1f + 0.4f;
                    Shape(PrimitiveType.Sphere, "Bloom", new Vector3(Mathf.Cos(a) * r * 0.65f, r * 1.05f, Mathf.Sin(a) * r * 0.6f),
                        Vector3.one * r * 0.34f, bloom, bush, false);
                }
            }
        }
    }
}
