using UnityEngine;

namespace Lazarus
{
    /// <summary>
    /// Р–РёРІРѕР№ С‚РѕСЂРіРѕРІРµС† РІ Р»Р°РіРµСЂРµ. РЎРѕР±СЂР°РЅ РёР· С‚РµС… Р¶Рµ Р±Р»РѕС‡РЅС‹С… РїСЂРёРјРёС‚РёРІРѕРІ, С‡С‚Рѕ Рё Р·РѕРјР±Рё (ZombieRig),
    /// РЅРѕ РїРµСЂРµСЂР°Р±РѕС‚Р°РЅ РІ Р·РґРѕСЂРѕРІРѕРіРѕ С‡РµР»РѕРІРµРєР°: С‡РёСЃС‚Р°СЏ РѕРґРµР¶РґР°, С„Р°СЂС‚СѓРє, С„СѓСЂР°Р¶РєР°, РѕСЃРјС‹СЃР»РµРЅРЅС‹Р№ РІР·РіР»СЏРґ.
    /// РџСЂРё РїСЂРёР±Р»РёР¶РµРЅРёРё РёРіСЂРѕРєР° РїРѕРІРѕСЂР°С‡РёРІР°РµС‚ РіРѕР»РѕРІСѓ Рё РїСЂРёРІРµС‚СЃС‚РІРµРЅРЅРѕ РјР°С€РµС‚ СЂСѓРєРѕР№.
    /// </summary>
    public class CampNpc : MonoBehaviour
    {
        private Transform headPivot;
        private Transform waveArm;
        private Quaternion waveArmRest = Quaternion.identity;
        private float phase;

        public static CampNpc Create(WorldGenerator w, Transform parent, Vector3 localPos, float yaw)
        {
            return Create(w, parent, localPos, yaw, false);
        }

