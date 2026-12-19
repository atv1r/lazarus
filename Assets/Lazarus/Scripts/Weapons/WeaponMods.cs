using System.Text;
using UnityEngine;

namespace Lazarus
{
    /// <summary>Категории модификаций оружия в третьем ларьке лагеря.</summary>
    public enum ModCategory { Magazine, Reload, Suppressor, Stock, Optic, Muzzle, Trigger }

    /// <summary>Тип реальной детали — от него зависят и название, и то, как деталь выглядит на конкретном стволе.</summary>
    public enum ModVisual
    {
        None,

        // Магазины
        MagPistol,        // выступающая пятка магазина в рукоятке
        MagPistolExt,     // удлинённый магазин из рукоятки
        MagPistolDrum,    // барабан под рукояткой (Glock 18)
        MagSMGStick,      // прямой магазин в шахте ПП
        MagSMGStickLong,  // длинный магазин ПП
        MagSMGDrum,       // барабан ПП
        MagSMGQuad,       // сдвоенный/четверной магазин ПП
        MagRifleBox,      // коробчатый магазин винтовки
        MagRifleBoxLong,  // увеличенный короб
        MagRifleQuad,     // сдвоенный магазин (coupler)
        MagRifleDrum,     // барабан винтовки
        MagSniperBox,     // короб снайперской винтовки
        MagShotgunTube,   // трубчатый подствольный магазин
        MagShotgunDrum,   // барабан AA-12
        MagBeltBox,       // короб пулемёта
        MagMinigunBox,    // боеукладка минигана
        MagTopP90,        // верхний магазин P90
        MagCell,          // энергоячейка

        // Приклады
        StockButtpad,     // резиновый затыльник
        StockTactical,    // тактический приклад с щекой
        StockCheek,       // приклад с повышенной щекой
        StockSkeleton,    // скелетный/раскладной приклад
        StockHeavy,       // тяжёлый стабилизирующий приклад

        // Оптика
        OpticFiber,       // волоконная мушка
        OpticMicroDot,    // мини-коллиматор
        OpticReflex,      // открытый коллиматор
        OpticHolo,        // голографический прицел
        OpticPrism,       // призматический прицел
        OpticScope,       // оптический прицел
        OpticLongScope,   // длинный снайперский прицел
        OpticLeaf,        // рамочный/листовой прицел гранатомёта
        OpticDigital,     // цифровой/электронный прицел

        // Дульные устройства
        MuzzleCompensator,
        MuzzleBrake,
        MuzzleBarrel,
        MuzzleChoke,
        MuzzleCoil,
        MuzzleEmitter,

        // Глушители
        SuppressorShort,
        SuppressorLong,
        SuppressorIntegral,

        // УСМ
        TriggerLight,
        TriggerMatch,
        TriggerElectronic,

        // Перезарядка
        ReloadMagwell,
        ReloadGrip,
        ReloadSpeedloader,
        ReloadShells,
        ReloadCrank,
        ReloadCell,
        ReloadBelt,
        ReloadCrossbow
    }

    /// <summary>Один конкретный предмет-модификация со своими характеристиками.</summary>
    public class WeaponModTier
    {
        public int tier;
        public ModCategory category;
        public ModVisual visual;
        public string name;
        public string effect;
        public string flavor;
        public int coins;
        public int scrap;
        public int minWave;
        /// <summary>Целевая ёмкость магазина для этой детали (0 — не магазин).</summary>
        public int targetCapacity;

        // Характеристики предмета: множители к базовым параметрам оружия.
        public float capacityBonus;   // + доля к ёмкости магазина
        public float reloadMul = 1f;   // <1 — быстрее перезарядка
        public float damageMul = 1f;   // <1 — урон ниже
        public float spreadMul = 1f;   // <1 — точнее
        public float recoilMul = 1f;   // <1 — отдача меньше
        public float rangeMul = 1f;
        public float fireRateMul = 1f; // <1 — выше скорострельность (короче интервал)
        public float flashMul = 1f;    // <1 — тише и меньше вспышка
        public float adsFovDelta;      // на сколько градусов сужается обзор в ADS
        public float sensMul = 1f;     // множитель чувствительности в ADS
    }

    public class WeaponModCategory
    {
        public ModCategory category;
        public string title;
        public string shortTitle;
        public string description;
        public string icon; // короткая метка для списка
        public WeaponModTier[] tiers;
    }

