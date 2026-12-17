using System.Collections.Generic;
using UnityEngine;

namespace Lazarus
{
    /// <summary>
    /// Кейс-рулетка: стоит в случайном месте мира, продаёт прокрут 3D-рулетки за монеты.
    /// Крышка открывается, из внутренностей кейса вылетает карусель настоящих 3D-моделей оружия,
    /// модели сменяют друг друга и замедляются, пока приз не остановится над открытым кейсом.
    /// У игрока 30 секунд, чтобы забрать оружие (E): иначе оно медленно опускается внутрь и кейс закрывается.
    /// Если выпадает ДЖОКЕР — над кейсом появляется анимированная карта джокера, кейс загорается красным,
    /// исчезает и появляется в случайном месте: внутри дома или у стены дома/здания.
    /// </summary>
    public class LootCase : MonoBehaviour, IInteractable
    {
        public const int BasePrice = 1500;
        public const int PricePerRound = 300;

        private const string CardKey = "__joker_card";
        private const float LidOpenAngle = -108f;
        private const float LidOpenDuration = 0.5f;
        private const float SpinDuration = 4.8f;
        private const float SpinRiseDuration = 0.7f;
        private const float SpinRadius = 0.98f;
        private const float HoverHeight = 1.38f;
        private const float SpinTurns = 4f;
        private const float OfferDuration = 30f;
        private const float DescendDuration = 2.2f;
        private const float CloseDuration = 0.75f;
        private const float JokerRevealTime = 2.3f;
        private const float JokerVanishDuration = 0.35f;
        private const float JokerAppearDuration = 0.55f;
        private const float JokerTotalTime = JokerRevealTime + JokerVanishDuration + JokerAppearDuration + 0.25f;
        private const float CaseCameraFov = 58f;
        private const float CaseHalfLength = 0.8f; // корпус 1.6 м, крышка 1.68 м по X

        private static readonly Color GoldLight = new Color(1f, 0.8f, 0.32f);
        private static readonly Color RedLight = new Color(1f, 0.12f, 0.1f);
        private static readonly Color GoldGlow = new Color(1f, 0.78f, 0.3f);
        private static readonly Color RedGlow = new Color(1f, 0.15f, 0.12f);

        private enum CaseState { Idle, Spinning, Offering, Descending, Closing, Joker }

        private class Slot
        {
            public Transform holder;
            public Transform active;
            public string activeKey;
            public bool locked;
            public float swapCooldown;
            public float hide = 1f;
        }

        private static LootCase instance;

        private Transform model;
        private Transform lidPivot;
        private Transform spinRoot;
        private Transform jokerCard;
        private Light glow;
        private Light panelLight;
        private Light interiorLight;
        private Material glowMat;
        private float phase;

        private CaseState state = CaseState.Idle;
        private float stateTime;
        private float lidOpen;
        private bool registered;

        private float glowTarget;
        private float glowTint;

        // Рулетка
        private readonly Slot[] slots = new Slot[3];
        private readonly Dictionary<string, Transform> modelCache = new Dictionary<string, Transform>();
        private RoulettePrize spinPrize;
        private System.Action spinDone;
        private float spinAngle;
        private bool spinCardRevealed;

        // Приз и таймер выбора
        private RoulettePrize currentPrize;
        private WeaponPickup showcasePickup;
        private Vector3 offerBasePos;
        private Vector3 startDescendPos;
        private Vector3 endDescendPos;
        private float offeringRemaining;
        private int lastCountdown = -1;

        // Джокер
        private float sparkTimer;
        private bool jokerRelocated;
        private bool jokerWeaponDropped;

        // Кинематографичная камера прокрутки (вид на открытый кейс и карусель оружия).
        private bool caseCameraOn;
        private readonly RaycastHit[] cameraHits = new RaycastHit[32];

        public static LootCase Instance => instance;

        public static int PriceForRound(int round)
        {
            round = Mathf.Max(1, round);
            return BasePrice + (round - 1) * PricePerRound;
        }

        public static int CurrentPrice => PriceForRound(Game.Waves != null ? Game.Waves.roundNumber : 1);

        public string Prompt
        {
            get
            {
                int price = CurrentPrice;
                if (Game.Coins >= price)
                    return "Крутить 3D-рулетку кейса — " + price + " монет";
                return "Нужно " + price + " монет (есть " + Game.Coins + ")";
            }
        }

        public Vector3 InteractPosition => transform.position + Vector3.up * 0.65f;
        public float InteractRange => 2.3f;

        private void OnEnable()
        {
            instance = this;
            registered = true;
            InteractableRegistry.Register(this);
        }

        private void OnDisable()
        {
            InteractableRegistry.Unregister(this);
            registered = false;
            StopCaseCamera(0f);
            if (showcasePickup != null)
            {
                Destroy(showcasePickup.gameObject);
                showcasePickup = null;
            }
            Game.Roulette?.EndSequence();
            if (instance == this) instance = null;
        }

        private void Start()
        {
            phase = Random.Range(0f,6f);
        }

        private void SetRegistered(bool value)
        {
            registered = value;
            if (value) InteractableRegistry.Register(this);
            else InteractableRegistry.Unregister(this);
        }

        public void Interact()
        {
            if (state != CaseState.Idle) return;
            if (RouletteUI.IsOpen || Game.Roulette == null) return;

            int round = Game.Waves != null ? Mathf.Max(1, Game.Waves.roundNumber) : 1;
            int price = PriceForRound(round);
            if (Game.Coins < price)
            {
                Game.Message("Не хватает монет: нужно " + price + ", есть " + Game.Coins +
                             ". Попадание даёт +10, убийство зомби +100.");
                return;
            }

            Game.Coins -= price;
            RoulettePrize prize = Roll(round);
            Game.Roulette.BeginSpin(prize, round, price, () => OnSpinFinished(prize));
        }

        // ------------------------------------------------------------------
        //  3D-рулетка (вызывается из RouletteUI.BeginSpin)
        // ------------------------------------------------------------------

        public void BeginRouletteSpin(RoulettePrize result, int round, int price, System.Action finished)
        {
            spinPrize = result;
            spinDone = finished;
            spinCardRevealed = false;
            state = CaseState.Spinning;
            stateTime = 0f;
            glowTarget = 0f;

            SetRegistered(false);
            StartCaseCamera(0.6f);
            if (showcasePickup != null)
            {
                Destroy(showcasePickup.gameObject);
                showcasePickup = null;
            }

            jokerCard.gameObject.SetActive(false);
            spinRoot.localPosition = new Vector3(0f, -0.95f, 0f);
            spinRoot.localScale = Vector3.one * 0.35f;
            spinRoot.localRotation = Quaternion.identity;
            model.localScale = Vector3.one;

            for (int i = 0; i < slots.Length; i++)
            {
                Slot slot = slots[i];
                slot.locked = false;
                slot.swapCooldown = 0f;
                slot.hide = 1f;
                slot.holder.localScale = Vector3.one;
                string avoid = i == 0 ? null : slots[(i + 2) % slots.Length].activeKey;
                ShowSlot(i, RandomWeaponId(avoid));
            }
        }