        /// <summary>gunsmith = true — оружейный мастер из третьего ларька (кожаный фартук, очки, тёмная кепка).</summary>
        public static CampNpc Create(WorldGenerator w, Transform parent, Vector3 localPos, float yaw, bool gunsmith)
        {
            var root = new GameObject(gunsmith ? "GunsmithNpc" : "TraderNpc").transform;
            root.SetParent(parent, false);
            root.localPosition = localPos;
            root.localRotation = Quaternion.Euler(0f, yaw, 0f);
            root.localScale = Vector3.one * 0.95f;

            MaterialLibrary M = w.M;
            Material skin = M.Colored(new Color(0.8f, 0.61f, 0.48f));
            Material skinShade = M.Colored(new Color(0.67f, 0.47f, 0.36f));
            Material skinLight = M.Colored(new Color(0.88f, 0.7f, 0.57f));
            Material jacket = M.Colored(new Color(0.2f, 0.29f, 0.34f));
            Material jacketDark = M.Colored(new Color(0.13f, 0.19f, 0.23f));
            Material shirt = M.Colored(new Color(0.76f, 0.7f, 0.56f));
            Material apron = M.Colored(new Color(0.46f, 0.31f, 0.16f));
            Material apronDark = M.Colored(new Color(0.33f, 0.22f, 0.11f));
            Material pants = M.Colored(new Color(0.2f, 0.22f, 0.25f));
            Material pantsDark = M.Colored(new Color(0.14f, 0.15f, 0.17f));
            Material boots = M.Colored(new Color(0.09f, 0.075f, 0.065f));
            Material belt = M.Colored(new Color(0.1f, 0.08f, 0.06f));
            Material hair = M.Colored(new Color(0.2f, 0.14f, 0.09f));
            Material cap = M.Colored(new Color(0.3f, 0.22f, 0.14f));
            Material capDark = M.Colored(new Color(0.2f, 0.14f, 0.09f));
            Material eyeWhite = M.Colored(new Color(0.94f, 0.93f, 0.88f));
            Material iris = M.Colored(new Color(0.16f, 0.28f, 0.36f));
            Material pupil = M.Colored(new Color(0.03f, 0.03f, 0.035f));
            Material mouth = M.Colored(new Color(0.4f, 0.2f, 0.18f));
            Material teeth = M.Colored(new Color(0.88f, 0.85f, 0.76f));
            Material brass = M.Brass;
            Material glasses = M.Colored(new Color(0.08f, 0.09f, 0.1f));

            if (gunsmith)
            {
                // Оружейник: тёмная кожаная куртка, промасленный фартук, стальные очки-лупы, серая кепка.
                jacket = M.Colored(new Color(0.24f, 0.2f, 0.15f));
                jacketDark = M.Colored(new Color(0.15f, 0.12f, 0.09f));
                shirt = M.Colored(new Color(0.42f, 0.44f, 0.38f));
                apron = M.Colored(new Color(0.2f, 0.19f, 0.17f));
                apronDark = M.Colored(new Color(0.11f, 0.1f, 0.09f));
                pants = M.Colored(new Color(0.17f, 0.18f, 0.16f));
                pantsDark = M.Colored(new Color(0.11f, 0.12f, 0.1f));
                hair = M.Colored(new Color(0.36f, 0.34f, 0.31f));
                cap = M.Colored(new Color(0.24f, 0.23f, 0.21f));
                capDark = M.Colored(new Color(0.15f, 0.14f, 0.13f));
                glasses = M.Colored(new Color(0.42f, 0.55f, 0.62f));
            }

            // ---------- РќРѕРіРё: Р±РѕС‚РёРЅРєРё, Р±СЂСЋРєРё, РЅР°РєРѕР»РµРЅРЅРёРєРё ----------
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 0.135f;
                // Р‘РѕС‚РёРЅРѕРє СЃ РЅРѕСЃРєРѕРј, РїРѕРґРѕС€РІРѕР№ Рё С€РЅСѓСЂРѕРІРєРѕР№.
                w.Prim("Boot", new Vector3(x, 0.075f, 0.035f), new Vector3(0.16f, 0.15f, 0.3f), boots, root, false);
                w.Prim("BootToe", new Vector3(x, 0.065f, 0.185f), new Vector3(0.15f, 0.11f, 0.12f), boots, root, false);
                w.Prim("BootSole", new Vector3(x, 0.012f, 0.045f), new Vector3(0.175f, 0.025f, 0.34f), pantsDark, root, false);
                w.Prim("BootCuff", new Vector3(x, 0.155f, 0.0f), new Vector3(0.17f, 0.05f, 0.19f), pantsDark, root, false);
                for (int l = 0; l < 3; l++)
                    w.Prim("Lace" + l, new Vector3(x, 0.12f + l * 0.03f, 0.135f - l * 0.025f),
                        new Vector3(0.1f, 0.012f, 0.012f), teeth, root, false);

                // Р“РѕР»РµРЅСЊ Рё РєРѕР»РµРЅРѕ.
                w.Prim("Shin", new Vector3(x, 0.38f, 0f), new Vector3(0.135f, 0.42f, 0.15f), pants, root, false);
                w.Prim("ShinSeam", new Vector3(x + side * 0.07f, 0.38f, 0f), new Vector3(0.012f, 0.38f, 0.13f), pantsDark, root, false);
                w.Prim("KneePad", new Vector3(x, 0.585f, 0.075f), new Vector3(0.125f, 0.075f, 0.035f), pantsDark, root, false);
                // Р‘РµРґСЂРѕ СЃ РєР°СЂРјР°РЅРѕРј.
                w.Prim("Thigh", new Vector3(x, 0.81f, 0f), new Vector3(0.16f, 0.42f, 0.18f), pants, root, false);
                w.Prim("ThighPocket", new Vector3(x + side * 0.085f, 0.79f, 0.01f), new Vector3(0.025f, 0.16f, 0.12f), pantsDark, root, false);
                w.Prim("ThighFlap", new Vector3(x + side * 0.098f, 0.86f, 0.01f), new Vector3(0.02f, 0.035f, 0.13f), pants, root, false);
            }

