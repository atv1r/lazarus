using UnityEngine;

namespace Lazarus
{
    /// <summary>Процедурные модели оружия из примитивов: у каждого ствола свой узнаваемый силуэт.</summary>
    public static class WeaponModelFactory
    {
        public static Transform Build(WeaponDef def, Transform parent, MaterialLibrary m)
        {
            var root = new GameObject("WeaponModel").transform;
            root.SetParent(parent, false);

            Material metal = m.GunMetal;
            Material poly = m.GunPolymer;
            Material wood = m.GunWood;
            Material accent = m.Colored(WeaponDatabase.RarityColor(def.rarity));

            switch (def.id)
            {
                case "machete":
                    B(root, "Blade", new Vector3(0f, 0.12f, 0.34f), new Vector3(0.03f, 0.14f, 0.62f), Vector3.zero, metal);
                    B(root, "Spine", new Vector3(0f, 0.185f, 0.34f), new Vector3(0.038f, 0.025f, 0.6f), Vector3.zero, poly);
                    B(root, "Guard", new Vector3(0f, 0.03f, 0.03f), new Vector3(0.18f, 0.035f, 0.05f), Vector3.zero, metal);
                    B(root, "Handle", new Vector3(0f, -0.02f, -0.14f), new Vector3(0.07f, 0.11f, 0.26f), Vector3.zero, wood);
                    B(root, "Wrap", new Vector3(0f, -0.02f, -0.2f), new Vector3(0.078f, 0.118f, 0.05f), Vector3.zero, accent);
                    break;

                case "pistol":
                    B(root, "Slide", new Vector3(0f, 0.055f, 0.12f), new Vector3(0.07f, 0.085f, 0.27f), Vector3.zero, metal);
                    CZ(root, "Barrel", new Vector3(0f, 0.055f, 0.29f), 0.035f, 0.08f, poly);
                    B(root, "Frame", new Vector3(0f, 0f, 0.08f), new Vector3(0.065f, 0.045f, 0.2f), Vector3.zero, poly);
                    B(root, "Grip", new Vector3(0f, -0.105f, -0.025f), new Vector3(0.07f, 0.21f, 0.105f), new Vector3(18f, 0f, 0f), poly);
                    B(root, "Guard", new Vector3(0f, -0.035f, 0.065f), new Vector3(0.045f, 0.075f, 0.025f), Vector3.zero, metal);
                    B(root, "Sight", new Vector3(0f, 0.105f, 0.225f), new Vector3(0.015f, 0.02f, 0.025f), Vector3.zero, accent);
                    break;

                case "deagle":
                    B(root, "Slide", new Vector3(0f, 0.06f, 0.14f), new Vector3(0.085f, 0.105f, 0.34f), Vector3.zero, metal);
                    B(root, "Stripe", new Vector3(0f, 0.105f, 0.14f), new Vector3(0.088f, 0.014f, 0.28f), Vector3.zero, accent);
                    CZ(root, "Barrel", new Vector3(0f, 0.06f, 0.34f), 0.045f, 0.1f, poly);
                    B(root, "Frame", new Vector3(0f, -0.005f, 0.09f), new Vector3(0.08f, 0.05f, 0.24f), Vector3.zero, poly);
                    B(root, "Grip", new Vector3(0f, -0.12f, -0.03f), new Vector3(0.08f, 0.23f, 0.12f), new Vector3(18f, 0f, 0f), poly);
                    B(root, "Guard", new Vector3(0f, -0.04f, 0.075f), new Vector3(0.05f, 0.08f, 0.025f), Vector3.zero, metal);
                    B(root, "Sight", new Vector3(0f, 0.12f, 0.28f), new Vector3(0.018f, 0.022f, 0.03f), Vector3.zero, accent);
                    break;

                case "smg":
                    B(root, "Body", new Vector3(0f, 0.03f, 0.06f), new Vector3(0.1f, 0.16f, 0.5f), Vector3.zero, poly);
                    B(root, "Upper", new Vector3(0f, 0.105f, 0.06f), new Vector3(0.085f, 0.04f, 0.46f), Vector3.zero, metal);
                    CZ(root, "Barrel", new Vector3(0f, 0.06f, 0.42f), 0.04f, 0.22f, metal);
                    CZ(root, "Muzzle", new Vector3(0f, 0.06f, 0.55f), 0.055f, 0.07f, accent);
                    B(root, "Stock", new Vector3(0f, 0.04f, -0.33f), new Vector3(0.075f, 0.13f, 0.28f), Vector3.zero, poly);
                    B(root, "Butt", new Vector3(0f, -0.01f, -0.47f), new Vector3(0.085f, 0.2f, 0.05f), Vector3.zero, poly);
                    B(root, "Grip", new Vector3(0f, -0.11f, -0.02f), new Vector3(0.07f, 0.2f, 0.09f), new Vector3(16f, 0f, 0f), poly);
                    B(root, "Mag", new Vector3(0f, -0.17f, 0.05f), new Vector3(0.065f, 0.28f, 0.11f), new Vector3(-10f, 0f, 0f), metal);
                    B(root, "Sight", new Vector3(0f, 0.14f, -0.02f), new Vector3(0.04f, 0.035f, 0.14f), Vector3.zero, metal);
                    break;

                case "uzi":
                    B(root, "Body", new Vector3(0f, 0.03f, 0.06f), new Vector3(0.11f, 0.18f, 0.36f), Vector3.zero, metal);
                    CZ(root, "Barrel", new Vector3(0f, 0.06f, 0.28f), 0.04f, 0.1f, poly);
                    B(root, "GripMag", new Vector3(0f, -0.16f, 0f), new Vector3(0.075f, 0.32f, 0.1f), new Vector3(4f, 0f, 0f), poly);
                    B(root, "TopStrip", new Vector3(0f, 0.135f, 0.05f), new Vector3(0.08f, 0.025f, 0.3f), Vector3.zero, accent);
                    B(root, "StockArm", new Vector3(-0.065f, 0.04f, -0.16f), new Vector3(0.02f, 0.03f, 0.3f), Vector3.zero, metal);
                    B(root, "StockBar", new Vector3(0f, 0.04f, -0.3f), new Vector3(0.15f, 0.03f, 0.03f), Vector3.zero, metal);
                    B(root, "Sight", new Vector3(0f, 0.165f, 0.08f), new Vector3(0.025f, 0.035f, 0.035f), Vector3.zero, metal);
                    break;

                case "shotgun":
                    B(root, "Receiver", new Vector3(0f, 0.03f, 0.05f), new Vector3(0.09f, 0.13f, 0.34f), Vector3.zero, metal);
                    CZ(root, "Barrel", new Vector3(0f, 0.075f, 0.56f), 0.045f, 0.76f, metal);
                    CZ(root, "Tube", new Vector3(0f, 0.015f, 0.48f), 0.042f, 0.62f, poly);
                    B(root, "Pump", new Vector3(0f, 0.01f, 0.34f), new Vector3(0.085f, 0.085f, 0.26f), Vector3.zero, wood);
                    B(root, "Stock", new Vector3(0f, -0.045f, -0.37f), new Vector3(0.075f, 0.15f, 0.36f), new Vector3(-10f, 0f, 0f), wood);
                    B(root, "Grip", new Vector3(0f, -0.06f, -0.09f), new Vector3(0.065f, 0.14f, 0.08f), new Vector3(20f, 0f, 0f), wood);
                    S(root, "Bead", new Vector3(0f, 0.105f, 0.88f), 0.03f, accent);
                    break;

                case "spas":
                    B(root, "Receiver", new Vector3(0f, 0.03f, 0.05f), new Vector3(0.105f, 0.18f, 0.42f), Vector3.zero, poly);
                    CZ(root, "Barrel", new Vector3(0f, 0.085f, 0.55f), 0.05f, 0.72f, metal);
                    B(root, "Shroud", new Vector3(0f, 0.085f, 0.42f), new Vector3(0.075f, 0.075f, 0.3f), Vector3.zero, metal);
                    CZ(root, "Tube", new Vector3(0f, 0.015f, 0.5f), 0.045f, 0.58f, poly);
                    B(root, "Pump", new Vector3(0f, 0.01f, 0.34f), new Vector3(0.095f, 0.095f, 0.28f), Vector3.zero, poly);
                    B(root, "Rail", new Vector3(0f, 0.17f, 0.2f), new Vector3(0.035f, 0.025f, 0.42f), Vector3.zero, accent);
                    B(root, "Stock", new Vector3(0f, -0.02f, -0.33f), new Vector3(0.07f, 0.13f, 0.34f), Vector3.zero, poly);
                    B(root, "Grip", new Vector3(0f, -0.2f, -0.07f), new Vector3(0.065f, 0.14f, 0.08f), new Vector3(20f, 0f, 0f), poly);
                    break;

                case "ak":
                    B(root, "Receiver", new Vector3(0f, 0.03f, 0.04f), new Vector3(0.09f, 0.14f, 0.44f), Vector3.zero, metal);
                    B(root, "DustCover", new Vector3(0f, 0.115f, 0.08f), new Vector3(0.075f, 0.04f, 0.32f), Vector3.zero, metal);
                    B(root, "Stock", new Vector3(0f, -0.03f, -0.34f), new Vector3(0.075f, 0.16f, 0.38f), new Vector3(-8f, 0f, 0f), wood);
                    B(root, "Grip", new Vector3(0f, -0.12f, -0.07f), new Vector3(0.065f, 0.17f, 0.085f), new Vector3(20f, 0f, 0f), wood);
                    B(root, "Handguard", new Vector3(0f, 0.03f, 0.38f), new Vector3(0.085f, 0.1f, 0.3f), Vector3.zero, wood);
                    CZ(root, "GasTube", new Vector3(0f, 0.105f, 0.38f), 0.035f, 0.28f, metal);
                    CZ(root, "Barrel", new Vector3(0f, 0.045f, 0.68f), 0.035f, 0.56f, metal);
                    B(root, "FrontSight", new Vector3(0f, 0.095f, 0.82f), new Vector3(0.025f, 0.1f, 0.03f), Vector3.zero, metal);
                    CZ(root, "Rod", new Vector3(0f, 0.005f, 0.7f), 0.015f, 0.5f, metal);
                    B(root, "MagTop", new Vector3(0f, -0.14f, 0.13f), new Vector3(0.07f, 0.24f, 0.11f), new Vector3(15f, 0f, 0f), metal);
                    B(root, "MagBottom", new Vector3(0f, -0.31f, 0.18f), new Vector3(0.07f, 0.2f, 0.11f), new Vector3(35f, 0f, 0f), metal);
                    CZ(root, "Muzzle", new Vector3(0f, 0.045f, 0.97f), 0.045f, 0.06f, accent);
                    break;

                case "m4":
                    B(root, "Upper", new Vector3(0f, 0.09f, 0.05f), new Vector3(0.085f, 0.09f, 0.46f), Vector3.zero, metal);
                    B(root, "Lower", new Vector3(0f, 0.02f, 0.02f), new Vector3(0.08f, 0.08f, 0.34f), Vector3.zero, poly);
                    B(root, "Stock", new Vector3(0f, 0.03f, -0.34f), new Vector3(0.075f, 0.14f, 0.3f), Vector3.zero, poly);
                    B(root, "ButtPad", new Vector3(0f, 0f, -0.5f), new Vector3(0.085f, 0.2f, 0.045f), Vector3.zero, poly);
                    CZ(root, "BufferTube", new Vector3(0f, 0.07f, -0.27f), 0.045f, 0.18f, metal);
                    B(root, "Grip", new Vector3(0f, -0.1f, -0.09f), new Vector3(0.06f, 0.17f, 0.08f), new Vector3(20f, 0f, 0f), poly);
                    B(root, "Mag", new Vector3(0f, -0.13f, 0.08f), new Vector3(0.065f, 0.25f, 0.105f), new Vector3(-12f, 0f, 0f), metal);
                    CZ(root, "Handguard", new Vector3(0f, 0.08f, 0.42f), 0.085f, 0.36f, poly);
                    CZ(root, "Barrel", new Vector3(0f, 0.08f, 0.72f), 0.035f, 0.42f, metal);
                    B(root, "FrontSight", new Vector3(0f, 0.125f, 0.72f), new Vector3(0.03f, 0.09f, 0.04f), Vector3.zero, metal);
                    B(root, "CarryHandle", new Vector3(0f, 0.17f, 0.06f), new Vector3(0.035f, 0.045f, 0.24f), Vector3.zero, metal);
                    B(root, "RearSight", new Vector3(0f, 0.17f, -0.08f), new Vector3(0.05f, 0.06f, 0.04f), Vector3.zero, metal);
                    CZ(root, "Muzzle", new Vector3(0f, 0.08f, 0.95f), 0.05f, 0.08f, accent);
                    break;

                case "sniper":
                    B(root, "Stock", new Vector3(0f, -0.03f, -0.34f), new Vector3(0.075f, 0.16f, 0.46f), new Vector3(-6f, 0f, 0f), wood);
                    B(root, "Body", new Vector3(0f, 0.02f, 0.05f), new Vector3(0.08f, 0.12f, 0.5f), Vector3.zero, metal);
                    CZ(root, "Barrel", new Vector3(0f, 0.045f, 0.68f), 0.035f, 0.78f, metal);
                    CZ(root, "Muzzle", new Vector3(0f, 0.045f, 1.08f), 0.055f, 0.1f, metal);
                    CZ(root, "Scope", new Vector3(0f, 0.16f, 0.08f), 0.07f, 0.36f, metal);
                    CZ(root, "ScopeRing", new Vector3(0f, 0.16f, 0f), 0.078f, 0.03f, accent);
                    S(root, "LensFront", new Vector3(0f, 0.16f, 0.27f), 0.085f, Game.Materials.GlowCyan);
                    S(root, "LensRear", new Vector3(0f, 0.16f, -0.11f), 0.075f, Game.Materials.GlowCyan);
                    B(root, "MountFront", new Vector3(0f, 0.115f, 0.16f), new Vector3(0.03f, 0.07f, 0.04f), Vector3.zero, metal);
                    B(root, "MountRear", new Vector3(0f, 0.115f, 0f), new Vector3(0.03f, 0.07f, 0.04f), Vector3.zero, metal);
                    B(root, "BipodL", new Vector3(-0.08f, -0.04f, 0.62f), new Vector3(0.025f, 0.22f, 0.03f), new Vector3(0f, 0f, 25f), metal);
                    B(root, "BipodR", new Vector3(0.08f, -0.04f, 0.62f), new Vector3(0.025f, 0.22f, 0.03f), new Vector3(0f, 0f, -25f), metal);
                    B(root, "Mag", new Vector3(0f, -0.09f, 0.06f), new Vector3(0.06f, 0.12f, 0.12f), Vector3.zero, metal);
                    break;

                case "lmg":
                    B(root, "Receiver", new Vector3(0f, 0.04f, 0.04f), new Vector3(0.14f, 0.2f, 0.52f), Vector3.zero, metal);
                    CZ(root, "Barrel", new Vector3(0f, 0.07f, 0.62f), 0.055f, 0.76f, metal);
                    B(root, "Shroud", new Vector3(0f, 0.07f, 0.5f), new Vector3(0.11f, 0.11f, 0.28f), Vector3.zero, poly);
                    CZ(root, "Muzzle", new Vector3(0f, 0.07f, 1.03f), 0.08f, 0.1f, accent);
                    B(root, "Stock", new Vector3(0f, 0f, -0.36f), new Vector3(0.09f, 0.17f, 0.34f), Vector3.zero, poly);
                    B(root, "Butt", new Vector3(0f, -0.02f, -0.55f), new Vector3(0.1f, 0.22f, 0.06f), Vector3.zero, poly);
                    B(root, "Grip", new Vector3(0f, -0.12f, -0.09f), new Vector3(0.07f, 0.2f, 0.09f), new Vector3(18f, 0f, 0f), poly);
                    B(root, "AmmoBox", new Vector3(-0.16f, -0.1f, 0.06f), new Vector3(0.17f, 0.24f, 0.3f), Vector3.zero, accent);
                    B(root, "Belt", new Vector3(-0.08f, -0.02f, 0.08f), new Vector3(0.07f, 0.05f, 0.14f), new Vector3(0f, 0f, 20f), Game.Materials.Brass);
                    B(root, "Handle", new Vector3(0f, 0.18f, 0.34f), new Vector3(0.04f, 0.04f, 0.26f), Vector3.zero, poly);
                    B(root, "BipodL", new Vector3(-0.1f, -0.06f, 0.7f), new Vector3(0.03f, 0.26f, 0.04f), new Vector3(0f, 0f, 25f), metal);
                    B(root, "BipodR", new Vector3(0.1f, -0.06f, 0.7f), new Vector3(0.03f, 0.26f, 0.04f), new Vector3(0f, 0f, -25f), metal);
                    B(root, "Sight", new Vector3(0f, 0.17f, -0.02f), new Vector3(0.04f, 0.05f, 0.16f), Vector3.zero, metal);
                    break;

                case "crossbow":
                    B(root, "Stock", new Vector3(0f, 0.02f, -0.12f), new Vector3(0.08f, 0.12f, 0.66f), Vector3.zero, wood);
                    B(root, "Rail", new Vector3(0f, 0.1f, 0.14f), new Vector3(0.045f, 0.035f, 0.7f), Vector3.zero, metal);
                    B(root, "LimbL", new Vector3(-0.3f, 0.1f, 0.3f), new Vector3(0.56f, 0.045f, 0.06f), new Vector3(0f, 25f, 0f), metal);
                    B(root, "LimbR", new Vector3(0.3f, 0.1f, 0.3f), new Vector3(0.56f, 0.045f, 0.06f), new Vector3(0f, -25f, 0f), metal);
                    B(root, "String", new Vector3(0f, 0.1f, 0.16f), new Vector3(0.92f, 0.012f, 0.012f), Vector3.zero, accent);
                    B(root, "Stirrup", new Vector3(0f, 0.1f, 0.5f), new Vector3(0.18f, 0.03f, 0.04f), Vector3.zero, metal);
                    CZ(root, "Scope", new Vector3(0f, 0.2f, 0.12f), 0.055f, 0.26f, metal);
                    S(root, "Lens", new Vector3(0f, 0.2f, 0.25f), 0.055f, accent);
                    B(root, "Grip", new Vector3(0f, -0.08f, -0.12f), new Vector3(0.07f, 0.16f, 0.08f), new Vector3(15f, 0f, 0f), wood);
                    break;

                case "gl":
                    CZ(root, "Barrel", new Vector3(0f, 0.055f, 0.4f), 0.13f, 0.5f, metal);
                    CZ(root, "Ring", new Vector3(0f, 0.055f, 0.62f), 0.145f, 0.05f, accent);
                    B(root, "Cylinder", new Vector3(0f, 0.03f, 0.06f), new Vector3(0.13f, 0.16f, 0.2f), Vector3.zero, metal);
                    B(root, "Stock", new Vector3(0f, -0.03f, -0.32f), new Vector3(0.08f, 0.16f, 0.4f), new Vector3(-8f, 0f, 0f), wood);
                    B(root, "Grip", new Vector3(0f, -0.12f, -0.08f), new Vector3(0.065f, 0.17f, 0.085f), new Vector3(18f, 0f, 0f), poly);
                    B(root, "SightRear", new Vector3(0f, 0.16f, 0.06f), new Vector3(0.035f, 0.09f, 0.03f), Vector3.zero, metal);
                    B(root, "SightFront", new Vector3(0f, 0.15f, 0.5f), new Vector3(0.03f, 0.08f, 0.03f), Vector3.zero, metal);
                    B(root, "Foregrip", new Vector3(0f, -0.06f, 0.3f), new Vector3(0.065f, 0.14f, 0.08f), new Vector3(-10f, 0f, 0f), poly);
                    break;

                case "railgun":
                    B(root, "Body", new Vector3(0f, 0.04f, 0.02f), new Vector3(0.13f, 0.18f, 0.56f), Vector3.zero, poly);
                    B(root, "RailL", new Vector3(-0.05f, 0.09f, 0.62f), new Vector3(0.035f, 0.045f, 0.9f), Vector3.zero, accent);
                    B(root, "RailR", new Vector3(0.05f, 0.09f, 0.62f), new Vector3(0.035f, 0.045f, 0.9f), Vector3.zero, accent);
                    B(root, "Core", new Vector3(0f, 0.09f, 0.5f), new Vector3(0.045f, 0.06f, 0.7f), Vector3.zero, metal);
                    for (int i = 0; i < 4; i++)
                        CZ(root, "Coil" + i, new Vector3(0f, 0.09f, 0.28f + i * 0.14f), 0.15f, 0.06f, Game.Materials.GlowCyan);
                    B(root, "MuzzleCap", new Vector3(0f, 0.09f, 1.07f), new Vector3(0.16f, 0.14f, 0.06f), Vector3.zero, metal);
                    CZ(root, "Scope", new Vector3(0f, 0.22f, 0.08f), 0.075f, 0.3f, metal);
                    S(root, "Lens", new Vector3(0f, 0.22f, 0.24f), 0.08f, Game.Materials.GlowCyan);
                    B(root, "Stock", new Vector3(0f, -0.01f, -0.36f), new Vector3(0.09f, 0.16f, 0.36f), Vector3.zero, poly);
                    B(root, "Butt", new Vector3(0f, -0.03f, -0.56f), new Vector3(0.1f, 0.2f, 0.06f), Vector3.zero, metal);
                    B(root, "Grip", new Vector3(0f, -0.13f, -0.1f), new Vector3(0.065f, 0.18f, 0.085f), new Vector3(18f, 0f, 0f), poly);
                    B(root, "PanelL", new Vector3(-0.07f, 0.04f, 0.02f), new Vector3(0.015f, 0.1f, 0.36f), Vector3.zero, accent);
                    B(root, "PanelR", new Vector3(0.07f, 0.04f, 0.02f), new Vector3(0.015f, 0.1f, 0.36f), Vector3.zero, accent);
                    break;

                default:
                    B(root, "Body", new Vector3(0f, 0.03f, 0.05f), new Vector3(0.08f, 0.13f, 0.42f), Vector3.zero, poly);
                    CZ(root, "Barrel", new Vector3(0f, 0.05f, 0.5f), 0.035f, 0.55f, metal);
                    B(root, "Stock", new Vector3(0f, -0.02f, -0.3f), new Vector3(0.07f, 0.15f, 0.34f), new Vector3(-8f, 0f, 0f), wood);
                    B(root, "Mag", new Vector3(0f, -0.14f, 0.08f), new Vector3(0.06f, 0.22f, 0.1f), new Vector3(-10f, 0f, 0f), metal);
                    break;
            }

            var muzzle = new GameObject("Muzzle");
            muzzle.transform.SetParent(root, false);
            muzzle.transform.localPosition = new Vector3(0f, MuzzleHeight(def.id), MuzzleDistance(def.id));
            return root;
        }

