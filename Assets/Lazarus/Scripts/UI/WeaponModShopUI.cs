using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Lazarus
{
    /// <summary>Предложение бронежилетов в третьем ларьке.</summary>
    public class ArmorOffer
    {
        public string id;
        public string name;
        public string description;
        public float armor;
        public int price;
    }

    /// <summary>
    /// Ассортимент бронежилетов: пополняется каждые 5 минут на 1–5 штук случайно.
    /// Броня не складывается: покупка выставляет значение брони по лучшему жилету (Health.EquipArmor).
    /// </summary>
    public static class ArmorShop
    {
        public const float RestockInterval = 300f;
        public const int MaxStock = 8;

        public static readonly ArmorOffer[] Offers =
        {
            new ArmorOffer
            {
                id = "light", name = "Лёгкий бронежилет", armor = 25f, price = 180,
                description = "Кевларовый жилет скрытого ношения: 25 брони, почти не сковывает движение."
            },
            new ArmorOffer
            {
                id = "medium", name = "Средний бронежилет", armor = 50f, price = 420,
                description = "Бронежилет с керамической плитой: 50 брони, держит очередь и когти."
            },
            new ArmorOffer
            {
                id = "heavy", name = "Полутяжёлый бронежилет", armor = 75f, price = 780,
                description = "Усиленный жилет со стальными пластинами: 75 брони — максимум, что можно унести."
            }
        };

        private static readonly int[] stock = new int[Offers.Length];
        private static float nextRestock;
        private static bool initialized;

        public static int StockOf(int index)
        {
            Tick();
            return index >= 0 && index < stock.Length ? stock[index] : 0;
        }

        public static float SecondsToRestock
        {
            get
            {
                Tick();
                return Mathf.Max(0f, nextRestock - Time.time);
            }
        }

        public static void Reset()
        {
            for (int i = 0; i < stock.Length; i++) stock[i] = Random.Range(1, 6);
            nextRestock = Time.time + RestockInterval;
            initialized = true;
        }

        public static void Tick()
        {
            if (!initialized)
            {
                Reset();
                return;
            }
            if (Time.time >= nextRestock) Restock();
        }

        public static void Restock()
        {
            for (int i = 0; i < stock.Length; i++)
                stock[i] = Mathf.Min(MaxStock, stock[i] + Random.Range(1, 6));
            nextRestock = Time.time + RestockInterval;
        }

        public static bool Buy(int index, out string message)
        {
            Tick();
            if (index < 0 || index >= Offers.Length)
            {
                message = "Жилет не найден.";
                return false;
            }

            ArmorOffer offer = Offers[index];
            if (stock[index] <= 0)
            {
                message = "«" + offer.name + "» распродан. Пополнение через " + Mathf.CeilToInt(Mathf.Max(0f, nextRestock - Time.time)) + " с.";
                return false;
            }

            Health hp = Game.Player != null ? Game.Player.health : null;
            if (hp == null || hp.IsDead)
            {
                message = "Игрок недоступен.";
                return false;
            }

            if (hp.armor >= offer.armor - 0.5f)
            {
                message = "У тебя уже броня не хуже (" + Mathf.CeilToInt(hp.armor) + "). Жилеты не складываются — бери крепче, когда текущий износится.";
                return false;
            }

            if (Game.Coins < offer.price)
            {
                message = "Не хватает монет: нужно " + offer.price + ", есть " + Game.Coins + ".";
                return false;
            }

            float before = hp.armor;
            Game.Coins -= offer.price;
            stock[index]--;
            hp.EquipArmor(offer.armor);
            message = "Куплен «" + offer.name + "» за " + offer.price + " монет: броня " +
                      Mathf.CeilToInt(before) + " → " + Mathf.CeilToInt(hp.armor) + " (гасит 65% урона).";
            return true;
        }
    }

    /// <summary>
    /// Третий ларек лагеря — мастерская модификаций и бронежилетов (по образцу гардероба):
    /// слева категории, в центре список из 12 предметов, справа — живой 3D-предпросмотр оружия
    /// с выбранной деталью и подробные характеристики «сейчас → станет».
    /// Вкладка «Бронежилеты»: лёгкий (25), средний (50), полутяжёлый (75), пополнение каждые 5 минут.
    /// </summary>
    public class WeaponModShopUI : MonoBehaviour
    {
        private enum Mode { Main, Mods, Armor }

        private class UiButton
        {
            public RectTransform rect;
            public Image image;
            public Text label;
            public Color idle;
            public Color hover;
            public System.Action action;
        }

        public static bool IsOpen { get; private set; }
        public static int ClosedFrame { get; private set; } = -1;

        private const int PreviewLayer = 31;
        private static readonly Vector3 PreviewOrigin = new Vector3(40f, -300f, 0f);

        private readonly List<UiButton> buttons = new List<UiButton>();
        private readonly List<UiButton> categoryButtons = new List<UiButton>();
        private readonly List<UiButton> itemButtons = new List<UiButton>();
        private readonly List<UiButton> armorButtons = new List<UiButton>();

        private GameObject root;
        private RectTransform mainView;
        private RectTransform modsView;
        private RectTransform armorView;

        private Text currencyText;
        private Text feedbackText;
        private Text footerText;
        private Text greetingText;
        private Text mainSummaryText;
        private Text weaponText;
        private Text weaponSummaryText;
        private Text modDetailText;
        private Text itemCounterText;
        private Text armorInfoText;
        private Text armorRestockText;
        private Text armorDetailText;

        private RawImage previewImage;
        private RenderTexture previewTexture;
        private Camera previewCamera;
        private GameObject previewLightKey;
        private GameObject previewLightFill;
        private Transform previewPivot;
        private Transform previewModelRoot;
        private string previewKey = string.Empty;
        private float previewTime;

        private Mode mode = Mode.Main;
        private int categoryIndex;
        private int itemIndex;
        private int armorIndex;
        private string feedback = string.Empty;
        private int openedFrame = -1;

        private static readonly Color IdleNormal = new Color(0.13f, 0.14f, 0.16f, 0.98f);
        private static readonly Color HoverNormal = new Color(0.22f, 0.24f, 0.28f, 1f);
        private static readonly Color IdleSelected = new Color(0.3f, 0.21f, 0.07f, 1f);
        private static readonly Color HoverSelected = new Color(0.42f, 0.3f, 0.1f, 1f);

        private void Awake()
        {
            Build();
        }

        private void OnDestroy()
        {
            if (previewCamera != null) previewCamera.targetTexture = null;
            if (previewTexture != null) Destroy(previewTexture);
            if (IsOpen)
            {
                IsOpen = false;
                Time.timeScale = 1f;
            }
        }

        private void Build()
        {
            var canvasGo = new GameObject("Lazarus Mod Shop", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);

            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 205;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            Image dim = Panel("Dim", canvasGo.transform, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero,
                new Color(0f, 0f, 0f, 0.68f));
            dim.rectTransform.anchorMin = Vector2.zero;
            dim.rectTransform.anchorMax = Vector2.one;
            dim.rectTransform.offsetMin = Vector2.zero;
            dim.rectTransform.offsetMax = Vector2.zero;

            // Панель 1280 x 800, координаты элементов — от центра панели.
            Image panel = Panel("Panel", canvasGo.transform, new Vector2(0.5f, 0.5f),
                new Vector2(-640f, -400f), new Vector2(640f, 400f), new Color(0.07f, 0.072f, 0.078f, 0.975f));

            Panel("TopLine", panel.transform, new Vector2(0.5f, 0.5f),
                new Vector2(-610f, 372f), new Vector2(610f, 377f), new Color(1f, 0.66f, 0.18f, 0.95f));
            Panel("BottomLine", panel.transform, new Vector2(0.5f, 0.5f),
                new Vector2(-610f, -376f), new Vector2(610f, -371f), new Color(1f, 0.66f, 0.18f, 0.6f));
            for (int sx = -1; sx <= 1; sx += 2)
            {
                for (int sy = -1; sy <= 1; sy += 2)
                {
                    Panel("CornerRivet" + sx + "_" + sy, panel.transform, new Vector2(0.5f, 0.5f),
                        new Vector2(sx * 600f - 6f, sy * 356f - 6f), new Vector2(sx * 600f + 6f, sy * 356f + 6f),
                        new Color(0.82f, 0.55f, 0.16f, 0.9f));
                }
            }

            Label("Title", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-600f, 322f),
                new Vector2(600f, 368f), 32, new Color(1f, 0.78f, 0.32f), TextAnchor.MiddleCenter,
                "МАСТЕРСКАЯ МОДИФИКАЦИЙ И БРОНИ");
            Label("Subtitle", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-600f, 292f),
                new Vector2(600f, 320f), 17, new Color(0.72f, 0.76f, 0.82f), TextAnchor.MiddleCenter,
                "Третий ларек · 7 категорий по 12 предметов · 84 модификации · бронежилеты 25 / 50 / 75");

            currencyText = Label("Currency", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-610f, 252f),
                new Vector2(610f, 286f), 20, new Color(0.95f, 0.86f, 0.58f), TextAnchor.MiddleCenter, string.Empty);

            feedbackText = Label("Feedback", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-610f, -318f),
                new Vector2(610f, -268f), 19, new Color(1f, 0.86f, 0.45f), TextAnchor.MiddleCenter, string.Empty);
            feedbackText.lineSpacing = 1.05f;

            footerText = Label("Footer", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-610f, -368f),
                new Vector2(610f, -330f), 17, new Color(0.68f, 0.76f, 0.84f), TextAnchor.MiddleCenter, string.Empty);

            BuildMainView(panel.transform);
            BuildModsView(panel.transform);
            BuildArmorView(panel.transform);

            root = canvasGo;
            root.SetActive(false);

            BuildPreviewStage();
        }

        // ------------------------------------------------------------------
        //  Три экрана
        // ------------------------------------------------------------------

        private void BuildMainView(Transform parent)
        {
            mainView = NewView(parent, "MainView");

            greetingText = Label("Greeting", mainView, new Vector2(0.5f, 0.5f), new Vector2(-560f, 60f),
                new Vector2(560f, 236f), 22, new Color(0.93f, 0.95f, 0.97f), TextAnchor.MiddleCenter, string.Empty);
            greetingText.lineSpacing = 1.16f;

            mainSummaryText = Label("Summary", mainView, new Vector2(0.5f, 0.5f), new Vector2(-560f, 0f),
                new Vector2(560f, 58f), 18, new Color(0.74f, 0.84f, 0.9f), TextAnchor.MiddleCenter, string.Empty);
            mainSummaryText.lineSpacing = 1.1f;

            MakeButton(mainView, "ModsButton", new Vector2(-380f, -44f), new Vector2(380f, 26f),
                new Color(0.2f, 0.15f, 0.07f, 0.98f), new Color(0.34f, 0.25f, 0.1f, 1f),
                "[1]   МОДИФИКАЦИИ ОРУЖИЯ   ·   7 категорий × 12 предметов", 26, new Color(1f, 0.82f, 0.4f), OpenMods);

            MakeButton(mainView, "ArmorButton", new Vector2(-380f, -136f), new Vector2(380f, -66f),
                new Color(0.1f, 0.15f, 0.19f, 0.98f), new Color(0.15f, 0.25f, 0.32f, 1f),
                "[2]   БРОНЕЖИЛЕТЫ   ·   25 / 50 / 75 брони", 26, new Color(0.6f, 0.88f, 1f), OpenArmor);

            MakeButton(mainView, "ExitButton", new Vector2(-380f, -228f), new Vector2(380f, -158f),
                new Color(0.17f, 0.09f, 0.09f, 0.98f), new Color(0.3f, 0.13f, 0.12f, 1f),
                "[3]   ВЫЙТИ", 26, new Color(1f, 0.62f, 0.55f), Close);

            Label("MainHint", mainView, new Vector2(0.5f, 0.5f), new Vector2(-560f, -266f),
                new Vector2(560f, -238f), 17, new Color(0.66f, 0.7f, 0.75f), TextAnchor.MiddleCenter,
                "Клавиши 1 / 2 / 3 или клик мышью по кнопке");
        }

        private void BuildModsView(Transform parent)
        {
            modsView = NewView(parent, "ModsView");

            MakeButton(modsView, "ModsBack", new Vector2(-620f, 214f), new Vector2(-455f, 248f),
                new Color(0.12f, 0.13f, 0.15f, 0.98f), new Color(0.2f, 0.22f, 0.26f, 1f),
                "← [Esc / E] Назад", 16, new Color(0.82f, 0.86f, 0.9f), BackToMain);

            weaponText = Label("WeaponInfo", modsView, new Vector2(0.5f, 0.5f), new Vector2(-445f, 212f),
                new Vector2(620f, 250f), 18, new Color(0.94f, 0.9f, 0.8f), TextAnchor.MiddleRight, string.Empty);

            // Слева — 7 категорий.
            for (int i = 0; i < WeaponMods.Count; i++)
            {
                int index = i;
                float yMax = 198f - i * 52f;
                float yMin = yMax - 46f;
                UiButton b = MakeButton(modsView, "ModCategory" + i, new Vector2(-620f, yMin), new Vector2(-365f, yMax),
                    IdleNormal, HoverNormal, string.Empty, 17, new Color(0.95f, 0.95f, 0.95f),
                    () => SelectCategory(index), TextAnchor.MiddleLeft);
                b.label.horizontalOverflow = HorizontalWrapMode.Overflow;
                categoryButtons.Add(b);
            }

            weaponSummaryText = Label("WeaponSummary", modsView, new Vector2(0.5f, 0.5f), new Vector2(-620f, -254f),
                new Vector2(-365f, -166f), 13, new Color(0.72f, 0.82f, 0.88f), TextAnchor.UpperLeft, string.Empty);
            weaponSummaryText.lineSpacing = 1.08f;

            MakeButton(modsView, "CycleWeapon", new Vector2(-620f, -296f), new Vector2(-365f, -262f),
                new Color(0.13f, 0.15f, 0.13f, 0.98f), new Color(0.2f, 0.25f, 0.2f, 1f),
                "[Tab] Сменить оружие в руках", 16, new Color(0.85f, 0.95f, 0.8f), CycleWeapon);

            // В центре — 12 предметов выбранной категории.
            for (int i = 0; i < WeaponMods.MaxTier; i++)
            {
                int index = i;
                float yMax = 200f - i * 32f;
                float yMin = yMax - 28f;
                UiButton b = MakeButton(modsView, "ModItem" + i, new Vector2(-352f, yMin), new Vector2(-45f, yMax),
                    IdleNormal, HoverNormal, string.Empty, 13, new Color(0.9f, 0.92f, 0.95f),
                    () => SelectItem(index), TextAnchor.MiddleLeft);
                b.label.horizontalOverflow = HorizontalWrapMode.Overflow;
                itemButtons.Add(b);
            }

            itemCounterText = Label("ItemCounter", modsView, new Vector2(0.5f, 0.5f), new Vector2(-352f, -204f),
                new Vector2(-45f, -184f), 13, new Color(0.62f, 0.68f, 0.74f), TextAnchor.MiddleCenter, string.Empty);

            // Справа сверху — живой предпросмотр оружия с установленной деталью.
            Panel("PreviewBack", modsView, new Vector2(0.5f, 0.5f),
                new Vector2(-35f, 10f), new Vector2(620f, 200f), new Color(0.035f, 0.04f, 0.05f, 1f));
            Panel("PreviewLineT", modsView, new Vector2(0.5f, 0.5f),
                new Vector2(-35f, 200f), new Vector2(620f, 203f), new Color(1f, 0.66f, 0.18f, 0.65f));
            Panel("PreviewLineB", modsView, new Vector2(0.5f, 0.5f),
                new Vector2(-35f, 7f), new Vector2(620f, 10f), new Color(1f, 0.66f, 0.18f, 0.65f));

            var rawGo = new GameObject("PreviewImage", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
            rawGo.transform.SetParent(modsView, false);
            var rawRect = (RectTransform)rawGo.transform;
            rawRect.anchorMin = new Vector2(0.5f, 0.5f);
            rawRect.anchorMax = new Vector2(0.5f, 0.5f);
            rawRect.offsetMin = new Vector2(-31f, 14f);
            rawRect.offsetMax = new Vector2(616f, 196f);
            previewImage = rawGo.GetComponent<RawImage>();
            previewImage.raycastTarget = false;
            previewImage.color = Color.white;

            // Справа снизу — характеристики выбранного предмета.
            Panel("ModDetailBg", modsView, new Vector2(0.5f, 0.5f), new Vector2(-35f, -206f), new Vector2(620f, 2f),
                new Color(0.1f, 0.105f, 0.115f, 0.98f));
            Panel("ModDetailAccent", modsView, new Vector2(0.5f, 0.5f), new Vector2(-35f, -206f), new Vector2(-29f, 2f),
                new Color(1f, 0.66f, 0.18f, 0.9f));

            modDetailText = Label("ModDetail", modsView, new Vector2(0.5f, 0.5f), new Vector2(-22f, -200f),
                new Vector2(610f, -4f), 15, Color.white, TextAnchor.UpperLeft, string.Empty);
            modDetailText.lineSpacing = 1.05f;

            MakeButton(modsView, "InstallMod", new Vector2(-35f, -256f), new Vector2(620f, -212f),
                new Color(0.22f, 0.16f, 0.07f, 0.98f), new Color(0.36f, 0.26f, 0.1f, 1f),
                "[Enter / Пробел]  Установить выбранный предмет", 21, new Color(1f, 0.86f, 0.5f), DoInstallMod);
        }

        private void BuildArmorView(Transform parent)
        {
            armorView = NewView(parent, "ArmorView");

            MakeButton(armorView, "ArmorBack", new Vector2(-620f, 212f), new Vector2(-430f, 252f),
                new Color(0.12f, 0.13f, 0.15f, 0.98f), new Color(0.2f, 0.22f, 0.26f, 1f),
                "← [Esc / E] Назад", 18, new Color(0.82f, 0.86f, 0.9f), BackToMain);

            armorRestockText = Label("ArmorRestock", armorView, new Vector2(0.5f, 0.5f), new Vector2(-410f, 212f),
                new Vector2(620f, 252f), 18, new Color(0.7f, 0.82f, 0.9f), TextAnchor.MiddleRight, string.Empty);

            armorInfoText = Label("ArmorInfo", armorView, new Vector2(0.5f, 0.5f), new Vector2(-600f, 150f),
                new Vector2(600f, 200f), 21, new Color(0.92f, 0.94f, 0.97f), TextAnchor.MiddleCenter, string.Empty);

            for (int i = 0; i < ArmorShop.Offers.Length; i++)
            {
                int index = i;
                float yMax = 122f - i * 82f;
                float yMin = yMax - 68f;
                UiButton b = MakeButton(armorView, "ArmorOffer" + i, new Vector2(-600f, yMin), new Vector2(600f, yMax),
                    new Color(0.1f, 0.14f, 0.18f, 0.98f), new Color(0.15f, 0.24f, 0.31f, 1f),
                    string.Empty, 22, new Color(0.9f, 0.95f, 1f), () => BuyArmor(index), TextAnchor.MiddleLeft);
                armorButtons.Add(b);
            }

            Panel("ArmorDetailBg", armorView, new Vector2(0.5f, 0.5f), new Vector2(-600f, -236f), new Vector2(600f, -120f),
                new Color(0.1f, 0.105f, 0.115f, 0.98f));
            armorDetailText = Label("ArmorDetail", armorView, new Vector2(0.5f, 0.5f), new Vector2(-584f, -230f),
                new Vector2(584f, -126f), 19, Color.white, TextAnchor.MiddleCenter, string.Empty);
            armorDetailText.lineSpacing = 1.12f;

            Label("ArmorHint", armorView, new Vector2(0.5f, 0.5f), new Vector2(-620f, -264f), new Vector2(620f, -240f),
                16, new Color(0.62f, 0.66f, 0.72f), TextAnchor.MiddleCenter,
                "A / D или ← / → — выбрать · Enter — купить выбранный · 1 / 2 / 3 или клик — купить сразу · Esc / E — назад");
        }

        private void BuildPreviewStage()
        {
            if (Game.Materials == null) return;

            var pivotGo = new GameObject("WeaponPreviewPivot");
            pivotGo.transform.SetParent(transform, false);
            pivotGo.transform.position = PreviewOrigin;
            previewPivot = pivotGo.transform;

            previewTexture = new RenderTexture(900, 330, 24, RenderTextureFormat.ARGB32);
            previewTexture.name = "WeaponModPreviewRT";
            previewTexture.antiAliasing = 2;
            previewTexture.Create();

            var camGo = new GameObject("WeaponModPreviewCamera");
            camGo.transform.SetParent(transform, false);
            camGo.transform.position = PreviewOrigin + new Vector3(2.25f, 0.85f, 1.75f);
            camGo.transform.LookAt(PreviewOrigin + new Vector3(0f, 0.03f, 0.05f));
            previewCamera = camGo.AddComponent<Camera>();
            previewCamera.fieldOfView = 26f;
            previewCamera.nearClipPlane = 0.05f;
            previewCamera.farClipPlane = 9f;
            previewCamera.cullingMask = 1 << PreviewLayer;
            previewCamera.clearFlags = CameraClearFlags.SolidColor;
            previewCamera.backgroundColor = new Color(0.055f, 0.062f, 0.075f, 1f);
            previewCamera.targetTexture = previewTexture;
            previewCamera.depth = -6f;
            previewCamera.allowHDR = false;
            previewCamera.enabled = false;

            previewImage.texture = previewTexture;

            previewLightKey = MakePreviewLight("WeaponPreviewKey", PreviewOrigin + new Vector3(1.6f, 2.0f, 1.7f),
                new Color(1f, 0.93f, 0.82f), 2.6f, 8f);
            previewLightFill = MakePreviewLight("WeaponPreviewFill", PreviewOrigin + new Vector3(-1.4f, 0.4f, -1.6f),
                new Color(0.55f, 0.7f, 1f), 1.4f, 8f);
        }

        private GameObject MakePreviewLight(string name, Vector3 position, Color color, float intensity, float range)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.position = position;
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
            go.SetActive(false);
            return go;
        }

        private static void SetLayerRecursive(GameObject go, int layer)
        {
            go.layer = layer;
            for (int i = 0; i < go.transform.childCount; i++)
                SetLayerRecursive(go.transform.GetChild(i).gameObject, layer);
        }

        // ------------------------------------------------------------------
        //  UI-элементы
        // ------------------------------------------------------------------

        private static RectTransform NewView(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return rect;
        }

        private static Image Panel(string name, Transform parent, Vector2 anchor, Vector2 min, Vector2 max, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.offsetMin = min;
            rect.offsetMax = max;

            var image = go.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static Text Label(string name, Transform parent, Vector2 anchor, Vector2 min, Vector2 max,
            int size, Color color, TextAnchor alignment, string content)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.offsetMin = min;
            rect.offsetMax = max;

            var text = go.GetComponent<Text>();
            text.font = UiFonts.Get();
            text.fontSize = size;
            text.color = color;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.supportRichText = true;
            text.raycastTarget = false;
            text.text = content;
            return text;
        }

        private UiButton MakeButton(Transform parent, string name, Vector2 min, Vector2 max,
            Color idle, Color hover, string text, int size, Color textColor, System.Action action,
            TextAnchor alignment = TextAnchor.MiddleCenter)
        {
            Image image = Panel(name, parent, new Vector2(0.5f, 0.5f), min, max, idle);
            image.raycastTarget = false;

            float halfW = (max.x - min.x) * 0.5f;
            float halfH = (max.y - min.y) * 0.5f;

            Panel(name + "AccentL", image.transform, new Vector2(0.5f, 0.5f),
                new Vector2(-halfW + 2f, -halfH + 5f), new Vector2(-halfW + 6f, halfH - 5f),
                new Color(hover.r + 0.12f, hover.g + 0.08f, hover.b + 0.04f, 0.9f));

            Text label = Label(name + "Label", image.transform, new Vector2(0.5f, 0.5f),
                new Vector2(-halfW + 14f, -halfH + 2f), new Vector2(halfW - 8f, halfH - 2f),
                size, textColor, alignment, text);

            var button = new UiButton
            {
                rect = (RectTransform)image.transform,
                image = image,
                label = label,
                idle = idle,
                hover = hover,
                action = action
            };
            buttons.Add(button);
            return button;
        }

        // ------------------------------------------------------------------
        //  Открытие / закрытие
        // ------------------------------------------------------------------

        public void Open()
        {
            if (IsOpen) return;

            ArmorShop.Tick();
            IsOpen = true;
            openedFrame = Time.frameCount;
            mode = Mode.Main;
            feedback = string.Empty;
            categoryIndex = 0;
            armorIndex = 0;
            itemIndex = DefaultItemIndex(ActiveSlot, WeaponMods.Categories[0].category);
            previewKey = string.Empty;
            root.SetActive(true);
            if (previewCamera != null) previewCamera.enabled = true;
            if (previewLightKey != null) previewLightKey.SetActive(true);
            if (previewLightFill != null) previewLightFill.SetActive(true);
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Refresh();
        }

        public void Close()
        {
            if (!IsOpen) return;

            IsOpen = false;
            ClosedFrame = Time.frameCount;
            root.SetActive(false);
            if (previewCamera != null) previewCamera.enabled = false;
            if (previewLightKey != null) previewLightKey.SetActive(false);
            if (previewLightFill != null) previewLightFill.SetActive(false);
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private static WeaponController.Slot ActiveSlot => Game.Weapons != null ? Game.Weapons.ActiveSlot : null;

        private static int DefaultItemIndex(WeaponController.Slot slot, ModCategory category)
        {
            if (slot == null) return 0;
            int cap = WeaponMods.MaxTierFor(slot.def, category);
            int current = slot.ModLevel(category);
            if (cap <= 0) return 0;
            int next = current < cap ? current + 1 : Mathf.Max(1, current);
            return Mathf.Clamp(next - 1, 0, WeaponMods.MaxTier - 1);
        }

        private void OpenMods()
        {
            mode = Mode.Mods;
            feedback = string.Empty;
            categoryIndex = Mathf.Clamp(categoryIndex, 0, WeaponMods.Count - 1);
            itemIndex = DefaultItemIndex(ActiveSlot, WeaponMods.Categories[categoryIndex].category);
            Refresh();
        }

        private void OpenArmor()
        {
            mode = Mode.Armor;
            feedback = string.Empty;
            Refresh();
        }

        private void BackToMain()
        {
            mode = Mode.Main;
            feedback = string.Empty;
            Refresh();
        }

        private void SelectCategory(int index)
        {
            categoryIndex = Mathf.Clamp(index, 0, WeaponMods.Count - 1);
            itemIndex = DefaultItemIndex(ActiveSlot, WeaponMods.Categories[categoryIndex].category);
            feedback = string.Empty;
            Refresh();
        }

        private void SelectItem(int index)
        {
            itemIndex = Mathf.Clamp(index, 0, WeaponMods.MaxTier - 1);
            feedback = string.Empty;
            Refresh();
        }

        private void MoveItem(int step)
        {
            SelectItem(itemIndex + step);
        }

        private void SelectArmor(int index)
        {
            armorIndex = Mathf.Clamp(index, 0, ArmorShop.Offers.Length - 1);
            feedback = string.Empty;
            Refresh();
        }

        private void CycleWeapon()
        {
            if (Game.Weapons == null) return;
            Game.Weapons.CycleWorkbench();
            itemIndex = DefaultItemIndex(ActiveSlot, WeaponMods.Categories[Mathf.Clamp(categoryIndex, 0, WeaponMods.Count - 1)].category);
            feedback = "В руках: " + (Game.Weapons.CurrentDef != null ? Game.Weapons.CurrentDef.displayName : "—");
            Refresh();
        }

        // ------------------------------------------------------------------
        //  Обновление и ввод
        // ------------------------------------------------------------------

        private void Update()
        {
            ArmorShop.Tick();
            if (!IsOpen) return;

            // Медленный поворот оружия на стенде (пауза не мешает — время неигровое).
            previewTime += Mathf.Min(0.05f, Time.unscaledDeltaTime);
            if (previewPivot != null)
                previewPivot.localRotation = Quaternion.Euler(8f, -25f + Mathf.Sin(previewTime * 0.6f) * 42f, 0f);

            var mouse = Mouse.current;
            Vector2 pointer = mouse != null ? mouse.position.ReadValue() : Vector2.zero;
            UpdateHover(mouse, pointer);

            if (Time.frameCount == openedFrame) return;

            if (mode == Mode.Mods && mouse != null)
            {
                float wheel = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(wheel) > 0.01f)
                {
                    MoveItem(wheel > 0f ? -1 : 1);
                    return;
                }
            }

            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                for (int i = 0; i < buttons.Count; i++)
                {
                    UiButton button = buttons[i];
                    if (button.rect == null || !button.rect.gameObject.activeInHierarchy) continue;
                    if (!RectTransformUtility.RectangleContainsScreenPoint(button.rect, pointer, null)) continue;
                    button.action?.Invoke();
                    return;
                }
            }

            var keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                if (mode == Mode.Main) Close();
                else BackToMain();
                return;
            }

            if (mode == Mode.Main)
            {
                if (keyboard.digit1Key.wasPressedThisFrame) OpenMods();
                else if (keyboard.digit2Key.wasPressedThisFrame) OpenArmor();
                else if (keyboard.digit3Key.wasPressedThisFrame || keyboard.eKey.wasPressedThisFrame) Close();
                else Refresh();
                return;
            }

            if (mode == Mode.Mods)
            {
                if (keyboard.eKey.wasPressedThisFrame || keyboard.backspaceKey.wasPressedThisFrame)
                {
                    BackToMain();
                    return;
                }
                if (keyboard.digit1Key.wasPressedThisFrame) SelectCategory(0);
                else if (keyboard.digit2Key.wasPressedThisFrame) SelectCategory(1);
                else if (keyboard.digit3Key.wasPressedThisFrame) SelectCategory(2);
                else if (keyboard.digit4Key.wasPressedThisFrame) SelectCategory(3);
                else if (keyboard.digit5Key.wasPressedThisFrame) SelectCategory(4);
                else if (keyboard.digit6Key.wasPressedThisFrame) SelectCategory(5);
                else if (keyboard.digit7Key.wasPressedThisFrame) SelectCategory(6);
                else if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame) SelectCategory(categoryIndex - 1);
                else if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame) SelectCategory(categoryIndex + 1);
                else if (keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame) MoveItem(-1);
                else if (keyboard.sKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame) MoveItem(1);
                else if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame ||
                         keyboard.spaceKey.wasPressedThisFrame)
                    DoInstallMod();
                else if (keyboard.tabKey.wasPressedThisFrame) CycleWeapon();
                else Refresh();
                return;
            }

            // Mode.Armor
            if (keyboard.eKey.wasPressedThisFrame || keyboard.backspaceKey.wasPressedThisFrame)
            {
                BackToMain();
                return;
            }
            if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame) SelectArmor(armorIndex - 1);
            else if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame) SelectArmor(armorIndex + 1);
            else if (keyboard.digit1Key.wasPressedThisFrame) BuyArmor(0);
            else if (keyboard.digit2Key.wasPressedThisFrame) BuyArmor(1);
            else if (keyboard.digit3Key.wasPressedThisFrame) BuyArmor(2);
            else if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame) BuyArmor(armorIndex);
            else Refresh();
        }

        private void UpdateHover(Mouse mouse, Vector2 pointer)
        {
            for (int i = 0; i < buttons.Count; i++)
            {
                UiButton button = buttons[i];
                if (button.rect == null || button.image == null) continue;
                bool active = button.rect.gameObject.activeInHierarchy;
                bool hover = active && mouse != null &&
                             RectTransformUtility.RectangleContainsScreenPoint(button.rect, pointer, null);
                button.image.color = hover ? button.hover : button.idle;
            }
        }

        // ------------------------------------------------------------------
        //  Действия
        // ------------------------------------------------------------------

        private void DoInstallMod()
        {
            if (Game.Weapons == null)
            {
                feedback = "Оружие не найдено.";
                Refresh();
                return;
            }

            WeaponController.Slot slot = ActiveSlot;
            if (slot == null)
            {
                feedback = "В руках нет оружия — возьми ствол, который хочешь улучшить.";
                Refresh();
                return;
            }
            if (slot.def.kind == WeaponKind.Melee)
            {
                feedback = "Холодному оружию модификации не нужны. [Tab] — взять огнестрел.";
                Refresh();
                return;
            }

            WeaponModCategory cat = WeaponMods.Categories[Mathf.Clamp(categoryIndex, 0, WeaponMods.Count - 1)];
            int current = slot.ModLevel(cat.category);
            int cap = WeaponMods.MaxTierFor(slot.def, cat.category);
            int selectedTier = Mathf.Clamp(itemIndex, 0, WeaponMods.MaxTier - 1) + 1;

            if (cap <= 0)
            {
                feedback = cat.title + " не подходит для «" + slot.def.displayName + "».";
                Refresh();
                return;
            }
            if (selectedTier > cap)
            {
                feedback = "«" + cat.tiers[selectedTier - 1].name + "» не подходит для «" + slot.def.displayName + "»: лимит категории — ур. " + cap + ".";
                Refresh();
                return;
            }
            if (selectedTier <= current)
            {
                feedback = "«" + cat.tiers[selectedTier - 1].name + "» уже установлен. Выбери следующий уровень (ур. " + Mathf.Min(current + 1, cap) + ").";
                Refresh();
                return;
            }
            if (selectedTier != current + 1)
            {
                feedback = "Сначала установи ур. " + (current + 1) + " («" + cat.tiers[current].name + "») — уровни ставятся по порядку.";
                Refresh();
                return;
            }

            Game.Weapons.TryInstallMod(cat.category, out feedback);
            if (slot.ModLevel(cat.category) >= cap)
                itemIndex = Mathf.Clamp(cap - 1, 0, WeaponMods.MaxTier - 1);
            else
                itemIndex = Mathf.Clamp(current + 1, 0, WeaponMods.MaxTier - 1);
            Refresh();
        }

        private void BuyArmor(int index)
        {
            ArmorShop.Buy(index, out feedback);
            armorIndex = Mathf.Clamp(index, 0, ArmorShop.Offers.Length - 1);
            Refresh();
        }

        // ------------------------------------------------------------------
        //  Отображение
        // ------------------------------------------------------------------

        private void Refresh()
        {
            if (root == null || currencyText == null) return;

            mainView.gameObject.SetActive(mode == Mode.Main);
            modsView.gameObject.SetActive(mode == Mode.Mods);
            armorView.gameObject.SetActive(mode == Mode.Armor);

            currencyText.text = "МОНЕТЫ: " + Game.Coins + "     МЕТАЛЛОЛОМ: " + Game.Scrap +
                                "     ВОЛНА: " + (Game.Waves != null ? Game.Waves.roundNumber : 1);
            feedbackText.text = feedback;

            switch (mode)
            {
                case Mode.Main:
                    footerText.text = "[1] Модификации    [2] Бронежилеты    [3 / E / Esc] Выйти    ·    клик мышью по кнопке";
                    RefreshMain();
                    break;
                case Mode.Mods:
                    footerText.text = "[1–7 / A–D] Категория    [W–S / колесо] Предмет    [Enter] Установить    [Tab] Оружие    [Esc] Назад";
                    RefreshMods();
                    RefreshPreview();
                    break;
                case Mode.Armor:
                    footerText.text = "[A / D] Выбор    [Enter] Купить    [1 / 2 / 3] Купить сразу    [E / Esc] Назад";
                    RefreshArmor();
                    break;
            }
        }

        private void RefreshMain()
        {
            WeaponController.Slot slot = ActiveSlot;
            Health hp = Game.Player != null ? Game.Player.health : null;

            greetingText.text =
                "Оружейник: «Стволы не продаю — довожу до ума то, что у тебя в руках.\n" +
                "Магазины, перезарядка, глушители, приклады, оптика, дуло и УСМ — семь категорий по двенадцать предметов.\n" +
                "Каждый предмет меняет реальные характеристики ствола и сразу появляется на модели в руках.\n" +
                "Чем реже оружие, тем дороже его модернизация; легендарное — самое дорогое.\n" +
                "А ещё есть бронежилеты: лёгкий, средний и полутяжёлый. Заходи, примерь».";

            string weaponLine = slot == null
                ? "В руках нет оружия."
                : "В руках: " + slot.def.displayName + "   ·   урон " + Mathf.RoundToInt(slot.def.damage * slot.DamageMultiplier) +
                  "   ·   магазин " + slot.EffectiveMagazine(slot.def) +
                  "   ·   " + Mathf.RoundToInt(60f / slot.FireInterval(slot.def)) + " выстр./мин";
            string armorLine = hp != null && hp.armor > 0.5f
                ? "Броня: " + Mathf.CeilToInt(hp.armor) + " / " + Mathf.CeilToInt(hp.maxArmor) + " (гасит 65% урона)"
                : "Броня: нет — купи жилет во вкладке «Бронежилеты»";
            mainSummaryText.text = weaponLine + "\n" + armorLine;
        }

        private static string SignColor(float value)
        {
            return value > 0.5f ? "#9fe08f" : (value < -0.5f ? "#ff8a70" : "#c8d0d8");
        }

        private void RefreshMods()
        {
            WeaponController.Slot slot = ActiveSlot;
            WeaponModCategory[] cats = WeaponMods.Categories;
            categoryIndex = Mathf.Clamp(categoryIndex, 0, cats.Length - 1);
            itemIndex = Mathf.Clamp(itemIndex, 0, WeaponMods.MaxTier - 1);
            WeaponModCategory cat = cats[categoryIndex];
            WeaponModTier selected = cat.tiers[itemIndex];
            int wave = Game.Waves != null ? Game.Waves.roundNumber : 1;

            if (slot != null)
            {
                float priceMul = WeaponMods.PriceMultiplier(slot.def);
                weaponText.text = "В руках: <b>" + slot.def.displayName + "</b>   ·   " + WeaponDatabase.RarityName(slot.def.rarity) +
                                  "   ·   цена модов ×" + priceMul.ToString("0.0#") +
                                  (slot.def.kind == WeaponKind.Melee ? "   ·   холодное оружие" : string.Empty);
            }
            else
            {
                weaponText.text = "В руках нет оружия — возьми ствол, который хочешь улучшить.";
            }

            int capSelected = slot != null ? WeaponMods.MaxTierFor(slot.def, cat.category) : 0;
            for (int i = 0; i < categoryButtons.Count && i < cats.Length; i++)
            {
                UiButton b = categoryButtons[i];
                WeaponModCategory c = cats[i];
                int ccap = slot != null ? WeaponMods.MaxTierFor(slot.def, c.category) : 0;
                int lvl = slot != null ? slot.ModLevel(c.category) : 0;
                bool selectedCat = i == categoryIndex;
                b.idle = selectedCat ? IdleSelected : IdleNormal;
                b.hover = selectedCat ? HoverSelected : HoverNormal;
                b.label.color = selectedCat ? new Color(1f, 0.88f, 0.5f) : new Color(0.86f, 0.88f, 0.92f);
                string lvlText = slot == null ? "—" : (ccap <= 0 ? "не подходит" : "ур. " + lvl + " / " + ccap);
                b.label.text = "[" + (i + 1) + "] " + c.shortTitle + "\n      " + lvlText;
            }

            // Строки списка предметов.
            int currentTier = slot != null ? slot.ModLevel(cat.category) : 0;
            for (int i = 0; i < itemButtons.Count; i++)
            {
                UiButton b = itemButtons[i];
                WeaponModTier t = cat.tiers[i];
                bool selectedRow = i == itemIndex;
                bool installed = slot != null && t.tier <= currentTier;
                bool next = slot != null && t.tier == currentTier + 1 && t.tier <= capSelected;
                bool fits = slot != null && t.tier <= capSelected;
                string marker = selectedRow ? "▶ " : "   ";
                string state = installed ? "  ✓" : (next ? "  →" : (slot != null && !fits ? "  ✕" : string.Empty));
                b.label.text = marker + t.tier.ToString("00") + "  " + t.name + state;
                b.idle = selectedRow ? IdleSelected : (installed ? new Color(0.1f, 0.17f, 0.12f, 0.98f) : IdleNormal);
                b.hover = selectedRow ? HoverSelected : (installed ? new Color(0.16f, 0.26f, 0.18f, 1f) : HoverNormal);
                b.label.color = selectedRow
                    ? new Color(1f, 0.88f, 0.5f)
                    : (installed ? new Color(0.68f, 0.9f, 0.72f) : (slot != null && !fits ? new Color(0.52f, 0.55f, 0.6f) : new Color(0.86f, 0.88f, 0.92f)));
            }

            itemCounterText.text = slot == null
                ? "Выбери оружие в руки (Tab)"
                : "Предмет " + (itemIndex + 1) + " / " + WeaponMods.MaxTier + "   ·   установлено ур. " + currentTier + " / " + capSelected;

            if (slot != null)
            {
                weaponSummaryText.text =
                    "Урон " + Mathf.RoundToInt(slot.def.damage * slot.DamageMultiplier) +
                    "  ·  " + Mathf.RoundToInt(60f / slot.FireInterval(slot.def)) + " выстр./мин\n" +
                    "Магазин " + slot.EffectiveMagazine(slot.def) +
                    "  ·  перезарядка " + (slot.def.reloadTime * slot.ReloadMultiplier).ToString("0.00") + " с\n" +
                    "Разброс ×" + slot.SpreadMultiplier.ToString("0.00") +
                    "  ·  отдача ×" + slot.RecoilMultiplier.ToString("0.00") + "\n" +
                    "Дальность " + Mathf.RoundToInt(slot.def.range * slot.RangeMultiplier) + " м" +
                    "  ·  FOV " + slot.EffectiveAdsFov(WeaponModelFactory.AdsFov(slot.def.id)).ToString("0") + "°";
            }
            else
            {
                weaponSummaryText.text = "Возьми оружие в руки, чтобы увидеть его характеристики и установить деталь.";
            }

            var sb = new StringBuilder();
            sb.Append("<b>«").Append(selected.name).Append("»</b>   ·   ур. ").Append(selected.tier).Append(" / ")
              .Append(capSelected > 0 ? capSelected.ToString() : "—").Append("   ·   ").Append(cat.title).Append('\n');

            if (slot == null)
            {
                sb.Append("Возьми оружие в руки, чтобы установить модификацию.\n\n");
                sb.Append(cat.description);
                modDetailText.text = sb.ToString();
                return;
            }
            if (slot.def.kind == WeaponKind.Melee)
            {
                sb.Append("«").Append(slot.def.displayName).Append("» — холодное оружие, ему модификации не нужны.\n");
                sb.Append("Нажми [Tab], чтобы взять огнестрел.\n\n").Append(cat.description);
                modDetailText.text = sb.ToString();
                return;
            }

            sb.Append("Установлено: ур. ").Append(currentTier).Append("   ·   редкость ×")
              .Append(WeaponMods.PriceMultiplier(slot.def).ToString("0.0#")).Append('\n');
            sb.Append("<color=#9fe0ff>").Append(selected.effect.Replace("\n", "  ·  ")).Append("</color>\n");
            sb.Append("<i>").Append(selected.flavor).Append("</i>\n");

            if (selected.tier > capSelected)
            {
                sb.Append("<color=#ff8a70>Не подходит для «").Append(slot.def.displayName).Append("»: лимит категории — ур. ").Append(capSelected).Append(".</color>\n");
            }
            else if (selected.tier <= currentTier)
            {
                sb.Append("<color=#9fe08f>Этот уровень уже установлен на оружии.</color>\n");
            }
            else if (selected.tier != currentTier + 1)
            {
                sb.Append("Уровни ставятся по порядку: сначала ур. ").Append(currentTier + 1).Append(" («")
                  .Append(cat.tiers[currentTier].name).Append("»).\n");
            }
            else
            {
                WeaponMods.PriceFor(slot.def, selected, out int priceCoins, out int priceScrap);
                sb.Append("Цена: <b>").Append(priceCoins).Append(" монет + ").Append(priceScrap).Append(" лома</b>");
                if (wave < selected.minWave)
                    sb.Append("   ·   <color=#ff8a70>нужна волна ").Append(selected.minWave).Append("+ (сейчас ").Append(wave).Append(")</color>");
                else if (Game.Coins < priceCoins || Game.Scrap < priceScrap)
                    sb.Append("   ·   <color=#ff8a70>не хватает: ").Append(Game.Coins < priceCoins ? (priceCoins - Game.Coins) + " монет" : string.Empty)
                      .Append(Game.Coins < priceCoins && Game.Scrap < priceScrap ? ", " : string.Empty)
                      .Append(Game.Scrap < priceScrap ? (priceScrap - Game.Scrap) + " лома" : string.Empty).Append("</color>");
                else
                    sb.Append("   ·   <color=#9fe08f>можно установить — Enter</color>");
                sb.Append('\n');
            }

            // Сравнение характеристик: сейчас → после установки выбранного предмета.
            WeaponController.Slot probe = slot;
            if (selected.tier <= capSelected && selected.tier != currentTier)
            {
                int[] mods = slot.ModsSnapshot();
                mods[(int)cat.category] = selected.tier;
                probe = new WeaponController.Slot(slot.def, slot.mag, slot.reserve, slot.skinId, mods);
            }

            sb.Append('\n');
            sb.Append("Урон ").Append(Mathf.RoundToInt(slot.def.damage * slot.DamageMultiplier))
              .Append(" → ").Append(Mathf.RoundToInt(slot.def.damage * probe.DamageMultiplier))
              .Append("  ·  магазин ").Append(slot.EffectiveMagazine(slot.def))
              .Append(" → ").Append(probe.EffectiveMagazine(slot.def))
              .Append("  ·  темп ").Append(Mathf.RoundToInt(60f / slot.FireInterval(slot.def)))
              .Append(" → ").Append(Mathf.RoundToInt(60f / probe.FireInterval(slot.def))).Append("/мин\n");
            sb.Append("Перезарядка ").Append((slot.def.reloadTime * slot.ReloadMultiplier).ToString("0.00"))
              .Append(" → ").Append((slot.def.reloadTime * probe.ReloadMultiplier).ToString("0.00")).Append(" с")
              .Append("  ·  разброс ×").Append(slot.SpreadMultiplier.ToString("0.00"))
              .Append(" → ×").Append(probe.SpreadMultiplier.ToString("0.00"))
              .Append("  ·  отдача ×").Append(slot.RecoilMultiplier.ToString("0.00"))
              .Append(" → ×").Append(probe.RecoilMultiplier.ToString("0.00")).Append('\n');
            sb.Append("Дальность ").Append(Mathf.RoundToInt(slot.def.range * slot.RangeMultiplier))
              .Append(" → ").Append(Mathf.RoundToInt(slot.def.range * probe.RangeMultiplier)).Append(" м")
              .Append("  ·  FOV в ADS ").Append(slot.EffectiveAdsFov(WeaponModelFactory.AdsFov(slot.def.id)).ToString("0"))
              .Append("° → ").Append(probe.EffectiveAdsFov(WeaponModelFactory.AdsFov(slot.def.id)).ToString("0")).Append("°\n");
            sb.Append("<color=#93a0ac>Превью справа показывает оружие с выбранным предметом.</color>");

            modDetailText.text = sb.ToString();
        }

        private void RefreshPreview()
        {
            if (previewPivot == null) return;

            WeaponController.Slot slot = ActiveSlot;
            WeaponModCategory cat = WeaponMods.Categories[Mathf.Clamp(categoryIndex, 0, WeaponMods.Count - 1)];
            string key = slot == null || slot.def.kind == WeaponKind.Melee
                ? "none|" + (slot != null ? slot.def.id : string.Empty)
                : slot.def.id + "|" + slot.skinId + "|" + (int)cat.category + "|" + itemIndex + "|" + string.Join(",", slot.mods);
            if (key == previewKey) return;
            previewKey = key;

            for (int i = previewPivot.childCount - 1; i >= 0; i--)
                Destroy(previewPivot.GetChild(i).gameObject);
            previewModelRoot = null;
            if (slot == null || slot.def.kind == WeaponKind.Melee) return;

            // Сброс поворота, чтобы корректно измерить габариты модели.
            previewPivot.localRotation = Quaternion.identity;

            int[] mods = slot.ModsSnapshot();
            int cap = WeaponMods.MaxTierFor(slot.def, cat.category);
            int tier = itemIndex + 1;
            mods[(int)cat.category] = cap > 0 ? Mathf.Min(tier, cap) : 0;

            Transform model = WeaponModelFactory.Build(slot.def, previewPivot, Game.Materials, slot.skinId, mods);
            Renderer[] renderers = model.GetComponentsInChildren<Renderer>();
            if (renderers.Length > 0)
            {
                Bounds b = renderers[0].bounds;
                for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
                float maxDim = Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z));
                float s = 1.45f / Mathf.Max(0.1f, maxDim);
                model.localScale = Vector3.one * s;
                Vector3 centerOffset = b.center - previewPivot.position;
                model.localPosition = -centerOffset * s;
            }
            else
            {
                model.localPosition = Vector3.zero;
            }

            SetLayerRecursive(model.gameObject, PreviewLayer);
            previewModelRoot = model;
        }

        private void RefreshArmor()
        {
            Health hp = Game.Player != null ? Game.Player.health : null;
            armorIndex = Mathf.Clamp(armorIndex, 0, ArmorShop.Offers.Length - 1);

            float armor = hp != null ? hp.armor : 0f;
            armorInfoText.text = "Твоя броня: " + Mathf.CeilToInt(armor) + " / " + (hp != null ? Mathf.CeilToInt(hp.maxArmor) : 100) +
                                 "   ·   гасит 65% урона, пока не израсходована   ·   жилеты не складываются, а заменяют друг друга";

            float left = ArmorShop.SecondsToRestock;
            int secs = Mathf.CeilToInt(left);
            armorRestockText.text = "Пополнение через " + (secs / 60) + ":" + (secs % 60).ToString("00") + "  (по 1–5 шт. каждого)";

            for (int i = 0; i < armorButtons.Count && i < ArmorShop.Offers.Length; i++)
            {
                ArmorOffer offer = ArmorShop.Offers[i];
                int stockCount = ArmorShop.StockOf(i);
                bool selected = i == armorIndex;
                UiButton b = armorButtons[i];
                b.idle = selected ? new Color(0.24f, 0.19f, 0.08f, 1f) : new Color(0.1f, 0.14f, 0.18f, 0.98f);
                b.hover = selected ? new Color(0.34f, 0.27f, 0.12f, 1f) : new Color(0.15f, 0.24f, 0.31f, 1f);
                b.label.color = selected ? new Color(1f, 0.9f, 0.6f) : new Color(0.9f, 0.95f, 1f);
                string stockText = stockCount > 0 ? "в наличии: " + stockCount + " шт." : "РАСПРОДАНО";
                string mark = selected ? "▶ " : "   ";
                b.label.text = mark + "[" + (i + 1) + "]  " + offer.name + "   ·   " + Mathf.RoundToInt(offer.armor) +
                               " брони   ·   " + offer.price + " монет   ·   " + stockText;
            }

            ArmorOffer sel = ArmorShop.Offers[armorIndex];
            int selStock = ArmorShop.StockOf(armorIndex);
            armorDetailText.text = "«" + sel.name + "»: " + sel.description + "\n" +
                                   (selStock > 0
                                       ? "В наличии " + selStock + " шт. · цена " + sel.price + " монет · Enter или клик — купить"
                                       : "Сейчас распродан — загляни после пополнения");
        }
    }
}
