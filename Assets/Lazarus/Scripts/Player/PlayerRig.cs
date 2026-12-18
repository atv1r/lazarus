using UnityEngine;

namespace Lazarus
{
    /// <summary>
    /// Видимая модель героя, собранная из блоков в стиле лагерного NPC (CampNpc).
    /// Висит на корне игрока (или на отдельном стенде предпросмотра в гардеробе) и
    /// пересобирает нужный слот при смене одежды. В первом лице голова, волосы, шляпа
    /// и аксессуары на голове скрыты, чтобы камера на высоте 1.62 не видела «изнанку» черепа;
    /// в кинематографичной камере (рулетка) и в предпросмотре модель показывается целиком.
    /// </summary>
    public partial class PlayerRig : MonoBehaviour
    {
        public static PlayerRig Active { get; private set; }

        private WorldGenerator w;
        private int layer;
        private bool isPreview;
        private bool firstPerson;

        private Transform modelRoot;
        private Transform headRoot;
        private Transform hairRoot;
        private Transform hatRoot;
        private Transform accHeadRoot;
        private Transform topRoot;
        private Transform bottomRoot;
        private Transform shoesRoot;
        private Transform accBodyRoot;

        private static readonly Color SkinColor = new Color(0.8f, 0.61f, 0.48f);
        private static readonly Color SkinShadeColor = new Color(0.67f, 0.47f, 0.36f);
        private static readonly Color SkinLightColor = new Color(0.88f, 0.7f, 0.57f);

        public Transform ModelRoot => modelRoot;

        // =====================================================================
        //  Создание
        // =====================================================================

        public static PlayerRig CreateForPlayer(FirstPersonController player, WorldGenerator world)
        {
            if (player == null || world == null) return null;

            var go = new GameObject("PlayerRig");
            go.transform.SetParent(player.transform, false);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;

            var rig = go.AddComponent<PlayerRig>();
            rig.w = world;
            rig.layer = 0;
            rig.isPreview = false;
            rig.Build();
            rig.firstPerson = true;
            rig.SetFirstPerson(true);
            Active = rig;
            return rig;
        }

        /// <summary>Отдельная модель на стенде гардероба (рендерится в RenderTexture камерой UI).</summary>
        public static PlayerRig CreatePreview(WorldGenerator world, Transform parent, Vector3 worldPos, float yaw, int previewLayer)
        {
            if (world == null) return null;

            var go = new GameObject("WardrobePreviewRig");
            go.transform.SetParent(parent, false);
            go.transform.position = worldPos;
            go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            go.transform.localScale = Vector3.one;

            var rig = go.AddComponent<PlayerRig>();
            rig.w = world;
            rig.layer = previewLayer;
            rig.isPreview = true;
            rig.Build();
            rig.firstPerson = false;
            rig.SetFirstPerson(false);
            return rig;
        }

        private void OnDestroy()
        {
            if (Active == this) Active = null;
        }

        private void Build()
        {
            modelRoot = new GameObject("Model").transform;
            modelRoot.SetParent(transform, false);
            modelRoot.localPosition = Vector3.zero;
            modelRoot.localRotation = Quaternion.identity;
            modelRoot.localScale = Vector3.one * 0.95f;

            headRoot = Child(modelRoot, "HeadPivot", new Vector3(0f, 1.7f, 0f));
            hairRoot = Child(headRoot, "Hair", Vector3.zero);
            hatRoot = Child(headRoot, "Hat", Vector3.zero);
            accHeadRoot = Child(headRoot, "AccessoryHead", Vector3.zero);
            bottomRoot = Child(modelRoot, "Bottom", Vector3.zero);
            topRoot = Child(modelRoot, "Top", Vector3.zero);
            shoesRoot = Child(modelRoot, "Shoes", Vector3.zero);
            accBodyRoot = Child(modelRoot, "AccessoryBody", Vector3.zero);

            BuildFace();
            RebuildAll();
        }

        public void RebuildAll()
        {
            for (int i = 0; i < PlayerAppearance.SlotCount; i++)
                RebuildSlot((CosmeticSlot)i);
        }

