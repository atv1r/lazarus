using System.Collections.Generic;
using UnityEngine;

namespace Lazarus
{
    /// <summary>Кэш материалов: мир строится из примитивов без внешних ассетов.</summary>
    public class MaterialLibrary
    {
        private readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();

        public Material Colored(Color color) => Mat("color", color);

        public Material Grass => Mat("grass", new Color(0.29f, 0.42f, 0.24f));
        public Material Dirt => Mat("dirt", new Color(0.42f, 0.32f, 0.22f));
        public Material Soil => Mat("soil", new Color(0.32f, 0.22f, 0.16f));
        public Material Asphalt => Mat("asphalt", new Color(0.17f, 0.18f, 0.19f));
        public Material Concrete => Mat("concrete", new Color(0.55f, 0.56f, 0.54f));
        public Material Wood => Mat("wood", new Color(0.46f, 0.31f, 0.19f));
        public Material Roof => Mat("roof", new Color(0.31f, 0.16f, 0.15f));
        public Material Glass => Mat("glass", new Color(0.25f, 0.42f, 0.52f), true);
        public Material DarkMetal => Mat("metal", new Color(0.13f, 0.14f, 0.15f));
        public Material Lamp => Mat("lamp", new Color(1f, 0.86f, 0.5f), true);
        public Material Terrain => Mat("terrain", new Color(0.27f, 0.39f, 0.22f));
        public Material Crop => Mat("crop", new Color(0.44f, 0.62f, 0.22f));
        public Material Wheat => Mat("wheat", new Color(0.74f, 0.65f, 0.3f));
        public Material Pumpkin => Mat("pumpkin", new Color(0.85f, 0.42f, 0.12f));
        public Material Bush => Mat("bush", new Color(0.23f, 0.43f, 0.2f));
        public Material Flower => Mat("flower", new Color(0.86f, 0.42f, 0.58f));
        public Material BushFlower => Mat("bushflower", new Color(0.72f, 0.55f, 0.25f));

        public Material GunMetal => Mat("gunmetal", new Color(0.11f, 0.12f, 0.13f));
        public Material GunPolymer => Mat("gunpolymer", new Color(0.2f, 0.21f, 0.22f));
        public Material GunWood => Mat("gunwood", new Color(0.38f, 0.23f, 0.12f));
        public Material GlowCyan => Mat("glowcyan", new Color(0.25f, 0.9f, 1f), true);
        public Material Brass => Mat("brass", new Color(0.82f, 0.64f, 0.25f));

        public Material Canvas => Mat("canvas", new Color(0.55f, 0.5f, 0.35f));
        public Material CanvasDark => Mat("canvasdark", new Color(0.37f, 0.35f, 0.25f));
        public Material Door => Mat("door", new Color(0.42f, 0.27f, 0.14f));
        public Material Brick => Mat("brick", new Color(0.5f, 0.26f, 0.2f));
        public Material FactoryWall => Mat("factorywall", new Color(0.47f, 0.49f, 0.5f));
        public Material FactoryDark => Mat("factorydark", new Color(0.28f, 0.3f, 0.32f));
        public Material RoadMark => Mat("roadmark", new Color(0.85f, 0.83f, 0.72f));
        public Material Smoke => Mat("smoke", new Color(0.62f, 0.62f, 0.62f));
        public Material Sofa => Mat("sofa", new Color(0.3f, 0.35f, 0.45f));
        public Material Rug => Mat("rug", new Color(0.52f, 0.24f, 0.2f));
        public Material LeavesLight => Mat("leaveslight", new Color(0.28f, 0.47f, 0.2f));
        public Material BirchTrunk => Mat("birch", new Color(0.78f, 0.76f, 0.68f));