            // ---------- РўР°Р·, СЂРµРјРµРЅСЊ, РїРѕСЏСЃРЅР°СЏ СЃСѓРјРєР° ----------
            w.Prim("Pelvis", new Vector3(0f, 1.0f, 0f), new Vector3(0.39f, 0.17f, 0.23f), pants, root, false);
            w.Prim("Belt", new Vector3(0f, 1.085f, 0f), new Vector3(0.42f, 0.065f, 0.25f), belt, root, false);
            w.Prim("Buckle", new Vector3(0f, 1.085f, 0.13f), new Vector3(0.075f, 0.06f, 0.02f), brass, root, false);
            w.Prim("BuckleInset", new Vector3(0f, 1.085f, 0.142f), new Vector3(0.04f, 0.03f, 0.012f), belt, root, false);
            w.Prim("BeltPouch", new Vector3(0.19f, 1.02f, 0.05f), new Vector3(0.11f, 0.14f, 0.09f), apronDark, root, false);
            w.Prim("BeltPouchFlap", new Vector3(0.19f, 1.08f, 0.097f), new Vector3(0.115f, 0.045f, 0.015f), apron, root, false);
            w.Prim("BeltLoopL", new Vector3(-0.13f, 1.085f, 0.128f), new Vector3(0.035f, 0.08f, 0.014f), pantsDark, root, false);
            w.Prim("BeltLoopR", new Vector3(0.13f, 1.085f, 0.128f), new Vector3(0.035f, 0.08f, 0.014f), pantsDark, root, false);

            // ---------- РўРѕСЂСЃ: СЂСѓР±Р°С…Р°, Р¶РёР»РµС‚, С„Р°СЂС‚СѓРє ----------
            w.Prim("TorsoLower", new Vector3(0f, 1.21f, 0f), new Vector3(0.41f, 0.26f, 0.235f), shirt, root, false);
            w.Prim("TorsoChest", new Vector3(0f, 1.46f, 0f), new Vector3(0.46f, 0.32f, 0.255f), shirt, root, false);
            w.Prim("JacketBack", new Vector3(0f, 1.4f, -0.115f), new Vector3(0.47f, 0.52f, 0.06f), jacket, root, false);
            w.Prim("JacketSideL", new Vector3(-0.215f, 1.37f, 0.0f), new Vector3(0.07f, 0.48f, 0.25f), jacket, root, false);
            w.Prim("JacketSideR", new Vector3(0.215f, 1.37f, 0.0f), new Vector3(0.07f, 0.48f, 0.25f), jacket, root, false);
            w.Prim("JacketShoulder", new Vector3(0f, 1.615f, 0.0f), new Vector3(0.55f, 0.085f, 0.26f), jacket, root, false);
            w.Prim("CollarL", new Vector3(-0.105f, 1.66f, 0.065f), new Vector3(0.12f, 0.065f, 0.16f), jacketDark, root, false)
                .transform.localRotation = Quaternion.Euler(0f, 0f, -14f);
            w.Prim("CollarR", new Vector3(0.105f, 1.66f, 0.065f), new Vector3(0.12f, 0.065f, 0.16f), jacketDark, root, false)
                .transform.localRotation = Quaternion.Euler(0f, 0f, 14f);

