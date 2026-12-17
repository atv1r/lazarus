using System.Collections.Generic;
using UnityEngine;

namespace Lazarus
{
    public enum WeaponKind { Melee, Hitscan, Explosive }
    public enum Rarity { Common, Uncommon, Rare, Epic, Legendary }

    [System.Serializable]
    public class WeaponDef
    {
        public string id;
        public string displayName;
        public WeaponKind kind;
        public Rarity rarity;
        public string category; // melee, pistol, smg, rifle, shotgun, sniper, lmg, launcher, special
        public bool piercing;

        public int damage;
        public int pellets = 1;
        public float fireInterval = 0.2f;
        public int magazine;
        public int startReserve;
        public int ammoPerPickup = 30;
        public float reloadTime = 1.6f;
        public float spread = 0.01f;
        public float range = 100f;
        public bool automatic;
        public float explosionRadius;

        public WeaponDef(string id, string name, WeaponKind kind, Rarity rarity, int damage,
            float interval, int magazine, int reserve, float reload, float spread, float range,
            bool automatic = false, int pellets = 1, int ammoPickup = 30, float explosionRadius = 0f,
            string category = "rifle", bool piercing = false)
        {
            this.id = id;
            displayName = name;
            this.kind = kind;
            this.rarity = rarity;
            this.category = category;
            this.piercing = piercing;
            this.damage = damage;
            fireInterval = interval;
            this.magazine = magazine;
            startReserve = reserve;
            reloadTime = reload;
            this.spread = spread;
            this.range = range;
            this.automatic = automatic;
            this.pellets = pellets;
            ammoPerPickup = ammoPickup;
            this.explosionRadius = explosionRadius;
        }
    }