        public Material GrassBlade(int index)
        {
            // Основание темнее, кончики светлее — трава выглядит объёмной даже без текстур.
            Color[] baseShades =
            {
                new Color(0.11f, 0.22f, 0.08f),
                new Color(0.14f, 0.27f, 0.10f),
                new Color(0.10f, 0.20f, 0.08f),
                new Color(0.16f, 0.29f, 0.11f),
                new Color(0.13f, 0.24f, 0.10f)
            };
            Color[] tipShades =
            {
                new Color(0.40f, 0.56f, 0.21f),
                new Color(0.49f, 0.63f, 0.25f),
                new Color(0.34f, 0.50f, 0.19f),
                new Color(0.55f, 0.67f, 0.29f),
                new Color(0.44f, 0.55f, 0.24f)
            };

            string key = "grassblade" + index;
            if (cache.TryGetValue(key, out var existing) && existing != null) return existing;

            int i = ((index % baseShades.Length) + baseShades.Length) % baseShades.Length;
            Shader shader = Resources.Load<Shader>("LazarusGrass");
            if (shader == null) shader = Shader.Find("Lazarus/Grass");

            Material material;
            if (shader != null)
            {
                material = new Material(shader);
                material.SetColor("_BaseColor", baseShades[i]);
                material.SetColor("_TipColor", tipShades[i]);
                material.SetFloat("_WindStrength", 0.1f + 0.025f * i);
                material.SetFloat("_WindSpeed", 1.35f + 0.12f * i);
            }
            else
            {
                material = Mat("blade" + index, Color.Lerp(baseShades[i], tipShades[i], 0.55f));
                material.SetFloat("_Cull", 0f);
            }

            material.enableInstancing = true;
            cache[key] = material;
            return material;
        }

        public Material TreeTrunk => Mat("trunk", new Color(0.3f, 0.21f, 0.14f));
        public Material Leaves => Mat("leaves", new Color(0.19f, 0.37f, 0.19f));
        public Material ZombieSkin => Mat("skin", new Color(0.48f, 0.62f, 0.36f));
        public Material ZombieCloth => Mat("cloth", new Color(0.26f, 0.28f, 0.33f));
        public Material Blood => Mat("blood", new Color(0.45f, 0.07f, 0.07f));

        public Material ZombieSkinTone(int index)
        {
            Color[] palette =
            {
                new Color(0.37f, 0.45f, 0.28f),
                new Color(0.44f, 0.47f, 0.36f),
                new Color(0.34f, 0.41f, 0.37f),
                new Color(0.48f, 0.48f, 0.33f),
                new Color(0.41f, 0.43f, 0.31f)
            };
            int i = ((index % palette.Length) + palette.Length) % palette.Length;
            return Mat("zskin" + i, palette[i]);
        }

        public Material ZombieSkinShade(int index) => Mat("zskindark" + index, Color.Lerp(ZombieSkinTone(index).color, new Color(0.16f, 0.2f, 0.13f), 0.4f));

        public Material ZombieShirt(int index)
        {
            Color[] palette =
            {
                new Color(0.2f, 0.26f, 0.35f),
                new Color(0.28f, 0.31f, 0.19f),
                new Color(0.34f, 0.15f, 0.14f),
                new Color(0.29f, 0.3f, 0.31f),
                new Color(0.33f, 0.24f, 0.15f),
                new Color(0.2f, 0.3f, 0.3f)
            };
            int i = ((index % palette.Length) + palette.Length) % palette.Length;
            return Mat("zshirt" + i, palette[i]);
        }

        public Material ZombiePants(int index)
        {
            Color[] palette =
            {
                new Color(0.17f, 0.22f, 0.32f),
                new Color(0.13f, 0.13f, 0.15f),
                new Color(0.33f, 0.29f, 0.19f),
                new Color(0.23f, 0.25f, 0.27f)
            };
            int i = ((index % palette.Length) + palette.Length) % palette.Length;
            return Mat("zpants" + i, palette[i]);
        }