        /// <summary>Пересобрать один слот. overrideItem — временно показать другой предмет (предпросмотр).</summary>
        public void RebuildSlot(CosmeticSlot slot, CosmeticItem overrideItem = null)
        {
            if (w == null || modelRoot == null) return;

            CosmeticItem item = overrideItem ?? PlayerAppearance.EquippedItem(slot);
            if (item == null) item = PlayerAppearance.EquippedItem(slot);
            if (item == null) return;

            switch (slot)
            {
                case CosmeticSlot.Hat:
                    Clear(hatRoot);
                    BuildHat(item);
                    break;
                case CosmeticSlot.Hair:
                    Clear(hairRoot);
                    BuildHair(item);
                    break;
                case CosmeticSlot.Top:
                    Clear(topRoot);
                    BuildTop(item);
                    break;
                case CosmeticSlot.Bottom:
                    Clear(bottomRoot);
                    BuildBottom(item);
                    break;
                case CosmeticSlot.Shoes:
                    Clear(shoesRoot);
                    BuildShoes(item);
                    break;
                case CosmeticSlot.Accessory:
                    Clear(accHeadRoot);
                    Clear(accBodyRoot);
                    BuildAccessory(item);
                    break;
            }
        }

        /// <summary>Первый лице: прячет голову и всё, что на ней. Вид от третьего лица / предпросмотр — показывает.</summary>
        public void SetFirstPerson(bool value)
        {
            if (isPreview) value = false;
            firstPerson = value;
            if (headRoot != null && headRoot.gameObject.activeSelf != !value)
                headRoot.gameObject.SetActive(!value);
        }

        private void LateUpdate()
        {
            if (isPreview || headRoot == null) return;
            FirstPersonController player = GetComponentInParent<FirstPersonController>();
            bool fp = player == null || !player.CinematicActive;
            if (fp != firstPerson) SetFirstPerson(fp);
        }

        // =====================================================================
        //  Голова (базовые черты лица) — волосы, борода, шляпы и очки собираются слотами
        // =====================================================================

        private void BuildFace()
        {
            MaterialLibrary M = w.M;
            Material skin = M.Colored(SkinColor);
            Material skinShade = M.Colored(SkinShadeColor);
            Material skinLight = M.Colored(SkinLightColor);
            Material eyeWhite = M.Colored(new Color(0.94f, 0.93f, 0.88f));
            Material iris = M.Colored(new Color(0.16f, 0.28f, 0.36f));
            Material pupil = M.Colored(new Color(0.03f, 0.03f, 0.035f));
            Material mouth = M.Colored(new Color(0.4f, 0.2f, 0.18f));
            Material teeth = M.Colored(new Color(0.88f, 0.85f, 0.76f));

            // Шея (в headRoot, чтобы тоже скрывалась в первом лице).
            Cyl(headRoot, "Neck", new Vector3(0f, -0.01f, 0f), new Vector3(0.115f, 0.055f, 0.115f), skinShade);

            Box(headRoot, "Head", new Vector3(0f, 0.14f, 0.01f), new Vector3(0.235f, 0.27f, 0.235f), skin);
            Box(headRoot, "CheekL", new Vector3(-0.08f, 0.11f, 0.115f), new Vector3(0.07f, 0.075f, 0.035f), skinLight);
            Box(headRoot, "CheekR", new Vector3(0.08f, 0.11f, 0.115f), new Vector3(0.07f, 0.075f, 0.035f), skinLight);
            Box(headRoot, "Chin", new Vector3(0f, 0.015f, 0.04f), new Vector3(0.17f, 0.055f, 0.17f), skin);
            Box(headRoot, "JawLine", new Vector3(0f, 0.04f, 0.095f), new Vector3(0.18f, 0.05f, 0.06f), skinShade);
            Box(headRoot, "NoseBridge", new Vector3(0f, 0.16f, 0.138f), new Vector3(0.042f, 0.085f, 0.045f), skin);
            Box(headRoot, "NoseTip", new Vector3(0f, 0.118f, 0.155f), new Vector3(0.055f, 0.04f, 0.05f), skinLight);
            Box(headRoot, "EarL", new Vector3(-0.128f, 0.14f, 0f), new Vector3(0.035f, 0.075f, 0.055f), skin);
            Box(headRoot, "EarR", new Vector3(0.128f, 0.14f, 0f), new Vector3(0.035f, 0.075f, 0.055f), skin);
            Box(headRoot, "EarInL", new Vector3(-0.145f, 0.14f, 0.005f), new Vector3(0.012f, 0.04f, 0.03f), skinShade);
            Box(headRoot, "EarInR", new Vector3(0.145f, 0.14f, 0.005f), new Vector3(0.012f, 0.04f, 0.03f), skinShade);

            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 0.058f;
                Box(headRoot, "EyeWhite", new Vector3(x, 0.17f, 0.122f), new Vector3(0.058f, 0.038f, 0.022f), eyeWhite);
                Box(headRoot, "Iris", new Vector3(x, 0.17f, 0.134f), new Vector3(0.026f, 0.028f, 0.014f), iris);
                Box(headRoot, "Pupil", new Vector3(x, 0.17f, 0.142f), new Vector3(0.013f, 0.018f, 0.01f), pupil);
                Box(headRoot, "EyeGlint", new Vector3(x + 0.007f, 0.177f, 0.148f), new Vector3(0.006f, 0.006f, 0.006f), eyeWhite);
                BoxE(headRoot, "UpperLid", new Vector3(x, 0.19f, 0.126f), new Vector3(0.064f, 0.012f, 0.02f), new Vector3(0f, 0f, side * -4f), skinShade);
            }

