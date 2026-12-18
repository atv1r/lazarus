using UnityEngine;

namespace Lazarus
{
    // Причёска, борода, головные уборы и аксессуары.
    public partial class PlayerRig
    {
        // =====================================================================
        //  Причёска и борода
        // =====================================================================

        private void BuildHair(CosmeticItem item)
        {
            Transform p = hairRoot;
            Material hair = Col(item.c1);
            Material hi = Col(item.c2);
            Material brows = Col(item.c1);
            int style = item.style;
            int beard = item.variant;

            // Брови в цвет волос.
            for (int side = -1; side <= 1; side += 2)
                BoxE(p, "Eyebrow", new Vector3(side * 0.058f, 0.205f, 0.127f), new Vector3(0.068f, 0.016f, 0.022f),
                    new Vector3(0f, 0f, side * -7f), brows);

            switch (style)
            {
                case 0: // лысый
                    break;

                case 1: // короткая стрижка
                    Box(p, "HairBack", new Vector3(0f, 0.21f, -0.1f), new Vector3(0.25f, 0.2f, 0.075f), hair);
                    Box(p, "HairTop", new Vector3(0f, 0.283f, 0f), new Vector3(0.245f, 0.05f, 0.25f), hair);
                    Box(p, "HairSideL", new Vector3(-0.122f, 0.225f, -0.035f), new Vector3(0.03f, 0.12f, 0.18f), hair);
                    Box(p, "HairSideR", new Vector3(0.122f, 0.225f, -0.035f), new Vector3(0.03f, 0.12f, 0.18f), hair);
                    Box(p, "SideburnL", new Vector3(-0.12f, 0.16f, 0.035f), new Vector3(0.02f, 0.075f, 0.045f), hair);
                    Box(p, "SideburnR", new Vector3(0.12f, 0.16f, 0.035f), new Vector3(0.02f, 0.075f, 0.045f), hair);
                    break;

                case 2: // средние волосы
                    Box(p, "HairBack", new Vector3(0f, 0.16f, -0.112f), new Vector3(0.26f, 0.29f, 0.075f), hair);
                    Box(p, "HairTop", new Vector3(0f, 0.285f, -0.005f), new Vector3(0.25f, 0.065f, 0.26f), hair);
                    Box(p, "HairSideL", new Vector3(-0.125f, 0.19f, -0.04f), new Vector3(0.035f, 0.2f, 0.19f), hair);
                    Box(p, "HairSideR", new Vector3(0.125f, 0.19f, -0.04f), new Vector3(0.035f, 0.2f, 0.19f), hair);
                    Box(p, "HairFringe", new Vector3(0f, 0.275f, 0.112f), new Vector3(0.22f, 0.075f, 0.06f), hair);
                    Box(p, "HairFringeTip", new Vector3(0.04f, 0.25f, 0.128f), new Vector3(0.1f, 0.035f, 0.045f), hi);
                    Box(p, "SideburnL", new Vector3(-0.12f, 0.155f, 0.035f), new Vector3(0.02f, 0.08f, 0.045f), hair);
                    Box(p, "SideburnR", new Vector3(0.12f, 0.155f, 0.035f), new Vector3(0.02f, 0.08f, 0.045f), hair);
                    break;

                case 3: // длинные волосы
                    Box(p, "HairBack", new Vector3(0f, 0.06f, -0.12f), new Vector3(0.27f, 0.46f, 0.075f), hair);
                    Box(p, "HairTop", new Vector3(0f, 0.285f, -0.005f), new Vector3(0.25f, 0.065f, 0.26f), hair);
                    Box(p, "HairSideL", new Vector3(-0.132f, 0.09f, -0.045f), new Vector3(0.04f, 0.34f, 0.2f), hair);
                    Box(p, "HairSideR", new Vector3(0.132f, 0.09f, -0.045f), new Vector3(0.04f, 0.34f, 0.2f), hair);
                    Box(p, "HairStrandL", new Vector3(-0.118f, 0.1f, 0.075f), new Vector3(0.04f, 0.3f, 0.06f), hair);
                    Box(p, "HairStrandR", new Vector3(0.118f, 0.1f, 0.075f), new Vector3(0.04f, 0.3f, 0.06f), hair);
                    Box(p, "HairFringe", new Vector3(0f, 0.275f, 0.108f), new Vector3(0.22f, 0.07f, 0.06f), hair);
                    Box(p, "HairHighlight", new Vector3(0f, 0.02f, -0.16f), new Vector3(0.08f, 0.34f, 0.02f), hi);
                    break;

                case 4: // хвост
                    Box(p, "HairBack", new Vector3(0f, 0.21f, -0.1f), new Vector3(0.25f, 0.2f, 0.075f), hair);
                    Box(p, "HairTop", new Vector3(0f, 0.285f, 0f), new Vector3(0.245f, 0.055f, 0.25f), hair);
                    Box(p, "HairSideL", new Vector3(-0.122f, 0.225f, -0.035f), new Vector3(0.03f, 0.12f, 0.18f), hair);
                    Box(p, "HairSideR", new Vector3(0.122f, 0.225f, -0.035f), new Vector3(0.03f, 0.12f, 0.18f), hair);
                    Ball(p, "PonyRoot", new Vector3(0f, 0.135f, -0.185f), new Vector3(0.1f, 0.12f, 0.1f), hair);
                    Box(p, "PonyTail", new Vector3(0f, 0.0f, -0.215f), new Vector3(0.085f, 0.22f, 0.085f), hair);
                    Box(p, "PonyTip", new Vector3(0f, -0.12f, -0.205f), new Vector3(0.06f, 0.1f, 0.06f), hi);
                    break;

                case 5: // ирокез
                    Box(p, "MohawkFront", new Vector3(0f, 0.31f, 0.095f), new Vector3(0.07f, 0.1f, 0.09f), hair);
                    Box(p, "MohawkMid", new Vector3(0f, 0.335f, 0f), new Vector3(0.075f, 0.14f, 0.12f), hair);
                    Box(p, "MohawkBack", new Vector3(0f, 0.32f, -0.09f), new Vector3(0.07f, 0.11f, 0.09f), hair);
                    Box(p, "MohawkTail", new Vector3(0f, 0.295f, -0.15f), new Vector3(0.06f, 0.08f, 0.05f), hair);
                    Box(p, "MohawkTipA", new Vector3(0f, 0.408f, 0f), new Vector3(0.055f, 0.05f, 0.1f), hi);
                    Box(p, "MohawkTipB", new Vector3(0f, 0.372f, 0.095f), new Vector3(0.048f, 0.04f, 0.07f), hi);
                    Box(p, "MohawkTipC", new Vector3(0f, 0.385f, -0.09f), new Vector3(0.048f, 0.04f, 0.07f), hi);
                    Material shaved = Col(Color.Lerp(item.c1, SkinShadeColor, 0.6f));
                    Box(p, "ShavedL", new Vector3(-0.118f, 0.21f, -0.025f), new Vector3(0.018f, 0.1f, 0.17f), shaved);
                    Box(p, "ShavedR", new Vector3(0.118f, 0.21f, -0.025f), new Vector3(0.018f, 0.1f, 0.17f), shaved);
                    break;

                case 6: // афро
                    Ball(p, "AfroCore", new Vector3(0f, 0.275f, -0.015f), new Vector3(0.34f, 0.3f, 0.34f), hair);
                    Ball(p, "AfroL", new Vector3(-0.115f, 0.21f, -0.03f), new Vector3(0.18f, 0.22f, 0.26f), hair);
                    Ball(p, "AfroR", new Vector3(0.115f, 0.21f, -0.03f), new Vector3(0.18f, 0.22f, 0.26f), hair);
                    Ball(p, "AfroBack", new Vector3(0f, 0.2f, -0.11f), new Vector3(0.27f, 0.22f, 0.17f), hair);
                    Ball(p, "AfroTop", new Vector3(0.02f, 0.38f, 0.02f), new Vector3(0.2f, 0.12f, 0.2f), hi);
                    Ball(p, "AfroCurlA", new Vector3(-0.12f, 0.33f, 0.06f), new Vector3(0.1f, 0.1f, 0.1f), hi);
                    break;

                case 7: // пучок
                    Box(p, "HairBack", new Vector3(0f, 0.21f, -0.1f), new Vector3(0.25f, 0.2f, 0.075f), hair);
                    Box(p, "HairTop", new Vector3(0f, 0.285f, 0f), new Vector3(0.245f, 0.055f, 0.25f), hair);
                    Box(p, "HairSideL", new Vector3(-0.122f, 0.225f, -0.035f), new Vector3(0.03f, 0.12f, 0.18f), hair);
                    Box(p, "HairSideR", new Vector3(0.122f, 0.225f, -0.035f), new Vector3(0.03f, 0.12f, 0.18f), hair);
                    Ball(p, "Bun", new Vector3(0f, 0.345f, -0.13f), new Vector3(0.15f, 0.15f, 0.15f), hair);
                    Ball(p, "BunHighlight", new Vector3(0f, 0.385f, -0.13f), new Vector3(0.075f, 0.06f, 0.075f), hi);
                    break;

                case 8: // зачёс с бакенбардами
                    Box(p, "HairBack", new Vector3(0f, 0.2f, -0.112f), new Vector3(0.25f, 0.19f, 0.07f), hair);
                    Box(p, "HairTop", new Vector3(0f, 0.295f, -0.02f), new Vector3(0.25f, 0.06f, 0.27f), hair);
                    Box(p, "HairQuiff", new Vector3(0f, 0.33f, 0.085f), new Vector3(0.22f, 0.07f, 0.075f), hair);
                    Box(p, "HairQuiffEdge", new Vector3(0f, 0.307f, 0.125f), new Vector3(0.2f, 0.03f, 0.02f), hi);
                    Box(p, "HairSideL", new Vector3(-0.122f, 0.22f, -0.04f), new Vector3(0.026f, 0.1f, 0.17f), hair);
                    Box(p, "HairSideR", new Vector3(0.122f, 0.22f, -0.04f), new Vector3(0.026f, 0.1f, 0.17f), hair);
                    Box(p, "SideburnL", new Vector3(-0.12f, 0.15f, 0.04f), new Vector3(0.022f, 0.095f, 0.055f), hair);
                    Box(p, "SideburnR", new Vector3(0.12f, 0.15f, 0.04f), new Vector3(0.022f, 0.095f, 0.055f), hair);
                    break;

                case 9: // кудри
                    Ball(p, "CurlTop", new Vector3(0f, 0.335f, 0f), new Vector3(0.26f, 0.15f, 0.26f), hair);
                    Ball(p, "CurlFL", new Vector3(-0.095f, 0.315f, 0.075f), new Vector3(0.13f, 0.13f, 0.13f), hair);
                    Ball(p, "CurlFR", new Vector3(0.1f, 0.31f, 0.07f), new Vector3(0.14f, 0.13f, 0.13f), hair);
                    Ball(p, "CurlL", new Vector3(-0.125f, 0.245f, -0.02f), new Vector3(0.12f, 0.17f, 0.17f), hair);
                    Ball(p, "CurlR", new Vector3(0.125f, 0.245f, -0.02f), new Vector3(0.12f, 0.17f, 0.17f), hair);
                    Ball(p, "CurlBack", new Vector3(0f, 0.24f, -0.1f), new Vector3(0.26f, 0.16f, 0.1f), hair);
                    Ball(p, "CurlHiA", new Vector3(-0.05f, 0.385f, 0.03f), new Vector3(0.1f, 0.07f, 0.1f), hi);
                    Ball(p, "CurlHiB", new Vector3(0.08f, 0.36f, -0.04f), new Vector3(0.09f, 0.07f, 0.09f), hi);
                    break;

                case 10: // дреды
                    Box(p, "HairTop", new Vector3(0f, 0.285f, -0.01f), new Vector3(0.25f, 0.06f, 0.26f), hair);
                    Box(p, "HairBack", new Vector3(0f, 0.2f, -0.11f), new Vector3(0.25f, 0.18f, 0.07f), hair);
                    for (int i = 0; i < 7; i++)
                    {
                        float x = -0.12f + i * 0.04f;
                        float z = -0.155f - (i % 2) * 0.025f;
                        Box(p, "DreadBack" + i, new Vector3(x, 0.02f, z), new Vector3(0.032f, 0.34f, 0.032f), hair);
                        Box(p, "DreadTip" + i, new Vector3(x, -0.165f, z), new Vector3(0.028f, 0.045f, 0.028f), hi);
                    }
                    for (int side = -1; side <= 1; side += 2)
                    {
                        Box(p, "DreadSideA", new Vector3(side * 0.14f, 0.06f, 0.0f), new Vector3(0.032f, 0.3f, 0.036f), hair);
                        Box(p, "DreadSideB", new Vector3(side * 0.14f, 0.09f, 0.075f), new Vector3(0.03f, 0.26f, 0.034f), hair);
                        Box(p, "DreadSideTipA", new Vector3(side * 0.14f, -0.105f, 0.0f), new Vector3(0.028f, 0.045f, 0.03f), hi);
                        Box(p, "DreadSideTipB", new Vector3(side * 0.14f, -0.06f, 0.075f), new Vector3(0.026f, 0.04f, 0.03f), hi);
                    }
                    break;
            }

            // ----- Борода -----
            if (beard == 1)
            {
                Material stubble = Col(Color.Lerp(item.c1, SkinShadeColor, 0.45f));
                Box(p, "StubbleChin", new Vector3(0f, 0.03f, 0.1f), new Vector3(0.16f, 0.06f, 0.08f), stubble);
                Box(p, "StubbleL", new Vector3(-0.105f, 0.06f, 0.07f), new Vector3(0.025f, 0.08f, 0.1f), stubble);
                Box(p, "StubbleR", new Vector3(0.105f, 0.06f, 0.07f), new Vector3(0.025f, 0.08f, 0.1f), stubble);
            }

            if (beard >= 2)
            {
                BoxE(p, "MoustacheL", new Vector3(-0.03f, 0.094f, 0.138f), new Vector3(0.06f, 0.024f, 0.024f), new Vector3(0f, 0f, 8f), hair);
                BoxE(p, "MoustacheR", new Vector3(0.03f, 0.094f, 0.138f), new Vector3(0.06f, 0.024f, 0.024f), new Vector3(0f, 0f, -8f), hair);
            }

            if (beard == 3)
            {
                // Эспаньолка.
                Box(p, "GoateeChin", new Vector3(0f, 0.005f, 0.128f), new Vector3(0.075f, 0.07f, 0.035f), hair);
                Box(p, "GoateeTip", new Vector3(0f, -0.045f, 0.125f), new Vector3(0.05f, 0.055f, 0.03f), hi);
                Box(p, "GoateeSideL", new Vector3(-0.1f, 0.06f, 0.085f), new Vector3(0.02f, 0.08f, 0.09f), hair);
                Box(p, "GoateeSideR", new Vector3(0.1f, 0.06f, 0.085f), new Vector3(0.02f, 0.08f, 0.09f), hair);
            }
            else if (beard == 4)
            {
                // Полная борода.
                Box(p, "BeardCheekL", new Vector3(-0.103f, 0.07f, 0.06f), new Vector3(0.035f, 0.15f, 0.16f), hair);
                Box(p, "BeardCheekR", new Vector3(0.103f, 0.07f, 0.06f), new Vector3(0.035f, 0.15f, 0.16f), hair);
                Box(p, "BeardJaw", new Vector3(0f, 0.005f, 0.085f), new Vector3(0.2f, 0.085f, 0.12f), hair);
                Box(p, "BeardUnder", new Vector3(0f, -0.005f, 0.02f), new Vector3(0.19f, 0.06f, 0.17f), hair);
                Box(p, "BeardChin", new Vector3(0f, -0.045f, 0.1f), new Vector3(0.14f, 0.06f, 0.07f), hi);
            }
            else if (beard == 5)
            {
                // Длинная борода.
                Box(p, "BeardCheekL", new Vector3(-0.105f, 0.05f, 0.06f), new Vector3(0.04f, 0.2f, 0.16f), hair);
                Box(p, "BeardCheekR", new Vector3(0.105f, 0.05f, 0.06f), new Vector3(0.04f, 0.2f, 0.16f), hair);
                Box(p, "BeardJaw", new Vector3(0f, -0.01f, 0.085f), new Vector3(0.2f, 0.1f, 0.11f), hair);
                Box(p, "BeardLong", new Vector3(0f, -0.105f, 0.1f), new Vector3(0.18f, 0.2f, 0.085f), hair);
                Box(p, "BeardTip", new Vector3(0f, -0.225f, 0.09f), new Vector3(0.11f, 0.1f, 0.06f), hair);
                Box(p, "BeardStrandA", new Vector3(-0.045f, -0.12f, 0.146f), new Vector3(0.035f, 0.2f, 0.02f), hi);
                Box(p, "BeardStrandB", new Vector3(0.045f, -0.12f, 0.146f), new Vector3(0.035f, 0.2f, 0.02f), hi);
                Box(p, "BeardUnder", new Vector3(0f, -0.03f, 0.02f), new Vector3(0.19f, 0.07f, 0.17f), hair);
            }
        }

