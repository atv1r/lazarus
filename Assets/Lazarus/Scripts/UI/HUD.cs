using UnityEngine;
using UnityEngine.UI;

namespace Lazarus
{
    public class HUD : MonoBehaviour
    {
        private Text healthText;
        private Image healthFill;
        private Image armorFill;
        private Text armorText;
        private Text roundBanner;
        private Text ammoText;
        private Text weaponText;
        private Text messageText;
        private Text compassText;
        private Text scrapText;
        private Text hitMarker;
        private Image damageOverlay;
        private Image bloodVignette;
        private Image slimeVignette;
        private Image scopeMask;
        private Image scopeBarL;
        private Image scopeBarR;
        private readonly Image[] crosshair = new Image[4];
        private Image adsDot;
        private readonly Image[] adsTicks = new Image[4];
        private readonly Image[] adsDots = new Image[6];
        private Image adsPost;
        private Image adsRing;
        private string adsWeaponId = string.Empty;
        private bool adsScoped;
        private int adsOpticLevel;
        private float adsFov = 60f;

        // Подсказка взаимодействия: чёрный квадрат с белой «E» и подписью действия.
        private const float PromptKeySize = 60f;
        private const float PromptCaptionGap = 12f;
        private const float PromptCaptionHeight = 48f;
        private const float PromptY = 176f;
        private RectTransform promptRoot;
        private CanvasGroup promptGroup;
        private Image promptKeyBg;
        private readonly Image[] promptKeyEdges = new Image[4];
        private Text promptKeyLabel;
        private Image promptCaptionBg;
        private Text promptCaption;
        private Text hintText;
        private float promptTargetAlpha;
        private float promptAlpha;
        private float promptTimer;
        private float hintTimer;
        private float cinematicFade = 1f;
        private float cinematicTarget = 1f;

        private float messageTimer;
        private float hitTimer;
        private float crossKick;
        private float aimBlend;
        private float roundTimer;
        private float coinGainTimer;
        private int coinGain;
        private const float RoundBannerDuration = 2.6f;

        // --- Кровь и кислота на экране ---
        private const float RefW = 1920f;
        private const float RefH = 1080f;

        private class Drip
        {
            public RectTransform drop;
            public Image dropImg;
            public RectTransform trail;
            public Image trailImg;
            public float x;
            public float y;
            public float speed;
            public float delay;
            public float size;
            public float length;
            public bool active;
        }

        private readonly Drip[] slimeDrips = new Drip[16];
        private readonly Drip[] bloodDrips = new Drip[10];
        private readonly Image[] bloodSpots = new Image[10];
        private readonly float[] bloodSpotLife = new float[10];
        private float slimeAlpha;
        private float bloodAlpha;

        private static Sprite blobSprite;
        private static Sprite dripSprite;
        private static Sprite vignetteSprite;
        private static Sprite scopeSprite;

        private void Awake()
        {
            Build();
        }

