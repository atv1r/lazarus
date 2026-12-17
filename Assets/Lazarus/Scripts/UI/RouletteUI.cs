using UnityEngine;
using UnityEngine.UI;

namespace Lazarus
{
    public struct RoulettePrize
    {
        public bool joker;
        public Rarity rarity;
        public WeaponDef def;

        public string Label => joker ? "ДЖОКЕР" : (def != null ? def.displayName : "—");
        public Color Color => joker ? new Color(1f, 0.28f, 0.32f) : WeaponDatabase.RarityColor(rarity);
    }

    /// <summary>
    /// Тонкий верхний баннер рулетки кейса и координатор прокрутки.
    /// Сама 3D-рулетка (открытие крышки, вылет и смена оружия, остановка над кейсом,
    /// 30 секунд на выбор, карта джокера и переезд кейса) живёт в <see cref="LootCase"/>.
    /// IsOpen блокирует управление игроком только во время прокрутки и сцены джокера;
    /// на 30-секундной фазе выбора игрок свободно двигается и может забрать оружие.
    /// </summary>
    public class RouletteUI : MonoBehaviour
    {
        public static bool IsOpen { get; private set; }

        private GameObject root;
        private Image accentBar;
        private Image accentEdge;
        private Text titleText;
        private Text subtitleText;

        private RoulettePrize prize;
        private System.Action onFinished;
        private int phase; // 0 — закрыто, 1 — крутится 3D-рулетка, 2 — результат показан

        private void Awake()
        {
            Build();
        }

        private void OnDisable()
        {
            IsOpen = false;
        }

        private void Build()
        {
            var canvasGo = new GameObject("Lazarus Roulette", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);

            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 210;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            Transform ui = canvasGo.transform;

            // Только компактный баннер сверху по центру: обзор 3D-рулетки и мира не перекрывается.
            Color gold = new Color(1f, 0.82f, 0.4f);
            Image banner = Panel("Banner", ui, new Vector2(0.5f, 1f),
                new Vector2(-440f, -116f), new Vector2(440f, -20f), new Color(0.045f, 0.05f, 0.065f, 0.88f));

            accentBar = Panel("AccentBar", banner.transform, new Vector2(0.5f, 0f),
                new Vector2(-440f, 0f), new Vector2(440f, 5f), gold);
            accentEdge = Panel("AccentEdge", banner.transform, new Vector2(0f, 0.5f),
                new Vector2(0f, -48f), new Vector2(6f, 48f), gold);

            titleText = Label("Title", banner.transform, new Vector2(0.5f, 0.5f),
                new Vector2(-420f, 8f), new Vector2(420f, 42f), 26, gold, TextAnchor.MiddleCenter, string.Empty);
            titleText.fontStyle = FontStyle.Bold;

            subtitleText = Label("Subtitle", banner.transform, new Vector2(0.5f, 0.5f),
                new Vector2(-420f, -32f), new Vector2(420f, 2f), 18, new Color(0.86f, 0.9f, 0.95f),
                TextAnchor.MiddleCenter, string.Empty);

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

        /// <summary>Запустить прокрутку: баннер сверху и 3D-анимация в LootCase.</summary>
        public void BeginSpin(RoulettePrize result, int round, int price, System.Action finished)
        {
            if (root == null || IsOpen) return;

            prize = result;
            onFinished = finished;
            phase = 1;
            IsOpen = true;
            root.SetActive(true);

            int r = Mathf.Max(1, round);
            SetBanner("КЕЙС LAZARUS · 3D-РУЛЕТКА",
                "Раунд " + r + "  ·  ставка " + price + " монет  ·  крутим…", new Color(1f, 0.82f, 0.4f));

            LootCase lootCase = LootCase.Instance;
            if (lootCase != null)
                lootCase.BeginRouletteSpin(result, round, price, OnSpinEnded);
            else
                OnSpinEnded();
        }

        private void OnSpinEnded()
        {
            if (phase != 1) return;
            phase = 2;

            if (prize.joker)
            {
                SetBanner("ДЖОКЕР!", "Легендарное оружие! Кейс загорается красным и переезжает…", prize.Color);
            }
            else
            {
                string rarity = WeaponDatabase.RarityName(prize.rarity).ToUpperInvariant();
                SetBanner("ВЫПАЛО: [" + rarity + "] " + (prize.def != null ? prize.def.displayName : "—"),
                    "Забери оружие из кейса за 30 секунд", prize.Color);
            }

            System.Action callback = onFinished;
            onFinished = null;
            callback?.Invoke();
        }

        /// <summary>Обновить текст верхнего баннера (используется кейсом для отсчёта 30 секунд и фаз).</summary>
        public void SetBanner(string title, string subtitle, Color accent)
        {
            if (root == null) return;
            if (!root.activeSelf) root.SetActive(true);

            accent.a = 1f;
            if (titleText != null)
            {
                titleText.text = title ?? string.Empty;
                titleText.color = accent;
            }
            if (subtitleText != null) subtitleText.text = subtitle ?? string.Empty;
            if (accentBar != null) accentBar.color = accent;
            if (accentEdge != null) accentEdge.color = accent;
        }

        /// <summary>Снять блокировку управления, оставив баннер с результатом на экране (фаза выбора 30 с).</summary>
        public void ReleaseControl()
        {
            IsOpen = false;
        }

        /// <summary>Полностью завершить последовательность кейса: скрыть баннер и разблокировать игрока.</summary>
        public void EndSequence()
        {
            phase = 0;
            IsOpen = false;
            onFinished = null;
            if (root != null) root.SetActive(false);
        }

        public static string ShortName(RoulettePrize cardPrize)
        {
            if (cardPrize.joker) return "ДЖОКЕР";
            WeaponDef def = cardPrize.def;
            if (def == null) return "—";
            switch (def.id)
            {
                case "machete": return "Мачете";
                case "crowbar": return "Лом";
                case "pistol": return "Пистолет P9";
                case "m1911": return "M1911";
                case "revolver": return "Револьвер R6";
                case "sawedoff": return "Обрез";
                case "mac10": return "MAC-10";
                case "glock18": return "Glock 18";
                case "katana": return "Катана";
                case "fireaxe": return "Пожарный топор";
                case "chainsaw": return "Бензопила";
                case "mp5": return "MP5";
                case "m1carbine": return "Карабин M1";
                case "sks": return "СКС";
                case "ump45": return "UMP-45";
                case "p90": return "P90";
                case "benelli": return "Benelli M4";
                case "winchester": return "Винчестер";
                case "scar": return "SCAR-H";
                case "asval": return "АС «Вал»";
                case "aa12": return "AA-12";
                case "rpg": return "РПГ-7";
                case "minigun": return "Миниган";
                case "barrett": return "M82A1";
                case "plasma": return "«Гелиос»";
                case "smg": return "Vector";
                case "shotgun": return "M870";
                case "uzi": return "Узи";
                case "ak": return "AK-47";
                case "m4": return "M4A1";
                case "deagle": return "Desert Eagle";
                case "crossbow": return "Арбалет";
                case "sniper": return "Снайпер M24";
                case "spas": return "SPAS-12";
                case "lmg": return "M249";
                case "gl": return "Гранатомёт";
                case "railgun": return "Рельсотрон";
                default: return def.displayName;
            }
        }
    }
}