        // =====================================================================
        //  Головные уборы
        // =====================================================================

        private void BuildHat(CosmeticItem item)
        {
            Transform p = hatRoot;
            Material a = Col(item.c1);
            Material b = Col(item.c2);
            Material c = Col(item.c3);
            int style = item.style;

            switch (style)
            {
                case 0:
                    return;

                case 1: // кепка
                    Box(p, "CapCrown", new Vector3(0f, 0.31f, 0f), new Vector3(0.29f, 0.07f, 0.285f), a);
                    Box(p, "CapTop", new Vector3(0f, 0.35f, -0.01f), new Vector3(0.255f, 0.04f, 0.25f), b);
                    Box(p, "CapBand", new Vector3(0f, 0.275f, 0.01f), new Vector3(0.275f, 0.045f, 0.265f), b);
                    BoxE(p, "CapBrim", new Vector3(0f, 0.267f, 0.165f), new Vector3(0.25f, 0.026f, 0.14f), new Vector3(8f, 0f, 0f), b);
                    Box(p, "CapBadge", new Vector3(0f, 0.3f, 0.146f), new Vector3(0.055f, 0.05f, 0.02f), c);
                    Box(p, "CapBadgeInset", new Vector3(0f, 0.3f, 0.158f), new Vector3(0.028f, 0.026f, 0.012f), b);
                    break;

                case 2: // шапка-бини
                    Box(p, "BeanieDome", new Vector3(0f, 0.305f, -0.005f), new Vector3(0.3f, 0.13f, 0.3f), a);
                    Box(p, "BeanieTop", new Vector3(0f, 0.375f, -0.005f), new Vector3(0.24f, 0.06f, 0.24f), a);
                    Box(p, "BeanieCuff", new Vector3(0f, 0.265f, 0f), new Vector3(0.315f, 0.075f, 0.31f), b);
                    Box(p, "BeanieCuffStripe", new Vector3(0f, 0.27f, 0.158f), new Vector3(0.26f, 0.03f, 0.012f), c);
                    Ball(p, "BeaniePom", new Vector3(0f, 0.425f, -0.005f), new Vector3(0.13f, 0.13f, 0.13f), c);
                    break;

                case 3: // панама
                    Box(p, "BucketCrown", new Vector3(0f, 0.315f, 0f), new Vector3(0.27f, 0.12f, 0.27f), a);
                    Box(p, "BucketTop", new Vector3(0f, 0.38f, 0f), new Vector3(0.24f, 0.03f, 0.24f), a);
                    Box(p, "BucketBand", new Vector3(0f, 0.278f, 0f), new Vector3(0.285f, 0.045f, 0.285f), b);
                    BoxE(p, "BucketBrimF", new Vector3(0f, 0.252f, 0.185f), new Vector3(0.44f, 0.025f, 0.16f), new Vector3(-10f, 0f, 0f), a);
                    BoxE(p, "BucketBrimB", new Vector3(0f, 0.252f, -0.185f), new Vector3(0.44f, 0.025f, 0.16f), new Vector3(10f, 0f, 0f), a);
                    BoxE(p, "BucketBrimL", new Vector3(-0.19f, 0.252f, 0f), new Vector3(0.16f, 0.025f, 0.36f), new Vector3(0f, 0f, 10f), a);
                    BoxE(p, "BucketBrimR", new Vector3(0.19f, 0.252f, 0f), new Vector3(0.16f, 0.025f, 0.36f), new Vector3(0f, 0f, -10f), a);
                    Ball(p, "BucketButton", new Vector3(0f, 0.4f, 0f), new Vector3(0.045f, 0.03f, 0.045f), c);
                    break;

                case 4: // ушанка
                    Box(p, "UshCrown", new Vector3(0f, 0.325f, -0.005f), new Vector3(0.31f, 0.13f, 0.3f), a);
                    Box(p, "UshTop", new Vector3(0f, 0.395f, -0.005f), new Vector3(0.29f, 0.035f, 0.28f), b);
                    Box(p, "UshFront", new Vector3(0f, 0.285f, 0.13f), new Vector3(0.26f, 0.085f, 0.045f), b);
                    Box(p, "UshFlapL", new Vector3(-0.155f, 0.24f, -0.01f), new Vector3(0.045f, 0.19f, 0.24f), b);
                    Box(p, "UshFlapR", new Vector3(0.155f, 0.24f, -0.01f), new Vector3(0.045f, 0.19f, 0.24f), b);
                    Box(p, "UshFlapTipL", new Vector3(-0.155f, 0.15f, -0.01f), new Vector3(0.05f, 0.06f, 0.18f), a);
                    Box(p, "UshFlapTipR", new Vector3(0.155f, 0.15f, -0.01f), new Vector3(0.05f, 0.06f, 0.18f), a);
                    Box(p, "UshBadge", new Vector3(0f, 0.3f, 0.158f), new Vector3(0.07f, 0.055f, 0.02f), c);
                    break;

                case 5: // ковбойская шляпа
                    Box(p, "CowCrown", new Vector3(0f, 0.36f, -0.01f), new Vector3(0.26f, 0.2f, 0.27f), a);
                    BoxE(p, "CowTopL", new Vector3(-0.075f, 0.475f, -0.01f), new Vector3(0.09f, 0.07f, 0.25f), new Vector3(0f, 0f, -14f), a);
                    BoxE(p, "CowTopR", new Vector3(0.075f, 0.475f, -0.01f), new Vector3(0.09f, 0.07f, 0.25f), new Vector3(0f, 0f, 14f), a);
                    Box(p, "CowBand", new Vector3(0f, 0.29f, 0f), new Vector3(0.275f, 0.05f, 0.285f), c);
                    Box(p, "CowBandBuckle", new Vector3(0f, 0.29f, 0.146f), new Vector3(0.055f, 0.055f, 0.018f), b);
                    BoxE(p, "CowBrimF", new Vector3(0f, 0.262f, 0.24f), new Vector3(0.5f, 0.025f, 0.24f), new Vector3(-12f, 0f, 0f), b);
                    BoxE(p, "CowBrimB", new Vector3(0f, 0.262f, -0.24f), new Vector3(0.5f, 0.025f, 0.24f), new Vector3(12f, 0f, 0f), b);
                    BoxE(p, "CowBrimL", new Vector3(-0.25f, 0.285f, 0f), new Vector3(0.2f, 0.025f, 0.44f), new Vector3(0f, 0f, 14f), b);
                    BoxE(p, "CowBrimR", new Vector3(0.25f, 0.285f, 0f), new Vector3(0.2f, 0.025f, 0.44f), new Vector3(0f, 0f, -14f), b);
                    break;

                case 6: // бандана
                    Box(p, "BandanaCap", new Vector3(0f, 0.3f, -0.005f), new Vector3(0.275f, 0.09f, 0.275f), a);
                    Box(p, "BandanaTop", new Vector3(0f, 0.35f, -0.01f), new Vector3(0.21f, 0.035f, 0.21f), a);
                    Box(p, "BandanaBand", new Vector3(0f, 0.265f, 0f), new Vector3(0.29f, 0.045f, 0.285f), b);
                    Ball(p, "BandanaKnot", new Vector3(0f, 0.25f, -0.15f), new Vector3(0.08f, 0.07f, 0.07f), a);
                    BoxE(p, "BandanaTailL", new Vector3(-0.04f, 0.17f, -0.17f), new Vector3(0.045f, 0.16f, 0.03f), new Vector3(12f, 0f, 14f), b);
                    BoxE(p, "BandanaTailR", new Vector3(0.04f, 0.17f, -0.17f), new Vector3(0.045f, 0.16f, 0.03f), new Vector3(12f, 0f, -14f), b);
                    Box(p, "BandanaEmblem", new Vector3(0f, 0.3f, 0.14f), new Vector3(0.07f, 0.05f, 0.02f), c);
                    Ball(p, "BandanaSkullEyeL", new Vector3(-0.02f, 0.302f, 0.152f), new Vector3(0.018f, 0.02f, 0.012f), b);
                    Ball(p, "BandanaSkullEyeR", new Vector3(0.02f, 0.302f, 0.152f), new Vector3(0.018f, 0.02f, 0.012f), b);
                    break;

                case 7: // фуражка
                    Box(p, "PeakCrown", new Vector3(0f, 0.33f, -0.005f), new Vector3(0.3f, 0.13f, 0.29f), a);
                    Box(p, "PeakTop", new Vector3(0f, 0.405f, 0f), new Vector3(0.34f, 0.03f, 0.33f), b);
                    Box(p, "PeakBand", new Vector3(0f, 0.275f, 0.005f), new Vector3(0.285f, 0.055f, 0.275f), b);
                    BoxE(p, "PeakVisor", new Vector3(0f, 0.262f, 0.19f), new Vector3(0.27f, 0.024f, 0.14f), new Vector3(12f, 0f, 0f), b);
                    Box(p, "PeakBadge", new Vector3(0f, 0.305f, 0.15f), new Vector3(0.065f, 0.06f, 0.02f), c);
                    Ball(p, "PeakBadgeDot", new Vector3(0f, 0.305f, 0.166f), new Vector3(0.032f, 0.032f, 0.02f), a);
                    break;

                case 8: // каска или шлем
                    bool hardhat = item.c1.r > 0.7f && item.c1.g > 0.55f && item.c1.b < 0.4f;
                    if (hardhat)
                    {
                        Box(p, "HardHatDome", new Vector3(0f, 0.32f, -0.005f), new Vector3(0.3f, 0.13f, 0.31f), a);
                        Box(p, "HardHatTop", new Vector3(0f, 0.385f, -0.005f), new Vector3(0.22f, 0.04f, 0.22f), a);
                        Box(p, "HardHatRidge", new Vector3(0f, 0.412f, -0.005f), new Vector3(0.05f, 0.035f, 0.3f), b);
                        Box(p, "HardHatBrim", new Vector3(0f, 0.262f, 0.015f), new Vector3(0.35f, 0.028f, 0.36f), b);
                        BoxE(p, "HardHatVisor", new Vector3(0f, 0.255f, 0.19f), new Vector3(0.26f, 0.024f, 0.1f), new Vector3(10f, 0f, 0f), b);
                        Box(p, "HardHatLamp", new Vector3(0f, 0.36f, 0.155f), new Vector3(0.08f, 0.06f, 0.04f), c);
                        Ball(p, "HardHatLampEye", new Vector3(0f, 0.36f, 0.18f), new Vector3(0.05f, 0.045f, 0.02f), Col(new Color(1f, 0.95f, 0.7f)));
                    }
                    else
                    {
                        Box(p, "HelmetShell", new Vector3(0f, 0.325f, -0.005f), new Vector3(0.315f, 0.19f, 0.31f), a);
                        Box(p, "HelmetDome", new Vector3(0f, 0.41f, -0.005f), new Vector3(0.24f, 0.06f, 0.24f), a);
                        Box(p, "HelmetRim", new Vector3(0f, 0.235f, 0f), new Vector3(0.32f, 0.045f, 0.315f), b);
                        Box(p, "HelmetVisor", new Vector3(0f, 0.305f, 0.175f), new Vector3(0.23f, 0.07f, 0.035f), Col(new Color(0.05f, 0.06f, 0.07f)));
                        Box(p, "HelmetStripeTop", new Vector3(0f, 0.435f, -0.005f), new Vector3(0.1f, 0.02f, 0.24f), c);
                        Box(p, "HelmetStripeFront", new Vector3(0f, 0.36f, 0.15f), new Vector3(0.11f, 0.035f, 0.02f), c);
                        Box(p, "HelmetSideL", new Vector3(-0.158f, 0.32f, 0f), new Vector3(0.03f, 0.075f, 0.09f), b);
                        Box(p, "HelmetSideR", new Vector3(0.158f, 0.32f, 0f), new Vector3(0.03f, 0.075f, 0.09f), b);
                        Box(p, "HelmetChin", new Vector3(0f, 0.13f, 0.115f), new Vector3(0.18f, 0.03f, 0.05f), b);
                    }
                    break;

                case 9: // капюшон
                    Box(p, "HoodBack", new Vector3(0f, 0.26f, -0.14f), new Vector3(0.36f, 0.36f, 0.14f), a);
                    Box(p, "HoodTop", new Vector3(0f, 0.42f, -0.02f), new Vector3(0.38f, 0.1f, 0.34f), a);
                    Box(p, "HoodSideL", new Vector3(-0.19f, 0.27f, -0.01f), new Vector3(0.075f, 0.34f, 0.3f), a);
                    Box(p, "HoodSideR", new Vector3(0.19f, 0.27f, -0.01f), new Vector3(0.075f, 0.34f, 0.3f), a);
                    Box(p, "HoodInnerL", new Vector3(-0.152f, 0.27f, 0.04f), new Vector3(0.022f, 0.3f, 0.24f), b);
                    Box(p, "HoodInnerR", new Vector3(0.152f, 0.27f, 0.04f), new Vector3(0.022f, 0.3f, 0.24f), b);
                    BoxE(p, "HoodPeak", new Vector3(0f, 0.408f, 0.1f), new Vector3(0.3f, 0.05f, 0.19f), new Vector3(14f, 0f, 0f), a);
                    Box(p, "HoodBrow", new Vector3(0f, 0.363f, 0.135f), new Vector3(0.33f, 0.05f, 0.075f), b);
                    Box(p, "HoodCollar", new Vector3(0f, 0.15f, -0.02f), new Vector3(0.42f, 0.12f, 0.36f), a);
                    Box(p, "HoodGlowTrim", new Vector3(0f, 0.255f, 0.152f), new Vector3(0.28f, 0.026f, 0.026f), c);
                    break;

                case 10: // цилиндр
                    Box(p, "TopHatCrown", new Vector3(0f, 0.46f, -0.005f), new Vector3(0.27f, 0.32f, 0.27f), a);
                    Box(p, "TopHatTop", new Vector3(0f, 0.625f, -0.005f), new Vector3(0.285f, 0.025f, 0.285f), a);
                    Box(p, "TopHatBrim", new Vector3(0f, 0.305f, -0.005f), new Vector3(0.43f, 0.028f, 0.43f), a);
                    Box(p, "TopHatBand", new Vector3(0f, 0.34f, -0.005f), new Vector3(0.282f, 0.06f, 0.282f), b);
                    Box(p, "TopHatBuckle", new Vector3(0f, 0.34f, 0.142f), new Vector3(0.065f, 0.065f, 0.02f), c);
                    break;
            }
        }