    /// <summary>
    /// Мастерская модификаций: общие метаданные категорий и цены. Конкретные предметы
    /// строятся индивидуально под каждый ствол (см. WeaponModProfiles.cs): пистолету не
    /// предлагается приклад или снайперская труба, револьверу — магазин, дробовику — глушитель,
    /// а ёмкость магазинов соответствует реальным увеличенным магазинам для этого оружия.
    /// </summary>
    public static partial class WeaponMods
    {
        public const int MaxTier = 12;

        private static readonly int[] WaveGate = { 1, 2, 3, 5, 7, 9, 12, 15, 18, 22, 26, 30 };

        private static readonly WeaponModCategory[] All = BuildCategories();

        /// <summary>Нейтральная «заводская деталь»: множители 1, бонусов нет (когда категория не установлена).</summary>
        private static readonly WeaponModTier NeutralTier = new WeaponModTier
        {
            tier = 0,
            category = ModCategory.Magazine,
            visual = ModVisual.None,
            name = "Заводская деталь",
            effect = "Без модификации",
            flavor = string.Empty,
            minWave = 1
        };

        public static WeaponModTier Neutral => NeutralTier;

        public static WeaponModCategory[] Categories => All;
        public static int Count => All.Length;

        public static WeaponModCategory Get(ModCategory category)
        {
            for (int i = 0; i < All.Length; i++)
                if (All[i].category == category) return All[i];
            return All[0];
        }

        public static int IndexOf(ModCategory category)
        {
            for (int i = 0; i < All.Length; i++)
                if (All[i].category == category) return i;
            return 0;
        }

        /// <summary>Множитель цены за редкость оружия: легендарное модернизировать заметно дороже.</summary>
        public static float PriceMultiplier(WeaponDef def)
        {
            if (def == null) return 1f;
            switch (def.rarity)
            {
                case Rarity.Uncommon: return 1.2f;
                case Rarity.Rare: return 1.5f;
                case Rarity.Epic: return 1.9f;
                case Rarity.Legendary: return 2.6f;
                default: return 1f;
            }
        }

        public static void PriceFor(WeaponDef def, WeaponModTier tier, out int coins, out int scrap)
        {
            float mul = PriceMultiplier(def);
            coins = Mathf.RoundToInt(tier.coins * mul);
            scrap = Mathf.RoundToInt(tier.scrap * mul);
        }

        private static int BaseCoins(int tier) => 70 * tier + 50 * (tier - 1) * (tier - 1);
        private static int BaseScrap(int tier) => 14 * tier + 7 * (tier - 1) * (tier - 1);

        private static string Pct(float mul)
        {
            float p = (mul - 1f) * 100f;
            if (Mathf.Abs(p) < 0.05f) return "0%";
            return (p > 0f ? "+" : "−") + Mathf.Abs(p).ToString("0.#") + "%";
        }

        private static string BuildEffect(ModCategory cat, WeaponModTier t)
        {
            var sb = new StringBuilder();
            switch (cat)
            {
                case ModCategory.Magazine:
                    sb.Append("Ёмкость магазина +").Append((t.capacityBonus * 100f).ToString("0")).Append("%");
                    if (t.targetCapacity > 0) sb.Append(" (").Append(t.targetCapacity).Append(" патр.)");
                    if (t.reloadMul > 1.001f) sb.Append(" · перезарядка ").Append(Pct(t.reloadMul)).Append(" (медленнее)");
                    if (t.recoilMul > 1.001f) sb.Append(" · отдача ").Append(Pct(t.recoilMul)).Append(" (хуже)");
                    break;
                case ModCategory.Reload:
                    sb.Append("Перезарядка ").Append(Pct(t.reloadMul)).Append(" (быстрее)");
                    if (t.spreadMul < 0.999f) sb.Append(" · разброс ").Append(Pct(t.spreadMul));
                    break;
                case ModCategory.Suppressor:
                    sb.Append("Разброс ").Append(Pct(t.spreadMul)).Append(" · отдача ").Append(Pct(t.recoilMul))
                      .Append(" · вспышка ").Append(Pct(t.flashMul));
                    if (t.damageMul < 0.999f) sb.Append("\nУрон ").Append(Pct(t.damageMul)).Append(" (тяжелее глушитель — слабее пуля)");
                    if (t.rangeMul < 0.999f) sb.Append(" · дальность ").Append(Pct(t.rangeMul));
                    break;
                case ModCategory.Stock:
                    sb.Append("Отдача ").Append(Pct(t.recoilMul)).Append(" · разброс ").Append(Pct(t.spreadMul))
                      .Append(" · чувствительность в ADS ").Append(Pct(t.sensMul));
                    if (t.reloadMul > 1.001f) sb.Append("\nПерезарядка ").Append(Pct(t.reloadMul)).Append(" (тяжелее оружие — медленнее)");
                    break;
                case ModCategory.Optic:
                    sb.Append("Приближение в ADS: FOV −").Append(t.adsFovDelta.ToString("0.#")).Append("°")
                      .Append(" · чувствительность ").Append(Pct(t.sensMul))
                      .Append(" · разброс ").Append(Pct(t.spreadMul));
                    break;
                case ModCategory.Muzzle:
                    sb.Append("Урон ").Append(Pct(t.damageMul)).Append(" · дальность ").Append(Pct(t.rangeMul))
                      .Append(" · разброс ").Append(Pct(t.spreadMul));
                    if (t.recoilMul > 1.001f) sb.Append("\nОтдача ").Append(Pct(t.recoilMul)).Append(" (мощнее ствол — сильнее бьёт)");
                    break;
                case ModCategory.Trigger:
                    sb.Append("Скорострельность ").Append(Pct(1f / Mathf.Max(0.01f, t.fireRateMul))).Append(" (интервал ").Append(Pct(t.fireRateMul)).Append(")");
                    sb.Append("\nРазброс ").Append(Pct(t.spreadMul)).Append(" (хуже) · отдача ").Append(Pct(t.recoilMul)).Append(" (хуже)");
                    break;
            }
            return sb.ToString();
        }

