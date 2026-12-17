using UnityEngine;
using UnityEngine.UI;

namespace Lazarus
{
    public class HUD : MonoBehaviour
    {
        private Text healthText;
        private Image healthFill;
        private Text roundBanner;
        private Text ammoText;
        private Text weaponText;
        private Text messageText;
        private Text compassText;
        private Text scrapText;
        private Text hitMarker;
        private Image damageOverlay;
        private readonly Image[] crosshair = new Image[4];
        private Image adsDot;
        private readonly Image[] adsTicks = new Image[4];
        private string adsWeaponId = string.Empty;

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
        private float damageAlpha;
        private float crossKick;
        private float aimBlend;
        private float roundTimer;
        private float coinGainTimer;
        private int coinGain;
        private const float RoundBannerDuration = 2.6f;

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
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            Transform ui = canvasGo.transform;

            var healthPanel = Panel("Health panel", ui, new Vector2(0f, 0f),
                new Vector2(30f, 30f), new Vector2(340f, 92f), new Color(0f, 0f, 0f, 0.45f));
            healthFill = Panel("Health fill", healthPanel.transform, new Vector2(0f, 0f),
                new Vector2(6f, 6f), new Vector2(304f, 22f), new Color(0.82f, 0.16f, 0.16f));
            healthFill.type = Image.Type.Filled;
            healthFill.fillMethod = Image.FillMethod.Horizontal;

            healthText = Label("Health text", healthPanel.transform, new Vector2(0f, 0f),
                new Vector2(16f, 28f), new Vector2(320f, 58f), 28, Color.white, TextAnchor.MiddleLeft);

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
                new Vector2(32f, 0f), new Vector2(420f, 24f), 21, new Color(0.92f, 0.78f, 0.48f),
                TextAnchor.MiddleLeft);

            for (int i = 0; i < crosshair.Length; i++)
            {
                crosshair[i] = Panel("Cross " + i, ui, new Vector2(0.5f, 0.5f),
                    Vector2.zero, Vector2.zero, new Color(1f, 1f, 1f, 0.85f));
            }

            // Прицельная сетка для прицеливания (ADS): рисуется поверх оружия и не даёт
            // модели ствола перекрыть точку попадания. Стиль зависит от типа оружия.
            adsDot = Panel("AdsDot", ui, new Vector2(0.5f, 0.5f),
                new Vector2(-2f, -2f), new Vector2(2f, 2f), new Color(1f, 1f, 1f, 0f));
            for (int i = 0; i < adsTicks.Length; i++)
            {
                adsTicks[i] = Panel("AdsTick" + i, ui, new Vector2(0.5f, 0.5f),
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

            UpdateCrosshair(0f);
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
            damageAlpha = 0.42f;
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

        /// <summary>То же, но с учётом типа оружия — для выбора формы прицельной сетки.</summary>
        public void SetAiming(float blend, string weaponId)
        {
            aimBlend = Mathf.Clamp01(blend);
            adsWeaponId = weaponId ?? string.Empty;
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
            if (Game.Player != null && Game.Player.health != null)
            {
                var hp = Game.Player.health;
                healthFill.fillAmount = hp.Normalized;
                healthText.text = "ЗДОРОВЬЕ  " + Mathf.CeilToInt(hp.current) + " / " + Mathf.CeilToInt(hp.max);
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
                    weaponText.text = slot.def.displayName + (slot.level > 0 ? "  +" + slot.level : "");
                    ammoText.text = slot.def.kind == WeaponKind.Melee
                        ? "∞"
                        : slot.mag + " / " + slot.reserve;
                }
            }

            coinGainTimer -= Time.deltaTime;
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

            promptTimer -= Time.deltaTime;
            if (promptTimer <= 0f) promptTargetAlpha = 0f;
            promptAlpha = Mathf.MoveTowards(promptAlpha, promptTargetAlpha, Time.deltaTime * 10f);
            if (promptGroup != null) promptGroup.alpha = promptAlpha;

            hintTimer -= Time.deltaTime;
            if (hintTimer <= 0f && hintText != null && hintText.color.a > 0f)
                SetAlpha(hintText, Mathf.MoveTowards(hintText.color.a, 0f, Time.deltaTime * 3.5f));

            messageTimer -= Time.deltaTime;
            if (messageTimer <= 0f) messageText.text = string.Empty;
            else SetAlpha(messageText, Mathf.Clamp01(messageTimer / 0.8f));

            hitTimer -= Time.deltaTime;
            SetAlpha(hitMarker, Mathf.Clamp01(hitTimer / 0.12f));

            roundTimer -= Time.deltaTime;
            if (roundTimer <= 0f)
            {
                if (roundBanner != null) roundBanner.text = string.Empty;
            }
            else if (roundBanner != null)
            {
                SetAlpha(roundBanner, Mathf.Clamp01(roundTimer / 0.9f));
            }

            damageAlpha = Mathf.MoveTowards(damageAlpha, 0f, Time.deltaTime * 0.9f);
            damageOverlay.color = new Color(0.65f, 0f, 0f, damageAlpha);

            cinematicFade = Mathf.MoveTowards(cinematicFade, cinematicTarget, Time.deltaTime * 4.5f);
            if (promptGroup != null && cinematicFade < 1f) promptGroup.alpha = promptAlpha * cinematicFade;
            UpdateCrosshair(crossKick);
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

        private void UpdateAdsReticle(float kick)
        {
            float blend = Mathf.Clamp01(aimBlend);
            if (adsDot == null) return;
            if (blend <= 0.001f)
            {
                SetCrosshairPart(adsDot, Vector2.zero, Vector2.zero, 0f);
                for (int i = 0; i < adsTicks.Length; i++)
                    SetCrosshairPart(adsTicks[i], Vector2.zero, Vector2.zero, 0f);
                return;
            }

            bool scoped = WeaponModelFactory.IsScoped(adsWeaponId);
            Color c;
            if (adsWeaponId == "railgun" || adsWeaponId == "plasma")
                c = new Color(0.45f, 0.95f, 1f, 1f);
            else if (adsWeaponId == "sniper" || adsWeaponId == "barrett" || adsWeaponId == "crossbow")
                c = new Color(0.6f, 1f, 0.72f, 1f);
            else
                c = new Color(1f, 1f, 1f, 1f);

            float a = 0.92f * blend;
            c.a = a;
            float g = (scoped ? 16f : 9f) + kick * (scoped ? 0.35f : 0.8f);
            float len = scoped ? 54f : 11f;
            float thick = scoped ? 1.6f : 2f;

            SetRect(adsDot, -1.8f, -1.8f, 1.8f, 1.8f, c);
            // Горизонтальные и вертикальные штрихи вокруг центра.
            SetRect(adsTicks[0], -g - len, -thick, -g, thick, c);
            SetRect(adsTicks[1], g, -thick, g + len, thick, c);
            SetRect(adsTicks[2], -thick, -g - len, thick, -g, c);
            SetRect(adsTicks[3], -thick, g, thick, g + len, c);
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

        private static string FormatTime(float seconds)
        {
            if (seconds < 0f) seconds = 0f;
            int total = Mathf.CeilToInt(seconds);
            return (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
        }
    }
}