        // =====================================================================
        //  Аксессуары
        // =====================================================================

        private void BuildAccessory(CosmeticItem item)
        {
            Transform h = accHeadRoot;   // голова (скрывается в первом лице)
            Transform b = accBodyRoot;   // тело (видно и в первом лице)
            Material a = Col(item.c1);
            Material bm = Col(item.c2);
            Material c = Col(item.c3);
            int style = item.style;
            int variant = item.variant;

            switch (style)
            {
                case 0:
                    return;

                case 1: // очки в роговой оправе
                    Box(h, "GlassesBar", new Vector3(0f, 0.197f, 0.158f), new Vector3(0.215f, 0.018f, 0.02f), a);
                    Box(h, "GlassesBridge", new Vector3(0f, 0.17f, 0.152f), new Vector3(0.03f, 0.014f, 0.016f), a);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        float x = side * 0.06f;
                        Box(h, "GlassesLens", new Vector3(x, 0.17f, 0.147f), new Vector3(0.075f, 0.05f, 0.016f), c);
                        Box(h, "GlassesRimBottom", new Vector3(x, 0.143f, 0.15f), new Vector3(0.075f, 0.012f, 0.018f), a);
                        Box(h, "GlassesTemple", new Vector3(side * 0.116f, 0.182f, 0.055f), new Vector3(0.014f, 0.018f, 0.2f), bm);
                    }
                    break;

                case 2: // тёмные очки / авиаторы
                    Box(h, "SunglassBar", new Vector3(0f, 0.197f, 0.16f), new Vector3(0.23f, 0.02f, 0.022f), a);
                    Box(h, "SunglassBridge", new Vector3(0f, 0.18f, 0.156f), new Vector3(0.035f, 0.016f, 0.018f), a);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        float x = side * 0.062f;
                        Box(h, "SunglassLens", new Vector3(x, 0.17f, 0.148f), new Vector3(0.085f, 0.05f, 0.018f), bm);
                        Box(h, "SunglassFrameBottom", new Vector3(x, 0.141f, 0.152f), new Vector3(0.085f, 0.012f, 0.02f), a);
                        Box(h, "SunglassTemple", new Vector3(side * 0.12f, 0.185f, 0.055f), new Vector3(0.014f, 0.018f, 0.2f), a);
                    }
                    break;