            // Р¤Р°СЂС‚СѓРє СЃ РЅР°РіСЂСѓРґРЅРёРєРѕРј, РєР°СЂРјР°РЅР°РјРё Рё Р»СЏРјРєР°РјРё.
            w.Prim("ApronSkirt", new Vector3(0f, 1.1f, 0.128f), new Vector3(0.35f, 0.31f, 0.022f), apron, root, false);
            w.Prim("ApronBib", new Vector3(0f, 1.39f, 0.135f), new Vector3(0.28f, 0.3f, 0.022f), apron, root, false);
            w.Prim("ApronStrapL", new Vector3(-0.11f, 1.58f, 0.13f), new Vector3(0.04f, 0.2f, 0.02f), apronDark, root, false)
                .transform.localRotation = Quaternion.Euler(0f, 0f, 12f);
            w.Prim("ApronStrapR", new Vector3(0.11f, 1.58f, 0.13f), new Vector3(0.04f, 0.2f, 0.02f), apronDark, root, false)
                .transform.localRotation = Quaternion.Euler(0f, 0f, -12f);
            w.Prim("ApronNeckStrap", new Vector3(0f, 1.67f, 0.07f), new Vector3(0.2f, 0.03f, 0.12f), apronDark, root, false);
            w.Prim("ApronPocketL", new Vector3(-0.08f, 1.29f, 0.15f), new Vector3(0.095f, 0.1f, 0.02f), apronDark, root, false);
            w.Prim("ApronPocketR", new Vector3(0.08f, 1.29f, 0.15f), new Vector3(0.095f, 0.1f, 0.02f), apronDark, root, false);
            w.Prim("ApronPocketTrimL", new Vector3(-0.08f, 1.335f, 0.162f), new Vector3(0.1f, 0.022f, 0.012f), shirt, root, false);
            w.Prim("ApronPocketTrimR", new Vector3(0.08f, 1.335f, 0.162f), new Vector3(0.1f, 0.022f, 0.012f), shirt, root, false);
            w.Prim("ApronPatch", new Vector3(0f, 1.44f, 0.152f), new Vector3(0.12f, 0.07f, 0.012f), shirt, root, false);
            w.Prim("ApronPatchMark", new Vector3(0f, 1.44f, 0.16f), new Vector3(0.055f, 0.028f, 0.008f), brass, root, false);
            // РљР°СЂР°РЅРґР°С€ Рё РѕС‚РІС‘СЂС‚РєР° РІ РЅР°РіСЂСѓРґРЅРѕРј РєР°СЂРјР°РЅРµ.
            w.Prim("Pencil", new Vector3(0.1f, 1.45f, 0.15f), new Vector3(0.014f, 0.12f, 0.014f), brass, root, false);
            w.Prim("PencilTip", new Vector3(0.1f, 1.515f, 0.15f), new Vector3(0.014f, 0.025f, 0.014f), belt, root, false);
            w.Prim("ScrewdriverShaft", new Vector3(-0.105f, 1.44f, 0.15f), new Vector3(0.012f, 0.11f, 0.012f), M.Colored(new Color(0.65f, 0.66f, 0.68f)), root, false);
            w.Prim("ScrewdriverGrip", new Vector3(-0.105f, 1.505f, 0.15f), new Vector3(0.03f, 0.055f, 0.03f), M.Colored(new Color(0.78f, 0.28f, 0.16f)), root, false);
            // РЁРµСЏ.
            w.Shape(PrimitiveType.Cylinder, "Neck", new Vector3(0f, 1.69f, 0f), new Vector3(0.115f, 0.055f, 0.115f), skinShade, root, false);

            // ---------- Р“РѕР»РѕРІР°: РїРѕРІРѕСЂР°С‡РёРІР°РµС‚СЃСЏ Рє РёРіСЂРѕРєСѓ ----------
            var headGo = new GameObject("HeadPivot");
            Transform headLocal = headGo.transform;
            headLocal.SetParent(root, false);
            headLocal.localPosition = new Vector3(0f, 1.7f, 0f);

            w.Prim("Head", new Vector3(0f, 0.14f, 0.01f), new Vector3(0.235f, 0.27f, 0.235f), skin, headLocal, false);
            w.Prim("CheekL", new Vector3(-0.08f, 0.11f, 0.115f), new Vector3(0.07f, 0.075f, 0.035f), skinLight, headLocal, false);
            w.Prim("CheekR", new Vector3(0.08f, 0.11f, 0.115f), new Vector3(0.07f, 0.075f, 0.035f), skinLight, headLocal, false);
            w.Prim("Chin", new Vector3(0f, 0.015f, 0.04f), new Vector3(0.17f, 0.055f, 0.17f), skin, headLocal, false);
            w.Prim("JawLine", new Vector3(0f, 0.04f, 0.095f), new Vector3(0.18f, 0.05f, 0.06f), skinShade, headLocal, false);
            w.Prim("NoseBridge", new Vector3(0f, 0.16f, 0.138f), new Vector3(0.042f, 0.085f, 0.045f), skin, headLocal, false);
            w.Prim("NoseTip", new Vector3(0f, 0.118f, 0.155f), new Vector3(0.055f, 0.04f, 0.05f), skinLight, headLocal, false);
            // РЈС€Рё.
            w.Prim("EarL", new Vector3(-0.128f, 0.14f, 0.0f), new Vector3(0.035f, 0.075f, 0.055f), skin, headLocal, false);
            w.Prim("EarR", new Vector3(0.128f, 0.14f, 0.0f), new Vector3(0.035f, 0.075f, 0.055f), skin, headLocal, false);
            w.Prim("EarInL", new Vector3(-0.145f, 0.14f, 0.005f), new Vector3(0.012f, 0.04f, 0.03f), skinShade, headLocal, false);
            w.Prim("EarInR", new Vector3(0.145f, 0.14f, 0.005f), new Vector3(0.012f, 0.04f, 0.03f), skinShade, headLocal, false);

