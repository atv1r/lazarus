using UnityEngine;

namespace Lazarus
{
    /// <summary>
    /// Процедурные модели оружия из примитивов: проработанные силуэты, прицельные приспособления
    /// у каждого ствола свои, скины из WeaponSkins. Оружие направлено вдоль +Z, прицел — по оси X=0.
    /// </summary>
    public static class WeaponModelFactory
    {
        public static Transform Build(WeaponDef def, Transform parent, MaterialLibrary m, string skinId = null, int[] mods = null)
        {
            var root = new GameObject("WeaponModel").transform;
            root.SetParent(parent, false);

            WeaponSkin skin = WeaponSkins.Get(skinId);
            Material metal = WeaponSkins.Metal(skin, m);
            Material dark = WeaponSkins.MetalDark(skin, m);
            Material poly = WeaponSkins.Polymer(skin, m);
            Material wood = WeaponSkins.Wood(skin, m);
            Material accent = WeaponSkins.Accent(skin, m);
            // Стекло и линзы прицелов действительно прозрачные: сквозь них видно цель в ADS.
            Material lens = m.TransparentGlass("wm_lens", new Color(0.03f, 0.07f, 0.1f), 0.3f);
            Material glass = m.TransparentGlass("wm_glass", new Color(0.16f, 0.32f, 0.4f), 0.22f);
            Material reticle = m.SkinMat("wm_reticle", new Color(0.55f, 1f, 0.78f), null, 0f, 0f, true);
            Material reticleCyan = m.SkinMat("wm_reticle_cyan", new Color(0.35f, 0.95f, 1f), null, 0f, 0f, true);
            Material dotRed = m.SkinMat("wm_dot_red", new Color(1f, 0.14f, 0.08f), null, 0f, 0f, true);
            Material brass = m.Brass;
            Material cavity = m.ZombieMouth;
            Material edge = m.SkinMat("wm_steel_edge", new Color(0.68f, 0.71f, 0.74f), null, 0.85f, 0.72f);

            switch (def.id)
            {
                case "machete": BuildMachete(root, metal, dark, poly, wood, accent, brass, edge); break;
                case "pistol": BuildPistol(root, metal, dark, poly, wood, accent, cavity); break;
                case "deagle": BuildDeagle(root, metal, dark, poly, wood, accent, brass); break;
                case "smg": BuildSmg(root, metal, dark, poly, accent, dotRed, glass); break;
                case "uzi": BuildUzi(root, metal, dark, poly, accent, brass); break;
                case "shotgun": BuildShotgun(root, metal, dark, poly, wood, accent, brass); break;
                case "spas": BuildSpas(root, metal, dark, poly, accent, brass); break;
                case "ak": BuildAk(root, metal, dark, poly, wood, accent, brass); break;
                case "m4": BuildM4(root, metal, dark, poly, accent, brass, dotRed, glass); break;
                case "sniper": BuildSniper(root, metal, dark, wood, poly, accent, brass, lens, reticle); break;
                case "lmg": BuildLmg(root, metal, dark, poly, accent, brass); break;
                case "crossbow": BuildCrossbow(root, metal, dark, wood, poly, accent, brass, lens, reticle, edge); break;
                case "gl": BuildGl(root, metal, dark, poly, wood, accent, brass, cavity); break;
                case "railgun": BuildRailgun(root, metal, dark, poly, accent, brass, lens, reticleCyan); break;

                // --- Обычное и необычное ---
                case "crowbar": BuildCrowbar(root, metal, dark, poly, wood, accent, brass, edge); break;
                case "m1911": BuildM1911(root, metal, dark, poly, wood, accent, brass, cavity); break;
                case "revolver": BuildRevolver(root, metal, dark, poly, wood, accent, brass, cavity); break;
                case "sawedoff": BuildSawedOff(root, metal, dark, poly, wood, accent, brass, cavity); break;
                case "mac10": BuildMac10(root, metal, dark, poly, wood, accent, brass, cavity); break;
                case "glock18": BuildGlock18(root, metal, dark, poly, wood, accent, brass, cavity); break;
                case "katana": BuildKatana(root, metal, dark, poly, wood, accent, brass, edge); break;
                case "mp5": BuildMp5(root, metal, dark, poly, wood, accent, brass, cavity); break;
                case "m1carbine": BuildM1Carbine(root, metal, dark, poly, wood, accent, brass, cavity); break;

                // --- Редкое и эпическое ---
                case "sks": BuildSks(root, metal, dark, poly, wood, accent, brass, cavity, edge); break;
                case "ump45": BuildUmp45(root, metal, dark, poly, wood, accent, brass, cavity); break;
                case "p90": BuildP90(root, metal, dark, poly, wood, accent, brass, glass, reticleCyan, cavity); break;
                case "benelli": BuildBenelli(root, metal, dark, poly, wood, accent, brass, cavity); break;
                case "winchester": BuildWinchester(root, metal, dark, poly, wood, accent, brass, cavity); break;
                case "fireaxe": BuildFireAxe(root, metal, dark, poly, wood, accent, brass, edge); break;
                case "scar": BuildScar(root, metal, dark, poly, wood, accent, brass, dotRed, glass, cavity); break;
                case "asval": BuildAsVal(root, metal, dark, poly, wood, accent, brass, lens, glass, cavity); break;
                case "aa12": BuildAa12(root, metal, dark, poly, wood, accent, brass, cavity); break;
                case "rpg": BuildRpg(root, metal, dark, poly, wood, accent, brass, glass, lens, cavity); break;

                // --- Легендарное ---
                case "minigun": BuildMinigun(root, metal, dark, poly, wood, accent, brass, cavity); break;
                case "barrett": BuildBarrett(root, metal, dark, poly, wood, accent, brass, lens, glass, reticleCyan, cavity); break;
                case "plasma": BuildPlasma(root, metal, dark, poly, wood, accent, brass, glass, lens, reticleCyan, cavity); break;
                case "chainsaw": BuildChainsaw(root, metal, dark, poly, wood, accent, brass, edge); break;
                default:
                    B(root, "Body", new Vector3(0f, 0.03f, 0.05f), new Vector3(0.08f, 0.13f, 0.42f), Vector3.zero, poly);
                    CZ(root, "Barrel", new Vector3(0f, 0.05f, 0.5f), 0.035f, 0.55f, metal);
                    B(root, "Stock", new Vector3(0f, -0.02f, -0.3f), new Vector3(0.07f, 0.15f, 0.34f), new Vector3(-8f, 0f, 0f), wood);
                    break;
            }

            // Купленные в мастерской детали: видны прямо на модели оружия.
            float muzzleExt = BuildAttachments(root, def, mods, metal, dark, poly, accent, lens, glass, dotRed, brass);

            var muzzle = new GameObject("Muzzle");
            muzzle.transform.SetParent(root, false);
            muzzle.transform.localPosition = new Vector3(0f, MuzzleHeight(def.id), MuzzleDistance(def.id) + muzzleExt);
            var eject = new GameObject("Eject");
            eject.transform.SetParent(root, false);
            eject.transform.localPosition = new Vector3(0.055f, 0.085f, 0.02f);
            return root;
        }

        // ------------------------------------------------------------------
        //  Модели оружия
        // ------------------------------------------------------------------

        private static void BuildMachete(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass, Material edge)
        {
            // Клинок с долом, обухом, зубцами и скосом к острию.
            B(r, "Blade", new Vector3(0f, 0.125f, 0.31f), new Vector3(0.026f, 0.105f, 0.54f), Vector3.zero, metal);
            B(r, "BladeEdge", new Vector3(0f, 0.095f, 0.575f), new Vector3(0.026f, 0.052f, 0.16f), new Vector3(-14f, 0f, 0f), metal);
            B(r, "EdgeBevel", new Vector3(0f, 0.07f, 0.31f), new Vector3(0.03f, 0.014f, 0.53f), Vector3.zero, edge);
            B(r, "Fuller", new Vector3(0f, 0.132f, 0.30f), new Vector3(0.03f, 0.018f, 0.36f), Vector3.zero, dark);
            B(r, "BladeSpine", new Vector3(0f, 0.181f, 0.30f), new Vector3(0.034f, 0.022f, 0.52f), Vector3.zero, dark);
            for (int i = 0; i < 6; i++)
                B(r, "Tooth" + i, new Vector3(0f, 0.198f, 0.09f + i * 0.048f), new Vector3(0.032f, 0.024f, 0.026f), new Vector3(0f, 0f, 45f), dark);
            B(r, "BladeTip", new Vector3(0f, 0.155f, 0.63f), new Vector3(0.024f, 0.026f, 0.12f), new Vector3(18f, 0f, 0f), metal);
            B(r, "Notch", new Vector3(0f, 0.145f, 0.585f), new Vector3(0.03f, 0.03f, 0.03f), Vector3.zero, dark);

            // Гарда и рукоять с обмоткой и заклёпками.
            B(r, "Guard", new Vector3(0f, 0.042f, 0.02f), new Vector3(0.20f, 0.032f, 0.045f), Vector3.zero, dark);
            B(r, "GuardLip", new Vector3(0f, 0.04f, 0.042f), new Vector3(0.17f, 0.07f, 0.018f), Vector3.zero, metal);
            B(r, "Handle", new Vector3(0f, 0.025f, -0.12f), new Vector3(0.056f, 0.082f, 0.25f), Vector3.zero, wood);
            for (int i = 0; i < 5; i++)
                B(r, "Wrap" + i, new Vector3(0f, 0.025f, -0.215f + i * 0.048f), new Vector3(0.061f, 0.087f, 0.022f), new Vector3(0f, 0f, (i % 2 == 0 ? 8f : -8f)), poly);
            B(r, "Pommel", new Vector3(0f, 0.025f, -0.262f), new Vector3(0.068f, 0.075f, 0.032f), Vector3.zero, dark);
            CZ(r, "PommelHole", new Vector3(0f, 0.025f, -0.282f), 0.026f, 0.012f, accent);
            S(r, "RivetA", new Vector3(0.031f, 0.025f, -0.05f), 0.022f, dark);
            S(r, "RivetB", new Vector3(-0.031f, 0.025f, -0.05f), 0.022f, dark);
            S(r, "RivetC", new Vector3(0.031f, 0.025f, -0.17f), 0.02f, dark);
            S(r, "RivetD", new Vector3(-0.031f, 0.025f, -0.17f), 0.02f, dark);
            S(r, "Lanyard", new Vector3(0f, -0.022f, -0.262f), 0.028f, brass);
        }

        private static void BuildPistol(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material cavity)
        {
            B(r, "Slide", new Vector3(0f, 0.065f, 0.10f), new Vector3(0.058f, 0.068f, 0.29f), Vector3.zero, metal);
            B(r, "SlideTop", new Vector3(0f, 0.102f, 0.10f), new Vector3(0.032f, 0.012f, 0.27f), Vector3.zero, dark);
            for (int i = 0; i < 5; i++)
                B(r, "Serration" + i, new Vector3(0f, 0.068f, -0.045f + i * 0.014f), new Vector3(0.061f, 0.055f, 0.006f), Vector3.zero, dark);
            CZ(r, "Barrel", new Vector3(0f, 0.065f, 0.255f), 0.03f, 0.035f, dark);
            CZ(r, "Bore", new Vector3(0f, 0.065f, 0.274f), 0.019f, 0.006f, cavity);
            B(r, "Frame", new Vector3(0f, 0.024f, 0.05f), new Vector3(0.055f, 0.03f, 0.21f), Vector3.zero, poly);
            B(r, "Rail", new Vector3(0f, 0.004f, 0.125f), new Vector3(0.03f, 0.016f, 0.085f), Vector3.zero, dark);
            B(r, "TriggerGuardFront", new Vector3(0f, -0.028f, 0.082f), new Vector3(0.016f, 0.06f, 0.014f), Vector3.zero, dark);
            B(r, "TriggerGuardBottom", new Vector3(0f, -0.055f, 0.045f), new Vector3(0.016f, 0.014f, 0.09f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.02f, 0.045f), new Vector3(0.012f, 0.042f, 0.012f), new Vector3(-18f, 0f, 0f), dark);
            B(r, "Grip", new Vector3(0f, -0.09f, -0.03f), new Vector3(0.056f, 0.19f, 0.085f), new Vector3(16f, 0f, 0f), poly);
            B(r, "GripPanelL", new Vector3(-0.031f, -0.09f, -0.03f), new Vector3(0.008f, 0.135f, 0.055f), new Vector3(16f, 0f, 0f), wood);
            B(r, "GripPanelR", new Vector3(0.031f, -0.09f, -0.03f), new Vector3(0.008f, 0.135f, 0.055f), new Vector3(16f, 0f, 0f), wood);
            B(r, "MagBase", new Vector3(0f, -0.188f, -0.062f), new Vector3(0.062f, 0.018f, 0.096f), new Vector3(16f, 0f, 0f), dark);
            B(r, "Hammer", new Vector3(0f, 0.088f, -0.058f), new Vector3(0.02f, 0.032f, 0.024f), new Vector3(-18f, 0f, 0f), dark);
            // Прицельные: задняя «вилка» с двумя точками и мушка.
            B(r, "RearSightL", new Vector3(-0.017f, 0.119f, -0.018f), new Vector3(0.014f, 0.024f, 0.018f), Vector3.zero, dark);
            B(r, "RearSightR", new Vector3(0.017f, 0.119f, -0.018f), new Vector3(0.014f, 0.024f, 0.018f), Vector3.zero, dark);
            B(r, "FrontSight", new Vector3(0f, 0.119f, 0.228f), new Vector3(0.012f, 0.024f, 0.016f), Vector3.zero, dark);
            S(r, "DotRearL", new Vector3(-0.017f, 0.123f, -0.008f), 0.009f, accent);
            S(r, "DotRearR", new Vector3(0.017f, 0.123f, -0.008f), 0.009f, accent);
            S(r, "DotFront", new Vector3(0f, 0.123f, 0.237f), 0.009f, accent);
            B(r, "SlideStop", new Vector3(0.031f, 0.05f, 0.03f), new Vector3(0.01f, 0.016f, 0.065f), Vector3.zero, dark);
        }

        private static void BuildDeagle(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass)
        {
            B(r, "Slide", new Vector3(0f, 0.072f, 0.12f), new Vector3(0.076f, 0.094f, 0.37f), Vector3.zero, metal);
            B(r, "SlideRib", new Vector3(0f, 0.123f, 0.12f), new Vector3(0.036f, 0.016f, 0.35f), Vector3.zero, dark);
            B(r, "SlideFluteL", new Vector3(-0.039f, 0.08f, 0.11f), new Vector3(0.008f, 0.03f, 0.2f), Vector3.zero, dark);
            B(r, "SlideFluteR", new Vector3(0.039f, 0.08f, 0.11f), new Vector3(0.008f, 0.03f, 0.2f), Vector3.zero, dark);
            for (int i = 0; i < 4; i++)
                B(r, "Serration" + i, new Vector3(0f, 0.074f, -0.045f + i * 0.015f), new Vector3(0.079f, 0.082f, 0.007f), Vector3.zero, dark);
            CZ(r, "Barrel", new Vector3(0f, 0.072f, 0.345f), 0.05f, 0.085f, metal);
            CZ(r, "MuzzleBrake", new Vector3(0f, 0.072f, 0.395f), 0.06f, 0.06f, dark);
            CZ(r, "Bore", new Vector3(0f, 0.072f, 0.428f), 0.032f, 0.006f, dark);
            B(r, "BrakeSlotTop", new Vector3(0f, 0.104f, 0.397f), new Vector3(0.018f, 0.01f, 0.045f), Vector3.zero, accent);
            B(r, "Frame", new Vector3(0f, 0.018f, 0.055f), new Vector3(0.068f, 0.04f, 0.27f), Vector3.zero, dark);
            B(r, "UnderRail", new Vector3(0f, -0.008f, 0.145f), new Vector3(0.036f, 0.02f, 0.12f), Vector3.zero, poly);
            B(r, "TriggerGuardFront", new Vector3(0f, -0.035f, 0.095f), new Vector3(0.018f, 0.075f, 0.016f), Vector3.zero, dark);
            B(r, "TriggerGuardBottom", new Vector3(0f, -0.07f, 0.052f), new Vector3(0.018f, 0.016f, 0.105f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.03f, 0.05f), new Vector3(0.014f, 0.048f, 0.013f), new Vector3(-18f, 0f, 0f), brass);
            B(r, "Grip", new Vector3(0f, -0.105f, -0.028f), new Vector3(0.068f, 0.225f, 0.105f), new Vector3(17f, 0f, 0f), poly);
            B(r, "GripPanelL", new Vector3(-0.037f, -0.105f, -0.028f), new Vector3(0.008f, 0.16f, 0.072f), new Vector3(17f, 0f, 0f), wood);
            B(r, "GripPanelR", new Vector3(0.037f, -0.105f, -0.028f), new Vector3(0.008f, 0.16f, 0.072f), new Vector3(17f, 0f, 0f), wood);
            B(r, "MagBase", new Vector3(0f, -0.222f, -0.064f), new Vector3(0.076f, 0.02f, 0.118f), new Vector3(17f, 0f, 0f), dark);
            B(r, "Hammer", new Vector3(0f, 0.1f, -0.068f), new Vector3(0.022f, 0.038f, 0.026f), new Vector3(-18f, 0f, 0f), dark);
            CZ(r, "TakedownPin", new Vector3(-0.04f, 0.04f, 0.09f), 0.018f, 0.008f, brass);
            B(r, "RearSightL", new Vector3(-0.021f, 0.14f, -0.03f), new Vector3(0.016f, 0.028f, 0.02f), Vector3.zero, dark);
            B(r, "RearSightR", new Vector3(0.021f, 0.14f, -0.03f), new Vector3(0.016f, 0.028f, 0.02f), Vector3.zero, dark);
            B(r, "FrontSight", new Vector3(0f, 0.14f, 0.3f), new Vector3(0.016f, 0.028f, 0.02f), Vector3.zero, dark);
            S(r, "DotRearL", new Vector3(-0.021f, 0.145f, -0.019f), 0.01f, accent);
            S(r, "DotRearR", new Vector3(0.021f, 0.145f, -0.019f), 0.01f, accent);
            S(r, "DotFront", new Vector3(0f, 0.145f, 0.31f), 0.01f, accent);
        }

        private static void BuildSmg(Transform r, Material metal, Material dark, Material poly, Material accent, Material dotRed, Material glass)
        {
            B(r, "Upper", new Vector3(0f, 0.05f, 0.06f), new Vector3(0.075f, 0.085f, 0.48f), Vector3.zero, metal);
            B(r, "Lower", new Vector3(0f, 0.0f, 0.02f), new Vector3(0.07f, 0.055f, 0.32f), Vector3.zero, poly);
            B(r, "TopRail", new Vector3(0f, 0.098f, 0.06f), new Vector3(0.032f, 0.016f, 0.43f), Vector3.zero, dark);
            for (int i = 0; i < 6; i++)
                B(r, "RailTooth" + i, new Vector3(0f, 0.109f, -0.11f + i * 0.065f), new Vector3(0.038f, 0.008f, 0.024f), Vector3.zero, poly);
            B(r, "Handguard", new Vector3(0f, 0.05f, 0.365f), new Vector3(0.07f, 0.072f, 0.16f), Vector3.zero, poly);
            for (int i = 0; i < 3; i++)
                B(r, "Vent" + i, new Vector3(0f, 0.088f, 0.325f + i * 0.04f), new Vector3(0.04f, 0.008f, 0.022f), Vector3.zero, dark);
            CZ(r, "Barrel", new Vector3(0f, 0.055f, 0.5f), 0.028f, 0.16f, metal);
            CZ(r, "Muzzle", new Vector3(0f, 0.055f, 0.59f), 0.046f, 0.07f, dark);
            CZ(r, "MuzzleRing", new Vector3(0f, 0.055f, 0.612f), 0.052f, 0.016f, accent);
            CZ(r, "StockTube", new Vector3(0f, 0.055f, -0.25f), 0.03f, 0.2f, dark);
            B(r, "StockCheek", new Vector3(0f, 0.086f, -0.25f), new Vector3(0.052f, 0.036f, 0.19f), Vector3.zero, poly);
            B(r, "StockButt", new Vector3(0f, 0.0f, -0.365f), new Vector3(0.062f, 0.165f, 0.036f), Vector3.zero, poly);
            B(r, "StockBrace", new Vector3(0f, -0.004f, -0.285f), new Vector3(0.028f, 0.03f, 0.17f), new Vector3(0f, 0f, 0f), dark);
            B(r, "Grip", new Vector3(0f, -0.105f, -0.055f), new Vector3(0.058f, 0.18f, 0.075f), new Vector3(17f, 0f, 0f), poly);
            B(r, "GripCap", new Vector3(0f, -0.19f, -0.082f), new Vector3(0.064f, 0.016f, 0.082f), new Vector3(17f, 0f, 0f), dark);
            B(r, "TriggerGuardFront", new Vector3(0f, -0.05f, 0.035f), new Vector3(0.016f, 0.06f, 0.014f), Vector3.zero, dark);
            B(r, "TriggerGuardBottom", new Vector3(0f, -0.075f, 0.0f), new Vector3(0.016f, 0.014f, 0.08f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.045f, 0.005f), new Vector3(0.012f, 0.038f, 0.012f), new Vector3(-16f, 0f, 0f), dark);
            B(r, "MagTop", new Vector3(0f, -0.125f, 0.06f), new Vector3(0.052f, 0.18f, 0.085f), new Vector3(5f, 0f, 0f), dark);
            B(r, "MagLow", new Vector3(0f, -0.245f, 0.075f), new Vector3(0.052f, 0.13f, 0.085f), new Vector3(13f, 0f, 0f), dark);
            B(r, "MagBase", new Vector3(0f, -0.315f, 0.095f), new Vector3(0.062f, 0.018f, 0.098f), new Vector3(13f, 0f, 0f), accent);
            B(r, "EjectPort", new Vector3(0.038f, 0.07f, 0.05f), new Vector3(0.008f, 0.03f, 0.095f), Vector3.zero, dark);
            CX(r, "BoltHandle", new Vector3(0.05f, 0.07f, -0.035f), 0.018f, 0.035f, metal);
            // Коллиматорный прицел: рамка, стекло и красная точка.
            B(r, "OpticMount", new Vector3(0f, 0.116f, 0.04f), new Vector3(0.044f, 0.03f, 0.12f), Vector3.zero, dark);
            B(r, "OpticBottom", new Vector3(0f, 0.143f, 0.04f), new Vector3(0.05f, 0.012f, 0.09f), Vector3.zero, dark);
            B(r, "OpticTop", new Vector3(0f, 0.199f, 0.04f), new Vector3(0.05f, 0.01f, 0.09f), Vector3.zero, dark);
            B(r, "OpticL", new Vector3(-0.021f, 0.172f, 0.04f), new Vector3(0.01f, 0.056f, 0.09f), Vector3.zero, dark);
            B(r, "OpticR", new Vector3(0.021f, 0.172f, 0.04f), new Vector3(0.01f, 0.056f, 0.09f), Vector3.zero, dark);
            B(r, "OpticLensRimL", new Vector3(-0.017f, 0.172f, 0.075f), new Vector3(0.004f, 0.046f, 0.005f), Vector3.zero, glass);
            B(r, "OpticLensRimR", new Vector3(0.017f, 0.172f, 0.075f), new Vector3(0.004f, 0.046f, 0.005f), Vector3.zero, glass);
            S(r, "RedDot", new Vector3(0f, 0.172f, 0.07f), 0.01f, dotRed);
        }

        private static void BuildUzi(Transform r, Material metal, Material dark, Material poly, Material accent, Material brass)
        {
            B(r, "Body", new Vector3(0f, 0.045f, 0.04f), new Vector3(0.09f, 0.15f, 0.34f), Vector3.zero, metal);
            B(r, "Lower", new Vector3(0f, -0.035f, 0.0f), new Vector3(0.075f, 0.05f, 0.24f), Vector3.zero, poly);
            B(r, "TopCover", new Vector3(0f, 0.128f, 0.05f), new Vector3(0.07f, 0.022f, 0.3f), Vector3.zero, dark);
            B(r, "RearPlate", new Vector3(0f, 0.045f, -0.135f), new Vector3(0.08f, 0.13f, 0.025f), Vector3.zero, dark);
            CZ(r, "Barrel", new Vector3(0f, 0.06f, 0.265f), 0.032f, 0.12f, dark);
            CZ(r, "BarrelNut", new Vector3(0f, 0.06f, 0.215f), 0.058f, 0.04f, accent);
            CZ(r, "Muzzle", new Vector3(0f, 0.06f, 0.33f), 0.044f, 0.03f, dark);
            B(r, "GripMag", new Vector3(0f, -0.155f, 0.0f), new Vector3(0.062f, 0.3f, 0.085f), new Vector3(3f, 0f, 0f), poly);
            B(r, "MagSeam", new Vector3(0f, -0.12f, 0.0f), new Vector3(0.066f, 0.012f, 0.089f), new Vector3(3f, 0f, 0f), dark);
            B(r, "MagBase", new Vector3(0f, -0.305f, 0.006f), new Vector3(0.07f, 0.022f, 0.095f), new Vector3(3f, 0f, 0f), dark);
            B(r, "GripRib", new Vector3(0f, -0.18f, -0.044f), new Vector3(0.045f, 0.11f, 0.008f), new Vector3(3f, 0f, 0f), accent);
            B(r, "GuardFront", new Vector3(0f, -0.095f, 0.09f), new Vector3(0.015f, 0.05f, 0.012f), Vector3.zero, dark);
            B(r, "GuardBottom", new Vector3(0f, -0.115f, 0.06f), new Vector3(0.015f, 0.012f, 0.065f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.09f, 0.062f), new Vector3(0.011f, 0.036f, 0.011f), new Vector3(-15f, 0f, 0f), dark);
            B(r, "EjectPort", new Vector3(0.046f, 0.08f, 0.03f), new Vector3(0.008f, 0.035f, 0.075f), Vector3.zero, dark);
            CX(r, "ChargingKnob", new Vector3(0.052f, 0.105f, 0.02f), 0.022f, 0.035f, dark);
            // Складной приклад из двух стержней.
            CZ(r, "StockRodL", new Vector3(-0.055f, 0.065f, -0.235f), 0.016f, 0.21f, dark);
            CZ(r, "StockRodR", new Vector3(0.055f, 0.065f, -0.235f), 0.016f, 0.21f, dark);
            B(r, "StockBar", new Vector3(0f, 0.065f, -0.345f), new Vector3(0.14f, 0.02f, 0.022f), Vector3.zero, dark);
            B(r, "StockButt", new Vector3(0f, 0.005f, -0.345f), new Vector3(0.13f, 0.115f, 0.022f), Vector3.zero, poly);
            B(r, "RearSightL", new Vector3(-0.015f, 0.152f, -0.095f), new Vector3(0.012f, 0.032f, 0.016f), Vector3.zero, dark);
            B(r, "RearSightR", new Vector3(0.015f, 0.152f, -0.095f), new Vector3(0.012f, 0.032f, 0.016f), Vector3.zero, dark);
            B(r, "FrontSight", new Vector3(0f, 0.152f, 0.228f), new Vector3(0.012f, 0.032f, 0.016f), Vector3.zero, dark);
            S(r, "DotRearL", new Vector3(-0.015f, 0.155f, -0.086f), 0.009f, accent);
            S(r, "DotRearR", new Vector3(0.015f, 0.155f, -0.086f), 0.009f, accent);
            S(r, "DotFront", new Vector3(0f, 0.155f, 0.237f), 0.009f, accent);
            S(r, "SlingRing", new Vector3(-0.05f, 0.02f, -0.145f), 0.03f, brass);
        }

        private static void BuildShotgun(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass)
        {
            B(r, "Receiver", new Vector3(0f, 0.045f, 0.04f), new Vector3(0.075f, 0.105f, 0.3f), Vector3.zero, metal);
            B(r, "ReceiverTop", new Vector3(0f, 0.102f, 0.04f), new Vector3(0.06f, 0.015f, 0.28f), Vector3.zero, dark);
            B(r, "EjectPort", new Vector3(0.039f, 0.06f, 0.03f), new Vector3(0.008f, 0.035f, 0.095f), Vector3.zero, dark);
            CX(r, "BoltHandle", new Vector3(0.048f, 0.06f, 0.02f), 0.018f, 0.035f, brass);
            CZ(r, "Barrel", new Vector3(0f, 0.085f, 0.53f), 0.042f, 0.72f, metal);
            CZ(r, "Muzzle", new Vector3(0f, 0.085f, 0.885f), 0.052f, 0.035f, dark);
            CZ(r, "MagTube", new Vector3(0f, 0.035f, 0.5f), 0.036f, 0.62f, dark);
            CZ(r, "TubeCap", new Vector3(0f, 0.035f, 0.82f), 0.046f, 0.04f, metal);
            B(r, "BarrelClamp", new Vector3(0f, 0.06f, 0.79f), new Vector3(0.062f, 0.085f, 0.035f), Vector3.zero, dark);
            B(r, "Pump", new Vector3(0f, 0.028f, 0.41f), new Vector3(0.076f, 0.068f, 0.23f), Vector3.zero, wood);
            for (int i = 0; i < 5; i++)
                B(r, "PumpRib" + i, new Vector3(0f, 0.03f, 0.325f + i * 0.043f), new Vector3(0.082f, 0.074f, 0.012f), Vector3.zero, dark);
            B(r, "ActionBarL", new Vector3(-0.032f, 0.05f, 0.22f), new Vector3(0.012f, 0.016f, 0.26f), Vector3.zero, dark);
            B(r, "ActionBarR", new Vector3(0.032f, 0.05f, 0.22f), new Vector3(0.012f, 0.016f, 0.26f), Vector3.zero, dark);
            B(r, "Stock", new Vector3(0f, -0.02f, -0.3f), new Vector3(0.062f, 0.11f, 0.36f), new Vector3(-8f, 0f, 0f), wood);
            B(r, "StockCheek", new Vector3(0f, 0.04f, -0.28f), new Vector3(0.052f, 0.03f, 0.2f), new Vector3(-8f, 0f, 0f), wood);
            B(r, "ButtPad", new Vector3(0f, -0.055f, -0.49f), new Vector3(0.072f, 0.155f, 0.035f), new Vector3(-8f, 0f, 0f), dark);
            B(r, "Wrist", new Vector3(0f, -0.075f, -0.11f), new Vector3(0.056f, 0.125f, 0.085f), new Vector3(25f, 0f, 0f), wood);
            B(r, "GuardFront", new Vector3(0f, -0.035f, 0.05f), new Vector3(0.015f, 0.05f, 0.012f), Vector3.zero, dark);
            B(r, "GuardBottom", new Vector3(0f, -0.055f, 0.02f), new Vector3(0.015f, 0.012f, 0.075f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.025f, 0.022f), new Vector3(0.011f, 0.036f, 0.011f), new Vector3(-15f, 0f, 0f), dark);
            B(r, "RearSightL", new Vector3(-0.013f, 0.116f, -0.075f), new Vector3(0.012f, 0.024f, 0.014f), Vector3.zero, dark);
            B(r, "RearSightR", new Vector3(0.013f, 0.116f, -0.075f), new Vector3(0.012f, 0.024f, 0.014f), Vector3.zero, dark);
            S(r, "FrontBead", new Vector3(0f, 0.116f, 0.82f), 0.024f, accent);
            B(r, "ShellSaddle", new Vector3(0f, 0.075f, -0.02f), new Vector3(0.088f, 0.03f, 0.09f), Vector3.zero, dark);
        }

