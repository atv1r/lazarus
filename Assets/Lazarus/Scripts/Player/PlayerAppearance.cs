using System.Collections.Generic;
using UnityEngine;

namespace Lazarus
{
    public enum CosmeticSlot { Hat = 0, Top = 1, Bottom = 2, Shoes = 3, Accessory = 4, Hair = 5 }

    public enum CosmeticUnlock { Free, Achievement, Paid }

    public class CosmeticItem
    {
        public string id;
        public string displayName;
        public string description;
        public CosmeticSlot slot;
        public CosmeticUnlock unlock;
        public AchievementId achievement = AchievementId.None;
        public int price;
        public int style;     // вариант модели внутри слота
        public int variant;   // доп. параметр (борода для причёски, подвид аксессуара и т.п.)
        public Color c1, c2, c3;
    }

    /// <summary>
    /// Каталог одежды героя: 6 слотов (головные уборы, верх, низ, обувь, аксессуары, причёска и борода)
    /// по 20 предметов. В каждом слоте 10 бесплатных (доступны сразу в гардеробе лагеря),
    /// 4 за достижения (лёгкие / средние / сложные) и 6 платных за монеты.
    /// </summary>
    public static class PlayerAppearance
    {
        public const int SlotCount = 6;
        private const int PerSlot = 20;

        public static readonly List<CosmeticItem> All = new List<CosmeticItem>();
        private static readonly List<CosmeticItem>[] BySlot = new List<CosmeticItem>[SlotCount];
        private static readonly Dictionary<string, CosmeticItem> Lookup = new Dictionary<string, CosmeticItem>();
        private static readonly string[] Equipped = new string[SlotCount];
        private static readonly HashSet<string> OwnedPaid = new HashSet<string>();

        public static readonly string[] SlotTitles =
        {
            "ГОЛОВНЫЕ УБОРЫ", "ВЕРХ", "НИЗ", "ОБУВЬ", "АКСЕССУАРЫ", "ПРИЧЁСКА И БОРОДА"
        };

        public static readonly string[] SlotShort =
        {
            "Уборы", "Верх", "Низ", "Обувь", "Аксессуары", "Причёска"
        };

        static PlayerAppearance()
        {
            for (int i = 0; i < SlotCount; i++) BySlot[i] = new List<CosmeticItem>();
            Build();
        }

        public static string SlotTitle(CosmeticSlot slot) => SlotTitles[(int)slot];
        public static string SlotShortTitle(CosmeticSlot slot) => SlotShort[(int)slot];
        public static IReadOnlyList<CosmeticItem> Items(CosmeticSlot slot) => BySlot[(int)slot];
        public static int TotalCount => All.Count;

        public static int OwnedCount(CosmeticSlot slot, bool includeFree = true)
        {
            int n = 0;
            var list = BySlot[(int)slot];
            for (int i = 0; i < list.Count; i++)
                if (IsAvailable(list[i]) && (includeFree || list[i].unlock != CosmeticUnlock.Free)) n++;
            return n;
        }

        public static int IndexInSlot(CosmeticItem item)
        {
            if (item == null) return 0;
            var list = BySlot[(int)item.slot];
            for (int i = 0; i < list.Count; i++) if (list[i] == item) return i;
            return 0;
        }

        public static void Reset()
        {
            OwnedPaid.Clear();
            for (int i = 0; i < SlotCount; i++) Equipped[i] = "default_" + i;
            EquipSilent(CosmeticSlot.Hat, "hat_none");
            EquipSilent(CosmeticSlot.Top, "top_tee_white");
            EquipSilent(CosmeticSlot.Bottom, "bot_jeans_blue");
            EquipSilent(CosmeticSlot.Shoes, "sh_sneakers_white");
            EquipSilent(CosmeticSlot.Accessory, "acc_none");
            EquipSilent(CosmeticSlot.Hair, "hair_short");
        }

        public static CosmeticItem Get(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            Lookup.TryGetValue(id, out CosmeticItem item);
            return item;
        }

        public static int IndexOfEquipped(CosmeticSlot slot)
        {
            return IndexInSlot(EquippedItem(slot));
        }

        public static CosmeticItem EquippedItem(CosmeticSlot slot)
        {
            CosmeticItem item = Get(Equipped[(int)slot]);
            if (item == null) item = BySlot[(int)slot][0];
            return item;
        }

