using System.Collections.Generic;
using UnityEngine;

namespace Lazarus
{
    /// <summary>
    /// Дома с характером: разные планировки, настоящие проёмы окон и дверей, двускатные и плоские крыши,
    /// крыльца, мебель и двери, которые открываются на E. Ядро строительства — в этом файле,
    /// планировки и расстановка мебели — в HouseStyles.cs.
    /// </summary>
    public static partial class HouseBuilder
    {
        public struct Opening
        {
            public float a, b, y0, y1;
            public bool isDoor, doubleDoor;

            public Opening(float a, float b, float y0, float y1, bool isDoor = false, bool doubleDoor = false)
            {
                this.a = a;
                this.b = b;
                this.y0 = y0;
                this.y1 = y1;
                this.isDoor = isDoor;
                this.doubleDoor = doubleDoor;
            }
        }

        private class Ctx
        {
            public WorldGenerator w;
            public Transform house;
            public MaterialLibrary M;
            public Material wall, trim, roofMat;
            public float width, d, h;
            public int style;
            public float openChance = 0.38f;
            public readonly List<Vector3> lootSpots = new List<Vector3>();
            public readonly List<Vector3> extraSpots = new List<Vector3>();
            public readonly List<Door> doors = new List<Door>();
        }

        private const float FloorY = 0.14f;
        private const float WallT = 0.24f;
        private const float WindowSill = 1.1f;
        private const float WindowTop = 2.25f;

        private static Opening Window(float center, float width, float y0 = WindowSill, float y1 = WindowTop)
        {
            return new Opening(center - width * 0.5f, center + width * 0.5f, y0, y1);
        }

        private static Opening DoorOpening(float center, float width, bool doubleDoor = false)
        {
            return new Opening(center - width * 0.5f, center + width * 0.5f, FloorY, FloorY + 2.12f, true, doubleDoor);
        }

        // =====================================================================
        //  Точка входа
        // =====================================================================

        public static void Build(WorldGenerator w, Vector3 position, float yaw, int style)
        {
            var house = new GameObject("House · " + StyleName(style)).transform;
            house.SetParent(w.Root, false);
            house.position = position;
            house.rotation = Quaternion.Euler(0f, yaw, 0f);

            var c = new Ctx { w = w, house = house, M = w.M, style = style };
            switch (style)
            {
                case 0: BuildCottage(c); break;
                case 1: BuildFamily(c); break;
                case 2: BuildTwoStory(c); break;
                case 3: BuildBrickModern(c); break;
                case 4: BuildLongRanch(c); break;
                default: BuildCabin(c); break;
            }

            if (style == 5) c.openChance = 0.25f;
            for (int i = 0; i < c.doors.Count; i++)
            {
                if (c.doors[i] != null && Random.value < c.openChance)
                    c.doors[i].SetOpenInstant(true, Random.Range(0.45f, 1f));
            }

            ScatterLoot(c);
            w.RegisterHouse(position, yaw, style);
        }

        /// <summary>Полуразмеры основных стен дома без крыльца — для установки кейса вплотную к стене.</summary>
        public static Vector2 CoreHalfExtents(int style)
        {
            switch (style)
            {
                case 0: return new Vector2(5.3f, 4.3f);
                case 1: return new Vector2(7.3f, 5.0f);
                case 2: return new Vector2(5.8f, 4.5f);
                case 3: return new Vector2(6.3f, 5.0f);
                case 4: return new Vector2(8.5f, 4.6f);
                default: return new Vector2(4.2f, 3.5f);
            }
        }

        public static int StyleNameCount => 6;

        public static string StyleName(int style)
        {
            switch (style)
            {
                case 0: return "Cottage";
                case 1: return "Family";
                case 2: return "TwoStory";
                case 3: return "BrickModern";
                case 4: return "LongRanch";
                default: return "HuntingCabin";
            }
        }

