using UnityEngine;

namespace Lazarus
{
    // Обувь, низ и верх модели героя.
    public partial class PlayerRig
    {
        // =====================================================================
        //  Обувь
        // =====================================================================

        private void BuildShoes(CosmeticItem item)
        {
            Transform p = shoesRoot;
            Material main = Col(item.c1);
            Material second = Col(item.c2);
            Material accent = Col(item.c3);
            Material skin = Skin;
            int style = item.style;

            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 0.135f;
                switch (style)
                {
                    case 0: // кеды
                        Box(p, "Shoe", new Vector3(x, 0.075f, 0.04f), new Vector3(0.16f, 0.13f, 0.3f), main);
                        Box(p, "ShoeToe", new Vector3(x, 0.065f, 0.185f), new Vector3(0.15f, 0.1f, 0.11f), main);
                        Box(p, "ShoeSole", new Vector3(x, 0.02f, 0.05f), new Vector3(0.175f, 0.04f, 0.345f), second);
                        Box(p, "ShoeTongue", new Vector3(x, 0.15f, 0.07f), new Vector3(0.1f, 0.03f, 0.13f), second);
                        for (int l = 0; l < 3; l++)
                            Box(p, "Lace" + l, new Vector3(x, 0.135f + l * 0.026f, 0.15f - l * 0.03f), new Vector3(0.1f, 0.012f, 0.014f), accent);
                        break;

                    case 1: // армейские ботинки
                    case 7: // берцы
                        Box(p, "BootShaft", new Vector3(x, 0.25f, -0.01f), new Vector3(0.178f, 0.4f, 0.205f), main);
                        Box(p, "BootFoot", new Vector3(x, 0.08f, 0.05f), new Vector3(0.172f, 0.16f, 0.31f), main);
                        Box(p, "BootToe", new Vector3(x, 0.07f, 0.2f), new Vector3(0.165f, 0.13f, 0.1f), main);
                        Box(p, "BootSole", new Vector3(x, 0.028f, 0.05f), new Vector3(0.186f, 0.056f, 0.36f), second);
                        Box(p, "BootCuff", new Vector3(x, 0.435f, -0.01f), new Vector3(0.186f, 0.045f, 0.215f), second);
                        for (int l = 0; l < 4; l++)
                            Box(p, "Lace" + l, new Vector3(x, 0.13f + l * 0.075f, 0.115f), new Vector3(0.11f, 0.016f, 0.014f), style == 7 ? second : accent);
                        if (style == 7)
                        {
                            Box(p, "BuckleA", new Vector3(x, 0.2f, 0.105f), new Vector3(0.13f, 0.03f, 0.016f), accent);
                            Box(p, "BuckleB", new Vector3(x, 0.32f, 0.1f), new Vector3(0.13f, 0.03f, 0.016f), accent);
                        }
                        break;

                    case 2: // рабочие ботинки
                        Box(p, "BootShaft", new Vector3(x, 0.17f, 0f), new Vector3(0.172f, 0.26f, 0.195f), main);
                        Box(p, "BootFoot", new Vector3(x, 0.08f, 0.05f), new Vector3(0.172f, 0.16f, 0.31f), main);
                        Box(p, "BootToe", new Vector3(x, 0.075f, 0.21f), new Vector3(0.155f, 0.1f, 0.09f), accent);
                        Box(p, "BootSole", new Vector3(x, 0.028f, 0.05f), new Vector3(0.186f, 0.056f, 0.36f), second);
                        Box(p, "BootCuff", new Vector3(x, 0.305f, 0f), new Vector3(0.18f, 0.04f, 0.205f), second);
                        for (int l = 0; l < 3; l++)
                            Box(p, "Lace" + l, new Vector3(x, 0.14f + l * 0.055f, 0.12f), new Vector3(0.11f, 0.016f, 0.014f), second);
                        break;

                    case 3: // сандалии
                        Box(p, "SandalSole", new Vector3(x, 0.025f, 0.05f), new Vector3(0.17f, 0.05f, 0.34f), main);
                        Box(p, "FootSkin", new Vector3(x, 0.085f, 0.05f), new Vector3(0.128f, 0.105f, 0.275f), skin);
                        Box(p, "StrapToe", new Vector3(x, 0.12f, 0.16f), new Vector3(0.152f, 0.035f, 0.055f), second);
                        Box(p, "StrapMid", new Vector3(x, 0.135f, 0.07f), new Vector3(0.152f, 0.035f, 0.055f), second);
                        Box(p, "StrapAnkle", new Vector3(x, 0.175f, -0.015f), new Vector3(0.155f, 0.032f, 0.15f), second);
                        Box(p, "StrapBuckle", new Vector3(x + side * 0.075f, 0.175f, 0.0f), new Vector3(0.02f, 0.04f, 0.05f), accent);
                        break;

                    case 4: // туфли
                        Box(p, "DressShoe", new Vector3(x, 0.062f, 0.05f), new Vector3(0.15f, 0.115f, 0.31f), main);
                        Box(p, "DressToe", new Vector3(x, 0.055f, 0.2f), new Vector3(0.148f, 0.1f, 0.105f), main);
                        Box(p, "DressSole", new Vector3(x, 0.014f, 0.05f), new Vector3(0.158f, 0.028f, 0.35f), second);
                        Box(p, "DressHeel", new Vector3(x, 0.04f, -0.075f), new Vector3(0.135f, 0.055f, 0.09f), second);
                        Box(p, "DressTrim", new Vector3(x, 0.1f, 0.1f), new Vector3(0.152f, 0.02f, 0.04f), accent);
                        break;

                    case 5: // кроссовки
                        Box(p, "Shoe", new Vector3(x, 0.085f, 0.04f), new Vector3(0.165f, 0.135f, 0.3f), main);
                        Box(p, "ShoeToe", new Vector3(x, 0.075f, 0.185f), new Vector3(0.155f, 0.105f, 0.115f), main);
                        Box(p, "ShoeSole", new Vector3(x, 0.032f, 0.05f), new Vector3(0.185f, 0.064f, 0.355f), second);
                        Box(p, "ShoeStripe", new Vector3(x + side * 0.086f, 0.09f, 0.06f), new Vector3(0.016f, 0.055f, 0.2f), accent);
                        Box(p, "ShoeHeelTab", new Vector3(x, 0.15f, -0.09f), new Vector3(0.09f, 0.06f, 0.03f), accent);
                        for (int l = 0; l < 3; l++)
                            Box(p, "Lace" + l, new Vector3(x, 0.145f + l * 0.024f, 0.14f - l * 0.03f), new Vector3(0.095f, 0.012f, 0.014f), second);
                        break;

                    case 6: // резиновые сапоги
                        Box(p, "BootShaft", new Vector3(x, 0.25f, -0.005f), new Vector3(0.19f, 0.42f, 0.215f), main);
                        Box(p, "BootFoot", new Vector3(x, 0.09f, 0.05f), new Vector3(0.19f, 0.18f, 0.32f), main);
                        Box(p, "BootToe", new Vector3(x, 0.08f, 0.21f), new Vector3(0.18f, 0.145f, 0.11f), main);
                        Box(p, "BootSole", new Vector3(x, 0.03f, 0.05f), new Vector3(0.202f, 0.06f, 0.37f), second);
                        Box(p, "BootCuff", new Vector3(x, 0.46f, -0.005f), new Vector3(0.2f, 0.05f, 0.225f), accent);
                        Box(p, "BootHeelTab", new Vector3(x, 0.3f, -0.115f), new Vector3(0.05f, 0.12f, 0.02f), accent);
                        break;

                    case 8: // тапки
                        Box(p, "SlipperSole", new Vector3(x, 0.025f, 0.05f), new Vector3(0.185f, 0.05f, 0.34f), second);
                        Box(p, "SlipperBody", new Vector3(x, 0.085f, 0.06f), new Vector3(0.18f, 0.11f, 0.31f), main);
                        Box(p, "SlipperToe", new Vector3(x, 0.085f, 0.185f), new Vector3(0.17f, 0.1f, 0.1f), main);
                        Box(p, "SlipperFluff", new Vector3(x, 0.115f, -0.035f), new Vector3(0.186f, 0.075f, 0.13f), accent);
                        break;

                    case 9: // валенки
                        Box(p, "FeltShaft", new Vector3(x, 0.25f, 0f), new Vector3(0.185f, 0.44f, 0.21f), main);
                        Box(p, "FeltFoot", new Vector3(x, 0.095f, 0.06f), new Vector3(0.185f, 0.185f, 0.32f), main);
                        Box(p, "FeltToe", new Vector3(x, 0.085f, 0.215f), new Vector3(0.18f, 0.145f, 0.12f), main);
                        Box(p, "FeltSole", new Vector3(x, 0.022f, 0.05f), new Vector3(0.195f, 0.045f, 0.36f), second);
                        Box(p, "FeltSeam", new Vector3(x, 0.3f, 0.108f), new Vector3(0.03f, 0.3f, 0.012f), accent);
                        break;

                    case 10: // ботфорты
                        Box(p, "BootShaft", new Vector3(x, 0.3f, -0.01f), new Vector3(0.182f, 0.5f, 0.21f), main);
                        Box(p, "BootFoot", new Vector3(x, 0.08f, 0.05f), new Vector3(0.176f, 0.16f, 0.31f), main);
                        Box(p, "BootToe", new Vector3(x, 0.07f, 0.2f), new Vector3(0.17f, 0.13f, 0.1f), main);
                        Box(p, "BootSole", new Vector3(x, 0.028f, 0.05f), new Vector3(0.19f, 0.056f, 0.36f), second);
                        Box(p, "BootHeel", new Vector3(x, 0.05f, -0.08f), new Vector3(0.165f, 0.1f, 0.09f), second);
                        Box(p, "BootBuckleA", new Vector3(x, 0.14f, 0.115f), new Vector3(0.135f, 0.035f, 0.016f), accent);
                        Box(p, "BootBuckleB", new Vector3(x, 0.28f, 0.11f), new Vector3(0.135f, 0.035f, 0.016f), accent);
                        Box(p, "BootBuckleC", new Vector3(x, 0.42f, 0.105f), new Vector3(0.135f, 0.035f, 0.016f), accent);
                        break;

                    default:
                        Box(p, "Shoe", new Vector3(x, 0.075f, 0.04f), new Vector3(0.16f, 0.13f, 0.3f), main);
                        Box(p, "ShoeSole", new Vector3(x, 0.02f, 0.05f), new Vector3(0.175f, 0.04f, 0.345f), second);
                        break;
                }
            }
        }