            // Р“Р»Р°Р·Р°: Р±РµР»РєРё, СЂР°РґСѓР¶РєР°, Р·СЂР°С‡РєРё, Р±Р»РёРєРё; Р±СЂРѕРІРё.
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 0.058f;
                w.Prim("EyeWhite", new Vector3(x, 0.17f, 0.122f), new Vector3(0.058f, 0.038f, 0.022f), eyeWhite, headLocal, false);
                w.Prim("Iris", new Vector3(x, 0.17f, 0.134f), new Vector3(0.026f, 0.028f, 0.014f), iris, headLocal, false);
                w.Prim("Pupil", new Vector3(x, 0.17f, 0.142f), new Vector3(0.013f, 0.018f, 0.01f), pupil, headLocal, false);
                w.Prim("EyeGlint", new Vector3(x + 0.007f, 0.177f, 0.148f), new Vector3(0.006f, 0.006f, 0.006f), eyeWhite, headLocal, false);
                w.Prim("Eyebrow", new Vector3(x, 0.205f, 0.127f), new Vector3(0.068f, 0.016f, 0.022f), hair, headLocal, false)
                    .transform.localRotation = Quaternion.Euler(0f, 0f, side * -7f);
                w.Prim("UpperLid", new Vector3(x, 0.19f, 0.126f), new Vector3(0.064f, 0.012f, 0.02f), skinShade, headLocal, false);
            }

            // РЈР»С‹Р±РєР°, СѓСЃС‹ Рё С‰РµС‚РёРЅР°.
            w.Prim("Mouth", new Vector3(0f, 0.07f, 0.128f), new Vector3(0.09f, 0.018f, 0.016f), mouth, headLocal, false);
            w.Prim("MouthSmileL", new Vector3(-0.045f, 0.078f, 0.129f), new Vector3(0.025f, 0.018f, 0.016f), mouth, headLocal, false)
                .transform.localRotation = Quaternion.Euler(0f, 0f, -22f);
            w.Prim("MouthSmileR", new Vector3(0.045f, 0.078f, 0.129f), new Vector3(0.025f, 0.018f, 0.016f), mouth, headLocal, false)
                .transform.localRotation = Quaternion.Euler(0f, 0f, 22f);
            w.Prim("Teeth", new Vector3(0f, 0.07f, 0.136f), new Vector3(0.065f, 0.008f, 0.008f), teeth, headLocal, false);
            w.Prim("MoustacheL", new Vector3(-0.03f, 0.094f, 0.136f), new Vector3(0.06f, 0.022f, 0.022f), hair, headLocal, false)
                .transform.localRotation = Quaternion.Euler(0f, 0f, 8f);
            w.Prim("MoustacheR", new Vector3(0.03f, 0.094f, 0.136f), new Vector3(0.06f, 0.022f, 0.022f), hair, headLocal, false)
                .transform.localRotation = Quaternion.Euler(0f, 0f, -8f);
            w.Prim("Stubble", new Vector3(0f, 0.028f, 0.1f), new Vector3(0.15f, 0.03f, 0.07f), skinShade, headLocal, false);