        /// <summary>Полуразмеры пятна дома вместе с крыльцом — для резервирования места под деревья и траву.</summary>
        public static Vector2 HalfExtents(int style)
        {
            switch (style)
            {
                case 0: return new Vector2(5.9f, 6.8f);
                case 1: return new Vector2(7.9f, 7.8f);
                case 2: return new Vector2(6.5f, 7.0f);
                case 3: return new Vector2(6.9f, 7.6f);
                case 4: return new Vector2(9.1f, 7.6f);
                default: return new Vector2(5.4f, 5.9f);
            }
        }

        // =====================================================================
        //  Базовые элементы
        // =====================================================================

        private static void Foundation(Ctx c, float floorMat = 0)
        {
            Material foundation = c.M.Concrete;
            Material inner = floorMat == 1 ? c.M.Concrete : c.M.Wood;
            c.w.Prim("Foundation", new Vector3(0f, FloorY * 0.5f, 0f),
                new Vector3(c.width + 0.36f, FloorY, c.d + 0.36f), foundation, c.house, true);
            c.w.Prim("Floor", new Vector3(0f, FloorY + 0.012f, 0f),
                new Vector3(c.width - 0.02f, 0.025f, c.d - 0.02f), inner, c.house, false);
        }

        private static void Wall(Ctx c, Transform parent, bool alongX, float pos, float from, float to,
            float y0, float y1, Material mat, Opening[] openings, float openAngle = 100f, bool hingeAtStart = true)
        {
            var ops = openings != null ? (Opening[])openings.Clone() : new Opening[0];

            // Проёмы могут висеть друг над другом (окно второго этажа над дверью), поэтому режем стену
            // по вертикальным колонкам: в каждой колонке — свои вырезы, соседние одинаковые колонки склеиваем.
            var xs = new List<float> { from, to };
            foreach (var op in ops)
            {
                xs.Add(Mathf.Clamp(op.a, from, to));
                xs.Add(Mathf.Clamp(op.b, from, to));
            }
            xs.Sort();

            var columns = new List<float>();
            foreach (float x in xs)
                if (columns.Count == 0 || x - columns[columns.Count - 1] > 0.002f) columns.Add(x);

            var spans = new List<Vector4>(); // x0, x1, gapY0, gapY1
            var columnGaps = new List<List<Vector2>>();
            var columnX0 = new List<float>();
            var columnX1 = new List<float>();

            for (int i = 0; i < columns.Count - 1; i++)
            {
                float a = columns[i], b = columns[i + 1];
                if (b - a < 0.002f) continue;
                float mid = (a + b) * 0.5f;

                var blocked = new List<Vector2>();
                foreach (var op in ops)
                {
                    if (op.a < mid && op.b > mid)
                    {
                        float oy0 = Mathf.Clamp(op.y0, y0, y1);
                        float oy1 = Mathf.Clamp(op.y1, y0, y1);
                        if (oy1 - oy0 > 0.002f) blocked.Add(new Vector2(oy0, oy1));
                    }
                }
                blocked.Sort((p, q) => p.x.CompareTo(q.x));

                var gaps = new List<Vector2>();
                float cursor = y0;
                foreach (var bl in blocked)
                {
                    if (bl.x > cursor + 0.002f) gaps.Add(new Vector2(cursor, bl.x));
                    if (bl.y > cursor) cursor = bl.y;
                }
                if (cursor < y1 - 0.002f) gaps.Add(new Vector2(cursor, y1));

                columnGaps.Add(gaps);
                columnX0.Add(a);
                columnX1.Add(b);
            }

            int col = 0;
            while (col < columnGaps.Count)
            {
                int end = col + 1;
                while (end < columnGaps.Count && SameGaps(columnGaps[col], columnGaps[end])) end++;
                float a = columnX0[col];
                float b = columnX1[end - 1];
                foreach (var gap in columnGaps[col])
                    WallPiece(c, parent, alongX, pos, a, b, gap.x, gap.y, mat);
                col = end;
            }

            foreach (var op in ops)
            {
                if (op.isDoor) AddDoor(c, parent, alongX, pos, op, hingeAtStart, openAngle);
                else AddWindow(c, parent, alongX, pos, op);
            }

            // Угловые накладки для аккуратного стыка стен.
            Material trim = c.trim;
            float capW = 0.16f;
            foreach (float corner in new[] { from, to })
            {
                Vector3 p = alongX ? new Vector3(corner, (y0 + y1) * 0.5f, pos) : new Vector3(pos, (y0 + y1) * 0.5f, corner);
                Vector3 s = alongX ? new Vector3(capW, y1 - y0, WallT + 0.05f) : new Vector3(WallT + 0.05f, y1 - y0, capW);
                c.w.Prim("CornerTrim", p, s, trim, parent, false);
            }
        }

