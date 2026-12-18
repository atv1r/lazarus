using System.Collections.Generic;
using UnityEngine;

namespace Lazarus
{
    /// <summary>Металлолом — топливо для верстака. Выпадает из ящиков, зомби и лежит в мире.</summary>
    public class ScrapPickup : MonoBehaviour
    {
        private static readonly List<ScrapPickup> All = new List<ScrapPickup>();

        public int amount = 10;
        /// <summary>Момент времени, когда лом исчезает (0 — лежит вечно).</summary>
        [System.NonSerialized] public float despawnAt;
        public const float DropLifetime = 30f;

        public string PromptText => "Взять металлолом +" + amount;

        private void Update()
        {
            if (despawnAt > 0f && Time.time >= despawnAt) Destroy(gameObject);
        }

        private void OnEnable()
        {
            if (!All.Contains(this)) All.Add(this);
        }

        private void OnDisable()
        {
            All.Remove(this);
        }

        public void Collect()
        {
            Game.Scrap += amount;
            Game.Message("+ " + amount + " металлолома (всего " + Game.Scrap + ")");
            Destroy(gameObject);
        }

        public static ScrapPickup Nearest(Vector3 position, float maxDistance)
        {
            ScrapPickup best = null;
            float bestDist = maxDistance * maxDistance;

            for (int i = All.Count - 1; i >= 0; i--)
            {
                ScrapPickup pickup = All[i];
                if (pickup == null)
                {
                    All.RemoveAt(i);
                    continue;
                }

                float dist = (pickup.transform.position - position).sqrMagnitude;
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = pickup;
                }
            }

            return best;
        }

        public static ScrapPickup Create(Vector3 position, int amount, float lifetime = 0f)
        {
            var go = new GameObject("Scrap pile");
            go.transform.position = position;

            var pickup = go.AddComponent<ScrapPickup>();
            pickup.amount = Mathf.Max(1, amount);
            if (lifetime > 0f) pickup.despawnAt = Time.time + lifetime;

            Material metal = Game.Materials.GunMetal;
            Material rust = Game.Materials.Colored(new Color(0.45f, 0.27f, 0.16f));
            Material brass = Game.Materials.Brass;

            Part(go.transform, "Plate", new Vector3(0f, 0.05f, 0f), new Vector3(0.42f, 0.05f, 0.3f), new Vector3(0f, 15f, 4f), metal);
            Part(go.transform, "Pipe", new Vector3(0.14f, 0.12f, -0.06f), new Vector3(0.09f, 0.09f, 0.48f), new Vector3(8f, 35f, 20f), rust);
            Part(go.transform, "Beam", new Vector3(-0.12f, 0.13f, 0.08f), new Vector3(0.34f, 0.08f, 0.1f), new Vector3(-10f, -30f, 15f), metal);
            Part(go.transform, "Gear", new Vector3(0.04f, 0.13f, 0.16f), new Vector3(0.2f, 0.05f, 0.2f), new Vector3(20f, 0f, 10f), brass);
            Part(go.transform, "Rod", new Vector3(-0.2f, 0.09f, -0.16f), new Vector3(0.05f, 0.05f, 0.36f), new Vector3(30f, 60f, 0f), brass);

            return pickup;
        }

        private static void Part(Transform parent, string name, Vector3 position, Vector3 scale,
            Vector3 euler, Material material)
        {
            var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            part.transform.localRotation = Quaternion.Euler(euler);
            Destroy(part.GetComponent<Collider>());
            part.GetComponent<Renderer>().material = material;
        }
    }
}