        public static string EquippedId(CosmeticSlot slot) => Equipped[(int)slot];

        /// <summary>Доступен ли предмет: бесплатный / достижение получено / куплен за монеты.</summary>
        public static bool IsAvailable(CosmeticItem item)
        {
            if (item == null) return false;
            switch (item.unlock)
            {
                case CosmeticUnlock.Free: return true;
                case CosmeticUnlock.Achievement: return GameStats.IsUnlocked(item.achievement);
                default: return OwnedPaid.Contains(item.id);
            }
        }

        /// <summary>Сколько предметов одежды открывает достижение.</summary>
        public static int CountUnlockedBy(AchievementId ach)
        {
            int n = 0;
            for (int i = 0; i < All.Count; i++)
                if (All[i].unlock == CosmeticUnlock.Achievement && All[i].achievement == ach) n++;
            return n;
        }

        public static string UnlockLabel(CosmeticItem item)
        {
            switch (item.unlock)
            {
                case CosmeticUnlock.Free: return "БЕСПЛАТНО";
                case CosmeticUnlock.Achievement:
                    AchievementDef def = GameStats.Def(item.achievement);
                    return "ДОСТИЖЕНИЕ: «" + (def != null ? def.title : "?") + "»";
                default: return "ЦЕНА: " + item.price + " МОНЕТ";
            }
        }

        /// <summary>Надеть предмет (только если он доступен).</summary>
        public static bool Equip(CosmeticItem item)
        {
            if (item == null || !IsAvailable(item)) return false;
            Equipped[(int)item.slot] = item.id;
            if (PlayerRig.Active != null) PlayerRig.Active.RebuildSlot(item.slot);
            return true;
        }

        /// <summary>Временно показать предмет на модели (для предпросмотра в гардеробе), даже если он закрыт.</summary>
        public static void Preview(CosmeticItem item)
        {
            if (item == null || PlayerRig.Active == null) return;
            PlayerRig.Active.RebuildSlot(item.slot, item);
        }

        /// <summary>Вернуть на модель надетый предмет слота (после предпросмотра или закрытия гардероба).</summary>
        public static void RestoreEquipped(CosmeticSlot slot)
        {
            if (PlayerRig.Active != null) PlayerRig.Active.RebuildSlot(slot);
        }

        /// <summary>
        /// Попытаться получить и надеть предмет. Бесплатный или открытый достижением — надевается сразу;
        /// платный — покупается за монеты. Возвращает true, если предмет теперь надет.
        /// </summary>
        public static bool TryAcquireOrEquip(CosmeticItem item, out string feedback)
        {
            feedback = string.Empty;
            if (item == null) return false;

            if (IsAvailable(item))
            {
                if (Equip(item))
                {
                    feedback = item.unlock == CosmeticUnlock.Paid ? "Надето: «" + item.displayName + "»" : "Надето: «" + item.displayName + "»";
                    return true;
                }
                return false;
            }

            if (item.unlock == CosmeticUnlock.Achievement)
            {
                AchievementDef def = GameStats.Def(item.achievement);
                feedback = "Закрыто достижением «" + (def != null ? def.title : "?") + "» (" +
                           (def != null ? GameStats.TierName(def.tier).ToLowerInvariant() + ", " : string.Empty) +
                           "прогресс " + GameStats.ProgressText(item.achievement) + "). " +
                           (def != null ? def.description : string.Empty);
                return false;
            }

            if (Game.Coins < item.price)
            {
                feedback = "Не хватает монет: нужно " + item.price + ", есть " + Game.Coins +
                           ". Монеты дают за попадания (+10) и убийства (+100).";
                return false;
            }

            Game.Coins -= item.price;
            OwnedPaid.Add(item.id);
            Equip(item);
            feedback = "Куплено и надето: «" + item.displayName + "» за " + item.price + " монет!";
            return true;
        }

        private static void EquipSilent(CosmeticSlot slot, string id)
        {
            if (Lookup.ContainsKey(id)) Equipped[(int)slot] = id;
        }

        // =====================================================================
        //  Каталог
        // =====================================================================

        private static readonly HashSet<string> Warned = new HashSet<string>();