                case 3: // шарф
                    Box(b, "ScarfFront", new Vector3(0f, 1.66f, 0.12f), new Vector3(0.34f, 0.14f, 0.1f), a);
                    Box(b, "ScarfBack", new Vector3(0f, 1.66f, -0.12f), new Vector3(0.34f, 0.14f, 0.1f), bm);
                    Box(b, "ScarfSideL", new Vector3(-0.17f, 1.66f, 0f), new Vector3(0.09f, 0.14f, 0.3f), bm);
                    Box(b, "ScarfSideR", new Vector3(0.17f, 1.66f, 0f), new Vector3(0.09f, 0.14f, 0.3f), bm);
                    BoxE(b, "ScarfTailA", new Vector3(0.09f, 1.44f, 0.168f), new Vector3(0.12f, 0.36f, 0.045f), new Vector3(-4f, 0f, 4f), a);
                    Box(b, "ScarfTailStripe", new Vector3(0.096f, 1.32f, 0.178f), new Vector3(0.125f, 0.04f, 0.05f), c);
                    BoxE(b, "ScarfTailB", new Vector3(-0.03f, 1.47f, 0.172f), new Vector3(0.1f, 0.28f, 0.04f), new Vector3(-4f, 0f, -6f), bm);
                    break;

                case 4: // бандана на шее
                    Box(b, "KerchiefBand", new Vector3(0f, 1.65f, 0f), new Vector3(0.34f, 0.055f, 0.29f), a);
                    BoxE(b, "KerchiefTri", new Vector3(0f, 1.56f, 0.148f), new Vector3(0.2f, 0.13f, 0.035f), new Vector3(0f, 0f, 45f), a);
                    Ball(b, "KerchiefKnot", new Vector3(0f, 1.6f, 0.168f), new Vector3(0.07f, 0.06f, 0.05f), bm);
                    Ball(b, "KerchiefDot", new Vector3(0f, 1.52f, 0.166f), new Vector3(0.035f, 0.035f, 0.016f), c);
                    break;