        private static void BuildSpas(Transform r, Material metal, Material dark, Material poly, Material accent, Material brass)
        {
            B(r, "Receiver", new Vector3(0f, 0.05f, 0.02f), new Vector3(0.076f, 0.115f, 0.34f), Vector3.zero, metal);
            B(r, "ReceiverTop", new Vector3(0f, 0.112f, 0.02f), new Vector3(0.044f, 0.02f, 0.32f), Vector3.zero, dark);
            for (int i = 0; i < 8; i++)
                B(r, "TopRail" + i, new Vector3(0f, 0.126f, -0.12f + i * 0.04f), new Vector3(0.05f, 0.008f, 0.022f), Vector3.zero, poly);
            B(r, "EjectPort", new Vector3(0.039f, 0.06f, 0.02f), new Vector3(0.008f, 0.036f, 0.095f), Vector3.zero, dark);
            CX(r, "BoltHandle", new Vector3(0.052f, 0.065f, 0.01f), 0.02f, 0.04f, brass);
            B(r, "Lower", new Vector3(0f, -0.012f, 0.02f), new Vector3(0.068f, 0.055f, 0.28f), Vector3.zero, poly);

            CZ(r, "Barrel", new Vector3(0f, 0.085f, 0.72f), 0.038f, 0.72f, metal);
            CZ(r, "Muzzle", new Vector3(0f, 0.085f, 1.065f), 0.052f, 0.06f, dark);
            CZ(r, "MuzzleRing", new Vector3(0f, 0.085f, 1.03f), 0.058f, 0.018f, accent);
            CZ(r, "MagTube", new Vector3(0f, 0.035f, 0.7f), 0.036f, 0.62f, dark);
            CZ(r, "TubeCap", new Vector3(0f, 0.035f, 1.01f), 0.048f, 0.035f, metal);

            // Теплозащитный кожух с вентиляционными прорезями.
            B(r, "ShieldTop", new Vector3(0f, 0.118f, 0.7f), new Vector3(0.062f, 0.012f, 0.46f), Vector3.zero, dark);
            B(r, "ShieldL", new Vector3(-0.034f, 0.09f, 0.7f), new Vector3(0.008f, 0.052f, 0.46f), Vector3.zero, poly);
            B(r, "ShieldR", new Vector3(0.034f, 0.09f, 0.7f), new Vector3(0.008f, 0.052f, 0.46f), Vector3.zero, poly);
            for (int i = 0; i < 7; i++)
                B(r, "ShieldVent" + i, new Vector3(0f, 0.128f, 0.52f + i * 0.06f), new Vector3(0.04f, 0.01f, 0.026f), Vector3.zero, poly);

            // Тактический цевьё-помпа.
            B(r, "Pump", new Vector3(0f, 0.02f, 0.52f), new Vector3(0.084f, 0.072f, 0.25f), Vector3.zero, poly);
            for (int i = 0; i < 6; i++)
                B(r, "PumpRib" + i, new Vector3(0f, 0.02f, 0.42f + i * 0.04f), new Vector3(0.09f, 0.078f, 0.012f), Vector3.zero, dark);
            B(r, "ActionBarL", new Vector3(-0.034f, 0.035f, 0.3f), new Vector3(0.012f, 0.018f, 0.3f), Vector3.zero, dark);
            B(r, "ActionBarR", new Vector3(0.034f, 0.035f, 0.3f), new Vector3(0.012f, 0.018f, 0.3f), Vector3.zero, dark);

            // Складной скелетный приклад.
            CZ(r, "StockTube", new Vector3(0f, 0.085f, -0.32f), 0.032f, 0.28f, dark);
            B(r, "StockCheek", new Vector3(0f, 0.112f, -0.32f), new Vector3(0.05f, 0.036f, 0.2f), Vector3.zero, poly);
            B(r, "StockBrace", new Vector3(0f, -0.025f, -0.31f), new Vector3(0.04f, 0.032f, 0.24f), Vector3.zero, dark);
            B(r, "ButtPad", new Vector3(0f, 0.02f, -0.475f), new Vector3(0.072f, 0.18f, 0.036f), new Vector3(-4f, 0f, 0f), poly);
            B(r, "ButtSpacer", new Vector3(0f, 0.02f, -0.45f), new Vector3(0.062f, 0.16f, 0.02f), new Vector3(-4f, 0f, 0f), dark);
            B(r, "Hinge", new Vector3(0f, 0.03f, -0.16f), new Vector3(0.06f, 0.09f, 0.035f), Vector3.zero, dark);

            B(r, "Grip", new Vector3(0f, -0.075f, -0.06f), new Vector3(0.058f, 0.17f, 0.082f), new Vector3(15f, 0f, 0f), poly);
            B(r, "GripCap", new Vector3(0f, -0.155f, -0.085f), new Vector3(0.064f, 0.016f, 0.088f), new Vector3(15f, 0f, 0f), dark);
            B(r, "GuardFront", new Vector3(0f, -0.04f, 0.045f), new Vector3(0.015f, 0.06f, 0.013f), Vector3.zero, dark);
            B(r, "GuardBottom", new Vector3(0f, -0.066f, 0.01f), new Vector3(0.015f, 0.013f, 0.08f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.035f, 0.012f), new Vector3(0.012f, 0.04f, 0.012f), new Vector3(-16f, 0f, 0f), brass);

            // Прицел-«диоптр»: кольцо сзади и мушка с точкой впереди.
            B(r, "RearBase", new Vector3(0f, 0.138f, -0.12f), new Vector3(0.042f, 0.016f, 0.03f), Vector3.zero, dark);
            B(r, "RearRingL", new Vector3(-0.016f, 0.155f, -0.12f), new Vector3(0.006f, 0.028f, 0.014f), Vector3.zero, dark);
            B(r, "RearRingR", new Vector3(0.016f, 0.155f, -0.12f), new Vector3(0.006f, 0.028f, 0.014f), Vector3.zero, dark);
            B(r, "RearRingTop", new Vector3(0f, 0.171f, -0.12f), new Vector3(0.038f, 0.006f, 0.014f), Vector3.zero, dark);
            B(r, "RearRingBottom", new Vector3(0f, 0.139f, -0.12f), new Vector3(0.038f, 0.006f, 0.014f), Vector3.zero, dark);
            B(r, "FrontBase", new Vector3(0f, 0.128f, 0.96f), new Vector3(0.034f, 0.016f, 0.045f), Vector3.zero, dark);
            B(r, "FrontPost", new Vector3(0f, 0.145f, 0.96f), new Vector3(0.007f, 0.02f, 0.016f), Vector3.zero, dark);
            S(r, "FrontDot", new Vector3(0f, 0.157f, 0.968f), 0.009f, accent);

            // Патроны на боковом держателе.
            for (int i = 0; i < 4; i++)
            {
                CZ(r, "Shell" + i, new Vector3(0.044f, 0.085f, -0.085f + i * 0.036f), 0.022f, 0.075f, brass);
                CZ(r, "ShellTip" + i, new Vector3(0.044f, 0.085f, -0.125f + i * 0.036f), 0.02f, 0.02f, accent);
            }
            S(r, "SlingLoop", new Vector3(-0.04f, -0.01f, -0.14f), 0.032f, brass);
        }

        private static void BuildAk(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass)
        {
            B(r, "Receiver", new Vector3(0f, 0.045f, 0.02f), new Vector3(0.072f, 0.1f, 0.4f), Vector3.zero, metal);
            B(r, "DustCover", new Vector3(0f, 0.108f, 0.0f), new Vector3(0.066f, 0.045f, 0.34f), Vector3.zero, dark);
            B(r, "DustRib", new Vector3(0f, 0.133f, 0.0f), new Vector3(0.03f, 0.012f, 0.28f), Vector3.zero, metal);
            B(r, "RearTrunnion", new Vector3(0f, 0.055f, -0.19f), new Vector3(0.078f, 0.085f, 0.035f), Vector3.zero, dark);
            B(r, "EjectPort", new Vector3(0.038f, 0.085f, 0.03f), new Vector3(0.008f, 0.035f, 0.095f), Vector3.zero, dark);
            CX(r, "ChargingHandle", new Vector3(0.051f, 0.085f, 0.075f), 0.02f, 0.045f, metal);
            B(r, "Selector", new Vector3(0.038f, 0.03f, -0.02f), new Vector3(0.008f, 0.04f, 0.11f), new Vector3(12f, 0f, 0f), dark);

            // Приклад и рукоять из дерева.
            B(r, "Stock", new Vector3(0f, -0.02f, -0.34f), new Vector3(0.06f, 0.115f, 0.36f), new Vector3(-7f, 0f, 0f), wood);
            B(r, "StockCheek", new Vector3(0f, 0.065f, -0.33f), new Vector3(0.052f, 0.036f, 0.24f), new Vector3(-7f, 0f, 0f), wood);
            B(r, "StockLower", new Vector3(0f, -0.07f, -0.32f), new Vector3(0.05f, 0.04f, 0.26f), new Vector3(-14f, 0f, 0f), wood);
            B(r, "ButtPlate", new Vector3(0f, -0.045f, -0.53f), new Vector3(0.066f, 0.165f, 0.03f), new Vector3(-7f, 0f, 0f), dark);
            B(r, "Grip", new Vector3(0f, -0.095f, -0.115f), new Vector3(0.056f, 0.165f, 0.075f), new Vector3(18f, 0f, 0f), wood);
            B(r, "GripCap", new Vector3(0f, -0.18f, -0.14f), new Vector3(0.062f, 0.014f, 0.08f), new Vector3(18f, 0f, 0f), dark);
            B(r, "GuardFront", new Vector3(0f, -0.058f, 0.005f), new Vector3(0.015f, 0.055f, 0.013f), Vector3.zero, dark);
            B(r, "GuardBottom", new Vector3(0f, -0.082f, -0.03f), new Vector3(0.015f, 0.013f, 0.085f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.052f, -0.03f), new Vector3(0.012f, 0.04f, 0.012f), new Vector3(-16f, 0f, 0f), brass);

            // Цевьё, газовая трубка и ствол.
            B(r, "Handguard", new Vector3(0f, 0.025f, 0.39f), new Vector3(0.072f, 0.07f, 0.27f), Vector3.zero, wood);
            B(r, "HandguardLower", new Vector3(0f, -0.012f, 0.39f), new Vector3(0.06f, 0.03f, 0.25f), Vector3.zero, wood);
            for (int i = 0; i < 3; i++)
                B(r, "HandguardGroove" + i, new Vector3(0f, 0.055f, 0.31f + i * 0.075f), new Vector3(0.076f, 0.014f, 0.015f), Vector3.zero, dark);
            B(r, "GasTubeCover", new Vector3(0f, 0.088f, 0.36f), new Vector3(0.05f, 0.05f, 0.24f), Vector3.zero, wood);
            CZ(r, "GasTube", new Vector3(0f, 0.095f, 0.29f), 0.028f, 0.36f, dark);
            B(r, "GasBlock", new Vector3(0f, 0.072f, 0.62f), new Vector3(0.05f, 0.095f, 0.04f), new Vector3(18f, 0f, 0f), metal);
            CZ(r, "Barrel", new Vector3(0f, 0.055f, 0.64f), 0.03f, 0.54f, metal);
            CZ(r, "MuzzleBrake", new Vector3(0f, 0.055f, 0.935f), 0.048f, 0.075f, dark);
            CZ(r, "MuzzleRing", new Vector3(0f, 0.055f, 0.9f), 0.054f, 0.018f, accent);
            CZ(r, "CleaningRod", new Vector3(0f, 0.027f, 0.68f), 0.012f, 0.42f, metal);
            B(r, "FrontSightBlock", new Vector3(0f, 0.09f, 0.86f), new Vector3(0.034f, 0.075f, 0.036f), Vector3.zero, dark);
            B(r, "BayonetLug", new Vector3(0f, 0.025f, 0.89f), new Vector3(0.022f, 0.03f, 0.06f), Vector3.zero, dark);
            CZ(r, "Bore", new Vector3(0f, 0.055f, 0.975f), 0.032f, 0.006f, dark);

            // Прицельные: задняя «вилка» на колодке и мушка.
            B(r, "RearSightBase", new Vector3(0f, 0.132f, 0.2f), new Vector3(0.04f, 0.02f, 0.055f), Vector3.zero, dark);
            B(r, "RearSightL", new Vector3(-0.014f, 0.148f, 0.2f), new Vector3(0.011f, 0.024f, 0.018f), Vector3.zero, dark);
            B(r, "RearSightR", new Vector3(0.014f, 0.148f, 0.2f), new Vector3(0.011f, 0.024f, 0.018f), Vector3.zero, dark);
            B(r, "FrontSightBase", new Vector3(0f, 0.127f, 0.86f), new Vector3(0.03f, 0.026f, 0.04f), Vector3.zero, dark);
            B(r, "FrontSightPost", new Vector3(0f, 0.143f, 0.86f), new Vector3(0.007f, 0.018f, 0.014f), Vector3.zero, dark);
            B(r, "FrontSightEarL", new Vector3(-0.014f, 0.15f, 0.86f), new Vector3(0.006f, 0.03f, 0.018f), Vector3.zero, dark);
            B(r, "FrontSightEarR", new Vector3(0.014f, 0.15f, 0.86f), new Vector3(0.006f, 0.03f, 0.018f), Vector3.zero, dark);
            S(r, "FrontDot", new Vector3(0f, 0.151f, 0.865f), 0.008f, accent);

            // Изогнутый магазин из трёх секций.
            B(r, "MagTop", new Vector3(0f, -0.1f, 0.075f), new Vector3(0.05f, 0.17f, 0.085f), new Vector3(8f, 0f, 0f), dark);
            B(r, "MagMid", new Vector3(0f, -0.235f, 0.105f), new Vector3(0.05f, 0.17f, 0.083f), new Vector3(20f, 0f, 0f), dark);
            B(r, "MagLow", new Vector3(0f, -0.36f, 0.16f), new Vector3(0.05f, 0.13f, 0.08f), new Vector3(34f, 0f, 0f), dark);
            B(r, "MagRib", new Vector3(0f, -0.235f, 0.148f), new Vector3(0.02f, 0.24f, 0.01f), new Vector3(18f, 0f, 0f), metal);
            B(r, "MagBase", new Vector3(0f, -0.425f, 0.205f), new Vector3(0.056f, 0.02f, 0.09f), new Vector3(34f, 0f, 0f), accent);
            S(r, "SlingFront", new Vector3(-0.032f, 0.03f, 0.58f), 0.03f, brass);
            S(r, "SlingRear", new Vector3(0f, -0.1f, -0.46f), 0.032f, brass);
        }

        private static void BuildM4(Transform r, Material metal, Material dark, Material poly, Material accent, Material brass, Material dotRed, Material glass)
        {
            B(r, "Upper", new Vector3(0f, 0.055f, 0.02f), new Vector3(0.07f, 0.082f, 0.35f), Vector3.zero, metal);
            B(r, "Lower", new Vector3(0f, 0.002f, 0.0f), new Vector3(0.064f, 0.062f, 0.27f), Vector3.zero, poly);
            B(r, "TopRail", new Vector3(0f, 0.104f, 0.02f), new Vector3(0.034f, 0.016f, 0.43f), Vector3.zero, dark);
            for (int i = 0; i < 10; i++)
                B(r, "RailTooth" + i, new Vector3(0f, 0.115f, -0.17f + i * 0.04f), new Vector3(0.038f, 0.008f, 0.022f), Vector3.zero, poly);
            B(r, "EjectPort", new Vector3(0.038f, 0.072f, 0.03f), new Vector3(0.008f, 0.032f, 0.09f), Vector3.zero, dark);
            B(r, "EjectCover", new Vector3(0.037f, 0.072f, 0.03f), new Vector3(0.007f, 0.04f, 0.1f), Vector3.zero, metal);
            CX(r, "ForwardAssist", new Vector3(0.036f, 0.065f, -0.07f), 0.026f, 0.04f, dark);
            B(r, "MagRelease", new Vector3(0.035f, 0.015f, 0.06f), new Vector3(0.01f, 0.03f, 0.02f), Vector3.zero, brass);

            CZ(r, "Barrel", new Vector3(0f, 0.06f, 0.64f), 0.026f, 0.52f, metal);
            CZ(r, "BarrelNut", new Vector3(0f, 0.06f, 0.36f), 0.048f, 0.04f, dark);
            CZ(r, "MuzzleBrake", new Vector3(0f, 0.06f, 0.91f), 0.042f, 0.07f, dark);
            CZ(r, "MuzzleRing", new Vector3(0f, 0.06f, 0.875f), 0.046f, 0.016f, accent);
            B(r, "Handguard", new Vector3(0f, 0.058f, 0.44f), new Vector3(0.066f, 0.072f, 0.28f), Vector3.zero, poly);
            B(r, "HandguardRailTop", new Vector3(0f, 0.102f, 0.44f), new Vector3(0.034f, 0.014f, 0.27f), Vector3.zero, dark);
            B(r, "HandguardRailL", new Vector3(-0.037f, 0.058f, 0.44f), new Vector3(0.01f, 0.03f, 0.24f), Vector3.zero, dark);
            B(r, "HandguardRailR", new Vector3(0.037f, 0.058f, 0.44f), new Vector3(0.01f, 0.03f, 0.24f), Vector3.zero, dark);
            for (int i = 0; i < 4; i++)
                B(r, "HandguardVent" + i, new Vector3(0f, 0.095f, 0.35f + i * 0.058f), new Vector3(0.04f, 0.008f, 0.03f), Vector3.zero, dark);
            B(r, "GasBlock", new Vector3(0f, 0.078f, 0.7f), new Vector3(0.04f, 0.062f, 0.035f), Vector3.zero, dark);
            B(r, "FrontFoldedSight", new Vector3(0f, 0.118f, 0.75f), new Vector3(0.03f, 0.022f, 0.07f), Vector3.zero, dark);

            // Телескопический приклад.
            CZ(r, "BufferTube", new Vector3(0f, 0.065f, -0.28f), 0.032f, 0.24f, dark);
            B(r, "Stock", new Vector3(0f, 0.02f, -0.37f), new Vector3(0.056f, 0.13f, 0.24f), Vector3.zero, poly);
            B(r, "StockCheek", new Vector3(0f, 0.092f, -0.36f), new Vector3(0.05f, 0.036f, 0.2f), Vector3.zero, poly);
            B(r, "StockButt", new Vector3(0f, 0.015f, -0.495f), new Vector3(0.064f, 0.15f, 0.032f), Vector3.zero, dark);
            B(r, "StockLever", new Vector3(0f, 0.02f, -0.26f), new Vector3(0.066f, 0.03f, 0.03f), Vector3.zero, dark);

            B(r, "Grip", new Vector3(0f, -0.095f, -0.06f), new Vector3(0.056f, 0.17f, 0.078f), new Vector3(16f, 0f, 0f), poly);
            B(r, "GripCap", new Vector3(0f, -0.178f, -0.085f), new Vector3(0.062f, 0.014f, 0.082f), new Vector3(16f, 0f, 0f), dark);
            B(r, "GuardFront", new Vector3(0f, -0.045f, 0.025f), new Vector3(0.015f, 0.06f, 0.013f), Vector3.zero, dark);
            B(r, "GuardBottom", new Vector3(0f, -0.072f, -0.01f), new Vector3(0.015f, 0.013f, 0.08f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.04f, -0.008f), new Vector3(0.012f, 0.04f, 0.012f), new Vector3(-16f, 0f, 0f), brass);

            // Магазин.
            B(r, "MagTop", new Vector3(0f, -0.1f, 0.08f), new Vector3(0.048f, 0.17f, 0.082f), new Vector3(6f, 0f, 0f), dark);
            B(r, "MagLow", new Vector3(0f, -0.245f, 0.108f), new Vector3(0.048f, 0.16f, 0.082f), new Vector3(16f, 0f, 0f), dark);
            B(r, "MagBase", new Vector3(0f, -0.33f, 0.138f), new Vector3(0.056f, 0.02f, 0.092f), new Vector3(16f, 0f, 0f), accent);
            B(r, "MagRib", new Vector3(0f, -0.2f, 0.1f), new Vector3(0.012f, 0.24f, 0.01f), new Vector3(11f, 0f, 0f), metal);

            // Коллиматорный прицел: открытая рамка, красная точка в центре.
            B(r, "OpticMount", new Vector3(0f, 0.127f, 0.08f), new Vector3(0.042f, 0.028f, 0.12f), Vector3.zero, dark);
            B(r, "OpticBeselBottom", new Vector3(0f, 0.15f, 0.08f), new Vector3(0.046f, 0.012f, 0.086f), Vector3.zero, dark);
            B(r, "OpticBeselTop", new Vector3(0f, 0.196f, 0.08f), new Vector3(0.046f, 0.01f, 0.086f), Vector3.zero, dark);
            B(r, "OpticBeselL", new Vector3(-0.019f, 0.173f, 0.08f), new Vector3(0.008f, 0.052f, 0.086f), Vector3.zero, dark);
            B(r, "OpticBeselR", new Vector3(0.019f, 0.173f, 0.08f), new Vector3(0.008f, 0.052f, 0.086f), Vector3.zero, dark);
            S(r, "RedDot", new Vector3(0f, 0.172f, 0.07f), 0.011f, dotRed);
            B(r, "OpticKnob", new Vector3(0.03f, 0.165f, 0.08f), new Vector3(0.014f, 0.024f, 0.024f), Vector3.zero, brass);
            S(r, "SlingRear", new Vector3(-0.035f, 0.02f, -0.18f), 0.03f, brass);
        }

        private static void BuildSniper(Transform r, Material metal, Material dark, Material wood, Material poly, Material accent, Material brass, Material lens, Material reticle)
        {
            // Ложа с щекой и затыльником.
            B(r, "Stock", new Vector3(0f, -0.02f, -0.24f), new Vector3(0.066f, 0.13f, 0.6f), new Vector3(-4f, 0f, 0f), wood);
            B(r, "StockButt", new Vector3(0f, -0.05f, -0.56f), new Vector3(0.072f, 0.175f, 0.045f), new Vector3(-4f, 0f, 0f), dark);
            B(r, "StockCheek", new Vector3(0f, 0.072f, -0.3f), new Vector3(0.062f, 0.055f, 0.3f), new Vector3(-4f, 0f, 0f), wood);
            B(r, "Forend", new Vector3(0f, 0.0f, 0.33f), new Vector3(0.06f, 0.095f, 0.36f), new Vector3(3f, 0f, 0f), wood);
            B(r, "ForendTip", new Vector3(0f, 0.005f, 0.53f), new Vector3(0.052f, 0.078f, 0.05f), Vector3.zero, dark);
            B(r, "WristWrap", new Vector3(0f, -0.01f, -0.09f), new Vector3(0.06f, 0.06f, 0.1f), Vector3.zero, poly);

            // Затворная группа и ствол.
            B(r, "Receiver", new Vector3(0f, 0.055f, 0.03f), new Vector3(0.06f, 0.07f, 0.32f), Vector3.zero, metal);
            CZ(r, "BoltBody", new Vector3(0f, 0.07f, 0.02f), 0.04f, 0.3f, metal);
            CX(r, "BoltHandle", new Vector3(0.065f, 0.06f, -0.06f), 0.022f, 0.09f, brass);
            S(r, "BoltKnob", new Vector3(0.108f, 0.048f, -0.06f), 0.036f, brass);
            B(r, "EjectPort", new Vector3(0.032f, 0.072f, 0.04f), new Vector3(0.008f, 0.03f, 0.085f), Vector3.zero, dark);
            CZ(r, "Barrel", new Vector3(0f, 0.06f, 0.76f), 0.032f, 0.74f, metal);
            CZ(r, "MuzzleBrake", new Vector3(0f, 0.06f, 1.16f), 0.052f, 0.085f, dark);
            B(r, "BrakeSlotTop", new Vector3(0f, 0.088f, 1.16f), new Vector3(0.02f, 0.008f, 0.05f), Vector3.zero, accent);
            B(r, "BrakeSlotL", new Vector3(-0.028f, 0.06f, 1.16f), new Vector3(0.008f, 0.02f, 0.05f), Vector3.zero, accent);
            CZ(r, "Bore", new Vector3(0f, 0.06f, 1.206f), 0.036f, 0.006f, dark);

            // Спуск, магазин и сошки.
            B(r, "MagBox", new Vector3(0f, -0.012f, 0.08f), new Vector3(0.05f, 0.085f, 0.095f), Vector3.zero, dark);
            B(r, "MagFloor", new Vector3(0f, -0.06f, 0.08f), new Vector3(0.056f, 0.014f, 0.1f), Vector3.zero, accent);
            B(r, "GuardFront", new Vector3(0f, -0.01f, 0.005f), new Vector3(0.014f, 0.05f, 0.012f), Vector3.zero, dark);
            B(r, "GuardBottom", new Vector3(0f, -0.034f, -0.03f), new Vector3(0.014f, 0.012f, 0.08f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.004f, -0.03f), new Vector3(0.011f, 0.035f, 0.011f), new Vector3(-16f, 0f, 0f), brass);
            B(r, "BipodMount", new Vector3(0f, -0.04f, 0.58f), new Vector3(0.04f, 0.03f, 0.05f), Vector3.zero, dark);
            B(r, "BipodLegL", new Vector3(-0.075f, -0.135f, 0.6f), new Vector3(0.018f, 0.22f, 0.018f), new Vector3(0f, 0f, 25f), dark);
            B(r, "BipodLegR", new Vector3(0.075f, -0.135f, 0.6f), new Vector3(0.018f, 0.22f, 0.018f), new Vector3(0f, 0f, -25f), dark);
            S(r, "BipodFootL", new Vector3(-0.125f, -0.245f, 0.6f), 0.032f, metal);
            S(r, "BipodFootR", new Vector3(0.125f, -0.245f, 0.6f), 0.032f, metal);

            // Оптический прицел: полая труба, линза-оправа и сетка.
            B(r, "ScopeMount", new Vector3(0f, 0.108f, 0.08f), new Vector3(0.046f, 0.022f, 0.28f), Vector3.zero, dark);
            B(r, "ScopeRingRear", new Vector3(0f, 0.13f, -0.055f), new Vector3(0.052f, 0.045f, 0.035f), Vector3.zero, dark);
            B(r, "ScopeRingFront", new Vector3(0f, 0.13f, 0.22f), new Vector3(0.052f, 0.045f, 0.035f), Vector3.zero, dark);
            B(r, "ScopeTop", new Vector3(0f, 0.214f, 0.09f), new Vector3(0.036f, 0.012f, 0.4f), Vector3.zero, dark);
            B(r, "ScopeBottom", new Vector3(0f, 0.156f, 0.09f), new Vector3(0.036f, 0.012f, 0.4f), Vector3.zero, dark);
            B(r, "ScopeLeft", new Vector3(-0.03f, 0.185f, 0.09f), new Vector3(0.012f, 0.046f, 0.4f), Vector3.zero, dark);
            B(r, "ScopeRight", new Vector3(0.03f, 0.185f, 0.09f), new Vector3(0.012f, 0.046f, 0.4f), Vector3.zero, dark);
            B(r, "EyePieceTop", new Vector3(0f, 0.23f, -0.115f), new Vector3(0.086f, 0.014f, 0.032f), Vector3.zero, metal);
            B(r, "EyePieceBottom", new Vector3(0f, 0.14f, -0.115f), new Vector3(0.086f, 0.014f, 0.032f), Vector3.zero, metal);
            B(r, "EyePieceLeft", new Vector3(-0.038f, 0.185f, -0.115f), new Vector3(0.014f, 0.08f, 0.032f), Vector3.zero, metal);
            B(r, "EyePieceRight", new Vector3(0.038f, 0.185f, -0.115f), new Vector3(0.014f, 0.08f, 0.032f), Vector3.zero, metal);
            B(r, "ObjectiveTop", new Vector3(0f, 0.235f, 0.3f), new Vector3(0.094f, 0.014f, 0.03f), Vector3.zero, metal);
            B(r, "ObjectiveBottom", new Vector3(0f, 0.135f, 0.3f), new Vector3(0.094f, 0.014f, 0.03f), Vector3.zero, metal);
            B(r, "ObjectiveLeft", new Vector3(-0.042f, 0.185f, 0.3f), new Vector3(0.014f, 0.086f, 0.03f), Vector3.zero, metal);
            B(r, "ObjectiveRight", new Vector3(0.042f, 0.185f, 0.3f), new Vector3(0.014f, 0.086f, 0.03f), Vector3.zero, metal);
            B(r, "LensTop", new Vector3(0f, 0.225f, 0.292f), new Vector3(0.06f, 0.006f, 0.006f), Vector3.zero, lens);
            B(r, "LensBottom", new Vector3(0f, 0.145f, 0.292f), new Vector3(0.06f, 0.006f, 0.006f), Vector3.zero, lens);
            B(r, "LensLeft", new Vector3(-0.028f, 0.185f, 0.292f), new Vector3(0.006f, 0.06f, 0.006f), Vector3.zero, lens);
            B(r, "LensRight", new Vector3(0.028f, 0.185f, 0.292f), new Vector3(0.006f, 0.06f, 0.006f), Vector3.zero, lens);
            B(r, "ReticleV", new Vector3(0f, 0.185f, 0.28f), new Vector3(0.0025f, 0.056f, 0.0025f), Vector3.zero, reticle);
            B(r, "ReticleH", new Vector3(0f, 0.185f, 0.28f), new Vector3(0.056f, 0.0025f, 0.0025f), Vector3.zero, reticle);
            S(r, "ReticleDot", new Vector3(0f, 0.185f, 0.276f), 0.005f, reticle);
            S(r, "ScopeTurretTop", new Vector3(0f, 0.238f, 0.09f), 0.034f, metal);
            S(r, "ScopeTurretSide", new Vector3(0.044f, 0.185f, 0.09f), 0.034f, metal);
            S(r, "SlingLoop", new Vector3(-0.035f, -0.04f, 0.4f), 0.036f, brass);
        }