        public Material ZombieShoe(int index) => Mat("zshoe" + index, index % 2 == 0 ? new Color(0.07f, 0.065f, 0.06f) : new Color(0.17f, 0.11f, 0.07f));
        public Material ZombieHair(int index) => Mat("zhair" + index, index % 3 == 0 ? new Color(0.08f, 0.065f, 0.05f) : index % 3 == 1 ? new Color(0.05f, 0.05f, 0.055f) : new Color(0.28f, 0.27f, 0.25f));
        public Material ZombieBelt => Mat("zbelt", new Color(0.1f, 0.08f, 0.06f));
        public Material ZombieMouth => Mat("zmouth", new Color(0.045f, 0.02f, 0.02f));
        public Material ZombieWound => Mat("zwound", new Color(0.26f, 0.04f, 0.04f));
        public Material ZombieBone => Mat("zbone", new Color(0.74f, 0.72f, 0.6f));
        public Material ZombieEye => Mat("zeye", new Color(0.82f, 0.64f, 0.2f), true);
        public Material ZombieMuscle => Mat("zmuscle", new Color(0.32f, 0.07f, 0.07f));
        public Material ZombiePus => Mat("zpus", new Color(0.55f, 0.72f, 0.18f), true);
        public Material ZombieAcid => Mat("zacid", new Color(0.62f, 0.85f, 0.18f), true);
        public Material ZombieArmorPlate => Mat("zarmor", new Color(0.16f, 0.18f, 0.2f));
        public Material ZombieArmorTrim => Mat("zarmortrim", new Color(0.36f, 0.34f, 0.29f));

        private static readonly Color[] ZombieFreshSkin =
        {
            new Color(0.52f, 0.55f, 0.5f),
            new Color(0.5f, 0.56f, 0.48f),
            new Color(0.58f, 0.56f, 0.47f),
            new Color(0.48f, 0.52f, 0.46f),
            new Color(0.55f, 0.52f, 0.48f)
        };

        private static readonly Color[] ZombieDecaySkin =
        {
            new Color(0.36f, 0.45f, 0.32f),
            new Color(0.41f, 0.47f, 0.38f),
            new Color(0.33f, 0.42f, 0.36f),
            new Color(0.45f, 0.45f, 0.33f),
            new Color(0.38f, 0.43f, 0.31f)
        };

        private static readonly Color[] ZombieMutantSkin =
        {
            new Color(0.28f, 0.38f, 0.27f),
            new Color(0.35f, 0.3f, 0.38f),
            new Color(0.3f, 0.4f, 0.38f),
            new Color(0.42f, 0.36f, 0.25f),
            new Color(0.32f, 0.28f, 0.32f)
        };

        public Material ZombieSkinForTier(int index, int tier)
        {
            int i = ((index % ZombieFreshSkin.Length) + ZombieFreshSkin.Length) % ZombieFreshSkin.Length;
            tier = Mathf.Clamp(tier, 0, 3);
            Color color;
            if (tier == 0) color = ZombieFreshSkin[i];
            else if (tier == 1) color = Color.Lerp(ZombieFreshSkin[i], ZombieDecaySkin[i], 0.65f);
            else if (tier == 2) color = ZombieDecaySkin[i];
            else color = ZombieMutantSkin[i];
            return Mat("zskin_t" + i + "_" + tier, color);
        }

        public Material ZombieSkinShadeForTier(int index, int tier)
        {
            Color baseColor = ZombieSkinForTier(index, tier).color;
            Color shade = tier >= 3 ? new Color(0.1f, 0.12f, 0.1f) : new Color(0.14f, 0.18f, 0.12f);
            return Mat("zskindark_t" + index + "_" + tier, Color.Lerp(baseColor, shade, 0.42f));
        }

        public Material ZombieShirtForTier(int index, int tier)
        {
            tier = Mathf.Clamp(tier, 0, 3);
            Color c = ZombieShirt(index).color;
            c = Color.Lerp(c, new Color(0.12f, 0.11f, 0.09f), tier * 0.16f);
            return Mat("zshirt_t" + index + "_" + tier, c);
        }