        private static WeaponModCategory[] BuildCategories()
        {
            return new[]
            {
                new WeaponModCategory
                {
                    category = ModCategory.Magazine, title = "Магазины", shortTitle = "Магазин", icon = "МАГ",
                    description = "Реальные увеличенные магазины для конкретного ствола: пятка в рукоятке, длинный магазин, барабан, трубка дробовика, короб пулемёта или энергоячейка. Больше патронов — тяжелее перезарядка.",
                    tiers = new WeaponModTier[0]
                },
                new WeaponModCategory
                {
                    category = ModCategory.Reload, title = "Скоростная перезарядка", shortTitle = "Перезарядка", icon = "ПЕРЕЗ",
                    description = "Магазинная шахта, эргономичная рукоятка, спидлоадер, патронташ, ворот взвода или быстросъёмная ячейка — перезарядка быстрее, оружие чуть точнее.",
                    tiers = new WeaponModTier[0]
                },
                new WeaponModCategory
                {
                    category = ModCategory.Suppressor, title = "Глушители", shortTitle = "Глушитель", icon = "ГЛУШ",
                    description = "Короткий или длинный саундмодератор, а для подходящих стволов — интегральный кожух. Меньше вспышка, отдача и разброс; тяжёлые модели немного снижают урон и дальность. Не ставится на револьверы, дробовики, энергию и гранатомёты.",
                    tiers = new WeaponModTier[0]
                },
                new WeaponModCategory
                {
                    category = ModCategory.Stock, title = "Приклады", shortTitle = "Приклад", icon = "ПРИК",
                    description = "Затыльник, щека, тактический или тяжёлый приклад. Гасит отдачу и раскачку. Пистолетам приклады не ставятся — только ПП, дробовикам, винтовкам, снайперским винтовкам и пулемётам.",
                    tiers = new WeaponModTier[0]
                },
                new WeaponModCategory
                {
                    category = ModCategory.Optic, title = "Прицельные приспособления", shortTitle = "Оптика", icon = "ОПТ",
                    description = "От волоконной мушки и мини-коллиматора до призматического и снайперского прицела. Ассортимент зависит от ствола: на пистолет не поставить снайперскую трубу. Оптика не перекрывает центр обзора в ADS.",
                    tiers = new WeaponModTier[0]
                },
                new WeaponModCategory
                {
                    category = ModCategory.Muzzle, title = "Дула и стволы", shortTitle = "Дуло", icon = "ДУЛО",
                    description = "Компенсатор, дульный тормоз, удлинённый ствол, чок для дробовика, усилитель катушек рельсотрона или эмиттер плазмы. Мощнее и дальнобойнее выстрел, но отдача выше.",
                    tiers = new WeaponModTier[0]
                },
                new WeaponModCategory
                {
                    category = ModCategory.Trigger, title = "Ударно-спусковой механизм", shortTitle = "УСМ", icon = "УСМ",
                    description = "Облегчённый, матчевый или электронный УСМ: выше темп огня ценой разброса и отдачи. Для энергетического оружия и минигана — электронные блоки управления.",
                    tiers = new WeaponModTier[0]
                }
            };
        }
    }
}