        private static bool SameGaps(List<Vector2> a, List<Vector2> b)
        {
            if (a.Count != b.Count) return false;
            for (int i = 0; i < a.Count; i++)
                if (Mathf.Abs(a[i].x - b[i].x) > 0.002f || Mathf.Abs(a[i].y - b[i].y) > 0.002f) return false;
            return true;
        }

        private static void WallPiece(Ctx c, Transform parent, bool alongX, float pos, float a, float b,
            float ya, float yb, Material mat)
        {
            float len = b - a;
            float hgt = yb - ya;
            if (len < 0.025f || hgt < 0.025f) return;

            Vector3 p = alongX
                ? new Vector3((a + b) * 0.5f, (ya + yb) * 0.5f, pos)
                : new Vector3(pos, (ya + yb) * 0.5f, (a + b) * 0.5f);
            Vector3 s = alongX ? new Vector3(len, hgt, WallT) : new Vector3(WallT, hgt, len);
            c.w.Prim("Wall", p, s, mat, parent, true);
        }

        private static void AddWindow(Ctx c, Transform parent, bool alongX, float pos, Opening op)
        {
            float mid = (op.a + op.b) * 0.5f;
            float yMid = (op.y0 + op.y1) * 0.5f;
            float ow = op.b - op.a;
            float oh = op.y1 - op.y0;
            Material trim = c.trim;
            float depth = WallT + 0.09f;

            Vector3 P(float axis, float y, float outOffset)
            {
                return alongX ? new Vector3(axis, y, pos + outOffset) : new Vector3(pos + outOffset, y, axis);
            }

            Vector3 S(float wAxis, float h, float thick)
            {
                return alongX ? new Vector3(wAxis, h, thick) : new Vector3(thick, h, wAxis);
            }

            // Стекло.
            c.w.Prim("WindowGlass", P(mid, yMid, 0f), S(ow - 0.04f, oh - 0.04f, 0.05f), c.M.Glass, parent, false);

            // Рама и переплёт.
            Material frame = trim;
            c.w.Prim("WinFrameTop", P(mid, op.y1, 0f), S(ow + 0.16f, 0.09f, depth), frame, parent, false);
            c.w.Prim("WinSill", P(mid, op.y0 - 0.02f, 0f), S(ow + 0.26f, 0.1f, depth + 0.1f), frame, parent, false);
            c.w.Prim("WinJambL", P(op.a, yMid, 0f), S(0.08f, oh, depth), frame, parent, false);
            c.w.Prim("WinJambR", P(op.b, yMid, 0f), S(0.08f, oh, depth), frame, parent, false);
            c.w.Prim("WinMullionV", P(mid, yMid, 0f), S(0.055f, oh, depth - 0.02f), frame, parent, false);
            c.w.Prim("WinMullionH", P(mid, yMid, 0f), S(ow, 0.055f, depth - 0.02f), frame, parent, false);
        }

