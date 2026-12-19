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

        // ------------------------------------------------------------------
        //  Процедурные текстуры и материалы для спрайтовых эффектов
        // ------------------------------------------------------------------

        private static readonly Dictionary<string, Texture2D> TexCache = new Dictionary<string, Texture2D>();
        private static readonly Dictionary<string, Material> SpriteMats = new Dictionary<string, Material>();
        private static Material acidMat;

        private static float SmoothStep01(float a, float b, float x)
        {
            float t = Mathf.Clamp01((x - a) / (b - a));
            return t * t * (3f - 2f * t);
        }

        private static Texture2D EffectTexture(string kind)
        {
            if (TexCache.TryGetValue(kind, out Texture2D cached) && cached != null) return cached;

            const int n = 128;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
            tex.name = "fx_" + kind;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            var px = new Color32[n * n];

            for (int y = 0; y < n; y++)
            {
                for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2f - 1f;
                    float v = (y + 0.5f) / n * 2f - 1f;
                    float r = Mathf.Sqrt(u * u + v * v);
                    float a = 0f;

                    switch (kind)
                    {
                        case "glow":
                            a = Mathf.Pow(Mathf.Clamp01(1f - r), 2.2f);
                            break;
                        case "ring":
                        {
                            float n1 = Mathf.PerlinNoise(u * 4.5f + 17.3f, v * 4.5f + 3.1f);
                            float edge = 0.78f + (n1 - 0.5f) * 0.12f;
                            a = SmoothStep01(edge - 0.16f, edge - 0.02f, r) * (1f - SmoothStep01(edge, edge + 0.13f, r));
                            a *= 0.65f + 0.35f * n1;
                            break;
                        }
                        case "splat":
                        {
                            float ang = Mathf.Atan2(v, u);
                            float lobes = 0.5f + 0.5f * Mathf.Sin(ang * 5f + 1.7f) * 0.35f + 0.2f * Mathf.Sin(ang * 9f + 0.4f);
                            float n1 = Mathf.PerlinNoise(u * 3.2f + 41.7f, v * 3.2f + 9.2f);
                            float limit = 0.42f + 0.28f * lobes + 0.2f * n1;
                            a = 1f - SmoothStep01(limit - 0.1f, limit, r);
                            // Отдельные мелкие брызги вокруг основного пятна.
                            float sp = Mathf.PerlinNoise(u * 9f + 5.1f, v * 9f + 23.9f);
                            if (r > limit && sp > 0.68f) a = Mathf.Max(a, SmoothStep01(0.9f, 0.5f, r) * 0.9f);
                            a *= 0.75f + 0.25f * n1;
                            break;
                        }
                        case "drop":
                            a = 1f - SmoothStep01(0.35f, 0.95f, r);
                            break;
                        default: // "puff" — клочковатое облако с рваными краями
                        {
                            float n1 = Mathf.PerlinNoise(u * 2.6f + 13.7f, v * 2.6f + 71.3f);
                            float n2 = Mathf.PerlinNoise(u * 5.8f + 53.2f, v * 5.8f + 29.8f);
                            float edge = 0.55f + (n1 - 0.5f) * 0.5f;
                            a = (1f - SmoothStep01(edge - 0.34f, edge, r)) * (0.5f + 0.5f * n2);
                            a = Mathf.Clamp01(a * 1.25f);
                            break;
                        }
                    }

                    byte alpha = (byte)Mathf.RoundToInt(Mathf.Clamp01(a) * 255f);
                    px[y * n + x] = new Color32(255, 255, 255, alpha);
                }
            }

            tex.SetPixels32(px);
            tex.Apply(false, true);
            TexCache[kind] = tex;
            return tex;
        }

        /// <summary>Материал для спрайтовых эффектов (URP/Unlit, альфа-смешивание или аддитивное свечение).</summary>
        public static Material SpriteMaterial(string kind, bool additive)
        {
            string key = kind + (additive ? "_add" : "_alpha");
            if (SpriteMats.TryGetValue(key, out Material cached) && cached != null) return cached;

            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            bool urp = shader != null;
            if (shader == null) shader = Shader.Find("Unlit/Transparent");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = Shader.Find("Unlit/Color");

            var material = new Material(shader);
            Texture2D tex = EffectTexture(kind);
            if (material.HasProperty("_BaseMap")) material.SetTexture("_BaseMap", tex);
            if (material.HasProperty("_MainTex")) material.SetTexture("_MainTex", tex);
            Color white = Color.white;
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", white);
            if (material.HasProperty("_Color")) material.SetColor("_Color", white);
            material.color = white;

            if (urp)
            {
                material.SetFloat("_Surface", 1f);
                material.SetFloat("_Blend", additive ? 2f : 0f);
                material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
                material.SetFloat("_DstBlend", additive
                    ? (float)UnityEngine.Rendering.BlendMode.One
                    : (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                material.SetFloat("_SrcBlendAlpha", (float)UnityEngine.Rendering.BlendMode.One);
                material.SetFloat("_DstBlendAlpha", additive
                    ? (float)UnityEngine.Rendering.BlendMode.One
                    : (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                material.SetFloat("_ZWrite", 0f);
                if (material.HasProperty("_Cull")) material.SetFloat("_Cull", 0f);
                material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.DisableKeyword("_ALPHATEST_ON");
                material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                material.SetShaderPassEnabled("ShadowCaster", false);
            }
            else
            {
                material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                material.SetInt("_DstBlend", additive
                    ? (int)UnityEngine.Rendering.BlendMode.One
                    : (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                material.SetInt("_ZWrite", 0);
                material.SetInt("_Cull", 0);
                material.EnableKeyword("_ALPHABLEND_ON");
            }

            material.SetOverrideTag("RenderType", "Transparent");
            material.renderQueue = 3100;
            SpriteMats[key] = material;
            return material;
        }

        /// <summary>Глянцевый тёмно-оливковый материал кислоты (не светящийся зелёный шар).</summary>
        public static Material AcidMaterial()
        {
            if (acidMat != null) return acidMat;
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Diffuse");
            acidMat = new Material(shader);
            Color c = new Color(0.24f, 0.37f, 0.05f, 1f);
            if (acidMat.HasProperty("_BaseColor")) acidMat.SetColor("_BaseColor", c);
            if (acidMat.HasProperty("_Color")) acidMat.SetColor("_Color", c);
            acidMat.color = c;
            if (acidMat.HasProperty("_Smoothness")) acidMat.SetFloat("_Smoothness", 0.88f);
            if (acidMat.HasProperty("_Glossiness")) acidMat.SetFloat("_Glossiness", 0.88f);
            if (acidMat.HasProperty("_Metallic")) acidMat.SetFloat("_Metallic", 0.05f);
            if (acidMat.HasProperty("_EmissionColor"))
            {
                acidMat.SetColor("_EmissionColor", new Color(0.06f, 0.11f, 0.01f));
                acidMat.EnableKeyword("_EMISSION");
            }
            return acidMat;
        }

        private static void SpawnSprite(string kind, bool additive, Vector3 position, Vector3 velocity, float drag,
            float gravity, float startSize, float endSize, float life, Color startColor, Color endColor,
            float rollSpeed = 0f, float turbulence = 0f, bool billboard = true, Quaternion fixedRotation = default)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = "FX_" + kind;
            Collider col = go.GetComponent<Collider>();
            if (col != null) { col.enabled = false; Object.Destroy(col); }
            go.transform.position = position;
            go.GetComponent<MeshRenderer>().sharedMaterial = SpriteMaterial(kind, additive);
            var sprite = go.AddComponent<EffectSprite>();
            sprite.Init(velocity, drag, gravity, startSize, endSize, life, startColor, endColor, rollSpeed, turbulence,
                billboard, billboard ? Quaternion.identity : fixedRotation);
        }

        public static void Explosion(Vector3 point)
        {
            Explosion(point, false);
        }

        /// <summary>
        /// Взрыв: объёмные клочья пламени (аддитивные спрайты с процедурной текстурой), яркая вспышка,
        /// пылевое кольцо по земле, поднимающийся дым, искры, обломки и свет.
        /// energy = true — плазменный/энергетический взрыв (голубое ядро, кольцо и дуги разрядов).
        /// </summary>
        public static void Explosion(Vector3 point, bool energy)
        {
            Color coreColor = energy ? new Color(0.8f, 0.98f, 1f) : new Color(1f, 0.95f, 0.78f);
            Color fireHot = energy ? new Color(0.5f, 0.88f, 1f) : new Color(1f, 0.72f, 0.26f);
            Color fireMid = energy ? new Color(0.16f, 0.48f, 1f) : new Color(1f, 0.32f, 0.06f);
            Color smokeCol = energy ? new Color(0.14f, 0.22f, 0.32f) : new Color(0.1f, 0.095f, 0.09f);
            Color glowColor = energy ? new Color(0.25f, 0.62f, 1f) : new Color(1f, 0.56f, 0.2f);
            float scale = energy ? 0.85f : 1f;

            // 1. Мгновенная вспышка-засветка.
            SpawnSprite("glow", true, point + Vector3.up * 0.25f, Vector3.zero, 0f, 0f,
                1.6f * scale, energy ? 5.5f : 7.5f * scale, energy ? 0.12f : 0.1f,
                new Color(coreColor.r, coreColor.g, coreColor.b, 1f), new Color(coreColor.r, coreColor.g, coreColor.b, 0f));

            // 2. Огненные клубы: рождаются горячими, разлетаются, остывают до тёмно-красного и дыма.
            int puffs = energy ? 8 : 13;
            for (int i = 0; i < puffs; i++)
            {
                Vector3 dir = Random.onUnitSphere;
                dir.y = Mathf.Abs(dir.y) * 0.85f + 0.1f;
                dir.Normalize();
                Vector3 pos = point + dir * Random.Range(0.1f, 0.55f) * scale + Vector3.up * 0.15f;
                Vector3 vel = dir * Random.Range(1.4f, 5.2f) * scale + Vector3.up * Random.Range(0.4f, 1.8f) * scale;
                float hot = Random.value;
                Color start = Color.Lerp(coreColor, fireHot, hot);
                start.a = Random.Range(0.8f, 0.98f);
                Color mid = Color.Lerp(fireHot, fireMid, Random.Range(0.4f, 1f));
                mid.a = 0.75f;
                Color end = Color.Lerp(fireMid, smokeCol, 0.75f);
                end.a = 0f;
                float life = energy ? Random.Range(0.26f, 0.48f) : Random.Range(0.34f, 0.68f);
                SpawnSprite("puff", true, pos, vel, 2.2f, -0.6f,
                    Random.Range(0.7f, 1.25f) * scale, Random.Range(2.1f, 3.7f) * scale, life,
                    start, end, Random.Range(-80f, 80f), 0.5f * scale);
                // Тёмно-красный/дымный слой чуть позже — глубина и объём.
                if (i % 2 == 0)
                {
                    var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
                    go.name = "FX_fire_smoke";
                    Collider c = go.GetComponent<Collider>();
                    if (c != null) { c.enabled = false; Object.Destroy(c); }
                    go.transform.position = pos + Vector3.up * 0.1f;
                    go.GetComponent<MeshRenderer>().sharedMaterial = SpriteMaterial("puff", false);
                    var sp = go.AddComponent<EffectSprite>();
                    sp.Init(vel * 0.8f + Vector3.up * 0.5f, 1.6f, -0.25f, Random.Range(0.8f, 1.3f) * scale,
                        Random.Range(2.4f, 4f) * scale, life + 0.35f, new Color(mid.r, mid.g, mid.b, 0.6f),
                        new Color(smokeCol.r, smokeCol.g, smokeCol.b, 0f), Random.Range(-50f, 50f), 0.45f * scale,
                        true, Quaternion.identity);
                }
            }

            // 3. Ударная волна: плоское кольцо с рваным краем + пыль, расходящаяся по земле.
            Quaternion flat = Quaternion.Euler(90f, 0f, 0f);
            SpawnSprite("ring", energy, new Vector3(point.x, point.y + 0.06f, point.z), Vector3.zero, 0f, 0f,
                1.2f * scale, (energy ? 9.5f : 8.5f) * scale, energy ? 0.34f : 0.28f,
                new Color(glowColor.r, glowColor.g, glowColor.b, 0.8f), new Color(glowColor.r, glowColor.g, glowColor.b, 0f),
                0f, 0f, false, flat);

            int dust = energy ? 8 : 16;
            for (int i = 0; i < dust; i++)
            {
                float ang = i / (float)dust * Mathf.PI * 2f + Random.Range(-0.15f, 0.15f);
                Vector3 radial = new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang));
                float speed = Random.Range(4.5f, 8.5f) * scale;
                Color dc = energy ? new Color(0.35f, 0.55f, 0.75f, 0.35f) : new Color(0.46f, 0.4f, 0.33f, 0.5f);
                SpawnSprite("puff", false, new Vector3(point.x, point.y + Random.Range(0.1f, 0.35f), point.z) + radial * 0.5f * scale,
                    radial * speed + Vector3.up * Random.Range(0.1f, 0.7f), 2.4f, 0f,
                    Random.Range(0.5f, 0.9f) * scale, Random.Range(1.8f, 3.0f) * scale, Random.Range(0.55f, 1.0f),
                    dc, new Color(dc.r, dc.g, dc.b, 0f), Random.Range(-60f, 60f), 0.2f);
            }

            // 4. Свет: яркая вспышка, плавно угасающая.
            var lightGo = new GameObject("ExplosionLight");
            lightGo.transform.position = point + Vector3.up * 0.6f;
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = glowColor;
            light.intensity = (energy ? 13f : 12f) * scale;
            light.range = (energy ? 24f : 22f) * scale;
            light.shadows = LightShadows.None;
            var fade = lightGo.AddComponent<LightFade>();
            fade.life = 0.34f;
            fade.startIntensity = light.intensity;
            AddTimer(lightGo, 0.36f);

            // 5. Дым: клубы поднимаются вверх, расширяются и растворяются.
            int smokeCount = energy ? 4 : 9;
            for (int i = 0; i < smokeCount; i++)
            {
                Vector3 offset = Random.insideUnitSphere * (energy ? 0.8f : 1.3f) * scale;
                offset.y = Mathf.Abs(offset.y) * 0.7f + 0.3f;
                float gray = Random.Range(0.85f, 1.15f);
                Color sc = new Color(smokeCol.r * gray, smokeCol.g * gray, smokeCol.b * gray, Random.Range(0.42f, 0.6f));
                SpawnSprite("puff", false, point + offset,
                    new Vector3(Random.Range(-0.6f, 0.6f), Random.Range(0.9f, 2.0f), Random.Range(-0.6f, 0.6f)) * scale,
                    1.1f, -0.15f, Random.Range(0.8f, 1.4f) * scale, Random.Range(2.8f, 4.6f) * scale,
                    Random.Range(1.2f, 2.2f), sc, new Color(sc.r, sc.g, sc.b, 0f), Random.Range(-45f, 45f), 0.3f * scale);
            }

            // 6. Искры (яркие точки) и обломки (тёмные куски), разлетающиеся в стороны.
            int sparks = energy ? 18 : 26;
            for (int i = 0; i < sparks; i++)
            {
                Vector3 dir = Random.onUnitSphere;
                dir.y = Mathf.Abs(dir.y) + 0.25f;
                dir.Normalize();
                bool debris = i % 3 == 0;
                var spark = GameObject.CreatePrimitive(debris ? PrimitiveType.Cube : PrimitiveType.Sphere);
                spark.name = debris ? "ExplosionDebris" : "ExplosionSpark";
                Object.Destroy(spark.GetComponent<Collider>());
                spark.transform.position = point + dir * Random.Range(0.15f, 0.7f) * scale;
                spark.GetComponent<Renderer>().material = Unlit(debris
                    ? new Color(0.18f, 0.16f, 0.14f)
                    : Color.Lerp(glowColor, Color.white, Random.Range(0.2f, 0.7f)));
                var mover = spark.AddComponent<Spark>();
                mover.velocity = dir * Random.Range(4.5f, energy ? 16f : 13f) * scale;
                mover.life = Random.Range(0.35f, debris ? 0.95f : 0.7f);
                mover.size = (debris ? Random.Range(0.06f, 0.13f) : Random.Range(0.03f, 0.065f)) * scale;
            }

            // 7. Энергетический взрыв: рваные дуги разрядов и голубое кольцо.
            if (energy)
            {
                for (int i = 0; i < 7; i++)
                {
                    float yaw = i * 51.4f + Random.Range(-18f, 18f);
                    Vector3 dir = Quaternion.Euler(Random.Range(-30f, 35f), yaw, 0f) * Vector3.forward;
                    var arcGo = new GameObject("ExplosionArc");
                    var lr = arcGo.AddComponent<LineRenderer>();
                    int segs = 6;
                    lr.positionCount = segs + 1;
                    lr.useWorldSpace = true;
                    lr.startWidth = 0.06f;
                    lr.endWidth = 0.012f;
                    lr.material = Unlit(new Color(0.6f, 0.95f, 1f));
                    lr.startColor = new Color(0.85f, 0.98f, 1f, 1f);
                    lr.endColor = new Color(0.25f, 0.65f, 1f, 0f);
                    Vector3 p = point + Vector3.up * 0.2f;
                    Vector3 side = Vector3.Cross(dir, Vector3.up).normalized;
                    Vector3 up2 = Vector3.Cross(side, dir).normalized;
                    for (int s = 0; s <= segs; s++)
                    {
                        float k = s / (float)segs;
                        Vector3 jitter = (side * Random.Range(-1f, 1f) + up2 * Random.Range(-1f, 1f)) * 0.32f * k;
                        Vector3 pos = p + dir * (k * Random.Range(2.4f, 4.2f) * scale) + jitter;
                        lr.SetPosition(s, pos);
                    }
                    AddTimer(arcGo, Random.Range(0.12f, 0.2f));
                }
            }
        }

        /// <summary>
        /// Кислотный/токсичный всплеск: тёмные глянцевые пятна-брызги на поверхности (неровные, не круг),
        /// разлетающиеся капли, испарение и короткая искра. Используется плевком плевуна и толстяком.
        /// </summary>
        public static void ToxicBurst(Vector3 point, float size = 1f)
        {
            Color acidDark = new Color(0.2f, 0.33f, 0.04f, 0.88f);
            Color acidBright = new Color(0.56f, 0.8f, 0.12f, 0.92f);
            Color vapor = new Color(0.52f, 0.68f, 0.26f, 0.32f);

            Vector3 basePos = point;
            Vector3 normal = Vector3.up;
            if (Physics.Raycast(point + Vector3.up * 0.1f, Vector3.down, out RaycastHit ground, 4f, ~0, QueryTriggerInteraction.Ignore))
            {
                basePos = ground.point;
                normal = ground.normal;
            }

            // 1. Неровные пятна-брызги на поверхности: несколько слоёв разного размера и оттенка.
            int splats = 5;
            for (int i = 0; i < splats; i++)
            {
                Vector2 rnd = Random.insideUnitCircle * 0.55f * size;
                Vector3 tangent = new Vector3(rnd.x, 0f, rnd.y);
                Vector3 pos = basePos + tangent - Vector3.Dot(tangent, normal) * normal + normal * (0.015f + i * 0.004f);
                float s = (i == 0 ? Random.Range(1.1f, 1.6f) : Random.Range(0.35f, 0.9f)) * size;
                Quaternion rot = Quaternion.FromToRotation(Vector3.forward, normal) * Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
                Color c = i % 2 == 0 ? acidDark : Color.Lerp(acidDark, acidBright, Random.Range(0.25f, 0.7f));
                SpawnSprite("splat", false, pos, Vector3.zero, 0f, 0f, s, s * Random.Range(0.95f, 1.08f),
                    Random.Range(4.5f, 7.5f), c, new Color(c.r * 0.6f, c.g * 0.6f, c.b * 0.6f, 0f), 0f, 0f, false, rot);
            }

            // 2. Светящаяся искра в момент попадания (маленькая, не плоский круг).
            SpawnSprite("glow", true, basePos + normal * 0.1f, Vector3.zero, 0f, 0f,
                0.35f * size, 1.5f * size, 0.16f, new Color(0.75f, 1f, 0.3f, 0.9f), new Color(0.45f, 0.8f, 0.1f, 0f));

            // 3. Разлетающиеся капли: спрайты-капли и мелкие глянцевые шарики.
            int drops = 14;
            for (int i = 0; i < drops; i++)
            {
                Vector3 dir = Random.onUnitSphere;
                dir.y = Mathf.Abs(dir.y) * 0.9f + 0.15f;
                dir.Normalize();
                Vector3 vel = dir * Random.Range(1.6f, 5.2f) * size;
                float ds = Random.Range(0.06f, 0.17f) * size;
                SpawnSprite("drop", false, basePos + normal * 0.08f + dir * 0.1f, vel, 0.5f, 11f,
                    ds, ds * 0.55f, Random.Range(0.45f, 0.95f), acidBright, new Color(acidBright.r, acidBright.g, acidBright.b, 0f));

                if (i % 3 == 0)
                {
                    var blob = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    blob.name = "AcidDroplet";
                    Object.Destroy(blob.GetComponent<Collider>());
                    blob.transform.position = basePos + normal * 0.12f + dir * 0.15f;
                    blob.transform.localScale = Vector3.one * Random.Range(0.045f, 0.09f) * size;
                    blob.GetComponent<Renderer>().sharedMaterial = AcidMaterial();
                    var mover = blob.AddComponent<Spark>();
                    mover.velocity = vel * 0.9f + Vector3.up * 1.2f;
                    mover.life = Random.Range(0.5f, 0.9f);
                    mover.size = blob.transform.localScale.x;
                }
            }

            // 4. Испарение: полупрозрачные клочья поднимаются и растворяются.
            int puffs = 7;
            for (int i = 0; i < puffs; i++)
            {
                Vector2 rnd = Random.insideUnitCircle * 0.5f * size;
                Vector3 pos = basePos + new Vector3(rnd.x, Random.Range(0.08f, 0.3f), rnd.y) * size;
                SpawnSprite("puff", false, pos,
                    new Vector3(Random.Range(-0.4f, 0.4f), Random.Range(0.45f, 1.1f), Random.Range(-0.4f, 0.4f)) * size,
                    1.5f, -0.1f, Random.Range(0.3f, 0.5f) * size, Random.Range(1.1f, 1.9f) * size,
                    Random.Range(0.7f, 1.4f), vapor, new Color(vapor.r, vapor.g, vapor.b, 0f),
                    Random.Range(-50f, 50f), 0.18f * size);
            }
        }

        /// <summary>Капля кислотного шлейфа: маленькая тёмно-оливковая капля, падающая по дуге.</summary>
        public static void AcidTrail(Vector3 position, Vector3 velocity, float size = 0.12f)
        {
            Color c = new Color(0.44f, 0.64f, 0.1f, 0.9f);
            SpawnSprite("drop", false, position, velocity, 0.35f, 11f, size, size * 0.35f,
                Random.Range(0.35f, 0.6f), c, new Color(c.r * 0.55f, c.g * 0.55f, c.b * 0.55f, 0f));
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

        public static void Casing(Vector3 position, Vector3 velocity, float radius, float length, Color color, float life = 3.8f)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = "ShellCasing";
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.position = position;
            go.transform.rotation = Random.rotation;
            // Цилиндр Unity имеет высоту 2 и диаметр 1: диаметр = 2*radius, высота = length.
            go.transform.localScale = new Vector3(radius * 2f, length * 0.5f, radius * 2f);
            go.GetComponent<Renderer>().material = Unlit(color);
            var casing = go.AddComponent<ShellCasing>();
            casing.velocity = velocity;
            casing.life = life;
            casing.radius = radius;
            casing.length = length;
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
        private Vector3 startScaleVector = Vector3.one;

        private void Start()
        {
            maxLife = Mathf.Max(0.01f, life);
            startScale = transform.localScale.x;
            startScaleVector = transform.localScale;
        }

        private void Update()
        {
            life -= Time.deltaTime;
            float t = 1f - Mathf.Clamp01(life / maxLife);
            float scale = Mathf.Lerp(startScale, maxScale, 1f - (1f - t) * (1f - t));
            float k = startScale > 0.0001f ? scale / startScale : 1f;
            transform.localScale = startScaleVector * k;
            if (life <= 0f) Destroy(gameObject);
        }
    }

    /// <summary>
    /// Спрайтовый эффект-квад: билборд или фиксированная плоскость (кольцо на земле, пятно на стене),
    /// с движением, сопротивлением среды, гравитацией, турбулентностью, вращением и градиентом цвета.
    /// Цвет и альфа задаются через MaterialPropertyBlock — общий материал не меняется.
    /// </summary>
    public class EffectSprite : MonoBehaviour
    {
        private Vector3 velocity;
        private float drag;
        private float gravity;
        private float startSize;
        private float endSize;
        private float life;
        private float maxLife;
        private Color startColor;
        private Color endColor;
        private float rollSpeed;
        private float turbulence;
        private bool billboard;
        private Quaternion baseRotation;
        private float roll;
        private float seed;

        private MeshRenderer rend;
        private MaterialPropertyBlock mpb;
        private int baseColorId;
        private int colorId;
        private bool hasBaseColor;
        private bool hasColor;

        public void Init(Vector3 vel, float dragCoef, float grav, float sizeFrom, float sizeTo, float duration,
            Color from, Color to, float rollDegPerSec, float turb, bool isBillboard, Quaternion rotation)
        {
            velocity = vel;
            drag = dragCoef;
            gravity = grav;
            startSize = sizeFrom;
            endSize = sizeTo;
            life = Mathf.Max(0.02f, duration);
            maxLife = life;
            startColor = from;
            endColor = to;
            rollSpeed = rollDegPerSec;
            turbulence = turb;
            billboard = isBillboard;
            baseRotation = rotation;
            seed = Random.value * 100f;

            rend = GetComponent<MeshRenderer>();
            mpb = new MaterialPropertyBlock();
            baseColorId = Shader.PropertyToID("_BaseColor");
            colorId = Shader.PropertyToID("_Color");
            hasBaseColor = rend != null && rend.sharedMaterial != null && rend.sharedMaterial.HasProperty(baseColorId);
            hasColor = rend != null && rend.sharedMaterial != null && rend.sharedMaterial.HasProperty(colorId);

            transform.localScale = Vector3.one * startSize;
            if (!billboard) transform.rotation = baseRotation;
            ApplyColor(startColor);
        }

        private void ApplyColor(Color c)
        {
            if (rend == null) return;
            mpb.Clear();
            if (hasBaseColor) mpb.SetColor(baseColorId, c);
            if (hasColor) mpb.SetColor(colorId, c);
            rend.SetPropertyBlock(mpb);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            life -= dt;
            if (life <= 0f)
            {
                Destroy(gameObject);
                return;
            }

            float t = 1f - Mathf.Clamp01(life / maxLife);
            float ease = 1f - (1f - t) * (1f - t);

            // Движение: сопротивление среды, гравитация (отрицательная — подъём вверх), турбулентность.
            velocity *= Mathf.Max(0f, 1f - drag * dt);
            velocity += Vector3.up * (-gravity) * dt;
            Vector3 turb = Vector3.zero;
            if (turbulence > 0.0001f)
            {
                float tt = Time.time * 2.6f + seed;
                turb = new Vector3(Mathf.PerlinNoise(tt, seed) - 0.5f, Mathf.PerlinNoise(seed, tt) - 0.5f,
                    Mathf.PerlinNoise(tt, tt) - 0.5f) * (turbulence * 2f);
            }
            transform.position += (velocity + turb) * dt;

            float size = Mathf.Lerp(startSize, endSize, ease);
            transform.localScale = Vector3.one * Mathf.Max(0.001f, size);

            Color c = Color.Lerp(startColor, endColor, t);
            ApplyColor(c);

            roll += rollSpeed * dt;
            if (billboard)
            {
                Camera cam = Camera.main;
                if (cam != null) transform.rotation = cam.transform.rotation * Quaternion.Euler(0f, 0f, roll);
            }
            else
            {
                transform.rotation = baseRotation * Quaternion.Euler(0f, 0f, roll);
            }
        }
    }

    /// <summary>Плавно угасающий точечный свет (вспышка взрыва).</summary>
    public class LightFade : MonoBehaviour
    {
        public float life = 0.3f;
        public float startIntensity = 10f;

        private float maxLife;
        private Light cachedLight;

        private void Start()
        {
            maxLife = Mathf.Max(0.01f, life);
            cachedLight = GetComponent<Light>();
        }

        private void Update()
        {
            life -= Time.deltaTime;
            float k = Mathf.Clamp01(life / maxLife);
            if (cachedLight != null) cachedLight.intensity = startIntensity * k * k;
        }
    }

    /// <summary>Клуб дыма: всплывает, расширяется и в конце сжимается до нуля.</summary>
    public class SmokePuff : MonoBehaviour
    {
        public Vector3 velocity;
        public float startSize = 1f;
        public float maxSize = 3f;
        public float life = 1.2f;

        private float maxLife;
        private float seed;

        private void Start()
        {
            maxLife = Mathf.Max(0.01f, life);
            seed = Random.value * 10f;
        }

        private void Update()
        {
            life -= Time.deltaTime;
            if (life <= 0f) { Destroy(gameObject); return; }

            float t = 1f - Mathf.Clamp01(life / maxLife);
            // Подъём с затуханием и лёгким турбулентным покачиванием.
            velocity *= 1f - 1.6f * Time.deltaTime;
            Vector3 wobble = new Vector3(Mathf.Sin(Time.time * 2.1f + seed), 0f, Mathf.Cos(Time.time * 1.7f + seed)) * 0.25f;
            transform.position += (velocity + wobble) * Time.deltaTime;

            float grow = Mathf.Lerp(startSize, maxSize, 1f - (1f - t) * (1f - t));
            float shrink = t > 0.72f ? Mathf.Clamp01(1f - (t - 0.72f) / 0.28f) : 1f;
            transform.localScale = Vector3.one * Mathf.Max(0.001f, grow * shrink);
        }
    }

    /// <summary>Стреляная гильза: вылетает из окна выбрасывателя, кувыркается, падает и отскакивает от поверхностей.</summary>
    public class ShellCasing : MonoBehaviour
    {
        public Vector3 velocity;
        public float life = 3.8f;
        public float radius = 0.012f;
        public float length = 0.03f;

        private Vector3 angularVelocity;
        private bool grounded;
        private float settle;

        private void Start()
        {
            angularVelocity = new Vector3(Random.Range(-900f, 900f), Random.Range(-500f, 500f), Random.Range(-700f, 700f));
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            life -= dt;
            if (life <= 0f) { Destroy(gameObject); return; }

            if (!grounded)
            {
                velocity += Vector3.down * 16f * dt;
                Vector3 step = velocity * dt;
                float dist = step.magnitude;
                if (dist > 0.0001f && Physics.Raycast(transform.position, step / dist, out RaycastHit hit, dist + radius, ~0, QueryTriggerInteraction.Ignore))
                {
                    // Отскок с потерей энергии; при слабом ударе гильза ложится на поверхность.
                    Vector3 normal = hit.normal;
                    float vn = Vector3.Dot(velocity, normal);
                    if (vn < 0f)
                    {
                        velocity -= (1f + 0.38f) * vn * normal;
                        velocity *= 0.62f;
                        angularVelocity *= 0.5f;
                    }
                    transform.position = hit.point + normal * (radius + 0.004f);
                    if (velocity.sqrMagnitude < 0.35f)
                    {
                        grounded = true;
                        settle = 0.12f;
                        velocity = Vector3.zero;
                    }
                }
                else
                {
                    transform.position += step;
                }

                transform.Rotate(angularVelocity * dt, Space.Self);
            }
            else
            {
                // Лёгкое покачивание-докатка после падения.
                if (settle > 0f)
                {
                    settle -= dt;
                    transform.Rotate(angularVelocity * dt * Mathf.Clamp01(settle / 0.12f), Space.Self);
                }
            }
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
