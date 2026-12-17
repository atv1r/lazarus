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
            bool automatic = false, int pellets = 1, int ammoPickup = 30, float explosionRadius = 0f)
        {
            this.id = id;
            displayName = name;
            this.kind = kind;
            this.rarity = rarity;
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
            new WeaponDef("machete", "Мачете", WeaponKind.Melee, Rarity.Common,
                55, 0.45f, 0, 0, 0f, 0f, 2.8f),
            new WeaponDef("pistol", "Пистолет P9", WeaponKind.Hitscan, Rarity.Common,
                26, 0.22f, 12, 36, 1.4f, 0.006f, 100f, false, 1, 36),
            new WeaponDef("smg", "Пистолет-пулемёт Vector", WeaponKind.Hitscan, Rarity.Uncommon,
                17, 0.085f, 30, 120, 1.8f, 0.012f, 90f, true, 1, 90),
            new WeaponDef("shotgun", "Дробовик M870", WeaponKind.Hitscan, Rarity.Uncommon,
                14, 0.85f, 6, 36, 2.4f, 0.055f, 45f, false, 8, 30),
            new WeaponDef("uzi", "Узи", WeaponKind.Hitscan, Rarity.Uncommon,
                15, 0.075f, 32, 128, 1.7f, 0.018f, 70f, true, 1, 96),
            new WeaponDef("ak", "Автомат AK-47", WeaponKind.Hitscan, Rarity.Rare,
                30, 0.105f, 30, 150, 2.1f, 0.014f, 120f, true, 1, 120),
            new WeaponDef("m4", "Карабин M4A1", WeaponKind.Hitscan, Rarity.Rare,
                27, 0.095f, 30, 150, 2f, 0.01f, 120f, true, 1, 120),
            new WeaponDef("deagle", "Desert Eagle", WeaponKind.Hitscan, Rarity.Rare,
                52, 0.32f, 8, 40, 1.9f, 0.01f, 110f, false, 1, 40),
            new WeaponDef("crossbow", "Арбалет", WeaponKind.Hitscan, Rarity.Uncommon,
                70, 1f, 1, 20, 2f, 0.002f, 150f, false, 1, 20),
            new WeaponDef("sniper", "Снайперская M24", WeaponKind.Hitscan, Rarity.Epic,
                110, 1.25f, 5, 25, 2.8f, 0.001f, 300f, false, 1, 25),
            new WeaponDef("spas", "Дробовик SPAS-12", WeaponKind.Hitscan, Rarity.Epic,
                12, 0.65f, 8, 48, 2.6f, 0.06f, 40f, true, 10, 48),
            new WeaponDef("lmg", "Пулемёт M249", WeaponKind.Hitscan, Rarity.Epic,
                26, 0.075f, 100, 300, 3.6f, 0.02f, 150f, true, 1, 200),
            new WeaponDef("gl", "Гранатомёт M203", WeaponKind.Explosive, Rarity.Epic,
                90, 1.1f, 1, 12, 2.4f, 0.002f, 100f, false, 1, 12, 7f),
            new WeaponDef("railgun", "LAZARUS · Рельсотрон", WeaponKind.Hitscan, Rarity.Legendary,
                220, 1.8f, 4, 20, 2.6f, 0.0005f, 400f, false, 1, 20)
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
            if (roll < 0.42) rarity = Rarity.Common;
            else if (roll < 0.74) rarity = Rarity.Uncommon;
            else if (roll < 0.91) rarity = Rarity.Rare;
            else if (roll < 0.985) rarity = Rarity.Epic;
            else rarity = Rarity.Legendary;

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
