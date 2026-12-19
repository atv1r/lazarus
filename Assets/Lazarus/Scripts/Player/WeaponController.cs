using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lazarus
{
    public class WeaponController : MonoBehaviour
    {
        public class Slot
        {
            public WeaponDef def;
            public int mag;
            public int reserve;
            public int level;
            public string skinId;
            /// <summary>Уровни (0..7) каждой категории модификаций из третьего ларька.</summary>
            public int[] mods = new int[WeaponMods.Count];

            public Slot(WeaponDef definition, int magazine, int ammo, string skin = null, int[] installedMods = null)
            {
                def = definition;
                mag = magazine;
                reserve = ammo;
                level = 0;
                // По умолчанию всё оружие использует заводской скин; остальные скины покупаются у торговца.
                skinId = !string.IsNullOrEmpty(skin) ? skin : "standard";
                if (installedMods != null)
                {
                    for (int i = 0; i < mods.Length && i < installedMods.Length; i++)
                        mods[i] = Mathf.Clamp(installedMods[i], 0, WeaponMods.MaxTierFor(def, (ModCategory)i));
                }
            }

            public int ModLevel(ModCategory category) => mods[(int)category];

            public int[] ModsSnapshot()
            {
                var copy = new int[mods.Length];
                System.Array.Copy(mods, copy, mods.Length);
                return copy;
            }

            /// <summary>Предмет, установленный в категории (уровень 0 — заводская деталь без бонусов).</summary>
            public WeaponModTier Mod(ModCategory category)
            {
                int lvl = ModLevel(category);
                return lvl <= 0 ? WeaponMods.Neutral : WeaponMods.GetTier(def, category, lvl);
            }

            public float WorkbenchDamageMultiplier => 1f + 0.25f * level;
            /// <summary>Итоговый множитель урона: верстак + дуло/ствол + возможный штраф глушителя.</summary>
            public float DamageMultiplier => WorkbenchDamageMultiplier * Mod(ModCategory.Muzzle).damageMul * Mod(ModCategory.Suppressor).damageMul;
            public float ReloadMultiplier => Mathf.Max(0.25f, (1f - 0.12f * level)
                * Mod(ModCategory.Reload).reloadMul * Mod(ModCategory.Magazine).reloadMul * Mod(ModCategory.Stock).reloadMul);
            public float SpreadMultiplier => Mathf.Max(0.15f, (1f - 0.1f * level)
                * Mod(ModCategory.Suppressor).spreadMul * Mod(ModCategory.Stock).spreadMul * Mod(ModCategory.Optic).spreadMul
                * Mod(ModCategory.Muzzle).spreadMul * Mod(ModCategory.Trigger).spreadMul * Mod(ModCategory.Reload).spreadMul);
            public float RecoilMultiplier => Mathf.Max(0.2f, Mod(ModCategory.Stock).recoilMul * Mod(ModCategory.Suppressor).recoilMul
                * Mod(ModCategory.Muzzle).recoilMul * Mod(ModCategory.Trigger).recoilMul * Mod(ModCategory.Magazine).recoilMul);
            public float FlashMultiplier => Mathf.Max(0.08f, Mod(ModCategory.Suppressor).flashMul);
            public float RangeMultiplier => Mod(ModCategory.Muzzle).rangeMul * Mod(ModCategory.Suppressor).rangeMul;
            /// <summary>Скорострельность: УСМ сокращает интервал между выстрелами.</summary>
            public float FireInterval(WeaponDef definition)
            {
                if (definition == null) return 0.2f;
                return Mathf.Max(0.035f, definition.fireInterval * Mod(ModCategory.Trigger).fireRateMul);
            }

            public int EffectiveMagazine(WeaponDef definition)
            {
                if (definition == null || definition.kind == WeaponKind.Melee) return 0;
                float bonus = 1f + Mod(ModCategory.Magazine).capacityBonus;
                return Mathf.Max(1, Mathf.CeilToInt(definition.magazine * bonus));
            }

            public float EffectiveAdsFov(float baseFov)
            {
                return Mathf.Max(10f, baseFov - Mod(ModCategory.Optic).adsFovDelta);
            }

            public float EffectiveAdsSensitivity(float baseSensitivity)
            {
                return baseSensitivity * Mod(ModCategory.Optic).sensMul * Mod(ModCategory.Stock).sensMul;
            }
        }

        public Transform cameraTransform;
        public FirstPersonController player;

        private readonly Slot[] slots = new Slot[3];
        private int active = 1;
        private float nextFire;
        private bool reloading;
        private float reloadEnd;

        private Transform viewModelRoot;
        private Transform weaponModelRoot;
        private Transform muzzlePoint;
        private Vector3 viewModelBasePosition;
        private Quaternion viewModelBaseRotation = Quaternion.identity;
        private float viewModelScale = 1f;
        private float viewModelSightHeight = 0.12f;
        private float viewModelAdsDistance = 0.2f;
        private float viewModelAdsFov = 60f;
        private float viewModelAdsSensitivity = 0.75f;
        private bool viewModelScoped; // сильная оптика: в ADS модель приспускается, сетку рисует HUD

        /// <summary>Оружие, которым последний раз был ранен/убит зомби (для дропа патронов под него).</summary>
        public static WeaponDef LastDamageWeapon { get; private set; }
        public static float LastDamageTime { get; private set; } = -999f;

        /// <summary>Урон не от оружия игрока (наезд RV, шипы, кислота) — дроп патронов будет случайным.</summary>
        public static void MarkNonWeaponDamage()
        {
            LastDamageWeapon = null;
            LastDamageTime = Time.time;
        }

        private static void RememberKillingWeapon(WeaponDef def)
        {
            LastDamageWeapon = def;
            LastDamageTime = Time.time;
        }

        private float aimBlend;
        private float aimTarget;
        private float kick;
        private float reloadBlend;
        private float crossKick;

        private bool meleeSwinging;
        private float meleeStart;
        private bool meleeHitDone;
        private const float MeleeDuration = 0.5f;
        private const float MeleeImpactTime = 0.24f;
        private const float BaseFov = 75f;

        public WeaponDef CurrentDef => slots[active]?.def;
        public Slot Current => slots[active];
        public Slot ActiveSlot => slots[active];
        public bool IsAiming => aimBlend > 0.5f;

        public static int UpgradeCost(int level)
        {
            return 25 + level * 25;
        }

        private void Start()
        {
            Game.Weapons = this;

            slots[0] = new Slot(WeaponDatabase.ById("machete"), 0, 0, "standard");
            slots[1] = new Slot(WeaponDatabase.ById("pistol"), 12, 36, "standard");
            slots[2] = null;
            active = 1;

            viewModelRoot = new GameObject("ViewModel").transform;
            viewModelRoot.SetParent(cameraTransform, false);
            BuildViewModel();
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            var mouse = Mouse.current;

            bool seated = RvController.PlayerSeated;
            bool hideViewModel = seated || (player != null && player.CinematicActive);
            if (viewModelRoot != null && viewModelRoot.gameObject.activeSelf == hideViewModel)
                viewModelRoot.gameObject.SetActive(!hideViewModel);

            UpdateAimTarget(mouse);
            AnimateViewModel(Time.deltaTime);
            UpdateMeleeSwing();

            if (keyboard == null || mouse == null || cameraTransform == null) return;
            if (WorkbenchUI.IsOpen || RouletteUI.IsOpen || RvUpgradeUI.IsOpen || ClothingUI.IsOpen || WeaponModShopUI.IsOpen || seated) return;
            if (Cursor.lockState != CursorLockMode.Locked) return;
            if (player != null && player.health != null && player.health.IsDead) return;

            if (keyboard.digit1Key.wasPressedThisFrame) Select(0);
            if (keyboard.digit2Key.wasPressedThisFrame) Select(1);
            if (keyboard.digit3Key.wasPressedThisFrame) Select(2);

            if (keyboard.qKey.wasPressedThisFrame) DropCurrent();

            float scroll = mouse.scroll.ReadValue().y;
            if (Mathf.Abs(scroll) > 0.1f) Cycle(scroll > 0f ? 1 : -1);

            if (keyboard.rKey.wasPressedThisFrame) StartReload();

            if (reloading)
            {
                if (Time.time >= reloadEnd) FinishReload();
                return;
            }

            WeaponDef def = CurrentDef;
            if (def == null) return;

            bool wantFire = def.automatic ? mouse.leftButton.isPressed : mouse.leftButton.wasPressedThisFrame;
            if (wantFire && Time.time >= nextFire) Fire(def);

            crossKick = Mathf.Lerp(crossKick, 0f, Time.deltaTime * 8f);
            Game.Hud?.SetCrosshairKick(crossKick);
        }

        private void UpdateAimTarget(Mouse mouse)
        {
            WeaponDef def = CurrentDef;
            bool allowed = mouse != null && def != null && WeaponModelFactory.CanAim(def) && !reloading &&
                           !meleeSwinging && !WorkbenchUI.IsOpen && !RouletteUI.IsOpen &&
                           !RvUpgradeUI.IsOpen && !ClothingUI.IsOpen && !WeaponModShopUI.IsOpen && !RvController.PlayerSeated &&
                           Cursor.lockState == CursorLockMode.Locked &&
                           (player == null || player.health == null || !player.health.IsDead);
            aimTarget = allowed && mouse.rightButton.isPressed ? 1f : 0f;
        }

        private void AnimateViewModel(float dt)
        {
            if (viewModelRoot == null) return;

            float targetReload = reloading ? 1f : 0f;
            reloadBlend = Mathf.MoveTowards(reloadBlend, targetReload, dt * (reloading ? 7f : 5f));
            kick = Mathf.Lerp(kick, 0f, 1f - Mathf.Exp(-13f * dt));
            aimBlend = Mathf.MoveTowards(aimBlend, aimTarget, dt * 6.5f);

            WeaponDef def = CurrentDef;
            Slot curSlot = Current;
            bool canAim = WeaponModelFactory.CanAim(def);
            float ads = canAim ? Mathf.SmoothStep(0f, 1f, aimBlend) : 0f;

            // Оптика из ларька модификаций усиливает приближение и точность сетки.
            float adsFov = viewModelAdsFov;
            float adsSensitivity = viewModelAdsSensitivity;
            if (def != null && curSlot != null)
            {
                adsFov = curSlot.EffectiveAdsFov(WeaponModelFactory.AdsFov(def.id));
                adsSensitivity = curSlot.EffectiveAdsSensitivity(WeaponModelFactory.AdsSensitivity(def.id));
            }
            bool scopedNow = canAim && (WeaponModelFactory.IsScoped(def.id) || adsFov <= 42f);
            viewModelScoped = scopedNow;

            float swayScale = 1f - ads * 0.86f;
            float swayY = Mathf.Sin(Time.time * 1.7f) * 0.004f * swayScale;
            float swayX = Mathf.Cos(Time.time * 1.3f) * 0.003f * swayScale;
            float breathY = Mathf.Sin(Time.time * 1.25f) * 0.0018f * ads;

            // Прицеливание: прицельная линия оружия (x = 0) выводится точно в центр камеры.
            // Модель всегда остаётся видимой: у оптики приспускаем её чуть ниже центра,
            // чтобы труба прицела была видна, но не загораживала точку попадания и обзор.
            float adsY = -viewModelSightHeight * viewModelScale;
            float adsZ = viewModelAdsDistance;
            if (scopedNow)
            {
                adsY -= 0.085f;
                adsZ += 0.045f;
            }
            Vector3 adsPosition = new Vector3(0f, adsY, adsZ);
            Vector3 position = Vector3.Lerp(viewModelBasePosition, adsPosition, ads);
            Quaternion rotation = Quaternion.Slerp(viewModelBaseRotation, Quaternion.identity, ads);

            float bobFactor = 1f - ads * 0.4f;
            position += new Vector3(swayX, swayY + breathY - reloadBlend * 0.17f * bobFactor,
                -kick * Mathf.Lerp(0.085f, 0.045f, ads) - reloadBlend * 0.03f * bobFactor);
            rotation *= Quaternion.Euler(
                -kick * Mathf.Lerp(4.5f, 2.4f, ads) - reloadBlend * 26f * bobFactor,
                reloadBlend * 9f * (1f - ads * 0.5f),
                reloadBlend * 15f * (1f - ads * 0.5f));

            // Замах холодным оружием: замах справа-сверху → рубящий удар влево-вниз → возврат.
            if (def != null && def.kind == WeaponKind.Melee && meleeSwinging)
            {
                float t = Mathf.Clamp01((Time.time - meleeStart) / MeleeDuration);
                Vector3 windupPos = new Vector3(0.17f, 0.13f, -0.09f);
                Vector3 slashPos = new Vector3(-0.34f, -0.2f, 0.14f);
                Vector3 windupEuler = new Vector3(-34f, 28f, -52f);
                Vector3 slashEuler = new Vector3(32f, -62f, 74f);

                Vector3 offset;
                Vector3 euler;
                if (t < 0.28f)
                {
                    float k = Mathf.SmoothStep(0f, 1f, t / 0.28f);
                    offset = Vector3.Lerp(Vector3.zero, windupPos, k);
                    euler = Vector3.Lerp(Vector3.zero, windupEuler, k);
                }
                else if (t < 0.58f)
                {
                    float k = Mathf.SmoothStep(0f, 1f, (t - 0.28f) / 0.3f);
                    offset = Vector3.Lerp(windupPos, slashPos, k);
                    euler = Vector3.Lerp(windupEuler, slashEuler, k);
                }
                else
                {
                    float k = Mathf.SmoothStep(0f, 1f, (t - 0.58f) / 0.42f);
                    offset = Vector3.Lerp(slashPos, Vector3.zero, k);
                    euler = Vector3.Lerp(slashEuler, Vector3.zero, k);
                }

                position += offset;
                rotation *= Quaternion.Euler(euler);
            }

            viewModelRoot.localPosition = position;
            viewModelRoot.localRotation = rotation;
            viewModelRoot.localScale = Vector3.one;

            if (player != null)
            {
                player.aimSensitivity = Mathf.Lerp(1f, adsSensitivity, ads);
                if (player.viewCamera != null && !player.CinematicActive)
                {
                    float targetFov = Mathf.Lerp(BaseFov, adsFov, ads);
                    player.viewCamera.fieldOfView = Mathf.Lerp(player.viewCamera.fieldOfView, targetFov, 1f - Mathf.Exp(-14f * dt));
                }
            }
            int opticLevel = curSlot != null ? curSlot.ModLevel(ModCategory.Optic) : 0;
            Game.Hud?.SetAiming(ads, def != null ? def.id : null, opticLevel, adsFov);
        }

        private void UpdateMeleeSwing()
        {
            if (!meleeSwinging) return;

            if (!meleeHitDone && Time.time >= meleeStart + MeleeImpactTime)
            {
                meleeHitDone = true;
                ResolveMeleeHit(CurrentDef);
            }

            if (Time.time >= meleeStart + MeleeDuration)
                meleeSwinging = false;
        }

        private void ResolveMeleeHit(WeaponDef def)
        {
            Slot slot = Current;
            if (slot == null || def == null || cameraTransform == null) return;

            Vector3 origin = cameraTransform.position;
            Vector3 forward = cameraTransform.forward;
            bool hitZombie = false;

            if (Physics.Raycast(origin, forward, out RaycastHit hit, def.range))
                hitZombie = ApplyDamage(hit, def, slot);

            if (!hitZombie)
            {
                RaycastHit[] hits = Physics.SphereCastAll(origin, 0.22f, forward, def.range);
                System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
                foreach (var candidate in hits)
                {
                    if (candidate.collider == null || candidate.collider.transform.IsChildOf(transform)) continue;
                    if (ApplyDamage(candidate, def, slot))
                    {
                        hitZombie = true;
                        break;
                    }
                }
            }

            if (hitZombie) player?.AddRecoil(0.55f);
            kick = Mathf.Min(1.5f, kick + 0.75f);
            crossKick = Mathf.Min(10f, crossKick + 6f);
            Game.Hud?.SetCrosshairKick(crossKick);
        }

        /// <summary>Выбросить оружие из рук (Q), сохранив магазин, запас, уровень и скин.</summary>
        private void DropCurrent()
        {
            Slot slot = slots[active];
            if (slot == null || slot.def == null) return;

            int owned = 0;
            for (int i = 0; i < slots.Length; i++)
                if (slots[i] != null) owned++;
            if (owned <= 1)
            {
                Game.Message("Нельзя выбросить последнее оружие.");
                return;
            }

            Vector3 dropPos = transform.position + transform.forward * 1.3f;
            WeaponPickup.Drop(dropPos, slot.def, slot.skinId, slot.mag, slot.reserve, slot.level, slot.ModsSnapshot());

            slots[active] = null;
            reloading = false;
            meleeSwinging = false;
            meleeHitDone = true;
            kick = 0f;
            crossKick = 0f;
            aimBlend = 0f;
            aimTarget = 0f;
            Game.Hud?.SetCrosshairKick(0f);

            int next = -1;
            for (int i = 1; i <= slots.Length; i++)
            {
                int index = (active + i) % slots.Length;
                if (slots[index] != null) { next = index; break; }
            }

            if (next >= 0)
            {
                Select(next);
                Game.Message("Выброшено: " + slot.def.displayName);
            }
            else
            {
                active = -1;
                if (viewModelRoot != null)
                {
                    for (int i = viewModelRoot.childCount - 1; i >= 0; i--)
                        Destroy(viewModelRoot.GetChild(i).gameObject);
                }
                weaponModelRoot = null;
                muzzlePoint = null;
            }
        }

        private void Cycle(int direction)
        {
            int index = active;
            for (int i = 0; i < slots.Length; i++)
            {
                index = (index + direction + slots.Length) % slots.Length;
                if (slots[index] != null)
                {
                    Select(index);
                    return;
                }
            }
        }

        private void Select(int index)
        {
            if (index < 0 || index >= slots.Length) return;
            if (slots[index] == null)
            {
                Game.Message("Слот " + (index + 1) + " пуст");
                return;
            }

            active = index;
            reloading = false;
            meleeSwinging = false;
            meleeHitDone = true;
            kick = 0f;
            aimBlend = 0f;
            aimTarget = 0f;
            BuildViewModel();
            Game.Message(slots[index].def.displayName);
        }

        public void CycleWorkbench()
        {
            Cycle(1);
        }

        /// <summary>Сменить скин текущего оружия на следующий из купленных (клавиша R у торговца).</summary>
        public string CycleCurrentSkin()
        {
            Slot slot = Current;
            if (slot == null) return "—";
            slot.skinId = WeaponSkins.NextOwnedId(slot.skinId);
            aimBlend = 0f;
            BuildViewModel();
            return WeaponSkins.Get(slot.skinId).displayName;
        }

        /// <summary>Надеть купленный скин на оружие в руках.</summary>
        public bool SetCurrentSkin(string id, out string message)
        {
            Slot slot = Current;
            if (slot == null)
            {
                message = "В руках нет оружия.";
                return false;
            }

            WeaponSkin skin = WeaponSkins.Get(id);
            if (!WeaponSkins.Owns(skin.id))
            {
                message = "Скин «" + skin.displayName + "» ещё не куплен.";
                return false;
            }

            if (slot.skinId == skin.id)
            {
                message = "Скин «" + skin.displayName + "» уже надет.";
                return true;
            }

            slot.skinId = skin.id;
            aimBlend = 0f;
            BuildViewModel();
            message = "Надет скин: " + skin.displayName + " · " + slot.def.displayName;
            return true;
        }

        private Vector3 MuzzlePosition()
        {
            if (muzzlePoint != null) return muzzlePoint.position;
            return cameraTransform.TransformPoint(new Vector3(0.26f, -0.22f, 0.62f));
        }

        private void Fire(WeaponDef def)
        {
            Slot slot = Current;
            if (slot == null) return;
            nextFire = Time.time + slot.FireInterval(def);

            Vector3 origin = cameraTransform.position;
            Vector3 forward = cameraTransform.forward;
            Vector3 muzzle = MuzzlePosition();

            if (def.kind == WeaponKind.Melee)
            {
                if (meleeSwinging) return;
                meleeSwinging = true;
                meleeStart = Time.time;
                meleeHitDone = false;
                return;
            }

            if (slot.mag <= 0)
            {
                StartReload();
                return;
            }

            slot.mag--;

            // Дальность, разброс и отдача зависят от установленных модификаций.
            float effectiveRange = def.range * slot.RangeMultiplier;
            float aimSpread = Mathf.Lerp(1f, 0.42f, aimBlend);
            float spread = Mathf.Max(0f, def.spread * slot.SpreadMultiplier * aimSpread);
            bool plasma = def.id == "plasma";
            bool railgun = def.id == "railgun";
            bool explosive = def.kind == WeaponKind.Explosive;
            float tracerWidth = def.pellets > 1 ? 0.018f : (def.id == "crossbow" ? 0.045f : (def.piercing ? 0.06f : 0.03f));
            float tracerSpeed = def.id == "crossbow" ? 150f : (explosive ? 170f : (railgun || plasma ? 420f : 330f));
            Color tracerColor = def.id == "crossbow"
                ? new Color(0.75f, 0.95f, 0.55f)
                : (plasma || railgun ? new Color(0.4f, 0.9f, 1f) : (explosive ? new Color(1f, 0.58f, 0.22f) : new Color(1f, 0.86f, 0.5f)));

            for (int pellet = 0; pellet < def.pellets; pellet++)
            {
                Vector2 rnd = Random.insideUnitCircle * spread;
                Vector3 dir = (forward + cameraTransform.right * rnd.x + cameraTransform.up * rnd.y).normalized;

                if (explosive)
                {
                    Vector3 point = origin + dir * effectiveRange;
                    if (Physics.Raycast(origin, dir, out RaycastHit grenadeHit, effectiveRange))
                    {
                        point = grenadeHit.point;
                        ApplyDamage(grenadeHit, def, slot, grenadeHit.distance, effectiveRange);
                    }

                    // Прямое попадание ракеты/гранаты взрывает цель с полным уроном, затем — осколки по радиусу.
                    Detonate(point, def, slot, def.explosionRadius);
                    Effects.Tracer(muzzle, point, tracerColor, tracerSpeed, 0.07f);
                    Effects.Explosion(point);
                }
                else if (def.piercing)
                {
                    // Рельсотрон и плазменная винтовка пробивают всех врагов на линии огня.
                    RaycastHit[] hits = Physics.RaycastAll(origin, dir, effectiveRange);
                    System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

                    Vector3 end = origin + dir * effectiveRange;
                    Vector3 impactPoint = end;
                    Vector3 impactNormal = -dir;
                    bool wallImpact = false;
                    var alreadyHit = new HashSet<Zombie>();

                    foreach (var hit in hits)
                    {
                        if (hit.collider == null || hit.collider.transform.IsChildOf(transform)) continue;
                        Zombie zombie = hit.collider.GetComponentInParent<Zombie>();
                        if (zombie != null)
                        {
                            if (alreadyHit.Add(zombie))
                                ApplyDamage(hit, def, slot, hit.distance, effectiveRange);
                        }
                        else
                        {
                            wallImpact = true;
                            impactNormal = hit.normal;
                        }

                        end = hit.point;
                        impactPoint = hit.point;
                        if (wallImpact) break;
                    }

                    Color beamColor = plasma ? new Color(0.35f, 0.82f, 1f) : new Color(0.3f, 0.85f, 1f);
                    Effects.Beam(muzzle, end, plasma ? new Color(0.55f, 0.95f, 1f) : beamColor,
                        plasma ? 0.055f : 0.085f, 0.4f);
                    if (wallImpact) Effects.Impact(impactPoint, impactNormal, beamColor);
                    if (plasma) Effects.Explosion(impactPoint + impactNormal * 0.05f, true);
                }
                else
                {
                    Vector3 end = origin + dir * effectiveRange;
                    if (Physics.Raycast(origin, dir, out RaycastHit hit, effectiveRange))
                    {
                        end = hit.point;
                        ApplyDamage(hit, def, slot, hit.distance, effectiveRange);
                    }

                    Effects.Tracer(muzzle, end, tracerColor, tracerSpeed, tracerWidth);
                }
            }

            // Гильзы вылетают из окна выбрасывателя только у подходящего огнестрела.
            if (EjectsCasings(def.id)) EjectCasing(def, slot);

            Color flashColor = plasma || railgun
                ? new Color(0.35f, 0.85f, 1f)
                : (explosive ? new Color(1f, 0.55f, 0.2f) : new Color(1f, 0.8f, 0.42f));
            float flashSize = FlashSize(def.id) * slot.FlashMultiplier;
            if (flashSize > 0.04f)
                Effects.Muzzle(muzzle, cameraTransform.rotation, flashColor, flashSize);

            float recoil = def.automatic ? 0.42f + def.damage * 0.01f : 0.85f + def.damage * 0.009f;
            if (def.pellets > 1) recoil *= 1.5f;
            recoil *= slot.RecoilMultiplier;
            recoil *= Mathf.Lerp(1f, 0.65f, aimBlend);
            player?.AddRecoil(recoil);
            float kickAdd = (def.damage > 60 ? 1.1f : def.automatic ? 0.42f : 0.75f) * Mathf.Lerp(1f, slot.RecoilMultiplier, 0.75f);
            kick = Mathf.Min(1.7f, kick + kickAdd);
            crossKick = Mathf.Min(14f, (7f + def.spread * 90f) * Mathf.Lerp(1f, slot.RecoilMultiplier, 0.6f));

            if (slot.mag <= 0) StartReload();
        }

        /// <summary>У каких стволов есть настоящие гильзы (дробовые/пистолетные/винтовочные), а не болты/снаряды/энергия.</summary>
        private static bool EjectsCasings(string id)
        {
            switch (id)
            {
                case "pistol":
                case "m1911":
                case "revolver":
                case "glock18":
                case "deagle":
                case "sawedoff":
                case "mac10":
                case "smg":
                case "mp5":
                case "uzi":
                case "ump45":
                case "p90":
                case "shotgun":
                case "benelli":
                case "spas":
                case "aa12":
                case "ak":
                case "m4":
                case "scar":
                case "asval":
                case "m1carbine":
                case "sks":
                case "winchester":
                case "sniper":
                case "barrett":
                case "lmg":
                case "minigun":
                    return true;
                default:
                    return false;
            }
        }

        private void EjectCasing(WeaponDef def, Slot slot)
        {
            Transform eject = weaponModelRoot != null ? weaponModelRoot.Find("Eject") : null;
            Vector3 pos = eject != null
                ? eject.position
                : cameraTransform.TransformPoint(new Vector3(0.2f, -0.12f, 0.36f));

            bool shell = def.category == "shotgun" || def.id == "sawedoff";
            bool bigRifle = def.category == "sniper" || def.category == "lmg" || def.id == "barrett" || def.id == "minigun";
            float length = shell ? 0.055f : (bigRifle ? 0.046f : 0.03f);
            float radius = shell ? 0.017f : (bigRifle ? 0.014f : 0.011f);
            Color color = shell ? new Color(0.66f, 0.13f, 0.09f) : new Color(0.86f, 0.66f, 0.25f);

            Vector3 vel = cameraTransform.right * Random.Range(1.5f, 2.6f)
                        + cameraTransform.up * Random.Range(0.9f, 1.8f)
                        - cameraTransform.forward * Random.Range(0.1f, 0.65f);
            if (def.id == "revolver" || def.id == "sawedoff") vel *= 0.85f;
            Effects.Casing(pos, vel, radius, length, color, 3.8f);
        }

        private static float FlashSize(string id)
        {
            switch (id)
            {
                case "pistol": return 0.85f;
                case "m1911": return 0.9f;
                case "glock18": return 0.85f;
                case "revolver": return 1.05f;
                case "deagle": return 1.1f;
                case "mac10": return 0.85f;
                case "sawedoff": return 1.25f;
                case "smg": return 0.8f;
                case "mp5": return 0.8f;
                case "uzi": return 0.75f;
                case "ump45": return 0.9f;
                case "p90": return 0.85f;
                case "shotgun": return 1.35f;
                case "benelli": return 1.35f;
                case "spas": return 1.4f;
                case "aa12": return 1.35f;
                case "ak": return 1.1f;
                case "m4": return 1.0f;
                case "scar": return 1.15f;
                case "asval": return 0.65f;
                case "m1carbine": return 0.95f;
                case "sks": return 1.05f;
                case "winchester": return 1.15f;
                case "sniper": return 1.3f;
                case "barrett": return 1.6f;
                case "lmg": return 1.25f;
                case "minigun": return 1.3f;
                case "crossbow": return 0.35f;
                case "gl": return 1.45f;
                case "rpg": return 1.7f;
                case "railgun": return 1.55f;
                case "plasma": return 1.25f;
                case "chainsaw": return 0.5f;
                default: return 0.9f;
            }
        }

        private static bool ApplyDamage(RaycastHit hit, WeaponDef def, Slot slot, float distance = 0f, float effectiveRange = 0f)
        {
            Zombie zombie = hit.collider.GetComponentInParent<Zombie>();
            bool headshot = hit.collider.name == "Head";
            float mult = slot != null ? slot.DamageMultiplier : 1f;
            float range = effectiveRange > 0.01f ? effectiveRange : def.range * (slot != null ? slot.RangeMultiplier : 1f);
            float t = range > 0.01f ? Mathf.Clamp01(distance / range) : 0f;
            // Реалистичное падение урона к концу дистанции: дробь теряет энергию быстрее пули.
            float falloff = def.kind == WeaponKind.Melee ? 1f : Mathf.Lerp(1f, def.pellets > 1 ? 0.55f : 0.82f, t * t);
            int damage = Mathf.Max(1, Mathf.RoundToInt(def.damage * mult * falloff * (headshot ? 2f : 1f)));

            if (zombie != null && zombie.health != null && !zombie.health.IsDead)
            {
                float armor = zombie.ArmorFactor(headshot);
                if (armor < 0.999f)
                {
                    damage = Mathf.Max(1, Mathf.RoundToInt(damage * armor));
                    Effects.Impact(hit.point, hit.normal, new Color(0.78f, 0.84f, 0.9f));
                }
                else
                {
                    Effects.Impact(hit.point, hit.normal, new Color(0.75f, 0.12f, 0.1f));
                }
                zombie.RegisterHit(hit.point, -hit.normal, def.kind == WeaponKind.Melee ? 1.25f : Mathf.Clamp(def.damage / 28f, 0.6f, 2.2f), damage, headshot);
                Game.AddCoins(10); // монеты за каждое попадание по зомби
                RememberKillingWeapon(def); // зомби умрёт внутри Damage и запомнит, из чего его убили
                zombie.health.Damage(damage);
                Effects.DamageNumber(hit.point, damage, headshot);
                Game.Hud?.HitMarker(headshot);
                return true;
            }

            Effects.Impact(hit.point, hit.normal);
            return false;
        }

        private static void Detonate(Vector3 point, WeaponDef def, Slot slot, float radius)
        {
            float mult = slot != null ? slot.DamageMultiplier : 1f;
            float r = Mathf.Max(0.5f, radius);
            var affected = new HashSet<Zombie>();
            Collider[] hits = Physics.OverlapSphere(point, r);
            foreach (var hit in hits)
            {
                Zombie zombie = hit.GetComponentInParent<Zombie>();
                if (zombie == null || zombie.health == null || zombie.health.IsDead || !affected.Add(zombie)) continue;

                float distance = Vector3.Distance(zombie.transform.position + Vector3.up, point);
                float falloff = 1f - Mathf.Clamp01(distance / r);
                int dealt = Mathf.RoundToInt(def.damage * mult * Mathf.Lerp(0.3f, 1f, falloff));
                dealt = Mathf.Max(1, Mathf.RoundToInt(dealt * zombie.ArmorFactor(false)));
                zombie.RegisterHit(zombie.transform.position + Vector3.up * 1.1f,
                    (zombie.transform.position + Vector3.up * 0.9f - point).normalized, 2.2f, dealt, false);
                Game.AddCoins(10); // монеты за попадание взрывом
                RememberKillingWeapon(def);
                zombie.health.Damage(dealt);
                Effects.DamageNumber(zombie.transform.position + Vector3.up * 1.6f, dealt, false);
                Game.Hud?.HitMarker(false);
            }
        }

        private void StartReload()
        {
            Slot slot = Current;
            if (slot == null || slot.def.kind == WeaponKind.Melee || reloading) return;
            int capacity = slot.EffectiveMagazine(slot.def);
            if (slot.mag >= capacity || slot.reserve <= 0) return;

            reloading = true;
            reloadEnd = Time.time + slot.def.reloadTime * slot.ReloadMultiplier;
            Game.Message("Перезарядка...");
        }

        private void FinishReload()
        {
            Slot slot = Current;
            reloading = false;
            if (slot == null) return;

            int capacity = slot.EffectiveMagazine(slot.def);
            int need = capacity - slot.mag;
            int take = Mathf.Min(need, slot.reserve);
            slot.mag += take;
            slot.reserve -= take;
        }

        public void Equip(WeaponDef def)
        {
            Equip(def, null);
        }

        public void Equip(WeaponDef def, string skinId)
        {
            if (def == null) return;
            Equip(def, skinId, def.magazine, def.startReserve, 0);
        }

        /// <summary>
        /// Взять оружие с конкретным состоянием (магазин, запас, уровень). Если такое оружие уже есть,
        /// боезапас суммируется без генерации новых патронов; при замене слота старый ствол
        /// выбрасывается с реальными mag/reserve/level.
        /// </summary>
        public void Equip(WeaponDef def, string skinId, int mag, int reserve, int level)
        {
            Equip(def, skinId, mag, reserve, level, null);
        }

        public void Equip(WeaponDef def, string skinId, int mag, int reserve, int level, int[] installedMods)
        {
            if (def == null) return;
            if (string.IsNullOrEmpty(skinId)) skinId = "standard";
            reserve = Mathf.Max(0, reserve);
            level = Mathf.Clamp(level, 0, 3);

            int[] mods = installedMods != null ? installedMods : new int[WeaponMods.Count];
            Slot probe = new Slot(def, 0, 0, skinId, mods);
            int capacity = def.kind == WeaponKind.Melee ? 0 : probe.EffectiveMagazine(def);
            mag = capacity > 0 ? Mathf.Clamp(mag, 0, capacity) : 0;

            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] != null && slots[i].def.id == def.id)
                {
                    Slot same = slots[i];
                    if (def.kind != WeaponKind.Melee)
                    {
                        // Только перекладываем имеющиеся патроны: общий пул = было + подобрано.
                        int pool = same.mag + same.reserve + mag + reserve;
                        int sameCapacity = same.EffectiveMagazine(def);
                        same.mag = Mathf.Min(sameCapacity, same.mag + mag);
                        same.reserve = Mathf.Max(0, pool - same.mag);
                    }
                    same.level = Mathf.Max(same.level, level);
                    for (int m = 0; m < same.mods.Length && m < mods.Length; m++)
                        same.mods[m] = Mathf.Max(same.mods[m], Mathf.Clamp(mods[m], 0, WeaponMods.MaxTierFor(def, (ModCategory)m)));
                    Select(i);
                    return;
                }
            }

            int empty = -1;
            for (int i = 0; i < slots.Length; i++)
                if (slots[i] == null) { empty = i; break; }

            if (empty >= 0)
            {
                Slot fresh = new Slot(def, mag, reserve, skinId, mods) { level = level };
                slots[empty] = fresh;
                Select(empty);
            }
            else
            {
                Slot old = slots[active];
                if (old != null && old.def.id != "machete")
                    WeaponPickup.Drop(transform.position + transform.forward * 1.5f, old.def, old.skinId,
                        old.mag, old.reserve, old.level, old.ModsSnapshot());

                Slot fresh = new Slot(def, mag, reserve, skinId, mods) { level = level };
                slots[active] = fresh;
                Select(active);
            }

            Game.Message("Найдено: [" + WeaponDatabase.RarityName(def.rarity) + "] " + def.displayName);
        }

        /// <summary>
        /// Установить/улучшить модификацию на текущем оружии в ларьке модификаций.
        /// Стоимость берётся из каталога WeaponMods, уровень волны ограничивает редкость.
        /// </summary>
        public bool TryInstallMod(ModCategory category, out string message)
        {
            Slot slot = Current;
            if (slot == null)
            {
                message = "В руках нет оружия — возьмите ствол, который хотите улучшить.";
                return false;
            }
            if (slot.def.kind == WeaponKind.Melee)
            {
                message = "Холодному оружию («" + slot.def.displayName + "») модификации не нужны.";
                return false;
            }

            int cap = WeaponMods.MaxTierFor(slot.def, category);
            if (cap <= 0)
            {
                message = WeaponMods.Get(category).title + " не подходит для «" + slot.def.displayName + "» — выбери другой тип модификации.";
                return false;
            }

            int current = slot.ModLevel(category);
            if (current >= cap)
            {
                message = WeaponMods.Get(category).title + " для «" + slot.def.displayName + "»: достигнут максимум " + cap + " ур.";
                return false;
            }

            WeaponModTier next = WeaponMods.GetTier(slot.def, category, current + 1);
            if (next == null)
            {
                message = "Модификация недоступна.";
                return false;
            }

            WeaponMods.PriceFor(slot.def, next, out int priceCoins, out int priceScrap);

            int wave = Game.Waves != null ? Game.Waves.roundNumber : 1;
            if (wave < next.minWave)
            {
                message = next.name + " появится с " + next.minWave + "-й волны (сейчас " + wave + "-я).";
                return false;
            }
            if (Game.Coins < priceCoins)
            {
                message = "Не хватает монет: нужно " + priceCoins + ", есть " + Game.Coins +
                          (slot.def.rarity == Rarity.Legendary ? " (легендарное оружие дороже в модернизации)" : "");
                return false;
            }
            if (Game.Scrap < priceScrap)
            {
                message = "Не хватает металлолома: нужно " + priceScrap + ", есть " + Game.Scrap + ".";
                return false;
            }

            Game.Coins -= priceCoins;
            Game.Scrap -= priceScrap;
            int oldCapacity = slot.EffectiveMagazine(slot.def);
            slot.mods[(int)category] = current + 1;
            int newCapacity = slot.EffectiveMagazine(slot.def);
            // Увеличенный магазин сразу докидывает разницу в патронах, если они есть в запасе.
            if (newCapacity > oldCapacity && slot.reserve > 0)
            {
                int bonus = Mathf.Min(newCapacity - oldCapacity, slot.reserve);
                slot.mag += bonus;
                slot.reserve -= bonus;
            }
            message = "Установлено: " + next.name + " (" + (current + 1) + "/" + cap + ") — " + next.effect.Replace("\n", " · ");
            // Сразу пересобираем модель в руках, чтобы на оружии появилась купленная деталь.
            BuildViewModel();
            return true;
        }

        public void AddAmmo(WeaponDef def, int amount)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] != null && slots[i].def.id == def.id)
                {
                    slots[i].reserve += amount;
                    Game.Message("+" + amount + " патронов · " + def.displayName);
                    return;
                }
            }

            if (Current != null)
            {
                Current.reserve += amount;
                Game.Message("+" + amount + " патронов");
            }
        }

        /// <summary>Улучшение текущего оружия на верстаке за металлолом.</summary>
        public bool TryUpgradeCurrent(out string message)
        {
            Slot slot = Current;
            if (slot == null)
            {
                message = "В руках нет оружия.";
                return false;
            }

            if (slot.level >= 3)
            {
                message = slot.def.displayName + ": уже максимальный уровень 3/3.";
                return false;
            }

            int cost = UpgradeCost(slot.level);
            if (Game.Scrap < cost)
            {
                message = "Не хватает металлолома: нужно " + cost + ", есть " + Game.Scrap + ".";
                return false;
            }

            Game.Scrap -= cost;
            slot.level++;
            message = slot.def.displayName + " улучшено до уровня " + slot.level + "/3! +25% урона.";
            return true;
        }

        /// <summary>Изготовление патронов для текущего оружия за металлолом.</summary>
        public bool TryCraftAmmo(out string message)
        {
            Slot slot = Current;
            if (slot == null)
            {
                message = "В руках нет оружия.";
                return false;
            }

            if (slot.def.kind == WeaponKind.Melee)
            {
                message = "Холодному оружию («" + slot.def.displayName + "») патроны не нужны.";
                return false;
            }

            const int cost = 15;
            if (Game.Scrap < cost)
            {
                message = "Не хватает металлолома: нужно " + cost + ", есть " + Game.Scrap + ".";
                return false;
            }

            Game.Scrap -= cost;
            int craftAmount = Mathf.Max(1, slot.EffectiveMagazine(slot.def));
            slot.reserve += craftAmount;
            message = "Изготовлено патронов: +" + craftAmount + " · " + slot.def.displayName;
            return true;
        }

        private void BuildViewModel()
        {
            if (viewModelRoot == null || CurrentDef == null) return;

            for (int i = viewModelRoot.childCount - 1; i >= 0; i--)
                Destroy(viewModelRoot.GetChild(i).gameObject);

            WeaponDef def = CurrentDef;
            Slot slot = Current;
            weaponModelRoot = WeaponModelFactory.Build(def, viewModelRoot, Game.Materials, slot != null ? slot.skinId : null,
                slot != null ? slot.mods : null);
            muzzlePoint = weaponModelRoot.Find("Muzzle");

            float scale;
            if (def.id == "chainsaw")
            {
                scale = 0.9f;
                viewModelBasePosition = new Vector3(0.26f, -0.32f, 0.28f);
                viewModelBaseRotation = Quaternion.Euler(-10f, -5f, -4f);
            }
            else if (def.kind == WeaponKind.Melee)
            {
                scale = 1.15f;
                viewModelBasePosition = new Vector3(0.29f, -0.27f, 0.32f);
                viewModelBaseRotation = Quaternion.Euler(-14f, -6f, -6f);
            }
            else if (WeaponModelFactory.IsCompact(def.id))
            {
                scale = 1.1f;
                viewModelBasePosition = new Vector3(0.23f, -0.235f, 0.36f);
                viewModelBaseRotation = Quaternion.identity;
            }
            else if (WeaponModelFactory.IsHuge(def.id))
            {
                scale = 0.84f;
                viewModelBasePosition = new Vector3(0.21f, -0.24f, 0.3f);
                viewModelBaseRotation = Quaternion.identity;
            }
            else
            {
                scale = 0.92f;
                viewModelBasePosition = new Vector3(0.22f, -0.26f, 0.34f);
                viewModelBaseRotation = Quaternion.identity;
            }

            viewModelScale = scale;
            viewModelSightHeight = WeaponModelFactory.EffectiveSightHeight(def.id, slot != null ? slot.mods : null);
            viewModelAdsDistance = WeaponModelFactory.AdsDistance(def.id);
            viewModelAdsFov = WeaponModelFactory.AdsFov(def.id);
            viewModelAdsSensitivity = WeaponModelFactory.AdsSensitivity(def.id);

            weaponModelRoot.localPosition = Vector3.zero;
            weaponModelRoot.localRotation = Quaternion.identity;
            weaponModelRoot.localScale = Vector3.one * scale;
            viewModelRoot.localPosition = viewModelBasePosition;
            viewModelRoot.localRotation = viewModelBaseRotation;
            viewModelRoot.localScale = Vector3.one;
        }
    }
}