        private static void BuildLmg(Transform r, Material metal, Material dark, Material poly, Material accent, Material brass)
        {
            B(r, "Body", new Vector3(0f, 0.04f, 0.03f), new Vector3(0.09f, 0.135f, 0.44f), Vector3.zero, metal);
            B(r, "TopCover", new Vector3(0f, 0.113f, 0.02f), new Vector3(0.072f, 0.032f, 0.32f), Vector3.zero, dark);
            B(r, "FeedTray", new Vector3(0f, 0.086f, 0.02f), new Vector3(0.082f, 0.026f, 0.15f), Vector3.zero, dark);
            B(r, "FeedLatch", new Vector3(0.048f, 0.06f, 0.03f), new Vector3(0.012f, 0.04f, 0.06f), Vector3.zero, accent);
            B(r, "EjectPort", new Vector3(-0.047f, 0.065f, 0.02f), new Vector3(0.008f, 0.035f, 0.09f), Vector3.zero, dark);
            CX(r, "CockingHandle", new Vector3(0.052f, 0.065f, 0.03f), 0.022f, 0.04f, brass);

            // Ручка для переноски.
            B(r, "CarryStandL", new Vector3(-0.016f, 0.142f, 0.2f), new Vector3(0.014f, 0.045f, 0.022f), Vector3.zero, dark);
            B(r, "CarryStandR", new Vector3(0.016f, 0.142f, 0.38f), new Vector3(0.014f, 0.045f, 0.022f), Vector3.zero, dark);
            B(r, "CarryBar", new Vector3(0f, 0.168f, 0.29f), new Vector3(0.032f, 0.024f, 0.22f), Vector3.zero, dark);

            B(r, "Handguard", new Vector3(0f, 0.03f, 0.38f), new Vector3(0.078f, 0.07f, 0.18f), Vector3.zero, poly);
            for (int i = 0; i < 3; i++)
                B(r, "HandguardRib" + i, new Vector3(0f, 0.03f, 0.32f + i * 0.055f), new Vector3(0.084f, 0.074f, 0.012f), Vector3.zero, dark);
            CZ(r, "Barrel", new Vector3(0f, 0.06f, 0.75f), 0.038f, 0.68f, metal);
            B(r, "HeatShield", new Vector3(0f, 0.06f, 0.62f), new Vector3(0.068f, 0.074f, 0.3f), Vector3.zero, dark);
            for (int i = 0; i < 5; i++)
                B(r, "HeatVent" + i, new Vector3(0f, 0.1f, 0.51f + i * 0.055f), new Vector3(0.04f, 0.008f, 0.03f), Vector3.zero, poly);
            CZ(r, "GasTube", new Vector3(0f, 0.102f, 0.68f), 0.022f, 0.42f, dark);
            CZ(r, "Muzzle", new Vector3(0f, 0.06f, 1.1f), 0.054f, 0.08f, dark);
            CZ(r, "MuzzleRing", new Vector3(0f, 0.06f, 1.055f), 0.06f, 0.018f, accent);
            CZ(r, "Bore", new Vector3(0f, 0.06f, 1.142f), 0.036f, 0.006f, dark);

            // Короб с лентой.
            B(r, "AmmoBox", new Vector3(0f, -0.1f, 0.06f), new Vector3(0.14f, 0.185f, 0.17f), Vector3.zero, poly);
            B(r, "AmmoBoxStripe", new Vector3(0f, -0.085f, 0.147f), new Vector3(0.12f, 0.035f, 0.008f), Vector3.zero, accent);
            B(r, "AmmoBoxLatch", new Vector3(0f, -0.01f, 0.06f), new Vector3(0.1f, 0.025f, 0.12f), Vector3.zero, dark);
            B(r, "AmmoBoxBottom", new Vector3(0f, -0.198f, 0.06f), new Vector3(0.148f, 0.016f, 0.178f), Vector3.zero, dark);
            CZ(r, "BeltRound1", new Vector3(0.085f, 0.06f, -0.02f), 0.028f, 0.075f, brass);
            CZ(r, "BeltRound2", new Vector3(0.088f, 0.075f, -0.085f), 0.028f, 0.07f, brass);

            // Приклад и пистолетная рукоять.
            B(r, "Stock", new Vector3(0f, 0.0f, -0.35f), new Vector3(0.056f, 0.13f, 0.32f), Vector3.zero, poly);
            B(r, "StockCheek", new Vector3(0f, 0.078f, -0.34f), new Vector3(0.05f, 0.038f, 0.22f), Vector3.zero, poly);
            B(r, "ButtPad", new Vector3(0f, 0.0f, -0.52f), new Vector3(0.068f, 0.17f, 0.035f), Vector3.zero, dark);
            B(r, "Grip", new Vector3(0f, -0.09f, -0.1f), new Vector3(0.056f, 0.17f, 0.078f), new Vector3(16f, 0f, 0f), poly);
            B(r, "GripCap", new Vector3(0f, -0.175f, -0.125f), new Vector3(0.062f, 0.014f, 0.082f), new Vector3(16f, 0f, 0f), dark);
            B(r, "GuardFront", new Vector3(0f, -0.04f, -0.02f), new Vector3(0.015f, 0.055f, 0.013f), Vector3.zero, dark);
            B(r, "GuardBottom", new Vector3(0f, -0.065f, -0.055f), new Vector3(0.015f, 0.013f, 0.08f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.035f, -0.055f), new Vector3(0.012f, 0.04f, 0.012f), new Vector3(-16f, 0f, 0f), brass);

            // Сошки.
            B(r, "BipodMount", new Vector3(0f, 0.006f, 0.83f), new Vector3(0.044f, 0.035f, 0.05f), Vector3.zero, dark);
            B(r, "BipodLegL", new Vector3(-0.065f, -0.085f, 0.83f), new Vector3(0.018f, 0.22f, 0.018f), new Vector3(0f, 0f, 25f), dark);
            B(r, "BipodLegR", new Vector3(0.065f, -0.085f, 0.83f), new Vector3(0.018f, 0.22f, 0.018f), new Vector3(0f, 0f, -25f), dark);
            S(r, "BipodFootL", new Vector3(-0.112f, -0.195f, 0.83f), 0.03f, metal);
            S(r, "BipodFootR", new Vector3(0.112f, -0.195f, 0.83f), 0.03f, metal);

            // Прицельные приспособления.
            B(r, "RearSightBase", new Vector3(0f, 0.128f, 0.0f), new Vector3(0.044f, 0.016f, 0.04f), Vector3.zero, dark);
            B(r, "RearSightL", new Vector3(-0.015f, 0.15f, 0.0f), new Vector3(0.012f, 0.028f, 0.016f), Vector3.zero, dark);
            B(r, "RearSightR", new Vector3(0.015f, 0.15f, 0.0f), new Vector3(0.012f, 0.028f, 0.016f), Vector3.zero, dark);
            B(r, "FrontSightBase", new Vector3(0f, 0.125f, 0.93f), new Vector3(0.034f, 0.02f, 0.03f), Vector3.zero, dark);
            B(r, "FrontSightPost", new Vector3(0f, 0.143f, 0.93f), new Vector3(0.007f, 0.018f, 0.014f), Vector3.zero, dark);
            B(r, "FrontSightEarL", new Vector3(-0.014f, 0.15f, 0.93f), new Vector3(0.006f, 0.032f, 0.018f), Vector3.zero, dark);
            B(r, "FrontSightEarR", new Vector3(0.014f, 0.15f, 0.93f), new Vector3(0.006f, 0.032f, 0.018f), Vector3.zero, dark);
            S(r, "FrontDot", new Vector3(0f, 0.152f, 0.936f), 0.008f, accent);
            S(r, "SlingFront", new Vector3(-0.04f, 0.02f, 0.3f), 0.032f, brass);
            S(r, "SlingRear", new Vector3(0f, -0.1f, -0.44f), 0.032f, brass);
        }

        private static void BuildCrossbow(Transform r, Material metal, Material dark, Material wood, Material poly, Material accent, Material brass, Material lens, Material reticle, Material edge)
        {
            B(r, "Butt", new Vector3(0f, -0.01f, -0.37f), new Vector3(0.072f, 0.12f, 0.13f), new Vector3(-6f, 0f, 0f), wood);
            B(r, "ButtPad", new Vector3(0f, -0.015f, -0.445f), new Vector3(0.078f, 0.135f, 0.03f), new Vector3(-6f, 0f, 0f), dark);
            B(r, "Stock", new Vector3(0f, 0.03f, -0.13f), new Vector3(0.058f, 0.078f, 0.42f), Vector3.zero, wood);
            B(r, "StockInlay", new Vector3(0f, 0.03f, -0.13f), new Vector3(0.062f, 0.022f, 0.26f), Vector3.zero, accent);
            B(r, "Cheek", new Vector3(0f, 0.075f, -0.22f), new Vector3(0.055f, 0.036f, 0.2f), Vector3.zero, wood);
            B(r, "Rail", new Vector3(0f, 0.085f, 0.25f), new Vector3(0.032f, 0.036f, 0.68f), Vector3.zero, metal);
            B(r, "RailGroove", new Vector3(0f, 0.106f, 0.25f), new Vector3(0.012f, 0.01f, 0.62f), Vector3.zero, dark);

            // Рукоять и спуск.
            B(r, "Grip", new Vector3(0f, -0.07f, -0.08f), new Vector3(0.056f, 0.16f, 0.075f), new Vector3(15f, 0f, 0f), wood);
            B(r, "GripCap", new Vector3(0f, -0.15f, -0.103f), new Vector3(0.062f, 0.014f, 0.08f), new Vector3(15f, 0f, 0f), dark);
            B(r, "GuardFront", new Vector3(0f, -0.04f, 0.012f), new Vector3(0.014f, 0.05f, 0.012f), Vector3.zero, dark);
            B(r, "GuardBottom", new Vector3(0f, -0.063f, -0.02f), new Vector3(0.014f, 0.012f, 0.075f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.035f, -0.02f), new Vector3(0.011f, 0.038f, 0.011f), new Vector3(-16f, 0f, 0f), brass);

            // Плечи лука, эксцентрики и тетива.
            B(r, "LimbL", new Vector3(-0.2f, 0.085f, 0.4f), new Vector3(0.42f, 0.026f, 0.044f), new Vector3(0f, -16f, 0f), wood);
            B(r, "LimbR", new Vector3(0.2f, 0.085f, 0.4f), new Vector3(0.42f, 0.026f, 0.044f), new Vector3(0f, 16f, 0f), wood);
            B(r, "LimbTipL", new Vector3(-0.4f, 0.085f, 0.345f), new Vector3(0.08f, 0.032f, 0.05f), Vector3.zero, dark);
            B(r, "LimbTipR", new Vector3(0.4f, 0.085f, 0.345f), new Vector3(0.08f, 0.032f, 0.05f), Vector3.zero, dark);
            CX(r, "CamL", new Vector3(-0.405f, 0.085f, 0.335f), 0.1f, 0.035f, brass);
            CX(r, "CamR", new Vector3(0.405f, 0.085f, 0.335f), 0.1f, 0.035f, brass);
            B(r, "Riser", new Vector3(0f, 0.085f, 0.455f), new Vector3(0.11f, 0.05f, 0.055f), Vector3.zero, metal);
            Line(r, "StringL", new Vector3(-0.405f, 0.085f, 0.335f), new Vector3(0f, 0.088f, 0.075f), 0.008f, poly);
            Line(r, "StringR", new Vector3(0.405f, 0.085f, 0.335f), new Vector3(0f, 0.088f, 0.075f), 0.008f, poly);
            B(r, "Latch", new Vector3(0f, 0.088f, 0.06f), new Vector3(0.035f, 0.03f, 0.065f), Vector3.zero, dark);

            // Стремя.
            B(r, "StirrupL", new Vector3(-0.085f, 0.085f, 0.67f), new Vector3(0.02f, 0.022f, 0.24f), Vector3.zero, dark);
            B(r, "StirrupR", new Vector3(0.085f, 0.085f, 0.67f), new Vector3(0.02f, 0.022f, 0.24f), Vector3.zero, dark);
            B(r, "StirrupFront", new Vector3(0f, 0.085f, 0.79f), new Vector3(0.19f, 0.022f, 0.02f), Vector3.zero, dark);

            // Болт на направляющей.
            CZ(r, "BoltShaft", new Vector3(0f, 0.113f, 0.35f), 0.014f, 0.58f, metal);
            B(r, "BoltHead", new Vector3(0f, 0.113f, 0.665f), new Vector3(0.04f, 0.028f, 0.07f), Vector3.zero, edge);
            B(r, "FletchA", new Vector3(0.018f, 0.12f, 0.08f), new Vector3(0.03f, 0.006f, 0.09f), new Vector3(0f, 0f, 20f), accent);
            B(r, "FletchB", new Vector3(-0.018f, 0.12f, 0.08f), new Vector3(0.03f, 0.006f, 0.09f), new Vector3(0f, 0f, -20f), accent);
            B(r, "FletchC", new Vector3(0f, 0.133f, 0.08f), new Vector3(0.006f, 0.03f, 0.09f), Vector3.zero, accent);

            // Коллиматорный прицел с перекрестием.
            B(r, "OpticMount", new Vector3(0f, 0.132f, 0.14f), new Vector3(0.036f, 0.026f, 0.14f), Vector3.zero, dark);
            B(r, "OpticBottom", new Vector3(0f, 0.154f, 0.16f), new Vector3(0.044f, 0.01f, 0.09f), Vector3.zero, dark);
            B(r, "OpticTop", new Vector3(0f, 0.202f, 0.16f), new Vector3(0.044f, 0.01f, 0.09f), Vector3.zero, dark);
            B(r, "OpticL", new Vector3(-0.018f, 0.178f, 0.16f), new Vector3(0.008f, 0.05f, 0.09f), Vector3.zero, dark);
            B(r, "OpticR", new Vector3(0.018f, 0.178f, 0.16f), new Vector3(0.008f, 0.05f, 0.09f), Vector3.zero, dark);
            B(r, "OpticReticleH", new Vector3(0f, 0.178f, 0.14f), new Vector3(0.032f, 0.003f, 0.003f), Vector3.zero, reticle);
            B(r, "OpticReticleV", new Vector3(0f, 0.178f, 0.14f), new Vector3(0.003f, 0.032f, 0.003f), Vector3.zero, reticle);
            S(r, "OpticCenter", new Vector3(0f, 0.178f, 0.136f), 0.006f, reticle);
            S(r, "OpticSideLens", new Vector3(-0.023f, 0.178f, 0.16f), 0.012f, lens);
            S(r, "OpticSideLensR", new Vector3(0.023f, 0.178f, 0.16f), 0.012f, lens);
            S(r, "SlingLoop", new Vector3(0f, -0.05f, -0.4f), 0.032f, brass);
        }

        private static void BuildGl(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass, Material cavity)
        {
            B(r, "Receiver", new Vector3(0f, 0.045f, -0.04f), new Vector3(0.08f, 0.14f, 0.28f), Vector3.zero, metal);
            B(r, "ReceiverTop", new Vector3(0f, 0.122f, -0.04f), new Vector3(0.06f, 0.018f, 0.24f), Vector3.zero, dark);
            B(r, "SidePlate", new Vector3(0.043f, 0.045f, -0.05f), new Vector3(0.008f, 0.08f, 0.16f), Vector3.zero, poly);
            S(r, "PivotPinFront", new Vector3(0.045f, 0.03f, 0.06f), 0.03f, brass);
            S(r, "PivotPinRear", new Vector3(0.045f, 0.03f, -0.13f), 0.03f, brass);

            // Толстый ствол гранатомёта с усиливающими кольцами.
            CZ(r, "Barrel", new Vector3(0f, 0.085f, 0.32f), 0.115f, 0.58f, metal);
            CZ(r, "BandFront", new Vector3(0f, 0.085f, 0.14f), 0.126f, 0.026f, dark);
            CZ(r, "BandRear", new Vector3(0f, 0.085f, 0.5f), 0.122f, 0.024f, dark);
            CZ(r, "Muzzle", new Vector3(0f, 0.085f, 0.645f), 0.134f, 0.075f, dark);
            CZ(r, "MuzzleRing", new Vector3(0f, 0.085f, 0.6f), 0.14f, 0.02f, accent);
            CZ(r, "Bore", new Vector3(0f, 0.085f, 0.685f), 0.088f, 0.008f, cavity);
            CZ(r, "BoreRim", new Vector3(0f, 0.085f, 0.68f), 0.112f, 0.014f, metal);

            // Подствольный цевьё-насос.
            B(r, "Pump", new Vector3(0f, 0.005f, 0.28f), new Vector3(0.092f, 0.082f, 0.22f), Vector3.zero, wood);
            for (int i = 0; i < 5; i++)
                B(r, "PumpRib" + i, new Vector3(0f, 0.005f, 0.19f + i * 0.045f), new Vector3(0.098f, 0.088f, 0.012f), Vector3.zero, dark);
            B(r, "ActionBarL", new Vector3(-0.05f, 0.055f, 0.16f), new Vector3(0.012f, 0.018f, 0.3f), Vector3.zero, dark);
            B(r, "ActionBarR", new Vector3(0.05f, 0.055f, 0.16f), new Vector3(0.012f, 0.018f, 0.3f), Vector3.zero, dark);

            // Приклад, рукоять и спуск.
            B(r, "Stock", new Vector3(0f, -0.01f, -0.34f), new Vector3(0.06f, 0.125f, 0.34f), new Vector3(-6f, 0f, 0f), wood);
            B(r, "StockCheek", new Vector3(0f, 0.055f, -0.33f), new Vector3(0.052f, 0.036f, 0.24f), new Vector3(-6f, 0f, 0f), wood);
            B(r, "ButtPad", new Vector3(0f, -0.03f, -0.51f), new Vector3(0.068f, 0.165f, 0.035f), new Vector3(-6f, 0f, 0f), dark);
            B(r, "Grip", new Vector3(0f, -0.09f, -0.1f), new Vector3(0.058f, 0.17f, 0.078f), new Vector3(16f, 0f, 0f), wood);
            B(r, "GripCap", new Vector3(0f, -0.175f, -0.125f), new Vector3(0.064f, 0.014f, 0.082f), new Vector3(16f, 0f, 0f), dark);
            B(r, "GuardFront", new Vector3(0f, -0.045f, -0.02f), new Vector3(0.015f, 0.055f, 0.013f), Vector3.zero, dark);
            B(r, "GuardBottom", new Vector3(0f, -0.07f, -0.055f), new Vector3(0.015f, 0.013f, 0.08f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.04f, -0.055f), new Vector3(0.012f, 0.04f, 0.012f), new Vector3(-16f, 0f, 0f), brass);

            // Откидной прицел и боковой квадрант.
            B(r, "RearSightBase", new Vector3(0f, 0.14f, -0.08f), new Vector3(0.044f, 0.018f, 0.045f), Vector3.zero, dark);
            B(r, "RearSightL", new Vector3(-0.015f, 0.18f, -0.08f), new Vector3(0.012f, 0.044f, 0.015f), Vector3.zero, dark);
            B(r, "RearSightR", new Vector3(0.015f, 0.18f, -0.08f), new Vector3(0.012f, 0.044f, 0.015f), Vector3.zero, dark);
            B(r, "RearSightTop", new Vector3(0f, 0.202f, -0.08f), new Vector3(0.044f, 0.008f, 0.015f), Vector3.zero, dark);
            B(r, "FrontSightBase", new Vector3(0f, 0.14f, 0.56f), new Vector3(0.034f, 0.04f, 0.036f), Vector3.zero, dark);
            B(r, "FrontSightPost", new Vector3(0f, 0.172f, 0.56f), new Vector3(0.007f, 0.022f, 0.014f), Vector3.zero, dark);
            B(r, "FrontSightEarL", new Vector3(-0.014f, 0.175f, 0.56f), new Vector3(0.006f, 0.036f, 0.018f), Vector3.zero, dark);
            B(r, "FrontSightEarR", new Vector3(0.014f, 0.175f, 0.56f), new Vector3(0.006f, 0.036f, 0.018f), Vector3.zero, dark);
            S(r, "FrontDot", new Vector3(0f, 0.18f, 0.566f), 0.008f, accent);
            B(r, "QuadrantMount", new Vector3(-0.052f, 0.142f, -0.02f), new Vector3(0.022f, 0.034f, 0.06f), Vector3.zero, dark);
            B(r, "QuadrantArm", new Vector3(-0.052f, 0.19f, 0.03f), new Vector3(0.016f, 0.1f, 0.016f), new Vector3(-25f, 0f, 0f), accent);
            B(r, "QuadrantScale", new Vector3(-0.04f, 0.145f, 0.03f), new Vector3(0.02f, 0.06f, 0.035f), Vector3.zero, brass);
            S(r, "SlingFront", new Vector3(-0.04f, 0.02f, 0.3f), 0.032f, brass);
        }

        private static void BuildRailgun(Transform r, Material metal, Material dark, Material poly, Material accent, Material brass, Material lens, Material energy)
        {
            // Корпус и боковые панели с вентиляцией.
            B(r, "Body", new Vector3(0f, 0.04f, 0.05f), new Vector3(0.085f, 0.135f, 0.52f), Vector3.zero, metal);
            B(r, "BodyTop", new Vector3(0f, 0.112f, 0.05f), new Vector3(0.062f, 0.022f, 0.46f), Vector3.zero, dark);
            B(r, "SidePanelL", new Vector3(-0.047f, 0.04f, 0.08f), new Vector3(0.012f, 0.09f, 0.32f), Vector3.zero, poly);
            B(r, "SidePanelR", new Vector3(0.047f, 0.04f, 0.08f), new Vector3(0.012f, 0.09f, 0.32f), Vector3.zero, poly);
            for (int i = 0; i < 4; i++)
            {
                B(r, "VentL" + i, new Vector3(-0.054f, 0.05f, -0.02f + i * 0.06f), new Vector3(0.008f, 0.045f, 0.018f), Vector3.zero, accent);
                B(r, "VentR" + i, new Vector3(0.054f, 0.05f, -0.02f + i * 0.06f), new Vector3(0.008f, 0.045f, 0.018f), Vector3.zero, accent);
                B(r, "VentCoreL" + i, new Vector3(-0.057f, 0.05f, -0.02f + i * 0.06f), new Vector3(0.004f, 0.022f, 0.01f), Vector3.zero, energy);
                B(r, "VentCoreR" + i, new Vector3(0.057f, 0.05f, -0.02f + i * 0.06f), new Vector3(0.004f, 0.022f, 0.01f), Vector3.zero, energy);
            }

            // Два рельса и энергетические направляющие.
            B(r, "RailL", new Vector3(-0.026f, 0.06f, 0.73f), new Vector3(0.018f, 0.06f, 0.62f), Vector3.zero, metal);
            B(r, "RailR", new Vector3(0.026f, 0.06f, 0.73f), new Vector3(0.018f, 0.06f, 0.62f), Vector3.zero, metal);
            B(r, "RailCoreL", new Vector3(-0.014f, 0.06f, 0.73f), new Vector3(0.007f, 0.022f, 0.58f), Vector3.zero, energy);
            B(r, "RailCoreR", new Vector3(0.014f, 0.06f, 0.73f), new Vector3(0.007f, 0.022f, 0.58f), Vector3.zero, energy);
            B(r, "RailSpineTop", new Vector3(0f, 0.094f, 0.73f), new Vector3(0.036f, 0.01f, 0.62f), Vector3.zero, dark);
            B(r, "RailSpineBottom", new Vector3(0f, 0.026f, 0.73f), new Vector3(0.036f, 0.01f, 0.62f), Vector3.zero, dark);

            // Катушки-ускорители: рамки вокруг рельсов.
            for (int i = 0; i < 6; i++)
            {
                float z = 0.3f + i * 0.14f;
                B(r, "CoilTop" + i, new Vector3(0f, 0.118f, z), new Vector3(0.15f, 0.016f, 0.034f), Vector3.zero, dark);
                B(r, "CoilBottom" + i, new Vector3(0f, 0.002f, z), new Vector3(0.15f, 0.016f, 0.034f), Vector3.zero, dark);
                B(r, "CoilL" + i, new Vector3(-0.068f, 0.06f, z), new Vector3(0.016f, 0.104f, 0.034f), Vector3.zero, dark);
                B(r, "CoilR" + i, new Vector3(0.068f, 0.06f, z), new Vector3(0.016f, 0.104f, 0.034f), Vector3.zero, dark);
                B(r, "CoilGlowL" + i, new Vector3(-0.078f, 0.06f, z), new Vector3(0.005f, 0.07f, 0.018f), Vector3.zero, energy);
                B(r, "CoilGlowR" + i, new Vector3(0.078f, 0.06f, z), new Vector3(0.005f, 0.07f, 0.018f), Vector3.zero, energy);
            }

            // Дульный узел с двумя губками.
            B(r, "ProngTop", new Vector3(0f, 0.092f, 1.075f), new Vector3(0.072f, 0.024f, 0.15f), Vector3.zero, metal);
            B(r, "ProngBottom", new Vector3(0f, 0.028f, 1.075f), new Vector3(0.072f, 0.024f, 0.15f), Vector3.zero, metal);
            B(r, "ProngL", new Vector3(-0.042f, 0.06f, 1.06f), new Vector3(0.018f, 0.09f, 0.1f), Vector3.zero, dark);
            B(r, "ProngR", new Vector3(0.042f, 0.06f, 1.06f), new Vector3(0.018f, 0.09f, 0.1f), Vector3.zero, dark);
            B(r, "ProngTipTop", new Vector3(0f, 0.1f, 1.15f), new Vector3(0.06f, 0.012f, 0.02f), Vector3.zero, accent);
            B(r, "ProngTipBottom", new Vector3(0f, 0.02f, 1.15f), new Vector3(0.06f, 0.012f, 0.02f), Vector3.zero, accent);

            // Скелетный приклад.
            B(r, "StockTop", new Vector3(0f, 0.102f, -0.3f), new Vector3(0.05f, 0.042f, 0.36f), Vector3.zero, metal);
            B(r, "StockBrace", new Vector3(0f, -0.03f, -0.28f), new Vector3(0.042f, 0.04f, 0.28f), new Vector3(-10f, 0f, 0f), poly);
            B(r, "StockCheek", new Vector3(0f, 0.132f, -0.3f), new Vector3(0.052f, 0.036f, 0.24f), Vector3.zero, poly);
            B(r, "StockCheekGlow", new Vector3(0f, 0.152f, -0.3f), new Vector3(0.026f, 0.006f, 0.2f), Vector3.zero, accent);
            B(r, "StockButt", new Vector3(0f, 0.02f, -0.5f), new Vector3(0.072f, 0.18f, 0.042f), Vector3.zero, dark);
            B(r, "StockButtGlow", new Vector3(0f, 0.02f, -0.522f), new Vector3(0.04f, 0.12f, 0.008f), Vector3.zero, energy);

            // Рукоять, спуск и энергоячейка.
            B(r, "Grip", new Vector3(0f, -0.09f, -0.08f), new Vector3(0.058f, 0.17f, 0.08f), new Vector3(16f, 0f, 0f), poly);
            B(r, "GripCap", new Vector3(0f, -0.176f, -0.103f), new Vector3(0.064f, 0.014f, 0.084f), new Vector3(16f, 0f, 0f), dark);
            B(r, "GuardFront", new Vector3(0f, -0.045f, 0.012f), new Vector3(0.015f, 0.055f, 0.013f), Vector3.zero, dark);
            B(r, "GuardBottom", new Vector3(0f, -0.07f, -0.022f), new Vector3(0.015f, 0.013f, 0.08f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.04f, -0.022f), new Vector3(0.012f, 0.04f, 0.012f), new Vector3(-16f, 0f, 0f), brass);
            B(r, "Battery", new Vector3(0f, -0.11f, 0.12f), new Vector3(0.074f, 0.14f, 0.2f), Vector3.zero, poly);
            B(r, "BatteryGlowL", new Vector3(-0.039f, -0.11f, 0.12f), new Vector3(0.008f, 0.09f, 0.14f), Vector3.zero, energy);
            B(r, "BatteryGlowR", new Vector3(0.039f, -0.11f, 0.12f), new Vector3(0.008f, 0.09f, 0.14f), Vector3.zero, energy);
            B(r, "BatteryCap", new Vector3(0f, -0.185f, 0.12f), new Vector3(0.08f, 0.016f, 0.21f), Vector3.zero, dark);
            B(r, "BatteryCellA", new Vector3(0f, -0.11f, 0.23f), new Vector3(0.03f, 0.1f, 0.02f), Vector3.zero, brass);
            S(r, "BatteryTerminal", new Vector3(0f, -0.04f, 0.12f), 0.03f, brass);

            // Прицел с голографической сеткой.
            B(r, "OpticMount", new Vector3(0f, 0.128f, 0.07f), new Vector3(0.044f, 0.028f, 0.14f), Vector3.zero, dark);
            B(r, "OpticBottom", new Vector3(0f, 0.158f, 0.08f), new Vector3(0.048f, 0.012f, 0.09f), Vector3.zero, dark);
            B(r, "OpticTop", new Vector3(0f, 0.214f, 0.08f), new Vector3(0.048f, 0.012f, 0.09f), Vector3.zero, dark);
            B(r, "OpticL", new Vector3(-0.02f, 0.186f, 0.08f), new Vector3(0.008f, 0.056f, 0.09f), Vector3.zero, dark);
            B(r, "OpticR", new Vector3(0.02f, 0.186f, 0.08f), new Vector3(0.008f, 0.056f, 0.09f), Vector3.zero, dark);
            B(r, "ReticleH", new Vector3(0f, 0.186f, 0.062f), new Vector3(0.036f, 0.003f, 0.003f), Vector3.zero, energy);
            B(r, "ReticleV", new Vector3(0f, 0.186f, 0.062f), new Vector3(0.003f, 0.036f, 0.003f), Vector3.zero, energy);
            S(r, "ReticleDot", new Vector3(0f, 0.186f, 0.057f), 0.007f, energy);
            S(r, "OpticLensL", new Vector3(-0.025f, 0.186f, 0.08f), 0.012f, lens);
            S(r, "OpticLensR", new Vector3(0.025f, 0.186f, 0.08f), 0.012f, lens);
            S(r, "SlingRear", new Vector3(-0.035f, 0.075f, -0.43f), 0.032f, brass);
        }

        // ------------------------------------------------------------------
        //  Обычное и необычное оружие
        // ------------------------------------------------------------------

        private static void BuildCrowbar(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass, Material edge)
        {
            // Восьмигранный стальной лом.
            B(r, "Shaft", new Vector3(0f, 0.115f, 0.27f), new Vector3(0.042f, 0.042f, 0.64f), new Vector3(0f, 0f, 45f), metal);
            B(r, "ShaftFlatTop", new Vector3(0f, 0.138f, 0.27f), new Vector3(0.022f, 0.01f, 0.62f), Vector3.zero, edge);
            B(r, "ShaftFlatSide", new Vector3(0.03f, 0.115f, 0.27f), new Vector3(0.01f, 0.022f, 0.62f), Vector3.zero, dark);
            // Задняя лопатка.
            B(r, "Chisel", new Vector3(0f, 0.115f, -0.075f), new Vector3(0.07f, 0.026f, 0.1f), new Vector3(-8f, 0f, 0f), metal);
            B(r, "ChiselEdge", new Vector3(0f, 0.108f, -0.132f), new Vector3(0.074f, 0.012f, 0.032f), Vector3.zero, edge);
            // Изогнутый гвоздодёр.
            B(r, "HookLower", new Vector3(0f, 0.17f, 0.63f), new Vector3(0.04f, 0.11f, 0.1f), new Vector3(-22f, 0f, 0f), metal);
            B(r, "HookBend", new Vector3(0f, 0.235f, 0.675f), new Vector3(0.042f, 0.07f, 0.09f), new Vector3(-58f, 0f, 0f), metal);
            B(r, "HookTip", new Vector3(0f, 0.265f, 0.635f), new Vector3(0.036f, 0.058f, 0.1f), new Vector3(14f, 0f, 0f), dark);
            B(r, "HookClaw", new Vector3(0f, 0.27f, 0.59f), new Vector3(0.034f, 0.025f, 0.06f), new Vector3(34f, 0f, 0f), edge);
            // Рукоять: резина, кольца, цветная метка владельца.
            B(r, "Grip", new Vector3(0f, 0.115f, 0.02f), new Vector3(0.066f, 0.066f, 0.25f), new Vector3(0f, 0f, 45f), poly);
            for (int i = 0; i < 6; i++)
                B(r, "GripRing" + i, new Vector3(0f, 0.115f, -0.08f + i * 0.041f), new Vector3(0.072f, 0.072f, 0.014f), new Vector3(0f, 0f, 45f), dark);
            B(r, "GripStripe", new Vector3(0f, 0.115f, 0.129f), new Vector3(0.069f, 0.069f, 0.024f), new Vector3(0f, 0f, 45f), accent);
            B(r, "GripCollar", new Vector3(0f, 0.115f, 0.158f), new Vector3(0.078f, 0.078f, 0.018f), new Vector3(0f, 0f, 45f), brass);
            S(r, "HangHole", new Vector3(0f, 0.115f, -0.165f), 0.03f, dark);
            S(r, "HangHoleRim", new Vector3(0f, 0.115f, -0.16f), 0.044f, brass);
        }