        // =====================================================================
        //  Низ: брюки, шорты, килт, комбинезон
        // =====================================================================

        private void BuildBottom(CosmeticItem item)
        {
            Transform p = bottomRoot;
            Material pants = Col(item.c1);
            Material trim = Col(item.c2);
            Material belt = Col(item.c3);
            Material skin = Skin;
            int style = item.style;
            int variant = item.variant;

            // Таз и ремень.
            Box(p, "Pelvis", new Vector3(0f, 1.0f, 0f), new Vector3(0.39f, 0.17f, 0.23f), pants);
            Box(p, "Belt", new Vector3(0f, 1.085f, 0f), new Vector3(0.42f, 0.065f, 0.25f), belt);
            Box(p, "Buckle", new Vector3(0f, 1.085f, 0.13f), new Vector3(0.075f, 0.06f, 0.02f), trim);
            Box(p, "BuckleInset", new Vector3(0f, 1.085f, 0.142f), new Vector3(0.04f, 0.03f, 0.012f), belt);
            Box(p, "BeltLoopL", new Vector3(-0.13f, 1.085f, 0.128f), new Vector3(0.035f, 0.08f, 0.014f), pants);
            Box(p, "BeltLoopR", new Vector3(0.13f, 1.085f, 0.128f), new Vector3(0.035f, 0.08f, 0.014f), pants);

            bool skirt = style == 5 && variant != 2;
            bool shorts = style == 3;
            bool baggy = style == 4 || style == 9 || (style == 5 && variant == 2);
            float thighW = baggy ? 0.175f : (style == 8 ? 0.17f : 0.16f);
            float thighZ = baggy ? 0.195f : 0.18f;
            float shinW = baggy ? 0.15f : (style == 8 ? 0.145f : 0.135f);
            float shinZ = baggy ? 0.165f : 0.15f;

            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 0.135f;

                if (skirt)
                {
                    // Ноги под килтом — кожа, чтобы не было пустоты.
                    Box(p, "BareThigh", new Vector3(x, 0.79f, 0f), new Vector3(0.15f, 0.34f, 0.17f), skin);
                    Box(p, "BareShin", new Vector3(x, 0.36f, 0f), new Vector3(0.12f, 0.44f, 0.135f), skin);
                    Box(p, "BareKnee", new Vector3(x, 0.585f, 0.055f), new Vector3(0.115f, 0.075f, 0.04f), skin);
                    continue;
                }

                if (shorts)
                {
                    Box(p, "ShortsLeg", new Vector3(x, 0.82f, 0f), new Vector3(0.175f, 0.38f, 0.195f), pants);
                    Box(p, "ShortsHem", new Vector3(x, 0.645f, 0f), new Vector3(0.182f, 0.04f, 0.202f), trim);
                    Box(p, "ShortsPocket", new Vector3(x + side * 0.094f, 0.84f, 0.01f), new Vector3(0.02f, 0.12f, 0.11f), trim);
                    Box(p, "BareShin", new Vector3(x, 0.36f, 0f), new Vector3(0.12f, 0.46f, 0.135f), skin);
                    Box(p, "BareKnee", new Vector3(x, 0.585f, 0.055f), new Vector3(0.115f, 0.075f, 0.04f), skin);
                    continue;
                }

                // Брюки: бедро, голень, шов.
                Box(p, "Thigh", new Vector3(x, 0.81f, 0f), new Vector3(thighW, 0.42f, thighZ), pants);
                Box(p, "Shin", new Vector3(x, 0.38f, 0f), new Vector3(shinW, 0.42f, shinZ), pants);
                Box(p, "ShinSeam", new Vector3(x + side * (shinW * 0.5f + 0.002f), 0.38f, 0f),
                    new Vector3(0.012f, 0.38f, shinZ * 0.82f), trim);

                switch (style)
                {
                    case 0: // классические брюки / рабочие
                        Box(p, "CreaseShin", new Vector3(x, 0.38f, shinZ * 0.5f + 0.003f), new Vector3(0.014f, 0.36f, 0.01f), trim);
                        Box(p, "CreaseThigh", new Vector3(x, 0.81f, thighZ * 0.5f + 0.003f), new Vector3(0.014f, 0.36f, 0.01f), trim);
                        Box(p, "ToolPocket", new Vector3(x + side * 0.09f, 0.79f, 0.055f), new Vector3(0.025f, 0.14f, 0.09f), trim);
                        Box(p, "ToolPocketFlap", new Vector3(x + side * 0.094f, 0.87f, 0.055f), new Vector3(0.026f, 0.035f, 0.1f), pants);
                        break;

                    case 1: // джинсы
                        Box(p, "JeansStitchThigh", new Vector3(x + side * (thighW * 0.5f + 0.002f), 0.81f, 0f),
                            new Vector3(0.011f, 0.36f, 0.11f), trim);
                        Box(p, "JeansStitchShin", new Vector3(x + side * (shinW * 0.5f + 0.003f), 0.38f, 0f),
                            new Vector3(0.011f, 0.36f, 0.09f), trim);
                        Box(p, "JeansCuff", new Vector3(x, 0.2f, 0f), new Vector3(shinW + 0.012f, 0.045f, shinZ + 0.012f), trim);
                        Box(p, "JeansPocket", new Vector3(x + side * 0.03f, 0.9f, thighZ * 0.5f + 0.004f),
                            new Vector3(0.08f, 0.06f, 0.01f), trim);
                        break;

                    case 2: // карго
                        Box(p, "CargoPocket", new Vector3(x + side * (thighW * 0.5f + 0.022f), 0.8f, 0.01f),
                            new Vector3(0.045f, 0.2f, 0.15f), pants);
                        Box(p, "CargoPocketFlap", new Vector3(x + side * (thighW * 0.5f + 0.03f), 0.89f, 0.01f),
                            new Vector3(0.03f, 0.05f, 0.16f), trim);
                        Box(p, "CargoKnee", new Vector3(x, 0.585f, 0.075f), new Vector3(shinW + 0.01f, 0.075f, 0.04f), trim);
                        break;

                    case 4: // спортивки
                        Box(p, "SweatCuff", new Vector3(x, 0.195f, 0f), new Vector3(shinW + 0.02f, 0.075f, shinZ + 0.02f), trim);
                        Box(p, "SweatStripe", new Vector3(x + side * (thighW * 0.5f + 0.003f), 0.81f, 0f),
                            new Vector3(0.013f, 0.4f, 0.075f), trim);
                        break;

                    case 5: // шаровары (variant 2)
                        Box(p, "HaremCuff", new Vector3(x, 0.205f, 0f), new Vector3(0.125f, 0.085f, 0.135f), trim);
                        Box(p, "HaremSeam", new Vector3(x, 0.6f, 0.09f), new Vector3(0.012f, 0.3f, 0.012f), trim);
                        break;

                    case 6: // кожаные штаны
                        Box(p, "LeatherStrapA", new Vector3(x, 0.73f, 0f), new Vector3(thighW + 0.016f, 0.045f, thighZ + 0.016f), trim);
                        Box(p, "LeatherStrapB", new Vector3(x, 0.63f, 0f), new Vector3(shinW + 0.022f, 0.035f, shinZ + 0.02f), trim);
                        Box(p, "LeatherBuckleA", new Vector3(x + side * (thighW * 0.5f + 0.012f), 0.73f, 0.03f), new Vector3(0.022f, 0.055f, 0.055f), belt);
                        Box(p, "LeatherBuckleB", new Vector3(x + side * (shinW * 0.5f + 0.013f), 0.63f, 0.03f), new Vector3(0.022f, 0.05f, 0.05f), belt);
                        break;

                    case 8: // джоггеры
                        Box(p, "JoggerThighStripe", new Vector3(x + side * (thighW * 0.5f + 0.003f), 0.81f, 0f),
                            new Vector3(0.014f, 0.4f, 0.07f), trim);
                        Box(p, "JoggerShinStripe", new Vector3(x + side * (shinW * 0.5f + 0.003f), 0.38f, 0f),
                            new Vector3(0.014f, 0.38f, 0.055f), trim);
                        Box(p, "JoggerCuff", new Vector3(x, 0.195f, 0f), new Vector3(shinW + 0.012f, 0.06f, shinZ + 0.014f), trim);
                        break;

                    case 9: // тактические
                        Box(p, "TacticalKneePad", new Vector3(x, 0.585f, 0.085f), new Vector3(shinW + 0.018f, 0.105f, 0.055f), trim);
                        Box(p, "TacticalKneeStrapA", new Vector3(x, 0.515f, 0f), new Vector3(shinW + 0.02f, 0.03f, shinZ + 0.02f), trim);
                        Box(p, "TacticalKneeStrapB", new Vector3(x, 0.665f, 0f), new Vector3(thighW + 0.016f, 0.03f, thighZ + 0.016f), trim);
                        Box(p, "TacticalPocket", new Vector3(x + side * (thighW * 0.5f + 0.02f), 0.8f, 0.01f),
                            new Vector3(0.04f, 0.17f, 0.14f), trim);
                        Box(p, "TacticalInset", new Vector3(x + side * (thighW * 0.5f + 0.041f), 0.84f, 0.01f),
                            new Vector3(0.012f, 0.04f, 0.12f), Col(item.c3));
                        break;
                }
            }