        private static string RandomWeaponId(string exclude)
        {
            var all = WeaponDatabase.All;
            if (all == null || all.Count == 0) return null;
            for (int attempt = 0; attempt < 14; attempt++)
            {
                WeaponDef def = all[Random.Range(0, all.Count)];
                if (def == null || def.id == exclude) continue;
                // Слишком габаритные стволы не крутим в тесной карусели — они могут появиться призом.
                if (WeaponModelFactory.IsHuge(def.id)) continue;
                return def.id;
            }
            return null;
        }

        private Transform GetWeaponModel(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            if (modelCache.TryGetValue(id, out Transform cached) && cached != null) return cached;

            WeaponDef def = WeaponDatabase.ById(id);
            if (def == null) return null;

            Transform built = WeaponModelFactory.Build(def, model, Game.Materials, "standard");
            built.name = "RouletteModel_" + id;
            built.gameObject.SetActive(false);
            modelCache[id] = built;
            return built;
        }

        /// <summary>Показать в слоте карусели оружие по id, карту джокера или ничего (null).</summary>
        private void ShowSlot(int index, string key)
        {
            Slot slot = slots[index];
            if (slot.active != null)
            {
                slot.active.gameObject.SetActive(false);
                slot.active = null;
            }
            slot.activeKey = key;

            if (key == CardKey)
            {
                if (index == 0 && jokerCard != null)
                {
                    jokerCard.localPosition = Vector3.zero;
                    jokerCard.localRotation = Quaternion.identity;
                    jokerCard.localScale = Vector3.one;
                    jokerCard.gameObject.SetActive(true);
                }
                return;
            }

            if (string.IsNullOrEmpty(key)) return;

            Transform m = GetWeaponModel(key);
            if (m == null) return;

            // Одна и та же модель (кэш) не может одновременно висеть в двух слотах:
            // если она уже занята другим слотом — отвязываем ссылку, чтобы тот её не погасил.
            for (int i = 0; i < slots.Length; i++)
            {
                if (i != index && slots[i].active == m)
                {
                    slots[i].active = null;
                    slots[i].activeKey = null;
                }
            }

            float baseScale = WeaponModelFactory.IsCompact(key) ? 1.7f : (WeaponModelFactory.IsHuge(key) ? 1.05f : 1.25f);
            float center = WeaponModelFactory.CenterZ(key);
            m.SetParent(slot.holder, false);
            m.localRotation = Quaternion.Euler(0f, 90f, 0f);
            m.localScale = Vector3.one * baseScale;
            m.localPosition = new Vector3(-center * baseScale, -0.055f * baseScale, 0f);
            m.gameObject.SetActive(true);
            slot.active = m;
        }

        private void UpdateSpinning(float dt)
        {
            stateTime += dt;
            float t = Mathf.Clamp01(stateTime / SpinDuration);

            // Крышка открывается в начале прокрутки.
            float lid = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(stateTime / LidOpenDuration));
            ApplyLid(lid);

            // Оружие вылетает из внутренностей кейса: карусель поднимается и вырастает.
            float rise = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(stateTime / SpinRiseDuration));
            spinRoot.localPosition = new Vector3(0f, Mathf.Lerp(-0.95f, 0f, rise), 0f);
            spinRoot.localScale = Vector3.one * Mathf.Lerp(0.35f, 1f, rise);

            // Быстрый старт и плавное замедление до полной остановки.
            float ease = 1f - Mathf.Pow(1f - t, 3f);
            spinAngle = 360f * SpinTurns * ease;
            spinRoot.localRotation = Quaternion.Euler(0f, spinAngle, 0f);

            // Ближе к остановке слот 0 фиксируется на выпавшем призе (или на карте джокера).
            if (t > 0.8f && !spinCardRevealed)
            {
                spinCardRevealed = true;
                slots[0].locked = true;
                ShowSlot(0, spinPrize.joker ? CardKey : (spinPrize.def != null ? spinPrize.def.id : null));
            }

            for (int i = 0; i < slots.Length; i++)
            {
                Slot slot = slots[i];

                // Проигравшие слоты перед остановкой уменьшаются и исчезают.
                float hideTarget = (t > 0.88f && i != 0) ? 0f : 1f;
                slot.hide = Mathf.MoveTowards(slot.hide, hideTarget, dt * 4.5f);
                slot.holder.localScale = Vector3.one * Mathf.Max(0.001f, slot.hide);

                if (slot.locked) continue;
                slot.swapCooldown -= dt;
                if (slot.swapCooldown > 0f) continue;

                // Пока слот проходит заднюю половину круга, подменяем оружие на следующее — как в рулетке.
                float azimuth = Mathf.Repeat(spinAngle + i * 120f + 180f, 360f) - 180f;
                if (Mathf.Abs(azimuth) > 95f)
                {
                    slot.swapCooldown = 0.1f;
                    string next = RandomWeaponId(slot.activeKey);
                    if (!string.IsNullOrEmpty(next)) ShowSlot(i, next);
                }
            }