        private void Build()
        {
            var canvasGo = new GameObject("Lazarus HUD", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);

            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(RefW, RefH);
            scaler.matchWidthOrHeight = 0.5f;

            Transform ui = canvasGo.transform;

            // --- Кровь и слизь: рисуются под остальным HUD, но поверх мира ---
            slimeVignette = Panel("SlimeVignette", ui, Vector2.zero, Vector2.zero, Vector2.zero,
                new Color(0.32f, 0.72f, 0.12f, 0f));
            StretchFull(slimeVignette.rectTransform);
            slimeVignette.sprite = Vignette();
            slimeVignette.type = Image.Type.Simple;

            bloodVignette = Panel("BloodVignette", ui, Vector2.zero, Vector2.zero, Vector2.zero,
                new Color(0.55f, 0.02f, 0.02f, 0f));
            StretchFull(bloodVignette.rectTransform);
            bloodVignette.sprite = Vignette();
            bloodVignette.type = Image.Type.Simple;

            for (int i = 0; i < bloodSpots.Length; i++)
            {
                Image spot = Panel("BloodSpot" + i, ui, new Vector2(0f, 1f), Vector2.zero, Vector2.zero,
                    new Color(0.42f, 0.015f, 0.015f, 0f));
                spot.sprite = Blob();
                spot.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                spot.rectTransform.anchoredPosition = new Vector2(-500f, -500f);
                spot.rectTransform.sizeDelta = Vector2.zero;
                bloodSpots[i] = spot;
            }

            for (int i = 0; i < slimeDrips.Length; i++) slimeDrips[i] = BuildDrip(ui, "SlimeDrip" + i, new Color(0.42f, 0.86f, 0.16f));
            for (int i = 0; i < bloodDrips.Length; i++) bloodDrips[i] = BuildDrip(ui, "BloodDrip" + i, new Color(0.5f, 0.02f, 0.02f));

            // --- Панель здоровья и брони ---
            var healthPanel = Panel("Health panel", ui, new Vector2(0f, 0f),
                new Vector2(30f, 30f), new Vector2(340f, 128f), new Color(0f, 0f, 0f, 0.45f));
            armorFill = Panel("Armor fill", healthPanel.transform, new Vector2(0f, 0f),
                new Vector2(6f, 6f), new Vector2(304f, 18f), new Color(0.26f, 0.56f, 0.92f));
            armorFill.type = Image.Type.Filled;
            armorFill.fillMethod = Image.FillMethod.Horizontal;

            healthFill = Panel("Health fill", healthPanel.transform, new Vector2(0f, 0f),
                new Vector2(6f, 22f), new Vector2(304f, 38f), new Color(0.82f, 0.16f, 0.16f));
            healthFill.type = Image.Type.Filled;
            healthFill.fillMethod = Image.FillMethod.Horizontal;

            healthText = Label("Health text", healthPanel.transform, new Vector2(0f, 0f),
                new Vector2(16f, 42f), new Vector2(320f, 74f), 26, Color.white, TextAnchor.MiddleLeft);

            armorText = Label("Armor text", healthPanel.transform, new Vector2(0f, 0f),
                new Vector2(16f, 78f), new Vector2(320f, 102f), 18, new Color(0.62f, 0.82f, 1f), TextAnchor.MiddleLeft);

            // Раунд появляется белым ниже прицела и плавно исчезает.
            roundBanner = Label("Round banner", ui, new Vector2(0.5f, 0.5f),
                new Vector2(-320f, -200f), new Vector2(320f, -112f), 56, new Color(1f, 1f, 1f, 0f),
                TextAnchor.MiddleCenter);
            roundBanner.fontStyle = FontStyle.Bold;

            var ammoPanel = Panel("Ammo panel", ui, new Vector2(1f, 0f),
                new Vector2(-350f, 30f), new Vector2(-30f, 100f), new Color(0f, 0f, 0f, 0.45f));
            weaponText = Label("Weapon", ammoPanel.transform, new Vector2(0f, 0f),
                new Vector2(16f, 36f), new Vector2(300f, 64f), 22, new Color(0.8f, 0.9f, 1f),
                TextAnchor.MiddleRight);
            ammoText = Label("Ammo", ammoPanel.transform, new Vector2(0f, 0f),
                new Vector2(16f, 6f), new Vector2(300f, 38f), 30, Color.white, TextAnchor.MiddleRight);

            BuildPrompt(ui);

            // Подсказка управления (например, в доме на колёсах) — отдельной строкой над подсказкой взаимодействия.
            hintText = Label("Hint", ui, new Vector2(0.5f, 0f),
                new Vector2(-720f, 118f), new Vector2(720f, 154f), 20, new Color(0.88f, 0.93f, 1f, 0f),
                TextAnchor.MiddleCenter);
            hintText.horizontalOverflow = HorizontalWrapMode.Wrap;
            var hintShadow = hintText.gameObject.AddComponent<Shadow>();
            hintShadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
            hintShadow.effectDistance = new Vector2(1.5f, -1.5f);

            messageText = Label("Message", ui, new Vector2(0.5f, 1f),
                new Vector2(-620f, -80f), new Vector2(620f, -40f), 24, new Color(0.85f, 0.95f, 1f),
                TextAnchor.MiddleCenter);

            compassText = Label("Compass", ui, new Vector2(1f, 1f),
                new Vector2(-330f, -80f), new Vector2(-30f, -34f), 22, new Color(0.8f, 0.9f, 1f),
                TextAnchor.MiddleRight);

            scrapText = Label("Scrap", ui, new Vector2(0f, 0f),
                new Vector2(32f, 0f), new Vector2(620f, 24f), 21, new Color(0.92f, 0.78f, 0.48f),
                TextAnchor.MiddleLeft);

            // --- Оптика: круглая маска и чёрные поля по бокам ---
            scopeBarL = Panel("ScopeBarL", ui, new Vector2(0.5f, 0.5f),
                new Vector2(-960f, -540f), new Vector2(-540f, 540f), new Color(0f, 0f, 0f, 0f));
            scopeBarR = Panel("ScopeBarR", ui, new Vector2(0.5f, 0.5f),
                new Vector2(540f, -540f), new Vector2(960f, 540f), new Color(0f, 0f, 0f, 0f));
            scopeMask = Panel("ScopeMask", ui, new Vector2(0.5f, 0.5f),
                new Vector2(-540f, -540f), new Vector2(540f, 540f), new Color(0f, 0f, 0f, 0f));
            scopeMask.sprite = Scope();

            for (int i = 0; i < crosshair.Length; i++)
            {
                crosshair[i] = Panel("Cross " + i, ui, new Vector2(0.5f, 0.5f),
                    Vector2.zero, Vector2.zero, new Color(1f, 1f, 1f, 0.85f));
            }

            // Прицельная сетка для прицеливания (ADS): рисуется поверх оружия и не даёт
            // модели ствола перекрыть точку попадания. Стиль зависит от типа оружия.
            adsRing = Panel("AdsRing", ui, new Vector2(0.5f, 0.5f),
                Vector2.zero, Vector2.zero, new Color(1f, 1f, 1f, 0f));
            adsRing.sprite = Ring();

            adsPost = Panel("AdsPost", ui, new Vector2(0.5f, 0.5f),
                Vector2.zero, Vector2.zero, new Color(1f, 1f, 1f, 0f));

            adsDot = Panel("AdsDot", ui, new Vector2(0.5f, 0.5f),
                new Vector2(-2f, -2f), new Vector2(2f, 2f), new Color(1f, 1f, 1f, 0f));
            for (int i = 0; i < adsTicks.Length; i++)
            {
                adsTicks[i] = Panel("AdsTick" + i, ui, new Vector2(0.5f, 0.5f),
                    Vector2.zero, Vector2.zero, new Color(1f, 1f, 1f, 0f));
            }
            for (int i = 0; i < adsDots.Length; i++)
            {
                adsDots[i] = Panel("AdsMilDot" + i, ui, new Vector2(0.5f, 0.5f),
                    Vector2.zero, Vector2.zero, new Color(1f, 1f, 1f, 0f));
            }

            hitMarker = Label("Hitmarker", ui, new Vector2(0.5f, 0.5f),
                new Vector2(-40f, -40f), new Vector2(40f, 40f), 46, Color.white, TextAnchor.MiddleCenter);
            hitMarker.text = "×";
            hitMarker.color = new Color(1f, 1f, 1f, 0f);

            damageOverlay = Panel("Damage", ui, Vector2.zero, Vector2.zero, Vector2.zero,
                new Color(0.65f, 0f, 0f, 0f));
            damageOverlay.rectTransform.anchorMax = Vector2.one;
            damageOverlay.rectTransform.offsetMax = Vector2.zero;
            damageOverlay.gameObject.SetActive(false);

            UpdateCrosshair(0f);
        }

