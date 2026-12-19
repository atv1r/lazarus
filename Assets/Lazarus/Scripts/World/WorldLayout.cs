using UnityEngine;

namespace Lazarus
{
    public enum BlockKind { Residential, Field, Forest, Landmark, Industrial }

    /// <summary>Единая планировка мира: дороги, кварталы, лагерь, лесные избушки. Используется террейном и генератором.</summary>
    public static class WorldLayout
    {
        public const float BlockSize = 80f;
        public const float RoadHalfWidth = 5f;

        // Дороги идут через каждые 80 м; кварталы — между ними (6×6).
        public static readonly float[] RoadLines = { -240f, -160f, -80f, 0f, 80f, 160f, 240f };

        // Лагерь в лесу, юго-западнее центра.
        public static readonly Vector3 Camp = new Vector3(-40f, 0f, -40f);
        public static readonly Vector3 Spawn = new Vector3(-40f, 0.25f, -35.2f);
        public const float SpawnYaw = 180f; // смотрим на палатку
        public static readonly Vector3 CampPathStart = new Vector3(-33f, 0f, -40f);
        public static readonly Vector3 CampPathEnd = new Vector3(-7f, 0f, -40f);

        // Три ларька лагеря стоят полукругом вокруг костра (радиус 9 м), фасадами к огню.
        // Порядок по дуге (слева направо, если смотреть от костра): мастерская модификаций → гардероб → торговец.
        // Координаты локальные для лагеря (костёр в (0, 0, 0)).
        public static readonly Vector3 CampTraderStall = new Vector3(-2.329f, 0f, 8.693f);
        public const float CampTraderStallYaw = 165f;
        public static readonly Vector3 CampClothingStall = new Vector3(-7.794f, 0f, 4.5f);
        public const float CampClothingStallYaw = 120f;
        public static readonly Vector3 CampModStall = new Vector3(-8.863f, 0f, -1.563f);
        public const float CampModStallYaw = 80f;
        // Кейс-рулетка — между ларьком с оружием (мастерская модификаций) и гардеробом,
        // на той же дуге радиуса 9 м, левее гардероба; передней панелью к костру.
        public static readonly Vector3 CampLootCase = new Vector3(-8.863f, 0f, 1.563f);
        public const float CampLootCaseYaw = 100f;

        // Дом на колёсах стоит у дороги севернее тропинки к лагерю (вся площадка в ровном коридоре дороги).
        public static readonly Vector3 RvParking = new Vector3(-7.7f, 0f, -29.5f);
        public const float RvParkingYaw = 0f;
        public const float RvReserveHalfX = 3.35f;
        public const float RvReserveHalfZ = 6.2f;

        // Ангар-автомастерская в квартале сразу через дорогу от лагеря; ворота смотрят на запад (к дороге x = 0).
        public static readonly Vector3 Hangar = new Vector3(40f, 0f, -40f);
        public const float HangarYaw = 270f;

        // Лесные избушки: по одной в каждом лесном квартале (кроме лагерного), у восточной дороги квартала.
        public static readonly Vector3[] CabinSites =
        {
            new Vector3(-96f, 0f, 40f),
            new Vector3(64f, 0f, -200f),
            new Vector3(224f, 0f, -120f),
            new Vector3(-176f, 0f, 200f)
        };

        public static BlockKind KindOf(int gx, int gz)
        {
            if ((gx == -3 && gz == -3) || (gx == 2 && gz == 2)) return BlockKind.Landmark;     // церковь, водонапорная башня
            if ((gx == 2 && gz == -1) || (gx == 1 && gz == 2)) return BlockKind.Industrial;   // заводы
            if ((gx == -1 && gz == -1) || (gx == -2 && gz == 0) || (gx == 0 && gz == -3) ||
                (gx == 2 && gz == -2) || (gx == -3 && gz == 2)) return BlockKind.Forest;      // леса (в одном из них лагерь)
            if ((gx == 2 && gz == -3) || (gx == -2 && gz == -2) || (gx == -3 && gz == -1) ||
                (gx == -1 && gz == 1) || (gx == -1 && gz == 2) || (gx == 1 && gz == 0)) return BlockKind.Field;
            return BlockKind.Residential;
        }

        public static Vector3 BlockCenter(int gx, int gz)
        {
            return new Vector3(gx * BlockSize + BlockSize * 0.5f, 0f, gz * BlockSize + BlockSize * 0.5f);
        }

        public static bool InGrid(float x, float z)
        {
            return x >= -240f && x < 240f && z >= -240f && z < 240f;
        }

        public static float DistanceToSegment(float px, float pz, Vector3 a, Vector3 b)
        {
            float dx = b.x - a.x;
            float dz = b.z - a.z;
            float lenSq = dx * dx + dz * dz;
            if (lenSq < 0.0001f) return Mathf.Sqrt((px - a.x) * (px - a.x) + (pz - a.z) * (pz - a.z));

            float t = Mathf.Clamp01(((px - a.x) * dx + (pz - a.z) * dz) / lenSq);
            float cx = a.x + dx * t;
            float cz = a.z + dz * t;
            return Mathf.Sqrt((px - cx) * (px - cx) + (pz - cz) * (pz - cz));
        }
    }
}
