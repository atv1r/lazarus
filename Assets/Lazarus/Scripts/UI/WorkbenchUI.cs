using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Lazarus
{
    /// <summary>
    /// HUD ларька торговца в лагере (бывший верстак): выбор «Апгрейд», «Скины», «Выйти».
    /// Апгрейд — улучшение оружия, патроны и смена слота за металлолом; скины — покупка за монеты
    /// и надевание на текущее оружие. Работает с клавиатуры и мышью.
    /// </summary>
    public class WorkbenchUI : MonoBehaviour
    {
        private enum Mode { Main, Upgrade, Skins }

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

        private readonly List<UiButton> buttons = new List<UiButton>();
        private readonly List<Text> skinRows = new List<Text>();

        private GameObject root;
        private RectTransform mainView;
        private RectTransform upgradeView;
        private RectTransform skinsView;

        private Text currencyText;
        private Text greetingText;
        private Text summaryText;
        private Text upgradeBodyText;
        private Text skinInfoText;
        private Text skinHintText;
        private Text feedbackText;
        private Text footerText;
        private Text skinActionLabel;

        private Mode mode = Mode.Main;
        private int skinIndex;
        private string feedback = string.Empty;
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
        }

        private void Build()
        {
            var canvasGo = new GameObject("Lazarus Trader Stall", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);

            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 200;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            Image dim = Panel("Dim", canvasGo.transform, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero,
                new Color(0f, 0f, 0f, 0.66f));
            dim.rectTransform.anchorMin = Vector2.zero;
            dim.rectTransform.anchorMax = Vector2.one;
            dim.rectTransform.offsetMin = Vector2.zero;
            dim.rectTransform.offsetMax = Vector2.zero;

            // Панель HUD: 1120 x 760, координаты элементов ниже заданы от центра панели.
            Image panel = Panel("Panel", canvasGo.transform, new Vector2(0.5f, 0.5f),
                new Vector2(-560f, -380f), new Vector2(560f, 380f), new Color(0.075f, 0.08f, 0.09f, 0.97f));

            Panel("TopLine", panel.transform, new Vector2(0.5f, 0.5f),
                new Vector2(-530f, 350f), new Vector2(530f, 354f), new Color(1f, 0.72f, 0.25f, 0.95f));
            Panel("BottomLine", panel.transform, new Vector2(0.5f, 0.5f),
                new Vector2(-530f, -354f), new Vector2(530f, -350f), new Color(1f, 0.72f, 0.25f, 0.65f));

            Label("Title", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-520f, 302f),
                new Vector2(520f, 346f), 36, new Color(1f, 0.82f, 0.4f), TextAnchor.MiddleCenter, "ЛАРЁК ТОРГОВЦА");
            Label("Subtitle", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-520f, 270f),
                new Vector2(520f, 300f), 19, new Color(0.75f, 0.8f, 0.86f), TextAnchor.MiddleCenter,
                "Лагерь · апгрейд оружия, патроны и скины");

            currencyText = Label("Currency", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-520f, 232f),
                new Vector2(520f, 262f), 21, new Color(0.95f, 0.86f, 0.58f), TextAnchor.MiddleCenter, string.Empty);

            feedbackText = Label("Feedback", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-520f, -302f),
                new Vector2(520f, -258f), 22, new Color(1f, 0.86f, 0.45f), TextAnchor.MiddleCenter, string.Empty);

            footerText = Label("Footer", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-520f, -348f),
                new Vector2(520f, -316f), 20, new Color(0.68f, 0.76f, 0.84f), TextAnchor.MiddleCenter, string.Empty);

            BuildMainView(panel.transform);
            BuildUpgradeView(panel.transform);
            BuildSkinsView(panel.transform);

            root = canvasGo;
            root.SetActive(false);
        }

        // ------------------------------------------------------------------
        //  Три экрана HUD
        // ------------------------------------------------------------------

        private void BuildMainView(Transform parent)
        {
            mainView = NewView(parent, "MainView");

            greetingText = Label("Greeting", mainView, new Vector2(0.5f, 0.5f), new Vector2(-500f, 92f),
                new Vector2(500f, 222f), 24, new Color(0.93f, 0.95f, 0.97f), TextAnchor.MiddleCenter, string.Empty);
            greetingText.lineSpacing = 1.2f;

            summaryText = Label("Summary", mainView, new Vector2(0.5f, 0.5f), new Vector2(-500f, 34f),
                new Vector2(500f, 88f), 19, new Color(0.72f, 0.84f, 0.9f), TextAnchor.MiddleCenter, string.Empty);
            summaryText.lineSpacing = 1.12f;

            MakeButton(mainView, "UpgradeButton", new Vector2(-340f, -36f), new Vector2(340f, 38f),
                new Color(0.18f, 0.15f, 0.09f, 0.98f), new Color(0.32f, 0.25f, 0.12f, 1f),
                "[1]   АПГРЕЙД", 29, new Color(1f, 0.84f, 0.45f), OpenUpgrade);

            MakeButton(mainView, "SkinsButton", new Vector2(-340f, -126f), new Vector2(340f, -52f),
                new Color(0.1f, 0.15f, 0.19f, 0.98f), new Color(0.15f, 0.25f, 0.32f, 1f),
                "[2]   СКИНЫ", 29, new Color(0.55f, 0.88f, 1f), OpenSkins);

            MakeButton(mainView, "ExitButton", new Vector2(-340f, -216f), new Vector2(340f, -142f),
                new Color(0.17f, 0.09f, 0.09f, 0.98f), new Color(0.3f, 0.13f, 0.12f, 1f),
                "[3]   ВЫЙТИ", 29, new Color(1f, 0.62f, 0.55f), Close);

            Label("MainHint", mainView, new Vector2(0.5f, 0.5f), new Vector2(-500f, -252f),
                new Vector2(500f, -224f), 18, new Color(0.66f, 0.7f, 0.75f), TextAnchor.MiddleCenter,
                "Клавиши 1 / 2 / 3 или клик мышью по кнопке");
        }

        private void BuildUpgradeView(Transform parent)
        {
            upgradeView = NewView(parent, "UpgradeView");

            MakeButton(upgradeView, "UpgradeBack", new Vector2(-510f, 156f), new Vector2(-330f, 206f),
                new Color(0.12f, 0.13f, 0.15f, 0.98f), new Color(0.2f, 0.22f, 0.26f, 1f),
                "← [Esc] Назад", 19, new Color(0.82f, 0.86f, 0.9f), BackToMain, TextAnchor.MiddleCenter);

            Label("UpgradeTitle", upgradeView, new Vector2(0.5f, 0.5f), new Vector2(-250f, 156f),
                new Vector2(250f, 206f), 26, new Color(1f, 0.82f, 0.42f), TextAnchor.MiddleCenter,
                "АПГРЕЙД ОРУЖИЯ И ПАТРОНЫ");

            upgradeBodyText = Label("UpgradeBody", upgradeView, new Vector2(0.5f, 0.5f), new Vector2(-500f, -184f),
                new Vector2(500f, 142f), 22, Color.white, TextAnchor.UpperLeft, string.Empty);
            upgradeBodyText.lineSpacing = 1.16f;

            MakeButton(upgradeView, "UpgradeAction", new Vector2(-510f, -242f), new Vector2(-180f, -194f),
                new Color(0.18f, 0.15f, 0.09f, 0.98f), new Color(0.32f, 0.25f, 0.12f, 1f),
                "[1] Улучшить", 21, new Color(1f, 0.86f, 0.5f), DoUpgrade);

            MakeButton(upgradeView, "AmmoAction", new Vector2(-160f, -242f), new Vector2(170f, -194f),
                new Color(0.1f, 0.15f, 0.19f, 0.98f), new Color(0.15f, 0.25f, 0.32f, 1f),
                "[2] Патроны", 21, new Color(0.65f, 0.9f, 1f), DoCraftAmmo);

            MakeButton(upgradeView, "CycleAction", new Vector2(190f, -242f), new Vector2(510f, -194f),
                new Color(0.13f, 0.15f, 0.13f, 0.98f), new Color(0.2f, 0.25f, 0.2f, 1f),
                "[3] Сменить оружие", 21, new Color(0.85f, 0.95f, 0.8f), DoCycleWeapon);
        }

        private void BuildSkinsView(Transform parent)
        {
            skinsView = NewView(parent, "SkinsView");

            MakeButton(skinsView, "SkinsBack", new Vector2(-510f, 156f), new Vector2(-330f, 206f),
                new Color(0.12f, 0.13f, 0.15f, 0.98f), new Color(0.2f, 0.22f, 0.26f, 1f),
                "← [Esc] Назад", 19, new Color(0.82f, 0.86f, 0.9f), BackToMain, TextAnchor.MiddleCenter);

            Label("SkinsTitle", skinsView, new Vector2(0.5f, 0.5f), new Vector2(-250f, 156f),
                new Vector2(250f, 206f), 26, new Color(0.55f, 0.88f, 1f), TextAnchor.MiddleCenter,
                "СКИНЫ ОРУЖИЯ");

            skinInfoText = Label("SkinInfo", skinsView, new Vector2(0.5f, 0.5f), new Vector2(-500f, 44f),
                new Vector2(500f, 150f), 20, Color.white, TextAnchor.MiddleCenter, string.Empty);
            skinInfoText.lineSpacing = 1.15f;

            for (int i = 0; i < 5; i++)
            {
                Text row = Label("SkinRow" + i, skinsView, new Vector2(0.5f, 0.5f),
                    new Vector2(-420f, 26f - i * 23f), new Vector2(420f, 47f - i * 23f),
                    19, Color.white, TextAnchor.MiddleCenter, string.Empty);
                skinRows.Add(row);
            }

            MakeButton(skinsView, "PrevSkin", new Vector2(-510f, -146f), new Vector2(-400f, -96f),
                new Color(0.12f, 0.13f, 0.15f, 0.98f), new Color(0.2f, 0.22f, 0.26f, 1f),
                "◀  A", 21, Color.white, () => MoveSkin(-1));

            UiButton action = MakeButton(skinsView, "SkinAction", new Vector2(-380f, -146f), new Vector2(380f, -96f),
                new Color(0.13f, 0.17f, 0.12f, 0.98f), new Color(0.2f, 0.28f, 0.16f, 1f),
                "[Enter / 1] Купить или надеть", 22, new Color(1f, 0.86f, 0.5f), BuyOrEquipSelected);
            skinActionLabel = action.label;

            MakeButton(skinsView, "NextSkin", new Vector2(400f, -146f), new Vector2(510f, -96f),
                new Color(0.12f, 0.13f, 0.15f, 0.98f), new Color(0.2f, 0.22f, 0.26f, 1f),
                "D  ▶", 21, Color.white, () => MoveSkin(1));

            skinHintText = Label("SkinHint", skinsView, new Vector2(0.5f, 0.5f), new Vector2(-500f, -204f),
                new Vector2(500f, -158f), 18, new Color(0.68f, 0.75f, 0.82f), TextAnchor.MiddleCenter,
                "A / D или ← / → — выбор · Enter / 1 — купить или надеть · скины покупаются за монеты у торговца");
        }

        // ------------------------------------------------------------------
        //  Построение UI-элементов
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
                new Vector2(-halfW + 16f, -halfH + 4f), new Vector2(halfW - 12f, halfH - 4f),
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
        //  Открытие / закрытие и навигация
        // ------------------------------------------------------------------

        public void Open()
        {
            if (IsOpen) return;

            IsOpen = true;
            openedFrame = Time.frameCount;
            mode = Mode.Main;
            feedback = string.Empty;
            skinIndex = 0;
            root.SetActive(true);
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
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void OpenUpgrade()
        {
            mode = Mode.Upgrade;
            feedback = string.Empty;
            Refresh();
        }

        private void OpenSkins()
        {
            mode = Mode.Skins;
            feedback = string.Empty;
            var slot = Game.Weapons != null ? Game.Weapons.ActiveSlot : null;
            skinIndex = slot != null ? WeaponSkins.IndexOf(slot.skinId) : 0;
            Refresh();
        }

        private void BackToMain()
        {
            mode = Mode.Main;
            feedback = string.Empty;
            Refresh();
        }

        private void MoveSkin(int step)
        {
            int count = WeaponSkins.All.Count;
            if (count <= 0) return;
            skinIndex = (skinIndex + step) % count;
            if (skinIndex < 0) skinIndex += count;
            feedback = string.Empty;
            Refresh();
        }

        private void Update()
        {
            if (!IsOpen) return;

            var mouse = Mouse.current;
            Vector2 pointer = mouse != null ? mouse.position.ReadValue() : Vector2.zero;
            UpdateHover(mouse, pointer);

            if (Time.frameCount == openedFrame) return;

            // Клики мышью по активным кнопкам текущего экрана.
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
                if (keyboard.digit1Key.wasPressedThisFrame) OpenUpgrade();
                else if (keyboard.digit2Key.wasPressedThisFrame) OpenSkins();
                else if (keyboard.digit3Key.wasPressedThisFrame || keyboard.eKey.wasPressedThisFrame) Close();
                else Refresh();
                return;
            }

            if (mode == Mode.Upgrade)
            {
                if (keyboard.eKey.wasPressedThisFrame || keyboard.backspaceKey.wasPressedThisFrame)
                {
                    BackToMain();
                    return;
                }

                if (keyboard.digit1Key.wasPressedThisFrame) DoUpgrade();
                else if (keyboard.digit2Key.wasPressedThisFrame) DoCraftAmmo();
                else if (keyboard.digit3Key.wasPressedThisFrame) DoCycleWeapon();
                else if (keyboard.rKey.wasPressedThisFrame)
                {
                    if (Game.Weapons != null)
                        feedback = "Скин: " + Game.Weapons.CycleCurrentSkin();
                }
                Refresh();
                return;
            }

            // Mode.Skins
            if (keyboard.eKey.wasPressedThisFrame || keyboard.backspaceKey.wasPressedThisFrame)
            {
                BackToMain();
                return;
            }

            if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame) MoveSkin(-1);
            else if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame) MoveSkin(1);
            else if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame ||
                     keyboard.digit1Key.wasPressedThisFrame)
                BuyOrEquipSelected();
            else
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

        // ------------------------------------------------------------------
        //  Действия торговца
        // ------------------------------------------------------------------

        private void DoUpgrade()
        {
            if (Game.Weapons != null) Game.Weapons.TryUpgradeCurrent(out feedback);
            else feedback = "Оружие не найдено.";
            Refresh();
        }

        private void DoCraftAmmo()
        {
            if (Game.Weapons != null) Game.Weapons.TryCraftAmmo(out feedback);
            else feedback = "Оружие не найдено.";
            Refresh();
        }

        private void DoCycleWeapon()
        {
            if (Game.Weapons == null) return;
            Game.Weapons.CycleWorkbench();
            feedback = "Выбрано: " + (Game.Weapons.CurrentDef != null ? Game.Weapons.CurrentDef.displayName : "—");
            Refresh();
        }

        private void BuyOrEquipSelected()
        {
            IReadOnlyList<WeaponSkin> all = WeaponSkins.All;
            if (all.Count == 0) return;
            skinIndex = Mathf.Clamp(skinIndex, 0, all.Count - 1);
            WeaponSkin skin = all[skinIndex];

            if (WeaponSkins.Owns(skin.id))
            {
                if (Game.Weapons == null)
                {
                    feedback = "Оружие не найдено.";
                    Refresh();
                    return;
                }

                Game.Weapons.SetCurrentSkin(skin.id, out feedback);
                Refresh();
                return;
            }

            if (Game.Coins < skin.price)
            {
                feedback = "Не хватает монет: нужно " + skin.price + ", есть " + Game.Coins +
                           ". Монеты дают за попадания (+10) и убийства (+100).";
                Refresh();
                return;
            }

            Game.Coins -= skin.price;
            WeaponSkins.Grant(skin.id);

            string worn = string.Empty;
            if (Game.Weapons != null)
            {
                Game.Weapons.SetCurrentSkin(skin.id, out worn);
                feedback = "Куплен скин «" + skin.displayName + "» за " + skin.price + " монет! " + worn;
            }
            else
            {
                feedback = "Куплен скин «" + skin.displayName + "» за " + skin.price + " монет!";
            }
            Refresh();
        }

        // ------------------------------------------------------------------
        //  Отображение
        // ------------------------------------------------------------------

        private void Refresh()
        {
            if (root == null || currencyText == null) return;

            mainView.gameObject.SetActive(mode == Mode.Main);
            upgradeView.gameObject.SetActive(mode == Mode.Upgrade);
            skinsView.gameObject.SetActive(mode == Mode.Skins);

            currencyText.text = "МЕТАЛЛОЛОМ: " + Game.Scrap + "     МОНЕТЫ: " + Game.Coins +
                                "     КЕЙС В ЛАГЕРЕ: " + LootCase.CurrentPrice + " монет";

            feedbackText.text = feedback;

            switch (mode)
            {
                case Mode.Main:
                    footerText.text = "[1] Апгрейд    [2] Скины    [3 / E / Esc] Выйти    ·    клик мышью по кнопке";
                    RefreshMain();
                    break;
                case Mode.Upgrade:
                    footerText.text = "[1] Улучшить    [2] Патроны    [3] Сменить оружие    [R] Скин    [E / Esc] Назад";
                    RefreshUpgrade();
                    break;
                case Mode.Skins:
                    footerText.text = "[A / D / ← / →] Выбор скина    [Enter / 1] Купить или надеть    [E / Esc] Назад";
                    RefreshSkins();
                    break;
            }
        }

        private void RefreshMain()
        {
            var weapons = Game.Weapons;
            var slot = weapons != null ? weapons.ActiveSlot : null;
            int own = WeaponSkins.OwnedCount();
            int total = WeaponSkins.All.Count;

            greetingText.text =
                "Торговец: «Оружие не продаю — только улучшаю, делаю патроны и крашу стволы.\n" +
                "Апгрейд и патроны — за металлолом, скины — за монеты. Скины больше не выпадают случайно: " +
                "всё найденное оружие в заводском скине».";

            if (slot == null)
            {
                summaryText.text = "В руках нет оружия.   Куплено скинов: " + own + " / " + total;
                return;
            }

            int damage = Mathf.RoundToInt(slot.def.damage * (1f + 0.25f * slot.level));
            summaryText.text = "В руках: " + slot.def.displayName + "   [уровень " + slot.level + "/3]   ·   скин: " +
                               WeaponSkins.Get(slot.skinId).displayName + "\n" +
                               "Урон: " + damage + "   ·   магазин: " + slot.def.magazine + "   ·   запас: " + slot.reserve +
                               "   ·   куплено скинов: " + own + " / " + total;
        }

        private void RefreshUpgrade()
        {
            var weapons = Game.Weapons;
            var slot = weapons != null ? weapons.ActiveSlot : null;

            if (slot == null)
            {
                upgradeBodyText.text = "В руках нет оружия. Найди его в домах, на полях, заводах, в лесу или крути кейс-рулетку за монеты.\n\n" +
                                       "Металлолом добывается из ящиков, куч мусора и павших зомби.";
                return;
            }

            int damage = Mathf.RoundToInt(slot.def.damage * (1f + 0.25f * slot.level));
            string text = "В руках: " + slot.def.displayName + (slot.level > 0 ? "   [уровень " + slot.level + "/3]" : "") + "\n";
            text += "Урон: " + damage + "     Магазин: " + slot.def.magazine + "     Запас: " + slot.reserve + "\n";
            text += "Скин: " + WeaponSkins.Get(slot.skinId).displayName + "   [R] сменить на следующий купленный\n";
            text += "Металлолом — из ящиков, мусора и зомби. Монеты — за попадания (+10) и убийства (+100).\n\n";

            if (slot.level >= 3)
                text += "  [1] Улучшение: максимальный уровень (3/3)\n";
            else
                text += "  [1] Улучшить «" + slot.def.displayName + "» — " + WeaponController.UpgradeCost(slot.level) +
                        " лома (+25% урона, перезарядка быстрее)\n";

            if (slot.def.kind == WeaponKind.Melee)
                text += "  [2] «" + slot.def.displayName + "» — холодное оружие, патроны не нужны\n";
            else
                text += "  [2] Сделать патроны: +" + slot.def.magazine + " в запас — 15 лома\n";

            text += "  [3] Сменить оружие в руках (всего слотов: 3)";
            upgradeBodyText.text = text;
        }

        private void RefreshSkins()
        {
            IReadOnlyList<WeaponSkin> all = WeaponSkins.All;
            if (all.Count == 0)
            {
                skinInfoText.text = "Скины недоступны.";
                skinActionLabel.text = "—";
                return;
            }

            skinIndex = Mathf.Clamp(skinIndex, 0, all.Count - 1);
            WeaponSkin skin = all[skinIndex];
            var slot = Game.Weapons != null ? Game.Weapons.ActiveSlot : null;
            bool owned = WeaponSkins.Owns(skin.id);
            bool equipped = slot != null && slot.skinId == skin.id;

            string status = equipped
                ? "НАДЕТО НА " + slot.def.displayName.ToUpperInvariant()
                : (owned ? "КУПЛЕНО" : "ЦЕНА: " + skin.price + " МОНЕТ");
            string slotLine = slot == null
                ? "В руках нет оружия"
                : (owned && !equipped ? "Надеть на текущее оружие: " + slot.def.displayName : "Текущее оружие: " + slot.def.displayName);

            skinInfoText.text = "«" + skin.displayName + "»   [" + WeaponDatabase.RarityName(skin.rarity).ToUpperInvariant() + "]   " +
                                status + "\n" + skin.description + "\n" + slotLine;

            // Окно из пяти строк вокруг выбранного скина.
            int visible = skinRows.Count;
            int start = Mathf.Clamp(skinIndex - visible / 2, 0, Mathf.Max(0, all.Count - visible));
            if (start + visible > all.Count) start = Mathf.Max(0, all.Count - visible);

            for (int i = 0; i < visible; i++)
            {
                int index = start + i;
                if (index >= all.Count)
                {
                    skinRows[i].text = string.Empty;
                    continue;
                }

                WeaponSkin rowSkin = all[index];
                bool rowOwned = WeaponSkins.Owns(rowSkin.id);
                bool rowEquipped = slot != null && slot.skinId == rowSkin.id;
                string marker = index == skinIndex ? "▶  " : "     ";
                string state = rowEquipped ? "  ✓ надет" : (rowOwned ? "  ✓ куплен" : "  — " + rowSkin.price + " монет");
                Color rowColor = index == skinIndex
                    ? new Color(1f, 0.86f, 0.45f)
                    : (rowOwned ? new Color(0.78f, 0.86f, 0.8f) : new Color(0.6f, 0.64f, 0.7f));
                skinRows[i].color = rowColor;
                skinRows[i].text = marker + rowSkin.displayName + "  [" + WeaponDatabase.RarityName(rowSkin.rarity) + "]" + state;
            }

            if (equipped) skinActionLabel.text = "[Enter / 1]  Уже надето на оружии";
            else if (owned) skinActionLabel.text = "[Enter / 1]  Надеть на текущее оружие";
            else skinActionLabel.text = "[Enter / 1]  Купить за " + skin.price + " монет";

            skinHintText.text = "Куплено скинов: " + WeaponSkins.OwnedCount() + " / " + all.Count +
                                " · A/D или ←/→ — выбор · Enter/1 — купить или надеть · монеты дают за зомби";
        }
    }
}
