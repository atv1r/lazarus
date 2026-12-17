using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Lazarus
{
    /// <summary>Меню верстака: улучшение оружия за металлолом, патроны и смена слота. Управление клавишами 1/2/3.</summary>
    public class WorkbenchUI : MonoBehaviour
    {
        public static bool IsOpen { get; private set; }
        public static int ClosedFrame { get; private set; } = -1;

        private GameObject root;
        private Text bodyText;
        private Text feedbackText;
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
            var canvasGo = new GameObject("Lazarus Workbench", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);

            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 200;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            Image dim = Panel("Dim", canvasGo.transform, new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(0f, 0f), new Color(0f, 0f, 0f, 0.62f));
            dim.rectTransform.anchorMin = Vector2.zero;
            dim.rectTransform.anchorMax = Vector2.one;
            dim.rectTransform.offsetMin = Vector2.zero;
            dim.rectTransform.offsetMax = Vector2.zero;

            Image panel = Panel("Panel", canvasGo.transform, new Vector2(0.5f, 0.5f),
                new Vector2(-500f, -320f), new Vector2(500f, 320f), new Color(0.08f, 0.09f, 0.1f, 0.95f));

            Image stripe = Panel("Stripe", panel.transform, new Vector2(0.5f, 1f),
                new Vector2(-470f, -58f), new Vector2(470f, -54f), new Color(1f, 0.72f, 0.25f, 0.9f));

            Label("Title", panel.transform, new Vector2(0.5f, 1f), new Vector2(-460f, -44f),
                new Vector2(460f, 0f), 38, new Color(1f, 0.82f, 0.4f), TextAnchor.MiddleCenter, "ВЕРСТАК");

            Label("Subtitle", panel.transform, new Vector2(0.5f, 1f), new Vector2(-460f, -88f),
                new Vector2(460f, -60f), 20, new Color(0.75f, 0.8f, 0.85f), TextAnchor.MiddleCenter,
                "Лагерь · оружие не покупается, но его можно улучшить");

            bodyText = Label("Body", panel.transform, new Vector2(0f, 0f), new Vector2(60f, 120f),
                new Vector2(940f, 500f), 27, Color.white, TextAnchor.UpperLeft, string.Empty);
            bodyText.lineSpacing = 1.15f;

            feedbackText = Label("Feedback", panel.transform, new Vector2(0.5f, 0f), new Vector2(-460f, 70f),
                new Vector2(460f, 108f), 24, new Color(1f, 0.86f, 0.45f), TextAnchor.MiddleCenter, string.Empty);

            Label("Footer", panel.transform, new Vector2(0.5f, 0f), new Vector2(-460f, 24f),
                new Vector2(460f, 58f), 22, new Color(0.68f, 0.76f, 0.84f), TextAnchor.MiddleCenter,
                "[1] Улучшить    [2] Сделать патроны    [3] Сменить оружие    [E / Esc] Выйти");

            root = canvasGo;
            root.SetActive(false);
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

        public void Open()
        {
            if (IsOpen) return;

            IsOpen = true;
            openedFrame = Time.frameCount;
            feedback = string.Empty;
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
            if (Time.frameCount == openedFrame) return;

            var keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.escapeKey.wasPressedThisFrame || keyboard.eKey.wasPressedThisFrame)
            {
                Close();
                return;
            }

            if (keyboard.digit1Key.wasPressedThisFrame)
            {
                string message;
                if (Game.Weapons != null) Game.Weapons.TryUpgradeCurrent(out message);
                else message = "Оружие не найдено.";
                feedback = message;
            }
            else if (keyboard.digit2Key.wasPressedThisFrame)
            {
                string message;
                if (Game.Weapons != null) Game.Weapons.TryCraftAmmo(out message);
                else message = "Оружие не найдено.";
                feedback = message;
            }
            else if (keyboard.digit3Key.wasPressedThisFrame)
            {
                if (Game.Weapons != null)
                {
                    Game.Weapons.CycleWorkbench();
                    feedback = "Выбрано: " + (Game.Weapons.CurrentDef != null ? Game.Weapons.CurrentDef.displayName : "—");
                }
            }

            Refresh();
        }

        private void Refresh()
        {
            if (bodyText == null) return;

            var weapons = Game.Weapons;
            var slot = weapons != null ? weapons.ActiveSlot : null;
            string text = "МЕТАЛЛОЛОМ: " + Game.Scrap + "\n\n";

            if (slot == null)
            {
                text += "В руках нет оружия. Найди его в домах, на полях, заводах и в лесу.\n";
            }
            else
            {
                int damage = Mathf.RoundToInt(slot.def.damage * (1f + 0.25f * slot.level));
                text += "В руках: " + slot.def.displayName + (slot.level > 0 ? "   [уровень " + slot.level + "/3]" : "") + "\n";
                text += "Урон: " + damage + "     Магазин: " + slot.def.magazine + "     Запас: " + slot.reserve + "\n";
                text += "Металлолом добывается из ящиков, куч мусора и павших зомби.\n\n";

                if (slot.level >= 3)
                    text += "  [1] Улучшение: максимальный уровень (3/3)\n";
                else
                    text += "  [1] Улучшить оружие — " + WeaponController.UpgradeCost(slot.level) +
                            " лома   (+25% урона, перезарядка быстрее)\n";

                if (slot.def.kind == WeaponKind.Melee)
                    text += "  [2] Мачете не требует патронов\n";
                else
                    text += "  [2] Сделать патроны: +" + slot.def.magazine + " в запас — 15 лома\n";
            }

            text += "  [3] Сменить оружие в руках\n";
            bodyText.text = text;
            feedbackText.text = feedback;
        }
    }
}