            Box(headRoot, "Mouth", new Vector3(0f, 0.07f, 0.128f), new Vector3(0.09f, 0.018f, 0.016f), mouth);
            BoxE(headRoot, "MouthSmileL", new Vector3(-0.045f, 0.078f, 0.129f), new Vector3(0.025f, 0.018f, 0.016f), new Vector3(0f, 0f, -22f), mouth);
            BoxE(headRoot, "MouthSmileR", new Vector3(0.045f, 0.078f, 0.129f), new Vector3(0.025f, 0.018f, 0.016f), new Vector3(0f, 0f, 22f), mouth);
            Box(headRoot, "Teeth", new Vector3(0f, 0.07f, 0.136f), new Vector3(0.065f, 0.008f, 0.008f), teeth);
        }

        // =====================================================================
        //  Вспомогательные методы построения
        // =====================================================================

        private Material Col(Color c) => w.M.Colored(c);
        private Material Skin => w.M.Colored(SkinColor);
        private Material SkinShade => w.M.Colored(SkinShadeColor);

        private static Transform Child(Transform parent, string name, Vector3 localPos)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            return go.transform;
        }

        private static Transform ChildEuler(Transform parent, string name, Vector3 localPos, Vector3 euler)
        {
            Transform t = Child(parent, name, localPos);
            t.localRotation = Quaternion.Euler(euler);
            return t;
        }

        private static void Clear(Transform root)
        {
            if (root == null) return;
            for (int i = root.childCount - 1; i >= 0; i--)
            {
                GameObject go = root.GetChild(i).gameObject;
                go.SetActive(false);
                Destroy(go);
            }
        }

        private GameObject Box(Transform parent, string name, Vector3 pos, Vector3 size, Material mat)
        {
            GameObject go = w.Prim(name, pos, size, mat, parent, false);
            go.layer = layer;
            return go;
        }

        private GameObject BoxE(Transform parent, string name, Vector3 pos, Vector3 size, Vector3 euler, Material mat)
        {
            GameObject go = w.PrimEuler(name, pos, size, euler, mat, parent, false);
            go.layer = layer;
            return go;
        }

        private GameObject Ball(Transform parent, string name, Vector3 pos, Vector3 size, Material mat)
        {
            GameObject go = w.Shape(PrimitiveType.Sphere, name, pos, size, mat, parent, false);
            go.layer = layer;
            return go;
        }

        private GameObject Cyl(Transform parent, string name, Vector3 pos, Vector3 size, Material mat)
        {
            GameObject go = w.Shape(PrimitiveType.Cylinder, name, pos, size, mat, parent, false);
            go.layer = layer;
            return go;
        }

        private GameObject CylE(Transform parent, string name, Vector3 pos, Vector3 size, Vector3 euler, Material mat)
        {
            GameObject go = w.ShapeEuler(PrimitiveType.Cylinder, name, pos, size, euler, mat, parent, false);
            go.layer = layer;
            return go;
        }
    }
}