                case 5: // цепь
                    for (int i = 0; i < 4; i++)
                    {
                        float cx = 0.075f - i * 0.018f;
                        float cy = 1.62f - i * 0.055f;
                        float cz = 0.145f + i * 0.014f;
                        Box(b, "ChainL" + i, new Vector3(-cx, cy, cz), new Vector3(0.034f, 0.052f, 0.022f), a);
                        Box(b, "ChainR" + i, new Vector3(cx, cy, cz), new Vector3(0.034f, 0.052f, 0.022f), a);
                    }
                    if (variant == 1)
                    {
                        Ball(b, "ChainMedal", new Vector3(0f, 1.38f, 0.2f), new Vector3(0.11f, 0.11f, 0.032f), bm);
                        Ball(b, "ChainMedalInset", new Vector3(0f, 1.38f, 0.216f), new Vector3(0.065f, 0.065f, 0.02f), c);
                    }
                    else if (variant == 2)
                    {
                        Box(b, "ChainBarTop", new Vector3(0f, 1.405f, 0.2f), new Vector3(0.16f, 0.03f, 0.03f), bm);
                        for (int i = -1; i <= 1; i++)
                            Box(b, "ChainBar" + (i + 1), new Vector3(i * 0.052f, 1.355f, 0.2f), new Vector3(0.042f, 0.075f, 0.034f), bm);
                    }
                    else
                    {
                        Box(b, "ChainCrossV", new Vector3(0f, 1.38f, 0.2f), new Vector3(0.045f, 0.14f, 0.026f), bm);
                        Box(b, "ChainCrossH", new Vector3(0f, 1.4f, 0.2f), new Vector3(0.1f, 0.04f, 0.026f), bm);
                        Ball(b, "ChainCrossGem", new Vector3(0f, 1.4f, 0.216f), new Vector3(0.034f, 0.034f, 0.018f), c);
                    }
                    break;

