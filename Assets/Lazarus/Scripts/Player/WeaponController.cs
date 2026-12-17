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

            public Slot(WeaponDef definition, int magazine, int ammo)
            {
                def = definition;
                mag = magazine;
                reserve = ammo;
                level = 0;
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
        private float kick;
        private float reloadBlend;
        private float crossKick;

        public WeaponDef CurrentDef => slots[active]?.def;
        public Slot Current => slots[active];
        public Slot ActiveSlot => slots[active];

        public static int UpgradeCost(int level)
        {
            return 25 + level * 25;
        }

        private void Start()
        {
            Game.Weapons = this;

            slots[0] = new Slot(WeaponDatabase.ById("machete"), 0, 0);
            slots[1] = new Slot(WeaponDatabase.ById("pistol"), 12, 36);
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

            AnimateViewModel(Time.deltaTime);

            if (keyboard == null || mouse == null || cameraTransform == null) return;
            if (WorkbenchUI.IsOpen || Cursor.lockState != CursorLockMode.Locked) return;
            if (player != null && player.health != null && player.health.IsDead) return;

            if (keyboard.digit1Key.wasPressedThisFrame) Select(0);
            if (keyboard.digit2Key.wasPressedThisFrame) Select(1);
            if (keyboard.digit3Key.wasPressedThisFrame) Select(2);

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

        private void AnimateViewModel(float dt)
        {
            if (viewModelRoot == null) return;

            float targetReload = reloading ? 1f : 0f;
            reloadBlend = Mathf.MoveTowards(reloadBlend, targetReload, dt * (reloading ? 7f : 5f));
            kick = Mathf.Lerp(kick, 0f, 1f - Mathf.Exp(-13f * dt));

            float sway = Mathf.Sin(Time.time * 1.7f) * 0.004f;
            viewModelRoot.localPosition = viewModelBasePosition +
                new Vector3(0f, sway - reloadBlend * 0.17f, -kick * 0.085f - reloadBlend * 0.03f);
            viewModelRoot.localRotation = Quaternion.Euler(
                -kick * 4.5f - reloadBlend * 26f,
                reloadBlend * 9f,
                reloadBlend * 15f);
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
            kick = 0f;
            BuildViewModel();
            Game.Message(slots[index].def.displayName);
        }

        public void CycleWorkbench()
        {
            Cycle(1);
        }

        private Vector3 MuzzlePosition()
        {
            if (muzzlePoint != null) return muzzlePoint.position;
            return cameraTransform.TransformPoint(new Vector3(0.26f, -0.22f, 0.62f));
        }

        private void Fire(WeaponDef def)
        {
            Slot slot = Current;
            nextFire = Time.time + def.fireInterval;

            Vector3 origin = cameraTransform.position;
            Vector3 forward = cameraTransform.forward;
            Vector3 muzzle = MuzzlePosition();

            if (def.kind == WeaponKind.Melee)
            {
                if (Physics.Raycast(origin, forward, out RaycastHit meleeHit, def.range))
                {
                    ApplyDamage(meleeHit, def, slot.level);
                    Effects.FlashLine(muzzle, meleeHit.point, new Color(1f, 1f, 1f), 0.022f, 0.09f);
                }
                else
                {
                    Effects.FlashLine(muzzle, origin + forward * def.range, new Color(1f, 1f, 1f), 0.018f, 0.07f);
                }

                player?.AddRecoil(0.55f);
                kick = Mathf.Min(1.6f, kick + 0.5f);
                return;
            }

            if (slot.mag <= 0)
            {
                StartReload();
                return;
            }

            slot.mag--;

            float spread = Mathf.Max(0f, def.spread * slot.SpreadMultiplier);
            float tracerWidth = def.pellets > 1 ? 0.024f : (def.id == "crossbow" ? 0.045f : 0.03f);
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
                else if (def.id == "railgun")
                {
                    RaycastHit[] hits = Physics.RaycastAll(origin, dir, def.range);
                    System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

                    Vector3 end = origin + dir * def.range;
                    Vector3 impactPoint = end;
                    Vector3 impactNormal = -dir;
                    bool wallImpact = false;
                    var alreadyHit = new HashSet<Zombie>();

                    foreach (var hit in hits)
                    {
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
                    }

                    Effects.Beam(muzzle, end, new Color(0.3f, 0.85f, 1f), 0.085f, 0.4f);
                    if (wallImpact) Effects.Impact(impactPoint, impactNormal, new Color(0.4f, 0.85f, 1f));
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

            Color flashColor = def.id == "railgun"
                ? new Color(0.35f, 0.85f, 1f)
                : (def.kind == WeaponKind.Explosive ? new Color(1f, 0.55f, 0.2f) : new Color(1f, 0.8f, 0.42f));
            float flashSize = FlashSize(def.id);
            Effects.Muzzle(muzzle, cameraTransform.rotation, flashColor, flashSize);

            float recoil = def.automatic ? 0.42f + def.damage * 0.01f : 0.85f + def.damage * 0.009f;
            if (def.pellets > 1) recoil *= 1.5f;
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
                case "deagle": return 1.1f;
                case "smg": return 0.8f;
                case "uzi": return 0.75f;
                case "shotgun": return 1.35f;
                case "spas": return 1.4f;
                case "ak": return 1.1f;
                case "m4": return 1.0f;
                case "sniper": return 1.3f;
                case "lmg": return 1.25f;
                case "crossbow": return 0.35f;
                case "gl": return 1.45f;
                case "railgun": return 1.55f;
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
                zombie.RegisterHit(hit.point, -hit.normal, def.kind == WeaponKind.Melee ? 1.25f : Mathf.Clamp(def.damage / 28f, 0.6f, 2.2f));
                zombie.health.Damage(damage);
                Effects.DamageNumber(hit.point, damage, headshot);
                Effects.Impact(hit.point, hit.normal, new Color(0.75f, 0.12f, 0.1f));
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
                zombie.RegisterHit(zombie.transform.position + Vector3.up * 1.1f,
                    (zombie.transform.position + Vector3.up * 0.9f - point).normalized, 2.2f);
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
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] != null && slots[i].def.id == def.id)
                {
                    slots[i].reserve += def.ammoPerPickup;
                    Select(i);
                    return;
                }
            }

            int empty = -1;
            for (int i = 0; i < slots.Length; i++)
                if (slots[i] == null) { empty = i; break; }

            if (empty >= 0)
            {
                slots[empty] = new Slot(def, def.magazine, def.startReserve);
                Select(empty);
            }
            else
            {
                Slot old = slots[active];
                if (old != null && old.def.id != "machete")
                    WeaponPickup.Drop(transform.position + transform.forward * 1.5f, old.def);

                slots[active] = new Slot(def, def.magazine, def.startReserve);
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
                message = "Мачете не требует патронов.";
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
            weaponModelRoot = WeaponModelFactory.Build(def, viewModelRoot, Game.Materials);
            muzzlePoint = weaponModelRoot.Find("Muzzle");

            float scale = 1f;
            if (def.kind == WeaponKind.Melee)
            {
                scale = 1.15f;
                viewModelBasePosition = new Vector3(0.29f, -0.27f, 0.32f);
                weaponModelRoot.localRotation = Quaternion.Euler(-14f, -6f, -6f);
            }
            else if (def.id == "pistol" || def.id == "deagle" || def.id == "uzi")
            {
                scale = 1.1f;
                viewModelBasePosition = new Vector3(0.23f, -0.235f, 0.36f);
            }
            else
            {
                scale = 0.92f;
                viewModelBasePosition = new Vector3(0.22f, -0.26f, 0.34f);
            }

            weaponModelRoot.localPosition = Vector3.zero;
            weaponModelRoot.localScale = Vector3.one * scale;
            viewModelRoot.localPosition = viewModelBasePosition;
            viewModelRoot.localRotation = Quaternion.identity;
        }
    }
}
