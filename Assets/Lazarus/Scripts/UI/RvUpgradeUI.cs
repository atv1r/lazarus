using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Lazarus
{
    /// <summary>
    /// HUD механика в ангаре: улучшения дома на колёсах за металлолом (Game.Scrap) и монеты (Game.Coins).
    /// Кенгурятник, доски на окна и легендарная бензопила. Работает с клавиатуры и мышью.
    /// </summary>
    public class RvUpgradeUI : MonoBehaviour
    {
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
        private readonly List<UiButton> rows = new List<UiButton>();

        private GameObject root;
        private Text currencyText;
        private Text detailText;
        private Text feedbackText;
        private Text footerText;
        private Text actionLabel;

        private int selected;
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
            var canvasGo = new GameObject("Lazarus Rv Workshop", typeof(RectTransform), typeof(Canvas),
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
                new Color(0f, 0f, 0f, 0.66f));
            dim.rectTransform.anchorMin = Vector2.zero;
            dim.rectTransform.anchorMax = Vector2.one;
            dim.rectTransform.offsetMin = Vector2.zero;
            dim.rectTransform.offsetMax = Vector2.zero;

            Image panel = Panel("Panel", canvasGo.transform, new Vector2(0.5f, 0.5f),
                new Vector2(-560f, -380f), new Vector2(560f, 380f), new Color(0.07f, 0.075f, 0.08f, 0.97f));

            Panel("TopLine", panel.transform, new Vector2(0.5f, 0.5f),
                new Vector2(-530f, 350f), new Vector2(530f, 354f), new Color(1f, 0.72f, 0.25f, 0.95f));
            Panel("BottomLine", panel.transform, new Vector2(0.5f, 0.5f),
                new Vector2(-530f, -354f), new Vector2(530f, -350f), new Color(1f, 0.72f, 0.25f, 0.65f));

            Label("Title", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-520f, 302f),
                new Vector2(520f, 346f), 36, new Color(1f, 0.82f, 0.4f), TextAnchor.MiddleCenter,
                "АВТОМАСТЕРСКАЯ · АНГАР");
            Label("Subtitle", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-520f, 270f),
                new Vector2(520f, 300f), 19, new Color(0.75f, 0.8f, 0.86f), TextAnchor.MiddleCenter,
                "Ангар у дороги · механик ставит обвес на дом на колёсах");

            currencyText = Label("Currency", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-520f, 232f),
                new Vector2(520f, 262f), 21, new Color(0.95f, 0.86f, 0.58f), TextAnchor.MiddleCenter, string.Empty);

            feedbackText = Label("Feedback", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-520f, -302f),
                new Vector2(520f, -252f), 21, new Color(1f, 0.86f, 0.45f), TextAnchor.MiddleCenter, string.Empty);
            feedbackText.lineSpacing = 1.05f;

            footerText = Label("Footer", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-520f, -346f),
                new Vector2(520f, -312f), 19, new Color(0.68f, 0.76f, 0.84f), TextAnchor.MiddleCenter, string.Empty);

            // Список из трёх улучшений (кликабельные строки).
            float[] rowTop = { 216f, 160f, 104f };
            for (int i = 0; i < RvUpgrades.Catalog.Length; i++)
            {
                int index = i;
                UiButton row = MakeButton(panel.transform, "Row" + i, new Vector2(-516f, rowTop[i] - 52f),
                    new Vector2(516f, rowTop[i]), new Color(0.11f, 0.13f, 0.15f, 0.98f),
                    new Color(0.2f, 0.22f, 0.26f, 1f), string.Empty, 20, Color.white,
                    () => Select(index), TextAnchor.MiddleLeft);
                rows.Add(row);
            }

            detailText = Label("Detail", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-500f, -140f),
                new Vector2(500f, 38f), 21, Color.white, TextAnchor.UpperLeft, string.Empty);
            detailText.lineSpacing = 1.16f;

            UiButton action = MakeButton(panel.transform, "BuyButton", new Vector2(-516f, -194f),
                new Vector2(-60f, -140f), new Color(0.18f, 0.15f, 0.09f, 0.98f),
                new Color(0.32f, 0.25f, 0.12f, 1f), "[Enter / 1]  Установить", 22,
                new Color(1f, 0.86f, 0.5f), BuySelected);
            actionLabel = action.label;

            MakeButton(panel.transform, "CloseButton", new Vector2(60f, -194f),
                new Vector2(516f, -140f), new Color(0.17f, 0.09f, 0.09f, 0.98f),
                new Color(0.3f, 0.13f, 0.12f, 1f), "[E / Esc]  Выйти", 22,
                new Color(1f, 0.62f, 0.55f), Close);

            root = canvasGo;
            root.SetActive(false);
        }

        // ------------------------------------------------------------------
        //  Открытие / закрытие
        // ------------------------------------------------------------------

        public void Open()
        {
            if (IsOpen) return;

            IsOpen = true;
            openedFrame = Time.frameCount;
            feedback = string.Empty;
            selected = 0;

            RvUpgrades up = Game.Rv != null ? Game.Rv.Upgrades : null;
            if (up != null)
            {
                for (int i = 0; i < RvUpgrades.Catalog.Length; i++)
                {
                    if (!up.Has(RvUpgrades.Catalog[i].kind))
                    {
                        selected = i;
                        break;
                    }
                }
            }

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

        private void Update()
        {
            if (!IsOpen) return;

            var mouse = Mouse.current;
            Vector2 pointer = mouse != null ? mouse.position.ReadValue() : Vector2.zero;
            UpdateHover(mouse, pointer);

            if (Time.frameCount == openedFrame) return;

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

            if (keyboard.escapeKey.wasPressedThisFrame || keyboard.eKey.wasPressedThisFrame ||
                keyboard.backspaceKey.wasPressedThisFrame)
            {
                Close();
                return;
            }

            if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame ||
                keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame)
            {
                Select(selected - 1);
                return;
            }
            if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame ||
                keyboard.sKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame)
            {
                Select(selected + 1);
                return;
            }
            if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame ||
                keyboard.digit1Key.wasPressedThisFrame)
            {
                BuySelected();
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

        private void Select(int index)
        {
            int count = RvUpgrades.Catalog.Length;
            if (count <= 0) return;
            selected = (index % count + count) % count;
            feedback = string.Empty;
            Refresh();
        }

        private void BuySelected()
        {
            RvUpgrades up = Game.Rv != null ? Game.Rv.Upgrades : null;
            if (up == null)
            {
                feedback = "Дом на колёсах не найден.";
                Refresh();
                return;
            }

            RvUpgradeKind kind = RvUpgrades.Catalog[Mathf.Clamp(selected, 0, RvUpgrades.Catalog.Length - 1)].kind;
            string message;
            if (up.TryBuy(kind, out message)) feedback = message;
            else feedback = message;
            Refresh();
        }

        // ------------------------------------------------------------------
        //  Отображение
        // ------------------------------------------------------------------

        private void Refresh()
        {
            if (root == null || currencyText == null) return;

            RvUpgrades up = Game.Rv != null ? Game.Rv.Upgrades : null;
            currencyText.text = "МЕТАЛЛОЛОМ: " + Game.Scrap + "     МОНЕТЫ: " + Game.Coins;

            selected = Mathf.Clamp(selected, 0, RvUpgrades.Catalog.Length - 1);
            for (int i = 0; i < RvUpgrades.Catalog.Length; i++)
            {
                RvUpgradeDef def = RvUpgrades.Catalog[i];
                bool installed = up != null && up.Has(def.kind);
                bool isSelected = i == selected;
                UiButton row = rows[i];

                row.idle = isSelected
                    ? new Color(0.24f, 0.19f, 0.09f, 0.98f)
                    : new Color(0.11f, 0.13f, 0.15f, 0.98f);
                row.hover = isSelected
                    ? new Color(0.32f, 0.25f, 0.12f, 1f)
                    : new Color(0.18f, 0.22f, 0.27f, 1f);

                string marker = isSelected ? "▶  " : "      ";
                string rarity = def.rarity == "ЛЕГЕНДАРНОЕ" ? "  [ЛЕГЕНДАРНОЕ]" : string.Empty;
                string status = installed
                    ? "✓ УСТАНОВЛЕНО"
                    : def.scrapCost + " лома + " + def.coinsCost + " монет";
                row.label.text = marker + (i + 1) + ".  " + def.name + rarity + "   —   " + status;
                row.label.color = installed
                    ? new Color(0.66f, 0.9f, 0.64f)
                    : (isSelected ? new Color(1f, 0.86f, 0.45f) : new Color(0.8f, 0.84f, 0.9f));
            }

            RvUpgradeDef sel = RvUpgrades.Catalog[selected];
            bool owned = up != null && up.Has(sel.kind);
            bool canAfford = Game.Scrap >= sel.scrapCost && Game.Coins >= sel.coinsCost;
            string rarText = sel.rarity == "ЛЕГЕНДАРНОЕ"
                ? "<color=#ff8a3c>[ЛЕГЕНДАРНОЕ]</color>"
                : "[" + sel.rarity + "]";
            string state = owned
                ? "<color=#a8e6a1>✓ УСТАНОВЛЕНО</color>"
                : "ЦЕНА: " + sel.scrapCost + " лома + " + sel.coinsCost + " монет" +
                  (canAfford ? "   <color=#a8e6a1>(хватает)</color>" : "   <color=#ff8a7a>(не хватает)</color>");

            detailText.text =
                "«" + sel.name + "»  " + rarText + "   " + state + "\n" +
                sel.description + "\n" +
                "<color=#a9c7d6>Эффект:</color> " + sel.effect;

            if (actionLabel != null)
            {
                if (owned) actionLabel.text = "Уже установлено";
                else if (canAfford) actionLabel.text = "[Enter / 1]  Установить";
                else actionLabel.text = "[Enter / 1]  Не хватает ресурсов";
            }

            feedbackText.text = feedback;
            footerText.text = "[A / D / W / S / ← / →] Выбор    [Enter / 1] Установить    [E / Esc] Выйти    ·    клик мышью";
        }

        // ------------------------------------------------------------------
        //  Построение UI-элементов (в стиле WorkbenchUI)
        // ------------------------------------------------------------------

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
                new Vector2(-halfW + 18f, -halfH + 4f), new Vector2(halfW - 12f, halfH - 4f),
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
