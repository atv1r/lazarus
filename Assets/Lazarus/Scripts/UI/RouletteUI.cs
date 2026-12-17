using System.Collections.Generic;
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
    /// Экран рулетки кейса: горизонтальная лента с призами раскручивается и останавливается
    /// на заранее выпавшем предмете. Работает на unscaled-времени, игрок в это время не управляет персонажем.
    /// </summary>
    public class RouletteUI : MonoBehaviour
    {
        public static bool IsOpen { get; private set; }

        private const int CardCount = 40;
        private const int WinIndex = 31;
        private const float CardWidth = 150f;
        private const float CardHeight = 178f;
        private const float CardSpacing = 162f;
        private const float SpinDuration = 4.4f;
        private const float ResultHold = 1.3f;

        private GameObject root;
        private RectTransform strip;
        private Text subtitleText;
        private Text resultText;
        private Image markerLeft;
        private Image markerRight;

        private readonly List<GameObject> cards = new List<GameObject>();
        private RectTransform winCard;

        private RoulettePrize prize;
        private System.Action onFinished;
        private float startX;
        private float targetX;
        private float spinElapsed;
        private float holdElapsed;
        private int phase; // 0 — закрыто, 1 — крутится, 2 — показ результата

        private void Awake()
        {
            Build();
        }

        private void OnDisable()
        {
            if (IsOpen) IsOpen = false;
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

            Image dim = Panel("Dim", ui, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero,
                new Color(0f, 0f, 0f, 0.68f));
            dim.rectTransform.anchorMin = Vector2.zero;
            dim.rectTransform.anchorMax = Vector2.one;
            dim.rectTransform.offsetMin = Vector2.zero;
            dim.rectTransform.offsetMax = Vector2.zero;

            Image panel = Panel("Panel", ui, new Vector2(0.5f, 0.5f),
                new Vector2(-620f, -300f), new Vector2(620f, 300f), new Color(0.055f, 0.06f, 0.075f, 0.97f));

            Panel("StripeTop", panel.transform, new Vector2(0.5f, 0.5f),
                new Vector2(-590f, 280f), new Vector2(590f, 285f), new Color(1f, 0.72f, 0.25f, 0.95f));
            Panel("StripeBottom", panel.transform, new Vector2(0.5f, 0.5f),
                new Vector2(-590f, -285f), new Vector2(590f, -280f), new Color(1f, 0.72f, 0.25f, 0.95f));

            Label("Title", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-560f, 226f),
                new Vector2(560f, 278f), 38, new Color(1f, 0.82f, 0.4f), TextAnchor.MiddleCenter,
                "КЕЙС LAZARUS · РУЛЕТКА");

            subtitleText = Label("Subtitle", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-560f, 190f),
                new Vector2(560f, 224f), 20, new Color(0.78f, 0.84f, 0.9f), TextAnchor.MiddleCenter, string.Empty);

            // Окно ленты с маской: карточки уезжают за его пределы.
            Image viewport = Panel("Viewport", panel.transform, new Vector2(0.5f, 0.5f),
                new Vector2(-560f, -24f), new Vector2(560f, 160f), new Color(0.03f, 0.035f, 0.05f, 1f));
            viewport.gameObject.AddComponent<RectMask2D>();

            var stripGo = new GameObject("Strip", typeof(RectTransform));
            stripGo.transform.SetParent(viewport.transform, false);
            strip = (RectTransform)stripGo.transform;
            strip.anchorMin = new Vector2(0.5f, 0.5f);
            strip.anchorMax = new Vector2(0.5f, 0.5f);
            strip.pivot = new Vector2(0.5f, 0.5f);
            strip.sizeDelta = new Vector2(0f, 0f);
            strip.anchoredPosition = Vector2.zero;

            // Указатель по центру окна (вне маски, поэтому рисуется поверх краёв окна).
            markerLeft = Panel("MarkerLeft", panel.transform, new Vector2(0.5f, 0.5f),
                new Vector2(-4f, -32f), new Vector2(-1f, 168f), new Color(1f, 0.82f, 0.35f, 0.95f));
            markerRight = Panel("MarkerRight", panel.transform, new Vector2(0.5f, 0.5f),
                new Vector2(1f, -32f), new Vector2(4f, 168f), new Color(1f, 0.82f, 0.35f, 0.95f));
            Label("PointerTop", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-22f, 160f),
                new Vector2(22f, 190f), 24, new Color(1f, 0.82f, 0.35f), TextAnchor.MiddleCenter, "▼");
            Label("PointerBottom", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-22f, -54f),
                new Vector2(22f, -24f), 24, new Color(1f, 0.82f, 0.35f), TextAnchor.MiddleCenter, "▲");

            resultText = Label("Result", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-560f, -146f),
                new Vector2(560f, -74f), 28, Color.white, TextAnchor.MiddleCenter, string.Empty);
            resultText.fontStyle = FontStyle.Bold;

            Label("Hint", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-560f, -252f),
                new Vector2(560f, -214f), 20, new Color(0.68f, 0.75f, 0.82f), TextAnchor.MiddleCenter,
                "Шансы редкого оружия растут с каждым раундом · ДЖОКЕР переселяет кейс к другому дому");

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

        public void BeginSpin(RoulettePrize result, int round, int price, System.Action finished)
        {
            if (root == null) return;

            prize = result;
            onFinished = finished;
            IsOpen = true;
            phase = 1;
            spinElapsed = 0f;
            holdElapsed = 0f;

            subtitleText.text = "Раунд " + Mathf.Max(1, round) + "   ·   ставка " + price + " монет";
            resultText.text = "Крутим рулетку…";
            resultText.color = new Color(0.9f, 0.94f, 1f, 1f);

            RebuildCards(round);

            startX = CardSpacing * 1.5f;
            float jitter = Random.Range(-CardWidth * 0.18f, CardWidth * 0.18f);
            targetX = -WinIndex * CardSpacing + jitter;
            strip.anchoredPosition = new Vector2(startX, 0f);

            root.SetActive(true);
        }

        private void RebuildCards(int round)
        {
            for (int i = 0; i < cards.Count; i++)
            {
                if (cards[i] == null) continue;
                cards[i].SetActive(false);
                Destroy(cards[i]);
            }
            cards.Clear();
            winCard = null;

            for (int i = 0; i < CardCount; i++)
            {
                RoulettePrize cardPrize = i == WinIndex ? prize : LootCase.Roll(round);
                RectTransform card = CreateCard(strip, cardPrize, i);
                cards.Add(card.gameObject);
                if (i == WinIndex) winCard = card;
            }
        }

        private RectTransform CreateCard(Transform parent, RoulettePrize cardPrize, int index)
        {
            var go = new GameObject("Card" + index, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(CardWidth, CardHeight);
            rect.anchoredPosition = new Vector2(index * CardSpacing, 0f);

            Color accent = cardPrize.Color;
            Color bg = Color.Lerp(new Color(0.08f, 0.09f, 0.11f), accent, cardPrize.joker ? 0.55f : 0.34f);
            bg.a = 1f;
            var image = go.GetComponent<Image>();
            image.color = bg;
            image.raycastTarget = false;

            Panel("Accent", rect, new Vector2(0.5f, 0.5f), new Vector2(-62f, 62f), new Vector2(62f, 74f), accent);
            Panel("AccentBottom", rect, new Vector2(0.5f, 0.5f), new Vector2(-62f, -74f), new Vector2(62f, -68f),
                new Color(accent.r, accent.g, accent.b, 0.65f));

            string kind = cardPrize.joker ? "ДЖОКЕР" : WeaponDatabase.RarityName(cardPrize.rarity).ToUpperInvariant();
            Text kindText = Label("Kind", rect, new Vector2(0.5f, 0.5f), new Vector2(-68f, 26f),
                new Vector2(68f, 56f), 15, new Color(0.92f, 0.94f, 0.97f), TextAnchor.MiddleCenter, kind);
            kindText.fontStyle = FontStyle.Bold;

            Text nameText = Label("Name", rect, new Vector2(0.5f, 0.5f), new Vector2(-68f, -58f),
                new Vector2(68f, 24f), cardPrize.joker ? 27 : 22, Color.white, TextAnchor.MiddleCenter,
                ShortName(cardPrize));
            nameText.fontStyle = FontStyle.Bold;

            return rect;
        }

        private static string ShortName(RoulettePrize cardPrize)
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

        private void Update()
        {
            if (!IsOpen || phase == 0) return;
            float dt = Time.unscaledDeltaTime;

            if (phase == 1)
            {
                spinElapsed += dt;
                float t = Mathf.Clamp01(spinElapsed / SpinDuration);
                float eased = 1f - Mathf.Pow(1f - t, 3.6f);
                float x = Mathf.Lerp(startX, targetX, eased);
                strip.anchoredPosition = new Vector2(x, 0f);

                float pulse = 0.7f + 0.3f * Mathf.Sin(Time.unscaledTime * 24f);
                Color marker = new Color(1f, 0.82f, 0.35f, pulse);
                if (markerLeft != null) markerLeft.color = marker;
                if (markerRight != null) markerRight.color = marker;

                if (t >= 1f)
                {
                    strip.anchoredPosition = new Vector2(targetX, 0f);
                    if (winCard != null) winCard.localScale = Vector3.one * 1.06f;
                    phase = 2;
                    holdElapsed = 0f;

                    if (prize.joker)
                    {
                        resultText.text = "ДЖОКЕР! Легендарное оружие — и кейс переезжает к другому дому";
                        resultText.color = prize.Color;
                    }
                    else
                    {
                        resultText.text = "ВЫПАЛО: [" + WeaponDatabase.RarityName(prize.rarity) + "] " +
                                          (prize.def != null ? prize.def.displayName : "—");
                        resultText.color = prize.Color;
                    }
                }
            }
            else if (phase == 2)
            {
                holdElapsed += dt;
                if (holdElapsed >= ResultHold) Finish();
            }
        }

        private void Finish()
        {
            phase = 0;
            IsOpen = false;
            if (root != null) root.SetActive(false);
            System.Action callback = onFinished;
            onFinished = null;
            callback?.Invoke();
        }
    }
}