        private static void StretchFull(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private Drip BuildDrip(Transform ui, string name, Color color)
        {
            var d = new Drip();
            Image trail = Panel(name + "Trail", ui, new Vector2(0f, 1f), Vector2.zero, Vector2.zero,
                new Color(color.r, color.g, color.b, 0f));
            trail.rectTransform.pivot = new Vector2(0.5f, 1f);
            trail.rectTransform.anchoredPosition = new Vector2(-600f, 0f);
            trail.rectTransform.sizeDelta = Vector2.zero;
            trail.sprite = Blob();

            Image drop = Panel(name + "Drop", ui, new Vector2(0f, 1f), Vector2.zero, Vector2.zero,
                new Color(color.r, color.g, color.b, 0f));
            drop.rectTransform.pivot = new Vector2(0.5f, 1f);
            drop.rectTransform.anchoredPosition = new Vector2(-600f, 0f);
            drop.rectTransform.sizeDelta = Vector2.zero;
            drop.sprite = DripSprite();

            d.trail = trail.rectTransform;
            d.trailImg = trail;
            d.drop = drop.rectTransform;
            d.dropImg = drop;
            d.active = false;
            return d;
        }

        // ------------------------------------------------------------------
        //  Процедурные спрайты (без внешних ассетов)
        // ------------------------------------------------------------------

        private static Sprite Blob()
        {
            if (blobSprite != null) return blobSprite;
            const int n = 64;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < n; y++)
            {
                for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f) / n * 2f - 1f;
                    float dy = (y + 0.5f) / n * 2f - 1f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.SmoothStep(1f, 0.55f, d);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            blobSprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
            return blobSprite;
        }

        private static Sprite DripSprite()
        {
            if (dripSprite != null) return dripSprite;
            const int w = 32, h = 96;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < h; y++)
            {
                float v = (y + 0.5f) / h;              // 0 — низ капли, 1 — верх хвоста
                float radius = v < 0.3f
                    ? Mathf.Lerp(0.55f, 0.95f, Mathf.Sin(v / 0.3f * Mathf.PI * 0.5f))
                    : Mathf.Lerp(0.95f, 0.28f, Mathf.Pow((v - 0.3f) / 0.7f, 0.8f));
                for (int x = 0; x < w; x++)
                {
                    float u = (x + 0.5f) / w * 2f - 1f;
                    float d = Mathf.Abs(u) / Mathf.Max(0.05f, radius);
                    float a = Mathf.SmoothStep(1f, 0.5f, d);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            dripSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 1f));
            return dripSprite;
        }