                case 6: // рюкзак
                    Box(b, "BackpackMain", new Vector3(0f, 1.36f, -0.25f), new Vector3(0.36f, 0.46f, 0.22f), a);
                    Box(b, "BackpackFlap", new Vector3(0f, 1.56f, -0.255f), new Vector3(0.38f, 0.1f, 0.24f), bm);
                    Box(b, "BackpackPocket", new Vector3(0f, 1.27f, -0.382f), new Vector3(0.26f, 0.18f, 0.06f), bm);
                    Box(b, "BackpackPocketFlap", new Vector3(0f, 1.34f, -0.418f), new Vector3(0.26f, 0.035f, 0.02f), c);
                    Box(b, "BackpackSideL", new Vector3(-0.2f, 1.24f, -0.25f), new Vector3(0.06f, 0.2f, 0.14f), bm);
                    Box(b, "BackpackSideR", new Vector3(0.2f, 1.24f, -0.25f), new Vector3(0.06f, 0.2f, 0.14f), bm);
                    Box(b, "BackpackBottom", new Vector3(0f, 1.11f, -0.25f), new Vector3(0.38f, 0.06f, 0.24f), bm);
                    Box(b, "BackpackHandle", new Vector3(0f, 1.68f, -0.25f), new Vector3(0.14f, 0.04f, 0.05f), bm);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        float x = side * 0.1f;
                        Box(b, "BackpackStrapV", new Vector3(x, 1.44f, -0.4f), new Vector3(0.035f, 0.3f, 0.02f), bm);
                        Box(b, "BackpackBuckle", new Vector3(x, 1.36f, -0.412f), new Vector3(0.05f, 0.045f, 0.022f), c);
                        Box(b, "BackpackShoulderStrap", new Vector3(side * 0.13f, 1.46f, 0.148f), new Vector3(0.065f, 0.36f, 0.028f), bm);
                    }
                    break;

