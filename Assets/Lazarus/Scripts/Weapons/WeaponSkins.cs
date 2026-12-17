using System.Collections.Generic;
using UnityEngine;

namespace Lazarus
{
    /// <summary>Скин оружия: палитра, редкость, цена в монетах и процедурный узор.</summary>
    public class WeaponSkin
    {
        public string id;
        public string displayName;
        public string description;
        public Rarity rarity = Rarity.Common;
        public int price;
        public Color metal;
        public Color metalDark;
        public Color polymer;
        public Color wood;
        public Color accent;
        public Color camoA;
        public Color camoB;
        public int pattern;
        public int seed;
        public float metallic = 0.6f;
        public float smoothness = 0.45f;
        public bool accentEmissive;
    }

    /// <summary>
    /// Коллекция скинов для оружия. Текстуры рисуются процедурно в рантайме — без внешних ассетов.
    /// Скины не выпадают случайно: их покупают у торговца в лагере за монеты.
    /// </summary>
    public static class WeaponSkins
    {
        private static readonly WeaponSkin[] List =
        {
            new WeaponSkin
            {
                id = "standard", displayName = "Заводской", description = "Стандартное покрытие с завода. Всегда доступен.",
                rarity = Rarity.Common, price = 0,
                metal = new Color(0.13f, 0.14f, 0.15f), metalDark = new Color(0.07f, 0.08f, 0.09f),
                polymer = new Color(0.19f, 0.2f, 0.21f), wood = new Color(0.38f, 0.23f, 0.12f),
                accent = new Color(0.85f, 0.66f, 0.25f), camoA = new Color(0.24f, 0.25f, 0.26f),
                camoB = new Color(0.32f, 0.33f, 0.34f), pattern = 0, seed = 11,
                metallic = 0.62f, smoothness = 0.46f
            },
            new WeaponSkin
            {
                id = "woodland", displayName = "Лесной камуфляж", description = "Пятнистый зелёно-бурый камуфляж для засад.",
                rarity = Rarity.Common, price = 300,
                metal = new Color(0.16f, 0.2f, 0.13f), metalDark = new Color(0.08f, 0.1f, 0.07f),
                polymer = new Color(0.2f, 0.25f, 0.15f), wood = new Color(0.28f, 0.2f, 0.1f),
                accent = new Color(0.58f, 0.72f, 0.36f), camoA = new Color(0.3f, 0.34f, 0.18f),
                camoB = new Color(0.12f, 0.15f, 0.09f), pattern = 1, seed = 23,
                metallic = 0.4f, smoothness = 0.3f
            },
            new WeaponSkin
            {
                id = "desert", displayName = "Пустынный камуфляж", description = "Песочный цифровой камуфляж, скрытность в сухих районах.",
                rarity = Rarity.Common, price = 300,
                metal = new Color(0.42f, 0.36f, 0.25f), metalDark = new Color(0.2f, 0.16f, 0.11f),
                polymer = new Color(0.48f, 0.41f, 0.28f), wood = new Color(0.35f, 0.26f, 0.15f),
                accent = new Color(0.85f, 0.7f, 0.35f), camoA = new Color(0.58f, 0.5f, 0.34f),
                camoB = new Color(0.28f, 0.23f, 0.15f), pattern = 2, seed = 37,
                metallic = 0.38f, smoothness = 0.28f
            },
            new WeaponSkin
            {
                id = "rust", displayName = "Ржавчина", description = "Старый металл, переживший не один апокалипсис.",
                rarity = Rarity.Common, price = 350,
                metal = new Color(0.34f, 0.24f, 0.17f), metalDark = new Color(0.14f, 0.1f, 0.08f),
                polymer = new Color(0.22f, 0.17f, 0.13f), wood = new Color(0.3f, 0.18f, 0.09f),
                accent = new Color(0.78f, 0.42f, 0.18f), camoA = new Color(0.52f, 0.3f, 0.14f),
                camoB = new Color(0.22f, 0.14f, 0.09f), pattern = 6, seed = 71,
                metallic = 0.4f, smoothness = 0.22f
            },
            new WeaponSkin
            {
                id = "urban", displayName = "Городской камуфляж", description = "Серо-синий цифровой камуфляж для бетонных джунглей.",
                rarity = Rarity.Uncommon, price = 550,
                metal = new Color(0.22f, 0.25f, 0.29f), metalDark = new Color(0.1f, 0.11f, 0.13f),
                polymer = new Color(0.27f, 0.3f, 0.35f), wood = new Color(0.2f, 0.22f, 0.25f),
                accent = new Color(0.55f, 0.72f, 0.9f), camoA = new Color(0.36f, 0.41f, 0.48f),
                camoB = new Color(0.14f, 0.16f, 0.2f), pattern = 2, seed = 113,
                metallic = 0.48f, smoothness = 0.38f
            },
            new WeaponSkin
            {
                id = "arctic", displayName = "Арктика", description = "Ледяная сталь с морозными трещинами.",
                rarity = Rarity.Uncommon, price = 500,
                metal = new Color(0.62f, 0.68f, 0.72f), metalDark = new Color(0.25f, 0.3f, 0.36f),
                polymer = new Color(0.72f, 0.76f, 0.8f), wood = new Color(0.68f, 0.72f, 0.75f),
                accent = new Color(0.45f, 0.82f, 1f), camoA = new Color(0.4f, 0.55f, 0.68f),
                camoB = new Color(0.32f, 0.38f, 0.45f), pattern = 7, seed = 41,
                metallic = 0.5f, smoothness = 0.55f
            },
            new WeaponSkin
            {
                id = "carbon", displayName = "Карбон", description = "Лёгкий углеволоконный карбон с красными акцентами.",
                rarity = Rarity.Uncommon, price = 600,
                metal = new Color(0.11f, 0.12f, 0.14f), metalDark = new Color(0.04f, 0.04f, 0.05f),
                polymer = new Color(0.09f, 0.1f, 0.12f), wood = new Color(0.06f, 0.06f, 0.07f),
                accent = new Color(0.85f, 0.3f, 0.2f), camoA = new Color(0.2f, 0.21f, 0.24f),
                camoB = new Color(0.15f, 0.16f, 0.19f), pattern = 3, seed = 53,
                metallic = 0.65f, smoothness = 0.72f
            },
            new WeaponSkin
            {
                id = "blood", displayName = "Кровавый", description = "Тёмный металл в потёках свежей крови.",
                rarity = Rarity.Rare, price = 800,
                metal = new Color(0.14f, 0.06f, 0.06f), metalDark = new Color(0.05f, 0.02f, 0.02f),
                polymer = new Color(0.17f, 0.07f, 0.07f), wood = new Color(0.16f, 0.04f, 0.04f),
                accent = new Color(0.95f, 0.12f, 0.08f), camoA = new Color(0.48f, 0.04f, 0.04f),
                camoB = new Color(0.27f, 0.02f, 0.02f), pattern = 5, seed = 67,
                metallic = 0.55f, smoothness = 0.5f
            },
            new WeaponSkin
            {
                id = "tiger", displayName = "Тигровый", description = "Оранжево-чёрные полосы хищника.",
                rarity = Rarity.Rare, price = 850,
                metal = new Color(0.75f, 0.44f, 0.12f), metalDark = new Color(0.09f, 0.07f, 0.05f),
                polymer = new Color(0.82f, 0.5f, 0.14f), wood = new Color(0.45f, 0.26f, 0.08f),
                accent = new Color(1f, 0.72f, 0.22f), camoA = new Color(0.95f, 0.55f, 0.12f),
                camoB = new Color(0.06f, 0.05f, 0.04f), pattern = 9, seed = 131,
                metallic = 0.45f, smoothness = 0.52f
            },
            new WeaponSkin
            {
                id = "emerald", displayName = "Изумруд", description = "Глубокий зелёный камень с прожилками.",
                rarity = Rarity.Rare, price = 900,
                metal = new Color(0.05f, 0.32f, 0.2f), metalDark = new Color(0.02f, 0.1f, 0.07f),
                polymer = new Color(0.06f, 0.4f, 0.25f), wood = new Color(0.04f, 0.24f, 0.15f),
                accent = new Color(0.3f, 0.95f, 0.62f), camoA = new Color(0.22f, 0.78f, 0.5f),
                camoB = new Color(0.02f, 0.12f, 0.08f), pattern = 10, seed = 149,
                metallic = 0.72f, smoothness = 0.78f
            },
            new WeaponSkin
            {
                id = "cobalt", displayName = "Кобальт", description = "Синяя сталь с золотыми шевронами.",
                rarity = Rarity.Epic, price = 1200,
                metal = new Color(0.08f, 0.2f, 0.52f), metalDark = new Color(0.03f, 0.07f, 0.2f),
                polymer = new Color(0.09f, 0.24f, 0.6f), wood = new Color(0.06f, 0.14f, 0.36f),
                accent = new Color(1f, 0.78f, 0.28f), camoA = new Color(0.16f, 0.4f, 0.85f),
                camoB = new Color(0.95f, 0.7f, 0.22f), pattern = 11, seed = 163,
                metallic = 0.82f, smoothness = 0.74f
            },
            new WeaponSkin
            {
                id = "crimson", displayName = "Багровый закат", description = "Волны алого и янтарного заката.",
                rarity = Rarity.Epic, price = 1300,
                metal = new Color(0.48f, 0.08f, 0.12f), metalDark = new Color(0.16f, 0.03f, 0.05f),
                polymer = new Color(0.58f, 0.1f, 0.13f), wood = new Color(0.35f, 0.06f, 0.08f),
                accent = new Color(1f, 0.55f, 0.2f), camoA = new Color(0.92f, 0.24f, 0.16f),
                camoB = new Color(1f, 0.68f, 0.22f), pattern = 12, seed = 179,
                metallic = 0.6f, smoothness = 0.68f
            },
            new WeaponSkin
            {
                id = "toxic", displayName = "Токсин", description = "Ядовито-зелёная опасная маркировка.",
                rarity = Rarity.Epic, price = 1250,
                metal = new Color(0.1f, 0.13f, 0.08f), metalDark = new Color(0.04f, 0.05f, 0.03f),
                polymer = new Color(0.13f, 0.17f, 0.08f), wood = new Color(0.09f, 0.12f, 0.06f),
                accent = new Color(0.65f, 1f, 0.16f), camoA = new Color(0.55f, 0.95f, 0.12f),
                camoB = new Color(0.06f, 0.08f, 0.03f), pattern = 13, seed = 191,
                metallic = 0.5f, smoothness = 0.6f, accentEmissive = true
            },
            new WeaponSkin
            {
                id = "violet", displayName = "Фиолетовый пульс", description = "Кибернетические цепи с неоновой подсветкой.",
                rarity = Rarity.Epic, price = 1350,
                metal = new Color(0.16f, 0.07f, 0.3f), metalDark = new Color(0.06f, 0.02f, 0.12f),
                polymer = new Color(0.19f, 0.08f, 0.36f), wood = new Color(0.12f, 0.05f, 0.24f),
                accent = new Color(0.85f, 0.35f, 1f), camoA = new Color(0.62f, 0.22f, 0.95f),
                camoB = new Color(0.25f, 0.65f, 1f), pattern = 14, seed = 211,
                metallic = 0.68f, smoothness = 0.76f, accentEmissive = true
            },
            new WeaponSkin
            {
                id = "gold", displayName = "Золото", description = "Политое золото и шлифованная латунь. Статус и блеск.",
                rarity = Rarity.Epic, price = 1400,
                metal = new Color(0.95f, 0.72f, 0.22f), metalDark = new Color(0.5f, 0.34f, 0.08f),
                polymer = new Color(0.7f, 0.52f, 0.16f), wood = new Color(0.55f, 0.38f, 0.1f),
                accent = new Color(1f, 0.9f, 0.55f), camoA = new Color(0.78f, 0.56f, 0.14f),
                camoB = new Color(1f, 0.86f, 0.45f), pattern = 4, seed = 83,
                metallic = 0.95f, smoothness = 0.85f
            },
            new WeaponSkin
            {
                id = "neon", displayName = "Неон", description = "Тёмная сетка с бирюзово-пурпурным свечением.",
                rarity = Rarity.Epic, price = 1500,
                metal = new Color(0.08f, 0.1f, 0.16f), metalDark = new Color(0.03f, 0.04f, 0.07f),
                polymer = new Color(0.07f, 0.09f, 0.14f), wood = new Color(0.06f, 0.07f, 0.12f),
                accent = new Color(0.25f, 0.95f, 1f), camoA = new Color(0.15f, 0.4f, 0.55f),
                camoB = new Color(0.95f, 0.25f, 0.85f), pattern = 8, seed = 97,
                metallic = 0.5f, smoothness = 0.6f, accentEmissive = true
            },
            new WeaponSkin
            {
                id = "chrome", displayName = "Хром", description = "Зеркальный хромированный металл.",
                rarity = Rarity.Legendary, price = 1800,
                metal = new Color(0.82f, 0.86f, 0.9f), metalDark = new Color(0.34f, 0.38f, 0.43f),
                polymer = new Color(0.62f, 0.66f, 0.7f), wood = new Color(0.5f, 0.54f, 0.58f),
                accent = new Color(0.35f, 0.8f, 1f), camoA = new Color(0.95f, 0.98f, 1f),
                camoB = new Color(0.45f, 0.5f, 0.56f), pattern = 4, seed = 227,
                metallic = 1f, smoothness = 0.96f
            },
            new WeaponSkin
            {
                id = "obsidian", displayName = "Обсидиан", description = "Чёрный вулканический камень с золотыми жилами.",
                rarity = Rarity.Legendary, price = 1900,
                metal = new Color(0.06f, 0.06f, 0.08f), metalDark = new Color(0.02f, 0.02f, 0.03f),
                polymer = new Color(0.08f, 0.08f, 0.1f), wood = new Color(0.05f, 0.05f, 0.06f),
                accent = new Color(1f, 0.72f, 0.22f), camoA = new Color(0.95f, 0.65f, 0.16f),
                camoB = new Color(0.28f, 0.16f, 0.04f), pattern = 15, seed = 241,
                metallic = 0.8f, smoothness = 0.9f
            },
            new WeaponSkin
            {
                id = "lava", displayName = "Лава", description = "Раскалённые трещины на остывшей породе.",
                rarity = Rarity.Legendary, price = 2100,
                metal = new Color(0.12f, 0.06f, 0.04f), metalDark = new Color(0.04f, 0.02f, 0.01f),
                polymer = new Color(0.15f, 0.07f, 0.04f), wood = new Color(0.1f, 0.04f, 0.02f),
                accent = new Color(1f, 0.48f, 0.08f), camoA = new Color(1f, 0.32f, 0.04f),
                camoB = new Color(1f, 0.78f, 0.22f), pattern = 17, seed = 257,
                metallic = 0.5f, smoothness = 0.55f, accentEmissive = true
            },
            new WeaponSkin
            {
                id = "cosmos", displayName = "Космос", description = "Глубокий космос: туманности, звёзды и синее свечение.",
                rarity = Rarity.Legendary, price = 2300,
                metal = new Color(0.05f, 0.07f, 0.2f), metalDark = new Color(0.02f, 0.02f, 0.08f),
                polymer = new Color(0.06f, 0.09f, 0.25f), wood = new Color(0.04f, 0.05f, 0.16f),
                accent = new Color(0.4f, 0.85f, 1f), camoA = new Color(0.55f, 0.28f, 0.9f),
                camoB = new Color(0.2f, 0.75f, 1f), pattern = 16, seed = 271,
                metallic = 0.65f, smoothness = 0.82f, accentEmissive = true
            }
        };