        private static Sprite Vignette()
        {
            if (vignetteSprite != null) return vignetteSprite;
            const int n = 96;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < n; y++)
            {
                for (int x = 0; x < n; x++)
                {
                    float dx = Mathf.Abs((x + 0.5f) / n * 2f - 1f);
                    float dy = Mathf.Abs((y + 0.5f) / n * 2f - 1f);
                    float d = Mathf.Sqrt(dx * dx + dy * dy) / 1.4142f;
                    float edge = Mathf.Max(dx, dy) * 0.55f + d * 0.45f;
                    float a = Mathf.SmoothStep(0.36f, 0.92f, edge);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            vignetteSprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
            return vignetteSprite;
        }

        private static Sprite Scope()
        {
            if (scopeSprite != null) return scopeSprite;
            const int n = 256;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < n; y++)
            {
                for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f) / n * 2f - 1f;
                    float dy = (y + 0.5f) / n * 2f - 1f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    // Внутри круга — прозрачное окно, снаружи — чёрная маска с мягкой кромкой.
                    float a = Mathf.SmoothStep(0.86f, 0.93f, d);
                    tex.SetPixel(x, y, new Color(0f, 0f, 0f, a));
                }
            }
            tex.Apply();
            scopeSprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
            return scopeSprite;
        }

        private static Sprite ringSprite;

        private static Sprite Ring()
        {
            if (ringSprite != null) return ringSprite;
            const int n = 128;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < n; y++)
            {
                for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f) / n * 2f - 1f;
                    float dy = (y + 0.5f) / n * 2f - 1f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1f - Mathf.Abs(d - 0.86f) / 0.07f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            ringSprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
            return ringSprite;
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
            int size, Color color, TextAnchor alignment)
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
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
        }

        /// <summary>Подсказка взаимодействия: чёрная квадратная рамка с белой «E» и подписью действия.</summary>
        private void BuildPrompt(Transform ui)
        {
            var promptGo = new GameObject("Prompt", typeof(RectTransform), typeof(CanvasGroup));
            promptGo.transform.SetParent(ui, false);
            promptRoot = (RectTransform)promptGo.transform;
            promptRoot.anchorMin = new Vector2(0.5f, 0f);
            promptRoot.anchorMax = new Vector2(0.5f, 0f);
            promptRoot.pivot = new Vector2(0.5f, 0.5f);
            promptRoot.anchoredPosition = new Vector2(0f, PromptY);
            promptRoot.sizeDelta = new Vector2(PromptKeySize, PromptKeySize);
            promptGroup = promptGo.GetComponent<CanvasGroup>();
            promptGroup.alpha = 0f;
            promptGroup.interactable = false;
            promptGroup.blocksRaycasts = false;

            // Квадратная чёрная рамка-клавиша.
            var keyGo = new GameObject("KeyCap", typeof(RectTransform));
            keyGo.transform.SetParent(promptRoot, false);
            var keyRect = (RectTransform)keyGo.transform;
            keyRect.anchorMin = new Vector2(0f, 0.5f);
            keyRect.anchorMax = new Vector2(0f, 0.5f);
            keyRect.pivot = new Vector2(0f, 0.5f);
            keyRect.anchoredPosition = Vector2.zero;
            keyRect.sizeDelta = new Vector2(PromptKeySize, PromptKeySize);

            promptKeyBg = Panel("KeyBg", keyGo.transform, new Vector2(0.5f, 0.5f),
                new Vector2(-PromptKeySize * 0.5f, -PromptKeySize * 0.5f),
                new Vector2(PromptKeySize * 0.5f, PromptKeySize * 0.5f),
                new Color(0.015f, 0.015f, 0.02f, 0.94f));

            Color edge = new Color(1f, 1f, 1f, 0.92f);
            const float t = 2.5f;
            float h = PromptKeySize * 0.5f;
            promptKeyEdges[0] = Panel("EdgeTop", keyGo.transform, new Vector2(0.5f, 1f),
                new Vector2(-h, -t), new Vector2(h, 0f), edge);
            promptKeyEdges[1] = Panel("EdgeBottom", keyGo.transform, new Vector2(0.5f, 0f),
                new Vector2(-h, 0f), new Vector2(h, t), edge);
            promptKeyEdges[2] = Panel("EdgeLeft", keyGo.transform, new Vector2(0f, 0.5f),
                new Vector2(0f, -h), new Vector2(t, h), edge);
            promptKeyEdges[3] = Panel("EdgeRight", keyGo.transform, new Vector2(1f, 0.5f),
                new Vector2(-t, -h), new Vector2(0f, h), edge);

            promptKeyLabel = Label("KeyE", keyGo.transform, new Vector2(0.5f, 0.5f),
                new Vector2(-h, -h), new Vector2(h, h), 38, Color.white, TextAnchor.MiddleCenter);
            promptKeyLabel.fontStyle = FontStyle.Bold;
            promptKeyLabel.text = "E";

            // Подпись действия на тёмной плашке справа от клавиши.
            var capBgGo = new GameObject("CaptionBg", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            capBgGo.transform.SetParent(promptRoot, false);
            promptCaptionBg = capBgGo.GetComponent<Image>();
            promptCaptionBg.color = new Color(0.02f, 0.02f, 0.03f, 0.66f);
            promptCaptionBg.raycastTarget = false;
            var capBgRect = (RectTransform)capBgGo.transform;
            capBgRect.anchorMin = new Vector2(0f, 0.5f);
            capBgRect.anchorMax = new Vector2(0f, 0.5f);
            capBgRect.pivot = new Vector2(0f, 0.5f);
            capBgRect.sizeDelta = new Vector2(80f, PromptCaptionHeight);
            capBgRect.anchoredPosition = new Vector2(PromptKeySize + PromptCaptionGap, 0f);

            promptCaption = Label("Caption", promptRoot, new Vector2(0f, 0.5f),
                new Vector2(PromptKeySize + PromptCaptionGap + 14f, -PromptCaptionHeight * 0.5f),
                new Vector2(PromptKeySize + PromptCaptionGap + 120f, PromptCaptionHeight * 0.5f),
                25, Color.white, TextAnchor.MiddleLeft);
            promptCaption.rectTransform.pivot = new Vector2(0f, 0.5f);
            promptCaption.fontStyle = FontStyle.Bold;
        }

        private void LayoutPrompt()
        {
            if (promptRoot == null || promptCaption == null) return;
            float captionW = Mathf.Clamp(promptCaption.preferredWidth + 32f, 64f, 760f);
            float total = PromptKeySize + PromptCaptionGap + captionW;
            promptRoot.sizeDelta = new Vector2(total, PromptKeySize);
            promptRoot.anchoredPosition = new Vector2(0f, PromptY);
            if (promptCaptionBg != null)
            {
                promptCaptionBg.rectTransform.sizeDelta = new Vector2(captionW, PromptCaptionHeight);
                promptCaptionBg.rectTransform.anchoredPosition = new Vector2(PromptKeySize + PromptCaptionGap, 0f);
            }
            promptCaption.rectTransform.sizeDelta = new Vector2(captionW - 24f, PromptCaptionHeight);
            promptCaption.rectTransform.anchoredPosition = new Vector2(PromptKeySize + PromptCaptionGap + 12f, 0f);
        }

        private static string StripKeyPrefix(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            string t = text.Trim();
            if (t.StartsWith("[E]")) t = t.Substring(3).Trim();
            return t;
        }

        /// <summary>Показать подсказку действия. Клавиша E рисуется отдельно в квадратной рамке.</summary>
        public void SetPrompt(string text)
        {
            if (promptCaption == null) return;
            if (string.IsNullOrEmpty(text))
            {
                ClearPrompt();
                return;
            }
            string caption = StripKeyPrefix(text);
            if (promptCaption.text != caption)
            {
                promptCaption.text = caption;
                LayoutPrompt();
            }
            promptTargetAlpha = 1f;
            promptTimer = 0.25f;
        }

        /// <summary>Сразу скрыть подсказку взаимодействия.</summary>
        public void ClearPrompt()
        {
            promptTargetAlpha = 0f;
            promptTimer = 0f;
        }

        /// <summary>Строка-подсказка по управлению (например, за рулём дома на колёсах).</summary>
        public void SetHint(string text)
        {
            if (hintText == null) return;
            hintText.text = text ?? string.Empty;
            hintTimer = 0.28f;
            SetAlpha(hintText, 0.92f);
        }

        /// <summary>Скрыть прицел и подсказки на время кинематографичной камеры (прокрутка кейса).</summary>
        public void SetCinematic(bool on)
        {
            cinematicTarget = on ? 0f : 1f;
            if (on) ClearPrompt();
        }

        public void Message(string text)
        {
            messageText.text = text;
            messageTimer = 3.6f;
        }

        public void HitMarker(bool critical = false, bool shot = false)
        {
            if (shot) return; // выстрел сам по себе не показывает попадание
            hitTimer = critical ? 0.22f : 0.12f;
            hitMarker.color = critical ? new Color(1f, 0.35f, 0.25f, 1f) : new Color(1f, 1f, 1f, 1f);
        }

        public void DamageFlash()
        {
            DamageFlash(DamageKind.Blood);
        }

        /// <summary>
        /// Реакция экрана на урон: кровь — красная виньетка, пятна и стекающие капли;
        /// кислота — зелёная пелена и тягучие потёки слизи.
        /// </summary>
        public void DamageFlash(DamageKind kind)
        {
            if (kind == DamageKind.Acid)
            {
                slimeAlpha = Mathf.Min(1f, slimeAlpha + 0.9f);
                SpawnDrips(slimeDrips, 7, 50f, 130f, 34f, 74f, 150f, 420f);
                // Кислота разъедает и кожу: немного крови для реализма, если здоровье просело.
                if (Game.Player != null && Game.Player.health != null && Game.Player.health.current < Game.Player.health.max * 0.5f)
                    bloodAlpha = Mathf.Min(1f, bloodAlpha + 0.25f);
                return;
            }

            bloodAlpha = Mathf.Min(1f, bloodAlpha + 0.82f);
            SpawnDrips(bloodDrips, 5, 150f, 330f, 20f, 46f, 70f, 220f);
            SpawnBloodSpots(4);
        }

        private static void SpawnDrips(Drip[] pool, int count, float minSpeed, float maxSpeed,
            float minSize, float maxSize, float minLen, float maxLen)
        {
            for (int n = 0; n < count; n++)
            {
                Drip chosen = null;
                for (int i = 0; i < pool.Length; i++)
                {
                    if (!pool[i].active) { chosen = pool[i]; break; }
                }
                if (chosen == null) chosen = pool[Random.Range(0, pool.Length)];

                chosen.active = true;
                chosen.x = Random.Range(0.04f, 0.96f);
                chosen.y = Random.Range(-90f, 120f);
                chosen.speed = Random.Range(minSpeed, maxSpeed);
                chosen.delay = Random.Range(0f, 0.22f);
                chosen.size = Random.Range(minSize, maxSize);
                chosen.length = Random.Range(minLen, maxLen);
            }
        }

        private void SpawnBloodSpots(int count)
        {
            for (int n = 0; n < count; n++)
            {
                int idx = -1;
                for (int i = 0; i < bloodSpotLife.Length; i++)
                    if (bloodSpotLife[i] <= 0f) { idx = i; break; }
                if (idx < 0) idx = Random.Range(0, bloodSpotLife.Length);

                // Пятна ближе к краям экрана, чтобы не мешать обзору центра.
                float side = Random.value;
                float x, y;
                if (side < 0.25f) { x = Random.Range(20f, 180f); y = Random.Range(80f, RefH - 80f); }
                else if (side < 0.5f) { x = RefW - Random.Range(20f, 180f); y = Random.Range(80f, RefH - 80f); }
                else if (side < 0.75f) { x = Random.Range(120f, RefW - 120f); y = Random.Range(20f, 150f); }
                else { x = Random.Range(160f, RefW - 160f); y = RefH - Random.Range(20f, 130f); }

                float w = Random.Range(26f, 84f);
                float h = w * Random.Range(0.7f, 1.5f);
                Image spot = bloodSpots[idx];
                spot.rectTransform.anchoredPosition = new Vector2(x, -y);
                spot.rectTransform.sizeDelta = new Vector2(w, h);
                spot.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-40f, 40f));
                bloodSpotLife[idx] = Random.Range(1.6f, 3.2f);
            }
        }

        public void SetCrosshairKick(float kick)
        {
            crossKick = kick;
        }

        /// <summary>0 — обычный прицел, 1 — игрок целится через прицел оружия (основной перекрестник скрыт).</summary>
        public void SetAiming(float blend)
        {
            SetAiming(blend, null);
        }

        /// <summary>То же, но с учётом типа оружия и установленной оптики — для выбора формы сетки и приближения.</summary>
        public void SetAiming(float blend, string weaponId)
        {
            SetAiming(blend, weaponId, 0, 60f);
        }

        public void SetAiming(float blend, string weaponId, int opticLevel, float adsFov)
        {
            aimBlend = Mathf.Clamp01(blend);
            adsWeaponId = weaponId ?? string.Empty;
            adsOpticLevel = Mathf.Clamp(opticLevel, 0, WeaponMods.MaxTier);
            adsFov = adsFov > 0f ? adsFov : 60f;
            // Круговая маска-оптика: штатные снайперские/оптические стволы или оптика, дающая FOV <= 42°.
            adsScoped = WeaponModelFactory.IsScoped(adsWeaponId) || adsFov <= 42f;
        }

        public void FlashCoinGain(int amount)
        {
            coinGain += Mathf.Max(0, amount);
            coinGainTimer = 1.2f;
        }

        public void ShowRoundBanner(int round)
        {
            if (roundBanner == null) return;
            roundBanner.text = "РАУНД " + Mathf.Max(1, round);
            roundTimer = RoundBannerDuration;
            roundBanner.color = new Color(1f, 1f, 1f, 1f);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (Game.Player != null && Game.Player.health != null)
            {
                var hp = Game.Player.health;
                healthFill.fillAmount = hp.Normalized;
                armorFill.fillAmount = hp.ArmorNormalized;
                healthText.text = "ЗДОРОВЬЕ  " + Mathf.CeilToInt(hp.current) + " / " + Mathf.CeilToInt(hp.max);
                armorText.text = hp.armor > 0.5f
                    ? "БРОНЯ  " + Mathf.CeilToInt(hp.armor) + "   (гасит 65% урона)"
                    : "БРОНЯ  —   (купить в лавке модификаций)";
            }

            if (Game.Weapons != null)
            {
                var slot = Game.Weapons.Current;
                if (slot == null)
                {
                    weaponText.text = "Оружия нет";
                    ammoText.text = "∞";
                }
                else
                {
                    string mods = string.Empty;
                    if (slot.def.kind != WeaponKind.Melee)
                    {
                        int totalMods = 0;
                        for (int i = 0; i < slot.mods.Length; i++) totalMods += slot.mods[i];
                        if (totalMods > 0) mods = "  ⚙" + totalMods;
                    }
                    weaponText.text = slot.def.displayName + (slot.level > 0 ? "  +" + slot.level : "") + mods;
                    ammoText.text = slot.def.kind == WeaponKind.Melee
                        ? "∞"
                        : slot.mag + " / " + slot.reserve;
                }
            }

            coinGainTimer -= dt;
            if (coinGainTimer <= 0f) coinGain = 0;

            if (scrapText != null)
            {
                string coins = "МОНЕТЫ: " + Game.Coins + (coinGain > 0 ? " (+" + coinGain + ")" : "");
                scrapText.text = coins + "   ·   МЕТАЛЛОЛОМ: " + Game.Scrap + "   ·   лагерь на юго-западе от центра";
            }

            if (Game.Player != null)
            {
                float yaw = Mathf.Repeat(Game.Player.transform.eulerAngles.y, 360f);
                string side = yaw < 45f || yaw >= 315f ? "С" : yaw < 135f ? "В" : yaw < 225f ? "Ю" : "З";
                compassText.text = side + " · " + Mathf.RoundToInt(yaw) + "°";
            }

            promptTimer -= dt;
            if (promptTimer <= 0f) promptTargetAlpha = 0f;
            promptAlpha = Mathf.MoveTowards(promptAlpha, promptTargetAlpha, dt * 10f);
            if (promptGroup != null) promptGroup.alpha = promptAlpha;

            hintTimer -= dt;
            if (hintTimer <= 0f && hintText != null && hintText.color.a > 0f)
                SetAlpha(hintText, Mathf.MoveTowards(hintText.color.a, 0f, dt * 3.5f));

            messageTimer -= dt;
            if (messageTimer <= 0f) messageText.text = string.Empty;
            else SetAlpha(messageText, Mathf.Clamp01(messageTimer / 0.8f));

            hitTimer -= dt;
            SetAlpha(hitMarker, Mathf.Clamp01(hitTimer / 0.12f));

            roundTimer -= dt;
            if (roundTimer <= 0f)
            {
                if (roundBanner != null) roundBanner.text = string.Empty;
            }
            else if (roundBanner != null)
            {
                SetAlpha(roundBanner, Mathf.Clamp01(roundTimer / 0.9f));
            }

            UpdateScreenEffects(dt);

            cinematicFade = Mathf.MoveTowards(cinematicFade, cinematicTarget, dt * 4.5f);
            if (promptGroup != null && cinematicFade < 1f) promptGroup.alpha = promptAlpha * cinematicFade;
            UpdateCrosshair(crossKick);
        }

        private void UpdateScreenEffects(float dt)
        {
            // Кровь: красная виньетка + пятна у краёв + короткие стекающие капли.
            bloodAlpha = Mathf.MoveTowards(bloodAlpha, 0f, dt * 0.72f);
            if (bloodVignette != null)
            {
                float pulse = 0.9f + 0.1f * Mathf.Sin(Time.unscaledTime * 9f);
                bloodVignette.color = new Color(0.55f, 0.02f, 0.02f, Mathf.Clamp01(bloodAlpha) * 0.92f * pulse);
            }
            for (int i = 0; i < bloodSpots.Length; i++)
            {
                Image spot = bloodSpots[i];
                if (bloodSpotLife[i] > 0f)
                {
                    bloodSpotLife[i] -= dt;
                    float a = Mathf.Clamp01(bloodSpotLife[i] / 0.7f) * Mathf.Clamp01(bloodAlpha * 1.6f);
                    spot.color = new Color(0.42f, 0.015f, 0.015f, a * 0.85f);
                }
                else if (spot.color.a > 0f)
                {
                    spot.color = new Color(0.42f, 0.015f, 0.015f, 0f);
                }
            }
            UpdateDrips(bloodDrips, bloodAlpha, dt);

            // Слизь: зеленеет весь экран, по стеклу медленно стекают тягучие капли.
            slimeAlpha = Mathf.MoveTowards(slimeAlpha, 0f, dt * 0.26f);
            if (slimeVignette != null)
            {
                float breath = 0.92f + 0.08f * Mathf.Sin(Time.unscaledTime * 2.3f);
                slimeVignette.color = new Color(0.3f, 0.72f, 0.12f, Mathf.Clamp01(slimeAlpha) * 0.95f * breath);
            }
            if (damageOverlay != null)
            {
                // Общий зеленоватый тон поверх картинки при сильном попадании кислотой.
                float flat = Mathf.Clamp01(slimeAlpha - 0.35f) * 0.45f;
                damageOverlay.color = new Color(0.28f, 0.62f, 0.1f, flat);
                if (damageOverlay.gameObject.activeSelf != flat > 0.001f)
                    damageOverlay.gameObject.SetActive(flat > 0.001f);
            }
            UpdateDrips(slimeDrips, slimeAlpha, dt);
        }

        private void UpdateDrips(Drip[] pool, float globalAlpha, float dt)
        {
            for (int i = 0; i < pool.Length; i++)
            {
                Drip d = pool[i];
                if (!d.active) continue;
                if (globalAlpha <= 0.004f)
                {
                    d.active = false;
                    d.dropImg.color = new Color(d.dropImg.color.r, d.dropImg.color.g, d.dropImg.color.b, 0f);
                    d.trailImg.color = new Color(d.trailImg.color.r, d.trailImg.color.g, d.trailImg.color.b, 0f);
                    continue;
                }

                if (d.delay > 0f)
                {
                    d.delay -= dt;
                }
                else
                {
                    // Ускорение свободного падения с вязким трением: капля разгоняется и стекает вниз.
                    d.speed += 180f * dt;
                    d.y += d.speed * dt;
                }

                float px = d.x * RefW;
                float topY = d.y;
                float dropY = topY + d.length + d.size * 1.7f;
                float alpha = Mathf.Clamp01(globalAlpha * 1.15f) * 0.9f;

                d.trail.anchoredPosition = new Vector2(px, -topY);
                d.trail.sizeDelta = new Vector2(d.size * 0.52f, d.length + d.size);
                d.trailImg.color = new Color(d.trailImg.color.r, d.trailImg.color.g, d.trailImg.color.b, alpha * 0.55f);

                d.drop.anchoredPosition = new Vector2(px, -dropY);
                d.drop.sizeDelta = new Vector2(d.size, d.size * 1.75f);
                d.dropImg.color = new Color(d.dropImg.color.r, d.dropImg.color.g, d.dropImg.color.b, alpha);

                if (topY > RefH + 40f)
                {
                    d.active = false;
                    d.dropImg.color = new Color(d.dropImg.color.r, d.dropImg.color.g, d.dropImg.color.b, 0f);
                    d.trailImg.color = new Color(d.trailImg.color.r, d.trailImg.color.g, d.trailImg.color.b, 0f);
                }
            }
        }

        private static void SetAlpha(Text text, float alpha)
        {
            Color c = text.color;
            c.a = alpha;
            text.color = c;
        }

        private void UpdateCrosshair(float kick)
        {
            float gap = 5f + kick;
            float len = 9f;
            float alpha = 0.85f * (1f - Mathf.Clamp01(aimBlend)) * cinematicFade;

            SetCrosshairPart(crosshair[0], new Vector2(-gap - len, 0f), new Vector2(-gap, 2f), alpha);
            SetCrosshairPart(crosshair[1], new Vector2(gap, 0f), new Vector2(gap + len, 2f), alpha);
            SetCrosshairPart(crosshair[2], new Vector2(-2f, -gap - len), new Vector2(2f, -gap), alpha);
            SetCrosshairPart(crosshair[3], new Vector2(-2f, gap), new Vector2(2f, gap + len), alpha);

            UpdateAdsReticle(kick);
        }

        /// <summary>
        /// Прицельная сетка при ПКМ. Для оптики — круглая маска прицела с перекрестием, мил-дотами
        /// и толстой нижней стойкой; для остальных стволов — аккуратная точка с штрихами/кольцом.
        /// Центр всегда остаётся чистым: точка попадания не перекрывается.
        /// </summary>
        private void UpdateAdsReticle(float kick)
        {
            float blend = Mathf.Clamp01(aimBlend) * cinematicFade;
            bool scoped = adsScoped;
            if (adsDot == null) return;

            // Маска оптики видна только у снайперских/оптических стволов.
            float scopeAlpha = scoped ? Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.35f, 0.9f, blend)) : 0f;
            if (scopeMask != null)
            {
                scopeMask.color = new Color(0f, 0f, 0f, scopeAlpha * 0.97f);
                scopeBarL.color = new Color(0f, 0f, 0f, scopeAlpha);
                scopeBarR.color = new Color(0f, 0f, 0f, scopeAlpha);
            }

            if (blend <= 0.001f)
            {
                SetCrosshairPart(adsDot, Vector2.zero, Vector2.zero, 0f);
                SetCrosshairPart(adsRing, Vector2.zero, Vector2.zero, 0f);
                SetCrosshairPart(adsPost, Vector2.zero, Vector2.zero, 0f);
                for (int i = 0; i < adsTicks.Length; i++)
                    SetCrosshairPart(adsTicks[i], Vector2.zero, Vector2.zero, 0f);
                for (int i = 0; i < adsDots.Length; i++)
                    SetCrosshairPart(adsDots[i], Vector2.zero, Vector2.zero, 0f);
                return;
            }

            Color c;
            if (adsWeaponId == "railgun" || adsWeaponId == "plasma")
                c = new Color(0.45f, 0.95f, 1f, 1f);
            else if (adsWeaponId == "sniper" || adsWeaponId == "barrett" || adsWeaponId == "crossbow")
                c = new Color(0.6f, 1f, 0.72f, 1f);
            else if (IsShotgun(adsWeaponId))
                c = new Color(1f, 0.86f, 0.55f, 1f);
            else
                c = new Color(1f, 1f, 1f, 1f);

            float a = 0.94f * blend;
            c.a = a;

            if (scoped)
            {
                // --- Оптика: тонкое перекрестие, мил-доты, толстая нижняя стойка ---
                // Чем сильнее установленная оптика (и чем меньше FOV), тем шире разнесены мил-доты.
                float mag = Mathf.Clamp(60f / Mathf.Max(10f, adsFov), 1f, 4.5f);
                float g = 12f + kick * 0.3f;
                float len = 250f;
                float thick = 1.4f;
                SetRect(adsDot, -2.2f, -2.2f, 2.2f, 2.2f, c);
                SetRect(adsTicks[0], -len, -thick * 0.5f, -g, thick * 0.5f, c);
                SetRect(adsTicks[1], g, -thick * 0.5f, len, thick * 0.5f, c);
                SetRect(adsTicks[2], -thick * 0.5f, g, thick * 0.5f, len, c);
                SetRect(adsTicks[3], -thick * 0.5f, g, thick * 0.5f, 60f, c);
                // Толстая нижняя стойка (как у PSO/снайперских сеток), не доходит до центра.
                SetRect(adsPost, -2.6f, -len, 2.6f, -70f - kick * 0.6f, c);
                // Мил-доты по горизонтали и вертикали.
                for (int i = 0; i < adsDots.Length; i++)
                {
                    float off = (34f + (i % 3) * 34f) * Mathf.Lerp(1f, mag, 0.55f) + kick * 0.4f;
                    bool horizontal = i < 3;
                    bool positive = (i % 2) == 0;
                    float x = horizontal ? (positive ? off : -off) : 0f;
                    float y = horizontal ? 0f : (positive ? off : -off);
                    float dot = 1.8f;
                    SetRect(adsDots[i], x - dot, y - dot, x + dot, y + dot, c);
                }
                // Дополнительное кольцо-подсветка линзы, если стоит оптика из ларька.
                if (adsOpticLevel > 0)
                {
                    float ringR = 92f + adsOpticLevel * 6f;
                    SetCrosshairPart(adsRing, new Vector2(-ringR, -ringR), new Vector2(ringR, ringR), a * 0.16f);
                }
                else
                {
                    SetCrosshairPart(adsRing, Vector2.zero, Vector2.zero, 0f);
                }
                return;
            }

            // --- Обычные стволы ---
            SetCrosshairPart(adsPost, Vector2.zero, Vector2.zero, 0f);
            for (int i = 0; i < adsDots.Length; i++)
                SetCrosshairPart(adsDots[i], Vector2.zero, Vector2.zero, 0f);

            float gap = 9f + kick * 0.8f;
            float tickLen = 11f;
            float th = 2f;
            SetRect(adsDot, -1.9f, -1.9f, 1.9f, 1.9f, c);
            SetRect(adsTicks[0], -gap - tickLen, -th, -gap, th, c);
            SetRect(adsTicks[1], gap, -th, gap + tickLen, th, c);
            SetRect(adsTicks[2], -th, -gap - tickLen, th, -gap, c);
            SetRect(adsTicks[3], -th, gap, th, gap + tickLen, c);

            // Кольцо для дробовиков/гранатомётов: показывает разброс дроби.
            if (IsShotgun(adsWeaponId) || adsWeaponId == "gl" || adsWeaponId == "rpg")
            {
                float ringR = (IsShotgun(adsWeaponId) ? 34f : 46f) + kick * 0.9f;
                SetCrosshairPart(adsRing, new Vector2(-ringR, -ringR), new Vector2(ringR, ringR), a * 0.75f);
                SetRect(adsTicks[0], -ringR - 12f, -th * 0.5f, -ringR, th * 0.5f, c);
                SetRect(adsTicks[1], ringR, -th * 0.5f, ringR + 12f, th * 0.5f, c);
            }
            else
            {
                SetCrosshairPart(adsRing, Vector2.zero, Vector2.zero, 0f);
            }
        }

        private static bool IsShotgun(string id)
        {
            return id == "shotgun" || id == "sawedoff" || id == "benelli" || id == "spas" || id == "aa12";
        }

        private static void SetRect(Image image, float minX, float minY, float maxX, float maxY, Color color)
        {
            if (image == null) return;
            image.rectTransform.offsetMin = new Vector2(minX, minY);
            image.rectTransform.offsetMax = new Vector2(maxX, maxY);
            image.color = color;
        }

        private static void SetCrosshairPart(Image image, Vector2 min, Vector2 max, float alpha)
        {
            if (image == null) return;
            image.rectTransform.offsetMin = min;
            image.rectTransform.offsetMax = max;
            Color c = image.color;
            c.a = alpha;
            image.color = c;
        }
    }
}
