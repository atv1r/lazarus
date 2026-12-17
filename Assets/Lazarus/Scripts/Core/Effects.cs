using System.Collections.Generic;
using UnityEngine;

namespace Lazarus
{
    /// <summary>Эффекты стрельбы: летящие трассеры пуль, вспышки выстрелов, искры, взрывы и урон-числа.</summary>
    public static class Effects
    {
        private static readonly Dictionary<string, Material> Cache = new Dictionary<string, Material>();

        public static Material Unlit(Color color)
        {
            string key = color.r.ToString("F2") + "_" + color.g.ToString("F2") + "_" + color.b.ToString("F2") + "_" + color.a.ToString("F2");
            if (Cache.TryGetValue(key, out var cached) && cached != null) return cached;

            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null) shader = Shader.Find("Unlit/Color");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            var material = new Material(shader);
            material.color = color;
            Cache[key] = material;
            return material;
        }

        /// <summary>Летящая пуля: яркий трассер проносится от ствола до точки попадания.</summary>
        public static void Tracer(Vector3 from, Vector3 to, Color color, float speed = 280f, float width = 0.032f)
        {
            float dist = Vector3.Distance(from, to);
            if (dist < 1.8f)
            {
                FlashLine(from, to, color, width, 0.07f);
                return;
            }

            // На близкой дистанции пуля не должна пролетать за один кадр — растягиваем полёт до заметных ~4 кадров.
            speed = Mathf.Min(speed, dist / 0.07f);

            var go = new GameObject("BulletTracer");
            go.transform.position = from;
            var tracer = go.AddComponent<BulletTracer>();
            tracer.Init(from, to, color, speed, width, Mathf.Clamp(dist * 0.45f, 2.5f, 16f));
        }

        /// <summary>Мгновенная линия (удар мачете, вплотную).</summary>
        public static void FlashLine(Vector3 from, Vector3 to, Color color, float width, float life)
        {
            var go = new GameObject("Line");
            var lr = go.AddComponent<LineRenderer>();
            lr.positionCount = 2;
            lr.useWorldSpace = true;
            lr.SetPosition(0, from);
            lr.SetPosition(1, to);
            lr.startWidth = width;
            lr.endWidth = width * 0.3f;
            lr.material = Unlit(color);
            lr.startColor = new Color(color.r, color.g, color.b, 0f);
            lr.endColor = Color.Lerp(color, Color.white, 0.4f);
            AddTimer(go, life);
        }

        /// <summary>Толстый светящийся луч (рельсотрон): яркое ядро и полупрозрачное свечение вокруг.</summary>
        public static void Beam(Vector3 from, Vector3 to, Color color, float width, float life = 0.38f)
        {
            var root = new GameObject("Beam");

            var glow = new GameObject("Glow");
            glow.transform.SetParent(root.transform, false);
            var glowLine = glow.AddComponent<LineRenderer>();
            glowLine.positionCount = 2;
            glowLine.useWorldSpace = true;
            glowLine.SetPosition(0, from);
            glowLine.SetPosition(1, to);
            glowLine.startWidth = width * 3.4f;
            glowLine.endWidth = width * 1.3f;
            glowLine.material = Unlit(new Color(color.r, color.g, color.b, 0.45f));
            glowLine.startColor = new Color(color.r, color.g, color.b, 0.55f);
            glowLine.endColor = new Color(color.r, color.g, color.b, 0.1f);

            var core = new GameObject("Core");
            core.transform.SetParent(root.transform, false);
            var coreLine = core.AddComponent<LineRenderer>();
            coreLine.positionCount = 2;
            coreLine.useWorldSpace = true;
            coreLine.SetPosition(0, from);
            coreLine.SetPosition(1, to);
            coreLine.startWidth = width;
            coreLine.endWidth = width * 0.35f;
            coreLine.material = Unlit(Color.Lerp(color, Color.white, 0.75f));
            coreLine.startColor = Color.white;
            coreLine.endColor = Color.Lerp(color, Color.white, 0.5f);

            AddTimer(root, life);
        }