        private static void Add(CosmeticSlot slot, string id, string name, string desc, CosmeticUnlock unlock,
            int style, string c1, string c2 = null, string c3 = null, int price = 0,
            AchievementId ach = AchievementId.None, int variant = 0)
        {
            var item = new CosmeticItem
            {
                id = id,
                displayName = name,
                description = desc,
                slot = slot,
                unlock = unlock,
                achievement = ach,
                price = price,
                style = style,
                variant = variant,
                c1 = ParseColor(c1, Color.white),
                c2 = ParseColor(c2 ?? c1, Color.white),
                c3 = ParseColor(c3 ?? c2 ?? c1, Color.white)
            };
            if (Lookup.ContainsKey(id))
            {
                Debug.LogWarning("[Lazarus] Дублирующийся id одежды: " + id);
                return;
            }
            Lookup[id] = item;
            All.Add(item);
            BySlot[(int)slot].Add(item);
        }

        private static void Free(CosmeticSlot slot, string id, string name, string desc, int style,
            string c1, string c2 = null, string c3 = null, int variant = 0)
        {
            Add(slot, id, name, desc, CosmeticUnlock.Free, style, c1, c2, c3, 0, AchievementId.None, variant);
        }

        private static void Ach(CosmeticSlot slot, string id, string name, string desc, int style,
            string c1, string c2, string c3, AchievementId ach, int variant = 0)
        {
            Add(slot, id, name, desc, CosmeticUnlock.Achievement, style, c1, c2, c3, 0, ach, variant);
        }

        private static void Paid(CosmeticSlot slot, string id, string name, string desc, int style,
            string c1, string c2, string c3, int price, int variant = 0)
        {
            Add(slot, id, name, desc, CosmeticUnlock.Paid, style, c1, c2, c3, price, AchievementId.None, variant);
        }

        private static Color ParseColor(string hex, Color fallback)
        {
            if (!string.IsNullOrEmpty(hex) && ColorUtility.TryParseHtmlString(hex, out Color c)) return c;
            return fallback;
        }