            // Р’РѕР»РѕСЃС‹, Р±Р°РєРµРЅР±Р°СЂРґС‹ Рё С„СѓСЂР°Р¶РєР° С‚РѕСЂРіРѕРІС†Р° СЃ РєРѕРєР°СЂРґРѕР№.
            w.Prim("HairBack", new Vector3(0f, 0.2f, -0.105f), new Vector3(0.25f, 0.2f, 0.075f), hair, headLocal, false);
            w.Prim("HairSideL", new Vector3(-0.122f, 0.22f, -0.04f), new Vector3(0.03f, 0.13f, 0.17f), hair, headLocal, false);
            w.Prim("HairSideR", new Vector3(0.122f, 0.22f, -0.04f), new Vector3(0.03f, 0.13f, 0.17f), hair, headLocal, false);
            w.Prim("SideburnL", new Vector3(-0.12f, 0.16f, 0.035f), new Vector3(0.02f, 0.075f, 0.045f), hair, headLocal, false);
            w.Prim("SideburnR", new Vector3(0.12f, 0.16f, 0.035f), new Vector3(0.02f, 0.075f, 0.045f), hair, headLocal, false);
            w.Prim("CapCrown", new Vector3(0f, 0.31f, 0f), new Vector3(0.29f, 0.06f, 0.285f), cap, headLocal, false);
            w.Prim("CapTop", new Vector3(0f, 0.345f, -0.01f), new Vector3(0.255f, 0.035f, 0.25f), capDark, headLocal, false);
            w.Prim("CapBand", new Vector3(0f, 0.275f, 0.01f), new Vector3(0.275f, 0.04f, 0.265f), capDark, headLocal, false);
            w.Prim("CapBrim", new Vector3(0f, 0.267f, 0.155f), new Vector3(0.25f, 0.025f, 0.13f), capDark, headLocal, false)
                .transform.localRotation = Quaternion.Euler(8f, 0f, 0f);
            w.Prim("CapBadge", new Vector3(0f, 0.3f, 0.142f), new Vector3(0.055f, 0.05f, 0.02f), brass, headLocal, false);
            w.Prim("CapBadgeInset", new Vector3(0f, 0.3f, 0.154f), new Vector3(0.028f, 0.026f, 0.012f), glasses, headLocal, false);

            // ---------- Р СѓРєРё ----------
            // Р›РµРІР°СЏ СЂСѓРєР° (СЃРѕ СЃС‚РѕСЂРѕРЅС‹ +X) СЃРїРѕРєРѕР№РЅРѕ РѕРїСѓС‰РµРЅР° Рё СЃРѕРіРЅСѓС‚Р°, РєРёСЃС‚СЊ Сѓ РїРѕСЏСЃР°.
            Transform leftShoulder = LimbPivot(root, "LeftShoulder", new Vector3(0.31f, 1.58f, 0.0f),
                Quaternion.Euler(8f, 0f, 12f));
            w.Prim("LeftArmUpper", new Vector3(0f, -0.16f, 0f), new Vector3(0.135f, 0.34f, 0.15f), jacket, leftShoulder, false);
            w.Prim("LeftArmRoll", new Vector3(0f, -0.31f, 0f), new Vector3(0.145f, 0.055f, 0.16f), shirt, leftShoulder, false);
            Transform leftElbow = LimbPivot(leftShoulder, "LeftElbow", new Vector3(0f, -0.33f, 0f),
                Quaternion.Euler(-22f, 0f, -10f));
            w.Prim("LeftForearm", new Vector3(0f, -0.15f, 0f), new Vector3(0.12f, 0.31f, 0.13f), shirt, leftElbow, false);
            w.Prim("LeftSleeveCuff", new Vector3(0f, -0.29f, 0f), new Vector3(0.13f, 0.04f, 0.14f), jacket, leftElbow, false);
            w.Shape(PrimitiveType.Sphere, "LeftHand", new Vector3(0f, -0.36f, 0.01f), new Vector3(0.105f, 0.125f, 0.085f), skin, leftElbow, false);
            w.Prim("LeftThumb", new Vector3(-0.045f, -0.34f, 0.055f), new Vector3(0.035f, 0.065f, 0.04f), skin, leftElbow, false);

