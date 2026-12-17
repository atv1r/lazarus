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

        private Transform model;
        private Transform ring;
        private Vector3 basePosition;
        private float phase;
        private bool focused;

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

        public string PromptText => isAmmo
            ? "[E] взять патроны +" + ammoAmount + " (" + (def != null ? def.displayName : "универсальные") + ")"
            : "[E] взять " + (def != null ? def.displayName : "оружие");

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
            basePosition = transform.position;
            phase = Random.Range(0f, 6f);
        }

        private void Update()
        {
            if (model == null) return;
            model.Rotate(Vector3.up, 70f * Time.deltaTime, Space.World);
            float y = basePosition.y + Mathf.Sin(Time.time * 2f + phase) * 0.08f;
            transform.position = new Vector3(basePosition.x, y, basePosition.z);

            // Кольцо под предметом подсвечивается, только когда игрок навёл взгляд или подошёл вплотную.
            if (ring != null)
            {
                float target = focused ? 0.86f : 0.44f;
                float s = Mathf.MoveTowards(ring.localScale.x, target, Time.deltaTime * 3.2f);
                ring.localScale = new Vector3(s, focused ? 0.022f : 0.014f, s);
            }
        }

        public void Collect()
        {
            if (isAmmo)
            {
                if (def != null) Game.Weapons?.AddAmmo(def, ammoAmount);
            }
            else if (def != null)
            {
                Game.Weapons?.Equip(def);
            }

            Game.Message(isAmmo ? "Патроны подобраны" : "Оружие подобрано: " + def.displayName);
            Destroy(gameObject);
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

        public static WeaponPickup Create(Vector3 position, WeaponDef definition, bool ammo = false, int amount = 0)
        {
            var go = new GameObject(ammo ? "Ammo" : "Weapon · " + definition.displayName);
            go.transform.position = position + Vector3.up * 0.6f;

            var pickup = go.AddComponent<WeaponPickup>();
            pickup.def = definition;
            pickup.isAmmo = ammo;
            pickup.ammoAmount = amount;
            pickup.BuildVisual(definition);
            return pickup;
        }

        public static void Drop(Vector3 position, WeaponDef definition)
        {
            var pickup = Create(position, definition);
            pickup.transform.position = new Vector3(position.x, 0.45f, position.z);
        }

        private void BuildVisual(WeaponDef definition)
        {
            Color tint = definition != null
                ? WeaponDatabase.RarityColor(definition.rarity)
                : new Color(1f, 0.8f, 0.3f);

            model = new GameObject("Model").transform;
            model.SetParent(transform, false);

            Material colored = Game.Materials.Colored(tint);
            Material dark = Game.Materials.DarkMetal;

            if (isAmmo)
            {
                Part("Box", Vector3.zero, new Vector3(0.45f, 0.3f, 0.32f), Game.Materials.Wood);
                Part("Stripe", new Vector3(0f, 0.16f, 0f), new Vector3(0.47f, 0.04f, 0.34f), colored);
            }
            else
            {
                Transform weaponModel = WeaponModelFactory.Build(definition, model, Game.Materials);
                bool compact = definition != null && (definition.id == "pistol" || definition.id == "deagle" ||
                                                       definition.id == "uzi" || definition.id == "machete");
                weaponModel.localPosition = Vector3.zero;
                weaponModel.localRotation = Quaternion.identity;
                weaponModel.localScale = Vector3.one * (compact ? 1.7f : 1.25f);
            }

            var ringGo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ringGo.name = "GlowRing";
            ringGo.transform.SetParent(transform, false);
            ringGo.transform.localPosition = new Vector3(0f, -0.58f, 0f);
            ringGo.transform.localScale = new Vector3(0.44f, 0.014f, 0.44f);
            Destroy(ringGo.GetComponent<Collider>());
            ringGo.GetComponent<Renderer>().material = Game.Materials.Colored(tint * 1.4f);
            ring = ringGo.transform;
            // Надписи над предметами убраны: название показывает HUD только при взгляде на предмет или вблизи него.
        }

        private void Part(string name, Vector3 position, Vector3 scale, Material material)
        {
            var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name;
            part.transform.SetParent(model, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            Destroy(part.GetComponent<Collider>());
            part.GetComponent<Renderer>().material = material;
        }
    }
}