        private static void BuildM1911(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass, Material cavity)
        {
            // Массивный затвор с продольными гранями.
            B(r, "Slide", new Vector3(0f, 0.068f, 0.09f), new Vector3(0.062f, 0.072f, 0.31f), Vector3.zero, metal);
            B(r, "SlideTop", new Vector3(0f, 0.108f, 0.09f), new Vector3(0.032f, 0.012f, 0.29f), Vector3.zero, dark);
            B(r, "SlideFlatL", new Vector3(-0.032f, 0.075f, 0.09f), new Vector3(0.006f, 0.03f, 0.22f), Vector3.zero, dark);
            B(r, "SlideFlatR", new Vector3(0.032f, 0.075f, 0.09f), new Vector3(0.006f, 0.03f, 0.22f), Vector3.zero, dark);
            for (int i = 0; i < 6; i++)
                B(r, "Serration" + i, new Vector3(0f, 0.068f, -0.045f + i * 0.013f), new Vector3(0.065f, 0.062f, 0.006f), Vector3.zero, dark);
            CZ(r, "Barrel", new Vector3(0f, 0.068f, 0.255f), 0.03f, 0.03f, dark);
            CZ(r, "BarrelCrown", new Vector3(0f, 0.068f, 0.27f), 0.038f, 0.014f, metal);
            CZ(r, "Bore", new Vector3(0f, 0.068f, 0.279f), 0.02f, 0.006f, cavity);
            B(r, "Frame", new Vector3(0f, 0.024f, 0.04f), new Vector3(0.058f, 0.03f, 0.23f), Vector3.zero, metal);
            B(r, "DustCover", new Vector3(0f, 0.03f, 0.145f), new Vector3(0.052f, 0.022f, 0.1f), Vector3.zero, dark);
            B(r, "RecoilSpring", new Vector3(0f, 0.018f, 0.155f), new Vector3(0.02f, 0.022f, 0.07f), Vector3.zero, brass);
            CZ(r, "SlideStopPin", new Vector3(0.032f, 0.045f, 0.06f), 0.02f, 0.01f, dark);
            CZ(r, "SlideStopPinL", new Vector3(-0.032f, 0.045f, 0.06f), 0.02f, 0.01f, dark);
            B(r, "TriggerGuardFront", new Vector3(0f, -0.028f, 0.088f), new Vector3(0.016f, 0.062f, 0.014f), Vector3.zero, dark);
            B(r, "TriggerGuardBottom", new Vector3(0f, -0.057f, 0.045f), new Vector3(0.016f, 0.014f, 0.1f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.02f, 0.045f), new Vector3(0.012f, 0.044f, 0.012f), new Vector3(-18f, 0f, 0f), brass);
            B(r, "GripSafety", new Vector3(0f, -0.035f, -0.035f), new Vector3(0.03f, 0.1f, 0.016f), new Vector3(15f, 0f, 0f), dark);
            B(r, "Grip", new Vector3(0f, -0.09f, -0.03f), new Vector3(0.058f, 0.19f, 0.09f), new Vector3(16f, 0f, 0f), poly);
            B(r, "GripPanelL", new Vector3(-0.032f, -0.09f, -0.03f), new Vector3(0.009f, 0.14f, 0.06f), new Vector3(16f, 0f, 0f), wood);
            B(r, "GripPanelR", new Vector3(0.032f, -0.09f, -0.03f), new Vector3(0.009f, 0.14f, 0.06f), new Vector3(16f, 0f, 0f), wood);
            B(r, "GripDiamondL", new Vector3(-0.037f, -0.09f, -0.03f), new Vector3(0.006f, 0.05f, 0.025f), new Vector3(16f, 0f, 45f), dark);
            S(r, "GripScrewL", new Vector3(-0.037f, -0.085f, -0.025f), 0.014f, brass);
            S(r, "GripScrewR", new Vector3(0.037f, -0.085f, -0.025f), 0.014f, brass);
            B(r, "MagBase", new Vector3(0f, -0.186f, -0.06f), new Vector3(0.066f, 0.02f, 0.098f), new Vector3(16f, 0f, 0f), dark);
            B(r, "GripLanyard", new Vector3(0f, -0.19f, -0.095f), new Vector3(0.02f, 0.04f, 0.018f), new Vector3(16f, 0f, 0f), brass);
            B(r, "Hammer", new Vector3(0f, 0.088f, -0.066f), new Vector3(0.02f, 0.038f, 0.028f), new Vector3(-20f, 0f, 0f), dark);
            B(r, "HammerSpur", new Vector3(0f, 0.11f, -0.08f), new Vector3(0.034f, 0.012f, 0.026f), new Vector3(-10f, 0f, 0f), dark);
            B(r, "ThumbSafety", new Vector3(-0.032f, 0.078f, -0.045f), new Vector3(0.014f, 0.028f, 0.03f), Vector3.zero, dark);
            // Прицельные: мушка и целик с белыми точками.
            B(r, "RearSightL", new Vector3(-0.018f, 0.122f, -0.028f), new Vector3(0.014f, 0.024f, 0.02f), Vector3.zero, dark);
            B(r, "RearSightR", new Vector3(0.018f, 0.122f, -0.028f), new Vector3(0.014f, 0.024f, 0.02f), Vector3.zero, dark);
            B(r, "FrontSight", new Vector3(0f, 0.122f, 0.215f), new Vector3(0.012f, 0.024f, 0.018f), Vector3.zero, dark);
            S(r, "DotRearL", new Vector3(-0.018f, 0.127f, -0.017f), 0.008f, accent);
            S(r, "DotRearR", new Vector3(0.018f, 0.127f, -0.017f), 0.008f, accent);
            S(r, "DotFront", new Vector3(0f, 0.127f, 0.224f), 0.008f, accent);
        }

        private static void BuildRevolver(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass, Material cavity)
        {
            // Ствол с вентилируемой планкой и кожухом выталкивателя.
            CZ(r, "Barrel", new Vector3(0f, 0.08f, 0.3f), 0.037f, 0.34f, metal);
            CZ(r, "BarrelLiner", new Vector3(0f, 0.08f, 0.468f), 0.026f, 0.014f, dark);
            B(r, "TopRib", new Vector3(0f, 0.108f, 0.3f), new Vector3(0.03f, 0.022f, 0.34f), Vector3.zero, dark);
            for (int i = 0; i < 5; i++)
                B(r, "RibVent" + i, new Vector3(0f, 0.108f, 0.19f + i * 0.055f), new Vector3(0.036f, 0.01f, 0.022f), Vector3.zero, accent);
            B(r, "UnderLug", new Vector3(0f, 0.045f, 0.3f), new Vector3(0.036f, 0.04f, 0.3f), Vector3.zero, metal);
            CZ(r, "EjectorRod", new Vector3(0f, 0.045f, 0.3f), 0.018f, 0.3f, dark);
            CZ(r, "EjectorKnob", new Vector3(0f, 0.045f, 0.462f), 0.028f, 0.03f, brass);
            B(r, "FrontSight", new Vector3(0f, 0.132f, 0.43f), new Vector3(0.012f, 0.032f, 0.026f), new Vector3(18f, 0f, 0f), dark);
            S(r, "FrontSightDot", new Vector3(0f, 0.142f, 0.416f), 0.01f, accent);
            // Барабан с шестью камĂорами и долами.
            CZ(r, "Cylinder", new Vector3(0f, 0.08f, 0.1f), 0.115f, 0.145f, metal);
            for (int i = 0; i < 6; i++)
            {
                float ang = i * 60f;
                float rad = ang * Mathf.Deg2Rad;
                Vector3 p = new Vector3(Mathf.Sin(rad) * 0.05f, 0.08f + Mathf.Cos(rad) * 0.05f, 0.1f);
                CZ(r, "Chamber" + i, p, 0.028f, 0.15f, dark);
            }
            CZ(r, "CylinderFront", new Vector3(0f, 0.08f, 0.174f), 0.1f, 0.012f, dark);
            CZ(r, "CylinderRear", new Vector3(0f, 0.08f, 0.026f), 0.1f, 0.012f, dark);
            for (int i = 0; i < 6; i++)
            {
                float ang = (i * 60f + 30f) * Mathf.Deg2Rad;
                Vector3 p = new Vector3(Mathf.Sin(ang) * 0.058f, 0.08f + Mathf.Cos(ang) * 0.058f, 0.1f);
                B(r, "Flute" + i, p, new Vector3(0.018f, 0.012f, 0.095f), new Vector3(0f, 0f, -i * 60f - 30f), accent);
            }
            // Рама, спуск, целик.
            B(r, "Frame", new Vector3(0f, 0.02f, 0.06f), new Vector3(0.052f, 0.04f, 0.22f), Vector3.zero, metal);
            B(r, "TopStrap", new Vector3(0f, 0.135f, 0.02f), new Vector3(0.048f, 0.022f, 0.15f), Vector3.zero, dark);
            B(r, "RearSightL", new Vector3(-0.018f, 0.158f, -0.052f), new Vector3(0.016f, 0.024f, 0.024f), Vector3.zero, dark);
            B(r, "RearSightR", new Vector3(0.018f, 0.158f, -0.052f), new Vector3(0.016f, 0.024f, 0.024f), Vector3.zero, dark);
            B(r, "RearSightBridge", new Vector3(0f, 0.14f, -0.052f), new Vector3(0.04f, 0.008f, 0.024f), Vector3.zero, dark);
            B(r, "TriggerGuardFront", new Vector3(0f, -0.028f, 0.085f), new Vector3(0.016f, 0.065f, 0.014f), Vector3.zero, dark);
            B(r, "TriggerGuardBottom", new Vector3(0f, -0.06f, 0.038f), new Vector3(0.016f, 0.014f, 0.11f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.022f, 0.04f), new Vector3(0.012f, 0.045f, 0.014f), new Vector3(-16f, 0f, 6f), brass);
            B(r, "Hammer", new Vector3(0f, 0.135f, -0.085f), new Vector3(0.022f, 0.05f, 0.03f), new Vector3(-22f, 0f, 0f), dark);
            B(r, "HammerSpur", new Vector3(0f, 0.16f, -0.1f), new Vector3(0.04f, 0.014f, 0.032f), new Vector3(-16f, 0f, 0f), dark);
            B(r, "CylinderRelease", new Vector3(-0.034f, 0.085f, 0.0f), new Vector3(0.02f, 0.032f, 0.055f), Vector3.zero, dark);
            // Деревянная рукоять с латунной эмблемой.
            B(r, "Grip", new Vector3(0f, -0.075f, -0.055f), new Vector3(0.058f, 0.19f, 0.1f), new Vector3(22f, 0f, 0f), wood);
            B(r, "GripInlayL", new Vector3(-0.031f, -0.075f, -0.055f), new Vector3(0.008f, 0.13f, 0.062f), new Vector3(22f, 0f, 0f), wood);
            B(r, "GripCap", new Vector3(0f, -0.165f, -0.098f), new Vector3(0.062f, 0.03f, 0.102f), new Vector3(22f, 0f, 0f), brass);
            S(r, "MedallionL", new Vector3(-0.035f, -0.07f, -0.055f), 0.028f, brass);
            S(r, "MedallionR", new Vector3(0.035f, -0.07f, -0.055f), 0.028f, brass);
            CZ(r, "LanyardRing", new Vector3(0f, -0.195f, -0.115f), 0.035f, 0.014f, brass);
        }

        private static void BuildSawedOff(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass, Material cavity)
        {
            // Короткие двухствольные стволы с планкой.
            CZ(r, "BarrelL", new Vector3(-0.024f, 0.082f, 0.27f), 0.043f, 0.46f, metal);
            CZ(r, "BarrelR", new Vector3(0.024f, 0.082f, 0.27f), 0.043f, 0.46f, metal);
            CZ(r, "MuzzleL", new Vector3(-0.024f, 0.082f, 0.498f), 0.036f, 0.018f, cavity);
            CZ(r, "MuzzleR", new Vector3(0.024f, 0.082f, 0.498f), 0.036f, 0.018f, cavity);
            B(r, "TopRib", new Vector3(0f, 0.111f, 0.27f), new Vector3(0.018f, 0.022f, 0.45f), Vector3.zero, dark);
            B(r, "MidRib", new Vector3(0f, 0.066f, 0.27f), new Vector3(0.016f, 0.016f, 0.44f), Vector3.zero, dark);
            B(r, "Forend", new Vector3(0f, 0.042f, 0.22f), new Vector3(0.086f, 0.058f, 0.24f), Vector3.zero, wood);
            for (int i = 0; i < 5; i++)
                B(r, "ForendGroove" + i, new Vector3(0f, 0.072f, 0.13f + i * 0.045f), new Vector3(0.088f, 0.01f, 0.018f), Vector3.zero, dark);
            B(r, "ForendBand", new Vector3(0f, 0.05f, 0.345f), new Vector3(0.092f, 0.064f, 0.028f), Vector3.zero, metal);
            S(r, "SlingSwivel", new Vector3(0f, 0.01f, 0.34f), 0.035f, brass);
            // Колодка с двумя курками и фальшивыми замками.
            B(r, "Receiver", new Vector3(0f, 0.07f, 0.015f), new Vector3(0.086f, 0.095f, 0.14f), Vector3.zero, metal);
            B(r, "ReceiverSidePlateL", new Vector3(-0.045f, 0.075f, 0.0f), new Vector3(0.008f, 0.058f, 0.085f), Vector3.zero, accent);
            B(r, "ReceiverSidePlateR", new Vector3(0.045f, 0.075f, 0.0f), new Vector3(0.008f, 0.058f, 0.085f), Vector3.zero, accent);
            B(r, "TopLever", new Vector3(0.015f, 0.122f, -0.015f), new Vector3(0.022f, 0.014f, 0.085f), Vector3.zero, brass);
            B(r, "RearSightBase", new Vector3(0f, 0.14f, -0.045f), new Vector3(0.03f, 0.012f, 0.02f), Vector3.zero, dark);
            B(r, "RearSightL", new Vector3(-0.015f, 0.131f, -0.045f), new Vector3(0.008f, 0.022f, 0.02f), Vector3.zero, dark);
            B(r, "RearSightR", new Vector3(0.015f, 0.131f, -0.045f), new Vector3(0.008f, 0.022f, 0.02f), Vector3.zero, dark);
            B(r, "FrontBead", new Vector3(0f, 0.128f, 0.47f), new Vector3(0.014f, 0.018f, 0.018f), Vector3.zero, brass);
            B(r, "TriggerGuardFront", new Vector3(0f, -0.025f, 0.075f), new Vector3(0.016f, 0.068f, 0.016f), Vector3.zero, dark);
            B(r, "TriggerGuardBottom", new Vector3(0f, -0.06f, 0.025f), new Vector3(0.018f, 0.014f, 0.12f), Vector3.zero, dark);
            B(r, "TriggerFront", new Vector3(-0.014f, -0.02f, 0.035f), new Vector3(0.012f, 0.046f, 0.014f), new Vector3(-14f, 0f, 0f), brass);
            B(r, "TriggerRear", new Vector3(0.014f, -0.02f, 0.018f), new Vector3(0.012f, 0.046f, 0.014f), new Vector3(-14f, 0f, 0f), brass);
            B(r, "HammerL", new Vector3(-0.026f, 0.128f, -0.065f), new Vector3(0.02f, 0.052f, 0.028f), new Vector3(-28f, 0f, 0f), dark);
            B(r, "HammerR", new Vector3(0.026f, 0.128f, -0.065f), new Vector3(0.02f, 0.052f, 0.028f), new Vector3(-28f, 0f, 0f), dark);
            // Пистолетная рукоять из ореха с затыльником.
            B(r, "Grip", new Vector3(0f, -0.065f, -0.085f), new Vector3(0.066f, 0.2f, 0.1f), new Vector3(28f, 0f, 0f), wood);
            B(r, "GripCheekL", new Vector3(-0.036f, -0.065f, -0.085f), new Vector3(0.008f, 0.13f, 0.06f), new Vector3(28f, 0f, 0f), accent);
            B(r, "GripCap", new Vector3(0f, -0.16f, -0.14f), new Vector3(0.07f, 0.024f, 0.104f), new Vector3(28f, 0f, 0f), dark);
            B(r, "GripScrewL", new Vector3(-0.038f, -0.06f, -0.08f), new Vector3(0.012f, 0.018f, 0.018f), Vector3.zero, brass);
            S(r, "Lanyard", new Vector3(0f, -0.195f, -0.165f), 0.03f, brass);
        }

        private static void BuildMac10(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass, Material cavity)
        {
            // Коробчатый корпус.
            B(r, "Receiver", new Vector3(0f, 0.07f, 0.03f), new Vector3(0.085f, 0.12f, 0.36f), Vector3.zero, metal);
            B(r, "ReceiverLower", new Vector3(0f, 0.0f, 0.02f), new Vector3(0.075f, 0.036f, 0.3f), Vector3.zero, poly);
            B(r, "ReceiverTop", new Vector3(0f, 0.133f, 0.04f), new Vector3(0.065f, 0.016f, 0.3f), Vector3.zero, dark);
            B(r, "SideRibL", new Vector3(-0.044f, 0.075f, 0.06f), new Vector3(0.007f, 0.034f, 0.16f), Vector3.zero, dark);
            B(r, "SideRibR", new Vector3(0.044f, 0.075f, 0.06f), new Vector3(0.007f, 0.034f, 0.16f), Vector3.zero, dark);
            B(r, "EjectPort", new Vector3(0.045f, 0.09f, 0.11f), new Vector3(0.008f, 0.022f, 0.075f), Vector3.zero, dark);
            B(r, "BoltGroove", new Vector3(0f, 0.142f, 0.0f), new Vector3(0.012f, 0.008f, 0.19f), Vector3.zero, dark);
            B(r, "CockingKnob", new Vector3(0f, 0.152f, -0.05f), new Vector3(0.05f, 0.03f, 0.035f), Vector3.zero, accent);
            // Короткий ствол и резьбовой кожух.
            CZ(r, "Barrel", new Vector3(0f, 0.078f, 0.275f), 0.032f, 0.13f, dark);
            CZ(r, "BarrelCollar", new Vector3(0f, 0.078f, 0.225f), 0.058f, 0.03f, dark);
            CZ(r, "Muzzle", new Vector3(0f, 0.078f, 0.345f), 0.03f, 0.018f, cavity);
            B(r, "FrontSight", new Vector3(0f, 0.155f, 0.21f), new Vector3(0.014f, 0.034f, 0.022f), Vector3.zero, dark);
            B(r, "RearSightL", new Vector3(-0.017f, 0.155f, -0.13f), new Vector3(0.014f, 0.032f, 0.022f), Vector3.zero, dark);
            B(r, "RearSightR", new Vector3(0.017f, 0.155f, -0.13f), new Vector3(0.014f, 0.032f, 0.022f), Vector3.zero, dark);
            B(r, "TopStrap", new Vector3(0f, 0.152f, 0.02f), new Vector3(0.03f, 0.01f, 0.12f), Vector3.zero, accent);
            // Магазин в рукояти и спуск.
            B(r, "GripMag", new Vector3(0f, -0.155f, 0.0f), new Vector3(0.062f, 0.31f, 0.09f), new Vector3(2f, 0f, 0f), poly);
            B(r, "GripMagSeam", new Vector3(0f, -0.13f, 0.0f), new Vector3(0.066f, 0.012f, 0.094f), new Vector3(2f, 0f, 0f), dark);
            B(r, "GripMagRib", new Vector3(0f, -0.175f, -0.048f), new Vector3(0.042f, 0.11f, 0.008f), new Vector3(2f, 0f, 0f), accent);
            B(r, "MagBase", new Vector3(0f, -0.315f, 0.006f), new Vector3(0.07f, 0.022f, 0.098f), new Vector3(2f, 0f, 0f), dark);
            B(r, "GuardFront", new Vector3(0f, -0.09f, 0.095f), new Vector3(0.015f, 0.055f, 0.012f), Vector3.zero, dark);
            B(r, "GuardBottom", new Vector3(0f, -0.12f, 0.062f), new Vector3(0.015f, 0.012f, 0.075f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.085f, 0.062f), new Vector3(0.011f, 0.042f, 0.011f), new Vector3(-16f, 0f, 0f), dark);
            // Складной проволочный приклад в сложенном виде + ремень.
            CZ(r, "StockRodTop", new Vector3(-0.04f, 0.12f, -0.245f), 0.014f, 0.24f, dark);
            CZ(r, "StockRodBottom", new Vector3(-0.04f, 0.02f, -0.245f), 0.014f, 0.24f, dark);
            B(r, "StockPlate", new Vector3(-0.04f, 0.07f, -0.36f), new Vector3(0.02f, 0.115f, 0.06f), Vector3.zero, dark);
            B(r, "SlingLoop", new Vector3(0.048f, 0.045f, -0.14f), new Vector3(0.012f, 0.05f, 0.03f), Vector3.zero, brass);
        }

        private static void BuildGlock18(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass, Material cavity)
        {
            // Полимерная рама и характерный прямоугольный затвор.
            B(r, "Slide", new Vector3(0f, 0.072f, 0.09f), new Vector3(0.06f, 0.072f, 0.3f), Vector3.zero, metal);
            B(r, "SlideTop", new Vector3(0f, 0.112f, 0.09f), new Vector3(0.034f, 0.01f, 0.28f), Vector3.zero, dark);
            B(r, "FrontCockingSerrationL", new Vector3(-0.031f, 0.072f, 0.19f), new Vector3(0.005f, 0.048f, 0.035f), Vector3.zero, dark);
            B(r, "RearCockingSerrationL", new Vector3(-0.031f, 0.072f, -0.02f), new Vector3(0.005f, 0.05f, 0.07f), Vector3.zero, dark);
            for (int i = 0; i < 5; i++)
                B(r, "RearSerration" + i, new Vector3(0f, 0.072f, -0.052f + i * 0.014f), new Vector3(0.063f, 0.06f, 0.006f), Vector3.zero, dark);
            CZ(r, "Barrel", new Vector3(0f, 0.07f, 0.252f), 0.03f, 0.028f, dark);
            CZ(r, "Bore", new Vector3(0f, 0.07f, 0.268f), 0.019f, 0.006f, cavity);
            B(r, "Frame", new Vector3(0f, 0.026f, 0.055f), new Vector3(0.056f, 0.034f, 0.24f), Vector3.zero, poly);
            B(r, "FrameRail", new Vector3(0f, 0.003f, 0.14f), new Vector3(0.03f, 0.016f, 0.09f), Vector3.zero, dark);
            B(r, "FrameBlock", new Vector3(0f, 0.036f, 0.14f), new Vector3(0.06f, 0.02f, 0.08f), Vector3.zero, poly);
            B(r, "SlideLock", new Vector3(-0.031f, 0.052f, 0.05f), new Vector3(0.012f, 0.02f, 0.04f), Vector3.zero, dark);
            B(r, "TriggerGuardFront", new Vector3(0f, -0.028f, 0.085f), new Vector3(0.016f, 0.064f, 0.014f), Vector3.zero, poly);
            B(r, "TriggerGuardBottom", new Vector3(0f, -0.058f, 0.045f), new Vector3(0.016f, 0.014f, 0.096f), Vector3.zero, poly);
            B(r, "TriggerSafety", new Vector3(0f, -0.02f, 0.046f), new Vector3(0.012f, 0.044f, 0.014f), new Vector3(-18f, 0f, 0f), accent);
            B(r, "Grip", new Vector3(0f, -0.088f, -0.032f), new Vector3(0.056f, 0.19f, 0.085f), new Vector3(18f, 0f, 0f), poly);
            B(r, "GripTextureL", new Vector3(-0.031f, -0.088f, -0.032f), new Vector3(0.008f, 0.125f, 0.052f), new Vector3(18f, 0f, 0f), dark);
            B(r, "GripTextureR", new Vector3(0.031f, -0.088f, -0.032f), new Vector3(0.008f, 0.125f, 0.052f), new Vector3(18f, 0f, 0f), dark);
            B(r, "GripUndercut", new Vector3(0f, -0.012f, 0.02f), new Vector3(0.058f, 0.022f, 0.08f), Vector3.zero, poly);
            B(r, "MagBase", new Vector3(0f, -0.19f, -0.064f), new Vector3(0.064f, 0.02f, 0.1f), new Vector3(18f, 0f, 0f), dark);
            B(r, "MagBaseAccent", new Vector3(0f, -0.204f, -0.07f), new Vector3(0.066f, 0.012f, 0.102f), new Vector3(18f, 0f, 0f), accent);
            B(r, "MagRelease", new Vector3(0.033f, 0.0f, 0.02f), new Vector3(0.012f, 0.022f, 0.022f), Vector3.zero, dark);
            B(r, "BackPlate", new Vector3(0f, 0.086f, -0.062f), new Vector3(0.036f, 0.05f, 0.02f), Vector3.zero, dark);
            B(r, "SelectorSwitch", new Vector3(-0.033f, 0.082f, -0.018f), new Vector3(0.014f, 0.022f, 0.034f), new Vector3(0f, 0f, 20f), accent);
            B(r, "RearSightBase", new Vector3(0f, 0.122f, -0.032f), new Vector3(0.036f, 0.012f, 0.022f), Vector3.zero, dark);
            B(r, "RearSightL", new Vector3(-0.015f, 0.131f, -0.032f), new Vector3(0.014f, 0.026f, 0.022f), Vector3.zero, dark);
            B(r, "RearSightR", new Vector3(0.015f, 0.131f, -0.032f), new Vector3(0.014f, 0.026f, 0.022f), Vector3.zero, dark);
            B(r, "FrontSight", new Vector3(0f, 0.124f, 0.218f), new Vector3(0.014f, 0.026f, 0.02f), Vector3.zero, dark);
            S(r, "FrontDot", new Vector3(0f, 0.133f, 0.22f), 0.01f, accent);
        }

        private static void BuildKatana(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass, Material edge)
        {
            // Слегка изогнутый клинок: три сегмента с плавным подъёмом к острию.
            B(r, "BladeBase", new Vector3(0f, 0.13f, 0.22f), new Vector3(0.018f, 0.072f, 0.44f), new Vector3(-1.5f, 0f, 0f), metal);
            B(r, "BladeMid", new Vector3(0f, 0.136f, 0.62f), new Vector3(0.016f, 0.068f, 0.42f), new Vector3(-3.5f, 0f, 0f), metal);
            B(r, "BladeTip", new Vector3(0f, 0.148f, 0.855f), new Vector3(0.014f, 0.055f, 0.13f), new Vector3(-7f, 0f, 0f), metal);
            B(r, "TipPoint", new Vector3(0f, 0.157f, 0.925f), new Vector3(0.012f, 0.03f, 0.06f), new Vector3(-18f, 0f, 0f), edge);
            // Закалённая кромка (хамон) и дол.
            B(r, "EdgeBase", new Vector3(0f, 0.1f, 0.22f), new Vector3(0.012f, 0.014f, 0.45f), new Vector3(-1.5f, 0f, 0f), edge);
            B(r, "EdgeMid", new Vector3(0f, 0.104f, 0.62f), new Vector3(0.011f, 0.012f, 0.42f), new Vector3(-3.5f, 0f, 0f), edge);
            B(r, "EdgeTip", new Vector3(0f, 0.115f, 0.85f), new Vector3(0.01f, 0.01f, 0.13f), new Vector3(-8f, 0f, 0f), edge);
            B(r, "FullerBase", new Vector3(0f, 0.14f, 0.22f), new Vector3(0.02f, 0.012f, 0.38f), new Vector3(-1.5f, 0f, 0f), dark);
            B(r, "FullerMid", new Vector3(0f, 0.147f, 0.6f), new Vector3(0.019f, 0.011f, 0.34f), new Vector3(-3.5f, 0f, 0f), dark);
            B(r, "Spine", new Vector3(0f, 0.163f, 0.3f), new Vector3(0.02f, 0.012f, 0.56f), new Vector3(-2.4f, 0f, 0f), dark);
            // Хабаки, цуба и декоративные шайбы.
            B(r, "Habaki", new Vector3(0f, 0.128f, 0.035f), new Vector3(0.026f, 0.082f, 0.05f), Vector3.zero, brass);
            CZ(r, "Tsuba", new Vector3(0f, 0.128f, 0.005f), 0.19f, 0.018f, dark);
            CZ(r, "TsubaRim", new Vector3(0f, 0.128f, 0.005f), 0.2f, 0.008f, brass);
            CZ(r, "TsubaInlay", new Vector3(0f, 0.128f, 0.005f), 0.13f, 0.021f, accent);
            B(r, "SeppaFront", new Vector3(0f, 0.128f, -0.008f), new Vector3(0.045f, 0.07f, 0.012f), Vector3.zero, brass);
            B(r, "SeppaRear", new Vector3(0f, 0.128f, -0.02f), new Vector3(0.045f, 0.07f, 0.012f), Vector3.zero, brass);
            // Рукоять цука с ромбовидной обмоткой.
            B(r, "Handle", new Vector3(0f, 0.128f, -0.155f), new Vector3(0.04f, 0.062f, 0.27f), Vector3.zero, wood);
            for (int i = 0; i < 7; i++)
            {
                B(r, "Wrap" + i, new Vector3(0f, 0.128f, -0.035f - i * 0.037f), new Vector3(0.046f, 0.068f, 0.026f), Vector3.zero, poly);
                B(r, "WrapDiamond" + i, new Vector3(0f, 0.16f, -0.035f - i * 0.037f), new Vector3(0.03f, 0.008f, 0.018f), new Vector3(0f, 0f, 45f), accent);
                B(r, "WrapDiamondLow" + i, new Vector3(0f, 0.096f, -0.035f - i * 0.037f), new Vector3(0.03f, 0.008f, 0.018f), new Vector3(0f, 0f, 45f), accent);
            }
            CZ(r, "Kashira", new Vector3(0f, 0.128f, -0.295f), 0.05f, 0.03f, brass);
            CX(r, "MenukiL", new Vector3(-0.026f, 0.132f, -0.17f), 0.026f, 0.012f, brass);
            CX(r, "MenukiR", new Vector3(0.026f, 0.132f, -0.17f), 0.026f, 0.012f, brass);
        }

