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

            public Slot(WeaponDef definition, int magazine, int ammo, string skin = null)
            {
                def = definition;
                mag = magazine;
                reserve = ammo;
                level = 0;
                // По умолчанию всё оружие использует заводской скин; остальные скины покупаются у торговца.
                skinId = !string.IsNullOrEmpty(skin) ? skin : "standard";
            }

            public float DamageMultiplier => 1f + 0.25f * level;
            public float ReloadMultiplier => 1f - 0.12f * level;
            public float SpreadMultiplier => 1f - 0.1f * level;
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
        private bool viewModelHideInAds; // сильная оптика: в ADS модель убирается, сетку рисует HUD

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
            if (WorkbenchUI.IsOpen || RouletteUI.IsOpen || RvUpgradeUI.IsOpen || ClothingUI.IsOpen || seated) return;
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
                           !RvUpgradeUI.IsOpen && !ClothingUI.IsOpen && !RvController.PlayerSeated &&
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
            bool canAim = WeaponModelFactory.CanAim(def);
            float ads = canAim ? Mathf.SmoothStep(0f, 1f, aimBlend) : 0f;

            float swayScale = 1f - ads * 0.86f;
            float swayY = Mathf.Sin(Time.time * 1.7f) * 0.004f * swayScale;
            float swayX = Mathf.Cos(Time.time * 1.3f) * 0.003f * swayScale;
            float breathY = Mathf.Sin(Time.time * 1.25f) * 0.0018f * ads;

            // Прицеливание: прицельная линия оружия (x = 0) выводится точно в центр камеры.
            // Дистанция подобрана так, чтобы ствол был впереди камеры и не перекрывал обзор;
            // лёгкое опускание корпуса в ADS освобождает нижнюю часть экрана.
            Vector3 adsPosition = new Vector3(0f, -viewModelSightHeight * viewModelScale, viewModelAdsDistance);
            if (viewModelHideInAds)
            {
                // Оптика с сильным приближением (FOV 20–42°): модель перед камерой раздувается
                // и перекрывает центр. В ADS плавно опускаем и уменьшаем её, показывая прицельную сетку HUD.
                adsPosition = new Vector3(0f, -0.34f, 0.34f);
            }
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
            if (viewModelHideInAds)
            {
                float hide = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.3f, 0.85f, aimBlend));
                viewModelRoot.localScale = Vector3.one * Mathf.Lerp(1f, 0.001f, hide);
            }
            else
            {
                viewModelRoot.localScale = Vector3.one;
            }

            if (player != null)
            {
                player.aimSensitivity = Mathf.Lerp(1f, viewModelAdsSensitivity, ads);
                if (player.viewCamera != null && !player.CinematicActive)
                {
                    float targetFov = Mathf.Lerp(BaseFov, viewModelAdsFov, ads);
                    player.viewCamera.fieldOfView = Mathf.Lerp(player.viewCamera.fieldOfView, targetFov, 1f - Mathf.Exp(-14f * dt));
                }
            }
            Game.Hud?.SetAiming(ads, def != null ? def.id : null);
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
                hitZombie = ApplyDamage(hit, def, slot.level);

            if (!hitZombie)
            {
                RaycastHit[] hits = Physics.SphereCastAll(origin, 0.22f, forward, def.range);
                System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
                foreach (var candidate in hits)
                {
                    if (candidate.collider == null || candidate.collider.transform.IsChildOf(transform)) continue;
                    if (ApplyDamage(candidate, def, slot.level))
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
            WeaponPickup.Drop(dropPos, slot.def, slot.skinId, slot.mag, slot.reserve, slot.level);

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
            nextFire = Time.time + def.fireInterval;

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

            // В прицеливании разброс заметно ниже.
            float aimSpread = Mathf.Lerp(1f, 0.55f, aimBlend);
            float spread = Mathf.Max(0f, def.spread * slot.SpreadMultiplier * aimSpread);
            float tracerWidth = def.pellets > 1 ? 0.024f : (def.id == "crossbow" ? 0.045f : (def.piercing ? 0.06f : 0.03f));
            float tracerSpeed = def.id == "crossbow" ? 150f : 320f;

            for (int pellet = 0; pellet < def.pellets; pellet++)
            {
                Vector2 rnd = Random.insideUnitCircle * spread;
                Vector3 dir = (forward + cameraTransform.right * rnd.x + cameraTransform.up * rnd.y).normalized;

                if (def.kind == WeaponKind.Explosive)
                {
                    Vector3 point = origin + dir * def.range;
                    if (Physics.Raycast(origin, dir, out RaycastHit grenadeHit, def.range))
                    {
                        point = grenadeHit.point;
                        ApplyDamage(grenadeHit, def, slot.level);
                    }

                    Detonate(point, def.damage, slot.level, def.explosionRadius);
                    Effects.Tracer(muzzle, point, new Color(1f, 0.55f, 0.2f), 170f, 0.06f);
                    Effects.Explosion(point);
                }
                else if (def.piercing)
                {
                    // Рельсотрон и плазменная винтовка пробивают всех врагов на линии огня.
                    bool plasma = def.id == "plasma";
                    RaycastHit[] hits = Physics.RaycastAll(origin, dir, def.range);
                    System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

                    Vector3 end = origin + dir * def.range;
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
                                ApplyDamage(hit, def, slot.level);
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
                    if (plasma) Effects.Explosion(impactPoint + impactNormal * 0.05f);
                }
                else
                {
                    Vector3 end = origin + dir * def.range;
                    if (Physics.Raycast(origin, dir, out RaycastHit hit, def.range))
                    {
                        end = hit.point;
                        ApplyDamage(hit, def, slot.level);
                    }

                    Color tracerColor = def.id == "crossbow"
                        ? new Color(0.75f, 0.95f, 0.55f)
                        : new Color(1f, 0.86f, 0.5f);
                    Effects.Tracer(muzzle, end, tracerColor, tracerSpeed, tracerWidth);
                }
            }

            Color flashColor = def.id == "railgun" || def.id == "plasma"
                ? new Color(0.35f, 0.85f, 1f)
                : (def.kind == WeaponKind.Explosive ? new Color(1f, 0.55f, 0.2f) : new Color(1f, 0.8f, 0.42f));
            float flashSize = FlashSize(def.id);
            Effects.Muzzle(muzzle, cameraTransform.rotation, flashColor, flashSize);

            float recoil = def.automatic ? 0.42f + def.damage * 0.01f : 0.85f + def.damage * 0.009f;
            if (def.pellets > 1) recoil *= 1.5f;
            recoil *= Mathf.Lerp(1f, 0.72f, aimBlend);
            player?.AddRecoil(recoil);
            kick = Mathf.Min(1.7f, kick + (def.damage > 60 ? 1.1f : def.automatic ? 0.42f : 0.75f));
            crossKick = Mathf.Min(14f, 7f + def.spread * 90f);

            if (slot.mag <= 0) StartReload();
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

        private static bool ApplyDamage(RaycastHit hit, WeaponDef def, int level)
        {
            Zombie zombie = hit.collider.GetComponentInParent<Zombie>();
            bool headshot = hit.collider.name == "Head";
            int damage = Mathf.Max(1, Mathf.RoundToInt(def.damage * (1f + 0.25f * level) * (headshot ? 2f : 1f)));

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
                zombie.health.Damage(damage);
                Effects.DamageNumber(hit.point, damage, headshot);
                Game.Hud?.HitMarker(headshot);
                return true;
            }

            Effects.Impact(hit.point, hit.normal);
            return false;
        }

        private static void Detonate(Vector3 point, int damage, int level, float radius)
        {
            var affected = new HashSet<Zombie>();
            Collider[] hits = Physics.OverlapSphere(point, radius);
            foreach (var hit in hits)
            {
                Zombie zombie = hit.GetComponentInParent<Zombie>();
                if (zombie == null || zombie.health == null || zombie.health.IsDead || !affected.Add(zombie)) continue;

                float distance = Vector3.Distance(zombie.transform.position + Vector3.up, point);
                float falloff = 1f - Mathf.Clamp01(distance / radius);
                int dealt = Mathf.RoundToInt(damage * (1f + 0.25f * level) * Mathf.Lerp(0.35f, 1f, falloff));
                dealt = Mathf.Max(1, Mathf.RoundToInt(dealt * zombie.ArmorFactor(false)));
                zombie.RegisterHit(zombie.transform.position + Vector3.up * 1.1f,
                    (zombie.transform.position + Vector3.up * 0.9f - point).normalized, 2.2f, dealt, false);
                Game.AddCoins(10); // монеты за попадание взрывом
                zombie.health.Damage(dealt);
                Effects.DamageNumber(zombie.transform.position + Vector3.up * 1.6f, dealt, false);
                Game.Hud?.HitMarker(false);
            }
        }

        private void StartReload()
        {
            Slot slot = Current;
            if (slot == null || slot.def.kind == WeaponKind.Melee || reloading) return;
            if (slot.mag >= slot.def.magazine || slot.reserve <= 0) return;

            reloading = true;
            reloadEnd = Time.time + slot.def.reloadTime * slot.ReloadMultiplier;
            Game.Message("Перезарядка...");
        }

        private void FinishReload()
        {
            Slot slot = Current;
            reloading = false;
            if (slot == null) return;

            int need = slot.def.magazine - slot.mag;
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
            if (def == null) return;
            if (string.IsNullOrEmpty(skinId)) skinId = "standard";
            mag = Mathf.Clamp(mag, 0, def.magazine);
            reserve = Mathf.Max(0, reserve);
            level = Mathf.Clamp(level, 0, 3);

            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] != null && slots[i].def.id == def.id)
                {
                    Slot same = slots[i];
                    if (def.kind != WeaponKind.Melee)
                    {
                        // Только перекладываем имеющиеся патроны: общий пул = было + подобрано.
                        int pool = same.mag + same.reserve + mag + reserve;
                        same.mag = Mathf.Min(def.magazine, same.mag + mag);
                        same.reserve = Mathf.Max(0, pool - same.mag);
                    }
                    same.level = Mathf.Max(same.level, level);
                    Select(i);
                    return;
                }
            }

            int empty = -1;
            for (int i = 0; i < slots.Length; i++)
                if (slots[i] == null) { empty = i; break; }

            if (empty >= 0)
            {
                slots[empty] = new Slot(def, mag, reserve, skinId) { level = level };
                Select(empty);
            }
            else
            {
                Slot old = slots[active];
                if (old != null && old.def.id != "machete")
                    WeaponPickup.Drop(transform.position + transform.forward * 1.5f, old.def, old.skinId,
                        old.mag, old.reserve, old.level);

                slots[active] = new Slot(def, mag, reserve, skinId) { level = level };
                Select(active);
            }

            Game.Message("Найдено: [" + WeaponDatabase.RarityName(def.rarity) + "] " + def.displayName);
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
            slot.reserve += slot.def.magazine;
            message = "Изготовлено патронов: +" + slot.def.magazine + " · " + slot.def.displayName;
            return true;
        }

        private void BuildViewModel()
        {
            if (viewModelRoot == null || CurrentDef == null) return;

            for (int i = viewModelRoot.childCount - 1; i >= 0; i--)
                Destroy(viewModelRoot.GetChild(i).gameObject);

            WeaponDef def = CurrentDef;
            Slot slot = Current;
            weaponModelRoot = WeaponModelFactory.Build(def, viewModelRoot, Game.Materials, slot != null ? slot.skinId : null);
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
            viewModelSightHeight = WeaponModelFactory.SightHeight(def.id);
            viewModelAdsDistance = WeaponModelFactory.AdsDistance(def.id);
            viewModelAdsFov = WeaponModelFactory.AdsFov(def.id);
            viewModelAdsSensitivity = WeaponModelFactory.AdsSensitivity(def.id);
            viewModelHideInAds = WeaponModelFactory.IsScoped(def.id) || viewModelAdsFov <= 42f;

            weaponModelRoot.localPosition = Vector3.zero;
            weaponModelRoot.localRotation = Quaternion.identity;
            weaponModelRoot.localScale = Vector3.one * scale;
            viewModelRoot.localPosition = viewModelBasePosition;
            viewModelRoot.localRotation = viewModelBaseRotation;
            viewModelRoot.localScale = Vector3.one;
        }
    }
}