        private static float MuzzleDistance(string id)
        {
            switch (id)
            {
                case "machete": return 0.66f;
                case "pistol": return 0.35f;
                case "deagle": return 0.41f;
                case "smg": return 0.6f;
                case "uzi": return 0.34f;
                case "shotgun": return 0.95f;
                case "spas": return 0.93f;
                case "ak": return 1.02f;
                case "m4": return 1.0f;
                case "sniper": return 1.14f;
                case "lmg": return 1.1f;
                case "crossbow": return 0.52f;
                case "gl": return 0.68f;
                case "railgun": return 1.12f;
                default: return 0.6f;
            }
        }

        private static float MuzzleHeight(string id)
        {
            switch (id)
            {
                case "uzi": return 0.06f;
                case "smg": return 0.06f;
                case "gl": return 0.055f;
                case "railgun": return 0.09f;
                case "crossbow": return 0.1f;
                case "machete": return 0.12f;
                default: return 0.06f;
            }
        }

        private static Transform Part(Transform parent, PrimitiveType type, Vector3 pos, Vector3 scale, Vector3 euler, Material mat)
        {
            var go = GameObject.CreatePrimitive(type);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.transform.localRotation = Quaternion.Euler(euler);
            go.GetComponent<Renderer>().material = mat;
            Object.Destroy(go.GetComponent<Collider>());
            return go.transform;
        }

        private static void B(Transform parent, string name, Vector3 pos, Vector3 scale, Vector3 euler, Material mat)
        {
            Part(parent, PrimitiveType.Cube, pos, scale, euler, mat).name = name;
        }

        private static void CZ(Transform parent, string name, Vector3 pos, float diameter, float length, Material mat)
        {
            Part(parent, PrimitiveType.Cylinder, pos, new Vector3(diameter, length * 0.5f, diameter), new Vector3(90f, 0f, 0f), mat).name = name;
        }

        private static void S(Transform parent, string name, Vector3 pos, float diameter, Material mat)
        {
            Part(parent, PrimitiveType.Sphere, pos, Vector3.one * diameter, Vector3.zero, mat).name = name;
        }
    }
}