        private static void BuildMp5(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass, Material cavity)
        {
            // Корпус и цевьё.
            B(r, "Receiver", new Vector3(0f, 0.06f, 0.05f), new Vector3(0.072f, 0.12f, 0.38f), Vector3.zero, metal);
            B(r, "ReceiverLow", new Vector3(0f, -0.005f, 0.04f), new Vector3(0.064f, 0.045f, 0.3f), Vector3.zero, poly);
            B(r, "TopRail", new Vector3(0f, 0.128f, 0.08f), new Vector3(0.032f, 0.018f, 0.28f), Vector3.zero, dark);
            for (int i = 0; i < 5; i++)
                B(r, "RailSlot" + i, new Vector3(0f, 0.138f, -0.03f + i * 0.052f), new Vector3(0.038f, 0.008f, 0.024f), Vector3.zero, poly);
            // Перфорированный кожух ствола и ствол.
            B(r, "Handguard", new Vector3(0f, 0.06f, 0.31f), new Vector3(0.062f, 0.085f, 0.18f), Vector3.zero, poly);
            for (int i = 0; i < 4; i++)
                B(r, "CoolingHole" + i, new Vector3(0.032f, 0.072f, 0.25f + i * 0.042f), new Vector3(0.008f, 0.028f, 0.022f), Vector3.zero, dark);
            CZ(r, "Barrel", new Vector3(0f, 0.068f, 0.47f), 0.032f, 0.18f, metal);
            CZ(r, "Muzzle", new Vector3(0f, 0.068f, 0.552f), 0.05f, 0.05f, dark);
            CZ(r, "MuzzlePort", new Vector3(0f, 0.068f, 0.578f), 0.028f, 0.015f, cavity);
            B(r, "CockingTube", new Vector3(0f, 0.088f, 0.3f), new Vector3(0.034f, 0.028f, 0.19f), Vector3.zero, dark);
            CX(r, "CockingHandle", new Vector3(-0.052f, 0.088f, 0.27f), 0.02f, 0.05f, accent);
            B(r, "EjectPort", new Vector3(0.038f, 0.075f, 0.09f), new Vector3(0.008f, 0.03f, 0.095f), Vector3.zero, dark);
            // Изогнутый магазин.
            B(r, "MagUpper", new Vector3(0f, -0.105f, 0.075f), new Vector3(0.05f, 0.17f, 0.08f), new Vector3(8f, 0f, 0f), dark);
            B(r, "MagMid", new Vector3(0f, -0.215f, 0.1f), new Vector3(0.048f, 0.12f, 0.078f), new Vector3(22f, 0f, 0f), dark);
            B(r, "MagLow", new Vector3(0f, -0.29f, 0.15f), new Vector3(0.047f, 0.085f, 0.076f), new Vector3(36f, 0f, 0f), dark);
            B(r, "MagBase", new Vector3(0f, -0.325f, 0.185f), new Vector3(0.056f, 0.018f, 0.09f), new Vector3(36f, 0f, 0f), accent);
            B(r, "MagRelease", new Vector3(0f, -0.03f, 0.12f), new Vector3(0.02f, 0.04f, 0.035f), Vector3.zero, dark);
            // Пистолетная рукоять со спуском.
            B(r, "Grip", new Vector3(0f, -0.115f, -0.065f), new Vector3(0.056f, 0.19f, 0.08f), new Vector3(17f, 0f, 0f), poly);
            for (int i = 0; i < 4; i++)
                B(r, "GripRib" + i, new Vector3(0f, -0.08f - i * 0.035f, -0.04f - i * 0.012f), new Vector3(0.06f, 0.012f, 0.085f), new Vector3(17f, 0f, 0f), dark);
            B(r, "GripCap", new Vector3(0f, -0.215f, -0.105f), new Vector3(0.062f, 0.018f, 0.086f), new Vector3(17f, 0f, 0f), dark);
            B(r, "GuardFront", new Vector3(0f, -0.06f, 0.045f), new Vector3(0.016f, 0.062f, 0.014f), Vector3.zero, dark);
            B(r, "GuardBottom", new Vector3(0f, -0.088f, 0.0f), new Vector3(0.016f, 0.014f, 0.095f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.052f, 0.0f), new Vector3(0.012f, 0.04f, 0.012f), new Vector3(-16f, 0f, 0f), brass);
            B(r, "FireSelector", new Vector3(-0.034f, 0.01f, -0.03f), new Vector3(0.016f, 0.016f, 0.03f), Vector3.zero, accent);
            // Телескопический приклад.
            CZ(r, "StockTubeL", new Vector3(-0.036f, 0.07f, -0.275f), 0.018f, 0.24f, dark);
            CZ(r, "StockTubeR", new Vector3(0.036f, 0.07f, -0.275f), 0.018f, 0.24f, dark);
            B(r, "StockButt", new Vector3(0f, 0.035f, -0.395f), new Vector3(0.11f, 0.15f, 0.03f), Vector3.zero, poly);
            B(r, "StockButtPad", new Vector3(0f, 0.035f, -0.414f), new Vector3(0.105f, 0.145f, 0.014f), Vector3.zero, dark);
            // Диоптрический прицел: кольцо с открытым центром и мушка в намушнике.
            B(r, "RearSightBase", new Vector3(0f, 0.135f, -0.06f), new Vector3(0.044f, 0.016f, 0.03f), Vector3.zero, dark);
            B(r, "RearRingTop", new Vector3(0f, 0.176f, -0.06f), new Vector3(0.04f, 0.007f, 0.022f), Vector3.zero, dark);
            B(r, "RearRingBottom", new Vector3(0f, 0.142f, -0.06f), new Vector3(0.04f, 0.007f, 0.022f), Vector3.zero, dark);
            B(r, "RearRingL", new Vector3(-0.0165f, 0.159f, -0.06f), new Vector3(0.007f, 0.03f, 0.022f), Vector3.zero, dark);
            B(r, "RearRingR", new Vector3(0.0165f, 0.159f, -0.06f), new Vector3(0.007f, 0.03f, 0.022f), Vector3.zero, dark);
            B(r, "FrontHoodL", new Vector3(-0.018f, 0.166f, 0.38f), new Vector3(0.01f, 0.048f, 0.03f), Vector3.zero, dark);
            B(r, "FrontHoodR", new Vector3(0.018f, 0.166f, 0.38f), new Vector3(0.01f, 0.048f, 0.03f), Vector3.zero, dark);
            B(r, "FrontHoodTop", new Vector3(0f, 0.193f, 0.38f), new Vector3(0.044f, 0.008f, 0.03f), Vector3.zero, dark);
            B(r, "FrontSightBase", new Vector3(0f, 0.14f, 0.38f), new Vector3(0.03f, 0.016f, 0.03f), Vector3.zero, dark);
            B(r, "FrontPost", new Vector3(0f, 0.169f, 0.38f), new Vector3(0.006f, 0.03f, 0.016f), Vector3.zero, accent);
            S(r, "SlingLoopFront", new Vector3(0f, 0.0f, 0.37f), 0.032f, brass);
        }

        private static void BuildM1Carbine(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass, Material cavity)
        {
            // Ореховое ложе с цевьём и прикладом.
            B(r, "Stock", new Vector3(0f, 0.0f, -0.28f), new Vector3(0.06f, 0.115f, 0.38f), new Vector3(-5f, 0f, 0f), wood);
            B(r, "StockButt", new Vector3(0f, -0.025f, -0.46f), new Vector3(0.064f, 0.145f, 0.035f), new Vector3(-5f, 0f, 0f), wood);
            B(r, "StockButtPlate", new Vector3(0f, -0.025f, -0.483f), new Vector3(0.066f, 0.148f, 0.016f), new Vector3(-5f, 0f, 0f), dark);
            B(r, "StockCheek", new Vector3(0f, 0.045f, -0.26f), new Vector3(0.056f, 0.036f, 0.24f), new Vector3(-5f, 0f, 0f), wood);
            B(r, "StockGrip", new Vector3(0f, -0.03f, -0.08f), new Vector3(0.062f, 0.08f, 0.12f), new Vector3(8f, 0f, 0f), wood);
            B(r, "Forend", new Vector3(0f, 0.035f, 0.32f), new Vector3(0.064f, 0.075f, 0.34f), Vector3.zero, wood);
            B(r, "ForendNose", new Vector3(0f, 0.045f, 0.5f), new Vector3(0.058f, 0.06f, 0.05f), new Vector3(-10f, 0f, 0f), wood);
            // Ресивер, затвор и ствол.
            B(r, "Receiver", new Vector3(0f, 0.07f, 0.06f), new Vector3(0.068f, 0.075f, 0.31f), Vector3.zero, metal);
            B(r, "ReceiverTop", new Vector3(0f, 0.111f, 0.06f), new Vector3(0.05f, 0.014f, 0.29f), Vector3.zero, dark);
            B(r, "Bolt", new Vector3(0.034f, 0.08f, 0.06f), new Vector3(0.012f, 0.035f, 0.13f), Vector3.zero, metal);
            CX(r, "BoltHandle", new Vector3(0.048f, 0.085f, 0.1f), 0.018f, 0.04f, dark);
            B(r, "EjectPort", new Vector3(0.036f, 0.082f, 0.09f), new Vector3(0.008f, 0.024f, 0.08f), Vector3.zero, dark);
            CZ(r, "Barrel", new Vector3(0f, 0.082f, 0.45f), 0.03f, 0.28f, metal);
            CZ(r, "Muzzle", new Vector3(0f, 0.082f, 0.598f), 0.038f, 0.025f, dark);
            CZ(r, "MuzzleCrown", new Vector3(0f, 0.082f, 0.614f), 0.022f, 0.008f, cavity);
            B(r, "GasCylinder", new Vector3(0f, 0.112f, 0.36f), new Vector3(0.034f, 0.03f, 0.19f), Vector3.zero, dark);
            B(r, "GasBlock", new Vector3(0f, 0.1f, 0.47f), new Vector3(0.04f, 0.055f, 0.04f), Vector3.zero, metal);
            B(r, "BarrelBand", new Vector3(0f, 0.055f, 0.48f), new Vector3(0.072f, 0.085f, 0.025f), Vector3.zero, dark);
            // Магазин на 15 патронов и спуск.
            B(r, "Mag", new Vector3(0f, -0.055f, 0.11f), new Vector3(0.045f, 0.14f, 0.068f), new Vector3(4f, 0f, 0f), dark);
            B(r, "MagBase", new Vector3(0f, -0.13f, 0.115f), new Vector3(0.052f, 0.018f, 0.076f), new Vector3(4f, 0f, 0f), metal);
            B(r, "MagRelease", new Vector3(0.02f, 0.01f, 0.075f), new Vector3(0.012f, 0.022f, 0.03f), Vector3.zero, brass);
            B(r, "GuardFront", new Vector3(0f, -0.012f, 0.05f), new Vector3(0.016f, 0.058f, 0.014f), Vector3.zero, dark);
            B(r, "GuardBottom", new Vector3(0f, -0.04f, 0.0f), new Vector3(0.016f, 0.014f, 0.11f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.008f, 0.0f), new Vector3(0.012f, 0.038f, 0.012f), new Vector3(-16f, 0f, 0f), brass);
            // Прицел: целик с апертурой и мушка в намушнике.
            B(r, "RearSightBase", new Vector3(0f, 0.128f, 0.0f), new Vector3(0.04f, 0.02f, 0.045f), Vector3.zero, dark);
            B(r, "RearSightEarL", new Vector3(-0.019f, 0.158f, 0.0f), new Vector3(0.01f, 0.034f, 0.035f), Vector3.zero, dark);
            B(r, "RearSightEarR", new Vector3(0.019f, 0.158f, 0.0f), new Vector3(0.01f, 0.034f, 0.035f), Vector3.zero, dark);
            B(r, "FrontSightBase", new Vector3(0f, 0.14f, 0.455f), new Vector3(0.034f, 0.03f, 0.04f), Vector3.zero, dark);
            B(r, "FrontSightEarL", new Vector3(-0.018f, 0.165f, 0.455f), new Vector3(0.009f, 0.035f, 0.03f), Vector3.zero, dark);
            B(r, "FrontSightEarR", new Vector3(0.018f, 0.165f, 0.455f), new Vector3(0.009f, 0.035f, 0.03f), Vector3.zero, dark);
            B(r, "FrontPost", new Vector3(0f, 0.165f, 0.455f), new Vector3(0.007f, 0.032f, 0.01f), Vector3.zero, accent);
            B(r, "SlingFront", new Vector3(0f, 0.02f, 0.42f), new Vector3(0.012f, 0.045f, 0.05f), Vector3.zero, brass);
            B(r, "SlingRear", new Vector3(0f, -0.04f, -0.3f), new Vector3(0.012f, 0.05f, 0.035f), Vector3.zero, brass);
            B(r, "StockCartouche", new Vector3(0f, 0.066f, -0.36f), new Vector3(0.034f, 0.01f, 0.075f), Vector3.zero, accent);
        }

        private static void BuildSks(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass, Material cavity, Material edge)
        {
            // Длинное ложе с вырезом под приклад и цевьё.
            B(r, "Stock", new Vector3(0f, -0.005f, -0.3f), new Vector3(0.06f, 0.12f, 0.44f), new Vector3(-6f, 0f, 0f), wood);
            B(r, "StockButt", new Vector3(0f, -0.045f, -0.51f), new Vector3(0.064f, 0.155f, 0.036f), new Vector3(-6f, 0f, 0f), wood);
            B(r, "ButtPlate", new Vector3(0f, -0.045f, -0.534f), new Vector3(0.066f, 0.158f, 0.016f), new Vector3(-6f, 0f, 0f), dark);
            B(r, "StockCheek", new Vector3(0f, 0.045f, -0.3f), new Vector3(0.056f, 0.04f, 0.3f), new Vector3(-6f, 0f, 0f), wood);
            B(r, "GripNeck", new Vector3(0f, -0.045f, -0.07f), new Vector3(0.058f, 0.085f, 0.14f), new Vector3(14f, 0f, 0f), wood);
            B(r, "Forend", new Vector3(0f, 0.035f, 0.36f), new Vector3(0.066f, 0.075f, 0.36f), Vector3.zero, wood);
            B(r, "ForendTip", new Vector3(0f, 0.045f, 0.56f), new Vector3(0.058f, 0.055f, 0.08f), new Vector3(-8f, 0f, 0f), wood);
            // Ресивер, крышка, ствол и газоотвод.
            B(r, "Receiver", new Vector3(0f, 0.068f, 0.05f), new Vector3(0.068f, 0.075f, 0.36f), Vector3.zero, metal);
            B(r, "DustCover", new Vector3(0f, 0.112f, 0.045f), new Vector3(0.055f, 0.02f, 0.34f), Vector3.zero, dark);
            B(r, "DustCoverRib", new Vector3(0f, 0.126f, 0.045f), new Vector3(0.018f, 0.012f, 0.32f), Vector3.zero, metal);
            B(r, "EjectPort", new Vector3(0.037f, 0.088f, 0.11f), new Vector3(0.008f, 0.034f, 0.11f), Vector3.zero, dark);
            CX(r, "ChargingHandle", new Vector3(0.052f, 0.088f, 0.1f), 0.02f, 0.045f, dark);
            CZ(r, "Barrel", new Vector3(0f, 0.078f, 0.51f), 0.03f, 0.38f, metal);
            CZ(r, "Muzzle", new Vector3(0f, 0.078f, 0.705f), 0.036f, 0.03f, dark);
            CZ(r, "MuzzleCrown", new Vector3(0f, 0.078f, 0.724f), 0.022f, 0.008f, cavity);
            B(r, "GasTube", new Vector3(0f, 0.118f, 0.4f), new Vector3(0.036f, 0.034f, 0.28f), Vector3.zero, dark);
            B(r, "GasBlock", new Vector3(0f, 0.1f, 0.63f), new Vector3(0.044f, 0.07f, 0.045f), Vector3.zero, metal);
            B(r, "UpperHandguard", new Vector3(0f, 0.118f, 0.3f), new Vector3(0.05f, 0.036f, 0.14f), Vector3.zero, wood);
            B(r, "BarrelBandRear", new Vector3(0f, 0.055f, 0.24f), new Vector3(0.074f, 0.09f, 0.024f), Vector3.zero, dark);
            B(r, "BarrelBandFront", new Vector3(0f, 0.06f, 0.54f), new Vector3(0.07f, 0.088f, 0.026f), Vector3.zero, dark);
            // Несъёмный штык.
            B(r, "BayonetHinge", new Vector3(0f, 0.04f, 0.6f), new Vector3(0.05f, 0.05f, 0.04f), Vector3.zero, metal);
            B(r, "Bayonet", new Vector3(0f, 0.04f, 0.74f), new Vector3(0.014f, 0.032f, 0.24f), Vector3.zero, metal);
            B(r, "BayonetEdge", new Vector3(0f, 0.028f, 0.75f), new Vector3(0.012f, 0.016f, 0.24f), Vector3.zero, edge);
            B(r, "BayonetTip", new Vector3(0f, 0.04f, 0.875f), new Vector3(0.012f, 0.024f, 0.055f), new Vector3(12f, 0f, 0f), edge);
            // Несъёмный магазин на 10 патронов и спусковая скоба.
            B(r, "Mag", new Vector3(0f, -0.035f, 0.14f), new Vector3(0.048f, 0.095f, 0.11f), new Vector3(22f, 0f, 0f), dark);
            B(r, "MagFloor", new Vector3(0f, -0.072f, 0.17f), new Vector3(0.054f, 0.014f, 0.1f), new Vector3(22f, 0f, 0f), metal);
            B(r, "TriggerGuardFront", new Vector3(0f, -0.025f, 0.055f), new Vector3(0.016f, 0.06f, 0.014f), Vector3.zero, dark);
            B(r, "TriggerGuardBottom", new Vector3(0f, -0.053f, 0.0f), new Vector3(0.016f, 0.014f, 0.12f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.02f, 0.0f), new Vector3(0.012f, 0.04f, 0.012f), new Vector3(-16f, 0f, 0f), brass);
            // Прицел.
            B(r, "RearSightBase", new Vector3(0f, 0.13f, 0.09f), new Vector3(0.042f, 0.014f, 0.065f), Vector3.zero, dark);
            B(r, "RearSightLeaf", new Vector3(0f, 0.14f, 0.09f), new Vector3(0.042f, 0.01f, 0.05f), Vector3.zero, metal);
            B(r, "RearSightNotchL", new Vector3(-0.014f, 0.168f, 0.055f), new Vector3(0.008f, 0.03f, 0.016f), Vector3.zero, dark);
            B(r, "RearSightNotchR", new Vector3(0.014f, 0.168f, 0.055f), new Vector3(0.008f, 0.03f, 0.016f), Vector3.zero, dark);
            B(r, "FrontSightBase", new Vector3(0f, 0.145f, 0.67f), new Vector3(0.044f, 0.04f, 0.05f), Vector3.zero, dark);
            B(r, "FrontSightEarL", new Vector3(-0.025f, 0.175f, 0.67f), new Vector3(0.01f, 0.045f, 0.036f), Vector3.zero, dark);
            B(r, "FrontSightEarR", new Vector3(0.025f, 0.175f, 0.67f), new Vector3(0.01f, 0.045f, 0.036f), Vector3.zero, dark);
            B(r, "FrontPost", new Vector3(0f, 0.175f, 0.67f), new Vector3(0.008f, 0.042f, 0.012f), Vector3.zero, accent);
            B(r, "SlingFront", new Vector3(0f, 0.0f, 0.34f), new Vector3(0.012f, 0.05f, 0.04f), Vector3.zero, brass);
            B(r, "SlingRear", new Vector3(0f, -0.035f, -0.33f), new Vector3(0.012f, 0.05f, 0.04f), Vector3.zero, accent);
        }

        private static void BuildUmp45(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass, Material cavity)
        {
            // Полимерный корпус с массивным цевьём.
            B(r, "Upper", new Vector3(0f, 0.065f, 0.07f), new Vector3(0.076f, 0.085f, 0.46f), Vector3.zero, poly);
            B(r, "UpperMetal", new Vector3(0f, 0.092f, 0.1f), new Vector3(0.058f, 0.03f, 0.34f), Vector3.zero, metal);
            B(r, "Lower", new Vector3(0f, 0.008f, 0.03f), new Vector3(0.07f, 0.055f, 0.33f), Vector3.zero, dark);
            B(r, "TopRail", new Vector3(0f, 0.118f, 0.1f), new Vector3(0.034f, 0.018f, 0.4f), Vector3.zero, dark);
            for (int i = 0; i < 7; i++)
                B(r, "RailTooth" + i, new Vector3(0f, 0.13f, -0.06f + i * 0.052f), new Vector3(0.04f, 0.008f, 0.026f), Vector3.zero, poly);
            B(r, "Handguard", new Vector3(0f, 0.05f, 0.39f), new Vector3(0.074f, 0.09f, 0.16f), Vector3.zero, poly);
            for (int i = 0; i < 3; i++)
            {
                B(r, "VentL" + i, new Vector3(-0.039f, 0.06f, 0.34f + i * 0.045f), new Vector3(0.007f, 0.03f, 0.025f), Vector3.zero, dark);
                B(r, "VentR" + i, new Vector3(0.039f, 0.06f, 0.34f + i * 0.045f), new Vector3(0.007f, 0.03f, 0.025f), Vector3.zero, dark);
            }
            CZ(r, "Barrel", new Vector3(0f, 0.07f, 0.51f), 0.032f, 0.13f, metal);
            CZ(r, "Muzzle", new Vector3(0f, 0.07f, 0.575f), 0.05f, 0.045f, dark);
            CZ(r, "MuzzleCap", new Vector3(0f, 0.07f, 0.58f), 0.048f, 0.042f, dark);
            B(r, "MuzzleAccent", new Vector3(0f, 0.1f, 0.578f), new Vector3(0.02f, 0.01f, 0.03f), Vector3.zero, accent);
            CZ(r, "MuzzleBore", new Vector3(0f, 0.07f, 0.603f), 0.026f, 0.008f, cavity);
            // Прямой магазин .45 с окнами.
            B(r, "Mag", new Vector3(0f, -0.135f, 0.085f), new Vector3(0.054f, 0.27f, 0.095f), new Vector3(2f, 0f, 0f), dark);
            for (int i = 0; i < 4; i++)
                B(r, "MagWindow" + i, new Vector3(0f, -0.06f - i * 0.045f, 0.135f), new Vector3(0.026f, 0.024f, 0.006f), Vector3.zero, accent);
            B(r, "MagBase", new Vector3(0f, -0.278f, 0.09f), new Vector3(0.062f, 0.02f, 0.104f), new Vector3(2f, 0f, 0f), dark);
            B(r, "MagRibL", new Vector3(-0.03f, -0.135f, 0.085f), new Vector3(0.008f, 0.2f, 0.035f), Vector3.zero, metal);
            B(r, "MagRibR", new Vector3(0.03f, -0.135f, 0.085f), new Vector3(0.008f, 0.2f, 0.035f), Vector3.zero, metal);
            // Рукоять и спуск.
            B(r, "Grip", new Vector3(0f, -0.11f, -0.055f), new Vector3(0.058f, 0.19f, 0.08f), new Vector3(16f, 0f, 0f), poly);
            for (int i = 0; i < 3; i++)
                B(r, "GripRib" + i, new Vector3(0f, -0.062f - i * 0.045f, -0.035f - i * 0.013f), new Vector3(0.062f, 0.012f, 0.086f), new Vector3(16f, 0f, 0f), dark);
            B(r, "GripCap", new Vector3(0f, -0.205f, -0.095f), new Vector3(0.064f, 0.018f, 0.086f), new Vector3(16f, 0f, 0f), dark);
            B(r, "GuardFront", new Vector3(0f, -0.05f, 0.045f), new Vector3(0.016f, 0.062f, 0.014f), Vector3.zero, dark);
            B(r, "GuardBottom", new Vector3(0f, -0.078f, 0.0f), new Vector3(0.016f, 0.014f, 0.095f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.042f, 0.0f), new Vector3(0.012f, 0.042f, 0.012f), new Vector3(-16f, 0f, 0f), brass);
            B(r, "Selector", new Vector3(-0.038f, 0.016f, -0.035f), new Vector3(0.014f, 0.016f, 0.032f), Vector3.zero, accent);
            B(r, "EjectPort", new Vector3(0.039f, 0.088f, 0.11f), new Vector3(0.008f, 0.028f, 0.085f), Vector3.zero, dark);
            // Складной приклад.
            CZ(r, "StockHingeL", new Vector3(-0.045f, 0.06f, -0.185f), 0.02f, 0.07f, dark);
            CZ(r, "StockHingeR", new Vector3(0.045f, 0.06f, -0.185f), 0.02f, 0.07f, dark);
            B(r, "StockArmL", new Vector3(-0.045f, 0.06f, -0.3f), new Vector3(0.022f, 0.03f, 0.2f), Vector3.zero, dark);
            B(r, "StockArmR", new Vector3(0.045f, 0.06f, -0.3f), new Vector3(0.022f, 0.03f, 0.2f), Vector3.zero, dark);
            B(r, "StockButt", new Vector3(0f, 0.035f, -0.405f), new Vector3(0.115f, 0.155f, 0.03f), Vector3.zero, poly);
            B(r, "StockButtPad", new Vector3(0f, 0.035f, -0.424f), new Vector3(0.11f, 0.15f, 0.014f), Vector3.zero, dark);
            // Прицельные приспособления.
            B(r, "RearSightBase", new Vector3(0f, 0.136f, -0.05f), new Vector3(0.044f, 0.024f, 0.05f), Vector3.zero, dark);
            B(r, "RearSightL", new Vector3(-0.018f, 0.16f, -0.05f), new Vector3(0.012f, 0.028f, 0.03f), Vector3.zero, dark);
            B(r, "RearSightR", new Vector3(0.018f, 0.16f, -0.05f), new Vector3(0.012f, 0.028f, 0.03f), Vector3.zero, dark);
            B(r, "FrontSightBase", new Vector3(0f, 0.148f, 0.43f), new Vector3(0.034f, 0.026f, 0.04f), Vector3.zero, dark);
            B(r, "FrontSightPost", new Vector3(0f, 0.175f, 0.43f), new Vector3(0.012f, 0.032f, 0.016f), Vector3.zero, dark);
            S(r, "FrontDot", new Vector3(0f, 0.183f, 0.422f), 0.01f, accent);
            S(r, "RearDotL", new Vector3(-0.018f, 0.166f, -0.034f), 0.009f, accent);
            S(r, "RearDotR", new Vector3(0.018f, 0.166f, -0.034f), 0.009f, accent);
        }

        private static void BuildP90(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass, Material glass, Material reticle, Material cavity)
        {
            // Булл-пап полимерный корпус с характерной «ванной».
            B(r, "BodyUpper", new Vector3(0f, 0.078f, 0.08f), new Vector3(0.072f, 0.075f, 0.56f), Vector3.zero, poly);
            B(r, "BodyLower", new Vector3(0f, 0.005f, 0.02f), new Vector3(0.066f, 0.07f, 0.42f), Vector3.zero, poly);
            B(r, "Nose", new Vector3(0f, 0.072f, 0.42f), new Vector3(0.07f, 0.095f, 0.16f), Vector3.zero, poly);
            B(r, "NoseSlope", new Vector3(0f, 0.035f, 0.46f), new Vector3(0.062f, 0.055f, 0.1f), Vector3.zero, dark);
            // Верхний магазин на 50 патронов с прозрачным окном.
            B(r, "TopMag", new Vector3(0f, 0.135f, 0.09f), new Vector3(0.066f, 0.042f, 0.43f), Vector3.zero, metal);
            B(r, "TopMagWindowL", new Vector3(-0.034f, 0.14f, 0.09f), new Vector3(0.008f, 0.024f, 0.33f), Vector3.zero, glass);
            B(r, "TopMagWindowR", new Vector3(0.034f, 0.14f, 0.09f), new Vector3(0.008f, 0.024f, 0.33f), Vector3.zero, glass);
            for (int i = 0; i < 9; i++)
            {
                B(r, "RoundL" + i, new Vector3(-0.039f, 0.14f, -0.045f + i * 0.033f), new Vector3(0.006f, 0.014f, 0.016f), new Vector3(0f, 0f, 10f), brass);
                B(r, "RoundR" + i, new Vector3(0.039f, 0.14f, -0.045f + i * 0.033f), new Vector3(0.006f, 0.014f, 0.016f), new Vector3(0f, 0f, -10f), brass);
            }
            B(r, "TopMagRear", new Vector3(0f, 0.132f, -0.13f), new Vector3(0.068f, 0.048f, 0.03f), Vector3.zero, dark);
            B(r, "MagCatch", new Vector3(0f, 0.108f, -0.135f), new Vector3(0.03f, 0.026f, 0.05f), Vector3.zero, accent);
            // Ствол, дульный тормоз и вырез для гильз.
            CZ(r, "Barrel", new Vector3(0f, 0.072f, 0.53f), 0.026f, 0.1f, dark);
            CZ(r, "Muzzle", new Vector3(0f, 0.072f, 0.568f), 0.042f, 0.04f, dark);
            CZ(r, "MuzzleBore", new Vector3(0f, 0.072f, 0.59f), 0.022f, 0.008f, cavity);
            B(r, "BottomPort", new Vector3(0f, -0.04f, 0.13f), new Vector3(0.036f, 0.025f, 0.11f), Vector3.zero, dark);
            // Интегрированный коллиматор.
            B(r, "OpticBase", new Vector3(0f, 0.17f, 0.18f), new Vector3(0.05f, 0.024f, 0.12f), Vector3.zero, dark);
            B(r, "OpticFrameTop", new Vector3(0f, 0.232f, 0.18f), new Vector3(0.066f, 0.014f, 0.09f), Vector3.zero, dark);
            B(r, "OpticFrameL", new Vector3(-0.029f, 0.202f, 0.18f), new Vector3(0.014f, 0.06f, 0.08f), Vector3.zero, dark);
            B(r, "OpticFrameR", new Vector3(0.029f, 0.202f, 0.18f), new Vector3(0.014f, 0.06f, 0.08f), Vector3.zero, dark);
            B(r, "OpticGlass", new Vector3(0f, 0.202f, 0.224f), new Vector3(0.044f, 0.05f, 0.006f), Vector3.zero, glass);
            B(r, "ReticleH", new Vector3(0f, 0.202f, 0.221f), new Vector3(0.03f, 0.004f, 0.004f), Vector3.zero, reticle);
            B(r, "ReticleV", new Vector3(0f, 0.202f, 0.221f), new Vector3(0.004f, 0.03f, 0.004f), Vector3.zero, reticle);
            S(r, "ReticleDot", new Vector3(0f, 0.202f, 0.216f), 0.007f, reticle);
            // Эргономичная рукоять с большим вырезом.
            B(r, "ThumbholeFront", new Vector3(0f, -0.045f, -0.06f), new Vector3(0.05f, 0.085f, 0.05f), new Vector3(12f, 0f, 0f), poly);
            B(r, "ThumbholeRear", new Vector3(0f, -0.045f, -0.17f), new Vector3(0.054f, 0.09f, 0.055f), new Vector3(-10f, 0f, 0f), poly);
            B(r, "Butt", new Vector3(0f, 0.03f, -0.225f), new Vector3(0.07f, 0.16f, 0.045f), Vector3.zero, poly);
            B(r, "ButtPad", new Vector3(0f, 0.03f, -0.25f), new Vector3(0.066f, 0.155f, 0.018f), Vector3.zero, dark);
            B(r, "GuardFront", new Vector3(0f, -0.04f, 0.02f), new Vector3(0.016f, 0.06f, 0.014f), Vector3.zero, dark);
            B(r, "GuardBottom", new Vector3(0f, -0.07f, -0.025f), new Vector3(0.016f, 0.014f, 0.1f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.035f, -0.02f), new Vector3(0.012f, 0.04f, 0.012f), new Vector3(-16f, 0f, 0f), dark);
            B(r, "SlingLoop", new Vector3(0f, 0.0f, 0.47f), new Vector3(0.02f, 0.03f, 0.03f), Vector3.zero, brass);
        }