    public static class WeaponDatabase
    {
        private static readonly List<WeaponDef> Defs = new List<WeaponDef>
        {
            // ======================== ОБЫЧНОЕ ========================
            new WeaponDef("machete", "Мачете", WeaponKind.Melee, Rarity.Common,
                55, 0.45f, 0, 0, 0f, 0f, 2.8f, false, 1, 0, 0f, "melee"),
            new WeaponDef("crowbar", "Лом", WeaponKind.Melee, Rarity.Common,
                68, 0.62f, 0, 0, 0f, 0f, 3.0f, false, 1, 0, 0f, "melee"),
            new WeaponDef("pistol", "Пистолет P9", WeaponKind.Hitscan, Rarity.Common,
                26, 0.22f, 12, 36, 1.4f, 0.006f, 100f, false, 1, 36, 0f, "pistol"),
            new WeaponDef("m1911", "Пистолет M1911", WeaponKind.Hitscan, Rarity.Common,
                34, 0.27f, 7, 35, 1.5f, 0.005f, 100f, false, 1, 35, 0f, "pistol"),
            new WeaponDef("revolver", "Револьвер R6", WeaponKind.Hitscan, Rarity.Common,
                48, 0.45f, 6, 30, 2.0f, 0.007f, 115f, false, 1, 30, 0f, "pistol"),
            new WeaponDef("sawedoff", "Обрез", WeaponKind.Hitscan, Rarity.Common,
                12, 0.95f, 2, 16, 1.9f, 0.075f, 28f, false, 8, 16, 0f, "shotgun"),
            new WeaponDef("mac10", "MAC-10", WeaponKind.Hitscan, Rarity.Common,
                13, 0.065f, 24, 96, 1.6f, 0.02f, 65f, true, 1, 72, 0f, "smg"),

            // ======================== НЕОБЫЧНОЕ ========================
            new WeaponDef("smg", "Пистолет-пулемёт Vector", WeaponKind.Hitscan, Rarity.Uncommon,
                17, 0.085f, 30, 120, 1.8f, 0.012f, 90f, true, 1, 90, 0f, "smg"),
            new WeaponDef("mp5", "Пистолет-пулемёт MP5", WeaponKind.Hitscan, Rarity.Uncommon,
                19, 0.08f, 30, 120, 1.8f, 0.011f, 95f, true, 1, 90, 0f, "smg"),
            new WeaponDef("uzi", "Узи", WeaponKind.Hitscan, Rarity.Uncommon,
                15, 0.075f, 32, 128, 1.7f, 0.018f, 70f, true, 1, 96, 0f, "smg"),
            new WeaponDef("shotgun", "Дробовик M870", WeaponKind.Hitscan, Rarity.Uncommon,
                14, 0.85f, 6, 36, 2.4f, 0.055f, 45f, false, 8, 30, 0f, "shotgun"),
            new WeaponDef("crossbow", "Арбалет", WeaponKind.Hitscan, Rarity.Uncommon,
                70, 1f, 1, 20, 2f, 0.002f, 150f, false, 1, 20, 0f, "special"),
            new WeaponDef("glock18", "Glock 18", WeaponKind.Hitscan, Rarity.Uncommon,
                18, 0.07f, 19, 76, 1.5f, 0.011f, 85f, true, 1, 57, 0f, "pistol"),
            new WeaponDef("katana", "Катана", WeaponKind.Melee, Rarity.Uncommon,
                90, 0.55f, 0, 0, 0f, 0f, 3.2f, false, 1, 0, 0f, "melee"),
            new WeaponDef("m1carbine", "Карабин M1", WeaponKind.Hitscan, Rarity.Uncommon,
                38, 0.28f, 8, 48, 1.9f, 0.008f, 130f, false, 1, 48, 0f, "rifle"),

            // ======================== РЕДКОЕ ========================
            new WeaponDef("ak", "Автомат AK-47", WeaponKind.Hitscan, Rarity.Rare,
                30, 0.105f, 30, 150, 2.1f, 0.014f, 120f, true, 1, 120, 0f, "rifle"),
            new WeaponDef("m4", "Карабин M4A1", WeaponKind.Hitscan, Rarity.Rare,
                27, 0.095f, 30, 150, 2f, 0.01f, 120f, true, 1, 120, 0f, "rifle"),
            new WeaponDef("deagle", "Desert Eagle", WeaponKind.Hitscan, Rarity.Rare,
                52, 0.32f, 8, 40, 1.9f, 0.01f, 110f, false, 1, 40, 0f, "pistol"),
            new WeaponDef("sks", "Карабин СКС", WeaponKind.Hitscan, Rarity.Rare,
                46, 0.28f, 10, 60, 2.2f, 0.007f, 140f, false, 1, 60, 0f, "rifle"),
            new WeaponDef("ump45", "Пистолет-пулемёт UMP-45", WeaponKind.Hitscan, Rarity.Rare,
                25, 0.11f, 25, 125, 1.9f, 0.013f, 90f, true, 1, 75, 0f, "smg"),
            new WeaponDef("p90", "Пистолет-пулемёт P90", WeaponKind.Hitscan, Rarity.Rare,
                21, 0.07f, 50, 200, 2.3f, 0.014f, 95f, true, 1, 150, 0f, "smg"),
            new WeaponDef("benelli", "Дробовик Benelli M4", WeaponKind.Hitscan, Rarity.Rare,
                15, 0.48f, 7, 42, 2.5f, 0.055f, 46f, false, 8, 35, 0f, "shotgun"),
            new WeaponDef("winchester", "Винчестер 1894", WeaponKind.Hitscan, Rarity.Rare,
                62, 0.55f, 8, 48, 2.4f, 0.004f, 160f, false, 1, 40, 0f, "rifle"),
            new WeaponDef("fireaxe", "Пожарный топор", WeaponKind.Melee, Rarity.Rare,
                112, 0.72f, 0, 0, 0f, 0f, 3.1f, false, 1, 0, 0f, "melee"),

            // ======================== ЭПИЧЕСКОЕ ========================
            new WeaponDef("sniper", "Снайперская M24", WeaponKind.Hitscan, Rarity.Epic,
                110, 1.25f, 5, 25, 2.8f, 0.001f, 300f, false, 1, 25, 0f, "sniper"),
            new WeaponDef("spas", "Дробовик SPAS-12", WeaponKind.Hitscan, Rarity.Epic,
                12, 0.65f, 8, 48, 2.6f, 0.06f, 40f, true, 10, 48, 0f, "shotgun"),
            new WeaponDef("lmg", "Пулемёт M249", WeaponKind.Hitscan, Rarity.Epic,
                26, 0.075f, 100, 300, 3.6f, 0.02f, 150f, true, 1, 200, 0f, "lmg"),
            new WeaponDef("gl", "Гранатомёт M203", WeaponKind.Explosive, Rarity.Epic,
                90, 1.1f, 1, 12, 2.4f, 0.002f, 100f, false, 1, 12, 7f, "launcher"),
            new WeaponDef("scar", "Штурмовая винтовка SCAR-H", WeaponKind.Hitscan, Rarity.Epic,
                36, 0.1f, 20, 120, 2.2f, 0.012f, 140f, true, 1, 100, 0f, "rifle"),
            new WeaponDef("asval", "Винтовка АС «Вал»", WeaponKind.Hitscan, Rarity.Epic,
                34, 0.085f, 20, 100, 2f, 0.01f, 130f, true, 1, 80, 0f, "rifle"),
            new WeaponDef("aa12", "Автоматический дробовик AA-12", WeaponKind.Hitscan, Rarity.Epic,
                11, 0.22f, 8, 64, 2.8f, 0.065f, 42f, true, 8, 48, 0f, "shotgun"),
            new WeaponDef("rpg", "РПГ-7", WeaponKind.Explosive, Rarity.Epic,
                140, 1.6f, 1, 6, 2.9f, 0.003f, 140f, false, 1, 6, 9f, "launcher"),

            // ======================== ЛЕГЕНДАРНОЕ ========================
            new WeaponDef("railgun", "LAZARUS · Рельсотрон", WeaponKind.Hitscan, Rarity.Legendary,
                220, 1.8f, 4, 20, 2.6f, 0.0005f, 400f, false, 1, 20, 0f, "sniper", true),
            new WeaponDef("minigun", "Миниган M134", WeaponKind.Hitscan, Rarity.Legendary,
                18, 0.035f, 200, 400, 4.5f, 0.035f, 120f, true, 1, 300, 0f, "lmg"),
            new WeaponDef("barrett", "Снайперская M82A1", WeaponKind.Hitscan, Rarity.Legendary,
                190, 1.35f, 10, 40, 3.0f, 0.0015f, 420f, false, 1, 30, 0f, "sniper"),
            new WeaponDef("plasma", "Плазменная винтовка «Гелиос»", WeaponKind.Hitscan, Rarity.Legendary,
                68, 0.16f, 24, 96, 2.4f, 0.006f, 200f, true, 1, 72, 0f, "special", true),
            new WeaponDef("chainsaw", "Бензопила «Мясник»", WeaponKind.Melee, Rarity.Legendary,
                96, 0.2f, 0, 0, 0f, 0f, 2.6f, true, 1, 0, 0f, "melee")
        };