            if (skirt)
            {
                // Килт: юбка в складку и клетка.
                Box(p, "KiltFront", new Vector3(0f, 0.77f, 0.118f), new Vector3(0.4f, 0.5f, 0.05f), pants);
                Box(p, "KiltBack", new Vector3(0f, 0.77f, -0.108f), new Vector3(0.42f, 0.5f, 0.05f), pants);
                Box(p, "KiltSideL", new Vector3(-0.205f, 0.77f, 0f), new Vector3(0.05f, 0.5f, 0.235f), pants);
                Box(p, "KiltSideR", new Vector3(0.205f, 0.77f, 0f), new Vector3(0.05f, 0.5f, 0.235f), pants);
                Box(p, "KiltStripeV1", new Vector3(-0.1f, 0.77f, 0.144f), new Vector3(0.05f, 0.48f, 0.012f), trim);
                Box(p, "KiltStripeV2", new Vector3(0.1f, 0.77f, 0.144f), new Vector3(0.05f, 0.48f, 0.012f), trim);
                Box(p, "KiltStripeH1", new Vector3(0f, 0.68f, 0.145f), new Vector3(0.4f, 0.05f, 0.012f), trim);
                Box(p, "KiltStripeH2", new Vector3(0f, 0.87f, 0.145f), new Vector3(0.4f, 0.05f, 0.012f), trim);
                Box(p, "KiltStripeBack", new Vector3(0f, 0.77f, -0.135f), new Vector3(0.4f, 0.05f, 0.012f), trim);
                Box(p, "KiltSideStripeL", new Vector3(-0.232f, 0.77f, 0f), new Vector3(0.012f, 0.48f, 0.06f), trim);
                Box(p, "KiltSideStripeR", new Vector3(0.232f, 0.77f, 0f), new Vector3(0.012f, 0.48f, 0.06f), trim);
                if (variant == 3)
                    Box(p, "KiltGoldTrim", new Vector3(0f, 0.535f, 0.143f), new Vector3(0.41f, 0.045f, 0.016f), trim);
                else
                    Box(p, "KiltPouch", new Vector3(0.17f, 1.0f, 0.12f), new Vector3(0.12f, 0.13f, 0.07f), belt);
            }