        private static void BuildBenelli(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass, Material cavity)
        {
            // Тактический дробовик: массивный ресивер, трубчатый магазин, складной приклад.
            B(r, "Receiver", new Vector3(0f, 0.06f, 0.04f), new Vector3(0.078f, 0.115f, 0.32f), Vector3.zero, metal);
            B(r, "ReceiverTop", new Vector3(0f, 0.123f, 0.04f), new Vector3(0.064f, 0.018f, 0.3f), Vector3.zero, dark);
            B(r, "EjectPort", new Vector3(0.04f, 0.078f, 0.08f), new Vector3(0.008f, 0.036f, 0.11f), Vector3.zero, dark);
            CX(r, "BoltHandle", new Vector3(0.05f, 0.078f, 0.1f), 0.02f, 0.04f, brass);
            B(r, "SideSaddle", new Vector3(-0.043f, 0.07f, 0.03f), new Vector3(0.016f, 0.07f, 0.14f), Vector3.zero, dark);
            for (int i = 0; i < 4; i++)
                CZ(r, "Shell" + i, new Vector3(-0.054f, 0.085f, -0.02f + i * 0.03f), 0.02f, 0.055f, accent);
            CZ(r, "Barrel", new Vector3(0f, 0.09f, 0.53f), 0.042f, 0.7f, metal);
            CZ(r, "Muzzle", new Vector3(0f, 0.09f, 0.885f), 0.056f, 0.045f, dark);
            CZ(r, "MuzzlePort", new Vector3(0f, 0.09f, 0.912f), 0.034f, 0.01f, cavity);
            CZ(r, "MagTube", new Vector3(0f, 0.038f, 0.5f), 0.036f, 0.64f, dark);
            CZ(r, "TubeCap", new Vector3(0f, 0.038f, 0.85f), 0.044f, 0.035f, metal);
            B(r, "Clamp", new Vector3(0f, 0.064f, 0.81f), new Vector3(0.066f, 0.095f, 0.035f), Vector3.zero, dark);
            B(r, "ClampScrew", new Vector3(0.036f, 0.064f, 0.81f), new Vector3(0.012f, 0.03f, 0.03f), Vector3.zero, brass);
            // Ребристое цевьё.
            B(r, "Forend", new Vector3(0f, 0.036f, 0.42f), new Vector3(0.078f, 0.072f, 0.25f), Vector3.zero, poly);
            for (int i = 0; i < 7; i++)
                B(r, "ForendRib" + i, new Vector3(0f, 0.036f, 0.315f + i * 0.035f), new Vector3(0.085f, 0.078f, 0.014f), Vector3.zero, dark);
            // Телескопический приклад с пистолетной рукоятью.
            B(r, "StockTube", new Vector3(0f, 0.08f, -0.25f), new Vector3(0.04f, 0.04f, 0.28f), Vector3.zero, dark);
            B(r, "StockBody", new Vector3(0f, 0.055f, -0.3f), new Vector3(0.07f, 0.11f, 0.2f), Vector3.zero, poly);
            B(r, "StockCheek", new Vector3(0f, 0.105f, -0.3f), new Vector3(0.058f, 0.035f, 0.19f), Vector3.zero, poly);
            B(r, "StockButt", new Vector3(0f, 0.03f, -0.415f), new Vector3(0.075f, 0.16f, 0.036f), Vector3.zero, poly);
            B(r, "StockButtPad", new Vector3(0f, 0.03f, -0.44f), new Vector3(0.072f, 0.155f, 0.022f), Vector3.zero, dark);
            B(r, "Grip", new Vector3(0f, -0.105f, -0.06f), new Vector3(0.058f, 0.18f, 0.075f), new Vector3(17f, 0f, 0f), poly);
            B(r, "GripCap", new Vector3(0f, -0.188f, -0.086f), new Vector3(0.062f, 0.018f, 0.08f), new Vector3(17f, 0f, 0f), dark);
            B(r, "GuardFront", new Vector3(0f, -0.045f, 0.035f), new Vector3(0.016f, 0.06f, 0.014f), Vector3.zero, dark);
            B(r, "GuardBottom", new Vector3(0f, -0.072f, 0.0f), new Vector3(0.016f, 0.014f, 0.085f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.04f, 0.0f), new Vector3(0.012f, 0.038f, 0.012f), new Vector3(-16f, 0f, 0f), brass);
            // Прицел-кольцо (ghost ring) и мушка с точкой: кольцо собрано из тонких перекладин,
            // центр открыт для прицеливания.
            B(r, "RearSightBase", new Vector3(0f, 0.145f, -0.06f), new Vector3(0.046f, 0.03f, 0.04f), Vector3.zero, dark);
            B(r, "RearGhostRingL", new Vector3(-0.03f, 0.176f, -0.05f), new Vector3(0.01f, 0.054f, 0.018f), Vector3.zero, dark);
            B(r, "RearGhostRingR", new Vector3(0.03f, 0.176f, -0.05f), new Vector3(0.01f, 0.054f, 0.018f), Vector3.zero, dark);
            B(r, "RearGhostRingTop", new Vector3(0f, 0.198f, -0.05f), new Vector3(0.07f, 0.008f, 0.018f), Vector3.zero, dark);
            B(r, "RearGhostRingBottom", new Vector3(0f, 0.154f, -0.05f), new Vector3(0.07f, 0.008f, 0.018f), Vector3.zero, dark);
            S(r, "RearGhostDotL", new Vector3(-0.03f, 0.176f, -0.041f), 0.007f, accent);
            S(r, "RearGhostDotR", new Vector3(0.03f, 0.176f, -0.041f), 0.007f, accent);
            B(r, "FrontSightBase", new Vector3(0f, 0.158f, 0.81f), new Vector3(0.04f, 0.03f, 0.035f), Vector3.zero, dark);
            B(r, "FrontSightEarL", new Vector3(-0.02f, 0.185f, 0.81f), new Vector3(0.01f, 0.035f, 0.03f), Vector3.zero, dark);
            B(r, "FrontSightEarR", new Vector3(0.02f, 0.185f, 0.81f), new Vector3(0.01f, 0.035f, 0.03f), Vector3.zero, dark);
            B(r, "FrontPost", new Vector3(0f, 0.183f, 0.81f), new Vector3(0.009f, 0.03f, 0.016f), Vector3.zero, accent);
            S(r, "FrontDot", new Vector3(0f, 0.19f, 0.802f), 0.01f, accent);
        }

        private static void BuildWinchester(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass, Material cavity)
        {
            // Классический рычажный карабин: длинное ореховое ложе и октогональный ствол.
            B(r, "Stock", new Vector3(0f, -0.01f, -0.32f), new Vector3(0.06f, 0.115f, 0.44f), new Vector3(-6f, 0f, 0f), wood);
            B(r, "StockButt", new Vector3(0f, -0.055f, -0.53f), new Vector3(0.064f, 0.16f, 0.036f), new Vector3(-6f, 0f, 0f), wood);
            B(r, "ButtPlate", new Vector3(0f, -0.055f, -0.555f), new Vector3(0.066f, 0.163f, 0.016f), new Vector3(-6f, 0f, 0f), brass);
            B(r, "StockCheek", new Vector3(0f, 0.04f, -0.32f), new Vector3(0.056f, 0.038f, 0.3f), new Vector3(-6f, 0f, 0f), wood);
            B(r, "Wrist", new Vector3(0f, -0.035f, -0.075f), new Vector3(0.056f, 0.075f, 0.13f), new Vector3(22f, 0f, 0f), wood);
            B(r, "Forend", new Vector3(0f, 0.035f, 0.31f), new Vector3(0.062f, 0.07f, 0.34f), Vector3.zero, wood);
            B(r, "ForendBand", new Vector3(0f, 0.04f, 0.475f), new Vector3(0.066f, 0.074f, 0.024f), Vector3.zero, brass);
            B(r, "ForendNose", new Vector3(0f, 0.045f, 0.495f), new Vector3(0.056f, 0.06f, 0.04f), Vector3.zero, dark);
            // Ресивер и затвор.
            B(r, "Receiver", new Vector3(0f, 0.065f, 0.05f), new Vector3(0.066f, 0.08f, 0.3f), Vector3.zero, metal);
            B(r, "ReceiverTop", new Vector3(0f, 0.11f, 0.05f), new Vector3(0.05f, 0.014f, 0.28f), Vector3.zero, dark);
            B(r, "Bolt", new Vector3(0.033f, 0.078f, 0.03f), new Vector3(0.012f, 0.032f, 0.12f), Vector3.zero, brass);
            B(r, "LoadingGate", new Vector3(0.035f, 0.058f, 0.11f), new Vector3(0.008f, 0.03f, 0.06f), Vector3.zero, dark);
            // Восьмигранный ствол и подствольный магазин.
            B(r, "Barrel", new Vector3(0f, 0.082f, 0.56f), new Vector3(0.044f, 0.044f, 0.62f), new Vector3(0f, 0f, 45f), metal);
            B(r, "BarrelFlatTop", new Vector3(0f, 0.107f, 0.56f), new Vector3(0.026f, 0.008f, 0.6f), Vector3.zero, dark);
            CZ(r, "Muzzle", new Vector3(0f, 0.082f, 0.875f), 0.052f, 0.06f, dark);
            CZ(r, "MuzzleCrown", new Vector3(0f, 0.082f, 0.905f), 0.034f, 0.008f, cavity);
            CZ(r, "MagTube", new Vector3(0f, 0.036f, 0.5f), 0.032f, 0.52f, dark);
            CZ(r, "TubeCap", new Vector3(0f, 0.036f, 0.765f), 0.038f, 0.03f, brass);
            B(r, "BarrelBand", new Vector3(0f, 0.06f, 0.72f), new Vector3(0.07f, 0.085f, 0.03f), Vector3.zero, brass);
            B(r, "SaddleRing", new Vector3(-0.042f, 0.055f, -0.05f), new Vector3(0.014f, 0.05f, 0.05f), Vector3.zero, brass);
            // Рычаг перезарядки с петлёй.
            B(r, "LeverPivot", new Vector3(0f, -0.015f, 0.0f), new Vector3(0.03f, 0.035f, 0.05f), Vector3.zero, dark);
            B(r, "LeverFront", new Vector3(0f, -0.085f, 0.045f), new Vector3(0.03f, 0.024f, 0.14f), new Vector3(-18f, 0f, 0f), metal);
            B(r, "LeverLoop", new Vector3(0f, -0.115f, 0.03f), new Vector3(0.026f, 0.05f, 0.13f), new Vector3(4f, 0f, 0f), metal);
            B(r, "LeverRear", new Vector3(0f, -0.06f, -0.075f), new Vector3(0.03f, 0.024f, 0.12f), new Vector3(28f, 0f, 0f), dark);
            B(r, "Trigger", new Vector3(0f, -0.042f, 0.005f), new Vector3(0.012f, 0.04f, 0.012f), new Vector3(-16f, 0f, 0f), dark);
            B(r, "Hammer", new Vector3(0f, 0.115f, -0.085f), new Vector3(0.022f, 0.045f, 0.028f), new Vector3(-24f, 0f, 0f), dark);
            // Прицел: целик-«седло» и мушка.
            B(r, "RearSightBase", new Vector3(0f, 0.132f, 0.16f), new Vector3(0.042f, 0.016f, 0.05f), Vector3.zero, dark);
            B(r, "RearSightL", new Vector3(-0.021f, 0.155f, 0.16f), new Vector3(0.014f, 0.036f, 0.03f), Vector3.zero, dark);
            B(r, "RearSightR", new Vector3(0.021f, 0.155f, 0.16f), new Vector3(0.014f, 0.036f, 0.03f), Vector3.zero, dark);
            B(r, "FrontSightBlade", new Vector3(0f, 0.135f, 0.82f), new Vector3(0.012f, 0.042f, 0.03f), new Vector3(14f, 0f, 0f), brass);
            S(r, "FrontSightBead", new Vector3(0f, 0.155f, 0.812f), 0.014f, accent);
        }

        private static void BuildFireAxe(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass, Material edge)
        {
            // Длинное топорище с изгибом и обмоткой.
            B(r, "Handle", new Vector3(0f, 0.115f, 0.2f), new Vector3(0.046f, 0.062f, 0.98f), Vector3.zero, wood);
            B(r, "HandleEnd", new Vector3(0f, 0.115f, -0.31f), new Vector3(0.052f, 0.068f, 0.06f), Vector3.zero, dark);
            B(r, "HandleGrip", new Vector3(0f, 0.115f, -0.15f), new Vector3(0.054f, 0.07f, 0.3f), Vector3.zero, poly);
            for (int i = 0; i < 7; i++)
                B(r, "GripWrap" + i, new Vector3(0f, 0.115f, -0.265f + i * 0.038f), new Vector3(0.058f, 0.074f, 0.018f), new Vector3(0f, 0f, (i % 2 == 0 ? 6f : -6f)), accent);
            B(r, "HandleCollar", new Vector3(0f, 0.115f, 0.02f), new Vector3(0.058f, 0.072f, 0.025f), Vector3.zero, brass);
            B(r, "HandleStripe", new Vector3(0f, 0.146f, 0.3f), new Vector3(0.02f, 0.008f, 0.2f), Vector3.zero, accent);
            S(r, "LanyardHole", new Vector3(0f, 0.115f, -0.345f), 0.034f, dark);
            S(r, "LanyardRing", new Vector3(0f, 0.115f, -0.35f), 0.05f, brass);
            // Головка топора: клин, полотно с заточкой и кирка.
            B(r, "HeadSocket", new Vector3(0f, 0.125f, 0.58f), new Vector3(0.072f, 0.15f, 0.13f), Vector3.zero, metal);
            B(r, "HeadEye", new Vector3(0f, 0.195f, 0.58f), new Vector3(0.05f, 0.04f, 0.17f), Vector3.zero, dark);
            B(r, "HeadWedge", new Vector3(0f, 0.115f, 0.51f), new Vector3(0.052f, 0.11f, 0.05f), Vector3.zero, dark);
            // Широкое лезвие вниз-вперёд.
            B(r, "BladeMain", new Vector3(0f, 0.01f, 0.66f), new Vector3(0.036f, 0.24f, 0.25f), new Vector3(8f, 0f, 0f), metal);
            B(r, "BladeFlare", new Vector3(0f, -0.095f, 0.775f), new Vector3(0.034f, 0.13f, 0.18f), new Vector3(24f, 0f, 0f), metal);
            B(r, "BladeEdge", new Vector3(0f, -0.15f, 0.675f), new Vector3(0.034f, 0.022f, 0.34f), new Vector3(8f, 0f, 0f), edge);
            B(r, "BladeEdgeTip", new Vector3(0f, -0.115f, 0.855f), new Vector3(0.03f, 0.02f, 0.13f), new Vector3(38f, 0f, 0f), edge);
            B(r, "BladeCheek", new Vector3(0f, 0.064f, 0.63f), new Vector3(0.042f, 0.09f, 0.12f), Vector3.zero, accent);
            S(r, "BladeBolt", new Vector3(0.026f, 0.12f, 0.58f), 0.026f, brass);
            S(r, "BladeBoltL", new Vector3(-0.026f, 0.12f, 0.58f), 0.026f, brass);
            // Кирка-пробойник с обратной стороны.
            B(r, "PickBase", new Vector3(0f, 0.15f, 0.5f), new Vector3(0.05f, 0.055f, 0.12f), new Vector3(14f, 0f, 0f), metal);
            B(r, "PickTip", new Vector3(0f, 0.185f, 0.39f), new Vector3(0.036f, 0.036f, 0.16f), new Vector3(24f, 0f, 0f), dark);
        }

        private static void BuildScar(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass, Material dotRed, Material glass, Material cavity)
        {
            // SCAR-H: высокий ресивер, складной полимерный приклад, магазин 7.62.
            B(r, "Upper", new Vector3(0f, 0.075f, 0.11f), new Vector3(0.08f, 0.085f, 0.46f), Vector3.zero, metal);
            B(r, "UpperSideL", new Vector3(-0.043f, 0.08f, 0.11f), new Vector3(0.008f, 0.05f, 0.36f), Vector3.zero, poly);
            B(r, "UpperSideR", new Vector3(0.043f, 0.08f, 0.11f), new Vector3(0.008f, 0.05f, 0.36f), Vector3.zero, poly);
            B(r, "Lower", new Vector3(0f, 0.022f, 0.06f), new Vector3(0.072f, 0.04f, 0.33f), Vector3.zero, poly);
            B(r, "TopRail", new Vector3(0f, 0.128f, 0.12f), new Vector3(0.036f, 0.02f, 0.46f), Vector3.zero, dark);
            for (int i = 0; i < 8; i++)
                B(r, "RailTooth" + i, new Vector3(0f, 0.142f, -0.07f + i * 0.052f), new Vector3(0.042f, 0.008f, 0.026f), Vector3.zero, poly);
            // Цевьё с планками.
            B(r, "Handguard", new Vector3(0f, 0.065f, 0.43f), new Vector3(0.086f, 0.095f, 0.25f), Vector3.zero, poly);
            for (int i = 0; i < 5; i++)
            {
                B(r, "HandguardSlotL" + i, new Vector3(-0.046f, 0.07f, 0.34f + i * 0.045f), new Vector3(0.008f, 0.03f, 0.024f), Vector3.zero, dark);
                B(r, "HandguardSlotR" + i, new Vector3(0.046f, 0.07f, 0.34f + i * 0.045f), new Vector3(0.008f, 0.03f, 0.024f), Vector3.zero, dark);
            }
            B(r, "HandguardBottomRail", new Vector3(0f, 0.012f, 0.43f), new Vector3(0.03f, 0.018f, 0.22f), Vector3.zero, dark);
            B(r, "GasBlock", new Vector3(0f, 0.09f, 0.565f), new Vector3(0.07f, 0.07f, 0.05f), Vector3.zero, dark);
            // Ствол и дульный тормоз.
            CZ(r, "Barrel", new Vector3(0f, 0.075f, 0.63f), 0.034f, 0.23f, metal);
            CZ(r, "FlashHider", new Vector3(0f, 0.075f, 0.76f), 0.054f, 0.09f, dark);
            for (int i = 0; i < 3; i++)
                B(r, "FlashPort" + i, new Vector3(0f, 0.102f, 0.74f + i * 0.022f), new Vector3(0.03f, 0.008f, 0.012f), Vector3.zero, accent);
            CZ(r, "Bore", new Vector3(0f, 0.075f, 0.808f), 0.03f, 0.008f, cavity);
            // Магазин.
            B(r, "Mag", new Vector3(0f, -0.105f, 0.135f), new Vector3(0.058f, 0.22f, 0.105f), new Vector3(3f, 0f, 0f), dark);
            B(r, "MagRibL", new Vector3(-0.033f, -0.105f, 0.135f), new Vector3(0.008f, 0.16f, 0.04f), Vector3.zero, metal);
            B(r, "MagRibR", new Vector3(0.033f, -0.105f, 0.135f), new Vector3(0.008f, 0.16f, 0.04f), Vector3.zero, metal);
            B(r, "MagBase", new Vector3(0f, -0.222f, 0.14f), new Vector3(0.066f, 0.022f, 0.115f), new Vector3(3f, 0f, 0f), accent);
            B(r, "MagCatch", new Vector3(0.0f, 0.002f, 0.185f), new Vector3(0.024f, 0.035f, 0.03f), Vector3.zero, dark);
            // Рукоять со спуском.
            B(r, "Grip", new Vector3(0f, -0.095f, -0.035f), new Vector3(0.06f, 0.18f, 0.08f), new Vector3(17f, 0f, 0f), poly);
            for (int i = 0; i < 4; i++)
                B(r, "GripTexture" + i, new Vector3(0f, -0.05f - i * 0.036f, -0.012f - i * 0.011f), new Vector3(0.064f, 0.012f, 0.086f), new Vector3(17f, 0f, 0f), dark);
            B(r, "GripCap", new Vector3(0f, -0.185f, -0.07f), new Vector3(0.066f, 0.018f, 0.086f), new Vector3(17f, 0f, 0f), dark);
            B(r, "GuardFront", new Vector3(0f, -0.032f, 0.068f), new Vector3(0.016f, 0.06f, 0.014f), Vector3.zero, dark);
            B(r, "GuardBottom", new Vector3(0f, -0.06f, 0.02f), new Vector3(0.016f, 0.014f, 0.095f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.028f, 0.02f), new Vector3(0.012f, 0.04f, 0.012f), new Vector3(-16f, 0f, 0f), dark);
            B(r, "Selector", new Vector3(-0.04f, 0.032f, -0.015f), new Vector3(0.016f, 0.016f, 0.032f), Vector3.zero, accent);
            B(r, "BoltRelease", new Vector3(-0.04f, 0.05f, 0.08f), new Vector3(0.014f, 0.026f, 0.04f), Vector3.zero, dark);
            CX(r, "ChargingHandle", new Vector3(0.052f, 0.085f, 0.2f), 0.02f, 0.045f, dark);
            B(r, "EjectPort", new Vector3(0.043f, 0.082f, 0.16f), new Vector3(0.008f, 0.03f, 0.1f), Vector3.zero, dark);
            // Складной приклад с регулируемой щекой.
            B(r, "StockHinge", new Vector3(0f, 0.05f, -0.145f), new Vector3(0.074f, 0.125f, 0.035f), Vector3.zero, dark);
            B(r, "StockSpine", new Vector3(0f, 0.07f, -0.24f), new Vector3(0.06f, 0.08f, 0.2f), Vector3.zero, poly);
            B(r, "StockCheek", new Vector3(0f, 0.105f, -0.25f), new Vector3(0.066f, 0.04f, 0.17f), Vector3.zero, poly);
            B(r, "StockLower", new Vector3(0f, -0.005f, -0.19f), new Vector3(0.05f, 0.035f, 0.1f), new Vector3(18f, 0f, 0f), poly);
            B(r, "StockButt", new Vector3(0f, 0.055f, -0.36f), new Vector3(0.072f, 0.17f, 0.036f), Vector3.zero, dark);
            // Коллиматор.
            B(r, "OpticMount", new Vector3(0f, 0.155f, 0.12f), new Vector3(0.048f, 0.03f, 0.12f), Vector3.zero, dark);
            B(r, "OpticBottom", new Vector3(0f, 0.182f, 0.12f), new Vector3(0.054f, 0.012f, 0.095f), Vector3.zero, dark);
            B(r, "OpticTop", new Vector3(0f, 0.24f, 0.12f), new Vector3(0.054f, 0.012f, 0.095f), Vector3.zero, dark);
            B(r, "OpticL", new Vector3(-0.023f, 0.211f, 0.12f), new Vector3(0.01f, 0.058f, 0.095f), Vector3.zero, dark);
            B(r, "OpticR", new Vector3(0.023f, 0.211f, 0.12f), new Vector3(0.01f, 0.058f, 0.095f), Vector3.zero, dark);
            B(r, "OpticGlassFront", new Vector3(0f, 0.211f, 0.162f), new Vector3(0.038f, 0.046f, 0.006f), Vector3.zero, glass);
            S(r, "RedDot", new Vector3(0f, 0.211f, 0.157f), 0.01f, dotRed);
            // Резервные прицельные.
            B(r, "RearSight", new Vector3(0f, 0.158f, -0.1f), new Vector3(0.044f, 0.034f, 0.03f), Vector3.zero, dark);
            B(r, "FrontSightBase", new Vector3(0f, 0.155f, 0.5f), new Vector3(0.04f, 0.03f, 0.035f), Vector3.zero, dark);
            B(r, "FrontSightPost", new Vector3(0f, 0.182f, 0.5f), new Vector3(0.01f, 0.036f, 0.014f), Vector3.zero, dark);
        }

        private static void BuildAsVal(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass, Material lens, Material glass, Material cavity)
        {
            // АС «Вал»: интегрированный глушитель, скелетный приклад, магазин 9×39.
            B(r, "Suppressor", new Vector3(0f, 0.072f, 0.43f), new Vector3(0.062f, 0.062f, 0.56f), Vector3.zero, dark);
            CZ(r, "SuppressorTube", new Vector3(0f, 0.072f, 0.45f), 0.082f, 0.54f, metal);
            for (int i = 0; i < 4; i++)
                CZ(r, "SuppressorBand" + i, new Vector3(0f, 0.072f, 0.22f + i * 0.14f), 0.088f, 0.02f, dark);
            for (int i = 0; i < 5; i++)
            {
                B(r, "SuppressorPortL" + i, new Vector3(-0.044f, 0.072f, 0.29f + i * 0.07f), new Vector3(0.008f, 0.02f, 0.032f), Vector3.zero, accent);
                B(r, "SuppressorPortR" + i, new Vector3(0.044f, 0.072f, 0.29f + i * 0.07f), new Vector3(0.008f, 0.02f, 0.032f), Vector3.zero, accent);
            }
            CZ(r, "Muzzle", new Vector3(0f, 0.072f, 0.715f), 0.05f, 0.025f, metal);
            CZ(r, "Bore", new Vector3(0f, 0.072f, 0.73f), 0.028f, 0.008f, cavity);
            // Ресивер.
            B(r, "Receiver", new Vector3(0f, 0.062f, 0.0f), new Vector3(0.072f, 0.105f, 0.34f), Vector3.zero, metal);
            B(r, "DustCover", new Vector3(0f, 0.118f, 0.0f), new Vector3(0.058f, 0.02f, 0.3f), Vector3.zero, dark);
            B(r, "EjectPort", new Vector3(0.038f, 0.085f, 0.06f), new Vector3(0.008f, 0.035f, 0.1f), Vector3.zero, dark);
            CX(r, "ChargingHandle", new Vector3(0.054f, 0.085f, 0.07f), 0.02f, 0.045f, dark);
            B(r, "SideRail", new Vector3(-0.04f, 0.085f, -0.03f), new Vector3(0.012f, 0.03f, 0.16f), Vector3.zero, dark);
            // Магазин с характерным изгибом.
            B(r, "MagUpper", new Vector3(0f, -0.09f, 0.1f), new Vector3(0.052f, 0.17f, 0.085f), new Vector3(10f, 0f, 0f), dark);
            B(r, "MagMid", new Vector3(0f, -0.2f, 0.135f), new Vector3(0.05f, 0.11f, 0.082f), new Vector3(26f, 0f, 0f), dark);
            B(r, "MagBase", new Vector3(0f, -0.257f, 0.18f), new Vector3(0.058f, 0.02f, 0.09f), new Vector3(26f, 0f, 0f), accent);
            B(r, "MagRib", new Vector3(-0.03f, -0.1f, 0.1f), new Vector3(0.008f, 0.12f, 0.04f), Vector3.zero, metal);
            // Рукоять, спуск.
            B(r, "Grip", new Vector3(0f, -0.105f, -0.07f), new Vector3(0.058f, 0.18f, 0.08f), new Vector3(17f, 0f, 0f), poly);
            B(r, "GripCap", new Vector3(0f, -0.19f, -0.096f), new Vector3(0.062f, 0.018f, 0.086f), new Vector3(17f, 0f, 0f), dark);
            B(r, "GuardFront", new Vector3(0f, -0.035f, 0.025f), new Vector3(0.016f, 0.06f, 0.014f), Vector3.zero, dark);
            B(r, "GuardBottom", new Vector3(0f, -0.062f, -0.02f), new Vector3(0.016f, 0.014f, 0.095f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.03f, -0.02f), new Vector3(0.012f, 0.04f, 0.012f), new Vector3(-16f, 0f, 0f), dark);
            // Скелетный приклад.
            CZ(r, "StockTopTube", new Vector3(0f, 0.105f, -0.26f), 0.024f, 0.34f, dark);
            CZ(r, "StockBottomTube", new Vector3(0f, 0.0f, -0.26f), 0.024f, 0.34f, dark);
            B(r, "StockButt", new Vector3(0f, 0.055f, -0.425f), new Vector3(0.066f, 0.145f, 0.032f), Vector3.zero, poly);
            B(r, "StockButtPad", new Vector3(0f, 0.055f, -0.446f), new Vector3(0.062f, 0.14f, 0.014f), Vector3.zero, dark);
            B(r, "StockRearPost", new Vector3(0f, 0.055f, -0.39f), new Vector3(0.034f, 0.11f, 0.03f), Vector3.zero, dark);
            // Оптический прицел с подсветкой: полая труба, прозрачные линзы, открытая ось X=0.
            B(r, "ScopeMount", new Vector3(0f, 0.142f, 0.02f), new Vector3(0.036f, 0.035f, 0.2f), Vector3.zero, dark);
            HollowTube(r, "ScopeTube", 0f, 0.188f, 0.04f, 0.048f, 0.3f, 0.009f, metal);
            HollowTube(r, "ScopeObjective", 0f, 0.188f, 0.2f, 0.064f, 0.075f, 0.012f, dark);
            CZ(r, "ScopeObjectiveLens", new Vector3(0f, 0.188f, 0.24f), 0.054f, 0.012f, lens);
            HollowTube(r, "ScopeOcular", 0f, 0.188f, -0.125f, 0.058f, 0.05f, 0.011f, dark);
            CZ(r, "ScopeEyepiece", new Vector3(0f, 0.188f, -0.152f), 0.044f, 0.012f, glass);
            B(r, "ScopeReticleH", new Vector3(0f, 0.188f, -0.12f), new Vector3(0.03f, 0.0025f, 0.0025f), Vector3.zero, accent);
            B(r, "ScopeReticleV", new Vector3(0f, 0.188f, -0.12f), new Vector3(0.0025f, 0.03f, 0.0025f), Vector3.zero, accent);
            B(r, "ScopeTurretTop", new Vector3(0f, 0.245f, 0.04f), new Vector3(0.03f, 0.03f, 0.03f), Vector3.zero, dark);
            CX(r, "ScopeTurretSide", new Vector3(0.05f, 0.188f, 0.04f), 0.03f, 0.03f, dark);
        }