            // РџСЂР°РІР°СЏ СЂСѓРєР° (СЃРѕ СЃС‚РѕСЂРѕРЅС‹ -X) РїРѕРґРЅСЏС‚Р° РґР»СЏ РїСЂРёРІРµС‚СЃС‚РІРµРЅРЅРѕРіРѕ РІР·РјР°С…Р°.
            Transform armLocal = LimbPivot(root, "RightShoulder", new Vector3(-0.31f, 1.58f, 0.0f),
                Quaternion.Euler(6f, 0f, -104f));
            Quaternion armRestLocal = armLocal.localRotation;
            w.Prim("RightArmUpper", new Vector3(0f, -0.16f, 0f), new Vector3(0.135f, 0.34f, 0.15f), jacket, armLocal, false);
            w.Prim("RightArmRoll", new Vector3(0f, -0.31f, 0f), new Vector3(0.145f, 0.055f, 0.16f), shirt, armLocal, false);
            Transform rightElbow = LimbPivot(armLocal, "RightElbow", new Vector3(0f, -0.33f, 0f),
                Quaternion.Euler(-4f, 0f, -58f));
            w.Prim("RightForearm", new Vector3(0f, -0.15f, 0f), new Vector3(0.12f, 0.31f, 0.13f), shirt, rightElbow, false);
            w.Prim("RightSleeveCuff", new Vector3(0f, -0.29f, 0f), new Vector3(0.13f, 0.04f, 0.14f), jacket, rightElbow, false);
            w.Shape(PrimitiveType.Sphere, "RightHand", new Vector3(0f, -0.37f, 0.01f), new Vector3(0.11f, 0.13f, 0.09f), skin, rightElbow, false);
            // РџСЏС‚СЊ РїР°Р»СЊС†РµРІ Р»Р°РґРѕРЅРё.
            for (int f = 0; f < 4; f++)
            {
                float fx = -0.036f + f * 0.024f;
                w.Prim("Finger" + f, new Vector3(fx, -0.45f - (f == 1 || f == 2 ? 0.012f : 0f), 0.01f),
                    new Vector3(0.02f, 0.075f, 0.035f), skin, rightElbow, false);
            }
            w.Prim("Thumb", new Vector3(0.058f, -0.37f, 0.03f), new Vector3(0.035f, 0.07f, 0.045f), skin, rightElbow, false)
                .transform.localRotation = Quaternion.Euler(0f, 0f, -25f);

            // РќР°СЂСѓС‡РЅС‹Рµ С‡Р°СЃС‹ РЅР° Р»РµРІРѕРј Р·Р°РїСЏСЃС‚СЊРµ.
            w.Prim("WatchBandy", new Vector3(0f, -0.315f, 0f), new Vector3(0.132f, 0.03f, 0.142f), glasses, leftElbow, false);
            w.Prim("WatchFace", new Vector3(0f, -0.315f, 0.076f), new Vector3(0.055f, 0.042f, 0.018f), brass, leftElbow, false);
            w.Prim("WatchGlass", new Vector3(0f, -0.315f, 0.086f), new Vector3(0.04f, 0.03f, 0.01f), eyeWhite, leftElbow, false);

            var npc = root.gameObject.AddComponent<CampNpc>();
            npc.headPivot = headLocal;
            npc.waveArm = armLocal;
            npc.waveArmRest = armRestLocal;
            npc.phase = Random.Range(0f, 6f);
            return npc;
        }

        private static Transform LimbPivot(Transform parent, string name, Vector3 localPos, Quaternion localRot)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = localRot;
            return go.transform;
        }

        private void Update()
        {
            if (headPivot == null) return;

            // Р“РѕР»РѕРІР° РјСЏРіРєРѕ РїРѕРІРѕСЂР°С‡РёРІР°РµС‚СЃСЏ Рє РёРіСЂРѕРєСѓ, РєРѕРіРґР° РѕРЅ СЂСЏРґРѕРј СЃ Р»Р°СЂСЊРєРѕРј.
            float targetYaw = 0f;
            float targetPitch = 0f;
            bool near = false;
            if (Game.Player != null)
            {
                Vector3 toPlayer = Game.Player.transform.position + Vector3.up * 1.6f - headPivot.position;
                float distance = toPlayer.magnitude;
                near = distance < 13f;
                if (near && distance > 0.2f)
                {
                    Vector3 local = transform.InverseTransformDirection(toPlayer);
                    targetYaw = Mathf.Clamp(Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg, -42f, 42f);
                    targetPitch = Mathf.Clamp(-Mathf.Atan2(local.y, new Vector2(local.x, local.z).magnitude) * Mathf.Rad2Deg, -14f, 14f);
                }
            }

            Quaternion target = Quaternion.Euler(targetPitch, targetYaw, 0f);
            headPivot.localRotation = Quaternion.Slerp(headPivot.localRotation, target, 1f - Mathf.Exp(-4.5f * Time.deltaTime));

            if (waveArm != null)
            {
                float wave = near ? Mathf.Sin(Time.time * 3.4f + phase) * 10f : 0f;
                float relax = near ? 0f : 22f;
                Quaternion gesture = Quaternion.Euler(0f, 0f, wave + relax);
                waveArm.localRotation = Quaternion.Slerp(waveArm.localRotation, waveArmRest * gesture,
                    1f - Mathf.Exp(-6f * Time.deltaTime));
            }
        }
    }
}
