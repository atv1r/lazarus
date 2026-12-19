using System.Collections.Generic;
using UnityEngine;
using V = Lazarus.ModVisual;

namespace Lazarus
{
    /// <summary>
    /// По-оружийные наборы модификаций. У каждого ствола свой список допустимых категорий,
    /// свои реальные типы деталей и свои объёмы магазинов: пистолету не предлагается приклад
    /// или снайперская труба, револьверу — магазин, дробовику — глушитель, а АК получает
    /// короба на 40/45, сдвоенный магазин и барабаны на 75/100, а не абстрактный «+2 к магазину».
    /// </summary>
    public static partial class WeaponMods
    {
        private static readonly Dictionary<string, WeaponModCategory[]> ProfileCache = new Dictionary<string, WeaponModCategory[]>();

        // ------------------------------------------------------------------
        //  Публичный доступ к каталогу конкретного оружия
        // ------------------------------------------------------------------

        public static WeaponModCategory[] ProfileFor(WeaponDef def)
        {
            if (def == null) return new WeaponModCategory[0];
            if (ProfileCache.TryGetValue(def.id, out var profile)) return profile;
            profile = BuildProfile(def);
            ProfileCache[def.id] = profile;
            return profile;
        }

        private static WeaponModCategory FindCategory(WeaponModCategory[] profile, ModCategory category)
        {
            if (profile == null) return null;
            for (int i = 0; i < profile.Length; i++)
                if (profile[i].category == category) return profile[i];
            return null;
        }

        public static WeaponModTier[] Tiers(WeaponDef def, ModCategory category)
        {
            WeaponModCategory cat = FindCategory(ProfileFor(def), category);
            return cat != null && cat.tiers != null ? cat.tiers : new WeaponModTier[0];
        }

        public static int MaxTierFor(WeaponDef def, ModCategory category)
        {
            if (def == null) return 0;
            return Tiers(def, category).Length;
        }

        public static bool Supports(WeaponDef def, ModCategory category)
        {
            return MaxTierFor(def, category) > 0;
        }

        public static int TotalFor(WeaponDef def)
        {
            WeaponModCategory[] profile = ProfileFor(def);
            int total = 0;
            for (int i = 0; i < profile.Length; i++) total += profile[i].tiers.Length;
            return total;
        }

        /// <summary>Конкретный предмет категории у конкретного ствола (уровень 1..N).</summary>
        public static WeaponModTier GetTier(WeaponDef def, ModCategory category, int level)
        {
            if (def == null || level <= 0) return NeutralTier;
            WeaponModTier[] tiers = Tiers(def, category);
            if (tiers.Length == 0) return NeutralTier;
            return tiers[Mathf.Clamp(level, 1, tiers.Length) - 1];
        }

        /// <summary>Визуальный тип установленной оптики (с учётом заводской оптики у снайперских стволов).</summary>
        public static ModVisual ActiveOpticVisual(string weaponId, int[] mods)
        {
            if (string.IsNullOrEmpty(weaponId)) return V.None;
            WeaponDef def = WeaponDatabase.ById(weaponId);
            int lvl = mods != null && mods.Length > (int)ModCategory.Optic ? mods[(int)ModCategory.Optic] : 0;
            if (lvl > 0)
            {
                WeaponModTier t = GetTier(def, ModCategory.Optic, lvl);
                if (t.visual != V.None) return t.visual;
            }
            // Заводская снайперская оптика у стволов, которые без модификации приходят с прицелом.
            if (lvl <= 0 && WeaponModelFactory.IsScoped(weaponId)) return V.OpticScope;
            return V.None;
        }

        /// <summary>Оптика, через которую действительно смотрят как через трубу/прицел (а не коллиматор или мушка).</summary>
        public static bool IsScopeVisual(ModVisual visual)
        {
            return visual == V.OpticScope || visual == V.OpticLongScope || visual == V.OpticDigital;
        }

        // ------------------------------------------------------------------
        //  Конструкторы категорий
        // ------------------------------------------------------------------

        private static WeaponModCategory Cat(ModCategory category, params V[] visuals)
        {
            return new WeaponModCategory { category = category, tiers = new WeaponModTier[visuals.Length] };
        }

        private static WeaponModCategory Mag(params V[] visualsAndCaps)
        {
            return new WeaponModCategory { category = ModCategory.Magazine };
        }

        private static WeaponModCategory Mag(V[] visuals, params int[] caps)
        {
            var cat = new WeaponModCategory { category = ModCategory.Magazine, tiers = new WeaponModTier[Mathf.Min(visuals.Length, caps.Length)] };
            for (int i = 0; i < cat.tiers.Length; i++)
                cat.tiers[i] = new WeaponModTier { tier = i + 1, category = ModCategory.Magazine, visual = visuals[i], targetCapacity = caps[i] };
            return cat;
        }

        private static WeaponModCategory Simple(ModCategory category, params V[] visuals)
        {
            var cat = new WeaponModCategory { category = category, tiers = new WeaponModTier[visuals.Length] };
            for (int i = 0; i < visuals.Length; i++)
                cat.tiers[i] = new WeaponModTier { tier = i + 1, category = category, visual = visuals[i] };
            return cat;
        }