        private static readonly Dictionary<string, WeaponDef> ByIdMap = BuildMap();

        public static IReadOnlyList<WeaponDef> All => Defs;

        private static Dictionary<string, WeaponDef> BuildMap()
        {
            var map = new Dictionary<string, WeaponDef>();
            foreach (var def in Defs) map[def.id] = def;
            return map;
        }

        public static WeaponDef ById(string id)
        {
            return ByIdMap.TryGetValue(id, out var def) ? def : Defs[0];
        }

        public static WeaponDef RandomWeapon()
        {
            // Хардкорный лут: чаще попадается обычное и необычное оружие, легендарки — редкость.
            double roll = Game.Rng.NextDouble();
            Rarity rarity;
            if (roll < 0.40) rarity = Rarity.Common;
            else if (roll < 0.72) rarity = Rarity.Uncommon;
            else if (roll < 0.89) rarity = Rarity.Rare;
            else if (roll < 0.98) rarity = Rarity.Epic;
            else rarity = Rarity.Legendary;

            return RandomOfRarity(rarity);
        }

        /// <summary>Случайное оружие указанной редкости (используется и рулеткой кейса).</summary>
        public static WeaponDef RandomOfRarity(Rarity rarity)
        {
            var pool = new List<WeaponDef>();
            foreach (var def in Defs)
                if (def.rarity == rarity) pool.Add(def);

            if (pool.Count == 0) return Defs[Game.Rng.Next(Defs.Count)];
            return pool[Game.Rng.Next(pool.Count)];
        }

        public static Color RarityColor(Rarity rarity)
        {
            switch (rarity)
            {
                case Rarity.Uncommon: return new Color(0.35f, 0.9f, 0.4f);
                case Rarity.Rare: return new Color(0.3f, 0.6f, 1f);
                case Rarity.Epic: return new Color(0.72f, 0.35f, 1f);
                case Rarity.Legendary: return new Color(1f, 0.72f, 0.15f);
                default: return new Color(0.75f, 0.78f, 0.8f);
            }
        }

        public static string RarityName(Rarity rarity)
        {
            switch (rarity)
            {
                case Rarity.Uncommon: return "Необычное";
                case Rarity.Rare: return "Редкое";
                case Rarity.Epic: return "Эпическое";
                case Rarity.Legendary: return "ЛЕГЕНДАРНОЕ";
                default: return "Обычное";
            }
        }
    }
}