        private static void AddDoor(Ctx c, Transform parent, bool alongX, float pos, Opening op,
            bool hingeAtStart, float openAngle)
        {
            float mid = (op.a + op.b) * 0.5f;
            float ow = op.b - op.a;
            float leafH = (op.y1 - op.y0) - 0.04f;
            Material trim = c.trim;
            Material doorMat = c.style == 3 ? c.M.DarkMetal : c.M.Door;
            Material panelMat = c.style == 3 ? c.M.Colored(new Color(0.2f, 0.2f, 0.21f)) : c.M.Colored(new Color(0.5f, 0.33f, 0.18f));

            Vector3 P(float axis, float y, float outOffset)
            {
                return alongX ? new Vector3(axis, y, pos + outOffset) : new Vector3(pos + outOffset, y, axis);
            }

            Vector3 S(float wAxis, float h, float thick)
            {
                return alongX ? new Vector3(wAxis, h, thick) : new Vector3(thick, h, wAxis);
            }

            // Наличник.
            c.w.Prim("DoorJambL", P(op.a - 0.05f, (op.y0 + op.y1) * 0.5f, 0f), S(0.11f, leafH + 0.14f, WallT + 0.1f), trim, parent, false);
            c.w.Prim("DoorJambR", P(op.b + 0.05f, (op.y0 + op.y1) * 0.5f, 0f), S(0.11f, leafH + 0.14f, WallT + 0.1f), trim, parent, false);
            c.w.Prim("DoorLintel", P(mid, op.y1 + 0.06f, 0f), S(ow + 0.24f, 0.12f, WallT + 0.1f), trim, parent, false);
            c.w.Prim("DoorThreshold", P(mid, op.y0 + 0.015f, 0f), S(ow + 0.1f, 0.035f, WallT + 0.14f), c.M.DarkMetal, parent, false);

            var doorGo = new GameObject("Door");
            doorGo.transform.SetParent(parent, false);
            doorGo.transform.localPosition = alongX ? new Vector3(mid, op.y0, pos) : new Vector3(pos, op.y0, mid);
            var door = doorGo.AddComponent<Door>();
            c.doors.Add(door);

            if (op.doubleDoor)
            {
                AddLeaf(c, doorGo.transform, alongX, true, true, ow, leafH, openAngle, doorMat, panelMat);
                AddLeaf(c, doorGo.transform, alongX, false, true, ow, leafH, openAngle, doorMat, panelMat);
            }
            else
            {
                AddLeaf(c, doorGo.transform, alongX, hingeAtStart, false, ow, leafH, openAngle, doorMat, panelMat);
            }
        }

        private static void AddLeaf(Ctx c, Transform doorRoot, bool alongX, bool atStart, bool doubleDoor,
            float openingWidth, float leafH, float openAngle, Material doorMat, Material panelMat)
        {
            float half = openingWidth * 0.5f - 0.015f;
            float leafW = doubleDoor ? half : openingWidth - 0.03f;
            float dir = atStart ? 1f : -1f;

            var hinge = new GameObject("Hinge").transform;
            hinge.SetParent(doorRoot, false);
            if (alongX) hinge.localPosition = new Vector3(atStart ? -half : half, 0f, 0f);
            else hinge.localPosition = new Vector3(0f, 0f, atStart ? -half : half);

            float yaw = doubleDoor && !atStart ? -openAngle : openAngle;
            var door = doorRoot.GetComponent<Door>();
            door.AddHinge(hinge, yaw);

            Vector3 leafPos = alongX ? new Vector3(dir * leafW * 0.5f, leafH * 0.5f, 0f) : new Vector3(0f, leafH * 0.5f, dir * leafW * 0.5f);
            Vector3 leafScale = alongX ? new Vector3(leafW, leafH, 0.075f) : new Vector3(0.075f, leafH, leafW);
            c.w.Prim("Leaf", leafPos, leafScale, doorMat, hinge, true);

            // Филёнки с двух сторон полотна.
            for (int side = -1; side <= 1; side += 2)
            {
                float off = 0.04f * side;
                Vector3 pTop = alongX
                    ? new Vector3(dir * leafW * 0.5f, leafH * 0.68f, off)
                    : new Vector3(off, leafH * 0.68f, dir * leafW * 0.5f);
                Vector3 pBot = alongX
                    ? new Vector3(dir * leafW * 0.5f, leafH * 0.27f, off)
                    : new Vector3(off, leafH * 0.27f, dir * leafW * 0.5f);
                Vector3 sTop = alongX ? new Vector3(leafW * 0.64f, leafH * 0.4f, 0.018f) : new Vector3(0.018f, leafH * 0.4f, leafW * 0.64f);
                Vector3 sBot = alongX ? new Vector3(leafW * 0.64f, leafH * 0.3f, 0.018f) : new Vector3(0.018f, leafH * 0.3f, leafW * 0.64f);
                c.w.Prim("Panel", pTop, sTop, panelMat, hinge, false);
                c.w.Prim("Panel", pBot, sBot, panelMat, hinge, false);

                // Ручка.
                Vector3 knob = alongX
                    ? new Vector3(dir * (leafW - 0.13f), 1.0f, off * 1.7f)
                    : new Vector3(off * 1.7f, 1.0f, dir * (leafW - 0.13f));
                c.w.Shape(PrimitiveType.Sphere, "Knob", knob, Vector3.one * 0.085f, c.M.Brass, hinge, false);
            }

            // Петли.
            c.w.Shape(PrimitiveType.Cylinder, "HingeTop", new Vector3(0f, leafH - 0.28f, 0f),
                new Vector3(0.07f, 0.11f, 0.07f), c.M.Brass, hinge, false);
            c.w.Shape(PrimitiveType.Cylinder, "HingeBottom", new Vector3(0f, 0.28f, 0f),
                new Vector3(0.07f, 0.11f, 0.07f), c.M.Brass, hinge, false);
        }