        private static readonly Dictionary<string, WeaponSkin> Map = BuildMap();
        private static readonly Dictionary<string, Texture2D> Textures = new Dictionary<string, Texture2D>();

        public static IReadOnlyList<WeaponSkin> All => List;

        private static Dictionary<string, WeaponSkin> BuildMap()
        {
            var map = new Dictionary<string, WeaponSkin>();
            foreach (var s in List) map[s.id] = s;
            return map;
        }

        public static WeaponSkin Get(string id)
        {
            if (!string.IsNullOrEmpty(id) && Map.TryGetValue(id, out var skin)) return skin;
            return List[0];
        }

        public static int IndexOf(string id)
        {
            for (int i = 0; i < List.Length; i++)
                if (List[i].id == id) return i;
            return 0;
        }

        // ------------------------------------------------------------------
        //  Владение скинами (покупка у торговца в лагере)
        // ------------------------------------------------------------------

        public static void ResetOwned()
        {
            Game.OwnedSkins = new HashSet<string>();
            Game.OwnedSkins.Add(List[0].id);
        }

        private static void EnsureOwned()
        {
            if (Game.OwnedSkins == null) ResetOwned();
            else if (!Game.OwnedSkins.Contains(List[0].id)) Game.OwnedSkins.Add(List[0].id);
        }