        /// <summary>Вспышка у дула: звёздочка из лучей и короткий свет.</summary>
        public static void Muzzle(Vector3 position, Quaternion rotation, Color color, float size = 1f)
        {
            var root = new GameObject("MuzzleFlash");
            root.transform.position = position + rotation * Vector3.forward * 0.06f;
            root.transform.rotation = rotation;

            for (int i = 0; i < 3; i++)
            {
                var ray = GameObject.CreatePrimitive(PrimitiveType.Cube);
                ray.name = "Ray";
                Object.Destroy(ray.GetComponent<Collider>());
                ray.transform.SetParent(root.transform, false);
                ray.transform.localPosition = Vector3.forward * 0.12f * size;
                ray.transform.localScale = new Vector3(0.028f * size, 0.028f * size, 0.34f * size);
                ray.transform.localRotation = Quaternion.Euler(Random.Range(-35f, 35f), Random.Range(-25f, 25f), i * 60f + Random.Range(-20f, 20f));
                ray.GetComponent<Renderer>().material = Unlit(color);
            }

            var flash = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            flash.name = "Core";
            Object.Destroy(flash.GetComponent<Collider>());
            flash.transform.SetParent(root.transform, false);
            flash.transform.localPosition = Vector3.zero;
            flash.transform.localScale = Vector3.one * 0.11f * size;
            flash.GetComponent<Renderer>().material = Unlit(Color.Lerp(color, Color.white, 0.6f));

            var light = root.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = 3.2f * size;
            light.range = 7f * size;
            light.shadows = LightShadows.None;

            AddTimer(root, 0.055f);
        }

        public static void Impact(Vector3 point, Vector3 normal, Color? tint = null)
        {
            Color color = tint ?? new Color(1f, 0.72f, 0.3f);

            var flash = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            flash.name = "ImpactFlash";
            flash.transform.position = point + normal * 0.03f;
            flash.transform.localScale = Vector3.one * 0.085f;
            Object.Destroy(flash.GetComponent<Collider>());
            flash.GetComponent<Renderer>().material = Unlit(color);
            AddTimer(flash, 0.07f);

            for (int i = 0; i < 3; i++)
            {
                Vector3 dir = (normal + Random.insideUnitSphere * 0.75f).normalized;
                if (dir.sqrMagnitude < 0.01f) dir = normal;
                var spark = GameObject.CreatePrimitive(PrimitiveType.Cube);
                spark.name = "Spark";
                Object.Destroy(spark.GetComponent<Collider>());
                spark.transform.position = point + normal * 0.04f;
                spark.GetComponent<Renderer>().material = Unlit(Color.Lerp(color, Color.white, 0.25f));

                var mover = spark.AddComponent<Spark>();
                mover.velocity = dir * Random.Range(2.5f, 6f);
                mover.life = Random.Range(0.18f, 0.34f);
                mover.size = Random.Range(0.025f, 0.05f);
            }
        }

        public static void Explosion(Vector3 point)
        {
            var flash = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            flash.name = "ExplosionCore";
            Object.Destroy(flash.GetComponent<Collider>());
            flash.transform.position = point;
            flash.GetComponent<Renderer>().material = Unlit(new Color(1f, 0.55f, 0.18f));

            var grow = flash.AddComponent<ExplosionFlash>();
            grow.life = 0.26f;
            grow.maxScale = 5.5f;

            var lightGo = new GameObject("ExplosionLight");
            lightGo.transform.position = point + Vector3.up * 0.5f;
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.6f, 0.25f);
            light.intensity = 9f;
            light.range = 20f;
            light.shadows = LightShadows.None;
            AddTimer(lightGo, 0.22f);