        private static WeaponModCategory[] P(WeaponDef def, params WeaponModCategory[] cats)
        {
            // Пустые категории не храним: мастерская сама скажет «не подходит для этого ствола».
            var list = new List<WeaponModCategory>();
            for (int i = 0; i < cats.Length; i++)
            {
                if (cats[i] == null || cats[i].tiers == null || cats[i].tiers.Length == 0) continue;
                for (int t = 0; t < cats[i].tiers.Length; t++)
                {
                    WeaponModTier tier = cats[i].tiers[t];
                    tier.tier = t + 1;
                    tier.category = cats[i].category;
                    tier.minWave = WaveGate[Mathf.Min(t, WaveGate.Length - 1)];
                    tier.coins = BaseCoins(tier.tier);
                    tier.scrap = BaseScrap(tier.tier);
                    FillStats(def, tier, t, cats[i]);
                    tier.name = NameFor(def, tier, cats[i].tiers, t);
                    tier.flavor = FlavorFor(def, tier);
                    tier.effect = BuildEffect(tier.category, tier);
                }
                list.Add(cats[i]);
            }
            return list.ToArray();
        }

        private static WeaponModCategory[] BuildProfile(WeaponDef def)
        {
            if (def == null || def.kind == WeaponKind.Melee) return new WeaponModCategory[0];

            switch (def.id)
            {
                // ======================== ПИСТОЛЕТЫ ========================
                case "pistol":
                    return P(def,
                        Mag(new[] { V.MagPistol, V.MagPistol, V.MagPistol, V.MagPistolExt, V.MagPistolDrum }, 15, 17, 20, 30, 50),
                        Simple(ModCategory.Reload, V.ReloadMagwell, V.ReloadGrip),
                        Simple(ModCategory.Suppressor, V.SuppressorShort, V.SuppressorLong),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticMicroDot, V.OpticReflex),
                        Simple(ModCategory.Muzzle, V.MuzzleCompensator, V.MuzzleBrake),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                case "m1911":
                    return P(def,
                        Mag(new[] { V.MagPistol, V.MagPistol, V.MagPistolExt, V.MagPistolExt, V.MagPistolDrum }, 8, 10, 15, 22, 30),
                        Simple(ModCategory.Reload, V.ReloadMagwell, V.ReloadGrip),
                        Simple(ModCategory.Suppressor, V.SuppressorShort, V.SuppressorLong),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticMicroDot, V.OpticReflex),
                        Simple(ModCategory.Muzzle, V.MuzzleCompensator, V.MuzzleBrake),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                case "revolver":
                    return P(def,
                        Simple(ModCategory.Reload, V.ReloadSpeedloader, V.ReloadGrip),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticMicroDot, V.OpticReflex),
                        Simple(ModCategory.Muzzle, V.MuzzleCompensator, V.MuzzleBrake),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                case "glock18":
                    return P(def,
                        Mag(new[] { V.MagPistol, V.MagPistol, V.MagPistolExt, V.MagPistolDrum }, 24, 33, 50, 100),
                        Simple(ModCategory.Reload, V.ReloadMagwell, V.ReloadGrip),
                        Simple(ModCategory.Suppressor, V.SuppressorShort, V.SuppressorLong),
                        Simple(ModCategory.Stock, V.StockSkeleton, V.StockTactical),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticMicroDot, V.OpticReflex),
                        Simple(ModCategory.Muzzle, V.MuzzleCompensator, V.MuzzleBrake),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                case "deagle":
                    return P(def,
                        Mag(new[] { V.MagPistol, V.MagPistol, V.MagPistolExt }, 9, 10, 12),
                        Simple(ModCategory.Reload, V.ReloadMagwell, V.ReloadGrip),
                        Simple(ModCategory.Suppressor, V.SuppressorShort, V.SuppressorLong),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticMicroDot, V.OpticReflex),
                        Simple(ModCategory.Muzzle, V.MuzzleCompensator, V.MuzzleBrake),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                // ======================== ПИСТОЛЕТЫ-ПУЛЕМЁТЫ ========================
                case "mac10":
                    return P(def,
                        Mag(new[] { V.MagSMGStick, V.MagSMGStick, V.MagSMGStickLong, V.MagSMGDrum }, 30, 32, 40, 50),
                        Simple(ModCategory.Reload, V.ReloadMagwell, V.ReloadGrip),
                        Simple(ModCategory.Suppressor, V.SuppressorShort, V.SuppressorLong),
                        Simple(ModCategory.Stock, V.StockSkeleton, V.StockTactical),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticMicroDot, V.OpticReflex),
                        Simple(ModCategory.Muzzle, V.MuzzleCompensator, V.MuzzleBrake),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                case "smg":
                    return P(def,
                        Mag(new[] { V.MagSMGStick, V.MagSMGStickLong, V.MagSMGDrum }, 33, 40, 50),
                        Simple(ModCategory.Reload, V.ReloadMagwell, V.ReloadGrip),
                        Simple(ModCategory.Suppressor, V.SuppressorShort, V.SuppressorLong),
                        Simple(ModCategory.Stock, V.StockSkeleton, V.StockTactical),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticMicroDot, V.OpticReflex, V.OpticHolo),
                        Simple(ModCategory.Muzzle, V.MuzzleCompensator, V.MuzzleBrake),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                case "mp5":
                    return P(def,
                        Mag(new[] { V.MagSMGStickLong, V.MagSMGDrum, V.MagSMGQuad }, 40, 50, 60),
                        Simple(ModCategory.Reload, V.ReloadMagwell, V.ReloadGrip),
                        Simple(ModCategory.Suppressor, V.SuppressorShort, V.SuppressorLong),
                        Simple(ModCategory.Stock, V.StockTactical, V.StockHeavy),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticMicroDot, V.OpticReflex, V.OpticHolo),
                        Simple(ModCategory.Muzzle, V.MuzzleCompensator, V.MuzzleBrake),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                case "uzi":
                    return P(def,
                        Mag(new[] { V.MagSMGStick, V.MagSMGStickLong, V.MagSMGDrum, V.MagSMGDrum }, 40, 50, 70, 100),
                        Simple(ModCategory.Reload, V.ReloadMagwell, V.ReloadGrip),
                        Simple(ModCategory.Suppressor, V.SuppressorShort, V.SuppressorLong),
                        Simple(ModCategory.Stock, V.StockSkeleton, V.StockTactical),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticMicroDot, V.OpticReflex),
                        Simple(ModCategory.Muzzle, V.MuzzleCompensator, V.MuzzleBrake),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                case "ump45":
                    return P(def,
                        Mag(new[] { V.MagSMGStick, V.MagSMGStickLong, V.MagSMGDrum }, 30, 40, 50),
                        Simple(ModCategory.Reload, V.ReloadMagwell, V.ReloadGrip),
                        Simple(ModCategory.Suppressor, V.SuppressorShort, V.SuppressorLong),
                        Simple(ModCategory.Stock, V.StockSkeleton, V.StockTactical),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticMicroDot, V.OpticReflex, V.OpticHolo),
                        Simple(ModCategory.Muzzle, V.MuzzleCompensator, V.MuzzleBrake),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                case "p90":
                    return P(def,
                        Mag(new[] { V.MagTopP90, V.MagTopP90 }, 60, 70),
                        Simple(ModCategory.Reload, V.ReloadMagwell, V.ReloadGrip),
                        Simple(ModCategory.Suppressor, V.SuppressorShort, V.SuppressorLong),
                        Simple(ModCategory.Stock, V.StockButtpad, V.StockCheek),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticMicroDot, V.OpticReflex, V.OpticHolo),
                        Simple(ModCategory.Muzzle, V.MuzzleCompensator, V.MuzzleBrake),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                // ======================== ДРОБОВИКИ ========================
                case "sawedoff":
                    return P(def,
                        Simple(ModCategory.Reload, V.ReloadShells, V.ReloadGrip),
                        Simple(ModCategory.Optic, V.OpticFiber),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                case "shotgun":
                    return P(def,
                        Mag(new[] { V.MagShotgunTube, V.MagShotgunTube, V.MagShotgunTube }, 8, 9, 10),
                        Simple(ModCategory.Reload, V.ReloadShells, V.ReloadGrip),
                        Simple(ModCategory.Stock, V.StockButtpad, V.StockCheek, V.StockTactical),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticMicroDot, V.OpticReflex),
                        Simple(ModCategory.Muzzle, V.MuzzleChoke, V.MuzzleChoke, V.MuzzleChoke),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                case "benelli":
                    return P(def,
                        Mag(new[] { V.MagShotgunTube, V.MagShotgunTube, V.MagShotgunTube }, 9, 10, 12),
                        Simple(ModCategory.Reload, V.ReloadShells, V.ReloadGrip),
                        Simple(ModCategory.Stock, V.StockButtpad, V.StockCheek, V.StockTactical),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticMicroDot, V.OpticReflex),
                        Simple(ModCategory.Muzzle, V.MuzzleChoke, V.MuzzleChoke, V.MuzzleChoke),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                case "spas":
                    return P(def,
                        Mag(new[] { V.MagShotgunTube, V.MagShotgunTube, V.MagShotgunTube }, 9, 10, 12),
                        Simple(ModCategory.Reload, V.ReloadShells, V.ReloadGrip),
                        Simple(ModCategory.Stock, V.StockSkeleton, V.StockTactical, V.StockHeavy),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticMicroDot, V.OpticReflex),
                        Simple(ModCategory.Muzzle, V.MuzzleChoke, V.MuzzleChoke, V.MuzzleChoke),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                case "aa12":
                    return P(def,
                        Mag(new[] { V.MagShotgunDrum, V.MagShotgunDrum, V.MagShotgunDrum }, 12, 20, 32),
                        Simple(ModCategory.Reload, V.ReloadMagwell, V.ReloadGrip),
                        Simple(ModCategory.Stock, V.StockButtpad, V.StockTactical, V.StockHeavy),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticMicroDot, V.OpticReflex, V.OpticHolo),
                        Simple(ModCategory.Muzzle, V.MuzzleBrake, V.MuzzleChoke),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                // ======================== ВИНТОВКИ ========================
                case "m1carbine":
                    return P(def,
                        Mag(new[] { V.MagRifleBox, V.MagRifleBox, V.MagRifleBox, V.MagRifleBox }, 10, 15, 20, 30),
                        Simple(ModCategory.Reload, V.ReloadMagwell, V.ReloadGrip),
                        Simple(ModCategory.Suppressor, V.SuppressorShort, V.SuppressorLong),
                        Simple(ModCategory.Stock, V.StockButtpad, V.StockCheek, V.StockTactical),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticMicroDot, V.OpticReflex, V.OpticScope),
                        Simple(ModCategory.Muzzle, V.MuzzleCompensator, V.MuzzleBrake),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                case "ak":
                    return P(def,
                        Mag(new[] { V.MagRifleBox, V.MagRifleBoxLong, V.MagRifleQuad, V.MagRifleDrum, V.MagRifleDrum }, 40, 45, 60, 75, 100),
                        Simple(ModCategory.Reload, V.ReloadMagwell, V.ReloadGrip),
                        Simple(ModCategory.Suppressor, V.SuppressorShort, V.SuppressorLong),
                        Simple(ModCategory.Stock, V.StockButtpad, V.StockCheek, V.StockTactical),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticMicroDot, V.OpticReflex, V.OpticHolo, V.OpticPrism, V.OpticScope),
                        Simple(ModCategory.Muzzle, V.MuzzleCompensator, V.MuzzleBrake),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                case "m4":
                    return P(def,
                        Mag(new[] { V.MagRifleBox, V.MagRifleDrum, V.MagRifleDrum }, 40, 60, 100),
                        Simple(ModCategory.Reload, V.ReloadMagwell, V.ReloadGrip),
                        Simple(ModCategory.Suppressor, V.SuppressorShort, V.SuppressorLong),
                        Simple(ModCategory.Stock, V.StockButtpad, V.StockTactical, V.StockCheek, V.StockHeavy),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticMicroDot, V.OpticReflex, V.OpticHolo, V.OpticPrism, V.OpticScope),
                        Simple(ModCategory.Muzzle, V.MuzzleCompensator, V.MuzzleBrake),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                case "sks":
                    return P(def,
                        Mag(new[] { V.MagRifleBox, V.MagRifleBox, V.MagRifleBox }, 20, 30, 40),
                        Simple(ModCategory.Reload, V.ReloadMagwell, V.ReloadGrip),
                        Simple(ModCategory.Suppressor, V.SuppressorShort, V.SuppressorLong),
                        Simple(ModCategory.Stock, V.StockButtpad, V.StockCheek, V.StockTactical),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticMicroDot, V.OpticReflex, V.OpticScope),
                        Simple(ModCategory.Muzzle, V.MuzzleCompensator, V.MuzzleBrake),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                case "winchester":
                    return P(def,
                        Mag(new[] { V.MagShotgunTube, V.MagShotgunTube }, 10, 12),
                        Simple(ModCategory.Reload, V.ReloadShells, V.ReloadGrip),
                        Simple(ModCategory.Stock, V.StockButtpad, V.StockCheek),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticMicroDot, V.OpticReflex, V.OpticScope),
                        Simple(ModCategory.Muzzle, V.MuzzleCompensator, V.MuzzleBrake),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                case "scar":
                    return P(def,
                        Mag(new[] { V.MagRifleBox, V.MagRifleBoxLong, V.MagRifleQuad, V.MagRifleDrum }, 25, 30, 40, 50),
                        Simple(ModCategory.Reload, V.ReloadMagwell, V.ReloadGrip),
                        Simple(ModCategory.Suppressor, V.SuppressorShort, V.SuppressorLong),
                        Simple(ModCategory.Stock, V.StockButtpad, V.StockTactical, V.StockCheek, V.StockHeavy),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticMicroDot, V.OpticReflex, V.OpticHolo, V.OpticPrism, V.OpticScope),
                        Simple(ModCategory.Muzzle, V.MuzzleCompensator, V.MuzzleBrake),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                case "asval":
                    return P(def,
                        Mag(new[] { V.MagRifleBox, V.MagRifleBoxLong }, 30, 40),
                        Simple(ModCategory.Reload, V.ReloadMagwell, V.ReloadGrip),
                        Simple(ModCategory.Suppressor, V.SuppressorIntegral),
                        Simple(ModCategory.Stock, V.StockSkeleton, V.StockCheek),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticMicroDot, V.OpticReflex, V.OpticPrism, V.OpticScope),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                // ======================== СНАЙПЕРСКИЕ ========================
                case "sniper":
                    return P(def,
                        Mag(new[] { V.MagSniperBox }, 10),
                        Simple(ModCategory.Reload, V.ReloadMagwell, V.ReloadGrip),
                        Simple(ModCategory.Suppressor, V.SuppressorShort, V.SuppressorLong),
                        Simple(ModCategory.Stock, V.StockButtpad, V.StockCheek, V.StockHeavy),
                        Simple(ModCategory.Optic, V.OpticScope, V.OpticLongScope, V.OpticDigital),
                        Simple(ModCategory.Muzzle, V.MuzzleBrake, V.MuzzleBarrel),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                case "railgun":
                    return P(def,
                        Mag(new[] { V.MagCell, V.MagCell, V.MagCell }, 6, 8, 10),
                        Simple(ModCategory.Reload, V.ReloadCell, V.ReloadGrip),
                        Simple(ModCategory.Stock, V.StockButtpad, V.StockCheek, V.StockHeavy),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticDigital, V.OpticScope, V.OpticLongScope),
                        Simple(ModCategory.Muzzle, V.MuzzleCoil, V.MuzzleCoil, V.MuzzleCoil),
                        Simple(ModCategory.Trigger, V.TriggerElectronic, V.TriggerMatch));

                case "barrett":
                    return P(def,
                        Mag(new[] { V.MagSniperBox, V.MagSniperBox }, 15, 20),
                        Simple(ModCategory.Reload, V.ReloadMagwell, V.ReloadGrip),
                        Simple(ModCategory.Suppressor, V.SuppressorShort, V.SuppressorLong),
                        Simple(ModCategory.Stock, V.StockButtpad, V.StockCheek, V.StockHeavy),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticScope, V.OpticLongScope, V.OpticDigital),
                        Simple(ModCategory.Muzzle, V.MuzzleBrake, V.MuzzleBarrel),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                // ======================== ПУЛЕМЁТЫ ========================
                case "lmg":
                    return P(def,
                        Mag(new[] { V.MagBeltBox, V.MagBeltBox }, 150, 200),
                        Simple(ModCategory.Reload, V.ReloadBelt, V.ReloadGrip),
                        Simple(ModCategory.Suppressor, V.SuppressorShort, V.SuppressorLong),
                        Simple(ModCategory.Stock, V.StockButtpad, V.StockCheek, V.StockHeavy),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticReflex, V.OpticHolo, V.OpticScope),
                        Simple(ModCategory.Muzzle, V.MuzzleCompensator, V.MuzzleBrake),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                case "minigun":
                    return P(def,
                        Mag(new[] { V.MagMinigunBox, V.MagMinigunBox, V.MagMinigunBox }, 400, 600, 800),
                        Simple(ModCategory.Reload, V.ReloadBelt, V.ReloadCrank),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticReflex, V.OpticHolo),
                        Simple(ModCategory.Muzzle, V.MuzzleCompensator, V.MuzzleBrake),
                        Simple(ModCategory.Trigger, V.TriggerElectronic, V.TriggerMatch));

                // ======================== ГРАНАТОМЁТЫ ========================
                case "gl":
                    return P(def,
                        Simple(ModCategory.Reload, V.ReloadGrip),
                        Simple(ModCategory.Stock, V.StockButtpad, V.StockTactical),
                        Simple(ModCategory.Optic, V.OpticLeaf, V.OpticReflex),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                case "rpg":
                    return P(def,
                        Simple(ModCategory.Reload, V.ReloadGrip),
                        Simple(ModCategory.Optic, V.OpticLeaf, V.OpticScope),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                // ======================== ОСОБОЕ ========================
                case "crossbow":
                    return P(def,
                        Simple(ModCategory.Reload, V.ReloadCrossbow, V.ReloadGrip),
                        Simple(ModCategory.Stock, V.StockButtpad, V.StockCheek, V.StockTactical),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticMicroDot, V.OpticReflex, V.OpticScope),
                        Simple(ModCategory.Trigger, V.TriggerLight, V.TriggerMatch));

                case "plasma":
                    return P(def,
                        Mag(new[] { V.MagCell, V.MagCell, V.MagCell }, 30, 36, 48),
                        Simple(ModCategory.Reload, V.ReloadCell, V.ReloadGrip),
                        Simple(ModCategory.Stock, V.StockButtpad, V.StockCheek, V.StockTactical),
                        Simple(ModCategory.Optic, V.OpticFiber, V.OpticMicroDot, V.OpticDigital, V.OpticScope),
                        Simple(ModCategory.Muzzle, V.MuzzleEmitter, V.MuzzleEmitter, V.MuzzleEmitter),
                        Simple(ModCategory.Trigger, V.TriggerElectronic, V.TriggerMatch));

                default:
                    return new WeaponModCategory[0];
            }
        }

        // ------------------------------------------------------------------
        //  Характеристики
        // ------------------------------------------------------------------

        private static void FillStats(WeaponDef def, WeaponModTier t, int index, WeaponModCategory cat)
        {
            int step = t.tier;
            switch (t.category)
            {
                case ModCategory.Magazine:
                    int baseCap = Mathf.Max(1, def.magazine);
                    int target = Mathf.Max(baseCap + 1, t.targetCapacity);
                    t.targetCapacity = target;
                    t.capacityBonus = (float)target / baseCap - 1f;
                    t.reloadMul = 1f + Mathf.Min(0.5f, 0.035f * Mathf.Sqrt(t.capacityBonus * 2f) + 0.01f * step);
                    t.recoilMul = 1f + Mathf.Min(0.28f, 0.03f * Mathf.Sqrt(t.capacityBonus));
                    break;

                case ModCategory.Reload:
                    t.reloadMul = Mathf.Max(0.38f, 1f - 0.06f * step);
                    t.spreadMul = 1f - 0.006f * step;
                    break;

                case ModCategory.Suppressor:
                    if (t.visual == V.SuppressorIntegral)
                    {
                        t.flashMul = Mathf.Max(0.07f, 1f - 0.14f * step);
                        t.spreadMul = 1f - 0.045f * step;
                        t.recoilMul = 1f - 0.035f * step;
                        t.damageMul = 1f - 0.01f * step;
                        t.rangeMul = 1f - 0.012f * step;
                    }
                    else if (t.visual == V.SuppressorLong)
                    {
                        t.flashMul = Mathf.Max(0.12f, 1f - 0.11f * step);
                        t.spreadMul = 1f - 0.04f * step;
                        t.recoilMul = 1f - 0.032f * step;
                        t.damageMul = 1f - 0.016f * step;
                        t.rangeMul = 1f - 0.02f * step;
                    }
                    else
                    {
                        t.flashMul = Mathf.Max(0.28f, 1f - 0.075f * step);
                        t.spreadMul = 1f - 0.028f * step;
                        t.recoilMul = 1f - 0.024f * step;
                        t.damageMul = 1f - 0.008f * step;
                        t.rangeMul = 1f - 0.012f * step;
                    }
                    break;

                case ModCategory.Stock:
                    float w = 1f;
                    if (t.visual == V.StockButtpad) w = 0.7f;
                    else if (t.visual == V.StockCheek) w = 0.8f;
                    else if (t.visual == V.StockSkeleton) w = 0.9f;
                    else if (t.visual == V.StockHeavy) w = 1.25f;
                    t.recoilMul = 1f - 0.036f * w * step;
                    t.spreadMul = 1f - 0.008f * w * step;
                    t.sensMul = 1f - 0.006f * w * step;
                    t.reloadMul = 1f + 0.004f * step;
                    break;

                case ModCategory.Optic:
                    float strength = 1f;
                    switch (t.visual)
                    {
                        case V.OpticFiber: strength = 0.5f; break;
                        case V.OpticLeaf: strength = 0.5f; break;
                        case V.OpticMicroDot: strength = 1.2f; break;
                        case V.OpticReflex: strength = 1.6f; break;
                        case V.OpticHolo: strength = 2.0f; break;
                        case V.OpticPrism: strength = 3.0f; break;
                        case V.OpticScope: strength = 4.2f; break;
                        case V.OpticLongScope: strength = 5.5f; break;
                        case V.OpticDigital: strength = 3.6f; break;
                    }
                    t.adsFovDelta = Mathf.Min(18f, 1.8f * strength + 0.25f * step);
                    t.sensMul = Mathf.Max(0.45f, Mathf.Pow(0.94f, strength * 2f));
                    t.spreadMul = 1f - 0.008f * strength;
                    break;

                case ModCategory.Muzzle:
                    switch (t.visual)
                    {
                        case V.MuzzleCompensator:
                            t.damageMul = 1f + 0.015f * step;
                            t.rangeMul = 1f + 0.02f * step;
                            t.recoilMul = 1f - 0.035f * step;
                            t.spreadMul = 1f - 0.02f * step;
                            break;
                        case V.MuzzleBrake:
                            t.damageMul = 1f + 0.025f * step;
                            t.rangeMul = 1f + 0.025f * step;
                            t.recoilMul = 1f - 0.02f * step;
                            t.spreadMul = 1f + 0.008f * step;
                            break;
                        case V.MuzzleBarrel:
                            t.damageMul = 1f + 0.03f * step;
                            t.rangeMul = 1f + 0.045f * step;
                            t.spreadMul = 1f - 0.012f * step;
                            t.recoilMul = 1f + 0.008f * step;
                            break;
                        case V.MuzzleChoke:
                            t.damageMul = 1f + 0.015f * step;
                            t.rangeMul = 1f + 0.04f * step;
                            t.spreadMul = 1f - 0.035f * step;
                            t.recoilMul = 1f + 0.006f * step;
                            break;
                        case V.MuzzleCoil:
                            t.damageMul = 1f + 0.04f * step;
                            t.rangeMul = 1f + 0.03f * step;
                            t.recoilMul = 1f + 0.005f * step;
                            t.spreadMul = 1f - 0.01f * step;
                            break;
                        case V.MuzzleEmitter:
                            t.damageMul = 1f + 0.035f * step;
                            t.rangeMul = 1f + 0.035f * step;
                            t.spreadMul = 1f - 0.015f * step;
                            t.recoilMul = 1f + 0.005f * step;
                            break;
                    }
                    break;

                case ModCategory.Trigger:
                    float tw = t.visual == V.TriggerElectronic ? 0.72f : (t.visual == V.TriggerMatch ? 0.86f : 1f);
                    t.fireRateMul = Mathf.Max(0.4f, 1f / (1f + 0.08f * step * tw));
                    t.spreadMul = 1f + (t.visual == V.TriggerElectronic ? 0.006f : 0.014f) * step;
                    t.recoilMul = 1f + 0.008f * step;
                    break;
            }
        }

        // ------------------------------------------------------------------
        //  Названия и описания
        // ------------------------------------------------------------------

        private static string Roman(int index)
        {
            switch (index)
            {
                case 1: return " II";
                case 2: return " III";
                case 3: return " IV";
                case 4: return " V";
                default: return " " + (index + 1);
            }
        }

        private static string VariantSuffix(WeaponModTier[] tiers, int index)
        {
            int same = 0;
            for (int i = 0; i < index; i++)
                if (tiers[i].visual == tiers[index].visual) same++;
            return same > 0 ? Roman(same) : string.Empty;
        }

        private static string MagName(ModVisual visual, int target)
        {
            switch (visual)
            {
                case V.MagPistol: return "Магазин на " + target + " патр.";
                case V.MagPistolExt: return "Удлинённый магазин на " + target + " патр.";
                case V.MagPistolDrum: return "Барабанный магазин на " + target + " патр.";
                case V.MagSMGStick: return "Прямой магазин на " + target + " патр.";
                case V.MagSMGStickLong: return "Удлинённый магазин на " + target + " патр.";
                case V.MagSMGDrum: return "Барабанный магазин на " + target + " патр.";
                case V.MagSMGQuad: return "Сдвоенный магазин на " + target + " патр.";
                case V.MagRifleBox: return "Коробчатый магазин на " + target + " патр.";
                case V.MagRifleBoxLong: return "Увеличенный короб на " + target + " патр.";
                case V.MagRifleQuad: return "Сдвоенный магазин на " + target + " патр.";
                case V.MagRifleDrum: return "Барабанный магазин на " + target + " патр.";
                case V.MagSniperBox: return "Коробчатый магазин на " + target + " патр.";
                case V.MagShotgunTube: return "Удлинённая трубка магазина на " + target + " патр.";
                case V.MagShotgunDrum: return "Барабанный магазин на " + target + " патр.";
                case V.MagBeltBox: return "Короб с лентой на " + target + " патр.";
                case V.MagMinigunBox: return "Боеукладка на " + target + " патр.";
                case V.MagTopP90: return "Верхний магазин на " + target + " патр.";
                case V.MagCell: return "Энергоячейка на " + target + " зарядов.";
                default: return "Магазин на " + target + " патр.";
            }
        }

        private static string NameFor(WeaponDef def, WeaponModTier t, WeaponModTier[] tiers, int index)
        {
            string suffix = VariantSuffix(tiers, index);
            switch (t.category)
            {
                case ModCategory.Magazine:
                    return MagName(t.visual, t.targetCapacity);

                case ModCategory.Reload:
                    switch (t.visual)
                    {
                        case V.ReloadMagwell: return "Раструб магазинной шахты" + suffix;
                        case V.ReloadGrip: return "Эргономичная рукоятка" + suffix;
                        case V.ReloadSpeedloader: return "Спидлоадер" + suffix;
                        case V.ReloadShells: return "Патронташ на ресивере" + suffix;
                        case V.ReloadCrank: return "Ручной привод взвода" + suffix;
                        case V.ReloadCell: return "Быстросъёмный зажим ячейки" + suffix;
                        case V.ReloadBelt: return "Направляющая ленты" + suffix;
                        case V.ReloadCrossbow: return "Быстрый зажим болтов" + suffix;
                    }
                    break;

                case ModCategory.Suppressor:
                    switch (t.visual)
                    {
                        case V.SuppressorShort: return "Короткий глушитель" + suffix;
                        case V.SuppressorLong: return "Длинный глушитель" + suffix;
                        case V.SuppressorIntegral: return "Интегральный кожух глушителя" + suffix;
                    }
                    break;

                case ModCategory.Stock:
                    switch (t.visual)
                    {
                        case V.StockButtpad: return "Амортизирующий затыльник" + suffix;
                        case V.StockTactical: return "Тактический приклад" + suffix;
                        case V.StockCheek: return "Приклад с высокой щекой" + suffix;
                        case V.StockSkeleton: return "Скелетный приклад" + suffix;
                        case V.StockHeavy: return "Тяжёлый стабилизирующий приклад" + suffix;
                    }
                    break;

                case ModCategory.Optic:
                    switch (t.visual)
                    {
                        case V.OpticFiber: return "Волоконная мушка" + suffix;
                        case V.OpticMicroDot: return "Мини-коллиматор" + suffix;
                        case V.OpticReflex: return "Открытый коллиматор" + suffix;
                        case V.OpticHolo: return "Голографический прицел" + suffix;
                        case V.OpticPrism: return "Призматический прицел" + suffix;
                        case V.OpticScope: return "Оптический прицел" + suffix;
                        case V.OpticLongScope: return "Длинный снайперский прицел" + suffix;
                        case V.OpticLeaf: return "Рамочный прицел" + suffix;
                        case V.OpticDigital: return "Цифровой прицел" + suffix;
                    }
                    break;

                case ModCategory.Muzzle:
                    switch (t.visual)
                    {
                        case V.MuzzleCompensator: return "Компенсатор" + suffix;
                        case V.MuzzleBrake: return "Дульный тормоз" + suffix;
                        case V.MuzzleBarrel: return "Удлинённый ствол" + suffix;
                        case V.MuzzleChoke:
                            if (index == 0) return "Чок «Цилиндр»";
                            if (index == 1) return "Чок «Получок»";
                            return "Чок «Полный»";
                        case V.MuzzleCoil:
                            if (index == 0) return "Катушка ускорителя";
                            if (index == 1) return "Катушка «Тесла»";
                            return "Катушка «Разряд»";
                        case V.MuzzleEmitter:
                            if (index == 0) return "Эмиттер «Фокус»";
                            if (index == 1) return "Эмиттер «Трилуч»";
                            return "Эмиттер «Сверхновая»";
                    }
                    break;

                case ModCategory.Trigger:
                    switch (t.visual)
                    {
                        case V.TriggerLight: return "Облегчённый УСМ" + suffix;
                        case V.TriggerMatch: return "Матчевый УСМ" + suffix;
                        case V.TriggerElectronic: return "Электронный УСМ" + suffix;
                    }
                    break;
            }
            return "Модификация";
        }

        private static string FlavorFor(WeaponDef def, WeaponModTier t)
        {
            string weapon = "«" + def.displayName + "»";
            switch (t.visual)
            {
                case V.MagPistol:
                case V.MagPistolExt:
                    return "Пятка магазина выходит из рукоятки " + weapon + " — реальный объём под этот патрон.";
                case V.MagPistolDrum:
                    return "Барабан под рукояткой " + weapon + ": много патронов, но тяжелее перезарядка и отдача.";
                case V.MagSMGStick:
                case V.MagSMGStickLong:
                    return "Прямой магазин в шахте " + weapon + " — без «квадрата» под стволом.";
                case V.MagSMGDrum:
                    return "Барабанный магазин для " + weapon + " заметно выступает снизу и увеличивает вес.";
                case V.MagSMGQuad:
                    return "Сдвоенный магазин " + weapon + ": два ствола магазинов рядом, перезарядка дольше.";
                case V.MagRifleBox:
                case V.MagRifleBoxLong:
                    return "Коробчатый магазин " + weapon + " увеличенного объёма, встаёт в свою шахту.";
                case V.MagRifleQuad:
                    return "Сдвоенный магазин " + weapon + " через соединитель — вдвое больше патронов до перезарядки.";
                case V.MagRifleDrum:
                    return "Барабанный магазин " + weapon + ": большой запас патронов ценой веса и скорости перезарядки.";
                case V.MagSniperBox:
                    return "Отъёмный короб " + weapon + " на больший боезапас.";
                case V.MagShotgunTube:
                    return "Удлинённая подствольная трубка " + weapon + " с новым хомутом на дуле.";
                case V.MagShotgunDrum:
                    return "Барабан " + weapon + " увеличенного диаметра — больше выстрелов очередью.";
                case V.MagBeltBox:
                    return "Увеличенный короб с лентой для " + weapon + ": больше патронов, тяжелее перезарядка.";
                case V.MagMinigunBox:
                    return "Дополнительная боеукладка " + weapon + " с лентой к блоку стволов.";
                case V.MagTopP90:
                    return "Верхний магазин " + weapon + " удлинён назад — реальная компоновка P90.";
                case V.MagCell:
                    return "Сменная энергоячейка " + weapon + " повышенной ёмкости.";
                case V.SuppressorIntegral:
                    return "Дополнительный кожух поверх штатного интегрального глушителя " + weapon + ".";
                case V.SuppressorShort:
                    return "Компактный саундмодератор на дуле " + weapon + ": тише выстрел и меньше вспышка.";
                case V.SuppressorLong:
                    return "Длинный глушитель " + weapon + ": максимально тихо, но тяжелее и чуть слабее пуля.";
                case V.OpticFiber:
                    return "Яркая волоконная мушка на " + weapon + " — открытый обзор без трубы.";
                case V.OpticMicroDot:
                    return "Мини-коллиматор на " + weapon + ": открытая рамка, точка видна, обзор не перекрыт.";
                case V.OpticReflex:
                    return "Открытый коллиматор " + weapon + " с тонкой рамкой и прозрачной линзой.";
                case V.OpticHolo:
                    return "Голографический прицел " + weapon + " с тонким защитным кожухом.";
                case V.OpticPrism:
                    return "Призматический прицел " + weapon + " — короткая труба с прозрачной линзой.";
                case V.OpticScope:
                    return "Оптический прицел " + weapon + ": полая труба и прозрачные линзы, центр обзора открыт.";
                case V.OpticLongScope:
                    return "Длинный снайперский прицел " + weapon + " с блендой; ось прицела полностью открыта.";
                case V.OpticDigital:
                    return "Цифровой прицел " + weapon + " с прозрачной линзой и электронной сеткой.";
                case V.OpticLeaf:
                    return "Рамочный прицел " + weapon + " — открытая рамка, не закрывает цель.";
                case V.MuzzleCompensator:
                    return "Компенсатор на дуле " + weapon + ": меньше отдача и разброс.";
                case V.MuzzleBrake:
                    return "Дульный тормоз " + weapon + ": мощнее выстрел, но чуть больше разброс.";
                case V.MuzzleBarrel:
                    return "Удлинённый ствол " + weapon + ": выше урон и дальность.";
                case V.MuzzleChoke:
                    return "Дульный чок " + weapon + ": плотнее дробовая осыпь.";
                case V.MuzzleCoil:
                    return "Дополнительные катушки на направляющих " + weapon + ": сильнее разгон снаряда.";
                case V.MuzzleEmitter:
                    return "Новый эмиттер " + weapon + ": фокусирует плазменный импульс.";
                case V.StockSkeleton:
                    return "Скелетный приклад " + weapon + ": лёгкий, с амортизирующей пяткой.";
                case V.StockTactical:
                    return "Тактический приклад " + weapon + " с регулируемой щекой и затыльником.";
                case V.StockHeavy:
                    return "Тяжёлый стабилизирующий приклад " + weapon + " — минимальная отдача.";
                case V.StockButtpad:
                    return "Амортизирующий затыльник на приклад " + weapon + ".";
                case V.StockCheek:
                    return "Повышенная щека на прикладе " + weapon + " — удобнее целиться.";
                case V.ReloadMagwell:
                    return "Раструб магазинной шахты " + weapon + ": магазин входит быстрее.";
                case V.ReloadGrip:
                    return "Более удобная рукоятка " + weapon + " для быстрой перезарядки.";
                case V.ReloadSpeedloader:
                    return "Спидлоадер для барабана " + weapon + ": все каморы разом.";
                case V.ReloadShells:
                    return "Патронташ на боку " + weapon + ": патроны под рукой.";
                case V.ReloadCrank:
                    return "Ручной привод взвода " + weapon + " — быстрее раскрутка блока стволов.";
                case V.ReloadCell:
                    return "Быстросъёмный зажим энергоячейки " + weapon + ".";
                case V.ReloadBelt:
                    return "Направляющая ленты " + weapon + ": подача без перекосов.";
                case V.ReloadCrossbow:
                    return "Зажим для запасных болтов на " + weapon + ".";
                case V.TriggerLight:
                    return "Облегчённый УСМ " + weapon + ": короче спуск, выше темп.";
                case V.TriggerMatch:
                    return "Матчевый УСМ " + weapon + ": ровный спуск и выше скорострельность.";
                case V.TriggerElectronic:
                    return "Электронный УСМ " + weapon + ": максимальный темп огня.";
            }
            return "Деталь подогнана под " + weapon + ".";
        }
    }
}