        private static void Build()
        {
            // ------------------------------------------------------------
            //  ГОЛОВНЫЕ УБОРЫ (10 бесплатных + 4 за достижения + 6 платных)
            // ------------------------------------------------------------
            var s = CosmeticSlot.Hat;
            Free(s, "hat_none", "Без убора", "Ничего лишнего — только причёска.", 0, "#000000");
            Free(s, "hat_cap_red", "Кепка красная", "Классическая бейсболка с белой эмблемой.", 1, "#b3392e", "#e9e1d0", "#f0e6d2");
            Free(s, "hat_cap_navy", "Кепка тёмно-синяя", "Кепка в цвет джинсовки.", 1, "#26364f", "#d8cfb8", "#e8dcc0");
            Free(s, "hat_beanie_gray", "Шапка-бини", "Тёплая вязаная шапка с отворотом.", 2, "#6c7076", "#4a4d52", "#8f9399");
            Free(s, "hat_bucket_khaki", "Панама хаки", "Мягкие поля спасают от солнца пустошей.", 3, "#8a7b55", "#5f5438", "#3b3424");
            Free(s, "hat_ushanka", "Ушанка", "Меховая шапка с флажком.", 4, "#5a4a3a", "#7b6a58", "#c9a24a");
            Free(s, "hat_bandana_red", "Бандана красная", "Повязана на голову, узел сзади.", 6, "#a8322a", "#701c18", "#e0d6c2");
            Free(s, "hat_bandana_black", "Бандана чёрная", "Строгая тёмная бандана.", 6, "#22242a", "#111216", "#c9c9c9");
            Free(s, "hat_peaked", "Фуражка", "Офицерская фуражка с кокардой.", 7, "#4d5a3a", "#2c3522", "#d9b45a");
            Free(s, "hat_helmet_yellow", "Каска строителя", "Жёлтая каска с рёбром жёсткости.", 8, "#e0b02a", "#8f6f18", "#2b2b2b");

            Ach(s, "hat_cowboy", "Ковбойская шляпа", "Широкие поля и тулья с изгибом.", 5, "#7a5230", "#3f2a18", "#c9a24a", AchievementId.Play15);
            Ach(s, "hat_tactical", "Тактический шлем", "Матовый шлем с ремешком и фонарём.", 8, "#3d4a3a", "#22281f", "#8fd14f", AchievementId.Play60);
            Ach(s, "hat_tophat", "Цилиндр «Барон»", "Высокий цилиндр с золотой лентой.", 10, "#1b1a20", "#c9a24a", "#8a1f2a", AchievementId.Play180);
            Ach(s, "hat_skull_bandana", "Бандана «Череп»", "Чёрная бандана с костяной эмблемой.", 6, "#1d1d22", "#8f1d1d", "#e8e4da", AchievementId.Kills25);

            Paid(s, "hat_cap_gold", "Кепка «Золотая лихорадка»", "Золотистая кепка с броской эмблемой.", 1, "#c9a24a", "#2a2418", "#fff2c0", 150);
            Paid(s, "hat_bucket_safari", "Панама «Сафари»", "Плотная панама песочного цвета.", 3, "#b39a6a", "#6f5a36", "#3b3424", 250);
            Paid(s, "hat_ushanka_general", "Ушанка «Генерал»", "Тёмно-зелёная ушанка с золотой кокардой.", 4, "#2f3a2c", "#8f8a7a", "#e0b84a", 400);
            Paid(s, "hat_beanie_polar", "Шапка «Полярник»", "Белая шапка с синим отворотом и помпоном.", 2, "#e3e8ee", "#7fa6c9", "#ffffff", 600);
            Paid(s, "hat_hood_shadow", "Капюшон «Тень»", "Глубокий тёмный капюшон с фиолетовой подкладкой.", 9, "#1c1f2a", "#3a2f55", "#8a6cff", 900);
            Paid(s, "hat_juggernaut", "Шлем «Джаггернаут»", "Тяжёлый шлем с оранжевой полосой.", 8, "#23262b", "#121316", "#ff5a2a", 1400);

            // ------------------------------------------------------------
            //  ВЕРХ (10 + 4 + 6)
            // ------------------------------------------------------------
            s = CosmeticSlot.Top;
            Free(s, "top_tee_white", "Белая футболка", "Простая футболка с тёмным принтом.", 0, "#e8e4da", "#c9c4b8", "#2c3e50");
            Free(s, "top_tee_black", "Чёрная футболка", "Чёрная футболка с красным принтом.", 0, "#202226", "#15161a", "#c0392b");
            Free(s, "top_tee_olive", "Футболка «Хаки»", "Оливковая футболка с песочным принтом.", 0, "#5d6647", "#474f36", "#d9c27a");
            Free(s, "top_flannel", "Рубашка в клетку", "Синяя рубашка в светлую клетку.", 7, "#3f5f8a", "#d7dbe0", "#1f2d44");
            Free(s, "top_shirt_white", "Рубашка офисная", "Белая рубашка с воротником и пуговицами.", 1, "#e6e3da", "#b9b5aa", "#2b2b2b");
            Free(s, "top_hoodie_gray", "Худи серое", "Серое худи с карманом-кенгуру.", 2, "#6d7178", "#4a4d52", "#d9d9d9");
            Free(s, "top_hoodie_green", "Худи зелёное", "Тёмно-зелёное худи с белыми шнурками.", 2, "#3f5a45", "#2b3d2f", "#e2d9c0");
            Free(s, "top_vest_mechanic", "Жилет механика", "Кожаный жилет поверх светлой рубахи.", 4, "#8a5a2b", "#c9a24a", "#d7d2c4");
            Free(s, "top_sweater", "Свитер «Ёлка»", "Вязаный свитер с полосой.", 6, "#6b2d2d", "#d9c9a3", "#4a1e1e");
            Free(s, "top_tank_sport", "Майка «Спорт»", "Светлая майка с красной окантовкой.", 5, "#d9d5cd", "#b03a2e", "#b03a2e");

            Ach(s, "top_jacket_stalker", "Куртка «Сталкер»", "Полевая куртка с капюшоном и нашивками.", 3, "#4b5d3a", "#2f3a25", "#c9b37e", AchievementId.Kills150);
            Ach(s, "top_tracksuit_champ", "Спортивка «Чемпион»", "Красная олимпийка с белыми лампасами.", 10, "#8e2f2f", "#e8e2d2", "#c9a24a", AchievementId.Wave3);
            Ach(s, "top_bomber_raid", "Бомбер «Ночной рейд»", "Тёмный бомбер с салатовой молнией.", 8, "#23272e", "#4a4f57", "#8fd14f", AchievementId.Boss3);
            Ach(s, "top_coat_detective", "Пальто «Детектив»", "Длинное коричневое пальто с лацканами.", 11, "#5a4632", "#3a2d20", "#c9a24a", AchievementId.Kills500);

            Paid(s, "top_jacket_leather", "Кожаная куртка «Рокер»", "Чёрная косуха с серебряной фурнитурой.", 3, "#1c1c1f", "#0f0f12", "#e6e6e6", 150);
            Paid(s, "top_hoodie_neon", "Худи «Неон»", "Чёрное худи с ярко-бирюзовыми шнурками.", 2, "#17191e", "#22262e", "#22d3c5", 250);
            Paid(s, "top_coat_baron", "Пальто «Барон»", "Тёмно-фиолетовое пальто с золотом.", 11, "#2c2233", "#1c1522", "#c8a34a", 400);
            Paid(s, "top_bomber_gold", "Бомбер «Золотой стандарт»", "Золотистый бомбер с тёмной резинкой.", 8, "#b08a2e", "#2a2418", "#f5e3a3", 600);
            Paid(s, "top_jacket_royal", "Куртка «Королевская охота»", "Бордовая куртка с кремовой отделкой.", 3, "#5b1f2e", "#34101a", "#f0e0c0", 900);
            Paid(s, "top_raincoat", "Плащ «Хранитель»", "Длинный зелёный плащ с капюшоном.", 9, "#2f4a3e", "#1f3229", "#d4af37", 1400);

            // ------------------------------------------------------------
            //  НИЗ (10 + 4 + 6)
            // ------------------------------------------------------------
            s = CosmeticSlot.Bottom;
            Free(s, "bot_jeans_blue", "Джинсы синие", "Классические синие джинсы с ремнём.", 1, "#3b5a86", "#c9a24a", "#3a2a1a");
            Free(s, "bot_jeans_black", "Джинсы чёрные", "Чёрные джинсы со светлой строчкой.", 1, "#22242a", "#5a5d66", "#111216");
            Free(s, "bot_slacks_gray", "Брюки классические", "Серые брюки со стрелками.", 0, "#4a4e56", "#2e3137", "#1c1c1f");
            Free(s, "bot_cargo_khaki", "Брюки хаки", "Карго с большими накладными карманами.", 2, "#7a6f4d", "#5a5138", "#2b2b2b");
            Free(s, "bot_shorts_beach", "Шорты «Пляж»", "Светлые шорты с красным ремнём.", 3, "#d9c9a3", "#b03a2e", "#2b2b2b");
            Free(s, "bot_shorts_camo", "Шорты «Камуфляж»", "Зелёные шорты с пятнами камуфляжа.", 3, "#55613f", "#3a4429", "#2b2b2b");
            Free(s, "bot_sweatpants_gray", "Спортивки серые", "Мягкие серые штаны на резинке.", 4, "#6f7379", "#4a4d52", "#e0e0e0");
            Free(s, "bot_joggers_black", "Джоггеры с лампасами", "Чёрные джоггеры с белыми лампасами.", 8, "#1f2126", "#e8e4da", "#c9a24a");
            Free(s, "bot_work_pants", "Рабочие штаны", "Плотные коричневые штаны с ремнём.", 0, "#5a4632", "#3a2d20", "#c9a24a");
            Free(s, "bot_kilt", "Килт «Шотландец»", "Клетчатый килт с кожаным поясом.", 5, "#3f5a45", "#b03a2e", "#1c1c1f", 1);

            Ach(s, "bot_tactical", "Тактические брюки", "Тёмные брюки с наколенниками.", 9, "#2a2e33", "#17191c", "#8fd14f", AchievementId.Wave6);
            Ach(s, "bot_leather", "Кожаные штаны", "Чёрные кожаные брюки с ремнями.", 6, "#1b1a1e", "#3a3a40", "#c9a24a", AchievementId.Boss1);
            Ach(s, "bot_overalls", "Комбинезон «Механик»", "Синий комбинезон с нагрудником и лямками.", 7, "#41556b", "#2a3948", "#d9b45a", AchievementId.Coins250);
            Ach(s, "bot_harem", "Шаровары «Пират»", "Широкие бордовые шаровары с кушаком.", 5, "#5a2f3a", "#c9a24a", "#1c1c1f", AchievementId.Coins1500, 2);

            Paid(s, "bot_jeans_gold", "Джинсы «Золотая нить»", "Синие джинсы с золотой строчкой.", 1, "#2c3e5c", "#e0b84a", "#14161c", 150);
            Paid(s, "bot_joggers_neon", "Джоггеры «Неон»", "Чёрные джоггеры с бирюзовыми лампасами.", 8, "#1a1c22", "#22d3c5", "#22d3c5", 250);
            Paid(s, "bot_slacks_baron", "Брюки «Барон»", "Бордовые брюки с золотым ремнём.", 0, "#3a1f2b", "#c8a34a", "#1c1420", 400);
            Paid(s, "bot_tactical_spec", "Тактические «Спецназ»", "Чёрные тактические брюки с оранжевыми вставками.", 9, "#15171a", "#2c3036", "#ff5a2a", 600);
            Paid(s, "bot_leather_chrome", "Кожаные «Хром»", "Кожаные штаны с хромированными ремнями.", 6, "#1a1a1d", "#b8c0c8", "#e8e8e8", 900);
            Paid(s, "bot_kilt_king", "Килт «Король»", "Фиолетовый килт с золотой каймой.", 5, "#3a2450", "#d4af37", "#1c1420", 1400, 3);

            // ------------------------------------------------------------
            //  ОБУВЬ (10 + 4 + 6)
            // ------------------------------------------------------------
            s = CosmeticSlot.Shoes;
            Free(s, "sh_sneakers_white", "Кеды белые", "Простые белые кеды с тёмными шнурками.", 0, "#e8e4da", "#f5f3ee", "#2b2b2b");
            Free(s, "sh_sneakers_black", "Кеды чёрные", "Чёрные кеды с белой подошвой.", 0, "#22242a", "#e8e4da", "#111216");
            Free(s, "sh_sneakers_blue", "Кроссовки синие", "Синие кроссовки с белой подошвой.", 5, "#2f5d9a", "#e8e4da", "#b03a2e");
            Free(s, "sh_army_boots", "Ботинки армейские", "Высокие оливковые ботинки со шнуровкой.", 1, "#3f4a32", "#22281c", "#c9b37e");
            Free(s, "sh_work_boots", "Ботинки рабочие", "Коричневые рабочие ботинки с металлическим носком.", 2, "#7a5230", "#3f2a18", "#2b2b2b");
            Free(s, "sh_combat_boots", "Берцы", "Чёрные берцы с пряжками.", 7, "#1d1f22", "#3a3d42", "#b8c0c8");
            Free(s, "sh_slippers", "Тапки домашние", "Мягкие тапки, мечта выжившего.", 8, "#6b5a7a", "#d9cfc0", "#3a2f45");
            Free(s, "sh_sandals", "Сандалии", "Кожаные сандалии с ремешками.", 3, "#7a5a3a", "#3f2a18", "#d9c9a3");
            Free(s, "sh_dress_shoes", "Туфли классические", "Чёрные туфли с отполированным носком.", 4, "#18181b", "#0d0d10", "#3a3a40");
            Free(s, "sh_rubber_boots", "Резиновые сапоги", "Зелёные сапоги для любой грязи.", 6, "#2f4a32", "#1f3222", "#d9c9a3");

            Ach(s, "sh_stalker_boots", "Ботинки «Сталкер»", "Потрёпанные походные ботинки.", 1, "#4b3a28", "#2a2016", "#c9b37e", AchievementId.Coins5000);
            Ach(s, "sh_retro_sneakers", "Кеды «Ретро»", "Красные кеды с белой полосой.", 5, "#b03a2e", "#e8e4da", "#1c1c1f", AchievementId.Wave10);
            Ach(s, "sh_valenki", "Валенки", "Тёплые серые валенки.", 9, "#8f8a7a", "#5f5a4c", "#3a3428", AchievementId.Boss10);
            Ach(s, "sh_rock_boots", "Ботфорты «Рокер»", "Высокие чёрные ботфорты с пряжками.", 10, "#18181b", "#b8c0c8", "#8a1f2a", AchievementId.Coins1500);

            Paid(s, "sh_sneakers_gold", "Кроссовки «Лимитед»", "Золотые кроссовки ограниченной серии.", 5, "#c9a24a", "#f5f3ee", "#2a2418", 150);
            Paid(s, "sh_baron_shoes", "Туфли «Барон»", "Бордовые туфли с золотой пряжкой.", 4, "#3a1420", "#c8a34a", "#1c0c12", 250);
            Paid(s, "sh_spec_boots", "Берцы «Спецназ»", "Чёрные берцы с оранжевыми шнурками.", 7, "#101214", "#2a2d33", "#ff5a2a", 400);
            Paid(s, "sh_cowboy_boots", "Сапоги «Ковбой»", "Кожаные сапоги с золотой строчкой.", 2, "#6b4426", "#c9a24a", "#d9c9a3", 600);
            Paid(s, "sh_neon_sneakers", "Кеды «Неон»", "Чёрные кеды с бирюзовыми вставками.", 5, "#14161c", "#22d3c5", "#22d3c5", 900);
            Paid(s, "sh_devil_boots", "Ботфорты «Дьявол»", "Чёрные ботфорты с красными пряжками.", 10, "#1a1013", "#e03a3a", "#c9a24a", 1400);

            // ------------------------------------------------------------
            //  АКСЕССУАРЫ (10 + 4 + 6)
            // ------------------------------------------------------------
            s = CosmeticSlot.Accessory;
            Free(s, "acc_none", "Без аксессуара", "Чистый образ без деталей.", 0, "#000000");
            Free(s, "acc_glasses", "Очки в роговой оправе", "Строгие очки с прозрачными линзами.", 1, "#2a2018", "#1a1410", "#cfe0e8");
            Free(s, "acc_sunglasses", "Тёмные очки", "Классические чёрные очки.", 2, "#1c1c1f", "#0d0d10", "#30343a");
            Free(s, "acc_scarf_red", "Шарф красный", "Тёплый красный шарф с золотой нитью.", 3, "#a8322a", "#701c18", "#e0b84a");
            Free(s, "acc_scarf_green", "Шарф зелёный", "Зелёный шарф в клетку.", 3, "#3f5a45", "#2b3d2f", "#d9c9a3");
            Free(s, "acc_chain_cross", "Цепь с крестом", "Металлическая цепь с крестом.", 5, "#c9a24a", "#e0b84a", "#f5e3a3", 0);
            Free(s, "acc_watch", "Наручные часы", "Часы на левом запястье.", 8, "#2a2420", "#c9a24a", "#e8e4da");
            Free(s, "acc_headphones", "Наушники", "Большие наушники на голове.", 7, "#22242a", "#4a4f57", "#b03a2e");
            Free(s, "acc_respirator", "Респиратор", "Светлый респиратор с двумя фильтрами.", 9, "#d9d5cd", "#3a3d42", "#8f9399");
            Free(s, "acc_neckerchief", "Бандана на шее", "Красная косынка с узлом на груди.", 4, "#b03a2e", "#e8e2d2", "#701c18");

            Ach(s, "acc_backpack", "Рюкзак выжившего", "Походный рюкзак с лямками и пряжками.", 6, "#5a4a32", "#3a2f20", "#c9a24a", AchievementId.Kills150);
            Ach(s, "acc_gasmask", "Противогаз", "Противогаз с круглыми стёклами и фильтром.", 15, "#2a2e2a", "#151715", "#8fd14f", AchievementId.Wave6);
            Ach(s, "acc_cyber", "Очки «Киберпанк»", "Широкие очки с цветными линзами.", 12, "#1c1c24", "#22d3c5", "#8a6cff", AchievementId.Boss3);
            Ach(s, "acc_gold_chain", "Золотая цепь «Барон»", "Толстая золотая цепь с медальоном.", 5, "#e0b84a", "#f5e3a3", "#c9a24a", AchievementId.Coins1500, 1);

            Paid(s, "acc_courier_bag", "Сумка «Курьер»", "Сумка через плечо на широком ремне.", 14, "#4a3a2a", "#2e2318", "#c9a24a", 150);
            Paid(s, "acc_neon_headphones", "Наушники «Неон»", "Тёмные наушники с цветными чашками.", 7, "#14161c", "#22d3c5", "#8a6cff", 250);
            Paid(s, "acc_aviators", "Очки «Авиатор»", "Очки в золотой оправе с тёмными линзами.", 2, "#c9a24a", "#1c1c1f", "#3a3d42", 400);
            Paid(s, "acc_plague_mask", "Маска «Чумной доктор»", "Маска с длинным клювом и линзами.", 15, "#1c1a20", "#3a3440", "#c9a24a", 600, 1);
            Paid(s, "acc_cigar_boss", "Сигара «Босс»", "Толстая сигара в углу рта.", 10, "#6b4426", "#c9a24a", "#ff8a2a", 900);
            Paid(s, "acc_gold_reserve", "Цепь «Золотой запас»", "Массивная золотая цепь с слитками.", 5, "#f0c84a", "#fff2c0", "#ffd700", 1400, 2);

            // ------------------------------------------------------------
            //  ПРИЧЁСКА И БОРОДА (10 + 4 + 6). style — причёска, variant — борода:
            //  0 нет, 1 щетина, 2 усы, 3 эспаньолка, 4 полная, 5 длинная
            // ------------------------------------------------------------
            s = CosmeticSlot.Hair;
            Free(s, "hair_bald", "Лысый с щетиной", "Гладко выбритая голова и лёгкая щетина.", 0, "#4a382a", "#2e2218", null, 1);
            Free(s, "hair_short", "Короткая стрижка", "Аккуратные короткие волосы.", 1, "#2a1e16", "#1a120c", null, 0);
            Free(s, "hair_short_beard", "Короткая с бородой", "Короткая стрижка и густая борода.", 1, "#3a2a1e", "#22170f", null, 4);
            Free(s, "hair_medium_moustache", "Русые волосы с усами", "Волосы средней длины и пышные усы.", 2, "#8a6a42", "#5f4628", null, 2);
            Free(s, "hair_long", "Длинные волосы", "Прямые волосы до плеч.", 3, "#5a3a22", "#3a2414", null, 0);
            Free(s, "hair_ponytail_beard", "Хвост и борода", "Собранные в хвост волосы и длинная борода.", 4, "#2a1e16", "#15100b", null, 5);
            Free(s, "hair_mohawk", "Ирокез", "Выбритые виски и гребень с красными кончиками.", 5, "#1a1a1c", "#b03a2e", null, 0);
            Free(s, "hair_afro", "Афро", "Объёмная шапка кудрей и борода.", 6, "#1c1511", "#0f0b08", null, 4);
            Free(s, "hair_bun", "Пучок", "Волосы собраны в пучок на затылке.", 7, "#6b3a22", "#40200f", null, 0);
            Free(s, "hair_slick_burns", "Стрижка с бакенбардами", "Зачёс назад, бакенбарды и эспаньолка.", 8, "#3a2218", "#22130c", null, 3);

            Ach(s, "hair_gray_sage", "Седой мудрец", "Длинные седые волосы и борода до груди.", 3, "#b8bcc0", "#e0e2e4", null, AchievementId.Play60, 5);
            Ach(s, "hair_red_mohawk", "Красный ирокез", "Огненный гребень и чёрные виски.", 5, "#c0392b", "#f0a030", null, AchievementId.Kills25, 0);
            Ach(s, "hair_white_beard", "Белая борода", "Короткая стрижка и белоснежная борода.", 1, "#d9d9d4", "#b0b0aa", null, AchievementId.Kills500, 5);
            Ach(s, "hair_dreadlocks", "Дреды", "Дреды до плеч с бородой.", 10, "#2a1e16", "#6b4426", null, AchievementId.Wave3, 4);

            Paid(s, "hair_baron", "Стрижка «Барон»", "Зачёс назад с золотым отливом и эспаньолкой.", 8, "#141214", "#c9a24a", null, 150, 3);
            Paid(s, "hair_neon_mohawk", "Ирокез «Неон»", "Бирюзово-фиолетовый гребень.", 5, "#22d3c5", "#8a6cff", null, 250, 0);
            Paid(s, "hair_legend_beard", "Борода «Легенда»", "Седые волосы и длинная борода с усами.", 2, "#8f8a7a", "#d9d5cd", null, 400, 5);
            Paid(s, "hair_rock_curls", "Кудри «Рок-звезда»", "Пышные кудри и щетина.", 9, "#3a2414", "#8a5a2e", null, 600, 3);
            Paid(s, "hair_gold_afro", "Афро «Золото»", "Золотистое афро и эспаньолка.", 6, "#c9a24a", "#f5e3a3", null, 900, 3);
            Paid(s, "hair_cyber_undercut", "Андеркат «Кибер»", "Серебристый зачёс и полная борода.", 8, "#b8c0c8", "#22d3c5", null, 1400, 4);
        }
    }
}