        private static void BuildAa12(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass, Material cavity)
        {
            // Массивный автоматический дробовик с барабанным магазином.
            B(r, "Receiver", new Vector3(0f, 0.075f, 0.08f), new Vector3(0.09f, 0.14f, 0.48f), Vector3.zero, metal);
            B(r, "ReceiverLower", new Vector3(0f, 0.0f, 0.05f), new Vector3(0.08f, 0.05f, 0.36f), Vector3.zero, poly);
            B(r, "TopRail", new Vector3(0f, 0.155f, 0.1f), new Vector3(0.04f, 0.02f, 0.42f), Vector3.zero, dark);
            for (int i = 0; i < 7; i++)
                B(r, "RailTooth" + i, new Vector3(0f, 0.169f, -0.055f + i * 0.054f), new Vector3(0.046f, 0.008f, 0.026f), Vector3.zero, poly);
            B(r, "CarryHandle", new Vector3(0f, 0.19f, 0.13f), new Vector3(0.036f, 0.035f, 0.18f), Vector3.zero, dark);
            B(r, "CarryHandleFront", new Vector3(0f, 0.175f, 0.215f), new Vector3(0.03f, 0.03f, 0.025f), Vector3.zero, dark);
            B(r, "CarryHandleRear", new Vector3(0f, 0.175f, 0.045f), new Vector3(0.03f, 0.03f, 0.025f), Vector3.zero, dark);
            // Кожух ствола с вентиляцией, ствол и дульный тормоз.
            B(r, "Shroud", new Vector3(0f, 0.075f, 0.43f), new Vector3(0.08f, 0.105f, 0.26f), Vector3.zero, poly);
            for (int i = 0; i < 4; i++)
            {
                B(r, "ShroudVentL" + i, new Vector3(-0.043f, 0.08f, 0.34f + i * 0.055f), new Vector3(0.008f, 0.024f, 0.03f), Vector3.zero, dark);
                B(r, "ShroudVentR" + i, new Vector3(0.043f, 0.08f, 0.34f + i * 0.055f), new Vector3(0.008f, 0.024f, 0.03f), Vector3.zero, dark);
            }
            CZ(r, "Barrel", new Vector3(0f, 0.085f, 0.6f), 0.036f, 0.12f, metal);
            CZ(r, "MuzzleBrake", new Vector3(0f, 0.085f, 0.665f), 0.062f, 0.085f, dark);
            for (int i = 0; i < 3; i++)
                B(r, "BrakePort" + i, new Vector3(0f, 0.115f, 0.635f + i * 0.025f), new Vector3(0.034f, 0.009f, 0.013f), Vector3.zero, accent);
            CZ(r, "Bore", new Vector3(0f, 0.085f, 0.71f), 0.036f, 0.01f, cavity);
            B(r, "FrontSight", new Vector3(0f, 0.16f, 0.585f), new Vector3(0.014f, 0.034f, 0.022f), Vector3.zero, dark);
            B(r, "RearSightBase", new Vector3(0f, 0.153f, -0.1f), new Vector3(0.044f, 0.01f, 0.035f), Vector3.zero, dark);
            B(r, "RearSightL", new Vector3(-0.016f, 0.17f, -0.1f), new Vector3(0.012f, 0.03f, 0.035f), Vector3.zero, dark);
            B(r, "RearSightR", new Vector3(0.016f, 0.17f, -0.1f), new Vector3(0.012f, 0.03f, 0.035f), Vector3.zero, dark);
            // Барабанный магазин.
            CZ(r, "Drum", new Vector3(0f, 0.01f, 0.135f), 0.24f, 0.11f, metal);
            CZ(r, "DrumRibFront", new Vector3(0f, 0.01f, 0.19f), 0.25f, 0.018f, dark);
            CZ(r, "DrumRibRear", new Vector3(0f, 0.01f, 0.08f), 0.25f, 0.018f, dark);
            CZ(r, "DrumHub", new Vector3(0f, 0.01f, 0.135f), 0.07f, 0.13f, accent);
            for (int i = 0; i < 6; i++)
            {
                float ang = i * 60f * Mathf.Deg2Rad;
                Vector3 p = new Vector3(Mathf.Sin(ang) * 0.095f, 0.01f + Mathf.Cos(ang) * 0.095f, 0.135f);
                CZ(r, "DrumWindow" + i, p, 0.03f, 0.12f, brass);
            }
            B(r, "DrumRelease", new Vector3(0.058f, 0.045f, 0.1f), new Vector3(0.018f, 0.03f, 0.04f), Vector3.zero, dark);
            // Рукоять и спуск.
            B(r, "Grip", new Vector3(0f, -0.095f, -0.05f), new Vector3(0.062f, 0.19f, 0.085f), new Vector3(16f, 0f, 0f), poly);
            B(r, "GripCap", new Vector3(0f, -0.187f, -0.078f), new Vector3(0.066f, 0.018f, 0.09f), new Vector3(16f, 0f, 0f), dark);
            B(r, "GuardFront", new Vector3(0f, -0.04f, 0.04f), new Vector3(0.016f, 0.065f, 0.014f), Vector3.zero, dark);
            B(r, "GuardBottom", new Vector3(0f, -0.07f, -0.005f), new Vector3(0.016f, 0.014f, 0.1f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.038f, -0.005f), new Vector3(0.012f, 0.042f, 0.012f), new Vector3(-16f, 0f, 0f), dark);
            B(r, "Selector", new Vector3(-0.042f, 0.022f, -0.02f), new Vector3(0.016f, 0.018f, 0.034f), Vector3.zero, accent);
            B(r, "EjectPort", new Vector3(0.046f, 0.09f, 0.1f), new Vector3(0.008f, 0.034f, 0.1f), Vector3.zero, dark);
            // Складной приклад.
            B(r, "StockBody", new Vector3(0f, 0.06f, -0.31f), new Vector3(0.068f, 0.115f, 0.26f), Vector3.zero, poly);
            B(r, "StockCheek", new Vector3(0f, 0.108f, -0.31f), new Vector3(0.056f, 0.036f, 0.22f), Vector3.zero, poly);
            B(r, "StockButt", new Vector3(0f, 0.04f, -0.455f), new Vector3(0.074f, 0.165f, 0.038f), Vector3.zero, dark);
            B(r, "StockHinge", new Vector3(0f, 0.06f, -0.175f), new Vector3(0.072f, 0.125f, 0.035f), Vector3.zero, dark);
            S(r, "SlingLoop", new Vector3(0.052f, 0.12f, 0.3f), 0.03f, brass);
        }

        private static void BuildRpg(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass, Material glass, Material lens, Material cavity)
        {
            // РПГ-7: длинная труба с раструбом, деревянный кожух и граната в стволе.
            CZ(r, "Tube", new Vector3(0f, 0.13f, 0.04f), 0.085f, 0.86f, dark);
            CZ(r, "TubeRear", new Vector3(0f, 0.13f, -0.46f), 0.12f, 0.15f, metal);
            CZ(r, "TubeFlare", new Vector3(0f, 0.13f, -0.56f), 0.17f, 0.06f, dark);
            CZ(r, "TubeFlareBore", new Vector3(0f, 0.13f, -0.594f), 0.14f, 0.01f, cavity);
            CZ(r, "TubeRearRim", new Vector3(0f, 0.13f, -0.54f), 0.155f, 0.025f, accent);
            CZ(r, "TubeFrontBand", new Vector3(0f, 0.13f, 0.4f), 0.098f, 0.05f, metal);
            CZ(r, "TubeMidBand", new Vector3(0f, 0.13f, 0.12f), 0.096f, 0.035f, dark);
            // Деревянная теплозащита посередине.
            B(r, "WoodShield", new Vector3(0f, 0.13f, 0.27f), new Vector3(0.105f, 0.11f, 0.24f), Vector3.zero, wood);
            B(r, "WoodShieldTop", new Vector3(0f, 0.19f, 0.27f), new Vector3(0.072f, 0.025f, 0.24f), Vector3.zero, wood);
            for (int i = 0; i < 4; i++)
                CZ(r, "ShieldBand" + i, new Vector3(0f, 0.13f, 0.17f + i * 0.066f), 0.112f, 0.016f, brass);
            // Граната: хвостовик, корпус и боевая часть.
            CZ(r, "RocketStem", new Vector3(0f, 0.13f, 0.56f), 0.052f, 0.22f, metal);
            CZ(r, "RocketNeck", new Vector3(0f, 0.13f, 0.46f), 0.072f, 0.05f, dark);
            B(r, "RocketFinL", new Vector3(-0.052f, 0.13f, 0.5f), new Vector3(0.014f, 0.09f, 0.09f), Vector3.zero, dark);
            B(r, "RocketFinR", new Vector3(0.052f, 0.13f, 0.5f), new Vector3(0.014f, 0.09f, 0.09f), Vector3.zero, dark);
            B(r, "RocketFinT", new Vector3(0f, 0.19f, 0.5f), new Vector3(0.09f, 0.014f, 0.09f), Vector3.zero, dark);
            B(r, "RocketFinB", new Vector3(0f, 0.07f, 0.5f), new Vector3(0.09f, 0.014f, 0.09f), Vector3.zero, dark);
            S(r, "WarheadBase", new Vector3(0f, 0.13f, 0.675f), 0.13f, metal);
            B(r, "WarheadCone", new Vector3(0f, 0.13f, 0.735f), new Vector3(0.1f, 0.1f, 0.1f), new Vector3(45f, 0f, 0f), metal);
            S(r, "WarheadTip", new Vector3(0f, 0.13f, 0.785f), 0.055f, accent);
            CZ(r, "WarheadBand", new Vector3(0f, 0.13f, 0.705f), 0.135f, 0.022f, accent);
            S(r, "Fuse", new Vector3(0f, 0.13f, 0.805f), 0.032f, brass);
            // Прицел: откидная рамка и мушка.
            B(r, "SightBaseRear", new Vector3(0f, 0.225f, 0.08f), new Vector3(0.04f, 0.03f, 0.05f), Vector3.zero, dark);
            B(r, "RearSightL", new Vector3(-0.019f, 0.278f, 0.08f), new Vector3(0.012f, 0.086f, 0.018f), Vector3.zero, dark);
            B(r, "RearSightR", new Vector3(0.019f, 0.278f, 0.08f), new Vector3(0.012f, 0.086f, 0.018f), Vector3.zero, dark);
            S(r, "RearSightDotL", new Vector3(-0.019f, 0.3f, 0.071f), 0.008f, accent);
            S(r, "RearSightDotR", new Vector3(0.019f, 0.3f, 0.071f), 0.008f, accent);
            B(r, "FrontSightBase", new Vector3(0f, 0.205f, 0.4f), new Vector3(0.036f, 0.04f, 0.04f), Vector3.zero, dark);
            B(r, "FrontSightPost", new Vector3(0f, 0.25f, 0.4f), new Vector3(0.014f, 0.07f, 0.02f), Vector3.zero, dark);
            S(r, "FrontSightDot", new Vector3(0f, 0.283f, 0.392f), 0.012f, accent);
            // Пистолетная рукоять и спуск.
            B(r, "Grip", new Vector3(0f, 0.015f, 0.02f), new Vector3(0.056f, 0.17f, 0.075f), new Vector3(12f, 0f, 0f), wood);
            B(r, "GripPanelL", new Vector3(-0.031f, 0.015f, 0.02f), new Vector3(0.008f, 0.12f, 0.05f), new Vector3(12f, 0f, 0f), wood);
            B(r, "GripCap", new Vector3(0f, -0.068f, 0.038f), new Vector3(0.06f, 0.018f, 0.08f), new Vector3(12f, 0f, 0f), dark);
            B(r, "TriggerGuardFront", new Vector3(0f, 0.045f, 0.105f), new Vector3(0.016f, 0.055f, 0.014f), Vector3.zero, dark);
            B(r, "TriggerGuardBottom", new Vector3(0f, 0.02f, 0.08f), new Vector3(0.016f, 0.014f, 0.08f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, 0.05f, 0.08f), new Vector3(0.012f, 0.036f, 0.012f), new Vector3(-16f, 0f, 0f), dark);
            B(r, "GripRib", new Vector3(0f, 0.0f, -0.02f), new Vector3(0.04f, 0.06f, 0.02f), Vector3.zero, accent);
            // Оптический прицел-труба сбоку (декоративный).
            CZ(r, "ScopeTube", new Vector3(-0.075f, 0.2f, 0.16f), 0.042f, 0.22f, dark);
            CZ(r, "ScopeLensFront", new Vector3(-0.075f, 0.2f, 0.275f), 0.052f, 0.03f, lens);
            CZ(r, "ScopeLensRear", new Vector3(-0.075f, 0.2f, 0.048f), 0.048f, 0.02f, glass);
            B(r, "ScopeBracket", new Vector3(-0.055f, 0.16f, 0.16f), new Vector3(0.04f, 0.03f, 0.08f), Vector3.zero, dark);
        }

        private static void BuildMinigun(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass, Material cavity)
        {
            // Миниган M134: моторный блок, пакет из шести стволов и вращающийся кожух.
            B(r, "MotorHousing", new Vector3(0f, 0.12f, 0.02f), new Vector3(0.2f, 0.22f, 0.3f), Vector3.zero, metal);
            B(r, "MotorRear", new Vector3(0f, 0.12f, -0.16f), new Vector3(0.17f, 0.18f, 0.1f), Vector3.zero, dark);
            B(r, "MotorTop", new Vector3(0f, 0.235f, 0.02f), new Vector3(0.14f, 0.035f, 0.24f), Vector3.zero, dark);
            B(r, "MotorVentL", new Vector3(-0.103f, 0.13f, 0.02f), new Vector3(0.012f, 0.11f, 0.16f), Vector3.zero, dark);
            B(r, "MotorVentR", new Vector3(0.103f, 0.13f, 0.02f), new Vector3(0.012f, 0.11f, 0.16f), Vector3.zero, dark);
            for (int i = 0; i < 4; i++)
                CZ(r, "MotorRib" + i, new Vector3(0f, 0.13f, -0.1f + i * 0.075f), 0.215f, 0.018f, accent);
            // Вращающийся блок стволов.
            CZ(r, "RotorHub", new Vector3(0f, 0.13f, 0.19f), 0.13f, 0.07f, dark);
            CZ(r, "RotorShaft", new Vector3(0f, 0.13f, 0.56f), 0.048f, 0.7f, dark);
            for (int i = 0; i < 6; i++)
            {
                float ang = i * 60f;
                float rad = ang * Mathf.Deg2Rad;
                Vector3 p = new Vector3(Mathf.Sin(rad) * 0.07f, 0.13f + Mathf.Cos(rad) * 0.07f, 0.62f);
                CZ(r, "Barrel" + i, p, 0.034f, 0.7f, metal);
                CZ(r, "BarrelCollar" + i, new Vector3(p.x, p.y, 0.32f), 0.046f, 0.04f, dark);
                CZ(r, "MuzzleTip" + i, p + new Vector3(0f, 0f, 0.34f), 0.04f, 0.035f, dark);
                CZ(r, "Bore" + i, p + new Vector3(0f, 0f, 0.365f), 0.018f, 0.012f, cavity);
            }
            CZ(r, "MidClamp", new Vector3(0f, 0.13f, 0.44f), 0.2f, 0.045f, dark);
            CZ(r, "MidClampAccent", new Vector3(0f, 0.13f, 0.44f), 0.215f, 0.014f, accent);
            CZ(r, "FrontClamp", new Vector3(0f, 0.13f, 0.9f), 0.19f, 0.045f, dark);
            for (int i = 0; i < 6; i++)
            {
                float ang = (i * 60f + 30f) * Mathf.Deg2Rad;
                Vector3 p = new Vector3(Mathf.Sin(ang) * 0.085f, 0.13f + Mathf.Cos(ang) * 0.085f, 0.9f);
                S(r, "ClampBolt" + i, p, 0.034f, brass);
            }
            // Кожух-ограждение в передней части.
            B(r, "GuardTop", new Vector3(0f, 0.255f, 0.68f), new Vector3(0.035f, 0.022f, 0.3f), Vector3.zero, poly);
            B(r, "GuardL", new Vector3(-0.115f, 0.17f, 0.68f), new Vector3(0.022f, 0.16f, 0.3f), Vector3.zero, poly);
            B(r, "GuardR", new Vector3(0.115f, 0.17f, 0.68f), new Vector3(0.022f, 0.16f, 0.3f), Vector3.zero, poly);
            B(r, "GuardBraceA", new Vector3(0f, 0.25f, 0.55f), new Vector3(0.15f, 0.02f, 0.035f), Vector3.zero, dark);
            B(r, "GuardBraceB", new Vector3(0f, 0.25f, 0.81f), new Vector3(0.15f, 0.02f, 0.035f), Vector3.zero, dark);
            // Рукоятки-«рога» и гашетка.
            B(r, "SpadeGripL", new Vector3(-0.13f, 0.02f, -0.22f), new Vector3(0.05f, 0.15f, 0.075f), new Vector3(14f, 0f, 6f), poly);
            B(r, "SpadeGripR", new Vector3(0.13f, 0.02f, -0.22f), new Vector3(0.05f, 0.15f, 0.075f), new Vector3(14f, 0f, -6f), poly);
            B(r, "SpadeBridge", new Vector3(0f, 0.065f, -0.24f), new Vector3(0.31f, 0.035f, 0.05f), Vector3.zero, dark);
            B(r, "SpadeTrigger", new Vector3(0f, 0.03f, -0.17f), new Vector3(0.03f, 0.07f, 0.03f), Vector3.zero, brass);
            B(r, "BatteryBox", new Vector3(0f, -0.045f, -0.07f), new Vector3(0.15f, 0.1f, 0.2f), Vector3.zero, dark);
            B(r, "BatteryStripe", new Vector3(0f, -0.045f, 0.035f), new Vector3(0.13f, 0.05f, 0.01f), Vector3.zero, accent);
            // Рукоять для переноски и прицельная планка.
            B(r, "CarryHandlePostF", new Vector3(0f, 0.28f, 0.08f), new Vector3(0.03f, 0.07f, 0.03f), Vector3.zero, dark);
            B(r, "CarryHandlePostR", new Vector3(0f, 0.28f, -0.06f), new Vector3(0.03f, 0.07f, 0.03f), Vector3.zero, dark);
            B(r, "CarryHandleBar", new Vector3(0f, 0.315f, 0.01f), new Vector3(0.036f, 0.03f, 0.19f), Vector3.zero, dark);
            B(r, "RearSightL", new Vector3(-0.022f, 0.295f, -0.11f), new Vector3(0.014f, 0.04f, 0.025f), Vector3.zero, dark);
            B(r, "RearSightR", new Vector3(0.022f, 0.295f, -0.11f), new Vector3(0.014f, 0.04f, 0.025f), Vector3.zero, dark);
            B(r, "FrontSight", new Vector3(0f, 0.3f, 0.82f), new Vector3(0.018f, 0.045f, 0.025f), Vector3.zero, dark);
            B(r, "FrontSightBase", new Vector3(0f, 0.265f, 0.82f), new Vector3(0.06f, 0.03f, 0.035f), Vector3.zero, dark);
            S(r, "AmmoFeed", new Vector3(-0.115f, 0.19f, 0.02f), 0.07f, brass);
            B(r, "AmmoChute", new Vector3(-0.13f, 0.12f, -0.06f), new Vector3(0.05f, 0.12f, 0.08f), new Vector3(0f, 0f, -18f), poly);
        }

        private static void BuildBarrett(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass, Material lens, Material glass, Material reticle, Material cavity)
        {
            // M82A1: длинный ствол с массивным двухкамерным тормозом и коробчатый ресивер.
            B(r, "Receiver", new Vector3(0f, 0.085f, 0.0f), new Vector3(0.095f, 0.14f, 0.52f), Vector3.zero, metal);
            B(r, "ReceiverTop", new Vector3(0f, 0.16f, 0.0f), new Vector3(0.07f, 0.022f, 0.46f), Vector3.zero, dark);
            B(r, "ReceiverSideL", new Vector3(-0.051f, 0.09f, 0.0f), new Vector3(0.01f, 0.08f, 0.4f), Vector3.zero, dark);
            B(r, "ReceiverSideR", new Vector3(0.051f, 0.09f, 0.0f), new Vector3(0.01f, 0.08f, 0.4f), Vector3.zero, dark);
            B(r, "EjectPort", new Vector3(0.052f, 0.105f, 0.06f), new Vector3(0.008f, 0.045f, 0.15f), Vector3.zero, dark);
            CX(r, "ChargingHandle", new Vector3(0.068f, 0.105f, 0.14f), 0.024f, 0.05f, dark);
            B(r, "BoltCarrier", new Vector3(-0.054f, 0.105f, 0.06f), new Vector3(0.012f, 0.04f, 0.12f), Vector3.zero, accent);
            // Heavy barrel.
            CZ(r, "BarrelRear", new Vector3(0f, 0.1f, 0.42f), 0.052f, 0.36f, metal);
            CZ(r, "BarrelFluteA", new Vector3(0f, 0.1f, 0.42f), 0.06f, 0.03f, dark);
            CZ(r, "BarrelFluteB", new Vector3(0f, 0.1f, 0.55f), 0.06f, 0.03f, dark);
            // Массивный дульный тормоз.
            B(r, "BrakeBody", new Vector3(0f, 0.1f, 0.74f), new Vector3(0.12f, 0.085f, 0.24f), Vector3.zero, dark);
            B(r, "BrakeTopFin", new Vector3(0f, 0.15f, 0.74f), new Vector3(0.05f, 0.025f, 0.22f), Vector3.zero, metal);
            for (int i = 0; i < 3; i++)
            {
                B(r, "BrakePortL" + i, new Vector3(-0.062f, 0.1f, 0.67f + i * 0.065f), new Vector3(0.008f, 0.035f, 0.04f), Vector3.zero, cavity);
                B(r, "BrakePortR" + i, new Vector3(0.062f, 0.1f, 0.67f + i * 0.065f), new Vector3(0.008f, 0.035f, 0.04f), Vector3.zero, cavity);
            }
            CZ(r, "Muzzle", new Vector3(0f, 0.1f, 0.855f), 0.07f, 0.03f, metal);
            CZ(r, "MuzzleBore", new Vector3(0f, 0.1f, 0.873f), 0.046f, 0.008f, cavity);
            // Сошки в сложенном положении под стволом.
            CZ(r, "BipodMount", new Vector3(0f, 0.055f, 0.62f), 0.05f, 0.05f, dark);
            B(r, "BipodLegL", new Vector3(-0.045f, 0.035f, 0.54f), new Vector3(0.022f, 0.026f, 0.26f), new Vector3(0f, 8f, 0f), dark);
            B(r, "BipodLegR", new Vector3(0.045f, 0.035f, 0.54f), new Vector3(0.022f, 0.026f, 0.26f), new Vector3(0f, -8f, 0f), dark);
            B(r, "BipodFootL", new Vector3(-0.062f, 0.03f, 0.4f), new Vector3(0.035f, 0.035f, 0.035f), Vector3.zero, dark);
            B(r, "BipodFootR", new Vector3(0.062f, 0.03f, 0.4f), new Vector3(0.035f, 0.035f, 0.035f), Vector3.zero, dark);
            // Приклад с щекой и упором.
            B(r, "Stock", new Vector3(0f, 0.07f, -0.38f), new Vector3(0.075f, 0.13f, 0.28f), Vector3.zero, poly);
            B(r, "StockCheek", new Vector3(0f, 0.135f, -0.38f), new Vector3(0.065f, 0.04f, 0.22f), Vector3.zero, dark);
            B(r, "StockButt", new Vector3(0f, 0.06f, -0.535f), new Vector3(0.085f, 0.19f, 0.045f), Vector3.zero, dark);
            B(r, "StockButtPad", new Vector3(0f, 0.06f, -0.565f), new Vector3(0.082f, 0.185f, 0.02f), Vector3.zero, poly);
            B(r, "StockCutout", new Vector3(0f, 0.02f, -0.38f), new Vector3(0.08f, 0.04f, 0.16f), Vector3.zero, dark);
            B(r, "StockMonopod", new Vector3(0f, -0.025f, -0.46f), new Vector3(0.03f, 0.06f, 0.04f), Vector3.zero, dark);
            B(r, "ReceiverGrip", new Vector3(0f, -0.01f, -0.1f), new Vector3(0.07f, 0.06f, 0.12f), Vector3.zero, poly);
            // Пистолетная рукоять и спуск.
            B(r, "Grip", new Vector3(0f, -0.11f, -0.13f), new Vector3(0.065f, 0.19f, 0.085f), new Vector3(16f, 0f, 0f), poly);
            for (int i = 0; i < 4; i++)
                B(r, "GripRib" + i, new Vector3(0f, -0.06f - i * 0.038f, -0.105f - i * 0.011f), new Vector3(0.069f, 0.012f, 0.091f), new Vector3(16f, 0f, 0f), dark);
            B(r, "GripCap", new Vector3(0f, -0.205f, -0.163f), new Vector3(0.07f, 0.018f, 0.092f), new Vector3(16f, 0f, 0f), dark);
            B(r, "GuardFront", new Vector3(0f, -0.055f, -0.035f), new Vector3(0.018f, 0.06f, 0.015f), Vector3.zero, dark);
            B(r, "GuardBottom", new Vector3(0f, -0.083f, -0.08f), new Vector3(0.018f, 0.014f, 0.1f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.052f, -0.08f), new Vector3(0.013f, 0.042f, 0.013f), new Vector3(-16f, 0f, 0f), brass);
            // Коробчатый магазин на 10 патронов .50 BMG.
            B(r, "Mag", new Vector3(0f, -0.085f, 0.15f), new Vector3(0.065f, 0.2f, 0.115f), new Vector3(4f, 0f, 0f), dark);
            B(r, "MagRib", new Vector3(0f, -0.085f, 0.21f), new Vector3(0.03f, 0.14f, 0.008f), Vector3.zero, accent);
            B(r, "MagBase", new Vector3(0f, -0.192f, 0.158f), new Vector3(0.074f, 0.022f, 0.128f), new Vector3(4f, 0f, 0f), metal);
            // Огромный оптический прицел: полая труба, прозрачные линзы, открытая ось X=0.
            B(r, "ScopeMountFront", new Vector3(0f, 0.17f, 0.12f), new Vector3(0.045f, 0.03f, 0.055f), Vector3.zero, dark);
            B(r, "ScopeMountRear", new Vector3(0f, 0.17f, -0.11f), new Vector3(0.045f, 0.03f, 0.055f), Vector3.zero, dark);
            HollowTube(r, "ScopeTube", 0f, 0.235f, 0.02f, 0.062f, 0.4f, 0.012f, dark);
            HollowTube(r, "ScopeObjective", 0f, 0.235f, 0.28f, 0.095f, 0.1f, 0.016f, metal);
            HollowTube(r, "ScopeObjectiveRing", 0f, 0.235f, 0.33f, 0.105f, 0.025f, 0.014f, dark);
            CZ(r, "ScopeObjectiveLens", new Vector3(0f, 0.235f, 0.335f), 0.086f, 0.01f, lens);
            HollowTube(r, "ScopeEyepiece", 0f, 0.235f, -0.22f, 0.085f, 0.095f, 0.015f, dark);
            HollowTube(r, "ScopeEyepieceRing", 0f, 0.235f, -0.272f, 0.092f, 0.022f, 0.014f, accent);
            CZ(r, "ScopeEyeGlass", new Vector3(0f, 0.235f, -0.276f), 0.072f, 0.01f, glass);
            B(r, "ScopeTurretTop", new Vector3(0f, 0.3f, 0.02f), new Vector3(0.036f, 0.036f, 0.036f), Vector3.zero, dark);
            B(r, "ScopeTurretTopCap", new Vector3(0f, 0.325f, 0.02f), new Vector3(0.04f, 0.014f, 0.04f), Vector3.zero, accent);
            CX(r, "ScopeTurretSide", new Vector3(0.065f, 0.235f, 0.02f), 0.036f, 0.036f, dark);
            CX(r, "ScopeParallax", new Vector3(-0.065f, 0.235f, 0.02f), 0.036f, 0.036f, dark);
            // Подсветка сетки в окуляре.
            B(r, "ReticleCrossH", new Vector3(0f, 0.235f, -0.268f), new Vector3(0.04f, 0.003f, 0.003f), Vector3.zero, reticle);
            B(r, "ReticleCrossV", new Vector3(0f, 0.235f, -0.268f), new Vector3(0.003f, 0.04f, 0.003f), Vector3.zero, reticle);
            // Резервная мушка.
            B(r, "FrontSight", new Vector3(0f, 0.155f, 0.48f), new Vector3(0.016f, 0.03f, 0.02f), Vector3.zero, dark);
        }

        private static void BuildPlasma(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass, Material glass, Material lens, Material reticle, Material cavity)
        {
            // «Гелиос»: плазменная винтовка с катушками Теслы, светящейся камерой и трёхлучевым эмиттером.
            B(r, "Spine", new Vector3(0f, 0.085f, 0.04f), new Vector3(0.075f, 0.085f, 0.5f), Vector3.zero, poly);
            B(r, "SpineTop", new Vector3(0f, 0.135f, 0.08f), new Vector3(0.05f, 0.03f, 0.38f), Vector3.zero, metal);
            B(r, "SpineLower", new Vector3(0f, 0.028f, 0.03f), new Vector3(0.066f, 0.045f, 0.36f), Vector3.zero, dark);
            // Светящиеся энергетические ячейки.
            for (int i = 0; i < 3; i++)
            {
                B(r, "CellL" + i, new Vector3(-0.041f, 0.085f, 0.02f + i * 0.085f), new Vector3(0.012f, 0.045f, 0.06f), Vector3.zero, glass);
                B(r, "CellR" + i, new Vector3(0.041f, 0.085f, 0.02f + i * 0.085f), new Vector3(0.012f, 0.045f, 0.06f), Vector3.zero, glass);
                CZ(r, "CellCore" + i, new Vector3(0f, 0.085f, 0.02f + i * 0.085f), 0.07f, 0.028f, accent);
            }
            // Катушки ускорителя вокруг ствола-направляющей.
            CZ(r, "Rail", new Vector3(0f, 0.085f, 0.45f), 0.045f, 0.56f, dark);
            for (int i = 0; i < 5; i++)
            {
                float z = 0.29f + i * 0.075f;
                CZ(r, "Coil" + i, new Vector3(0f, 0.085f, z), 0.105f - i * 0.006f, 0.036f, metal);
                CZ(r, "CoilGlow" + i, new Vector3(0f, 0.085f, z + 0.024f), 0.072f, 0.012f, accent);
                B(r, "CoilFinL" + i, new Vector3(-0.056f, 0.085f, z), new Vector3(0.016f, 0.05f, 0.026f), Vector3.zero, poly);
                B(r, "CoilFinR" + i, new Vector3(0.056f, 0.085f, z), new Vector3(0.016f, 0.05f, 0.026f), Vector3.zero, poly);
            }
            // Трёхлучевой эмиттер.
            CZ(r, "EmitterHub", new Vector3(0f, 0.085f, 0.68f), 0.095f, 0.09f, dark);
            CZ(r, "EmitterHubGlow", new Vector3(0f, 0.085f, 0.728f), 0.085f, 0.012f, accent);
            for (int i = 0; i < 3; i++)
            {
                float ang = (i * 120f + 90f) * Mathf.Deg2Rad;
                float x = Mathf.Cos(ang) * 0.04f;
                float y = 0.085f + Mathf.Sin(ang) * 0.04f;
                B(r, "Prong" + i, new Vector3(x, y, 0.79f), new Vector3(0.024f, 0.024f, 0.16f), Vector3.zero, metal);
                B(r, "ProngTip" + i, new Vector3(x * 0.9f, 0.085f + (y - 0.085f) * 0.9f, 0.875f), new Vector3(0.018f, 0.018f, 0.05f), Vector3.zero, accent);
            }
            S(r, "PlasmaCore", new Vector3(0f, 0.085f, 0.75f), 0.052f, lens);
            S(r, "PlasmaCoreOuter", new Vector3(0f, 0.085f, 0.735f), 0.075f, accent);
            // Приклад с плечевым упором и вырезом.
            B(r, "Stock", new Vector3(0f, 0.075f, -0.34f), new Vector3(0.056f, 0.1f, 0.28f), Vector3.zero, poly);
            B(r, "StockCheek", new Vector3(0f, 0.13f, -0.34f), new Vector3(0.05f, 0.032f, 0.22f), Vector3.zero, dark);
            B(r, "StockButt", new Vector3(0f, 0.065f, -0.495f), new Vector3(0.07f, 0.165f, 0.04f), Vector3.zero, metal);
            B(r, "StockButtGlow", new Vector3(0f, 0.065f, -0.52f), new Vector3(0.04f, 0.11f, 0.014f), Vector3.zero, accent);
            B(r, "StockStrut", new Vector3(0f, 0.02f, -0.24f), new Vector3(0.03f, 0.03f, 0.2f), new Vector3(-8f, 0f, 0f), dark);
            // Рукоять, спуск, магазин-батарея.
            B(r, "Grip", new Vector3(0f, -0.055f, -0.08f), new Vector3(0.056f, 0.17f, 0.08f), new Vector3(18f, 0f, 0f), poly);
            B(r, "GripGlow", new Vector3(0f, -0.06f, -0.045f), new Vector3(0.03f, 0.09f, 0.012f), new Vector3(18f, 0f, 0f), accent);
            B(r, "GripCap", new Vector3(0f, -0.138f, -0.105f), new Vector3(0.06f, 0.018f, 0.086f), new Vector3(18f, 0f, 0f), dark);
            B(r, "GuardFront", new Vector3(0f, -0.005f, 0.01f), new Vector3(0.016f, 0.06f, 0.014f), Vector3.zero, dark);
            B(r, "GuardBottom", new Vector3(0f, -0.033f, -0.035f), new Vector3(0.016f, 0.014f, 0.095f), Vector3.zero, dark);
            B(r, "Trigger", new Vector3(0f, -0.002f, -0.035f), new Vector3(0.012f, 0.04f, 0.012f), new Vector3(-16f, 0f, 0f), accent);
            B(r, "BatteryMag", new Vector3(0f, -0.05f, 0.115f), new Vector3(0.056f, 0.16f, 0.1f), new Vector3(6f, 0f, 0f), dark);
            B(r, "BatteryWindow", new Vector3(0f, -0.055f, 0.168f), new Vector3(0.03f, 0.1f, 0.008f), new Vector3(6f, 0f, 0f), accent);
            for (int i = 0; i < 3; i++)
                B(r, "BatteryNotch" + i, new Vector3(0f, -0.01f - i * 0.04f, 0.173f), new Vector3(0.04f, 0.008f, 0.01f), new Vector3(6f, 0f, 0f), metal);
            B(r, "BatteryBase", new Vector3(0f, -0.13f, 0.132f), new Vector3(0.064f, 0.02f, 0.11f), new Vector3(6f, 0f, 0f), metal);
            // Оптика с голографической сеткой.
            B(r, "OpticMount", new Vector3(0f, 0.16f, 0.04f), new Vector3(0.046f, 0.04f, 0.16f), Vector3.zero, dark);
            B(r, "OpticBase", new Vector3(0f, 0.195f, 0.04f), new Vector3(0.056f, 0.014f, 0.12f), Vector3.zero, dark);
            B(r, "OpticTop", new Vector3(0f, 0.262f, 0.04f), new Vector3(0.056f, 0.014f, 0.12f), Vector3.zero, dark);
            B(r, "OpticL", new Vector3(-0.024f, 0.228f, 0.04f), new Vector3(0.01f, 0.06f, 0.12f), Vector3.zero, dark);
            B(r, "OpticR", new Vector3(0.024f, 0.228f, 0.04f), new Vector3(0.01f, 0.06f, 0.12f), Vector3.zero, dark);
            B(r, "OpticGlass", new Vector3(0f, 0.228f, 0.098f), new Vector3(0.038f, 0.046f, 0.006f), Vector3.zero, glass);
            B(r, "ReticleH", new Vector3(0f, 0.228f, 0.094f), new Vector3(0.03f, 0.004f, 0.004f), Vector3.zero, reticle);
            B(r, "ReticleV", new Vector3(0f, 0.228f, 0.094f), new Vector3(0.004f, 0.03f, 0.004f), Vector3.zero, reticle);
            S(r, "ReticleDot", new Vector3(0f, 0.228f, 0.089f), 0.008f, reticle);
            B(r, "SideVentL", new Vector3(-0.039f, 0.085f, 0.4f), new Vector3(0.006f, 0.024f, 0.12f), Vector3.zero, glass);
            B(r, "SideVentR", new Vector3(0.039f, 0.085f, 0.4f), new Vector3(0.006f, 0.024f, 0.12f), Vector3.zero, glass);
        }