            if (style == 5 && variant == 2)
            {
                // Кушак поверх шаровар.
                Box(p, "HaremSash", new Vector3(0f, 1.09f, 0f), new Vector3(0.44f, 0.09f, 0.26f), trim);
                Box(p, "HaremSashKnot", new Vector3(0.16f, 1.04f, 0.13f), new Vector3(0.09f, 0.12f, 0.05f), trim);
                Box(p, "HaremSashTail", new Vector3(0.2f, 0.92f, 0.13f), new Vector3(0.055f, 0.2f, 0.03f), trim);
            }

            if (style == 7)
            {
                // Комбинезон: нагрудник, лямки, карман и пряжки.
                Box(p, "OverallsBib", new Vector3(0f, 1.36f, 0.135f), new Vector3(0.3f, 0.3f, 0.03f), pants);
                Box(p, "OverallsPocket", new Vector3(0f, 1.37f, 0.153f), new Vector3(0.17f, 0.12f, 0.014f), trim);
                Box(p, "OverallsStrapL", new Vector3(-0.1f, 1.555f, 0.075f), new Vector3(0.05f, 0.19f, 0.17f), trim);
                Box(p, "OverallsStrapR", new Vector3(0.1f, 1.555f, 0.075f), new Vector3(0.05f, 0.19f, 0.17f), trim);
                Box(p, "OverallsStrapBackL", new Vector3(-0.1f, 1.575f, -0.1f), new Vector3(0.05f, 0.17f, 0.06f), trim);
                Box(p, "OverallsStrapBackR", new Vector3(0.1f, 1.575f, -0.1f), new Vector3(0.05f, 0.17f, 0.06f), trim);
                Box(p, "OverallsBuckleL", new Vector3(-0.1f, 1.5f, 0.155f), new Vector3(0.065f, 0.05f, 0.02f), belt);
                Box(p, "OverallsBuckleR", new Vector3(0.1f, 1.5f, 0.155f), new Vector3(0.065f, 0.05f, 0.02f), belt);
            }