        public Material ZombiePantsForTier(int index, int tier)
        {
            tier = Mathf.Clamp(tier, 0, 3);
            Color c = ZombiePants(index).color;
            c = Color.Lerp(c, new Color(0.1f, 0.09f, 0.08f), tier * 0.16f);
            return Mat("zpants_t" + index + "_" + tier, c);
        }

        public Material Wall(int index)
        {
            Color[] palette =
            {
                new Color(0.72f, 0.68f, 0.58f),
                new Color(0.62f, 0.55f, 0.46f),
                new Color(0.66f, 0.69f, 0.7f),
                new Color(0.5f, 0.56f, 0.62f),
                new Color(0.75f, 0.7f, 0.62f)
            };
            return Mat("wall" + index, palette[index % palette.Length]);
        }

        /// <summary>Прозрачное стекло (окна дома на колёсах): альфа-смешивание, без записи глубины.</summary>
        public Material TransparentGlass(string key, Color tint, float alpha = 0.16f)
        {
            string cacheKey = "glass_" + key + tint + "_" + alpha;
            if (cache.TryGetValue(cacheKey, out var existing) && existing != null) return existing;

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            bool urp = shader != null;
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Diffuse");

            var material = new Material(shader);
            Color color = tint;
            color.a = alpha;
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color")) material.SetColor("_Color", color);
            material.color = color;
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.92f);
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", 0.08f);

            if (urp)
            {
                material.SetFloat("_Surface", 1f);
                material.SetFloat("_Blend", 0f);
                material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
                material.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                material.SetFloat("_SrcBlendAlpha", (float)UnityEngine.Rendering.BlendMode.One);
                material.SetFloat("_DstBlendAlpha", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                material.SetFloat("_ZWrite", 0f);
                material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.DisableKeyword("_ALPHATEST_ON");
                material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                material.SetShaderPassEnabled("ShadowCaster", false);
            }
            else
            {
                material.SetFloat("_Mode", 3f);
                material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                material.SetInt("_ZWrite", 0);
                material.DisableKeyword("_ALPHATEST_ON");
                material.EnableKeyword("_ALPHABLEND_ON");
                material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            }

            material.SetOverrideTag("RenderType", "Transparent");
            material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            cache[cacheKey] = material;
            return material;
        }

        public Material Mat(string key, Color color, bool emissive = false)
        {
            string cacheKey = key + color.ToString() + emissive;
            if (cache.TryGetValue(cacheKey, out var existing)) return existing;

            Shader shader = Shader.Find(emissive ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find(emissive ? "Unlit/Color" : "Standard");
            if (shader == null) shader = Shader.Find("Diffuse");

            var material = new Material(shader);
            material.color = color;
            cache[cacheKey] = material;
            return material;
        }

        /// <summary>Материал со скином: текстура, металличность и гладкость (для URP Lit / Standard).</summary>
        public Material SkinMat(string key, Color color, Texture2D texture, float metallic, float smoothness, bool emissive = false)
        {
            string cacheKey = "skin_" + key + color + metallic + "_" + smoothness + "_" + emissive +
                              (texture != null ? "_" + texture.GetInstanceID() : "");
            if (cache.TryGetValue(cacheKey, out var existing) && existing != null) return existing;

            Shader shader = Shader.Find(emissive ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find(emissive ? "Unlit/Color" : "Standard");
            if (shader == null) shader = Shader.Find("Diffuse");

            var material = new Material(shader);
            material.color = color;
            if (texture != null)
            {
                if (material.HasProperty("_BaseMap")) material.SetTexture("_BaseMap", texture);
                if (material.HasProperty("_MainTex")) material.SetTexture("_MainTex", texture);
            }
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
            else if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", smoothness);
            cache[cacheKey] = material;
            return material;
        }
    }
}