        private static void BuildChainsaw(Transform r, Material metal, Material dark, Material poly, Material wood, Material accent, Material brass, Material edge)
        {
            // Бензопила «Мясник»: моторный кожух, рукоятки и длинная шина с зубчатой цепью.
            B(r, "EngineBlock", new Vector3(0f, 0.13f, 0.06f), new Vector3(0.2f, 0.2f, 0.3f), Vector3.zero, poly);
            B(r, "EngineTop", new Vector3(0f, 0.245f, 0.06f), new Vector3(0.17f, 0.045f, 0.26f), Vector3.zero, metal);
            B(r, "EngineSideL", new Vector3(-0.104f, 0.13f, 0.06f), new Vector3(0.014f, 0.14f, 0.24f), Vector3.zero, accent);
            B(r, "EngineSideR", new Vector3(0.104f, 0.13f, 0.06f), new Vector3(0.014f, 0.14f, 0.24f), Vector3.zero, accent);
            for (int i = 0; i < 5; i++)
            {
                B(r, "CoolingFinL" + i, new Vector3(-0.112f, 0.13f, -0.02f + i * 0.04f), new Vector3(0.012f, 0.1f, 0.016f), Vector3.zero, dark);
                B(r, "CoolingFinR" + i, new Vector3(0.112f, 0.13f, -0.02f + i * 0.04f), new Vector3(0.012f, 0.1f, 0.016f), Vector3.zero, dark);
            }
            B(r, "StarterCover", new Vector3(-0.11f, 0.13f, -0.05f), new Vector3(0.04f, 0.15f, 0.15f), Vector3.zero, dark);
            CZ(r, "StarterRope", new Vector3(-0.14f, 0.13f, -0.05f), 0.03f, 0.03f, brass);
            // Верхняя рукоятка и задняя скоба.
            B(r, "TopHandlePostFront", new Vector3(0f, 0.3f, 0.17f), new Vector3(0.03f, 0.07f, 0.035f), Vector3.zero, dark);
            B(r, "TopHandlePostRear", new Vector3(0f, 0.3f, -0.04f), new Vector3(0.03f, 0.07f, 0.035f), Vector3.zero, dark);
            B(r, "TopHandle", new Vector3(0f, 0.335f, 0.065f), new Vector3(0.036f, 0.03f, 0.25f), Vector3.zero, dark);
            B(r, "RearHandleTop", new Vector3(0f, 0.275f, -0.17f), new Vector3(0.035f, 0.03f, 0.24f), Vector3.zero, dark);
            B(r, "RearHandlePost", new Vector3(0f, 0.21f, -0.28f), new Vector3(0.035f, 0.15f, 0.03f), Vector3.zero, dark);
            B(r, "RearHandleGrip", new Vector3(0f, 0.22f, -0.22f), new Vector3(0.044f, 0.07f, 0.1f), Vector3.zero, poly);
            // Топливный бак и крышка.
            B(r, "FuelTank", new Vector3(0f, 0.055f, 0.09f), new Vector3(0.17f, 0.1f, 0.2f), Vector3.zero, dark);
            B(r, "FuelCap", new Vector3(0f, 0.115f, 0.14f), new Vector3(0.05f, 0.025f, 0.05f), Vector3.zero, accent);
            B(r, "FuelWindow", new Vector3(0.088f, 0.06f, 0.09f), new Vector3(0.012f, 0.04f, 0.07f), Vector3.zero, brass);
            // Шина и цепь.
            var bar = new GameObject("GuideBarPivot").transform;
            bar.SetParent(r, false);
            bar.localPosition = new Vector3(0f, 0.115f, 0.22f);
            bar.localRotation = Quaternion.Euler(0f, 0f, 0f);
            B(bar, "GuideBar", new Vector3(0f, 0f, 0.34f), new Vector3(0.038f, 0.115f, 0.68f), Vector3.zero, metal);
            B(bar, "GuideBarTip", new Vector3(0f, 0f, 0.71f), new Vector3(0.036f, 0.085f, 0.1f), new Vector3(0f, 0f, 0f), dark);
            S(bar, "GuideBarNose", new Vector3(0f, 0f, 0.725f), 0.13f, metal);
            B(bar, "GuideBarGroove", new Vector3(0f, 0f, 0.34f), new Vector3(0.042f, 0.03f, 0.64f), Vector3.zero, dark);
            B(bar, "GuideBarStripe", new Vector3(0f, 0f, 0.34f), new Vector3(0.044f, 0.016f, 0.42f), Vector3.zero, accent);
            // Цепь: зубья по верхней и нижней кромке + звенья.
            for (int i = 0; i < 15; i++)
            {
                B(bar, "ChainTopTooth" + i, new Vector3(0f, 0.068f, 0.04f + i * 0.045f), new Vector3(0.05f, 0.024f, 0.026f), new Vector3(0f, 0f, 38f), edge);
                B(bar, "ChainBottomTooth" + i, new Vector3(0f, -0.068f, 0.04f + i * 0.045f), new Vector3(0.05f, 0.024f, 0.026f), new Vector3(0f, 0f, -38f), edge);
                B(bar, "ChainTopLink" + i, new Vector3(0f, 0.062f, 0.06f + i * 0.045f), new Vector3(0.046f, 0.014f, 0.02f), Vector3.zero, dark);
                B(bar, "ChainBottomLink" + i, new Vector3(0f, -0.062f, 0.06f + i * 0.045f), new Vector3(0.046f, 0.014f, 0.02f), Vector3.zero, dark);
            }
            for (int i = 0; i < 5; i++)
            {
                float ang = (i * 60f - 60f) * Mathf.Deg2Rad;
                Vector3 p = new Vector3(0f, Mathf.Sin(ang) * 0.054f, 0.725f + Mathf.Cos(ang) * 0.054f);
                B(bar, "ChainNoseTooth" + i, p, new Vector3(0.048f, 0.024f, 0.026f), new Vector3(ang * Mathf.Rad2Deg, 0f, 30f), edge);
            }
            // Заклёпки и натяжитель.
            CZ(bar, "Sprocket", new Vector3(0f, 0f, 0.04f), 0.125f, 0.03f, dark);
            CZ(bar, "GuideBarBolt", new Vector3(0f, 0f, 0.52f), 0.05f, 0.045f, brass);
            CZ(bar, "GuideBarBolt2", new Vector3(0f, 0f, 0.22f), 0.035f, 0.045f, brass);
            CZ(bar, "Tensioner", new Vector3(0.02f, 0.0f, 0.14f), 0.025f, 0.045f, accent);
        }

        // ------------------------------------------------------------------
        //  Модификации на модели оружия
        // ------------------------------------------------------------------

        private static float OpticCenterY(string id, int tier)
        {
            float baseH = SightHeight(id);
            if (tier <= 0) return baseH;
            if (tier <= 2) return baseH + 0.022f;
            return baseH + 0.05f + 0.004f * Mathf.Min(tier, 8);
        }

        /// <summary>Высота прицельной линии с учётом установленной оптики (для точного ADS).</summary>
        public static float EffectiveSightHeight(string id, int[] mods)
        {
            int optic = mods != null && mods.Length > (int)ModCategory.Optic ? mods[(int)ModCategory.Optic] : 0;
            return OpticCenterY(id, optic);
        }

        private static float BuildAttachments(Transform r, WeaponDef def, int[] mods, Material metal, Material dark,
            Material poly, Material accent, Material lens, Material glass, Material dotRed, Material brass)
        {
            if (mods == null || def == null || def.kind == WeaponKind.Melee) return 0f;

            float my = MuzzleHeight(def.id);
            float mz = MuzzleDistance(def.id);
            float ext = 0f;
            bool compact = IsCompact(def.id);
            bool huge = IsHuge(def.id);
            int max = WeaponMods.MaxTier;

            // --- Дуло: удлинение ствола и дульный тормоз ---
            int tMuzzle = mods.Length > (int)ModCategory.Muzzle ? Mathf.Clamp(mods[(int)ModCategory.Muzzle], 0, max) : 0;
            if (tMuzzle > 0)
            {
                float len = 0.07f + 0.018f * tMuzzle;
                float dia = 0.055f + 0.0035f * tMuzzle;
                CZ(r, "ModBarrel", new Vector3(0f, my, mz + len * 0.45f), dia * 0.72f, len * 1.15f, metal);
                CZ(r, "ModMuzzleBrake", new Vector3(0f, my, mz + len + 0.025f), dia, 0.07f + 0.005f * tMuzzle, dark);
                for (int i = 0; i < 3; i++)
                    B(r, "ModBrakePort" + i, new Vector3(0f, my, mz + len + 0.004f + i * 0.028f),
                        new Vector3(dia * 1.35f, 0.013f, 0.013f), Vector3.zero, accent);
                ext = len + 0.05f;
            }

            // --- Глушитель: заметная труба на дуле, с кольцами и вентиляцией у старших моделей ---
            int tSupp = mods.Length > (int)ModCategory.Suppressor ? Mathf.Clamp(mods[(int)ModCategory.Suppressor], 0, max) : 0;
            if (tSupp > 0)
            {
                float len = 0.17f + 0.03f * tSupp;
                float dia = 0.058f + 0.0035f * tSupp;
                float z0 = mz + ext - 0.01f;
                CZ(r, "ModSuppressor", new Vector3(0f, my, z0 + len * 0.5f), dia, len, dark);
                CZ(r, "ModSuppRing", new Vector3(0f, my, z0 + 0.014f), dia + 0.008f, 0.024f, accent);
                CZ(r, "ModSuppCap", new Vector3(0f, my, z0 + len - 0.012f), dia * 0.72f, 0.03f, metal);
                if (tSupp >= 5)
                {
                    for (int i = 0; i < 3; i++)
                        CZ(r, "ModSuppVent" + i, new Vector3(0f, my, z0 + len * (0.28f + 0.17f * i)), dia + 0.005f, 0.012f, metal);
                }
                ext += len;
            }

            // --- Оптика: от мини-коллиматора до длинной трубы с линзами ---
            int tOptic = mods.Length > (int)ModCategory.Optic ? Mathf.Clamp(mods[(int)ModCategory.Optic], 0, max) : 0;
            if (tOptic > 0)
            {
                float oy = OpticCenterY(def.id, tOptic);
                float oz = def.category == "pistol" ? 0.05f : (def.category == "smg" ? 0.07f : 0.1f);
                if (tOptic <= 2)
                {
                    if (IsScoped(def.id))
                    {
                        // На оружии с заводской оптикой младшие прицелы — яркая волоконная мушка у дула.
                        float fy = SightHeight(def.id) - 0.03f;
                        float fz = mz - 0.14f;
                        B(r, "ModFiberBase", new Vector3(0f, fy, fz), new Vector3(0.034f, 0.024f, 0.06f), Vector3.zero, dark);
                        S(r, "ModFiberDot", new Vector3(0f, fy + 0.016f, fz), 0.017f, dotRed);
                    }
                    else
                    {
                        float rad = 0.03f + 0.006f * tOptic;
                        B(r, "ModDotBase", new Vector3(0f, oy - rad - 0.012f, oz), new Vector3(0.06f, 0.024f, 0.1f), Vector3.zero, dark);
                        HollowTube(r, "ModDotTube", 0f, oy, oz, rad, 0.085f, 0.009f, dark);
                        S(r, "ModDotLens", new Vector3(0f, oy, oz + 0.045f), rad * 1.35f, glass);
                        S(r, "ModDotReticle", new Vector3(0f, oy, oz + 0.048f), 0.012f, dotRed);
                    }
                }
                else
                {
                    float rad = 0.042f + 0.0035f * Mathf.Min(tOptic, 9);
                    float len = 0.17f + 0.018f * tOptic;
                    HollowTube(r, "ModScopeTube", 0f, oy, oz, rad, len, 0.012f, dark);
                    CZ(r, "ModScopeObjective", new Vector3(0f, oy, oz + len * 0.5f), rad * 2.35f, 0.035f, metal);
                    CZ(r, "ModScopeEyepiece", new Vector3(0f, oy, oz - len * 0.5f), rad * 2.0f, 0.03f, metal);
                    S(r, "ModScopeLensFront", new Vector3(0f, oy, oz + len * 0.5f + 0.012f), rad * 1.85f, lens);
                    S(r, "ModScopeLensBack", new Vector3(0f, oy, oz - len * 0.5f - 0.012f), rad * 1.6f, glass);
                    CY(r, "ModScopeTurret", new Vector3(0f, oy + rad + 0.012f, oz), 0.034f, 0.05f, accent);
                    B(r, "ModScopeMountFront", new Vector3(0f, oy - rad - 0.025f, oz + len * 0.28f), new Vector3(0.045f, 0.06f, 0.045f), Vector3.zero, dark);
                    B(r, "ModScopeMountRear", new Vector3(0f, oy - rad - 0.025f, oz - len * 0.28f), new Vector3(0.045f, 0.06f, 0.045f), Vector3.zero, dark);
                    if (tOptic >= 8)
                        CZ(r, "ModScopeSunshade", new Vector3(0f, oy, oz + len * 0.5f + 0.07f), rad * 2.25f, 0.09f, dark);
                }
            }

            // --- Магазин: короб больше и заметнее с каждым уровнем ---
            int tMag = mods.Length > (int)ModCategory.Magazine ? Mathf.Clamp(mods[(int)ModCategory.Magazine], 0, max) : 0;
            if (tMag > 0)
            {
                float len = 0.09f + 0.013f * tMag;
                float depth = 0.085f + 0.006f * tMag;
                float mzPos = compact ? 0.0f : 0.05f;
                B(r, "ModMagazine", new Vector3(0f, -0.02f - len * 0.5f, mzPos),
                    new Vector3(0.055f + 0.003f * tMag, len, depth + 0.018f * tMag), Vector3.zero, dark);
                B(r, "ModMagBase", new Vector3(0f, -0.02f - len, mzPos),
                    new Vector3(0.062f + 0.003f * tMag, 0.022f, depth + 0.018f * tMag + 0.014f), Vector3.zero, accent);
            }

            // --- Приклад: накладка, затыльник и гребень ---
            int tStock = mods.Length > (int)ModCategory.Stock ? Mathf.Clamp(mods[(int)ModCategory.Stock], 0, max) : 0;
            if (tStock > 0)
            {
                float zRear = compact ? -0.16f : (huge ? -0.5f : -0.34f);
                float len = 0.14f + 0.022f * tStock;
                float h = 0.13f + 0.01f * tStock;
                B(r, "ModStock", new Vector3(0f, 0.015f, zRear - len * 0.5f),
                    new Vector3(0.072f + 0.004f * tStock, h, len), Vector3.zero, poly);
                B(r, "ModStockPad", new Vector3(0f, 0.008f, zRear - len - 0.012f),
                    new Vector3(0.084f + 0.004f * tStock, h + 0.035f, 0.032f), Vector3.zero, dark);
                B(r, "ModStockComb", new Vector3(0f, 0.015f + h * 0.5f + 0.02f, zRear - len * 0.5f),
                    new Vector3(0.058f, 0.04f + 0.004f * tStock, len * 0.62f), Vector3.zero, accent);
            }

            // --- УСМ: латунная ось и утолщённый спусковой механизм ---
            int tTrigger = mods.Length > (int)ModCategory.Trigger ? Mathf.Clamp(mods[(int)ModCategory.Trigger], 0, max) : 0;
            if (tTrigger > 0)
            {
                B(r, "ModTrigger", new Vector3(0f, -0.02f, -0.02f),
                    new Vector3(0.06f + 0.002f * tTrigger, 0.035f, 0.06f + 0.004f * tTrigger), Vector3.zero, accent);
                S(r, "ModTriggerPin", new Vector3(0.036f, 0.012f, -0.02f), 0.022f + 0.0015f * tTrigger, brass);
            }

            return ext;
        }

        // ------------------------------------------------------------------
        //  Примитивы и метаданные прицеливания
        // ------------------------------------------------------------------

        private static void B(Transform r, string name, Vector3 pos, Vector3 scale, Vector3 euler, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(r, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(euler);
            go.transform.localScale = scale;
            Object.Destroy(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private static void CZ(Transform r, string name, Vector3 pos, float diameter, float length, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(r, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            go.transform.localScale = new Vector3(diameter, length * 0.5f, diameter);
            Object.Destroy(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private static void CX(Transform r, string name, Vector3 pos, float diameter, float length, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(r, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            go.transform.localScale = new Vector3(diameter, length * 0.5f, diameter);
            Object.Destroy(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private static void CY(Transform r, string name, Vector3 pos, float diameter, float length, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(r, false);
            go.transform.localPosition = pos;
            go.transform.localScale = new Vector3(diameter, length * 0.5f, diameter);
            Object.Destroy(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private static void S(Transform r, string name, Vector3 pos, float diameter, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            go.transform.SetParent(r, false);
            go.transform.localPosition = pos;
            go.transform.localScale = Vector3.one * diameter;
            Object.Destroy(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().sharedMaterial = mat;
        }

        // Полая труба прицела из четырёх тонких стенок: ось X=0 остаётся полностью открытой для взгляда.
        private static void HollowTube(Transform r, string name, float x, float y, float zCenter, float radius, float length, float wall, Material mat)
        {
            float off = radius - wall * 0.5f;
            B(r, name + "Top", new Vector3(x, y + off, zCenter), new Vector3(radius * 2f, wall, length), Vector3.zero, mat);
            B(r, name + "Bottom", new Vector3(x, y - off, zCenter), new Vector3(radius * 2f, wall, length), Vector3.zero, mat);
            B(r, name + "Left", new Vector3(x - off, y, zCenter), new Vector3(wall, radius * 2f, length), Vector3.zero, mat);
            B(r, name + "Right", new Vector3(x + off, y, zCenter), new Vector3(wall, radius * 2f, length), Vector3.zero, mat);
        }

        private static void Line(Transform r, string name, Vector3 a, Vector3 b, float thickness, Material mat)
        {
            Vector3 delta = b - a;
            float length = delta.magnitude;
            if (length < 0.0001f) return;
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(r, false);
            go.transform.localPosition = (a + b) * 0.5f;
            go.transform.localRotation = Quaternion.LookRotation(delta.normalized, Vector3.up);
            go.transform.localScale = new Vector3(thickness, thickness, length);
            Object.Destroy(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().sharedMaterial = mat;
        }

        public static bool CanAim(WeaponDef def)
        {
            return def != null && def.kind != WeaponKind.Melee;
        }

        public static bool IsCompact(string id)
        {
            switch (id)
            {
                case "pistol":
                case "deagle":
                case "m1911":
                case "revolver":
                case "sawedoff":
                case "mac10":
                case "glock18":
                    return true;
                default:
                    return false;
            }
        }

        public static bool IsHuge(string id)
        {
            switch (id)
            {
                case "lmg":
                case "minigun":
                case "barrett":
                case "rpg":
                    return true;
                default:
                    return false;
            }
        }

        public static bool IsScoped(string id)
        {
            return id == "sniper" || id == "railgun" || id == "crossbow" ||
                   id == "asval" || id == "barrett" || id == "plasma";
        }

        public static float CenterZ(string id)
        {
            switch (id)
            {
                case "machete": return 0.22f;
                case "crowbar": return 0.25f;
                case "katana": return 0.3f;
                case "fireaxe": return 0.28f;
                case "chainsaw": return 0.34f;
                case "pistol": return 0.08f;
                case "m1911": return 0.08f;
                case "revolver": return 0.14f;
                case "glock18": return 0.07f;
                case "deagle": return 0.12f;
                case "sawedoff": return 0.16f;
                case "smg": return 0.14f;
                case "mp5": return 0.14f;
                case "mac10": return 0.08f;
                case "uzi": return 0.06f;
                case "ump45": return 0.14f;
                case "p90": return 0.12f;
                case "shotgun": return 0.26f;
                case "benelli": return 0.32f;
                case "aa12": return 0.24f;
                case "spas": return 0.3f;
                case "ak": return 0.26f;
                case "m4": return 0.26f;
                case "m1carbine": return 0.24f;
                case "sks": return 0.3f;
                case "winchester": return 0.34f;
                case "scar": return 0.3f;
                case "asval": return 0.3f;
                case "sniper": return 0.34f;
                case "lmg": return 0.3f;
                case "minigun": return 0.38f;
                case "barrett": return 0.38f;
                case "crossbow": return 0.18f;
                case "gl": return 0.22f;
                case "rpg": return 0.15f;
                case "railgun": return 0.34f;
                case "plasma": return 0.3f;
                default: return 0.2f;
            }
        }

        public static float SightHeight(string id)
        {
            switch (id)
            {
                case "crowbar": return 0.16f;
                case "pistol": return 0.123f;
                case "m1911": return 0.134f;
                case "revolver": return 0.161f;
                case "glock18": return 0.132f;
                case "deagle": return 0.145f;
                case "sawedoff": return 0.133f;
                case "smg": return 0.172f;
                case "mp5": return 0.158f;
                case "mac10": return 0.171f;
                case "uzi": return 0.155f;
                case "ump45": return 0.172f;
                case "p90": return 0.202f;
                case "shotgun": return 0.116f;
                case "benelli": return 0.182f;
                case "aa12": return 0.172f;
                case "spas": return 0.155f;
                case "ak": return 0.149f;
                case "m4": return 0.172f;
                case "m1carbine": return 0.165f;
                case "sks": return 0.17f;
                case "winchester": return 0.152f;
                case "scar": return 0.211f;
                case "asval": return 0.188f;
                case "sniper": return 0.185f;
                case "lmg": return 0.16f;
                case "minigun": return 0.3f;
                case "barrett": return 0.235f;
                case "crossbow": return 0.178f;
                case "gl": return 0.18f;
                case "rpg": return 0.29f;
                case "railgun": return 0.186f;
                case "plasma": return 0.228f;
                case "katana": return 0.16f;
                case "fireaxe": return 0.18f;
                case "chainsaw": return 0.18f;
                default: return 0.12f;
            }
        }

        public static float AdsDistance(string id)
        {
            // Дистанция выноса оружия к камере в ADS: модель не «прилипает» к линзе,
            // прицельные приспособления остаются читаемыми и не загораживают обзор.
            switch (id)
            {
                case "pistol": return 0.46f;
                case "m1911": return 0.46f;
                case "revolver": return 0.48f;
                case "glock18": return 0.45f;
                case "deagle": return 0.5f;
                case "sawedoff": return 0.5f;
                case "smg": return 0.56f;
                case "mp5": return 0.58f;
                case "mac10": return 0.5f;
                case "uzi": return 0.5f;
                case "ump45": return 0.58f;
                case "p90": return 0.58f;
                case "shotgun": return 0.62f;
                case "benelli": return 0.6f;
                case "aa12": return 0.6f;
                case "spas": return 0.6f;
                case "ak": return 0.6f;
                case "m4": return 0.62f;
                case "m1carbine": return 0.58f;
                case "sks": return 0.58f;
                case "winchester": return 0.58f;
                case "scar": return 0.62f;
                case "asval": return 0.62f;
                case "sniper": return 0.66f;
                case "lmg": return 0.65f;
                case "minigun": return 0.72f;
                case "barrett": return 0.72f;
                case "crossbow": return 0.62f;
                case "gl": return 0.58f;
                case "rpg": return 0.68f;
                case "railgun": return 0.66f;
                case "plasma": return 0.64f;
                case "katana": return 0.22f;
                case "fireaxe": return 0.22f;
                case "chainsaw": return 0.24f;
                default: return 0.58f;
            }
        }

        public static float AdsFov(string id)
        {
            switch (id)
            {
                case "pistol": return 60f;
                case "m1911": return 60f;
                case "revolver": return 58f;
                case "glock18": return 60f;
                case "deagle": return 58f;
                case "sawedoff": return 62f;
                case "smg": return 55f;
                case "mp5": return 54f;
                case "mac10": return 58f;
                case "uzi": return 60f;
                case "ump45": return 55f;
                case "p90": return 54f;
                case "shotgun": return 62f;
                case "benelli": return 60f;
                case "aa12": return 58f;
                case "spas": return 60f;
                case "ak": return 56f;
                case "m4": return 54f;
                case "m1carbine": return 48f;
                case "sks": return 40f;
                case "winchester": return 38f;
                case "scar": return 50f;
                case "asval": return 34f;
                case "sniper": return 26f;
                case "lmg": return 52f;
                case "minigun": return 50f;
                case "barrett": return 20f;
                case "crossbow": return 42f;
                case "gl": return 58f;
                case "rpg": return 42f;
                case "railgun": return 34f;
                case "plasma": return 40f;
                default: return 60f;
            }
        }

        public static float AdsSensitivity(string id)
        {
            switch (id)
            {
                case "pistol": return 0.78f;
                case "m1911": return 0.76f;
                case "revolver": return 0.68f;
                case "glock18": return 0.72f;
                case "deagle": return 0.74f;
                case "sawedoff": return 0.82f;
                case "smg": return 0.68f;
                case "mp5": return 0.62f;
                case "mac10": return 0.65f;
                case "uzi": return 0.74f;
                case "ump45": return 0.62f;
                case "p90": return 0.6f;
                case "shotgun": return 0.85f;
                case "benelli": return 0.8f;
                case "aa12": return 0.78f;
                case "spas": return 0.85f;
                case "ak": return 0.66f;
                case "m4": return 0.64f;
                case "m1carbine": return 0.45f;
                case "sks": return 0.38f;
                case "winchester": return 0.34f;
                case "scar": return 0.58f;
                case "asval": return 0.3f;
                case "sniper": return 0.22f;
                case "lmg": return 0.6f;
                case "minigun": return 0.55f;
                case "barrett": return 0.18f;
                case "crossbow": return 0.55f;
                case "gl": return 0.75f;
                case "rpg": return 0.5f;
                case "railgun": return 0.3f;
                case "plasma": return 0.38f;
                default: return 0.75f;
            }
        }

        public static float MuzzleHeight(string id)
        {
            switch (id)
            {
                case "machete": return 0.14f;
                case "crowbar": return 0.14f;
                case "katana": return 0.14f;
                case "fireaxe": return 0.2f;
                case "chainsaw": return 0.115f;
                case "pistol": return 0.065f;
                case "m1911": return 0.068f;
                case "revolver": return 0.08f;
                case "glock18": return 0.07f;
                case "deagle": return 0.072f;
                case "sawedoff": return 0.082f;
                case "smg": return 0.055f;
                case "mp5": return 0.068f;
                case "mac10": return 0.078f;
                case "uzi": return 0.06f;
                case "ump45": return 0.07f;
                case "p90": return 0.072f;
                case "shotgun": return 0.085f;
                case "benelli": return 0.09f;
                case "aa12": return 0.085f;
                case "spas": return 0.085f;
                case "ak": return 0.055f;
                case "m4": return 0.06f;
                case "m1carbine": return 0.082f;
                case "sks": return 0.078f;
                case "winchester": return 0.082f;
                case "scar": return 0.075f;
                case "asval": return 0.072f;
                case "sniper": return 0.06f;
                case "lmg": return 0.06f;
                case "minigun": return 0.13f;
                case "barrett": return 0.1f;
                case "crossbow": return 0.113f;
                case "gl": return 0.085f;
                case "rpg": return 0.13f;
                case "railgun": return 0.06f;
                case "plasma": return 0.085f;
                default: return 0.06f;
            }
        }

        public static float MuzzleDistance(string id)
        {
            switch (id)
            {
                case "machete": return 0.68f;
                case "crowbar": return 0.7f;
                case "katana": return 0.95f;
                case "fireaxe": return 0.84f;
                case "chainsaw": return 0.95f;
                case "pistol": return 0.3f;
                case "m1911": return 0.3f;
                case "revolver": return 0.47f;
                case "glock18": return 0.285f;
                case "deagle": return 0.45f;
                case "sawedoff": return 0.51f;
                case "smg": return 0.64f;
                case "mp5": return 0.6f;
                case "mac10": return 0.365f;
                case "uzi": return 0.37f;
                case "ump45": return 0.62f;
                case "p90": return 0.6f;
                case "shotgun": return 0.93f;
                case "benelli": return 0.93f;
                case "aa12": return 0.72f;
                case "spas": return 1.11f;
                case "ak": return 0.98f;
                case "m4": return 0.96f;
                case "m1carbine": return 0.63f;
                case "sks": return 0.73f;
                case "winchester": return 0.92f;
                case "scar": return 0.82f;
                case "asval": return 0.74f;
                case "sniper": return 1.22f;
                case "lmg": return 1.16f;
                case "minigun": return 1.02f;
                case "barrett": return 0.89f;
                case "crossbow": return 0.72f;
                case "gl": return 0.7f;
                case "rpg": return 0.83f;
                case "railgun": return 1.17f;
                case "plasma": return 0.9f;
                default: return 0.6f;
            }
        }
    }
}
