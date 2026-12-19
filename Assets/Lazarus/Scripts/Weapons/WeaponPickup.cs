using System.Collections.Generic;
using UnityEngine;

namespace Lazarus
{
    public static class UiFonts
    {
        private static Font cached;

        public static Font Get()
        {
            if (cached != null) return cached;

            try { cached = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch { cached = null; }
            if (cached == null)
            {
                try { cached = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch { cached = null; }
            }
            if (cached == null) cached = Font.CreateDynamicFontFromOSFont("Arial", 18);
            return cached;
        }
    }

    /// <summary>Оружие и патроны лежат в мире — их нельзя купить, только найти.</summary>
    public class WeaponPickup : MonoBehaviour
    {
        private static readonly List<WeaponPickup> All = new List<WeaponPickup>();

        public WeaponDef def;
        public bool isAmmo;
        public int ammoAmount;
        public string skinId;

        /// <summary>Сохранённые магазин, запас и уровень улучшения (выброшенное оружие и витрина кейса).</summary>
        [System.NonSerialized] public bool hasStoredState;
        [System.NonSerialized] public int storedMag;
        [System.NonSerialized] public int storedReserve;
        [System.NonSerialized] public int storedLevel;
        [System.NonSerialized] public int[] storedMods;

        /// <summary>Оружие на витрине кейса: парит без подставки и покачивания, позицией управляет кейс.</summary>
        [System.NonSerialized] public bool showcase;
        [System.NonSerialized] public float showcaseScale = 1f;
        [System.NonSerialized] public System.Action onCollected;

        /// <summary>Момент времени, когда выброшенное оружие исчезает (0 — лежит вечно).</summary>
        [System.NonSerialized] public float despawnAt;
        public const float DropLifetime = 30f;

        private Transform model;
        private Vector3 basePosition;
        private float phase;
        private bool focused;
        private float focusBlend;

        public void SetBasePosition(Vector3 position)
        {
            basePosition = position;
            transform.position = position;
        }

        public void SetFocused(bool value)
        {
            focused = value;
        }

        public static void SetFocus(WeaponPickup target)
        {
            for (int i = 0; i < All.Count; i++)
            {
                if (All[i] != null) All[i].SetFocused(All[i] == target);
            }
        }

        public string PromptText
        {
            get
            {
                if (isAmmo)
                    return "Взять патроны +" + ammoAmount + " (" + (def != null ? def.displayName : "универсальные") + ")";
                if (def == null) return "Взять оружие";
                WeaponSkin skin = WeaponSkins.Get(skinId);
                string suffix = skin != null && skin.id != "standard" ? " · скин «" + skin.displayName + "»" : "";
                return "Взять " + def.displayName + suffix;
            }
        }

        private void OnEnable()
        {
            if (!All.Contains(this)) All.Add(this);
        }

        private void OnDisable()
        {
            All.Remove(this);
            focused = false;
        }

        private void Start()
        {
            if (!showcase) basePosition = transform.position;
            phase = Random.Range(0f, 6f);
        }

        private void Update()
        {
            if (despawnAt > 0f && Time.time >= despawnAt)
            {
                Destroy(gameObject);
                return;
            }

            if (model == null) return;

            model.Rotate(Vector3.up, (showcase ? 46f : 58f) * Time.deltaTime, Space.World);
            if (showcase)
            {
                transform.position = basePosition;
            }
            else
            {
                float y = basePosition.y + Mathf.Sin(Time.time * 2f + phase) * 0.07f;
                transform.position = new Vector3(basePosition.x, y, basePosition.z);
            }

            focusBlend = Mathf.MoveTowards(focusBlend, focused ? 1f : 0f, Time.deltaTime * 6f);
            float scale = (showcase ? showcaseScale : 1f) * Mathf.Lerp(1f, 1.08f, focusBlend);
            model.localScale = Vector3.one * scale;
        }

        public void Collect()
        {
            if (isAmmo)
            {
                if (def != null) Game.Weapons?.AddAmmo(def, ammoAmount);
            }
            else if (def != null)
            {
                // Выброшенное оружие сохраняет реальный боезапас и уровень улучшения:
                // при подборе патроны не восстанавливаются «из воздуха».
                if (hasStoredState) Game.Weapons?.Equip(def, skinId, storedMag, storedReserve, storedLevel, storedMods);
                else Game.Weapons?.Equip(def, skinId);
            }

            Game.Message(isAmmo ? "Патроны подобраны" : "Оружие подобрано: " + (def != null ? def.displayName : "—"));
            System.Action callback = onCollected;
            onCollected = null;
            Destroy(gameObject);
            callback?.Invoke();
        }

        public static WeaponPickup Nearest(Vector3 position, float maxDistance)
        {
            WeaponPickup best = null;
            float bestDist = maxDistance * maxDistance;

            foreach (var pickup in All)
            {
                if (pickup == null || pickup.isAmmo && pickup.def == null) continue;
                float dist = (pickup.transform.position - position).sqrMagnitude;
                if (dist < bestDist) { bestDist = dist; best = pickup; }
            }
            return best;
        }

        public static WeaponPickup Create(Vector3 position, WeaponDef definition, bool ammo = false, int amount = 0,
            string forcedSkin = null, float lifetime = 0f)
        {
            // Найденное оружие всегда в заводском (стандартном) скине, если скин не задан явно.
            // Скины не выпадают случайно — их покупают у торговца в лагере.
            string skin = ammo || definition == null
                ? null
                : (string.IsNullOrEmpty(forcedSkin) ? "standard" : forcedSkin);
            WeaponPickup pickup = CreateInternal(position, definition, ammo, amount, skin);
            if (lifetime > 0f) pickup.despawnAt = Time.time + lifetime;
            return pickup;
        }

        /// <summary>Оружие на витрине кейса: парит над кейсом, пока игрок не заберёт его за 10 секунд.</summary>
        public static WeaponPickup CreateShowcase(Vector3 position, WeaponDef definition, float scaleMultiplier = 1f,
            string forcedSkin = null)
        {
            if (definition == null) return null;
            string skin = string.IsNullOrEmpty(forcedSkin) ? "standard" : forcedSkin;
            WeaponPickup pickup = CreateInternal(position, definition, false, 0, skin, true);
            pickup.showcase = true;
            pickup.showcaseScale = Mathf.Max(0.2f, scaleMultiplier);
            pickup.hasStoredState = true;
            pickup.storedMag = definition.magazine;
            pickup.storedReserve = definition.startReserve;
            pickup.storedLevel = 0;
            pickup.basePosition = position;
            pickup.transform.position = position;
            return pickup;
        }

        public static void Drop(Vector3 position, WeaponDef definition)
        {
            Drop(position, definition, null);
        }

        public static void Drop(Vector3 position, WeaponDef definition, string skinId)
        {
            if (definition == null) return;
            Drop(position, definition, skinId, definition.magazine, definition.startReserve, 0);
        }

        /// <summary>Выбросить оружие с реальным состоянием: магазин, запас, уровень улучшения и модификации.</summary>
        public static WeaponPickup Drop(Vector3 position, WeaponDef definition, string skinId, int mag, int reserve, int level,
            int[] mods = null)
        {
            if (definition == null) return null;
            if (string.IsNullOrEmpty(skinId)) skinId = "standard";
            WeaponPickup pickup = CreateInternal(position, definition, false, 0, skinId);
            pickup.transform.position = new Vector3(position.x, position.y + 0.45f, position.z);
            pickup.hasStoredState = true;
            pickup.storedMag = Mathf.Max(0, mag);
            pickup.storedReserve = Mathf.Max(0, reserve);
            pickup.storedLevel = Mathf.Clamp(level, 0, 3);
            if (mods != null && mods.Length > 0)
            {
                pickup.storedMods = new int[WeaponMods.Count];
                for (int i = 0; i < pickup.storedMods.Length && i < mods.Length; i++)
                    pickup.storedMods[i] = Mathf.Clamp(mods[i], 0, WeaponMods.MaxTier);
            }
            pickup.despawnAt = Time.time + DropLifetime;
            return pickup;
        }

        private static WeaponPickup CreateInternal(Vector3 position, WeaponDef definition, bool ammo, int amount,
            string skinId, bool showcase = false)
        {
            if (!ammo && string.IsNullOrEmpty(skinId)) skinId = "standard";
            var go = new GameObject(ammo ? "Ammo" : "Weapon · " + (definition != null ? definition.displayName : "—"));
            go.transform.position = position + (showcase ? Vector3.zero : Vector3.up * 0.6f);

            var pickup = go.AddComponent<WeaponPickup>();
            pickup.def = definition;
            pickup.isAmmo = ammo;
            pickup.ammoAmount = amount;
            pickup.skinId = skinId;
            pickup.showcase = showcase;
            pickup.BuildVisual(definition);
            return pickup;
        }

        private void BuildVisual(WeaponDef definition)
        {
            Color tint = definition != null
                ? WeaponDatabase.RarityColor(definition.rarity)
                : new Color(1f, 0.8f, 0.3f);

            model = new GameObject("Model").transform;
            model.SetParent(transform, false);

            Material dark = Game.Materials.DarkMetal;
            Material brass = Game.Materials.Brass;

            if (isAmmo)
            {
                Material crate = Game.Materials.SkinMat("ammo_crate", new Color(0.24f, 0.29f, 0.17f), null, 0.35f, 0.3f);
                Material crateDark = Game.Materials.SkinMat("ammo_crate_dark", new Color(0.13f, 0.16f, 0.1f), null, 0.3f, 0.22f);
                Material paper = Game.Materials.SkinMat("ammo_paper", new Color(0.8f, 0.72f, 0.54f), null, 0f, 0.12f);
                Material label = Game.Materials.SkinMat("ammo_label", tint, null, 0.1f, 0.25f);
                Material copper = Game.Materials.SkinMat("ammo_copper", new Color(0.78f, 0.42f, 0.2f), null, 0.8f, 0.55f);

                // Картонная коробка с крышкой, ярлыком и металлическими углами.
                Part(PrimitiveType.Cube, "CrateBody", new Vector3(0f, 0f, 0f), new Vector3(0.48f, 0.22f, 0.34f), Vector3.zero, crate);
                Part(PrimitiveType.Cube, "CrateLid", new Vector3(0f, 0.125f, 0f), new Vector3(0.505f, 0.04f, 0.365f), Vector3.zero, crateDark);
                Part(PrimitiveType.Cube, "CrateLidInset", new Vector3(0f, 0.15f, 0f), new Vector3(0.32f, 0.012f, 0.2f), Vector3.zero, crate);
                Part(PrimitiveType.Cube, "StrapA", new Vector3(-0.155f, 0.01f, 0f), new Vector3(0.032f, 0.245f, 0.355f), Vector3.zero, crateDark);
                Part(PrimitiveType.Cube, "StrapB", new Vector3(0.155f, 0.01f, 0f), new Vector3(0.032f, 0.245f, 0.355f), Vector3.zero, crateDark);

                // Этикетка спереди и сзади.
                Part(PrimitiveType.Cube, "LabelFront", new Vector3(0f, 0.005f, 0.172f), new Vector3(0.26f, 0.105f, 0.008f), Vector3.zero, paper);
                Part(PrimitiveType.Cube, "LabelStripeFront", new Vector3(0f, -0.025f, 0.178f), new Vector3(0.26f, 0.028f, 0.005f), Vector3.zero, label);
                Part(PrimitiveType.Cube, "LabelBack", new Vector3(0f, 0.005f, -0.172f), new Vector3(0.26f, 0.105f, 0.008f), Vector3.zero, paper);
                Part(PrimitiveType.Cube, "LabelStripeBack", new Vector3(0f, -0.025f, -0.178f), new Vector3(0.26f, 0.028f, 0.005f), Vector3.zero, label);

                // Защёлки и ручки.
                Part(PrimitiveType.Cube, "Latch", new Vector3(0f, 0.105f, 0.176f), new Vector3(0.07f, 0.05f, 0.014f), Vector3.zero, dark);
                Part(PrimitiveType.Cube, "LatchBack", new Vector3(0f, 0.105f, -0.176f), new Vector3(0.07f, 0.05f, 0.014f), Vector3.zero, dark);
                Part(PrimitiveType.Cube, "HandleFront", new Vector3(0f, -0.02f, 0.19f), new Vector3(0.14f, 0.022f, 0.03f), Vector3.zero, dark);
                Part(PrimitiveType.Sphere, "CornerA", new Vector3(-0.225f, 0.105f, 0.155f), new Vector3(0.04f, 0.04f, 0.04f), Vector3.zero, dark);
                Part(PrimitiveType.Sphere, "CornerB", new Vector3(0.225f, 0.105f, 0.155f), new Vector3(0.04f, 0.04f, 0.04f), Vector3.zero, dark);
                Part(PrimitiveType.Sphere, "CornerC", new Vector3(-0.225f, 0.105f, -0.155f), new Vector3(0.04f, 0.04f, 0.04f), Vector3.zero, dark);
                Part(PrimitiveType.Sphere, "CornerD", new Vector3(0.225f, 0.105f, -0.155f), new Vector3(0.04f, 0.04f, 0.04f), Vector3.zero, dark);

                // Патроны: ряд вертикальных и один лежащий сверху.
                for (int i = 0; i < 4; i++)
                {
                    float x = -0.085f + i * 0.046f;
                    Part(PrimitiveType.Cylinder, "Round" + i, new Vector3(x, 0.235f, -0.025f),
                        new Vector3(0.03f, 0.07f, 0.03f), Vector3.zero, brass);
                    Part(PrimitiveType.Cube, "RoundRim" + i, new Vector3(x, 0.168f, -0.025f),
                        new Vector3(0.036f, 0.014f, 0.036f), Vector3.zero, dark);
                    Part(PrimitiveType.Sphere, "RoundTip" + i, new Vector3(x, 0.315f, -0.025f),
                        new Vector3(0.028f, 0.045f, 0.028f), Vector3.zero, copper);
                }
                Part(PrimitiveType.Cylinder, "LooseRound", new Vector3(0.045f, 0.175f, 0.125f),
                    new Vector3(0.03f, 0.075f, 0.03f), new Vector3(0f, 0f, 78f), brass);
                Part(PrimitiveType.Sphere, "LooseTip", new Vector3(-0.035f, 0.19f, 0.125f),
                    new Vector3(0.03f, 0.028f, 0.03f), Vector3.zero, copper);
            }
            else if (definition != null)
            {
                Transform weaponModel = WeaponModelFactory.Build(definition, model, Game.Materials, skinId);
                bool compact = WeaponModelFactory.IsCompact(definition.id);
                bool huge = WeaponModelFactory.IsHuge(definition.id);
                float scale = compact ? 1.7f : (huge ? 1.05f : 1.25f);
                float center = WeaponModelFactory.CenterZ(definition.id);

                // Оружие лежит боком на «витрине» и медленно вращается вокруг своей оси.
                weaponModel.localRotation = Quaternion.Euler(0f, 90f, 0f);
                weaponModel.localScale = Vector3.one * scale;
                weaponModel.localPosition = new Vector3(-center * scale, -0.055f * scale, 0f);

                // На витрине кейса подставка не нужна — ствол парит в воздухе.
                if (!showcase)
                {
                    Material standMat = Game.Materials.SkinMat("pickup_stand", new Color(0.16f, 0.15f, 0.14f), null, 0.3f, 0.25f);
                    Part(PrimitiveType.Cube, "StandBase", new Vector3(0f, -0.13f, 0f), new Vector3(0.32f, 0.025f, 0.16f), Vector3.zero, standMat);
                    Part(PrimitiveType.Cube, "StandPostL", new Vector3(-0.12f, -0.065f, 0f), new Vector3(0.025f, 0.12f, 0.05f), Vector3.zero, standMat);
                    Part(PrimitiveType.Cube, "StandPostR", new Vector3(0.12f, -0.065f, 0f), new Vector3(0.025f, 0.12f, 0.05f), Vector3.zero, standMat);
                }
            }
        }

        private void Part(PrimitiveType type, string name, Vector3 position, Vector3 scale,
            Vector3 euler, Material material)
        {
            var part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.transform.SetParent(model, false);
            part.transform.localPosition = position;
            part.transform.localRotation = Quaternion.Euler(euler);
            part.transform.localScale = scale;
            Destroy(part.GetComponent<Collider>());
            part.GetComponent<Renderer>().sharedMaterial = material;
        }
    }
}