        public static bool Owns(string id)
        {
            EnsureOwned();
            if (string.IsNullOrEmpty(id)) return true;
            WeaponSkin skin = Get(id);
            return skin.price <= 0 || Game.OwnedSkins.Contains(skin.id);
        }

        public static void Grant(string id)
        {
            EnsureOwned();
            if (!string.IsNullOrEmpty(id)) Game.OwnedSkins.Add(id);
        }

        public static int OwnedCount()
        {
            EnsureOwned();
            int count = 0;
            foreach (var skin in List)
                if (skin.price <= 0 || Game.OwnedSkins.Contains(skin.id)) count++;
            return count;
        }

        public static string NextOwnedId(string current)
        {
            EnsureOwned();
            int start = IndexOf(current);
            for (int step = 1; step <= List.Length; step++)
            {
                WeaponSkin skin = List[(start + step) % List.Length];
                if (skin.price <= 0 || Game.OwnedSkins.Contains(skin.id)) return skin.id;
            }
            return List[0].id;
        }

        // ------------------------------------------------------------------
        //  Материалы и процедурные текстуры
        // ------------------------------------------------------------------

        public static Material Metal(WeaponSkin s, MaterialLibrary m) => BuildPart(s, "metal", s.metal, s.metallic, s.smoothness, m);
        public static Material MetalDark(WeaponSkin s, MaterialLibrary m) => BuildPart(s, "metaldark", s.metalDark, s.metallic, s.smoothness * 0.8f, m);
        public static Material Polymer(WeaponSkin s, MaterialLibrary m) => BuildPart(s, "polymer", s.polymer, 0.05f, 0.28f, m);
        public static Material Wood(WeaponSkin s, MaterialLibrary m) => BuildPart(s, "wood", s.wood, 0.02f, 0.24f, m);