            if (style == 2 || style == 9 || style == 7)
            {
                // Поясная сумка.
                Box(p, "BeltPouch", new Vector3(0.19f, 1.02f, 0.05f), new Vector3(0.11f, 0.14f, 0.09f), belt);
                Box(p, "BeltPouchFlap", new Vector3(0.19f, 1.08f, 0.1f), new Vector3(0.115f, 0.045f, 0.015f), trim);
            }
        }

        // =====================================================================
        //  Верх: футболки, рубашки, худи, куртки, пальто
        // =====================================================================

        private enum SleeveKind { Full, Short, Bare }

        private Transform BuildArm(Transform parent, int side, SleeveKind kind,
            Material upperMat, Material foreMat, Material cuffMat, Material stripe = null)
        {
            Material skin = Skin;
            Transform shoulder = ChildEuler(parent, "Shoulder", new Vector3(side * 0.31f, 1.58f, 0f),
                new Vector3(-4f, 0f, side * 9f));

            if (kind == SleeveKind.Full)
            {
                Box(shoulder, "UpperArm", new Vector3(0f, -0.16f, 0f), new Vector3(0.142f, 0.34f, 0.155f), upperMat);
                Transform elbow = Child(shoulder, "Elbow", new Vector3(0f, -0.33f, 0f));
                Box(elbow, "Forearm", new Vector3(0f, -0.15f, 0f), new Vector3(0.125f, 0.31f, 0.135f), foreMat);
                Box(elbow, "Cuff", new Vector3(0f, -0.285f, 0f), new Vector3(0.137f, 0.045f, 0.147f), cuffMat);
                Ball(elbow, "Hand", new Vector3(0f, -0.37f, 0.01f), new Vector3(0.105f, 0.125f, 0.085f), skin);
                Box(elbow, "Thumb", new Vector3(-side * 0.05f, -0.35f, 0.055f), new Vector3(0.035f, 0.065f, 0.04f), skin);
                if (stripe != null)
                {
                    Box(shoulder, "ArmStripeUpper", new Vector3(side * 0.074f, -0.16f, 0f), new Vector3(0.014f, 0.32f, 0.075f), stripe);
                    Box(elbow, "ArmStripeFore", new Vector3(side * 0.066f, -0.14f, 0f), new Vector3(0.014f, 0.28f, 0.065f), stripe);
                }
                return shoulder;
            }

            if (kind == SleeveKind.Short)
            {
                Box(shoulder, "Sleeve", new Vector3(0f, -0.13f, 0f), new Vector3(0.152f, 0.28f, 0.165f), upperMat);
                Box(shoulder, "SleeveCuff", new Vector3(0f, -0.265f, 0f), new Vector3(0.156f, 0.028f, 0.17f), cuffMat);
                Box(shoulder, "UpperSkin", new Vector3(0f, -0.34f, 0f), new Vector3(0.115f, 0.2f, 0.125f), skin);
                Transform elbow = Child(shoulder, "Elbow", new Vector3(0f, -0.36f, 0f));
                Box(elbow, "ForearmSkin", new Vector3(0f, -0.1f, 0f), new Vector3(0.105f, 0.24f, 0.115f), skin);
                Ball(elbow, "Hand", new Vector3(0f, -0.26f, 0.01f), new Vector3(0.1f, 0.12f, 0.08f), skin);
                Box(elbow, "Thumb", new Vector3(-side * 0.048f, -0.24f, 0.05f), new Vector3(0.033f, 0.06f, 0.04f), skin);
                return shoulder;
            }

            Box(shoulder, "UpperArmSkin", new Vector3(0f, -0.17f, 0f), new Vector3(0.13f, 0.34f, 0.14f), skin);
            Transform elbowBare = Child(shoulder, "Elbow", new Vector3(0f, -0.33f, 0f));
            Box(elbowBare, "ForearmSkin", new Vector3(0f, -0.15f, 0f), new Vector3(0.11f, 0.31f, 0.12f), skin);
            Ball(elbowBare, "Hand", new Vector3(0f, -0.36f, 0.01f), new Vector3(0.1f, 0.12f, 0.085f), skin);
            Box(elbowBare, "Thumb", new Vector3(-side * 0.047f, -0.34f, 0.05f), new Vector3(0.033f, 0.06f, 0.04f), skin);
            return shoulder;
        }

        /// <summary>Длинный подол пальто/плаща/дождевика поверх брюк.</summary>
        private void CoatSkirt(Transform p, Material mat, float bottomY, Material trim = null)
        {
            float h = 1.12f - bottomY;
            float cy = (1.12f + bottomY) * 0.5f;
            Box(p, "CoatFront", new Vector3(0f, cy, 0.115f), new Vector3(0.4f, h, 0.05f), mat);
            Box(p, "CoatBack", new Vector3(0f, cy, -0.105f), new Vector3(0.42f, h, 0.05f), mat);
            Box(p, "CoatSideL", new Vector3(-0.215f, cy, 0f), new Vector3(0.05f, h, 0.22f), mat);
            Box(p, "CoatSideR", new Vector3(0.215f, cy, 0f), new Vector3(0.05f, h, 0.22f), mat);
            Box(p, "CoatHemFront", new Vector3(0f, bottomY + 0.025f, 0.118f), new Vector3(0.41f, 0.05f, 0.056f), trim ?? mat);
            Box(p, "CoatHemBack", new Vector3(0f, bottomY + 0.025f, -0.108f), new Vector3(0.43f, 0.05f, 0.056f), trim ?? mat);
        }

        private void BuildTop(CosmeticItem item)
        {
            Transform p = topRoot;
            Material t = Col(item.c1);
            Material t2 = Col(item.c2);
            Material t3 = Col(item.c3);
            Material skin = Skin;
            int style = item.style;

            bool bulky = style == 2 || style == 3 || style == 6 || style == 8 || style == 9 || style == 11;
            float lowerW = bulky ? 0.43f : 0.41f;
            float lowerD = bulky ? 0.25f : 0.235f;
            float chestW = bulky ? 0.49f : 0.46f;
            float chestD = bulky ? 0.275f : 0.255f;
            float frontZ = chestD * 0.5f;

            Material body = t;
            Material yoke = t;
            bool shouldersSkin = false;

            switch (style)
            {
                case 4: // жилет поверх рубашки
                    body = t3;
                    break;
                case 5: // майка
                    shouldersSkin = true;
                    break;
                case 9: // дождевик
                    body = t;
                    break;
            }

            // Базовый торс.
            Box(p, "TorsoLower", new Vector3(0f, 1.21f, 0f), new Vector3(lowerW, 0.26f, lowerD), body);
            Box(p, "TorsoChest", new Vector3(0f, 1.46f, 0f), new Vector3(chestW, 0.32f, chestD), body);

            // Плечевой пояс.
            if (shouldersSkin)
            {
                Box(p, "ShoulderSkinL", new Vector3(0.2f, 1.605f, 0f), new Vector3(0.14f, 0.1f, chestD - 0.02f), skin);
                Box(p, "ShoulderSkinR", new Vector3(-0.2f, 1.605f, 0f), new Vector3(0.14f, 0.1f, chestD - 0.02f), skin);
                Box(p, "ChestSkinSlope", new Vector3(0f, 1.6f, 0f), new Vector3(0.3f, 0.09f, chestD - 0.01f), skin);
            }
            else
            {
                Box(p, "Yoke", new Vector3(0f, 1.605f, 0f), new Vector3(chestW + 0.06f, 0.08f, chestD - 0.01f), yoke);
            }

            switch (style)
            {
                case 0: // футболка
                    BuildArm(p, 1, SleeveKind.Short, t, t, t);
                    BuildArm(p, -1, SleeveKind.Short, t, t, t);
                    Box(p, "TeeHem", new Vector3(0f, 1.095f, 0f), new Vector3(lowerW + 0.012f, 0.04f, lowerD + 0.012f), t);
                    Box(p, "TeeNeck", new Vector3(0f, 1.635f, 0.055f), new Vector3(0.17f, 0.03f, 0.13f), t2);
                    Box(p, "TeePrint", new Vector3(0f, 1.46f, frontZ + 0.007f), new Vector3(0.2f, 0.17f, 0.014f), t3);
                    Box(p, "TeePrintBar", new Vector3(0f, 1.415f, frontZ + 0.014f), new Vector3(0.14f, 0.03f, 0.01f), t2);
                    break;

                case 1: // рубашка
                    BuildArm(p, 1, SleeveKind.Full, t, t, t2);
                    BuildArm(p, -1, SleeveKind.Full, t, t, t2);
                    Box(p, "ShirtPlacket", new Vector3(0f, 1.36f, frontZ + 0.008f), new Vector3(0.035f, 0.5f, 0.014f), t2);
                    for (int i = 0; i < 4; i++)
                        Box(p, "ShirtButton" + i, new Vector3(0f, 1.2f + i * 0.12f, frontZ + 0.016f), new Vector3(0.022f, 0.022f, 0.01f), t3);
                    BoxE(p, "ShirtCollarL", new Vector3(-0.075f, 1.64f, 0.07f), new Vector3(0.11f, 0.055f, 0.14f), new Vector3(0f, 0f, 14f), t2);
                    BoxE(p, "ShirtCollarR", new Vector3(0.075f, 1.64f, 0.07f), new Vector3(0.11f, 0.055f, 0.14f), new Vector3(0f, 0f, -14f), t2);
                    Box(p, "ShirtChestPocket", new Vector3(0.13f, 1.48f, frontZ + 0.007f), new Vector3(0.1f, 0.1f, 0.014f), t2);
                    break;

                case 2: // худи
                    BuildArm(p, 1, SleeveKind.Full, t, t, t2);
                    BuildArm(p, -1, SleeveKind.Full, t, t, t2);
                    Box(p, "HoodBack", new Vector3(0f, 1.66f, -0.12f), new Vector3(0.34f, 0.18f, 0.14f), t2);
                    Box(p, "HoodSideL", new Vector3(-0.165f, 1.63f, -0.02f), new Vector3(0.075f, 0.15f, 0.24f), t2);
                    Box(p, "HoodSideR", new Vector3(0.165f, 1.63f, -0.02f), new Vector3(0.075f, 0.15f, 0.24f), t2);
                    Box(p, "HoodRim", new Vector3(0f, 1.6f, 0.1f), new Vector3(0.22f, 0.09f, 0.07f), t2);
                    Box(p, "KangarooPocket", new Vector3(0f, 1.17f, lowerD * 0.5f + 0.016f), new Vector3(0.3f, 0.13f, 0.035f), t2);
                    Box(p, "HoodieHem", new Vector3(0f, 1.095f, 0f), new Vector3(lowerW + 0.012f, 0.05f, lowerD + 0.012f), t2);
                    BoxE(p, "HoodieStringL", new Vector3(-0.045f, 1.5f, frontZ + 0.016f), new Vector3(0.018f, 0.2f, 0.018f), new Vector3(0f, 0f, -4f), t3);
                    BoxE(p, "HoodieStringR", new Vector3(0.045f, 1.5f, frontZ + 0.016f), new Vector3(0.018f, 0.2f, 0.018f), new Vector3(0f, 0f, 4f), t3);
                    break;

                case 3: // куртка (косуха, королевская и т.п.)
                    BuildArm(p, 1, SleeveKind.Full, t, t, t2);
                    BuildArm(p, -1, SleeveKind.Full, t, t, t2);
                    Box(p, "JacketInner", new Vector3(0f, 1.42f, frontZ + 0.008f), new Vector3(0.16f, 0.44f, 0.022f), t3);
                    BoxE(p, "JacketLapelL", new Vector3(-0.105f, 1.52f, frontZ + 0.014f), new Vector3(0.085f, 0.23f, 0.026f), new Vector3(0f, 0f, -18f), t2);
                    BoxE(p, "JacketLapelR", new Vector3(0.105f, 1.52f, frontZ + 0.014f), new Vector3(0.085f, 0.23f, 0.026f), new Vector3(0f, 0f, 18f), t2);
                    Box(p, "JacketZip", new Vector3(0.085f, 1.36f, frontZ + 0.015f), new Vector3(0.022f, 0.46f, 0.016f), t2);
                    Box(p, "JacketHem", new Vector3(0f, 1.1f, 0f), new Vector3(lowerW + 0.014f, 0.06f, lowerD + 0.014f), t2);
                    Box(p, "JacketCollar", new Vector3(0f, 1.645f, -0.04f), new Vector3(0.28f, 0.06f, 0.13f), t2);
                    BoxE(p, "JacketPocketL", new Vector3(-0.13f, 1.19f, lowerD * 0.5f + 0.016f), new Vector3(0.13f, 0.045f, 0.02f), new Vector3(0f, 0f, 10f), t2);
                    BoxE(p, "JacketPocketR", new Vector3(0.13f, 1.19f, lowerD * 0.5f + 0.016f), new Vector3(0.13f, 0.045f, 0.02f), new Vector3(0f, 0f, -10f), t2);
                    break;

                case 4: // жилет механика
                    BuildArm(p, 1, SleeveKind.Full, t3, t3, t3);
                    BuildArm(p, -1, SleeveKind.Full, t3, t3, t3);
                    Box(p, "VestPanelL", new Vector3(-0.135f, 1.36f, frontZ + 0.01f), new Vector3(0.2f, 0.5f, 0.03f), t);
                    Box(p, "VestPanelR", new Vector3(0.135f, 1.36f, frontZ + 0.01f), new Vector3(0.2f, 0.5f, 0.03f), t);
                    Box(p, "VestBack", new Vector3(0f, 1.36f, -chestD * 0.5f - 0.008f), new Vector3(0.44f, 0.5f, 0.035f), t);
                    Box(p, "VestStrapL", new Vector3(-0.13f, 1.615f, 0f), new Vector3(0.09f, 0.045f, 0.27f), t);
                    Box(p, "VestStrapR", new Vector3(0.13f, 1.615f, 0f), new Vector3(0.09f, 0.045f, 0.27f), t);
                    Box(p, "VestPlacket", new Vector3(0f, 1.36f, frontZ + 0.028f), new Vector3(0.035f, 0.46f, 0.012f), t2);
                    for (int i = 0; i < 3; i++)
                        Box(p, "VestButton" + i, new Vector3(0f, 1.22f + i * 0.13f, frontZ + 0.036f), new Vector3(0.026f, 0.026f, 0.01f), t2);
                    Box(p, "VestPocketL", new Vector3(-0.14f, 1.2f, frontZ + 0.03f), new Vector3(0.1f, 0.06f, 0.016f), t2);
                    break;

                case 5: // майка
                    BuildArm(p, 1, SleeveKind.Bare, skin, skin, skin);
                    BuildArm(p, -1, SleeveKind.Bare, skin, skin, skin);
                    Box(p, "TankStrapL", new Vector3(-0.11f, 1.62f, 0f), new Vector3(0.065f, 0.05f, chestD + 0.012f), t);
                    Box(p, "TankStrapR", new Vector3(0.11f, 1.62f, 0f), new Vector3(0.065f, 0.05f, chestD + 0.012f), t);
                    Box(p, "TankNeckTrim", new Vector3(0f, 1.585f, frontZ + 0.008f), new Vector3(0.21f, 0.028f, 0.02f), t2);
                    Box(p, "TankArmTrimL", new Vector3(-0.2f, 1.57f, frontZ + 0.008f), new Vector3(0.028f, 0.13f, 0.02f), t2);
                    Box(p, "TankArmTrimR", new Vector3(0.2f, 1.57f, frontZ + 0.008f), new Vector3(0.028f, 0.13f, 0.02f), t2);
                    Box(p, "TankHem", new Vector3(0f, 1.095f, 0f), new Vector3(lowerW + 0.012f, 0.04f, lowerD + 0.012f), t2);
                    break;

                case 6: // свитер
                    BuildArm(p, 1, SleeveKind.Full, t, t, t3);
                    BuildArm(p, -1, SleeveKind.Full, t, t, t3);
                    Box(p, "SweaterStripe", new Vector3(0f, 1.39f, 0f), new Vector3(chestW + 0.012f, 0.075f, chestD + 0.012f), t2);
                    Box(p, "SweaterStripeThin", new Vector3(0f, 1.31f, 0f), new Vector3(chestW - 0.01f, 0.025f, chestD - 0.01f), t3);
                    Box(p, "SweaterHem", new Vector3(0f, 1.1f, 0f), new Vector3(lowerW + 0.014f, 0.065f, lowerD + 0.014f), t3);
                    Cyl(p, "SweaterCollar", new Vector3(0f, 1.635f, 0f), new Vector3(0.2f, 0.035f, 0.2f), t3);
                    break;

                case 7: // рубашка в клетку
                    BuildArm(p, 1, SleeveKind.Full, t, t, t2);
                    BuildArm(p, -1, SleeveKind.Full, t, t, t2);
                    for (int i = 0; i < 4; i++)
                    {
                        float vx = -0.18f + i * 0.12f;
                        Box(p, "FlannelV" + i, new Vector3(vx, 1.36f, frontZ + 0.008f), new Vector3(0.03f, 0.5f, 0.012f), t2);
                        Box(p, "FlannelVB" + i, new Vector3(vx, 1.36f, -chestD * 0.5f - 0.008f), new Vector3(0.03f, 0.5f, 0.012f), t2);
                    }
                    for (int i = 0; i < 5; i++)
                    {
                        float hy = 1.14f + i * 0.105f;
                        Box(p, "FlannelH" + i, new Vector3(0f, hy, frontZ + 0.012f), new Vector3(chestW - 0.02f, 0.025f, 0.01f), t2);
                        Box(p, "FlannelHB" + i, new Vector3(0f, hy, -chestD * 0.5f - 0.012f), new Vector3(chestW - 0.02f, 0.025f, 0.01f), t2);
                    }
                    Box(p, "FlannelPlacket", new Vector3(0f, 1.36f, frontZ + 0.016f), new Vector3(0.035f, 0.5f, 0.014f), t3);
                    BoxE(p, "FlannelCollarL", new Vector3(-0.075f, 1.64f, 0.07f), new Vector3(0.11f, 0.055f, 0.14f), new Vector3(0f, 0f, 14f), t3);
                    BoxE(p, "FlannelCollarR", new Vector3(0.075f, 1.64f, 0.07f), new Vector3(0.11f, 0.055f, 0.14f), new Vector3(0f, 0f, -14f), t3);
                    Box(p, "FlannelPocket", new Vector3(0.13f, 1.48f, frontZ + 0.016f), new Vector3(0.1f, 0.1f, 0.016f), t2);
                    break;

                case 8: // бомбер
                    BuildArm(p, 1, SleeveKind.Full, t, t, t2);
                    BuildArm(p, -1, SleeveKind.Full, t, t, t2);
                    Box(p, "BomberHem", new Vector3(0f, 1.1f, 0f), new Vector3(lowerW + 0.016f, 0.07f, lowerD + 0.016f), t2);
                    Box(p, "BomberZip", new Vector3(0f, 1.36f, frontZ + 0.01f), new Vector3(0.026f, 0.44f, 0.016f), t3);
                    Box(p, "BomberCollar", new Vector3(0f, 1.635f, 0.02f), new Vector3(0.3f, 0.065f, 0.23f), t2);
                    BoxE(p, "BomberPocketL", new Vector3(-0.13f, 1.24f, frontZ + 0.01f), new Vector3(0.13f, 0.05f, 0.02f), new Vector3(0f, 0f, 8f), t2);
                    BoxE(p, "BomberPocketR", new Vector3(0.13f, 1.24f, frontZ + 0.01f), new Vector3(0.13f, 0.05f, 0.02f), new Vector3(0f, 0f, -8f), t2);
                    Box(p, "BomberSleevePocket", new Vector3(-0.33f, 1.48f, 0.1f), new Vector3(0.08f, 0.09f, 0.03f), t2);
                    break;

                case 9: // дождевик с капюшоном
                    BuildArm(p, 1, SleeveKind.Full, t, t, t2);
                    BuildArm(p, -1, SleeveKind.Full, t, t, t2);
                    CoatSkirt(p, t, 0.52f, t2);
                    Box(p, "RainHoodBack", new Vector3(0f, 1.72f, -0.13f), new Vector3(0.32f, 0.26f, 0.16f), t2);
                    Box(p, "RainHoodSideL", new Vector3(-0.155f, 1.68f, -0.09f), new Vector3(0.075f, 0.22f, 0.2f), t2);
                    Box(p, "RainHoodSideR", new Vector3(0.155f, 1.68f, -0.09f), new Vector3(0.075f, 0.22f, 0.2f), t2);
                    Box(p, "RainPlacket", new Vector3(0f, 1.34f, frontZ + 0.012f), new Vector3(0.075f, 0.52f, 0.022f), t2);
                    for (int i = 0; i < 4; i++)
                        Box(p, "RainToggle" + i, new Vector3(0f, 1.17f + i * 0.12f, frontZ + 0.026f), new Vector3(0.04f, 0.04f, 0.012f), t3);
                    Box(p, "RainCollar", new Vector3(0f, 1.64f, 0.02f), new Vector3(0.26f, 0.07f, 0.22f), t);
                    break;

                case 10: // спортивка
                    BuildArm(p, 1, SleeveKind.Full, t, t, t3, t2);
                    BuildArm(p, -1, SleeveKind.Full, t, t, t3, t2);
                    Box(p, "TracksuitZip", new Vector3(0f, 1.36f, frontZ + 0.01f), new Vector3(0.022f, 0.48f, 0.014f), t3);
                    Box(p, "TracksuitCollar", new Vector3(0f, 1.635f, 0f), new Vector3(0.24f, 0.07f, 0.21f), t);
                    Box(p, "TracksuitHem", new Vector3(0f, 1.1f, 0f), new Vector3(lowerW + 0.014f, 0.06f, lowerD + 0.014f), t3);
                    Box(p, "TracksuitBib", new Vector3(0.11f, 1.5f, frontZ + 0.008f), new Vector3(0.07f, 0.07f, 0.014f), t2);
                    Box(p, "TracksuitStripeL", new Vector3(-0.2f, 1.3f, 0f), new Vector3(0.02f, 0.34f, lowerD + 0.012f), t2);
                    break;

                case 11: // длинное пальто
                    BuildArm(p, 1, SleeveKind.Full, t, t, t2);
                    BuildArm(p, -1, SleeveKind.Full, t, t, t2);
                    CoatSkirt(p, t, 0.62f, null);
                    Box(p, "CoatInner", new Vector3(0f, 1.52f, frontZ + 0.01f), new Vector3(0.12f, 0.2f, 0.02f), t3);
                    BoxE(p, "CoatLapelL", new Vector3(-0.105f, 1.53f, frontZ + 0.016f), new Vector3(0.095f, 0.24f, 0.026f), new Vector3(0f, 0f, -20f), t2);
                    BoxE(p, "CoatLapelR", new Vector3(0.105f, 1.53f, frontZ + 0.016f), new Vector3(0.095f, 0.24f, 0.026f), new Vector3(0f, 0f, 20f), t2);
                    for (int i = 0; i < 3; i++)
                    {
                        float by = 1.2f + i * 0.13f;
                        Box(p, "CoatButtonL" + i, new Vector3(-0.05f, by, frontZ + 0.02f), new Vector3(0.028f, 0.028f, 0.012f), t3);
                        Box(p, "CoatButtonR" + i, new Vector3(0.05f, by, frontZ + 0.02f), new Vector3(0.028f, 0.028f, 0.012f), t3);
                    }
                    Box(p, "CoatBelt", new Vector3(0f, 1.11f, 0f), new Vector3(lowerW + 0.016f, 0.06f, lowerD + 0.016f), t2);
                    Box(p, "CoatBeltBuckle", new Vector3(0f, 1.11f, lowerD * 0.5f + 0.018f), new Vector3(0.07f, 0.055f, 0.02f), t3);
                    Box(p, "CoatCollar", new Vector3(0f, 1.645f, -0.035f), new Vector3(0.28f, 0.065f, 0.13f), t2);
                    break;
            }
        }
    }
}
