using UnityEngine;

namespace Lazarus
{
    /// <summary>Кислотный плевок плевуна: летит по дуге в точку, где стоял игрок, и брызгает при попадании.</summary>
    public class AcidProjectile : MonoBehaviour
    {
        private Vector3 start;
        private Vector3 target;
        private float duration = 1f;
        private float damage = 10f;
        private float arc = 1.4f;
        private float time;
        private Zombie owner;
        private bool done;

        public static void Spawn(Zombie owner, Vector3 from, Vector3 to, float damage, float duration)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "AcidGlob";
            var col = go.GetComponent<Collider>();
            if (col != null) Destroy(col);
            go.transform.position = from;
            go.transform.localScale = Vector3.one * 0.19f;

            Material mat = Game.Materials != null ? Game.Materials.ZombieAcid : Effects.Unlit(new Color(0.62f, 0.85f, 0.18f));
            go.GetComponent<Renderer>().sharedMaterial = mat;

            var proj = go.AddComponent<AcidProjectile>();
            proj.owner = owner;
            proj.start = from;
            proj.target = to;
            proj.damage = damage;
            proj.duration = Mathf.Max(0.35f, duration);
            proj.arc = 1.1f + Vector3.Distance(from, to) * 0.055f;
        }

        private void Update()
        {
            if (done) return;
            time += Time.deltaTime;
            float t = Mathf.Clamp01(time / duration);

            // Лёгкая парабола: цель — грудь игрока в момент плевка.
            Vector3 pos = Vector3.Lerp(start, target, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * arc;
            transform.position = pos;
            float pulse = 1f + Mathf.Sin(Time.time * 18f) * 0.12f;
            transform.localScale = Vector3.one * (0.19f * pulse);

            if (t >= 1f) Impact();
        }

        private void Impact()
        {
            done = true;
            Vector3 point = target;

            if (Game.Player != null && Game.Player.health != null && !Game.Player.health.IsDead &&
                !CampZone.PlayerInside && !RvController.PlayerProtected)
            {
                Vector3 chest = Game.Player.transform.position + Vector3.up * 1.1f;
                float dist = Vector3.Distance(chest, point);
                // Кислота не прожигает корпус RV: если между точкой попадания и игроком стена/крыша, урона нет.
                // Игрок на крыше получает урон (отрезок до него не пересекает корпус).
                if (dist <= 2.0f && !Zombie.LineBlocked(point, chest))
                    Game.Player.health.Damage(damage, owner != null ? owner.health : null);
            }

            Effects.ToxicBurst(point, 0.75f);
            Destroy(gameObject);
        }
    }
}