            if (t >= 1f)
            {
                spinRoot.localRotation = Quaternion.identity;
                spinRoot.localPosition = Vector3.zero;
                spinRoot.localScale = Vector3.one;
                for (int i = 0; i < slots.Length; i++)
                {
                    slots[i].holder.localScale = Vector3.one;
                    slots[i].hide = 1f;
                    if (i != 0) ShowSlot(i, null);
                }

                System.Action done = spinDone;
                spinDone = null;
                done?.Invoke();
            }
        }

        private void OnSpinFinished(RoulettePrize prize)
        {
            if (this == null) return;
            currentPrize = prize;

            if (prize.joker)
            {
                BeginJoker();
                return;
            }

            // Обычный приз: над открытым кейсом появляется настоящий WeaponPickup на 30 секунд.
            offerBasePos = slots[0].holder.position;
            ShowSlot(0, null);
            ShowSlot(1, null);
            ShowSlot(2, null);
            showcasePickup = WeaponPickup.CreateShowcase(offerBasePos, prize.def, 1f);
            if (showcasePickup != null) showcasePickup.onCollected = OnShowcaseCollected;

            state = CaseState.Offering;
            stateTime = 0f;
            offeringRemaining = OfferDuration;
            lastCountdown = -1;
            glowTarget = 0f;

            StopCaseCamera(0.95f);
            Game.Roulette?.ReleaseControl();
            UpdateOfferingBanner();
            if (prize.def != null)
                Game.Message("Рулетка: [" + WeaponDatabase.RarityName(prize.rarity) + "] " + prize.def.displayName +
                             " — забери оружие из кейса за 30 секунд!");
        }

        private void UpdateOfferingBanner()
        {
            if (currentPrize.def == null) return;
            int seconds = Mathf.Max(0, Mathf.CeilToInt(offeringRemaining));
            string rarity = WeaponDatabase.RarityName(currentPrize.rarity).ToUpperInvariant();
            Game.Roulette?.SetBanner("ВЫПАЛО: [" + rarity + "] " + currentPrize.def.displayName,
                "Забери оружие из кейса (E) · осталось " + seconds + " с", currentPrize.Color);
        }

        private void UpdateOffering(float dt)
        {
            offeringRemaining -= dt;
            if (showcasePickup == null)
            {
                // Оружие забрали или убрали — закрываем кейс.
                state = CaseState.Closing;
                stateTime = 0f;
                return;
            }

            Vector3 bob = Vector3.up * (Mathf.Sin(Time.time * 2.2f + phase) * 0.035f);
            showcasePickup.SetBasePosition(offerBasePos + bob);

            int seconds = Mathf.Max(0, Mathf.CeilToInt(offeringRemaining));
            if (seconds != lastCountdown)
            {
                lastCountdown = seconds;
                UpdateOfferingBanner();
            }

            if (offeringRemaining <= 0f)
            {
                state = CaseState.Descending;
                stateTime = 0f;
                startDescendPos = showcasePickup.transform.position;
                endDescendPos = transform.TransformPoint(new Vector3(0f, 0.48f, 0f));
                Game.Roulette?.SetBanner("ВРЕМЯ ВЫШЛО", "Оружие медленно опускается обратно в кейс…",
                    new Color(1f, 0.55f, 0.35f));
            }
        }

        private void OnShowcaseCollected()
        {
            if (state != CaseState.Offering && state != CaseState.Descending) return;
            showcasePickup = null;
            state = CaseState.Closing;
            stateTime = 0f;
            Game.Roulette?.SetBanner("ОРУЖИЕ ЗАБРАНО", "Кейс закрывается…", new Color(0.55f, 0.95f, 0.65f));
        }

        private void UpdateDescending(float dt)
        {
            stateTime += dt;
            float k = Mathf.Clamp01(stateTime / DescendDuration);
            float e = Mathf.SmoothStep(0f, 1f, k);

            if (showcasePickup != null)
            {
                Vector3 p = Vector3.Lerp(startDescendPos, endDescendPos, e);
                p += Vector3.up * (Mathf.Sin(e * Mathf.PI) * 0.05f);
                showcasePickup.SetBasePosition(p);
                showcasePickup.showcaseScale = Mathf.Lerp(1f, 0.5f, e);
            }

            if (k >= 1f)
            {
                if (showcasePickup != null)
                {
                    Destroy(showcasePickup.gameObject);
                    showcasePickup = null;
                }
                state = CaseState.Closing;
                stateTime = 0f;
                Game.Roulette?.SetBanner("ОРУЖИЕ ОПУСТИЛОСЬ В КЕЙС", "Кейс закрывается…",
                    new Color(0.75f, 0.8f, 0.86f));
                Game.Message("Ты не забрал оружие — оно опустилось в кейс, и кейс закрывается.");
            }
        }

        private void UpdateClosing(float dt)
        {
            stateTime += dt;
            float k = Mathf.Clamp01(stateTime / CloseDuration);
            ApplyLid(1f - Mathf.SmoothStep(0f, 1f, k));
            if (k >= 1f) FinishToIdle();
        }

        // ------------------------------------------------------------------
        //  Джокер
        // ------------------------------------------------------------------

        private void BeginJoker()
        {
            state = CaseState.Joker;
            stateTime = 0f;
            sparkTimer = 0f;
            jokerRelocated = false;
            jokerWeaponDropped = false;
            glowTarget = 1f;

            if (!jokerCard.gameObject.activeSelf) ShowSlot(0, CardKey);
            ShowSlot(1, null);
            ShowSlot(2, null);
            slots[0].holder.localScale = Vector3.one;
            jokerCard.localPosition = Vector3.zero;
            jokerCard.localRotation = Quaternion.identity;
            jokerCard.localScale = Vector3.one * 0.25f;

            if (spinPrize.def != null)
                Game.Message("ДЖОКЕР! Легендарное оружие: " + spinPrize.def.displayName +
                             ". Кейс загорается красным и переезжает в случайное место…");
        }

        private void DropJokerWeapon(RoulettePrize prize)
        {
            if (prize.def == null) return;
            Vector3 drop = transform.position + transform.forward * 1.4f;
            if (Game.World != null) drop.y = Game.World.Ground(drop.x, drop.z) + 0.02f;
            WeaponPickup.Create(drop, prize.def);
        }

        private void ResetSpinRoot()
        {
            spinRoot.localRotation = Quaternion.identity;
            spinRoot.localPosition = Vector3.zero;
            spinRoot.localScale = Vector3.one;
            for (int i = 0; i < slots.Length; i++)
            {
                slots[i].holder.localScale = Vector3.one;
                slots[i].hide = 1f;
                slots[i].locked = false;
                ShowSlot(i, null);
            }
            jokerCard.gameObject.SetActive(false);
        }

        /// <summary>Скрыть кейс и перенести его в случайное место: внутрь дома или к стене дома/здания.</summary>
        private void RelocateHidden()
        {
            jokerRelocated = true;
            ResetSpinRoot();
            ApplyLid(0f);

            if (Game.World != null && Game.World.RandomJokerPoint(out Vector3 point, out float yaw))
            {
                transform.position = point;
                transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            }
            else if (Game.World != null)
            {
                transform.position = Game.World.RandomLootPoint();
                transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            }

            model.localScale = Vector3.one * 0.001f;
            Effects.Impact(transform.position + Vector3.up * 0.9f, Vector3.up, new Color(1f, 0.82f, 0.35f));
            RetargetCaseCamera(0.45f);
        }

        private void UpdateJoker(float dt)
        {
            stateTime += dt;
            float t = stateTime;
            float vanishEnd = JokerRevealTime + JokerVanishDuration;
            float appearEnd = vanishEnd + JokerAppearDuration;

            if (t < JokerRevealTime)
            {
                model.localScale = Vector3.one;

                // Карта джокера выныривает из кейса, раскручивается и парит, покачиваясь.
                float rise = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 0.6f));
                float pop = Mathf.Sin(Mathf.Clamp01(t / 0.6f) * Mathf.PI * 0.5f);
                jokerCard.localPosition = new Vector3(0f,
                    Mathf.Lerp(-0.12f, 0.36f, rise) + Mathf.Sin(t * 3.4f) * 0.055f * rise,
                    Mathf.Lerp(0f, -0.42f, rise));
                float revealSpin = Mathf.Lerp(0f, 360f, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 0.85f)));
                float wobbleY = Mathf.Sin(t * 2.7f) * 16f * rise;
                float wobbleZ = Mathf.Sin(t * 3.9f + 0.6f) * 7f * rise;
                jokerCard.localRotation = Quaternion.Euler(0f, revealSpin + wobbleY, wobbleZ);
                float scale = Mathf.Lerp(0.25f, 1.18f, pop) * (1f + Mathf.Sin(t * 5.2f) * 0.035f * rise);
                jokerCard.localScale = Vector3.one * scale;

                // Красные искры вокруг загорающегося кейса.
                sparkTimer -= dt;
                if (sparkTimer <= 0f)
                {
                    sparkTimer = 0.2f;
                    Vector3 local = new Vector3(Random.Range(-0.95f, 0.95f), Random.Range(0.25f, 1.25f),
                        Random.Range(-0.45f, 0.65f));
                    Effects.Impact(transform.TransformPoint(local), transform.up, new Color(1f, 0.22f, 0.16f));
                }
            }
            else if (t < vanishEnd)
            {
                if (!jokerWeaponDropped)
                {
                    jokerWeaponDropped = true;
                    DropJokerWeapon(spinPrize);
                }

                float k = Mathf.Clamp01((t - JokerRevealTime) / JokerVanishDuration);
                jokerCard.localScale = Vector3.one * Mathf.Max(0.001f,
                    Mathf.Lerp(1.18f, 0.001f, Mathf.Clamp01(k / 0.6f)));
                float s = 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((k - 0.2f) / 0.8f));
                model.localScale = Vector3.one * Mathf.Max(0.001f, s);

                if (k >= 1f) RelocateHidden();
            }
            else if (t < appearEnd)
            {
                if (!jokerRelocated) RelocateHidden();

                // Кейс появляется закрытым в новом месте с золотым свечением.
                float k = Mathf.Clamp01((t - vanishEnd) / JokerAppearDuration);
                float s = Mathf.Sin(k * Mathf.PI * 0.5f);
                float overshoot = 1f + Mathf.Sin(k * Mathf.PI) * 0.14f;
                model.localScale = Vector3.one * Mathf.Max(0.001f, s * overshoot);
                glowTarget = 1f - Mathf.SmoothStep(0f, 1f, k) * 0.85f;
            }
            else if (t < JokerTotalTime)
            {
                model.localScale = Vector3.one;
                glowTarget = 0.15f;
            }
            else
            {
                FinishToIdle();
            }
        }

        private void FinishToIdle()
        {
            state = CaseState.Idle;
            stateTime = 0f;
            showcasePickup = null;
            currentPrize = default;
            glowTarget = 0f;
            ResetSpinRoot();
            model.localScale = Vector3.one;
            ApplyLid(0f);
            SetRegistered(true);
            StopCaseCamera(0.7f);
            Game.Roulette?.EndSequence();
        }

        // ------------------------------------------------------------------
        //  Кинематографичная камера прокрутки
        // ------------------------------------------------------------------

        private void StartCaseCamera(float blend)
        {
            if (Game.Player == null || Game.Player.viewCamera == null) return;
            ComputeCaseCameraPose(out Vector3 pos, out Quaternion rot, out float fov);
            Game.Player.BeginCinematic(pos, rot, fov, blend);
            caseCameraOn = true;
            Game.Hud?.SetCinematic(true);
        }

        private void RetargetCaseCamera(float blend)
        {
            if (!caseCameraOn || Game.Player == null || Game.Player.viewCamera == null) return;
            ComputeCaseCameraPose(out Vector3 pos, out Quaternion rot, out float fov);
            Game.Player.RetargetCinematic(pos, rot, fov, blend);
        }

        private void StopCaseCamera(float blend)
        {
            if (!caseCameraOn) return;
            caseCameraOn = false;
            Game.Hud?.SetCinematic(false);
            if (Game.Player == null) return;
            if (blend <= 0.001f) Game.Player.ResetCinematic();
            else Game.Player.EndCinematic(blend);
        }

        private void LateUpdate()
        {
            if (!caseCameraOn) return;
            if (Game.Player == null || Game.Player.viewCamera == null)
            {
                caseCameraOn = false;
                return;
            }
            ComputeCaseCameraPose(out Vector3 pos, out Quaternion rot, out float fov);
            Game.Player.UpdateCinematic(pos, rot, fov);
        }

        /// <summary>Точка съёмки перед открытым кейсом: виден корпус, крышка и вращающаяся карусель оружия.</summary>
        private void ComputeCaseCameraPose(out Vector3 pos, out Quaternion rot, out float fov)
        {
            fov = CaseCameraFov;
            Vector3 focus = transform.TransformPoint(new Vector3(0f, 1.26f, 0.5f));
            Vector3 origin = transform.TransformPoint(new Vector3(0f, 1.5f, 0.35f));
            Vector3 desired = transform.TransformPoint(new Vector3(0.78f, 1.86f, 3.25f));

            Vector3 toCam = desired - origin;
            float maxDist = toCam.magnitude;
            if (maxDist > 0.01f)
            {
                Vector3 dir = toCam / maxDist;
                int count = Physics.SphereCastNonAlloc(origin, 0.22f, dir, cameraHits, maxDist, ~0,
                    QueryTriggerInteraction.Ignore);
                float allowed = maxDist;
                for (int i = 0; i < count; i++)
                {
                    RaycastHit hit = cameraHits[i];
                    Collider col = hit.collider;
                    if (col == null) continue;
                    if (col.transform.IsChildOf(transform)) continue;
                    if (col is CharacterController) continue;
                    if (col.GetComponentInParent<FirstPersonController>() != null) continue;
                    if (hit.distance < allowed) allowed = hit.distance;
                }
                if (allowed < maxDist)
                {
                    // В тесном помещении придвигаем камеру ближе, но не внутрь кейса.
                    float dist = Mathf.Clamp(allowed - 0.1f, 1.2f, maxDist);
                    desired = origin + dir * dist;
                }
            }

            float minY = transform.position.y + 1.3f;
            if (desired.y < minY) desired.y = minY;
            pos = desired;
            Vector3 look = focus - pos;
            if (look.sqrMagnitude < 0.001f) look = transform.forward;
            rot = Quaternion.LookRotation(look, Vector3.up);
        }

        private void ApplyLid(float open)
        {
            lidOpen = Mathf.Clamp01(open);
            if (lidPivot != null)
                lidPivot.localRotation = Quaternion.Euler(LidOpenAngle * lidOpen, 0f, 0f);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            UpdateGlow(dt);

            switch (state)
            {
                case CaseState.Spinning: UpdateSpinning(dt); break;
                case CaseState.Offering: UpdateOffering(dt); break;
                case CaseState.Descending: UpdateDescending(dt); break;
                case CaseState.Closing: UpdateClosing(dt); break;
                case CaseState.Joker: UpdateJoker(dt); break;
                default: break;
            }
        }

        private void UpdateGlow(float dt)
        {
            glowTint = Mathf.MoveTowards(glowTint, glowTarget, dt * (glowTarget > glowTint ? 2.4f : 1.4f));

            float pulseSpeed = Mathf.Lerp(3.1f, 9.5f, glowTint);
            float pulse = Mathf.Sin(Time.time * pulseSpeed + phase) * Mathf.Lerp(0.45f, 1.15f, glowTint);
            Color lightColor = Color.Lerp(GoldLight, RedLight, glowTint);

            if (glow != null)
            {
                glow.color = lightColor;
                glow.intensity = Mathf.Lerp(2.1f, 3.4f, glowTint) + pulse;
            }
            if (panelLight != null)
            {
                panelLight.color = lightColor;
                panelLight.intensity = Mathf.Lerp(1.0f, 1.8f, glowTint) + pulse * 0.35f;
            }
            if (glowMat != null)
                SetUnlitColor(glowMat, Color.Lerp(GoldGlow, RedGlow, glowTint));
            if (interiorLight != null)
            {
                interiorLight.color = lightColor;
                interiorLight.intensity = Mathf.MoveTowards(interiorLight.intensity, lidOpen * 1.2f, dt * 3.5f);
            }
        }

        // ------------------------------------------------------------------
        //  Розыгрыш и шансы
        // ------------------------------------------------------------------

        public void Relocate()
        {
            if (Game.World != null && Game.World.RandomJokerPoint(out Vector3 point, out float yaw))
            {
                transform.position = point;
                transform.rotation = Quaternion.Euler(0f, yaw, 0f);
                Effects.Impact(point + Vector3.up * 0.9f, Vector3.up, new Color(1f, 0.82f, 0.35f));
                return;
            }

            if (Game.World != null)
            {
                transform.position = Game.World.RandomLootPoint();
                transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            }
        }

        /// <summary>Смещение первого кейса относительно центра лагеря: слева от тропы, рядом с костром и спавном.</summary>
        public static readonly Vector3 CampSpawnOffset = new Vector3(-3.45f, 0f, 3.15f);

        public static void SpawnInitial()
        {
            if (instance != null || Game.World == null) return;

            // Первый кейс всегда ждёт игрока в лагере — рядом с костром и точкой спавна.
            Vector3 point = WorldLayout.Camp + CampSpawnOffset;
            point.y = Game.World.Ground(point.x, point.z) + 0.02f;

            // Разворачиваем кейс передней панелью к игроку на спавне.
            Vector3 toSpawn = WorldLayout.Spawn - point;
            toSpawn.y = 0f;
            float yaw = toSpawn.sqrMagnitude > 0.01f
                ? Mathf.Atan2(toSpawn.x, toSpawn.z) * Mathf.Rad2Deg
                : 0f;

            var go = new GameObject("LootCase");
            go.transform.position = point;
            go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            go.AddComponent<LootCase>();
        }

        /// <summary>Розыгрыш приза для указанного раунда: чем выше раунд, тем выше шансы редкого и джокера.</summary>
        public static RoulettePrize Roll(int round)
        {
            round = Mathf.Max(1, round);
            float t = Mathf.Clamp01((round - 1) / 24f);
            float e = Mathf.SmoothStep(0f, 1f, t);

            float common = Mathf.Lerp(44f, 8f, e);
            float uncommon = Mathf.Lerp(30f, 20f, e);
            float rare = Mathf.Lerp(17f, 27f, e);
            float epic = Mathf.Lerp(7f, 24f, e);
            float legendary = Mathf.Lerp(1.4f, 13f, e);
            float joker = Mathf.Lerp(0.35f, 8f, e);
            float total = common + uncommon + rare + epic + legendary + joker;

            float roll = Next01() * total;
            if (roll < common) return Pick(Rarity.Common);
            roll -= common;
            if (roll < uncommon) return Pick(Rarity.Uncommon);
            roll -= uncommon;
            if (roll < rare) return Pick(Rarity.Rare);
            roll -= rare;
            if (roll < epic) return Pick(Rarity.Epic);
            roll -= epic;
            if (roll < legendary) return Pick(Rarity.Legendary);

            // ДЖОКЕР: легендарное оружие + переезд кейса к случайному дому.
            return new RoulettePrize
            {
                joker = true,
                rarity = Rarity.Legendary,
                def = WeaponDatabase.RandomOfRarity(Rarity.Legendary)
            };
        }

        private static RoulettePrize Pick(Rarity rarity)
        {
            return new RoulettePrize
            {
                joker = false,
                rarity = rarity,
                def = WeaponDatabase.RandomOfRarity(rarity)
            };
        }

        private static float Next01()
        {
            return Game.Rng != null ? (float)Game.Rng.NextDouble() : Random.value;
        }

        // ------------------------------------------------------------------
        //  Визуал кейса
        // ------------------------------------------------------------------

        private void Awake()
        {
            var box = gameObject.AddComponent<BoxCollider>();
            box.center = new Vector3(0f, 0.37f, 0f);
            box.size = new Vector3(1.68f, 0.74f, 0.8f);
            BuildVisual();
        }

        private void BuildVisual()
        {
            model = new GameObject("Model").transform;
            model.SetParent(transform, false);

            Material body = Game.Materials.SkinMat("lootcase_body", new Color(0.11f, 0.14f, 0.16f), null, 0.55f, 0.5f);
            Material lidMat = Game.Materials.SkinMat("lootcase_lid", new Color(0.16f, 0.2f, 0.2f), null, 0.5f, 0.45f);
            Material trim = Game.Materials.SkinMat("lootcase_trim", new Color(0.1f, 0.1f, 0.11f), null, 0.7f, 0.4f);
            Material gold = Game.Materials.SkinMat("lootcase_gold", new Color(0.95f, 0.72f, 0.22f), null, 0.9f, 0.82f);
            Material velvet = Game.Materials.SkinMat("lootcase_velvet", new Color(0.22f, 0.05f, 0.08f), null, 0f, 0.25f);
            Material cyan = Game.Materials.GlowCyan;
            glowMat = MakeUnlit(new Color(1f, 0.78f, 0.3f));

            // ----- Полый корпус: дно, четыре стенки и открытая полость внутри (длина 1.6 м) -----
            Part(PrimitiveType.Cube, "BodyBottom", new Vector3(0f, 0.06f, 0f), new Vector3(1.6f, 0.06f, 0.72f), Vector3.zero, body, model);
            Part(PrimitiveType.Cube, "BodyFront", new Vector3(0f, 0.355f, 0.335f), new Vector3(1.6f, 0.53f, 0.05f), Vector3.zero, body, model);
            Part(PrimitiveType.Cube, "BodyBack", new Vector3(0f, 0.355f, -0.335f), new Vector3(1.6f, 0.53f, 0.05f), Vector3.zero, body, model);
            Part(PrimitiveType.Cube, "BodyLeft", new Vector3(-0.775f, 0.355f, 0f), new Vector3(0.05f, 0.53f, 0.62f), Vector3.zero, body, model);
            Part(PrimitiveType.Cube, "BodyRight", new Vector3(0.775f, 0.355f, 0f), new Vector3(0.05f, 0.53f, 0.62f), Vector3.zero, body, model);

            // Бархатная отделка внутренностей, чтобы оружие эффектно вылетало из полости.
            Part(PrimitiveType.Cube, "InteriorFloor", new Vector3(0f, 0.094f, 0f), new Vector3(1.48f, 0.014f, 0.6f), Vector3.zero, velvet, model);
            Part(PrimitiveType.Cube, "InteriorBack", new Vector3(0f, 0.355f, -0.306f), new Vector3(1.48f, 0.5f, 0.012f), Vector3.zero, velvet, model);
            Part(PrimitiveType.Cube, "InteriorFront", new Vector3(0f, 0.355f, 0.306f), new Vector3(1.48f, 0.5f, 0.012f), Vector3.zero, velvet, model);
            Part(PrimitiveType.Cube, "InteriorLeft", new Vector3(-0.748f, 0.355f, 0f), new Vector3(0.012f, 0.5f, 0.6f), Vector3.zero, velvet, model);
            Part(PrimitiveType.Cube, "InteriorRight", new Vector3(0.748f, 0.355f, 0f), new Vector3(0.012f, 0.5f, 0.6f), Vector3.zero, velvet, model);

            // Светящаяся кромка по периметру полости.
            Part(PrimitiveType.Cube, "RimGlowFront", new Vector3(0f, 0.606f, 0.3f), new Vector3(1.44f, 0.014f, 0.022f), Vector3.zero, glowMat, model);
            Part(PrimitiveType.Cube, "RimGlowBack", new Vector3(0f, 0.606f, -0.3f), new Vector3(1.44f, 0.014f, 0.022f), Vector3.zero, glowMat, model);
            Part(PrimitiveType.Cube, "RimGlowLeft", new Vector3(-0.742f, 0.606f, 0f), new Vector3(0.022f, 0.014f, 0.58f), Vector3.zero, glowMat, model);
            Part(PrimitiveType.Cube, "RimGlowRight", new Vector3(0.742f, 0.606f, 0f), new Vector3(0.022f, 0.014f, 0.58f), Vector3.zero, glowMat, model);

            // Золотой ободок корпуса, уголки, стяжки и ручки.
            Part(PrimitiveType.Cube, "RimFront", new Vector3(0f, 0.62f, 0.34f), new Vector3(1.66f, 0.035f, 0.075f), Vector3.zero, gold, model);
            Part(PrimitiveType.Cube, "RimBack", new Vector3(0f, 0.62f, -0.34f), new Vector3(1.66f, 0.035f, 0.075f), Vector3.zero, gold, model);
            Part(PrimitiveType.Cube, "RimLeft", new Vector3(-0.8f, 0.62f, 0f), new Vector3(0.075f, 0.035f, 0.76f), Vector3.zero, gold, model);
            Part(PrimitiveType.Cube, "RimRight", new Vector3(0.8f, 0.62f, 0f), new Vector3(0.075f, 0.035f, 0.76f), Vector3.zero, gold, model);

            for (int sx = -1; sx <= 1; sx += 2)
            {
                for (int sz = -1; sz <= 1; sz += 2)
                {
                    Part(PrimitiveType.Cube, "Corner", new Vector3(sx * 0.805f, 0.355f, sz * 0.355f),
                        new Vector3(0.085f, 0.56f, 0.085f), Vector3.zero, trim, model);
                }
                Part(PrimitiveType.Cube, "StrapFront" + sx, new Vector3(sx * 0.55f, 0.35f, 0.363f),
                    new Vector3(0.07f, 0.54f, 0.022f), Vector3.zero, gold, model);
                Part(PrimitiveType.Cube, "StrapBack" + sx, new Vector3(sx * 0.55f, 0.35f, -0.363f),
                    new Vector3(0.07f, 0.54f, 0.022f), Vector3.zero, gold, model);
                Part(PrimitiveType.Cube, "Handle" + sx, new Vector3(sx * 0.845f, 0.42f, 0f),
                    new Vector3(0.05f, 0.1f, 0.28f), Vector3.zero, trim, model);
                Part(PrimitiveType.Cube, "Skid" + sx, new Vector3(sx * 0.58f, 0.022f, 0f),
                    new Vector3(0.16f, 0.045f, 0.78f), Vector3.zero, trim, model);
            }

            // Передняя панель: экран, индикаторы и защёлка.
            Part(PrimitiveType.Cube, "FrontPanel", new Vector3(0f, 0.4f, 0.363f), new Vector3(0.74f, 0.22f, 0.02f), Vector3.zero, trim, model);
            Part(PrimitiveType.Cube, "FrontScreen", new Vector3(0f, 0.43f, 0.376f), new Vector3(0.56f, 0.07f, 0.01f), Vector3.zero, glowMat, model);
            Part(PrimitiveType.Cube, "FrontStatusA", new Vector3(-0.26f, 0.355f, 0.376f), new Vector3(0.09f, 0.025f, 0.01f), Vector3.zero, cyan, model);
            Part(PrimitiveType.Cube, "FrontStatusB", new Vector3(0.26f, 0.355f, 0.376f), new Vector3(0.09f, 0.025f, 0.01f), Vector3.zero, cyan, model);
            Part(PrimitiveType.Cube, "LatchFront", new Vector3(0f, 0.6f, 0.385f), new Vector3(0.2f, 0.1f, 0.035f), Vector3.zero, gold, model);

            // Петли крышки.
            for (int sx = -1; sx <= 1; sx += 2)
            {
                Part(PrimitiveType.Cylinder, "Hinge" + sx, new Vector3(sx * 0.52f, 0.625f, -0.372f),
                    new Vector3(0.07f, 0.11f, 0.07f), new Vector3(0f, 0f, 90f), trim, model);
            }

            // ----- Шарнирная крышка: ось вращения у задней кромки (длина 1.68 м) -----
            lidPivot = new GameObject("LidPivot").transform;
            lidPivot.SetParent(model, false);
            lidPivot.localPosition = new Vector3(0f, 0.62f, -0.36f);

            Part(PrimitiveType.Cube, "LidSlab", new Vector3(0f, 0.05f, 0.4f), new Vector3(1.68f, 0.1f, 0.8f), Vector3.zero, lidMat, lidPivot);
            Part(PrimitiveType.Cube, "LidTrimFront", new Vector3(0f, 0.106f, 0.76f), new Vector3(1.62f, 0.022f, 0.06f), Vector3.zero, gold, lidPivot);
            Part(PrimitiveType.Cube, "LidTrimBack", new Vector3(0f, 0.106f, 0.04f), new Vector3(1.62f, 0.022f, 0.06f), Vector3.zero, gold, lidPivot);
            Part(PrimitiveType.Cube, "LidTrimLeft", new Vector3(-0.805f, 0.106f, 0.4f), new Vector3(0.05f, 0.022f, 0.66f), Vector3.zero, gold, lidPivot);
            Part(PrimitiveType.Cube, "LidTrimRight", new Vector3(0.805f, 0.106f, 0.4f), new Vector3(0.05f, 0.022f, 0.66f), Vector3.zero, gold, lidPivot);
            Part(PrimitiveType.Cube, "LidEmblem", new Vector3(0f, 0.113f, 0.4f), new Vector3(0.2f, 0.02f, 0.2f), new Vector3(0f, 45f, 0f), glowMat, lidPivot);
            Part(PrimitiveType.Sphere, "LidEmblemStud", new Vector3(0f, 0.13f, 0.4f), new Vector3(0.08f, 0.04f, 0.08f), Vector3.zero, gold, lidPivot);
            Part(PrimitiveType.Cube, "LidPad", new Vector3(0f, -0.006f, 0.4f), new Vector3(1.5f, 0.014f, 0.68f), Vector3.zero, velvet, lidPivot);
            Part(PrimitiveType.Cube, "LidLatch", new Vector3(0f, 0.02f, 0.802f), new Vector3(0.2f, 0.09f, 0.03f), Vector3.zero, gold, lidPivot);

            for (int sx = -1; sx <= 1; sx += 2)
            {
                for (int sz = 0; sz < 2; sz++)
                {
                    Part(PrimitiveType.Cube, "LidCorner", new Vector3(sx * 0.815f, 0.06f, 0.02f + sz * 0.76f),
                        new Vector3(0.085f, 0.085f, 0.085f), Vector3.zero, trim, lidPivot);
                }
            }

            // Золотое свечение-ореол у основания.
            Part(PrimitiveType.Cylinder, "GlowRing", new Vector3(0f, 0.028f, 0f), new Vector3(2.3f, 0.012f, 1.28f), Vector3.zero, glowMat, model);
            Part(PrimitiveType.Cylinder, "GlowRingCore", new Vector3(0f, 0.038f, 0f), new Vector3(1.86f, 0.012f, 0.9f), Vector3.zero, glowMat, model);

            // Свет: основной ореол, подсветка панели и тёплый свет внутри полости.
            var lightGo = new GameObject("Glow");
            lightGo.transform.SetParent(model, false);
            lightGo.transform.localPosition = new Vector3(0f, 1.55f, 0.3f);
            glow = lightGo.AddComponent<Light>();
            glow.type = LightType.Point;
            glow.color = GoldLight;
            glow.intensity = 2.2f;
            glow.range = 9.5f;
            glow.shadows = LightShadows.None;

            var panelGo = new GameObject("GlowPanel");
            panelGo.transform.SetParent(model, false);
            panelGo.transform.localPosition = new Vector3(0f, 0.55f, 0.8f);
            panelLight = panelGo.AddComponent<Light>();
            panelLight.type = LightType.Point;
            panelLight.color = new Color(1f, 0.72f, 0.22f);
            panelLight.intensity = 1.1f;
            panelLight.range = 5.5f;
            panelLight.shadows = LightShadows.None;

            var innerGo = new GameObject("InteriorLight");
            innerGo.transform.SetParent(model, false);
            innerGo.transform.localPosition = new Vector3(0f, 0.42f, 0f);
            interiorLight = innerGo.AddComponent<Light>();
            interiorLight.type = LightType.Point;
            interiorLight.color = GoldLight;
            interiorLight.intensity = 0f;
            interiorLight.range = 3.2f;
            interiorLight.shadows = LightShadows.None;

            BuildSlots();
        }

        private void BuildSlots()
        {
            spinRoot = new GameObject("SpinRoot").transform;
            spinRoot.SetParent(model, false);

            for (int i = 0; i < slots.Length; i++)
            {
                float angle = i * 120f;
                float rad = angle * Mathf.Deg2Rad;
                var holder = new GameObject("RouletteSlot" + i).transform;
                holder.SetParent(spinRoot, false);
                holder.localPosition = new Vector3(Mathf.Sin(rad) * SpinRadius, HoverHeight, Mathf.Cos(rad) * SpinRadius);
                holder.localRotation = Quaternion.Euler(0f, angle, 0f);
                slots[i] = new Slot { holder = holder };
            }

            BuildJokerCard(slots[0].holder);
            spinRoot.gameObject.SetActive(true);
        }

        private void BuildJokerCard(Transform parent)
        {
            jokerCard = new GameObject("JokerCard").transform;
            jokerCard.SetParent(parent, false);

            Material white = MakeUnlit(new Color(0.95f, 0.91f, 0.82f));
            Material red = MakeUnlit(new Color(0.88f, 0.12f, 0.14f));
            Material black = MakeUnlit(new Color(0.08f, 0.07f, 0.1f));
            Material goldUnlit = MakeUnlit(new Color(1f, 0.78f, 0.25f));
            Material purple = MakeUnlit(new Color(0.22f, 0.08f, 0.26f));
            Material face = MakeUnlit(new Color(0.98f, 0.93f, 0.82f));

            // Основа карты и рамка.
            Part(PrimitiveType.Cube, "CardBase", Vector3.zero, new Vector3(0.56f, 0.8f, 0.03f), Vector3.zero, white, jokerCard);
            Part(PrimitiveType.Cube, "CardBorderTop", new Vector3(0f, 0.37f, 0.019f), new Vector3(0.52f, 0.03f, 0.008f), Vector3.zero, red, jokerCard);
            Part(PrimitiveType.Cube, "CardBorderBottom", new Vector3(0f, -0.37f, 0.019f), new Vector3(0.52f, 0.03f, 0.008f), Vector3.zero, red, jokerCard);
            Part(PrimitiveType.Cube, "CardBorderLeft", new Vector3(-0.255f, 0f, 0.019f), new Vector3(0.03f, 0.72f, 0.008f), Vector3.zero, red, jokerCard);
            Part(PrimitiveType.Cube, "CardBorderRight", new Vector3(0.255f, 0f, 0.019f), new Vector3(0.03f, 0.72f, 0.008f), Vector3.zero, red, jokerCard);
            Part(PrimitiveType.Cube, "CardPanel", new Vector3(0f, 0.03f, 0.019f), new Vector3(0.38f, 0.5f, 0.006f), Vector3.zero, purple, jokerCard);
            Part(PrimitiveType.Cube, "CardBack", new Vector3(0f, 0f, -0.019f), new Vector3(0.44f, 0.62f, 0.006f), Vector3.zero, red, jokerCard);

            // Лицо шута.
            Part(PrimitiveType.Sphere, "JesterFace", new Vector3(0f, 0.13f, 0.035f), new Vector3(0.16f, 0.18f, 0.04f), Vector3.zero, face, jokerCard);
            Part(PrimitiveType.Cube, "JesterEyeL", new Vector3(-0.04f, 0.155f, 0.058f), new Vector3(0.028f, 0.036f, 0.014f), Vector3.zero, black, jokerCard);
            Part(PrimitiveType.Cube, "JesterEyeR", new Vector3(0.04f, 0.155f, 0.058f), new Vector3(0.028f, 0.036f, 0.014f), Vector3.zero, black, jokerCard);
            Part(PrimitiveType.Sphere, "JesterNose", new Vector3(0f, 0.118f, 0.062f), new Vector3(0.035f, 0.035f, 0.02f), Vector3.zero, red, jokerCard);
            Part(PrimitiveType.Cube, "JesterSmile", new Vector3(0f, 0.084f, 0.058f), new Vector3(0.1f, 0.016f, 0.01f), Vector3.zero, red, jokerCard);

            // Колпак с тремя рожками и бубенцами.
            Part(PrimitiveType.Cylinder, "HatCenter", new Vector3(0f, 0.265f, 0.03f), new Vector3(0.1f, 0.075f, 0.05f), Vector3.zero, red, jokerCard);
            Part(PrimitiveType.Cylinder, "HatLeft", new Vector3(-0.14f, 0.255f, 0.03f), new Vector3(0.09f, 0.07f, 0.05f), new Vector3(0f, 0f, 38f), black, jokerCard);
            Part(PrimitiveType.Cylinder, "HatRight", new Vector3(0.14f, 0.255f, 0.03f), new Vector3(0.09f, 0.07f, 0.05f), new Vector3(0f, 0f, -38f), red, jokerCard);
            Part(PrimitiveType.Sphere, "BellTop", new Vector3(0f, 0.35f, 0.03f), Vector3.one * 0.06f, Vector3.zero, goldUnlit, jokerCard);
            Part(PrimitiveType.Sphere, "BellLeft", new Vector3(-0.195f, 0.31f, 0.03f), Vector3.one * 0.055f, Vector3.zero, goldUnlit, jokerCard);
            Part(PrimitiveType.Sphere, "BellRight", new Vector3(0.195f, 0.31f, 0.03f), Vector3.one * 0.055f, Vector3.zero, goldUnlit, jokerCard);
            Part(PrimitiveType.Cube, "HatCollar", new Vector3(0f, 0.222f, 0.036f), new Vector3(0.26f, 0.035f, 0.045f), Vector3.zero, goldUnlit, jokerCard);

            // Буква J в нижней части карты.
            Part(PrimitiveType.Cube, "LetterJStem", new Vector3(0.015f, -0.15f, 0.026f), new Vector3(0.05f, 0.2f, 0.012f), Vector3.zero, goldUnlit, jokerCard);
            Part(PrimitiveType.Cube, "LetterJHook", new Vector3(-0.025f, -0.25f, 0.026f), new Vector3(0.13f, 0.045f, 0.012f), Vector3.zero, goldUnlit, jokerCard);
            Part(PrimitiveType.Cube, "LetterJTip", new Vector3(-0.075f, -0.215f, 0.026f), new Vector3(0.04f, 0.07f, 0.012f), Vector3.zero, goldUnlit, jokerCard);

            // Угловые ромбы.
            for (int sx = -1; sx <= 1; sx += 2)
            {
                for (int sy = -1; sy <= 1; sy += 2)
                {
                    Part(PrimitiveType.Cube, "CardDiamond", new Vector3(sx * 0.205f, sy * 0.31f, 0.022f),
                        new Vector3(0.05f, 0.05f, 0.01f), new Vector3(0f, 0f, 45f), goldUnlit, jokerCard);
                }
            }

            jokerCard.gameObject.SetActive(false);
        }

        private static Shader FindUnlitShader()
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null) shader = Shader.Find("Unlit/Color");
            if (shader == null) shader = Shader.Find("Diffuse");
            return shader;
        }

        private static Material MakeUnlit(Color color)
        {
            var material = new Material(FindUnlitShader());
            SetUnlitColor(material, color);
            return material;
        }

        private static void SetUnlitColor(Material material, Color color)
        {
            if (material == null) return;
            material.color = color;
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color")) material.SetColor("_Color", color);
        }

        private static void Part(PrimitiveType type, string name, Vector3 position, Vector3 scale,
            Vector3 euler, Material material, Transform parent)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localRotation = Quaternion.Euler(euler);
            go.transform.localScale = scale;
            Destroy(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().sharedMaterial = material;
        }
    }
}