        public static Material Accent(WeaponSkin s, MaterialLibrary m)
        {
            if (s.accentEmissive)
                return m.SkinMat("wskin_" + s.id + "_accent", s.accent, null, 0f, 0f, true);
            return m.SkinMat("wskin_" + s.id + "_accent", s.accent, GetTexture("wskin_" + s.id + "_accent", s.accent, s.camoA, s.camoB, s.pattern, s.seed + 5), 0.55f, 0.55f);
        }

        private static Material BuildPart(WeaponSkin s, string part, Color baseColor, float metallic, float smoothness, MaterialLibrary m)
        {
            if (s.pattern == 0)
                return m.SkinMat("wskin_" + s.id + "_" + part, baseColor, null, metallic, smoothness);
            Texture2D tex = GetTexture("wskin_" + s.id + "_" + part, baseColor, s.camoA, s.camoB, s.pattern, s.seed + part.Length * 17);
            return m.SkinMat("wskin_" + s.id + "_" + part, Color.white, tex, metallic, smoothness);
        }

        private static Texture2D GetTexture(string key, Color baseColor, Color a, Color b, int pattern, int seed)
        {
            if (Textures.TryGetValue(key, out var cached) && cached != null) return cached;

            const int size = 128;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.name = key;
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Bilinear;
            var pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float v = y / (float)size;
                    Color c = baseColor;
                    switch (pattern)
                    {
                        case 1: // камуфляж пятнами
                        {
                            float n = Noise(u * 5f, v * 5f, seed) * 0.62f + Noise(u * 11f, v * 11f, seed + 7) * 0.38f;
                            if (n < 0.4f) c = baseColor;
                            else if (n < 0.54f) c = a;
                            else if (n < 0.66f) c = b;
                            else c = Color.Lerp(baseColor, Color.black, 0.25f);
                            break;
                        }
                        case 2: // цифровой камуфляж
                        {
                            int bx = x / 6, by = y / 6;
                            float n = Noise(bx * 0.45f, by * 0.45f, seed) * 0.7f + Hash(bx, by, seed + 3) * 0.3f;
                            if (n < 0.42f) c = baseColor;
                            else if (n < 0.56f) c = a;
                            else if (n < 0.67f) c = b;
                            else c = Color.Lerp(baseColor, Color.white, 0.08f);
                            break;
                        }
                        case 3: // карбон
                        {
                            bool weave = (((x / 5) + (y / 5)) & 1) == 0;
                            float sheen = 0.8f + 0.2f * Mathf.Sin((x + y) * 0.45f);
                            Color src = weave ? baseColor : Color.Lerp(baseColor, a, 0.75f);
                            c = src * sheen;
                            if ((x + y) % 14 == 0) c *= 0.8f;
                            break;
                        }
                        case 4: // шлифованный металл
                        {
                            float row = Hash(0, y, seed);
                            float streak = Noise(u * 2.5f, v * 18f, seed + 5);
                            c = Color.Lerp(baseColor, a, row * 0.35f + streak * 0.25f);
                            if (Hash(x, y, seed + 9) > 0.985f) c = b;
                            break;
                        }
                        case 5: // кровь
                        {
                            float n = Noise(u * 6f, v * 6f, seed) * 0.6f + Noise(u * 2f, v * 13f, seed + 4) * 0.4f;
                            if (n > 0.62f) c = a;
                            else if (n > 0.54f) c = b;
                            else c = Color.Lerp(baseColor, b, 0.35f);
                            if (Hash(x, y, seed + 2) > 0.975f) c = Color.Lerp(a, Color.white, 0.15f);
                            break;
                        }
                        case 6: // ржавчина
                        {
                            float n = Noise(u * 7f, v * 7f, seed) * 0.55f + Noise(u * 17f, v * 17f, seed + 3) * 0.45f;
                            if (n > 0.58f) c = a;
                            else if (n < 0.4f) c = b;
                            else c = Color.Lerp(baseColor, a, 0.4f);
                            if (Hash(x, y, seed + 6) > 0.94f) c = Color.Lerp(b, baseColor, 0.4f);
                            break;
                        }
                        case 7: // арктика: лёд и трещины
                        {
                            float n = Noise(u * 8f, v * 8f, seed);
                            float ridge = Mathf.Abs(n - 0.5f);
                            if (ridge < 0.025f) c = a;
                            else c = Color.Lerp(baseColor, a, Mathf.Clamp01(n * 0.55f - 0.1f));
                            if (Hash(x, y, seed + 8) > 0.985f) c = b;
                            break;
                        }
                        case 8: // неоновая сетка
                        {
                            bool line = (x % 16 == 0) || (y % 16 == 0);
                            c = Color.Lerp(baseColor, b, 0.12f * Noise(u * 9f, v * 9f, seed));
                            if (line) c = Color.Lerp(baseColor, a, 0.75f);
                            if (Hash(x / 16, y / 16, seed + 4) > 0.86f && line) c = b;
                            break;
                        }
                        case 9: // тигровые полосы
                        {
                            float warp = Noise(u * 4f, v * 4f, seed) * 1.1f + Noise(u * 9f, v * 9f, seed + 3) * 0.25f;
                            float stripe = Mathf.Sin((u * 7f + v * 3f + warp) * Mathf.PI * 2f);
                            float edge = Noise(u * 16f, v * 16f, seed + 5) * 0.35f;
                            c = stripe + edge > 0.18f ? a : (stripe + edge < -0.25f ? b : Color.Lerp(a, b, 0.55f));
                            break;
                        }
                        case 10: // изумруд: мраморные прожилки
                        {
                            float n = Noise(u * 5f, v * 5f, seed) * 0.65f + Noise(u * 12f, v * 12f, seed + 7) * 0.35f;
                            float vein = Mathf.Abs(n - 0.5f);
                            if (vein < 0.035f) c = Color.Lerp(a, Color.white, 0.25f);
                            else if (vein < 0.1f) c = a;
                            else c = Color.Lerp(baseColor, b, Mathf.Clamp01((n - 0.35f) * 1.4f));
                            break;
                        }
                        case 11: // кобальт: шевроны
                        {
                            float chev = Mathf.Abs(((u * 3f + Mathf.Abs(v - 0.5f) * 2.2f) % 1f) - 0.5f);
                            c = Color.Lerp(baseColor, a, 0.25f + 0.35f * Noise(u * 8f, v * 8f, seed));
                            if (chev < 0.06f) c = a;
                            if (chev < 0.022f) c = b;
                            break;
                        }
                        case 12: // багровые волны
                        {
                            float wave = Mathf.Sin((v * 5f + Mathf.Sin(u * 4f + seed * 0.1f) * 0.35f) * Mathf.PI * 2f);
                            float n = Noise(u * 6f, v * 6f, seed + 2);
                            c = Color.Lerp(Color.Lerp(baseColor, a, n), b, Mathf.Clamp01(wave * 0.5f + 0.5f) * 0.75f);
                            break;
                        }
                        case 13: // токсин: опасные полосы
                        {
                            float stripe = Mathf.Repeat((x + y) / 16f, 1f);
                            float wear = Noise(u * 9f, v * 9f, seed + 3);
                            c = stripe < 0.5f ? Color.Lerp(baseColor, a, 0.85f) : Color.Lerp(baseColor, b, 0.3f);
                            if (wear > 0.66f) c = Color.Lerp(c, baseColor, 0.55f);
                            break;
                        }
                        case 14: // фиолетовые цепи
                        {
                            bool lineH = y % 24 == 0 || y % 24 == 23;
                            bool lineV = x % 32 == 0 || x % 32 == 31;
                            bool node = lineH && lineV;
                            bool trace = ((x / 32 + y / 24) % 2 == 0) ? (x % 32 == 16 || y % 24 == 12) : false;
                            c = Color.Lerp(baseColor, b, 0.12f * Noise(u * 10f, v * 10f, seed));
                            if (lineH || lineV) c = Color.Lerp(baseColor, a, 0.7f);
                            if (trace) c = b;
                            if (node) c = Color.Lerp(a, Color.white, 0.35f);
                            if (Hash(x / 3, y / 3, seed) > 0.96f) c = Color.Lerp(c, a, 0.45f);
                            break;
                        }
                        case 15: // обсидиан: золотые жилы
                        {
                            float n = Noise(u * 5f, v * 5f, seed) * 0.6f + Noise(u * 13f, v * 13f, seed + 6) * 0.4f;
                            float vein = Mathf.Abs(n - 0.52f);
                            if (vein < 0.028f) c = b;
                            else if (vein < 0.07f) c = a;
                            else c = Color.Lerp(baseColor, Color.black, 0.35f + 0.25f * Noise(u * 18f, v * 18f, seed + 9));
                            break;
                        }
                        case 16: // космос: туманности и звёзды
                        {
                            float n1 = Noise(u * 4f, v * 4f, seed);
                            float n2 = Noise(u * 7f + n1 * 1.5f, v * 7f - n1, seed + 4);
                            c = Color.Lerp(baseColor, a, Mathf.Clamp01(n1 * 1.1f - 0.25f));
                            c = Color.Lerp(c, b, Mathf.Clamp01(n2 * 0.9f - 0.35f));
                            float star = Hash(x / 2, y / 2, seed);
                            if (star > 0.993f) c = Color.white;
                            else if (star > 0.986f) c = Color.Lerp(c, Color.white, 0.6f);
                            break;
                        }
                        case 17: // лава: раскалённые трещины
                        {
                            float n = Noise(u * 6f, v * 6f, seed) * 0.55f + Noise(u * 15f, v * 15f, seed + 4) * 0.45f;
                            float ridge = Mathf.Abs(n - 0.5f);
                            if (ridge < 0.022f) c = b;
                            else if (ridge < 0.065f) c = a;
                            else if (ridge < 0.12f) c = Color.Lerp(a, baseColor, 0.55f);
                            else c = Color.Lerp(baseColor, Color.black, 0.4f + 0.3f * Noise(u * 22f, v * 22f, seed + 8));
                            break;
                        }
                    }
                    pixels[y * size + x] = c;
                }
            }

            tex.SetPixels(pixels);
            tex.Apply(false, true);
            Textures[key] = tex;
            return tex;
        }

        private static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                int n = x * 374761393 + y * 668265263 + seed * 982451653;
                n = (n ^ (n >> 13)) * 1274126177;
                n ^= n >> 16;
                return (n & 0x7fffffff) / (float)0x7fffffff;
            }
        }

        private static float Noise(float x, float y, int seed)
        {
            int xi = Mathf.FloorToInt(x);
            int yi = Mathf.FloorToInt(y);
            float tx = x - xi;
            float ty = y - yi;
            tx = tx * tx * (3f - 2f * tx);
            ty = ty * ty * (3f - 2f * ty);
            float a = Hash(xi, yi, seed);
            float b = Hash(xi + 1, yi, seed);
            float c = Hash(xi, yi + 1, seed);
            float d = Hash(xi + 1, yi + 1, seed);
            return Mathf.Lerp(Mathf.Lerp(a, b, tx), Mathf.Lerp(c, d, tx), ty);
        }
    }
}
