using UnityEngine;

namespace Lazarus
{
    /// <summary>
    /// Кислотный плевок плевуна: тёмный глянцевый комок слизи летит по дуге в точку, где стоял игрок,
    /// оставляет шлейф падающих капель и при попадании разбрызгивается неровным пятном.
    /// </summary>
    public class AcidProjectile : MonoBehaviour
    {
        private Vector3 start;
        private Vector3 target;
        private float duration = 1f;
        private float damage = 10f;
        private float arc = 1.4f;
        private float time;
        private float trailTimer;
        private Zombie owner;
        private bool done;
        private Vector3 lastPos;
        private Vector3 spinAxis;
        private float spinAngle;
        private Transform[] blobs;

        public static void Spawn(Zombie owner, Vector3 from, Vector3 to, float damage, float duration)
        {
            var root = new GameObject("AcidGlob");
            root.transform.position = from;

            Material mat = Game.Materials != null ? Game.Materials.ZombieAcid : Effects.AcidMaterial();

            // Комок слизи — не идеальный шар: несколько слипшихся глянцевых сфер разного размера.
            var main = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            main.name = "GlobCore";
            Destroy(main.GetComponent<Collider>());
            main.transform.SetParent(root.transform, false);
            main.transform.localPosition = Vector3.zero;
            main.transform.localScale = new Vector3(0.21f, 0.17f, 0.25f);
            main.GetComponent<Renderer>().sharedMaterial = mat;

            Transform[] blobs = new Transform[3];
            Vector3[] offsets =
            {
                new Vector3(0.055f, 0.02f, 0.07f),
                new Vector3(-0.05f, -0.03f, 0.05f),
                new Vector3(0.01f, 0.055f, -0.06f)
            };
            float[] sizes = { 0.115f, 0.1f, 0.125f };
            for (int i = 0; i < blobs.Length; i++)
            {
                var b = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                b.name = "GlobLobe" + i;
                Destroy(b.GetComponent<Collider>());
                b.transform.SetParent(root.transform, false);
                b.transform.localPosition = offsets[i];
                b.transform.localScale = Vector3.one * sizes[i];
                b.GetComponent<Renderer>().sharedMaterial = mat;
                blobs[i] = b.transform;
            }

            var proj = root.AddComponent<AcidProjectile>();
            proj.owner = owner;
            proj.start = from;
            proj.target = to;
            proj.lastPos = from;
            proj.damage = damage;
            proj.duration = Mathf.Max(0.35f, duration);
            proj.arc = 1.1f + Vector3.Distance(from, to) * 0.055f;
            proj.blobs = blobs;
            proj.spinAxis = Random.onUnitSphere;
        }

        private void Update()
        {
            if (done) return;
            time += Time.deltaTime;
            float t = Mathf.Clamp01(time / duration);

            // Лёгкая парабола: цель — грудь игрока в момент плевка.
            Vector3 pos = Vector3.Lerp(start, target, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * arc;

            // Направление полёта — комок слегка вытягивается вдоль траектории.
            Vector3 vel = (pos - lastPos) / Mathf.Max(0.0001f, Time.deltaTime);
            if (vel.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.FromToRotation(Vector3.forward, vel.normalized) * Quaternion.Euler(0f, 0f, 0f);
            lastPos = pos;
            transform.position = pos;

            // Живое колыхание комка и вращение долек.
            spinAngle += Time.deltaTime * 220f;
            transform.rotation *= Quaternion.AngleAxis(Time.deltaTime * 140f, spinAxis);
            if (blobs != null)
            {
                for (int i = 0; i < blobs.Length; i++)
                {
                    if (blobs[i] == null) continue;
                    float k = 1f + Mathf.Sin(Time.time * 19f + i * 2.1f) * 0.14f;
                    blobs[i].localScale = Vector3.one * (0.1f + 0.012f * i) * k;
                }
            }

            // Шлейф: мелкие капли слизи отделяются и падают вниз.
            trailTimer -= Time.deltaTime;
            if (trailTimer <= 0f)
            {
                trailTimer = Random.Range(0.025f, 0.045f);
                Vector3 jitter = Random.insideUnitSphere * 0.07f;
                Vector3 drip = -vel * 0.12f + Random.insideUnitSphere * 0.35f + Vector3.down * 0.4f;
                Effects.AcidTrail(pos + jitter, drip, Random.Range(0.07f, 0.14f));
            }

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
                    Game.Player.health.Damage(damage, owner != null ? owner.health : null, DamageKind.Acid);
            }

            Effects.ToxicBurst(point, 0.75f);
            Destroy(gameObject);
        }
    }
}
