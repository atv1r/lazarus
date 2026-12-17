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
        private Text promptText;
        private Text messageText;
        private Text compassText;
        private Text scrapText;
        private Text hitMarker;
        private Image damageOverlay;
        private readonly Image[] crosshair = new Image[4];

        private float promptTimer;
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

            promptText = Label("Prompt", ui, new Vector2(0.5f, 0f),
                new Vector2(-420f, 120f), new Vector2(420f, 160f), 26, new Color(1f, 0.95f, 0.6f),
                TextAnchor.MiddleCenter);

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

        public void SetPrompt(string text)
        {
            promptText.text = text;
            promptTimer = 0.2f;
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
            aimBlend = Mathf.Clamp01(blend);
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
            if (promptTimer <= 0f) promptText.text = string.Empty;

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
            float alpha = 0.85f * (1f - Mathf.Clamp01(aimBlend));

            SetCrosshairPart(crosshair[0], new Vector2(-gap - len, 0f), new Vector2(-gap, 2f), alpha);
            SetCrosshairPart(crosshair[1], new Vector2(gap, 0f), new Vector2(gap + len, 2f), alpha);
            SetCrosshairPart(crosshair[2], new Vector2(-2f, -gap - len), new Vector2(2f, -gap), alpha);
            SetCrosshairPart(crosshair[3], new Vector2(-2f, gap), new Vector2(2f, gap + len), alpha);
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