            for (int i = 0; i < 12; i++)
            {
                Vector3 dir = Random.onUnitSphere;
                dir.y = Mathf.Abs(dir.y) + 0.2f;
                Impact(point + dir.normalized * Random.Range(0.7f, 2.6f), dir.normalized, new Color(1f, 0.55f, 0.2f));
            }
        }

        /// <summary>Кислотный/токсичный взрыв: зеленоватая вспышка и брызги (толстяк, плевок плевуна).</summary>
        public static void ToxicBurst(Vector3 point, float size = 1f)
        {
            Color tint = new Color(0.58f, 0.86f, 0.2f);
            var flash = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            flash.name = "ToxicCore";
            Object.Destroy(flash.GetComponent<Collider>());
            flash.transform.position = point;
            flash.GetComponent<Renderer>().material = Unlit(tint);
            var grow = flash.AddComponent<ExplosionFlash>();
            grow.life = 0.24f;
            grow.maxScale = 2.6f * size;

            for (int i = 0; i < 8; i++)
            {
                Vector3 dir = Random.onUnitSphere;
                dir.y = Mathf.Abs(dir.y) + 0.15f;
                Impact(point + dir.normalized * Random.Range(0.4f, 1.4f) * size, dir.normalized, tint);
            }
        }

        /// <summary>Брызги крови при попадании: короткая тёмно-красная дымка и капли, летящие по инерции.</summary>
        public static void BloodSpray(Vector3 point, Vector3 direction, float scale = 1f, int drops = 6, bool heavy = false)
        {
            Vector3 dir = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector3.up;
            Color bright = new Color(0.56f, 0.045f, 0.035f);
            Color dark = new Color(0.3f, 0.02f, 0.02f);

            var mist = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            mist.name = "BloodMist";
            Object.Destroy(mist.GetComponent<Collider>());
            mist.transform.position = point + dir * 0.02f;
            mist.transform.localScale = Vector3.one * 0.03f;
            mist.GetComponent<Renderer>().material = Unlit(new Color(0.42f, 0.03f, 0.03f));
            var grow = mist.AddComponent<ExplosionFlash>();
            grow.life = heavy ? 0.2f : 0.15f;
            grow.maxScale = (heavy ? 0.3f : 0.2f) * scale;

            for (int i = 0; i < drops; i++)
            {
                var drop = GameObject.CreatePrimitive(i % 3 == 0 ? PrimitiveType.Sphere : PrimitiveType.Cube);
                drop.name = "BloodDrop";
                Object.Destroy(drop.GetComponent<Collider>());
                drop.transform.position = point + dir * 0.04f + Random.insideUnitSphere * 0.05f * scale;
                drop.GetComponent<Renderer>().material = Unlit(i % 2 == 0 ? bright : dark);
                var mover = drop.AddComponent<Spark>();
                Vector3 scatter = Random.insideUnitSphere * 1.5f;
                mover.velocity = (dir * Random.Range(1.8f, 4.3f) + scatter + Vector3.up * Random.Range(0.5f, 1.5f)) * scale;
                mover.life = Random.Range(0.3f, 0.62f);
                mover.size = Random.Range(0.028f, 0.066f) * scale;
            }
        }

        /// <summary>Тёмное кровавое пятно на земле (под отвалившимся куском плоти). Со временем исчезает.</summary>
        public static void BloodPool(Vector3 position, float size)
        {
            var pool = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pool.name = "BloodPool";
            Object.Destroy(pool.GetComponent<Collider>());
            pool.transform.position = new Vector3(position.x, position.y, position.z);
            pool.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            pool.transform.localScale = new Vector3(size * Random.Range(1.1f, 1.8f), 0.012f, size * Random.Range(0.8f, 1.3f));
            pool.GetComponent<Renderer>().material = Unlit(new Color(0.3f, 0.02f, 0.02f));
            AddTimer(pool, Random.Range(16f, 22f));
        }

        public static void DamageNumber(Vector3 position, int amount, bool critical)
        {
            var go = new GameObject("DamageNumber");
            go.transform.position = position + Vector3.up * 0.2f;
            if (Game.Player != null && Camera.main != null)
                go.transform.rotation = Camera.main.transform.rotation;

            var tm = go.AddComponent<TextMesh>();
            tm.font = UiFonts.Get();
            tm.text = critical ? amount + "!" : amount.ToString();
            tm.fontSize = 48;
            tm.characterSize = 0.055f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = critical ? new Color(1f, 0.45f, 0.25f) : Color.white;

            var floatUp = go.AddComponent<FloatingText>();
            floatUp.life = 0.75f;
        }

        private static void AddTimer(GameObject go, float life)
        {
            var timer = go.AddComponent<TimedDestroy>();
            timer.life = life;
        }
    }

    /// <summary>Летящая пуля с ярким хвостом-трассером.</summary>
    public class BulletTracer : MonoBehaviour
    {
        private Vector3 start;
        private Vector3 end;
        private Vector3 direction;
        private float speed;
        private float trailLength;
        private float width;
        private float traveled;
        private float total;
        private Color color;
        private LineRenderer line;

        public void Init(Vector3 from, Vector3 to, Color tint, float moveSpeed, float lineWidth, float trail)
        {
            start = from;
            end = to;
            direction = (to - from).normalized;
            total = Vector3.Distance(from, to);
            speed = moveSpeed;
            trailLength = trail;
            width = lineWidth;
            color = tint;

            line = gameObject.AddComponent<LineRenderer>();
            line.positionCount = 2;
            line.useWorldSpace = true;
            line.alignment = LineAlignment.View;
            line.textureMode = LineTextureMode.Stretch;
            line.numCapVertices = 2;
            line.startWidth = width * 0.35f;
            line.endWidth = width * 1.5f;
            line.material = Effects.Unlit(tint);
            line.startColor = new Color(tint.r, tint.g, tint.b, 0f);
            line.endColor = Color.Lerp(tint, Color.white, 0.6f);

            // Первый кадр после выстрела рисуется до Update — сразу показываем короткий отрезок у ствола.
            Vector3 firstHead = from + direction * Mathf.Min(0.7f, total);
            line.SetPosition(0, from);
            line.SetPosition(1, firstHead);
        }

        private void Update()
        {
            traveled += speed * Time.deltaTime;
            float headDist = Mathf.Min(traveled, total);
            Vector3 head = start + direction * headDist;
            Vector3 tail = head - direction * trailLength;

            if (line != null)
            {
                line.SetPosition(0, tail);
                line.SetPosition(1, head);
            }

            if (traveled >= total) Destroy(gameObject);
        }
    }

    public class Spark : MonoBehaviour
    {
        public Vector3 velocity;
        public float life = 0.3f;
        public float size = 0.04f;

        private float maxLife;

        private void Start()
        {
            maxLife = Mathf.Max(0.01f, life);
            transform.localScale = Vector3.one * size;
        }

        private void Update()
        {
            life -= Time.deltaTime;
            if (life <= 0f)
            {
                Destroy(gameObject);
                return;
            }

            velocity += Vector3.down * 14f * Time.deltaTime;
            transform.position += velocity * Time.deltaTime;
            float k = life / maxLife;
            transform.localScale = Vector3.one * size * k;
        }
    }

    public class ExplosionFlash : MonoBehaviour
    {
        public float life = 0.26f;
        public float maxScale = 5f;

        private float maxLife;
        private float startScale;

        private void Start()
        {
            maxLife = Mathf.Max(0.01f, life);
            startScale = transform.localScale.x;
        }

        private void Update()
        {
            life -= Time.deltaTime;
            float t = 1f - Mathf.Clamp01(life / maxLife);
            float scale = Mathf.Lerp(startScale, maxScale, 1f - (1f - t) * (1f - t));
            transform.localScale = Vector3.one * scale;
            if (life <= 0f) Destroy(gameObject);
        }
    }

    public class TimedDestroy : MonoBehaviour
    {
        public float life = 0.1f;

        private void Update()
        {
            life -= Time.deltaTime;
            if (life <= 0f) Destroy(gameObject);
        }
    }

    public class FloatingText : MonoBehaviour
    {
        public float life = 0.75f;

        private void Update()
        {
            transform.position += Vector3.up * Time.deltaTime * 1.1f;
            if (Camera.main != null) transform.rotation = Camera.main.transform.rotation;

            life -= Time.deltaTime;
            if (life <= 0f) Destroy(gameObject);
        }
    }
}
