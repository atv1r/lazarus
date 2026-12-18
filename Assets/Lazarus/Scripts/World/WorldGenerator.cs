using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lazarus
{
    /// <summary>
    /// Мир по единой планировке: рельефный террейн, дороги с разметкой и тротуарами, кварталы
    /// (жилые дома, поля, леса с избушками, заводы, ориентиры), лагерь у костра, растительность,
    /// трава-пучки и скудный хардкорный лут. Часть методов — в WorldNature.cs.
    /// </summary>
    public partial class WorldGenerator : MonoBehaviour
    {
        private struct ReserveRect
        {
            public float x, z, hx, hz;

            public ReserveRect(float x, float z, float hx, float hz)
            {
                this.x = x;
                this.z = z;
                this.hx = hx;
                this.hz = hz;
            }
        }

        private struct PathSeg
        {
            public Vector3 a, b;
            public float half;

            public PathSeg(Vector3 a, Vector3 b, float half)
            {
                this.a = a;
                this.b = b;
                this.half = half;
            }
        }

        private Transform root;
        private float size;
        private readonly List<ReserveRect> reserved = new List<ReserveRect>();
        private readonly List<PathSeg> paths = new List<PathSeg>();

        public struct HouseSite
        {
            public Vector3 position;
            public float yaw;
            public Vector2 core;
        }

        private readonly List<HouseSite> houses = new List<HouseSite>();

        public Transform Root => root;
        public Vector3 SpawnPoint { get; private set; }
        public MaterialLibrary M => Game.Materials;

        public void RegisterHouse(Vector3 position, float yaw, int style)
        {
            houses.Add(new HouseSite
            {
                position = position,
                yaw = yaw,
                core = HouseBuilder.CoreHalfExtents(style)
            });
        }

        public float Ground(float x, float z)
        {
            return Game.Terrain != null ? Game.Terrain.GetHeight(x, z) : 0f;
        }

        private static bool NearRoad(float x, float z, float margin)
        {
            foreach (float line in WorldLayout.RoadLines)
            {
                if (Mathf.Abs(x - line) < margin) return true;
                if (Mathf.Abs(z - line) < margin) return true;
            }
            return false;
        }

        /// <summary>Случайная свободная точка мира (не дорога, не дом, не лагерь) — для первичного спавна кейса.</summary>
        public Vector3 RandomLootPoint()
        {
            float half = size * 0.5f - 34f;
            for (int attempt = 0; attempt < 400; attempt++)
            {
                float x = Random.Range(-half, half);
                float z = Random.Range(-half, half);
                Vector3 point = new Vector3(x, 0f, z);
                if (CampZone.Contains(point)) continue;
                float dx = x - WorldLayout.Spawn.x;
                float dz = z - WorldLayout.Spawn.z;
                if (dx * dx + dz * dz < 45f * 45f) continue;
                if (!IsFree(x, z, 1.7f)) continue;
                return new Vector3(x, Ground(x, z), z);
            }

            // Редкий запасной вариант, если всё занято.
            Vector3 fallback = new Vector3(WorldLayout.Spawn.x + 60f, 0f, WorldLayout.Spawn.z + 20f);
            fallback.x = Mathf.Clamp(fallback.x, -half, half);
            fallback.z = Mathf.Clamp(fallback.z, -half, half);
            fallback.y = Ground(fallback.x, fallback.z);
            return fallback;
        }

        /// <summary>Случайная точка у стены жилого дома или избушки (не у крыльца и не на дороге).</summary>
        public bool RandomHouseWallPoint(out Vector3 position, out float yaw)
        {
            position = Vector3.zero;
            yaw = 0f;
            if (houses.Count == 0) return false;

            for (int attempt = 0; attempt < 120; attempt++)
            {
                HouseSite site = houses[Random.Range(0, houses.Count)];
                Vector2 core = site.core;
                int side = Random.Range(0, 3); // левая, правая или задняя стена; фасад с крыльцом не трогаем
                Vector3 local;
                Vector3 outward;
                if (side == 0)
                {
                    local = new Vector3(-(core.x + 0.95f), 0f, Random.Range(-core.y + 0.9f, core.y - 0.9f));
                    outward = Vector3.left;
                }
                else if (side == 1)
                {
                    local = new Vector3(core.x + 0.95f, 0f, Random.Range(-core.y + 0.9f, core.y - 0.9f));
                    outward = Vector3.right;
                }
                else
                {
                    local = new Vector3(Random.Range(-core.x + 1.1f, core.x - 1.1f), 0f, -(core.y + 0.95f));
                    outward = Vector3.back;
                }

                Quaternion rotation = Quaternion.Euler(0f, site.yaw, 0f);
                Vector3 world = site.position + rotation * local;
                if (CampZone.Contains(world)) continue;
                // Не ставим кейс на дорогу, тротуар или вплотную к ним.
                if (NearRoad(world.x, world.z, WorldLayout.RoadHalfWidth + WorldLayout.RoadHalfWidth * 0.5f + 1.1f)) continue;

                Vector3 dir = rotation * outward;
                position = new Vector3(world.x, Ground(world.x, world.z), world.z);
                yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Случайная точка для переезда кейса после джокера: внутри случайного дома либо у стены дома/здания.
        /// Точка проверяется физикой, чтобы кейс не оказался в мебели, перегородке или препятствии.
        /// </summary>
        public bool RandomJokerPoint(out Vector3 position, out float yaw)
        {
            position = Vector3.zero;
            yaw = 0f;
            if (houses.Count == 0)
                return RandomHouseWallPoint(out position, out yaw);

            // Сначала — внутрь случайного дома (свободное место, не мебель и не перегородка).
            for (int attempt = 0; attempt < 100; attempt++)
            {
                HouseSite site = houses[Random.Range(0, houses.Count)];
                Quaternion rotation = Quaternion.Euler(0f, site.yaw, 0f);
                float mx = Mathf.Max(0.9f, site.core.x - 1.35f);
                float mz = Mathf.Max(0.9f, site.core.y - 1.35f);
                Vector3 local = new Vector3(Random.Range(-mx, mx), 0f, Random.Range(-mz, mz));
                Vector3 world = site.position + rotation * local;
                if (CampZone.Contains(world)) continue;

                // Дом стоит на ровной площадке, пол — на высоте 0.14.
                Vector3 pos = new Vector3(world.x, site.position.y + 0.16f, world.z);
                if (Physics.CheckBox(pos + Vector3.up * 0.42f, new Vector3(0.64f, 0.36f, 0.48f), rotation, ~0,
                        QueryTriggerInteraction.Ignore))
                    continue;
                // Немного свободного места над кейсом, чтобы приз и игрок могли там поместиться.
                if (Physics.CheckBox(pos + Vector3.up * 1.45f, new Vector3(0.7f, 0.55f, 0.55f), rotation, ~0,
                        QueryTriggerInteraction.Ignore))
                    continue;

                Vector3 toCenter = site.position - world;
                toCenter.y = 0f;
                float faceYaw = toCenter.sqrMagnitude > 0.04f
                    ? Mathf.Atan2(toCenter.x, toCenter.z) * Mathf.Rad2Deg
                    : Random.Range(0f, 360f);
                position = pos;
                yaw = faceYaw;
                return true;
            }

            // Затем — у стены случайного дома/здания.
            for (int attempt = 0; attempt < 120; attempt++)
            {
                if (!RandomHouseWallPoint(out Vector3 wallPoint, out float wallYaw)) continue;
                Quaternion rotation = Quaternion.Euler(0f, wallYaw, 0f);
                Vector3 boxCenter = wallPoint + Vector3.up * 0.72f;
                if (Physics.CheckBox(boxCenter, new Vector3(0.66f, 0.52f, 0.5f), rotation, ~0,
                        QueryTriggerInteraction.Ignore))
                    continue;
                position = wallPoint;
                yaw = wallYaw;
                return true;
            }

            if (RandomHouseWallPoint(out position, out yaw)) return true;
            position = RandomLootPoint();
            yaw = Random.Range(0f, 360f);
            return true;
        }

        public void Build(int seed, float worldSize)
        {
            size = worldSize;
            root = new GameObject("World").transform;
            root.SetParent(transform, false);

            // Рельеф: холмы до ~11 м, ровные коридоры дорог и площадки под застройку.
            if (Game.Terrain == null)
            {
                Game.Terrain = gameObject.AddComponent<WorldTerrain>();
                Game.Terrain.Build(worldSize, 240, 11f);
            }

            SpawnPoint = new Vector3(WorldLayout.Spawn.x, Ground(WorldLayout.Spawn.x, WorldLayout.Spawn.z) + 0.3f, WorldLayout.Spawn.z);

            Roads();
            Blocks();
            Camp();

            // Дом на колёсах у дороги рядом с лагерем: резервируем место до деревьев и травы.
            Reserve(WorldLayout.RvParking.x, WorldLayout.RvParking.z, WorldLayout.RvReserveHalfX, WorldLayout.RvReserveHalfZ);
            RvBuilder.Build(this, WorldLayout.RvParking, WorldLayout.RvParkingYaw, root);

            Vegetation();
            Grass();
            SparseWorldLoot();

            Debug.Log("[Lazarus] Мир собран: дороги, дома, поля, заводы, лагерь, дом на колёсах и ангар. Трава: " + grassCount + " пучков.");
        }

        // =====================================================================
        //  Примитивы и резервирование
        // =====================================================================

        public GameObject Prim(string name, Vector3 localPosition, Vector3 scale, Material material,
            Transform parent, bool collider = true)
        {
            return PrimEuler(name, localPosition, scale, Vector3.zero, material, parent, collider);
        }

        public GameObject PrimEuler(string name, Vector3 localPosition, Vector3 scale, Vector3 euler,
            Material material, Transform parent, bool collider = true)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localRotation = Quaternion.Euler(euler);
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().material = material;
            if (!collider) RemoveCollider(go);
            return go;
        }

        public GameObject Shape(PrimitiveType type, string name, Vector3 localPosition, Vector3 scale,
            Material material, Transform parent, bool collider = true)
        {
            return ShapeEuler(type, name, localPosition, scale, Vector3.zero, material, parent, collider);
        }

        public GameObject ShapeEuler(PrimitiveType type, string name, Vector3 localPosition, Vector3 scale,
            Vector3 euler, Material material, Transform parent, bool collider = true)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localRotation = Quaternion.Euler(euler);
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().material = material;
            if (!collider) RemoveCollider(go);
            return go;
        }

        public static void RemoveCollider(GameObject go)
        {
            var col = go.GetComponent<Collider>();
            if (col == null) return;
            // Сначала выключаем, чтобы бейк NavMesh в этом же кадре не увидел декоративный коллайдер.
            col.enabled = false;
            Destroy(col);
        }

        public void Reserve(float x, float z, float hx, float hz)
        {
            reserved.Add(new ReserveRect(x, z, hx, hz));
        }

        public void ReservePath(Vector3 from, Vector3 to, float width)
        {
            paths.Add(new PathSeg(new Vector3(from.x, 0f, from.z), new Vector3(to.x, 0f, to.z), width * 0.5f));
        }

        /// <summary>
        /// Точка находится на открытом воздухе и на земле: вне зарезервированных участков
        /// (дома, заводы, ангар, церковь, лагерь, парковка и т. п.) и вне пятен домов.
        /// Используется спавном зомби, чтобы они не появлялись на крышах и внутри построек.
        /// </summary>
        public bool IsOutdoorGround(Vector3 p, float margin = 0.6f)
        {
            float half = size * 0.5f - 4f;
            if (Mathf.Abs(p.x) > half || Mathf.Abs(p.z) > half) return false;

            foreach (var rect in reserved)
            {
                if (Mathf.Abs(p.x - rect.x) < rect.hx + margin &&
                    Mathf.Abs(p.z - rect.z) < rect.hz + margin) return false;
            }

            foreach (var site in houses)
            {
                Vector3 local = Quaternion.Euler(0f, -site.yaw, 0f) * (p - site.position);
                if (Mathf.Abs(local.x) < site.core.x + margin &&
                    Mathf.Abs(local.z) < site.core.y + margin) return false;
            }
            return true;
        }

        /// <summary>Проверка: свободно ли место от дорог, построек, полей, тропинок и лагеря.</summary>
        public bool IsFree(float x, float z, float clearance)
        {
            foreach (float line in WorldLayout.RoadLines)
            {
                if (Mathf.Abs(x - line) < WorldLayout.RoadHalfWidth + 3.4f + clearance) return false;
                if (Mathf.Abs(z - line) < WorldLayout.RoadHalfWidth + 3.4f + clearance) return false;
            }

            foreach (var rect in reserved)
            {
                if (Mathf.Abs(x - rect.x) < rect.hx + clearance &&
                    Mathf.Abs(z - rect.z) < rect.hz + clearance) return false;
            }

            foreach (var seg in paths)
            {
                if (WorldLayout.DistanceToSegment(x, z, seg.a, seg.b) < seg.half + clearance) return false;
            }

            if (Mathf.Abs(x) > size * 0.5f - 10f || Mathf.Abs(z) > size * 0.5f - 10f) return false;
            return true;
        }

        /// <summary>Плавная тропинка-лента по рельефу; автоматически резервирует коридор от деревьев и травы.</summary>
        public GameObject MakePath(Vector3 from, Vector3 to, float width, Material material, float bend = 0f,
            int samples = 10, bool reserve = true)
        {
            float groundFrom = Ground(from.x, from.z);
            float groundTo = Ground(to.x, to.z);
            from.y = groundFrom;
            to.y = groundTo;
            var path = PathMesh.Create(root, from, to, width, material, Mathf.RoundToInt((from.x * 3f + from.z * 7f) * 100f),
                Ground, bend, samples);
            if (reserve && path != null) ReservePath(from, to, width + 0.6f);
            return path;
        }

        // =====================================================================
        //  Дороги
        // =====================================================================

        private static bool NearIntersection(float t, float half)
        {
            foreach (float line in WorldLayout.RoadLines)
                if (Mathf.Abs(t - line) < half) return true;
            return false;
        }

        private void ForEachRoadGap(float skipHalf, System.Action<float, float> emit)
        {
            float half = size * 0.5f;
            float cursor = -half + 8f;
            foreach (float line in WorldLayout.RoadLines)
            {
                float end = line - skipHalf;
                if (end > cursor + 0.5f) emit(cursor, end);
                cursor = line + skipHalf;
            }
            float tail = half - 8f;
            if (tail > cursor + 0.5f) emit(cursor, tail);
        }

        private void Roads()
        {
            float half = size * 0.5f;
            float span = (half - 6f) * 2f;
            Material sidewalk = M.Colored(new Color(0.62f, 0.62f, 0.59f));
            Material curb = M.Colored(new Color(0.7f, 0.7f, 0.66f));

            foreach (float c in WorldLayout.RoadLines)
            {
                // Асфальт: чуть разная высота у взаимно перпендикулярных дорог, чтобы не мерцали перекрёстки.
                Prim("Road NS", new Vector3(c, 0.012f, 0f), new Vector3(WorldLayout.RoadHalfWidth * 2f, 0.026f, span), M.Asphalt, root, false);
                Prim("Road EW", new Vector3(0f, 0.016f, c), new Vector3(span, 0.03f, WorldLayout.RoadHalfWidth * 2f), M.Asphalt, root, false);

                for (int side = -1; side <= 1; side += 2)
                {
                    float edge = side;
                    ForEachRoadGap(6.1f, (a, b) =>
                    {
                        float zc = (a + b) * 0.5f;
                        float len = b - a;
                        // Вдоль дороги север-юг.
                        Prim("Curb NS", new Vector3(c + edge * 5.16f, 0.05f, zc), new Vector3(0.28f, 0.11f, len), curb, root, false);
                        Prim("Sidewalk NS", new Vector3(c + edge * 6.44f, 0.032f, zc), new Vector3(1.75f, 0.07f, len), sidewalk, root, false);
                        // Вдоль дороги запад-восток.
                        Prim("Curb EW", new Vector3(zc, 0.05f, c + edge * 5.16f), new Vector3(len, 0.11f, 0.28f), curb, root, false);
                        Prim("Sidewalk EW", new Vector3(zc, 0.032f, c + edge * 6.44f), new Vector3(len, 0.07f, 1.75f), sidewalk, root, false);
                    });
                }

                // Прерывистая осевая разметка.
                for (float t = -half + 16f; t <= half - 16f; t += 9.5f)
                {
                    if (NearIntersection(t, 9.5f)) continue;
                    Prim("LaneDash NS", new Vector3(c, 0.032f, t), new Vector3(0.17f, 0.012f, 3.2f), M.RoadMark, root, false);
                    Prim("LaneDash EW", new Vector3(t, 0.038f, c), new Vector3(3.2f, 0.012f, 0.17f), M.RoadMark, root, false);
                }
            }

            // Зебры и люки на центральных перекрёстках.
            foreach (float xi in WorldLayout.RoadLines)
            {
                foreach (float zi in WorldLayout.RoadLines)
                {
                    if (Mathf.Abs(xi) > 170f || Mathf.Abs(zi) > 170f) continue;

                    for (int i = -2; i <= 2; i++)
                    {
                        float off = i * 1.75f;
                        // Пешеходные переходы через дорогу север-юг (полосы поперёк неё).
                        Prim("Zebra NS", new Vector3(xi + off, 0.036f, zi - 7.4f), new Vector3(0.8f, 0.012f, 2.4f), M.RoadMark, root, false);
                        Prim("Zebra NS", new Vector3(xi + off, 0.036f, zi + 7.4f), new Vector3(0.8f, 0.012f, 2.4f), M.RoadMark, root, false);
                        // Через дорогу запад-восток.
                        Prim("Zebra EW", new Vector3(xi - 7.4f, 0.042f, zi + off), new Vector3(2.4f, 0.012f, 0.8f), M.RoadMark, root, false);
                        Prim("Zebra EW", new Vector3(xi + 7.4f, 0.042f, zi + off), new Vector3(2.4f, 0.012f, 0.8f), M.RoadMark, root, false);
                    }

                    Shape(PrimitiveType.Cylinder, "Manhole", new Vector3(xi + 1.8f, 0.035f, zi - 1.6f),
                        new Vector3(0.85f, 0.012f, 0.85f), M.DarkMetal, root, false);
                }
            }

            // Фонари вдоль дорог (свет через один, чтобы не перегружать сцену источниками).
            int lampIndex = 0;
            foreach (float c in WorldLayout.RoadLines)
            {
                for (float t = -half + 30f; t <= half - 30f; t += 85f)
                {
                    if (NearIntersection(t, 10f)) continue;
                    float side = ((lampIndex / 2) % 2 == 0) ? 1f : -1f;
                    Streetlight(new Vector3(c + side * 7.65f, 0f, t), (lampIndex % 2) == 0);
                    Streetlight(new Vector3(t, 0f, c - side * 7.65f), (lampIndex % 3) == 0);
                    lampIndex++;
                }
            }
        }

        private void Streetlight(Vector3 position, bool withLight)
        {
            var pole = new GameObject("Streetlight").transform;
            pole.SetParent(root, false);
            pole.position = new Vector3(position.x, Ground(position.x, position.z), position.z);

            Shape(PrimitiveType.Cylinder, "Pole", new Vector3(0f, 2.65f, 0f),
                new Vector3(0.13f, 2.65f, 0.13f), M.DarkMetal, pole, true);
            Shape(PrimitiveType.Cylinder, "PoleBase", new Vector3(0f, 0.25f, 0f),
                new Vector3(0.34f, 0.25f, 0.34f), M.Concrete, pole, false);
            Prim("Arm", new Vector3(0f, 5.28f, 0f), new Vector3(1.25f, 0.1f, 0.1f), M.DarkMetal, pole, false);
            Prim("LampHead", new Vector3(0.6f, 5.2f, 0f), new Vector3(0.52f, 0.12f, 0.3f), M.DarkMetal, pole, false);
            Prim("LampGlow", new Vector3(0.6f, 5.12f, 0f), new Vector3(0.4f, 0.05f, 0.22f), M.Lamp, pole, false);

            if (withLight)
            {
                var lightGo = new GameObject("Light");
                lightGo.transform.SetParent(pole, false);
                lightGo.transform.localPosition = new Vector3(0.6f, 5.0f, 0f);
                var point = lightGo.AddComponent<Light>();
                point.type = LightType.Point;
                point.color = new Color(1f, 0.82f, 0.55f);
                point.intensity = 2.1f;
                point.range = 17f;
                point.shadows = LightShadows.None;
            }
        }

        // =====================================================================
        //  Кварталы
        // =====================================================================

        private int fieldIndex;
        private int factoryIndex;

        private void Blocks()
        {
            for (int gx = -3; gx <= 2; gx++)
            {
                for (int gz = -3; gz <= 2; gz++)
                {
                    Vector3 center = WorldLayout.BlockCenter(gx, gz);
                    BlockKind kind = WorldLayout.KindOf(gx, gz);

                    // Квартал сразу через дорогу от лагеря отдан под ангар-автомастерскую.
                    if (gx == 0 && gz == -1)
                    {
                        HangarBuilder.Build(this, center);
                        continue;
                    }

                    if (kind == BlockKind.Residential)
                    {
                        ResidentialBlock(gx, gz, center.x, center.z);
                    }
                    else if (kind == BlockKind.Field)
                    {
                        BuildField(center, fieldIndex++);
                    }
                    else if (kind == BlockKind.Industrial)
                    {
                        FactoryBuilder.Build(this, center, factoryIndex++);
                    }
                    else if (kind == BlockKind.Landmark)
                    {
                        if (gx == -3 && gz == -3) LandmarksBuilder.Church(this, center);
                        else LandmarksBuilder.WaterTower(this, center);
                    }
                }
            }

            // Лесные избушки в глубине лесных кварталов.
            for (int i = 0; i < WorldLayout.CabinSites.Length; i++)
                BuildCabin(WorldLayout.CabinSites[i], i);
        }

        private void ResidentialBlock(int gx, int gz, float cx, float cz)
        {
            bool skipped = false;
            foreach (int lx in new[] { -1, 1 })
            {
                foreach (int lz in new[] { -1, 1 })
                {
                    // В одном из четырёх участков иногда остаётся пустырь-сквер.
                    if (!skipped && Random.value < 0.16f)
                    {
                        skipped = true;
                        float px = cx + lx * 19f;
                        float pz = cz + lz * 19f;
                        PocketPark(new Vector3(px, 0f, pz));
                        continue;
                    }

                    Vector3 lot = new Vector3(cx + lx * 19f + Game.Rand(-1.2f, 1.2f), 0f, cz + lz * 19f + Game.Rand(-1.2f, 1.2f));
                    int roll = Random.Range(0, 100);
                    int style = roll < 24 ? 0 : roll < 46 ? 1 : roll < 64 ? 2 : roll < 80 ? 3 : 4;

                    bool faceZ = ((gx + gz + lx + lz) & 1) == 0;
                    float yaw = faceZ ? (lz > 0 ? 0f : 180f) : (lx > 0 ? 90f : 270f);
                    Vector3 roadPoint = faceZ
                        ? new Vector3(lot.x, 0f, cz + lz * 40f)
                        : new Vector3(cx + lx * 40f, 0f, lot.z);

                    HouseBuilder.Build(this, lot, yaw, style);

                    Vector2 he = HouseBuilder.HalfExtents(style);
                    bool rotated = Mathf.Abs(Mathf.DeltaAngle(yaw, 90f)) < 1f || Mathf.Abs(Mathf.DeltaAngle(yaw, 270f)) < 1f;
                    Reserve(lot.x, lot.z, (rotated ? he.y : he.x) + 1.4f, (rotated ? he.x : he.y) + 1.4f);

                    // Дорожка от крыльца до тротуара.
                    Vector3 forward = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
                    Vector3 entrance = lot + forward * EntranceDistance(style);
                    Vector3 toRoad = roadPoint - entrance;
                    toRoad.y = 0f;
                    float dist = toRoad.magnitude;
                    if (dist > 3f)
                    {
                        Vector3 dir = toRoad / dist;
                        Vector3 pathEnd = roadPoint - dir * (WorldLayout.RoadHalfWidth + 2.4f);
                        if ((pathEnd - entrance).magnitude > 1.2f)
                        {
                            Material pathMat = Random.value < 0.35f
                                ? M.Colored(new Color(0.5f, 0.47f, 0.4f))
                                : M.Dirt;
                            MakePath(entrance, pathEnd, Game.Rand(2.3f, 2.9f), pathMat, Game.Rand(-2.4f, 2.4f), 9);
                            if (Random.value < 0.55f) Mailbox(pathEnd, pathEnd - dir * 2.2f);
                        }
                    }
                }
            }
        }

        public static float EntranceDistance(int style)
        {
            switch (style)
            {
                case 0: return 4.3f + 1.7f + 0.55f;
                case 1: return 5.0f + 1.8f + 0.55f;
                case 2: return 4.5f + 1.55f + 0.55f;
                case 3: return 5.0f + 1.8f + 0.55f;
                case 4: return 4.6f + 1.9f + 0.55f;
                default: return 3.5f + 1.45f + 0.55f;
            }
        }

        private void Mailbox(Vector3 position, Vector3 towardHouse)
        {
            Vector3 dir = towardHouse - position;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) return;
            float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;

            var mb = new GameObject("Mailbox").transform;
            mb.SetParent(root, false);
            mb.position = new Vector3(position.x, Ground(position.x, position.z), position.z);
            mb.rotation = Quaternion.Euler(0f, yaw, 0f);

            Prim("Post", new Vector3(0f, 0.55f, 0f), new Vector3(0.12f, 1.1f, 0.12f), M.Wood, mb, true);
            Prim("Box", new Vector3(0f, 1.2f, 0f), new Vector3(0.42f, 0.3f, 0.62f), M.Colored(new Color(0.55f, 0.22f, 0.18f)), mb, false);
            Prim("Flag", new Vector3(0.24f, 1.32f, 0.1f), new Vector3(0.04f, 0.26f, 0.14f), M.Colored(new Color(0.9f, 0.82f, 0.4f)), mb, false);
        }

        private void PocketPark(Vector3 center)
        {
            Reserve(center.x, center.z, 11f, 11f);
            float yaw = Random.Range(0f, 360f);
            var bench = new GameObject("ParkBench").transform;
            bench.SetParent(root, false);
            bench.position = new Vector3(center.x, Ground(center.x, center.z), center.z);
            bench.rotation = Quaternion.Euler(0f, yaw, 0f);
            Prim("Seat", new Vector3(0f, 0.48f, 0f), new Vector3(2.1f, 0.1f, 0.56f), M.Wood, bench, true);
            Prim("Back", new Vector3(0f, 0.82f, -0.27f), new Vector3(2.1f, 0.5f, 0.1f), M.Wood, bench, true);
            Prim("LegL", new Vector3(-0.85f, 0.25f, 0f), new Vector3(0.14f, 0.5f, 0.5f), M.DarkMetal, bench, false);
            Prim("LegR", new Vector3(0.85f, 0.25f, 0f), new Vector3(0.14f, 0.5f, 0.5f), M.DarkMetal, bench, false);

            // Клумба и маленький фонтан-чаша.
            Shape(PrimitiveType.Cylinder, "Planter", new Vector3(0f, 0.2f, 2.6f), new Vector3(2.4f, 0.2f, 2.4f), M.Concrete, bench, false);
            for (int i = 0; i < 7; i++)
            {
                float a = i * Mathf.PI * 2f / 7f;
                Shape(PrimitiveType.Sphere, "Bloom", new Vector3(Mathf.Cos(a) * 0.8f, 0.52f, 2.6f + Mathf.Sin(a) * 0.8f),
                    new Vector3(0.36f, 0.34f, 0.36f), i % 2 == 0 ? M.Flower : M.BushFlower, bench, false);
            }
            // Пара лип вокруг скамейки (в резерве, поэтому Vegetation их не тронет).
            for (int i = 0; i < 2; i++)
            {
                float a = yaw * Mathf.Deg2Rad + (i == 0 ? 2.1f : -2.1f);
                float tx = center.x + Mathf.Sin(a) * 7.5f;
                float tz = center.z + Mathf.Cos(a) * 7.5f;
                BuildTree(new Vector3(tx, Ground(tx, tz), tz), root, true, 1);
            }
        }

        // =====================================================================
        //  Лесные избушки
        // =====================================================================

        private void BuildCabin(Vector3 site, int index)
        {
            // Все избушки стоят у восточной дороги квартала и смотрят на восток (+X).
            float yaw = 90f;
            Vector3 lot = new Vector3(site.x, 0f, site.z);
            HouseBuilder.Build(this, lot, yaw, 5);
            Reserve(lot.x + 0.5f, lot.z, 7.4f, 7.0f);

            Vector3 entrance = lot + new Vector3(EntranceDistance(5), 0f, 0f);
            // Ближайшая дорога справа по оси +X (для всех сайтов это дорога на x = 0, 80, 240 или -160).
            float roadX = Mathf.Round((site.x + 24f) / 80f) * 80f;
            Vector3 end = new Vector3(roadX - (WorldLayout.RoadHalfWidth + 2.4f), 0f, site.z);
            if (Mathf.Abs(end.x - entrance.x) < 1.2f)
            {
                // На всякий случай: если сайт оказался вплотную к дороге, ведём тропинку к южной дороге квартала.
                float roadZ = Mathf.Round((site.z + 24f) / 80f) * 80f;
                Vector3 c = lot + new Vector3(0f, 0f, 0f);
                MakePath(c + new Vector3(0f, 0f, 6.5f), new Vector3(c.x, 0f, roadZ - 7.4f), 2.3f, M.Dirt, 1.2f, 8);
            }
            else
            {
                MakePath(entrance, end, 2.3f, M.Dirt, Game.Rand(-1.2f, 1.2f), 7);
            }
            if (Random.value < 0.8f) Mailbox(end, entrance);
        }

        // =====================================================================
        //  Лагерь
        // =====================================================================

        private void Camp()
        {
            var camp = new GameObject("Camp").transform;
            camp.SetParent(root, false);
            float cy = Ground(WorldLayout.Camp.x, WorldLayout.Camp.z);
            camp.position = new Vector3(WorldLayout.Camp.x, cy, WorldLayout.Camp.z);
            CampBuilder.Build(this, camp);

            Reserve(WorldLayout.Camp.x, WorldLayout.Camp.z, 15f, 14f);

            // Тропинка от лагеря к дороге на востоке (вдоль z = -40).
            Vector3 from = WorldLayout.CampPathStart;
            Vector3 to = new Vector3(WorldLayout.CampPathEnd.x, 0f, WorldLayout.CampPathEnd.z);
            // PathMesh сам берёт высоту террейна; on flat corridor 0.
            MakePath(from, to, 3.0f, M.Dirt, 0.8f, 12);
        }

        // =====================================================================
        //  Трава и общий скудный лут
        // =====================================================================

        private int grassCount;

        private void Grass()
        {
            // ---- 1. Маска занятых клеток (шаг 1 м): дороги, дома, поля, заводы, лагерь, тропинки.
            int res = Mathf.CeilToInt(size) + 4;
            float origin = -res * 0.5f;
            var blocked = new bool[res * res];

            bool[] nearRoad = new bool[res];
            for (int i = 0; i < res; i++)
            {
                float v = origin + i;
                foreach (float line in WorldLayout.RoadLines)
                    if (Mathf.Abs(v - line) < WorldLayout.RoadHalfWidth + 4.0f) { nearRoad[i] = true; break; }
            }
            for (int i = 0; i < res; i++)
            {
                int row = i * res;
                if (nearRoad[i])
                {
                    for (int j = 0; j < res; j++) blocked[row + j] = true;
                }
                else
                {
                    for (int j = 0; j < res; j++) if (nearRoad[j]) blocked[row + j] = true;
                }
            }

            foreach (var rect in reserved)
            {
                // Лагерь не исключаем: трава нужна прямо у костра, где начинается игра.
                // Вместо этого вырезаем только пятна под палатками и костром (ниже).
                if (Mathf.Abs(rect.x - WorldLayout.Camp.x) < 0.01f && Mathf.Abs(rect.z - WorldLayout.Camp.z) < 0.01f && rect.hx > 14f) continue;

                int i0 = Mathf.Max(0, Mathf.FloorToInt(rect.x - rect.hx - 0.15f - origin));
                int i1 = Mathf.Min(res - 1, Mathf.CeilToInt(rect.x + rect.hx + 0.15f - origin));
                int j0 = Mathf.Max(0, Mathf.FloorToInt(rect.z - rect.hz - 0.15f - origin));
                int j1 = Mathf.Min(res - 1, Mathf.CeilToInt(rect.z + rect.hz + 0.15f - origin));
                for (int i = i0; i <= i1; i++)
                {
                    int row = i * res;
                    for (int j = j0; j <= j1; j++) blocked[row + j] = true;
                }
            }

            // Пятна в лагере без травы: три палатки и костровище.
            float[] clearX = { -1.8f, 7.4f, -8.8f, 0f };
            float[] clearZ = { -9.2f, -8.0f, -7.0f, -1.7f };
            float[] clearR = { 3.1f, 2.7f, 2.7f, 1.9f };
            for (int c = 0; c < clearX.Length; c++)
            {
                float cx = WorldLayout.Camp.x + clearX[c];
                float cz = WorldLayout.Camp.z + clearZ[c];
                float cr = clearR[c];
                int i0 = Mathf.Max(0, Mathf.FloorToInt(cx - cr - origin));
                int i1 = Mathf.Min(res - 1, Mathf.CeilToInt(cx + cr - origin));
                int j0 = Mathf.Max(0, Mathf.FloorToInt(cz - cr - origin));
                int j1 = Mathf.Min(res - 1, Mathf.CeilToInt(cz + cr - origin));
                for (int i = i0; i <= i1; i++)
                {
                    float dx = origin + i - cx;
                    int row = i * res;
                    for (int j = j0; j <= j1; j++)
                    {
                        float dz = origin + j - cz;
                        if (dx * dx + dz * dz < cr * cr) blocked[row + j] = true;
                    }
                }
            }

            foreach (var seg in paths)
            {
                float pad = seg.half + 0.3f;
                int i0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(seg.a.x, seg.b.x) - pad - origin));
                int i1 = Mathf.Min(res - 1, Mathf.CeilToInt(Mathf.Max(seg.a.x, seg.b.x) + pad - origin));
                int j0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(seg.a.z, seg.b.z) - pad - origin));
                int j1 = Mathf.Min(res - 1, Mathf.CeilToInt(Mathf.Max(seg.a.z, seg.b.z) + pad - origin));
                for (int i = i0; i <= i1; i++)
                {
                    float wx = origin + i;
                    int row = i * res;
                    for (int j = j0; j <= j1; j++)
                    {
                        float wz = origin + j;
                        if (WorldLayout.DistanceToSegment(wx, wz, seg.a, seg.b) < pad) blocked[row + j] = true;
                    }
                }
            }

            // ---- 2. Зоны повышенной густоты: лагерь, центр города, достопримечательности, избушки.
            float[] hotX = { WorldLayout.Camp.x, 0f, -200f, 200f, 120f, 200f, -96f, 64f, 224f, -176f };
            float[] hotZ = { WorldLayout.Camp.z, 0f, -200f, -40f, 200f, 200f, 40f, -200f, -120f, 200f };
            float[] hotR = { 70f, 125f, 52f, 52f, 52f, 42f, 34f, 34f, 34f, 34f };

            var rng = new System.Random(918273);
            float half = size * 0.5f - 6f;

            var renderer = gameObject.GetComponent<GrassRenderer>();
            if (renderer == null) renderer = gameObject.AddComponent<GrassRenderer>();
            renderer.Begin(56f);
            grassCount = 0;

            // ---- 3. Основной проход: одна ячейка сетки 1×1 м — один пучок с джиттером.
            for (int i = 0; i < res; i++)
            {
                float wx = origin + i;
                if (Mathf.Abs(wx) > half) continue;
                int row = i * res;
                for (int j = 0; j < res; j++)
                {
                    if (blocked[row + j]) continue;
                    float wz = origin + j;
                    if (Mathf.Abs(wz) > half) continue;

                    int hot = HotZone(wx, wz, hotX, hotZ, hotR);
                    double keep = hot == 0 ? 0.95 : hot == 1 ? 0.78 : 0.24;
                    if (rng.NextDouble() > keep) continue;

                    SpawnTuft(renderer, rng, wx, wz, hot);
                    grassCount++;

                    // Рядом с лагерем добавляем ещё пучки на ячейку — там игрок начинает игру.
                    if (hot == 0 && rng.NextDouble() < 0.75)
                    {
                        SpawnTuft(renderer, rng, wx, wz, hot);
                        grassCount++;
                        if (rng.NextDouble() < 0.55)
                        {
                            SpawnTuft(renderer, rng, wx, wz, hot);
                            grassCount++;
                        }
                    }
                }
            }

            renderer.End(M);
        }

        private static int HotZone(float x, float z, float[] hotX, float[] hotZ, float[] hotR)
        {
            for (int i = 0; i < hotX.Length; i++)
            {
                float dx = x - hotX[i], dz = z - hotZ[i];
                if (dx * dx + dz * dz < hotR[i] * hotR[i]) return i == 0 ? 0 : 1;
            }
            return -1;
        }

        private void SpawnTuft(GrassRenderer renderer, System.Random rng, float wx, float wz, int hot)
        {
            float x = wx + ((float)rng.NextDouble() - 0.5f) * 0.95f;
            float z = wz + ((float)rng.NextDouble() - 0.5f) * 0.95f;

            double r = rng.NextDouble();
            int shade = r < 0.42 ? 0 : r < 0.78 ? 1 : 2;

            float sx = 0.85f + (float)rng.NextDouble() * 0.5f;
            float sy = 0.62f + (float)rng.NextDouble() * 0.44f;
            float sz = 0.85f + (float)rng.NextDouble() * 0.5f;
            if (hot < 0)
            {
                // Вдали пучки чуть крупнее — плотность взгляда сохраняется при меньшем числе инстансов.
                sx *= 1.32f;
                sz *= 1.32f;
                sy *= 1.1f;
            }
            else if (hot == 0)
            {
                sy *= 1.06f;
            }

            float y = Ground(x, z) - 0.03f;
            Matrix4x4 m = Matrix4x4.TRS(new Vector3(x, y, z),
                Quaternion.Euler(0f, (float)rng.NextDouble() * 360f, 0f), new Vector3(sx, sy, sz));
            renderer.Add(shade, m);
        }

        private void SparseWorldLoot()
        {
            float half = size * 0.5f - 20f;

            // Обочины: в основном патроны и лом, оружие — большая редкость.
            for (int i = 0; i < 26; i++)
            {
                float line = WorldLayout.RoadLines[Random.Range(0, WorldLayout.RoadLines.Length)];
                float along = Random.Range(-half, half);
                if (NearIntersection(along, 11f)) continue;
                float side = Random.value < 0.5f ? -1f : 1f;
                float off = Random.Range(7.6f, 9.4f);
                Vector3 p = Random.value < 0.5f
                    ? new Vector3(line + side * off, 0.06f, along)
                    : new Vector3(along, 0.06f, line + side * off);

                // Не кладём лут под домом на колёсах и на подъезде к ангару.
                if (Mathf.Abs(p.x - WorldLayout.RvParking.x) < WorldLayout.RvReserveHalfX + 0.65f &&
                    Mathf.Abs(p.z - WorldLayout.RvParking.z) < WorldLayout.RvReserveHalfZ + 0.4f) continue;
                if (p.x > 4f && p.x < 30f && Mathf.Abs(p.z - WorldLayout.Hangar.z) < 6.5f) continue;

                float roll = Random.value;
                if (roll < 0.52f)
                {
                    WeaponDef def = WeaponDatabase.RandomWeapon();
                    WeaponPickup.Create(p, def, true, Mathf.Max(6, def.ammoPerPickup / 3));
                }
                else if (roll < 0.78f)
                {
                    ScrapPickup.Create(p, Random.Range(8, 16));
                }
                else if (roll < 0.84f)
                {
                    WeaponPickup.Create(p, WeaponDatabase.RandomWeapon());
                }
            }

            // Тайники в глуши: лом, иногда патроны, изредка оружие.
            for (int i = 0; i < 46; i++)
            {
                float x = Random.Range(-half, half);
                float z = Random.Range(-half, half);
                if (!IsFree(x, z, 1.2f)) continue;
                Vector3 p = new Vector3(x, Ground(x, z) + 0.02f, z);
                float roll = Random.value;
                if (roll < 0.42f) ScrapPickup.Create(p, Random.Range(9, 19));
                else if (roll < 0.6f)
                {
                    WeaponDef def = WeaponDatabase.RandomWeapon();
                    WeaponPickup.Create(p, def, true, Mathf.Max(6, def.ammoPerPickup / 3));
                }
                else if (roll < 0.65f) WeaponPickup.Create(p, WeaponDatabase.RandomWeapon());
            }
        }
    }

    /// <summary>Атмосфера мира. В бесконечном режиме царит ночь: так заметнее жёлтые глаза зомби и огонь лагеря.</summary>
    public class EnvironmentCycle : MonoBehaviour
    {
        private Light sun;
        private float night;
        private float targetNight;

        public void SetNight(bool value)
        {
            targetNight = value ? 1f : 0f;
        }

        public void SetNightInstant(bool value)
        {
            targetNight = value ? 1f : 0f;
            night = targetNight;
            Apply();
        }

        private void Start()
        {
            var sunGo = new GameObject("Sun");
            sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.7f;
            RenderSettings.sun = sun;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            Apply();
        }

        private void Update()
        {
            if (Mathf.Approximately(night, targetNight)) return;
            night = Mathf.MoveTowards(night, targetNight, Time.deltaTime / 12f);
            Apply();
        }

        private void Apply()
        {
            if (sun == null)
            {
                // Start() создаёт солнце; если ночь включили раньше, параметры применятся в Start/Update.
                return;
            }

            sun.intensity = Mathf.Lerp(1.3f, 0.12f, night);
            sun.color = Color.Lerp(new Color(1f, 0.96f, 0.87f), new Color(0.55f, 0.65f, 1f), night);
            sun.transform.rotation = Quaternion.Euler(Mathf.Lerp(55f, 8f, night), -35f, 0f);

            RenderSettings.ambientLight = Color.Lerp(
                new Color(0.45f, 0.5f, 0.55f), new Color(0.06f, 0.08f, 0.15f), night);
            RenderSettings.fogColor = Color.Lerp(
                new Color(0.66f, 0.76f, 0.82f), new Color(0.035f, 0.045f, 0.09f), night);
            RenderSettings.fogDensity = Mathf.Lerp(0.0012f, 0.006f, night);
        }
    }
}