                case 7: // наушники
                    Box(h, "HeadphonesBand", new Vector3(0f, 0.345f, -0.005f), new Vector3(0.31f, 0.05f, 0.1f), a);
                    Box(h, "HeadphonesBandL", new Vector3(-0.155f, 0.27f, 0f), new Vector3(0.045f, 0.16f, 0.08f), a);
                    Box(h, "HeadphonesBandR", new Vector3(0.155f, 0.27f, 0f), new Vector3(0.045f, 0.16f, 0.08f), a);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        Box(h, "HeadphonesCup", new Vector3(side * 0.165f, 0.14f, 0f), new Vector3(0.06f, 0.14f, 0.13f), bm);
                        Box(h, "HeadphonesPad", new Vector3(side * 0.198f, 0.14f, 0f), new Vector3(0.022f, 0.11f, 0.1f), a);
                        Box(h, "HeadphonesAccent", new Vector3(side * 0.204f, 0.14f, 0.02f), new Vector3(0.014f, 0.06f, 0.06f), c);
                    }
                    break;

                case 8: // наручные часы
                    BoxE(b, "WatchBand", new Vector3(0.392f, 1.04f, 0f), new Vector3(0.15f, 0.04f, 0.16f), new Vector3(0f, 0f, 9f), a);
                    BoxE(b, "WatchBezel", new Vector3(0.394f, 1.04f, 0.078f), new Vector3(0.068f, 0.06f, 0.022f), new Vector3(0f, 0f, 9f), bm);
                    BoxE(b, "WatchGlass", new Vector3(0.395f, 1.04f, 0.09f), new Vector3(0.048f, 0.042f, 0.01f), new Vector3(0f, 0f, 9f), c);
                    break;

                case 9: // респиратор
                    Box(h, "RespiratorMask", new Vector3(0f, 0.075f, 0.152f), new Vector3(0.17f, 0.13f, 0.075f), a);
                    Box(h, "RespiratorBridge", new Vector3(0f, 0.152f, 0.162f), new Vector3(0.06f, 0.032f, 0.05f), bm);
                    Box(h, "RespiratorValve", new Vector3(0f, 0.035f, 0.185f), new Vector3(0.06f, 0.035f, 0.04f), c);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        CylE(h, "RespiratorFilter", new Vector3(side * 0.1f, 0.07f, 0.145f), new Vector3(0.07f, 0.045f, 0.07f), new Vector3(0f, 0f, 90f), bm);
                        CylE(h, "RespiratorFilterCap", new Vector3(side * 0.148f, 0.07f, 0.145f), new Vector3(0.052f, 0.012f, 0.052f), new Vector3(0f, 0f, 90f), c);
                        Box(h, "RespiratorStrap", new Vector3(side * 0.115f, 0.115f, 0.04f), new Vector3(0.02f, 0.03f, 0.22f), bm);
                    }
                    break;

                case 10: // сигара
                    BoxE(h, "CigarBody", new Vector3(0.055f, 0.062f, 0.2f), new Vector3(0.028f, 0.028f, 0.14f), new Vector3(0f, 0f, -8f), a);
                    BoxE(h, "CigarBand", new Vector3(0.052f, 0.063f, 0.18f), new Vector3(0.034f, 0.034f, 0.026f), new Vector3(0f, 0f, -8f), bm);
                    Ball(h, "CigarEmber", new Vector3(0.048f, 0.064f, 0.272f), new Vector3(0.036f, 0.036f, 0.022f), c);
                    break;

                case 12: // очки «Киберпанк»
                    Box(h, "CyberVisor", new Vector3(0f, 0.172f, 0.152f), new Vector3(0.25f, 0.065f, 0.035f), bm);
                    Box(h, "CyberFrameTop", new Vector3(0f, 0.21f, 0.155f), new Vector3(0.26f, 0.018f, 0.037f), a);
                    Box(h, "CyberFrameBottom", new Vector3(0f, 0.136f, 0.158f), new Vector3(0.25f, 0.014f, 0.032f), a);
                    Box(h, "CyberAccentL", new Vector3(-0.132f, 0.172f, 0.148f), new Vector3(0.022f, 0.078f, 0.042f), c);
                    Box(h, "CyberAccentR", new Vector3(0.132f, 0.172f, 0.148f), new Vector3(0.022f, 0.078f, 0.042f), c);
                    Box(h, "CyberTempleL", new Vector3(-0.14f, 0.18f, 0.05f), new Vector3(0.02f, 0.022f, 0.2f), a);
                    Box(h, "CyberTempleR", new Vector3(0.14f, 0.18f, 0.05f), new Vector3(0.02f, 0.022f, 0.2f), a);
                    Box(h, "CyberGlint", new Vector3(-0.06f, 0.185f, 0.172f), new Vector3(0.07f, 0.012f, 0.01f), c);
                    break;

                case 14: // сумка курьера
                    BoxE(b, "CourierStrapFront", new Vector3(0f, 1.37f, 0.15f), new Vector3(0.075f, 0.68f, 0.03f), new Vector3(0f, 0f, 36f), a);
                    BoxE(b, "CourierStrapBack", new Vector3(0f, 1.37f, -0.142f), new Vector3(0.075f, 0.68f, 0.03f), new Vector3(0f, 0f, -36f), a);
                    BoxE(b, "CourierPad", new Vector3(-0.16f, 1.55f, 0.152f), new Vector3(0.1f, 0.12f, 0.036f), new Vector3(0f, 0f, 36f), bm);
                    Box(b, "CourierBag", new Vector3(0.27f, 1.0f, 0.02f), new Vector3(0.15f, 0.27f, 0.32f), a);
                    Box(b, "CourierBagFlap", new Vector3(0.282f, 1.09f, 0.02f), new Vector3(0.155f, 0.11f, 0.33f), bm);
                    Box(b, "CourierBagBuckle", new Vector3(0.365f, 1.03f, 0.02f), new Vector3(0.02f, 0.06f, 0.07f), c);
                    break;

                case 15: // противогаз или маска чумного доктора
                    if (variant == 1)
                    {
                        BoxE(h, "PlagueBeak", new Vector3(0f, 0.085f, 0.27f), new Vector3(0.085f, 0.075f, 0.32f), new Vector3(-14f, 0f, 0f), a);
                        Box(h, "PlagueBeakBase", new Vector3(0f, 0.12f, 0.2f), new Vector3(0.1f, 0.05f, 0.16f), a);
                        Ball(h, "PlagueBeakTip", new Vector3(0f, 0.045f, 0.43f), new Vector3(0.05f, 0.045f, 0.05f), bm);
                        Box(h, "PlagueHood", new Vector3(0f, 0.31f, -0.01f), new Vector3(0.29f, 0.1f, 0.29f), a);
                        Box(h, "PlagueHoodBack", new Vector3(0f, 0.25f, -0.13f), new Vector3(0.3f, 0.25f, 0.1f), a);
                        for (int side = -1; side <= 1; side += 2)
                        {
                            float x = side * 0.06f;
                            CylE(h, "PlagueLensRim", new Vector3(x, 0.175f, 0.17f), new Vector3(0.09f, 0.03f, 0.09f), new Vector3(90f, 0f, 0f), bm);
                            CylE(h, "PlagueLensGlass", new Vector3(x, 0.175f, 0.188f), new Vector3(0.066f, 0.02f, 0.066f), new Vector3(90f, 0f, 0f), c);
                            Box(h, "PlagueStrap", new Vector3(side * 0.12f, 0.17f, 0.06f), new Vector3(0.025f, 0.03f, 0.2f), a);
                        }
                    }
                    else
                    {
                        Box(h, "GasMaskFace", new Vector3(0f, 0.11f, 0.15f), new Vector3(0.21f, 0.21f, 0.09f), a);
                        Box(h, "GasMaskBrow", new Vector3(0f, 0.2f, 0.14f), new Vector3(0.22f, 0.05f, 0.1f), a);
                        CylE(h, "GasMaskSnout", new Vector3(0f, 0.055f, 0.21f), new Vector3(0.115f, 0.055f, 0.115f), new Vector3(90f, 0f, 0f), bm);
                        CylE(h, "GasMaskFilter", new Vector3(0f, 0.04f, 0.275f), new Vector3(0.13f, 0.05f, 0.13f), new Vector3(90f, 0f, 0f), a);
                        CylE(h, "GasMaskFilterCap", new Vector3(0f, 0.04f, 0.325f), new Vector3(0.1f, 0.015f, 0.1f), new Vector3(90f, 0f, 0f), c);
                        for (int side = -1; side <= 1; side += 2)
                        {
                            float x = side * 0.06f;
                            CylE(h, "GasMaskLensRim", new Vector3(x, 0.17f, 0.19f), new Vector3(0.09f, 0.035f, 0.09f), new Vector3(90f, 0f, 0f), bm);
                            CylE(h, "GasMaskLensGlass", new Vector3(x, 0.17f, 0.21f), new Vector3(0.064f, 0.02f, 0.064f), new Vector3(90f, 0f, 0f), c);
                            Box(h, "GasMaskStrap", new Vector3(side * 0.112f, 0.13f, 0.03f), new Vector3(0.022f, 0.035f, 0.24f), bm);
                        }
                    }
                    break;
            }
        }
    }
}
