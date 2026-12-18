using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Lazarus
{
    /// <summary>
    /// Гардероб в лагере: 6 разделов одежды (уборы, верх, низ, обувь, аксессуары, причёска)
    /// плюс экран достижений. В каждом разделе 10 бесплатных вещей, 4 за достижения и 6 платных
    /// за монеты. Справа — живой предпросмотр модели героя (RenderTexture + отдельная камера
    /// на служебном слое). Пауза и управление как в WorkbenchUI: клавиатура + мышь.
    /// </summary>
    public class ClothingUI : MonoBehaviour
    {
        private class UiButton
        {
            public RectTransform rect;
            public Image image;
            public Text label;
            public Color idle;
            public Color hover;
            public System.Action action;
            public bool isTab;
            public Color labelIdle = Color.white;
            public Color labelActive = new Color(1f, 0.86f, 0.45f);
        }

        public static bool IsOpen { get; private set; }
        public static int ClosedFrame { get; private set; } = -1;

        private const int PreviewLayer = 30;
        private const int RowsVisible = 7;
        private static readonly Vector3 PreviewOrigin = new Vector3(0f, -300f, 0f);

        private static readonly Color TabIdle = new Color(0.11f, 0.12f, 0.15f, 0.98f);
        private static readonly Color TabHover = new Color(0.19f, 0.21f, 0.26f, 1f);
        private static readonly Color TabActive = new Color(0.23f, 0.18f, 0.08f, 0.98f);
        private static readonly Color TabActiveHover = new Color(0.31f, 0.24f, 0.11f, 1f);

        private readonly List<UiButton> buttons = new List<UiButton>();
        private readonly List<UiButton> tabs = new List<UiButton>();
        private readonly List<Text> rows = new List<Text>();
        private readonly List<RectTransform> rowRects = new List<RectTransform>();

        private GameObject root;
        private RawImage previewImage;
        private RenderTexture previewTexture;
        private Camera previewCamera;
        private GameObject previewLightGo;
        private PlayerRig previewRig;

        private Text currencyText;
        private Text itemNameText;
        private Text itemDescText;
        private Text itemUnlockText;
        private Text itemStatusText;
        private Text feedbackText;
        private Text statsText;
        private Text listCounter;
        private UiButton actionButton;

        private int tab;      // 0..5 — слоты одежды, 6 — достижения
        private int index;    // выбранный предмет в слоте / достижение
        private int rowStart;
        private string feedback = string.Empty;
        private string previewKey = string.Empty;
        private float previewTime;
        private int openedFrame = -1;

        private void Awake()
        {
            Build();
        }

        private void OnDestroy()
        {
            if (IsOpen)
            {
                IsOpen = false;
                Time.timeScale = 1f;
            }
            if (previewCamera != null) previewCamera.targetTexture = null;
            if (previewTexture != null)
            {
                previewTexture.Release();
                Destroy(previewTexture);
            }
        }

        // =====================================================================
        //  Построение интерфейса
        // =====================================================================

        private void Build()
        {
            var canvasGo = new GameObject("Lazarus Wardrobe", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);

            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 210;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            Image dim = Panel("Dim", canvasGo.transform, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero,
                new Color(0f, 0f, 0f, 0.7f));
            dim.rectTransform.anchorMin = Vector2.zero;
            dim.rectTransform.anchorMax = Vector2.one;
            dim.rectTransform.offsetMin = Vector2.zero;
            dim.rectTransform.offsetMax = Vector2.zero;

            // Панель 1280 x 800, координаты элементов — от центра панели.
            Image panel = Panel("Panel", canvasGo.transform, new Vector2(0.5f, 0.5f),
                new Vector2(-640f, -400f), new Vector2(640f, 400f), new Color(0.075f, 0.08f, 0.09f, 0.97f));

            Panel("TopLine", panel.transform, new Vector2(0.5f, 0.5f),
                new Vector2(-610f, 370f), new Vector2(610f, 374f), new Color(1f, 0.72f, 0.25f, 0.95f));
            Panel("BottomLine", panel.transform, new Vector2(0.5f, 0.5f),
                new Vector2(-610f, -374f), new Vector2(610f, -370f), new Color(1f, 0.72f, 0.25f, 0.65f));

            Label("Title", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-616f, 336f),
                new Vector2(616f, 370f), 30, new Color(1f, 0.82f, 0.4f), TextAnchor.MiddleCenter,
                "ГАРДЕРОБ · АТЕЛЬЕ «ЛАЗАРЬ»");

            currencyText = Label("Currency", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-616f, 310f),
                new Vector2(616f, 336f), 18, new Color(0.95f, 0.86f, 0.58f), TextAnchor.MiddleCenter, string.Empty);

            // Вкладки разделов.
            const float tabW = 170f;
            const float tabStep = 176f;
            float tabX0 = -613f;
            for (int i = 0; i < PlayerAppearance.SlotCount + 1; i++)
            {
                int tabIndex = i;
                string title = i < PlayerAppearance.SlotCount ? PlayerAppearance.SlotShort[i].ToUpperInvariant() : "ДОСТИЖЕНИЯ";
                UiButton tabButton = MakeButton(panel.transform, "Tab" + i,
                    new Vector2(tabX0 + i * tabStep, 260f), new Vector2(tabX0 + i * tabStep + tabW, 300f),
                    TabIdle, TabHover, title, 18, new Color(0.82f, 0.86f, 0.9f),
                    () => SelectTab(tabIndex));
                tabButton.isTab = true;
                tabButton.labelIdle = new Color(0.82f, 0.86f, 0.9f);
                tabs.Add(tabButton);
            }

            // Строки списка предметов.
            for (int i = 0; i < RowsVisible; i++)
            {
                float top = 242f - i * 52f;
                Text row = Label("Row" + i, panel.transform, new Vector2(0.5f, 0.5f),
                    new Vector2(-604f, top - 46f), new Vector2(42f, top),
                    19, Color.white, TextAnchor.MiddleLeft, string.Empty);
                rows.Add(row);
                rowRects.Add((RectTransform)row.transform);
            }
            listCounter = Label("ListCounter", panel.transform, new Vector2(0.5f, 0.5f),
                new Vector2(-604f, 244f), new Vector2(42f, 260f),
                13, new Color(0.56f, 0.62f, 0.7f), TextAnchor.MiddleLeft, string.Empty);

            // Рамка предпросмотра.
            Panel("PreviewBack", panel.transform, new Vector2(0.5f, 0.5f),
                new Vector2(62f, -92f), new Vector2(332f, 242f), new Color(0.035f, 0.04f, 0.05f, 1f));
            Panel("PreviewLineT", panel.transform, new Vector2(0.5f, 0.5f),
                new Vector2(62f, 242f), new Vector2(332f, 245f), new Color(1f, 0.72f, 0.25f, 0.6f));
            Panel("PreviewLineB", panel.transform, new Vector2(0.5f, 0.5f),
                new Vector2(62f, -95f), new Vector2(332f, -92f), new Color(1f, 0.72f, 0.25f, 0.6f));

            var rawGo = new GameObject("PreviewImage", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
            rawGo.transform.SetParent(panel.transform, false);
            var rawRect = (RectTransform)rawGo.transform;
            rawRect.anchorMin = new Vector2(0.5f, 0.5f);
            rawRect.anchorMax = new Vector2(0.5f, 0.5f);
            rawRect.offsetMin = new Vector2(66f, -90f);
            rawRect.offsetMax = new Vector2(328f, 240f);
            previewImage = rawGo.GetComponent<RawImage>();
            previewImage.raycastTarget = false;
            previewImage.color = Color.white;

            Label("PreviewCaption", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(62f, -112f),
                new Vector2(332f, -90f), 14, new Color(0.6f, 0.66f, 0.72f), TextAnchor.MiddleCenter,
                "предпросмотр образа");

            // Правая колонка с описанием.
            itemNameText = Label("ItemName", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(350f, 196f),
                new Vector2(618f, 242f), 23, new Color(1f, 0.84f, 0.45f), TextAnchor.UpperLeft, string.Empty);
            itemDescText = Label("ItemDesc", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(350f, 112f),
                new Vector2(618f, 192f), 18, new Color(0.92f, 0.94f, 0.96f), TextAnchor.UpperLeft, string.Empty);
            itemDescText.lineSpacing = 1.12f;
            itemUnlockText = Label("ItemUnlock", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(350f, 68f),
                new Vector2(618f, 110f), 17, new Color(0.6f, 0.82f, 0.96f), TextAnchor.UpperLeft, string.Empty);
            itemUnlockText.lineSpacing = 1.1f;
            itemStatusText = Label("ItemStatus", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(350f, -90f),
                new Vector2(618f, 64f), 17, new Color(0.8f, 0.88f, 0.82f), TextAnchor.UpperLeft, string.Empty);
            itemStatusText.lineSpacing = 1.14f;

            actionButton = MakeButton(panel.transform, "ActionButton", new Vector2(-613f, -160f), new Vector2(613f, -112f),
                new Color(0.13f, 0.2f, 0.14f, 0.98f), new Color(0.2f, 0.3f, 0.19f, 1f),
                "[Enter / 1]  Надеть", 23, new Color(1f, 0.9f, 0.62f), AcquireOrEquip);

            feedbackText = Label("Feedback", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-613f, -212f),
                new Vector2(613f, -164f), 19, new Color(1f, 0.84f, 0.42f), TextAnchor.MiddleCenter, string.Empty);
            feedbackText.lineSpacing = 1.05f;

            statsText = Label("Stats", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-613f, -302f),
                new Vector2(613f, -220f), 17, new Color(0.68f, 0.78f, 0.86f), TextAnchor.MiddleCenter, string.Empty);
            statsText.lineSpacing = 1.12f;

            Label("Footer", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-613f, -368f),
                new Vector2(613f, -336f), 17, new Color(0.66f, 0.72f, 0.8f), TextAnchor.MiddleCenter,
                "[Q / E] Раздел    [A/D / W/S / стрелки] Выбор    [Enter / 1] Надеть или купить    [Tab] Достижения    [Esc] Закрыть");

            root = canvasGo;
            root.SetActive(false);

            BuildPreviewStage();
        }

        private void BuildPreviewStage()
        {
            if (Game.World == null) return;

            previewRig = PlayerRig.CreatePreview(Game.World, transform, PreviewOrigin, 0f, PreviewLayer);

            previewTexture = new RenderTexture(440, 560, 24, RenderTextureFormat.ARGB32);
            previewTexture.name = "WardrobePreviewRT";
            previewTexture.antiAliasing = 2;
            previewTexture.Create();

            var camGo = new GameObject("WardrobePreviewCamera");
            camGo.transform.SetParent(transform, false);
            camGo.transform.position = PreviewOrigin + new Vector3(0f, 1.14f, 4.7f);
            camGo.transform.rotation = Quaternion.Euler(1f, 180f, 0f);
            previewCamera = camGo.AddComponent<Camera>();
            previewCamera.fieldOfView = 30f;
            previewCamera.nearClipPlane = 0.1f;
            previewCamera.farClipPlane = 12f;
            previewCamera.cullingMask = 1 << PreviewLayer;
            previewCamera.clearFlags = CameraClearFlags.SolidColor;
            previewCamera.backgroundColor = new Color(0.07f, 0.08f, 0.1f, 1f);
            previewCamera.targetTexture = previewTexture;
            previewCamera.depth = -5f;
            previewCamera.allowHDR = false;
            previewCamera.enabled = false;

            previewImage.texture = previewTexture;

            previewLightGo = new GameObject("WardrobePreviewLight");
            previewLightGo.transform.SetParent(transform, false);
            previewLightGo.transform.position = PreviewOrigin + new Vector3(1.2f, 2.4f, 3.2f);
            var light = previewLightGo.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.93f, 0.82f);
            light.intensity = 2.4f;
            light.range = 7f;
            light.shadows = LightShadows.None;
            previewLightGo.SetActive(false);
        }

        // =====================================================================
        //  Открытие / закрытие
        // =====================================================================

        public void Open()
        {
            if (IsOpen) return;

            IsOpen = true;
            openedFrame = Time.frameCount;
            tab = 0;
            index = PlayerAppearance.IndexOfEquipped((CosmeticSlot)0);
            feedback = string.Empty;
            previewKey = string.Empty;
            previewTime = 0f;

            root.SetActive(true);
            if (previewCamera != null) previewCamera.enabled = true;
            if (previewLightGo != null) previewLightGo.SetActive(true);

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
            if (previewLightGo != null) previewLightGo.SetActive(false);
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        // =====================================================================
        //  Навигация
        // =====================================================================

        private int CurrentCount => tab < PlayerAppearance.SlotCount
            ? PlayerAppearance.Items((CosmeticSlot)tab).Count
            : GameStats.Achievements.Length;

        private void SelectTab(int value)
        {
            value = ((value % (PlayerAppearance.SlotCount + 1)) + (PlayerAppearance.SlotCount + 1)) % (PlayerAppearance.SlotCount + 1);
            if (tab == value) return;
            tab = value;
            index = tab < PlayerAppearance.SlotCount ? PlayerAppearance.IndexOfEquipped((CosmeticSlot)tab) : 0;
            feedback = string.Empty;
            Refresh();
        }

        private void SelectIndex(int value)
        {
            int count = CurrentCount;
            if (count <= 0) return;
            value = ((value % count) + count) % count;
            if (index == value) return;
            index = value;
            feedback = string.Empty;
            Refresh();
        }

        private void MoveIndex(int step)
        {
            SelectIndex(index + step);
        }

        private void Update()
        {
            if (!IsOpen) return;

            // Медленный поворот модели на стенде (пауза не мешает — время неигровое).
            previewTime += Mathf.Min(0.05f, Time.unscaledDeltaTime);
            if (previewRig != null && previewRig.ModelRoot != null)
                previewRig.ModelRoot.localRotation = Quaternion.Euler(0f, Mathf.Sin(previewTime * 0.55f) * 34f, 0f);

            var mouse = Mouse.current;
            Vector2 pointer = mouse != null ? mouse.position.ReadValue() : Vector2.zero;
            UpdateHover(mouse, pointer);

            if (Time.frameCount == openedFrame) return;

            // Прокрутка списка колёсиком мыши.
            if (mouse != null)
            {
                float wheel = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(wheel) > 0.01f)
                {
                    MoveIndex(wheel > 0f ? -1 : 1);
                    return;
                }
            }

            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                // Клик по строке списка.
                int count = CurrentCount;
                for (int i = 0; i < rowRects.Count; i++)
                {
                    if (rowStart + i >= count) break;
                    if (!RectTransformUtility.RectangleContainsScreenPoint(rowRects[i], pointer, null)) continue;
                    SelectIndex(rowStart + i);
                    return;
                }
                // Клик по кнопкам и вкладкам.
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
                Close();
                return;
            }

            if (keyboard.tabKey.wasPressedThisFrame)
            {
                SelectTab(tab == PlayerAppearance.SlotCount ? 0 : PlayerAppearance.SlotCount);
                return;
            }

            if (keyboard.qKey.wasPressedThisFrame)
            {
                SelectTab(tab - 1);
                return;
            }
            if (keyboard.eKey.wasPressedThisFrame)
            {
                SelectTab(tab + 1);
                return;
            }

            if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame ||
                keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame)
            {
                MoveIndex(-1);
                return;
            }
            if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame ||
                keyboard.sKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame)
            {
                MoveIndex(1);
                return;
            }

            if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame ||
                keyboard.digit1Key.wasPressedThisFrame)
            {
                AcquireOrEquip();
                return;
            }

            Refresh();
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

        // =====================================================================
        //  Действия
        // =====================================================================

        private void AcquireOrEquip()
        {
            if (tab >= PlayerAppearance.SlotCount) return;

            var list = PlayerAppearance.Items((CosmeticSlot)tab);
            if (list.Count == 0) return;
            index = Mathf.Clamp(index, 0, list.Count - 1);
            CosmeticItem item = list[index];

            if (PlayerAppearance.EquippedItem(item.slot) == item)
            {
                feedback = "Уже надето: «" + item.displayName + "»";
                Refresh();
                return;
            }

            PlayerAppearance.TryAcquireOrEquip(item, out feedback);
            Refresh();
        }

        // =====================================================================
        //  Отображение
        // =====================================================================

        private void Refresh()
        {
            if (root == null || currencyText == null) return;

            int owned = 0;
            for (int s = 0; s < PlayerAppearance.SlotCount; s++)
                owned += PlayerAppearance.OwnedCount((CosmeticSlot)s);
            int unlockedAch = 0;
            for (int i = 0; i < GameStats.Achievements.Length; i++)
                if (GameStats.IsUnlocked(GameStats.Achievements[i].id)) unlockedAch++;

            currencyText.text = "МОНЕТЫ: " + Game.Coins + "     ОТКРЫТО ОДЕЖДЫ: " + owned + " / " + PlayerAppearance.TotalCount +
                                "     ДОСТИЖЕНИЙ: " + unlockedAch + " / " + GameStats.Achievements.Length;
            feedbackText.text = feedback;

            string time = GameStats.FormatTime(GameStats.PlaySeconds);
            statsText.text = "Статистика: в игре " + time +
                             "   ·   убито зомби " + Game.Kills +
                             "   ·   мутантов " + GameStats.BossKills +
                             "   ·   лучшая волна " + GameStats.BestWave +
                             "   ·   заработано монет " + GameStats.CoinsEarned + "\n" +
                             "Монеты дают за попадания и убийства. Достижения открывают одежду сами — загляни во вкладку «Достижения».";

            for (int i = 0; i < tabs.Count; i++)
            {
                bool active = i == tab;
                tabs[i].idle = active ? TabActive : TabIdle;
                tabs[i].hover = active ? TabActiveHover : TabHover;
                tabs[i].label.color = active ? tabs[i].labelActive : tabs[i].labelIdle;
            }

            if (tab < PlayerAppearance.SlotCount)
                RefreshSlotTab();
            else
                RefreshAchievementsTab();

            RefreshPreview();
        }

        private void RefreshSlotTab()
        {
            var list = PlayerAppearance.Items((CosmeticSlot)tab);
            if (list.Count == 0) return;

            index = Mathf.Clamp(index, 0, list.Count - 1);
            CosmeticItem selected = list[index];
            CosmeticItem equipped = PlayerAppearance.EquippedItem((CosmeticSlot)tab);
            bool equippedSelected = equipped == selected;
            bool available = PlayerAppearance.IsAvailable(selected);

            itemNameText.text = selected.displayName;
            itemDescText.text = selected.description;

            // Строки списка (окно вокруг выбранного).
            rowStart = Mathf.Clamp(index - RowsVisible / 2, 0, Mathf.Max(0, list.Count - RowsVisible));
            for (int i = 0; i < RowsVisible; i++)
            {
                int itemIndex = rowStart + i;
                if (itemIndex >= list.Count)
                {
                    rows[i].text = string.Empty;
                    continue;
                }

                CosmeticItem item = list[itemIndex];
                bool isSelected = itemIndex == index;
                bool isEquipped = PlayerAppearance.EquippedItem(item.slot) == item;
                bool isAvailable = PlayerAppearance.IsAvailable(item);
                string marker = isSelected ? "▶ " : "   ";
                string state = isEquipped ? "  ✓ надето" : (isAvailable ? "  ✓ открыто" : (item.unlock == CosmeticUnlock.Paid ? "  — " + item.price + " монет" : "  ✕ достижение"));
                string tag = item.unlock == CosmeticUnlock.Free ? "бесплатно" : (item.unlock == CosmeticUnlock.Paid ? "платно" : "за достижение");

                rows[i].color = isSelected
                    ? new Color(1f, 0.86f, 0.45f)
                    : (isAvailable ? new Color(0.78f, 0.86f, 0.8f) : new Color(0.58f, 0.62f, 0.7f));
                rows[i].text = marker + item.displayName + "  [" + tag + "]" + state;
            }
            if (listCounter != null)
            {
                listCounter.text = list.Count <= RowsVisible
                    ? string.Empty
                    : "▲▼ " + (rowStart + 1) + "–" + Mathf.Min(rowStart + RowsVisible, list.Count) + " из " + list.Count +
                      "   (W/S или колёсико)";
            }

            // Правая колонка.
            switch (selected.unlock)
            {
                case CosmeticUnlock.Free:
                    itemUnlockText.text = "БЕСПЛАТНО · доступно сразу\nРаздел: " + PlayerAppearance.SlotTitle(selected.slot).ToLowerInvariant();
                    itemUnlockText.color = new Color(0.62f, 0.86f, 0.68f);
                    break;
                case CosmeticUnlock.Achievement:
                    AchievementDef def = GameStats.Def(selected.achievement);
                    itemUnlockText.text = "ЗА ДОСТИЖЕНИЕ · " + (def != null ? GameStats.TierName(def.tier) : "—") + "\n«" + (def != null ? def.title : "?") + "» — " + (def != null ? def.description : string.Empty);
                    itemUnlockText.color = new Color(0.6f, 0.82f, 0.96f);
                    break;
                default:
                    itemUnlockText.text = "ПЛАТНО · " + selected.price + " монет\nПокупка навсегда открывает вещь в этом забеге";
                    itemUnlockText.color = new Color(0.96f, 0.78f, 0.5f);
                    break;
            }

            if (equippedSelected)
            {
                itemStatusText.text = "СТАТУС: НАДЕТО\n" + (available ? "Вещь уже на тебе." : "Закрытая вещь в предпросмотре — надень доступную.");
                itemStatusText.color = new Color(0.7f, 0.92f, 0.7f);
            }
            else if (available)
            {
                itemStatusText.text = "СТАТУС: ОТКРЫТО\nНажми Enter / 1 или кнопку ниже, чтобы надеть.";
                itemStatusText.color = new Color(0.78f, 0.9f, 0.82f);
            }
            else if (selected.unlock == CosmeticUnlock.Achievement)
            {
                AchievementDef def = GameStats.Def(selected.achievement);
                float pct = 0f;
                GameStats.Progress(selected.achievement, out float cur, out float target);
                if (target > 0.01f) pct = Mathf.Clamp01(cur / target);
                itemStatusText.text = "СТАТУС: ЗАКРЫТО\nПрогресс достижения: " + GameStats.ProgressText(selected.achievement) +
                                      " (" + Mathf.RoundToInt(pct * 100f) + "%)\n" +
                                      "Откроется само, когда достижение будет получено.";
                itemStatusText.color = new Color(0.86f, 0.74f, 0.62f);
            }
            else
            {
                itemStatusText.text = "СТАТУС: ЗАКРЫТО\nЦена: " + selected.price + " монет · у тебя " + Game.Coins +
                                      (Game.Coins >= selected.price ? " — хватает!" : " — не хватает " + (selected.price - Game.Coins)) +
                                      "\nПосле покупки вещь сразу надевается.";
                itemStatusText.color = Game.Coins >= selected.price
                    ? new Color(0.86f, 0.86f, 0.68f)
                    : new Color(0.86f, 0.7f, 0.66f);
            }

            if (equippedSelected)
                actionButton.label.text = "[Enter / 1]  Уже надето: «" + selected.displayName + "»";
            else if (available)
                actionButton.label.text = "[Enter / 1]  Надеть: «" + selected.displayName + "»";
            else if (selected.unlock == CosmeticUnlock.Achievement)
            {
                AchievementDef def = GameStats.Def(selected.achievement);
                actionButton.label.text = "Закрыто достижением: «" + (def != null ? def.title : "?") + "» · " + GameStats.ProgressText(selected.achievement);
            }
            else if (Game.Coins >= selected.price)
                actionButton.label.text = "[Enter / 1]  Купить и надеть за " + selected.price + " монет";
            else
                actionButton.label.text = "Не хватает " + (selected.price - Game.Coins) + " монет (цена " + selected.price + ")";
        }

        private void RefreshAchievementsTab()
        {
            AchievementDef[] all = GameStats.Achievements;
            if (all.Length == 0 || index < 0 || index >= all.Length) return;

            AchievementDef selected = all[index];
            bool unlocked = GameStats.IsUnlocked(selected.id);
            GameStats.Progress(selected.id, out float cur, out float target);
            float pct = target > 0.01f ? Mathf.Clamp01(cur / target) : 0f;
            int clothes = PlayerAppearance.CountUnlockedBy(selected.id);

            itemNameText.text = (unlocked ? "✓ " : "") + selected.title;
            itemDescText.text = selected.description;
            itemUnlockText.text = "СЛОЖНОСТЬ: " + GameStats.TierName(selected.tier) + "\nНаграда: " + clothes + " предмет(ов) одежды в гардеробе";
            itemUnlockText.color = selected.tier == AchievementTier.Easy
                ? new Color(0.62f, 0.88f, 0.66f)
                : (selected.tier == AchievementTier.Medium ? new Color(0.96f, 0.82f, 0.5f) : new Color(0.96f, 0.6f, 0.52f));
            itemStatusText.text = (unlocked ? "СТАТУС: ПОЛУЧЕНО ✓\n" : "СТАТУС: В ПРОЦЕССЕ\n") +
                                  "Прогресс: " + GameStats.ProgressText(selected.id) + " (" + Mathf.RoundToInt(pct * 100f) + "%)\n" +
                                  "Одежда за это достижение уже доступна в гардеробе.";
            itemStatusText.color = unlocked ? new Color(0.7f, 0.92f, 0.7f) : new Color(0.82f, 0.84f, 0.8f);

            rowStart = Mathf.Clamp(index - RowsVisible / 2, 0, Mathf.Max(0, all.Length - RowsVisible));
            for (int i = 0; i < RowsVisible; i++)
            {
                int achIndex = rowStart + i;
                if (achIndex >= all.Length)
                {
                    rows[i].text = string.Empty;
                    continue;
                }

                AchievementDef def = all[achIndex];
                bool got = GameStats.IsUnlocked(def.id);
                bool isSelected = achIndex == index;
                string marker = isSelected ? "▶ " : "   ";
                string tier = def.tier == AchievementTier.Easy ? "ЛЁГКОЕ" : (def.tier == AchievementTier.Medium ? "СРЕДНЕЕ" : "СЛОЖНОЕ");
                rows[i].color = isSelected
                    ? new Color(1f, 0.86f, 0.45f)
                    : (got ? new Color(0.72f, 0.9f, 0.74f) : new Color(0.66f, 0.7f, 0.78f));
                rows[i].text = marker + "[" + tier + "] " + def.title + "  —  " + GameStats.ProgressText(def.id) + (got ? "  ✓" : string.Empty);
            }
            if (listCounter != null)
            {
                listCounter.text = all.Length <= RowsVisible
                    ? string.Empty
                    : "▲▼ " + (rowStart + 1) + "–" + Mathf.Min(rowStart + RowsVisible, all.Length) + " из " + all.Length +
                      "   (W/S или колёсико)";
            }

            actionButton.label.text = "Достижения открываются сами · выбери строку слева для подробностей";
        }

        private void RefreshPreview()
        {
            if (previewRig == null) return;

            // Ключ: раздел, выбранный предмет и надетые вещи. Пересобираем модель только при изменении.
            string key = "t" + tab + "i" + index;
            for (int s = 0; s < PlayerAppearance.SlotCount; s++)
                key += "|" + PlayerAppearance.EquippedId((CosmeticSlot)s);
            if (key == previewKey) return;
            previewKey = key;

            if (tab < PlayerAppearance.SlotCount)
            {
                var list = PlayerAppearance.Items((CosmeticSlot)tab);
                if (list.Count == 0) return;
                index = Mathf.Clamp(index, 0, list.Count - 1);
                CosmeticItem overrideItem = list[index];
                for (int s = 0; s < PlayerAppearance.SlotCount; s++)
                {
                    CosmeticSlot slot = (CosmeticSlot)s;
                    previewRig.RebuildSlot(slot, s == tab ? overrideItem : null);
                }
            }
            else
            {
                for (int s = 0; s < PlayerAppearance.SlotCount; s++)
                    previewRig.RebuildSlot((CosmeticSlot)s, null);
            }
        }

        // =====================================================================
        //  UI-хелперы (в стиле WorkbenchUI)
        // =====================================================================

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
                new Vector2(-halfW + 2f, -halfH + 6f), new Vector2(-halfW + 6f, halfH - 6f),
                new Color(hover.r + 0.12f, hover.g + 0.08f, hover.b + 0.04f, 0.9f));

            Text label = Label(name + "Label", image.transform, new Vector2(0.5f, 0.5f),
                new Vector2(-halfW + 10f, -halfH + 4f), new Vector2(halfW - 8f, halfH - 4f),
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
    }
}