        // =====================================================================
        //  Крыши
        // =====================================================================

        private static void GableRoof(Ctx c, Transform parent, float w, float d, float baseY, float rise,
            Material roof, bool ridgeAlongX, float overhang = 0.5f)
        {
            float span = (ridgeAlongX ? d : w) * 0.5f + overhang;
            float slope = Mathf.Sqrt(span * span + rise * rise);
            float angle = Mathf.Atan2(rise, span) * Mathf.Rad2Deg;
            float run = (ridgeAlongX ? w : d) + overhang * 2f;
            float midY = baseY + rise * 0.5f;
            float halfSpan = span * 0.5f;

            for (int side = -1; side <= 1; side += 2)
            {
                if (ridgeAlongX)
                {
                    c.w.PrimEuler("RoofSlope", new Vector3(0f, midY, side * halfSpan),
                        new Vector3(run, 0.18f, slope + 0.14f), new Vector3(side * angle, 0f, 0f), roof, parent, false);
                }
                else
                {
                    c.w.PrimEuler("RoofSlope", new Vector3(side * halfSpan, midY, 0f),
                        new Vector3(slope + 0.14f, 0.18f, run), new Vector3(0f, 0f, -side * angle), roof, parent, false);
                }
            }

            // Конёк.
            if (ridgeAlongX)
                c.w.PrimEuler("Ridge", new Vector3(0f, baseY + rise + 0.06f, 0f), new Vector3(run + 0.12f, 0.15f, 0.3f), Vector3.zero, roof, parent, false);
            else
                c.w.PrimEuler("Ridge", new Vector3(0f, baseY + rise + 0.06f, 0f), new Vector3(0.3f, 0.15f, run + 0.12f), Vector3.zero, roof, parent, false);

            // Фронтоны.
            float wallW = ridgeAlongX ? w : d;
            float wallD = ridgeAlongX ? d : w;
            if (ridgeAlongX)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    float x = side * (wallW * 0.5f - 0.07f);
                    WorldMeshes.Gable("GableEnd", parent, new Vector3(x, baseY, 0f), 0.3f, rise * 0.985f, wallD, c.wall);
                    // Вертикальная доска по центру фронтона.
                    c.w.Prim("GableBoard", new Vector3(side * (wallW * 0.5f + 0.06f), baseY + rise * 0.32f, 0f),
                        new Vector3(0.06f, rise * 0.6f, 0.16f), c.trim, parent, false);
                }
            }
            else
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    float z = side * (wallD * 0.5f - 0.07f);
                    WorldMeshes.Gable("GableEnd", parent, new Vector3(0f, baseY, z), 0.3f, rise * 0.985f, wallW, c.wall, 90f);
                    c.w.Prim("GableBoard", new Vector3(0f, baseY + rise * 0.32f, side * (wallD * 0.5f + 0.06f)),
                        new Vector3(0.16f, rise * 0.6f, 0.06f), c.trim, parent, false);
                }
            }
        }

        private static void FlatRoof(Ctx c, Transform parent, float w, float d, float baseY, Material roof)
        {
            c.w.Prim("RoofSlab", new Vector3(0f, baseY + 0.11f, 0f), new Vector3(w + 0.9f, 0.22f, d + 0.9f), roof, parent, false);
            c.w.Prim("RoofGravel", new Vector3(0f, baseY + 0.24f, 0f), new Vector3(w - 0.2f, 0.06f, d - 0.2f),
                c.M.Colored(new Color(0.3f, 0.31f, 0.32f)), parent, false);

            float py = baseY + 0.46f;
            float px = w * 0.5f + 0.38f;
            float pz = d * 0.5f + 0.38f;
            Material parapet = c.trim;
            c.w.Prim("ParapetFront", new Vector3(0f, py, pz), new Vector3(w + 0.9f, 0.5f, 0.28f), parapet, parent, false);
            c.w.Prim("ParapetBack", new Vector3(0f, py, -pz), new Vector3(w + 0.9f, 0.5f, 0.28f), parapet, parent, false);
            c.w.Prim("ParapetLeft", new Vector3(-px, py, 0f), new Vector3(0.28f, 0.5f, d + 0.4f), parapet, parent, false);
            c.w.Prim("ParapetRight", new Vector3(px, py, 0f), new Vector3(0.28f, 0.5f, d + 0.4f), parapet, parent, false);

            // Вентиляция и кондиционер на крыше.
            c.w.Prim("RoofAC", new Vector3(w * 0.24f, baseY + 0.62f, -d * 0.2f), new Vector3(1.5f, 0.72f, 1.0f), c.M.FactoryWall, parent, false);
            c.w.Shape(PrimitiveType.Cylinder, "ACFan", new Vector3(w * 0.24f, baseY + 1.0f, -d * 0.2f),
                new Vector3(0.75f, 0.05f, 0.75f), c.M.DarkMetal, parent, false);
            c.w.Shape(PrimitiveType.Cylinder, "RoofVent", new Vector3(-w * 0.26f, baseY + 0.72f, d * 0.18f),
                new Vector3(0.3f, 0.5f, 0.3f), c.M.DarkMetal, parent, false);
            c.w.Prim("VentCap", new Vector3(-w * 0.26f, baseY + 1.24f, d * 0.18f), new Vector3(0.48f, 0.08f, 0.48f), c.M.DarkMetal, parent, false);
        }

        // =====================================================================
        //  Крыльцо
        // =====================================================================

        private static void Porch(Ctx c, Transform parent, float d, float width, float depth, float roofY,
            bool covered = true, bool railings = true, Material postMat = null, Material slabMat = null)
        {
            Material posts = postMat ?? c.M.Wood;
            Material slab = slabMat ?? c.M.Concrete;
            float z0 = d * 0.5f;
            float zc = z0 + depth * 0.5f;

            c.w.Prim("PorchSlab", new Vector3(0f, FloorY * 0.5f, zc), new Vector3(width, FloorY, depth), slab, parent, true);
            c.w.Prim("PorchBoard", new Vector3(0f, FloorY + 0.015f, zc), new Vector3(width - 0.1f, 0.03f, depth - 0.1f), c.M.Wood, parent, false);
            c.w.Prim("PorchStep", new Vector3(0f, 0.035f, z0 + depth + 0.22f), new Vector3(Mathf.Min(2.1f, width - 0.8f), 0.07f, 0.46f), slab, parent, true);

            if (covered)
            {
                float postH = roofY - FloorY;
                float[] xs;
                if (width > 9f) xs = new[] { -width * 0.5f + 0.22f, -width * 0.18f, width * 0.18f, width * 0.5f - 0.22f };
                else if (width > 4.8f) xs = new[] { -width * 0.5f + 0.22f, 0f, width * 0.5f - 0.22f };
                else xs = new[] { -width * 0.5f + 0.22f, width * 0.5f - 0.22f };

                foreach (float x in xs)
                {
                    c.w.Prim("PorchPost", new Vector3(x, FloorY + postH * 0.5f, z0 + depth - 0.28f),
                        new Vector3(0.17f, postH, 0.17f), posts, parent, true);
                    c.w.Prim("PostBase", new Vector3(x, FloorY + 0.12f, z0 + depth - 0.28f),
                        new Vector3(0.26f, 0.24f, 0.26f), c.trim, parent, false);
                    c.w.Prim("PostCap", new Vector3(x, roofY - 0.16f, z0 + depth - 0.28f),
                        new Vector3(0.28f, 0.1f, 0.28f), c.trim, parent, false);
                }

                c.w.Prim("PorchBeam", new Vector3(0f, roofY - 0.13f, z0 + depth - 0.28f),
                    new Vector3(width + 0.2f, 0.18f, 0.2f), posts, parent, false);
                c.w.PrimEuler("PorchRoof", new Vector3(0f, roofY + 0.02f, zc + 0.12f),
                    new Vector3(width + 0.6f, 0.17f, depth + 0.7f), new Vector3(7f, 0f, 0f), c.roofMat, parent, false);
                c.w.PrimEuler("PorchFascia", new Vector3(0f, roofY - 0.05f, z0 + depth + 0.33f),
                    new Vector3(width + 0.6f, 0.22f, 0.08f), new Vector3(7f, 0f, 0f), c.trim, parent, false);
            }

            if (railings)
            {
                float railH = 0.88f;
                for (int side = -1; side <= 1; side += 2)
                {
                    float x = side * (width * 0.5f - 0.07f);
                    c.w.Prim("PorchRail", new Vector3(x, FloorY + railH, zc), new Vector3(0.08f, 0.08f, depth - 0.14f), posts, parent, false);
                    c.w.Prim("PorchRailLow", new Vector3(x, FloorY + 0.14f, zc), new Vector3(0.07f, 0.07f, depth - 0.14f), posts, parent, false);
                    int balusters = Mathf.Max(2, Mathf.RoundToInt(depth / 0.42f));
                    for (int i = 0; i <= balusters; i++)
                    {
                        float z = z0 + 0.12f + (depth - 0.24f) * i / balusters;
                        c.w.Prim("Baluster", new Vector3(x, FloorY + railH * 0.5f + 0.05f, z), new Vector3(0.055f, railH, 0.055f), posts, parent, false);
                    }
                }

                // Передние перила с проёмом под ступени.
                float gap = 1.02f;
                float sideLen = width * 0.5f - gap;
                if (sideLen > 0.35f)
                {
                    for (int side = -1; side <= 1; side += 2)
                    {
                        float cx = side * (gap + sideLen * 0.5f);
                        float fz = z0 + depth - 0.07f;
                        c.w.Prim("PorchRailFront", new Vector3(cx, FloorY + railH, fz), new Vector3(sideLen, 0.08f, 0.08f), posts, parent, false);
                        c.w.Prim("PorchRailFrontLow", new Vector3(cx, FloorY + 0.14f, fz), new Vector3(sideLen, 0.07f, 0.07f), posts, parent, false);
                        int count = Mathf.Max(1, Mathf.RoundToInt(sideLen / 0.42f));
                        for (int i = 0; i <= count; i++)
                        {
                            float bx = cx - sideLen * 0.5f + 0.05f + (sideLen - 0.1f) * i / count;
                            c.w.Prim("Baluster", new Vector3(bx, FloorY + railH * 0.5f + 0.05f, fz), new Vector3(0.055f, railH, 0.055f), posts, parent, false);
                        }
                    }
                }
            }
        }

        // =====================================================================
        //  Декор и лут
        // =====================================================================

        private static void ExteriorLamp(Ctx c, Transform parent, float x, float y, float z, float yaw)
        {
            c.w.Prim("WallLantern", new Vector3(x, y, z), new Vector3(0.22f, 0.34f, 0.18f), c.M.Lamp, parent, false);
            c.w.Prim("LanternCap", new Vector3(x, y + 0.2f, z), new Vector3(0.28f, 0.06f, 0.24f), c.M.DarkMetal, parent, false);
            var lightGo = new GameObject("PorchLight");
            lightGo.transform.SetParent(parent, false);
            lightGo.transform.localPosition = new Vector3(x, y - 0.1f, z);
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.8f, 0.5f);
            light.intensity = 1.25f;
            light.range = 6.5f;
            light.shadows = LightShadows.None;
        }

        private static void FlowerBox(Ctx c, Transform parent, float x, float y, float z)
        {
            c.w.Prim("FlowerBox", new Vector3(x, y, z), new Vector3(1.25f, 0.22f, 0.3f), c.M.Wood, parent, false);
            for (int i = -2; i <= 2; i++)
            {
                c.w.Shape(PrimitiveType.Sphere, "Bloom", new Vector3(x + i * 0.24f, y + 0.18f, z + 0.04f),
                    new Vector3(0.2f, 0.18f, 0.2f), i % 2 == 0 ? c.M.Flower : c.M.Bush, parent, false);
            }
        }

        private static Vector3 Spot(Ctx c, float x, float y, float z, bool secondary = false)
        {
            Vector3 p = new Vector3(x, y, z);
            if (secondary) c.extraSpots.Add(p);
            else c.lootSpots.Add(p);
            return p;
        }

        private static void ScatterLoot(Ctx c)
        {
            bool HasSpots() => c.lootSpots.Count > 0;
            Vector3 RandomSpot()
            {
                int idx = Random.Range(0, c.lootSpots.Count);
                Vector3 p = c.lootSpots[idx];
                c.lootSpots.RemoveAt(idx);
                return c.house.TransformPoint(p);
            }

            // Хардкор: примерно в трети домов лежит одно оружие, чуть больше половины — патроны, в четверти — лом.
            float weaponChance = c.style == 5 ? 0.38f : 0.30f;
            if (HasSpots() && Random.value < weaponChance)
            {
                WeaponDef def = WeaponDatabase.RandomWeapon();
                if (def.id == "machete") def = WeaponDatabase.RandomWeapon();
                WeaponPickup.Create(RandomSpot(), def);
            }

            if (HasSpots() && Random.value < 0.55f)
            {
                WeaponDef def = WeaponDatabase.RandomWeapon();
                int amount = Mathf.Max(6, def.ammoPerPickup / 3);
                WeaponPickup.Create(RandomSpot(), def, true, amount);
            }

            if (HasSpots() && Random.value < 0.18f)
            {
                WeaponDef def = WeaponDatabase.RandomWeapon();
                int amount = Mathf.Max(6, def.ammoPerPickup / 3);
                WeaponPickup.Create(RandomSpot(), def, true, amount);
            }

            if (HasSpots() && Random.value < 0.28f)
            {
                ScrapPickup.Create(RandomSpot() + Vector3.up * 0.01f, Random.Range(8, 17));
            }

            if (c.extraSpots.Count > 0 && Random.value < 0.24f)
            {
                Vector3 p = c.extraSpots[Random.Range(0, c.extraSpots.Count)];
                ScrapPickup.Create(c.house.TransformPoint(p), Random.Range(10, 19));
            }
        }
    }
}
