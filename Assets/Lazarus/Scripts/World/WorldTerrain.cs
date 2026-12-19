using UnityEngine;
using UnityEngine.Rendering;

namespace Lazarus
{
    /// <summary>
    /// Рельефный меш-террейн: кварталы застройки, поля, заводы, дороги, лагерь и лесные избушки
    /// стоят на ровных площадках, а лесные кварталы и окраины покрыты холмами до 10–11 м.
    /// </summary>
    public class WorldTerrain : MonoBehaviour
    {
        /// <summary>Маркер именно меш-террейна: по нему RV и зомби отличают рельеф от коллайдеров зданий.</summary>
        public class TerrainSurface : MonoBehaviour { }

        public float MaxHeight { get; private set; }
        public float WorldSize { get; private set; }

        private int resolution;
        private float[,] heights;

        public void Build(float worldSize, int res, float maxHeight)
        {
            WorldSize = worldSize;
            resolution = res;
            MaxHeight = maxHeight;

            float cell = worldSize / res;
            int side = res + 1;
            heights = new float[side, side];

            var vertices = new Vector3[side * side];
            var uvs = new Vector2[side * side];
            float half = worldSize * 0.5f;

            for (int iz = 0; iz < side; iz++)
            {
                for (int ix = 0; ix < side; ix++)
                {
                    float wx = -half + ix * cell;
                    float wz = -half + iz * cell;
                    float y = ComputeHeight(wx, wz);
                    heights[ix, iz] = y;
                    vertices[iz * side + ix] = new Vector3(ix * cell, y, iz * cell);
                    uvs[iz * side + ix] = new Vector2((float)ix / res, (float)iz / res);
                }
            }

            var triangles = new int[res * res * 6];
            int t = 0;
            for (int iz = 0; iz < res; iz++)
            {
                for (int ix = 0; ix < res; ix++)
                {
                    int i0 = iz * side + ix;
                    int i1 = i0 + 1;
                    int i2 = i0 + side;
                    int i3 = i2 + 1;
                    triangles[t++] = i0; triangles[t++] = i2; triangles[t++] = i1;
                    triangles[t++] = i1; triangles[t++] = i2; triangles[t++] = i3;
                }
            }

            var mesh = new Mesh { name = "Lazarus Terrain" };
            mesh.indexFormat = IndexFormat.UInt32;
            mesh.vertices = vertices;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            var go = new GameObject("Terrain");
            go.transform.SetParent(transform, false);
            go.transform.position = new Vector3(-half, 0f, -half);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = Game.Materials.Terrain;
            go.AddComponent<MeshCollider>().sharedMesh = mesh;
            go.AddComponent<TerrainSurface>();
            go.isStatic = true;
        }

        public float GetHeight(float worldX, float worldZ)
        {
            if (heights == null) return 0f;

            float half = WorldSize * 0.5f;
            float fx = Mathf.Clamp((worldX + half) / WorldSize * resolution, 0f, resolution - 0.001f);
            float fz = Mathf.Clamp((worldZ + half) / WorldSize * resolution, 0f, resolution - 0.001f);
            int ix = (int)fx;
            int iz = (int)fz;
            float tx = fx - ix;
            float tz = fz - iz;

            float h00 = heights[ix, iz];
            float h10 = heights[ix + 1, iz];
            float h01 = heights[ix, iz + 1];
            float h11 = heights[ix + 1, iz + 1];
            return Mathf.Lerp(Mathf.Lerp(h00, h10, tx), Mathf.Lerp(h01, h11, tx), tz);
        }

        private static float Smooth(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }

        private float ComputeHeight(float wx, float wz)
        {
            float n1 = Mathf.PerlinNoise(wx * 0.0042f + 57.3f, wz * 0.0042f + 13.7f);
            float n2 = Mathf.PerlinNoise(wx * 0.0115f + 191.1f, wz * 0.0115f + 77.7f);
            float n3 = Mathf.PerlinNoise(wx * 0.029f + 9.1f, wz * 0.029f + 31.4f);
            float ridge = 1f - Mathf.Abs(n1 * 2f - 1f);

            float relief = Mathf.Clamp01(n1 * 0.5f + n2 * 0.22f + ridge * 0.2f + n3 * 0.08f);
            relief = Smooth(relief);
            float baseH = relief * MaxHeight;

            float h;
            if (WorldLayout.InGrid(wx, wz))
            {
                int gx = Mathf.Clamp(Mathf.FloorToInt((wx + 240f) / WorldLayout.BlockSize), -3, 2);
                int gz = Mathf.Clamp(Mathf.FloorToInt((wz + 240f) / WorldLayout.BlockSize), -3, 2);
                BlockKind kind = WorldLayout.KindOf(gx, gz);

                if (kind == BlockKind.Forest)
                {
                    Vector3 center = WorldLayout.BlockCenter(gx, gz);
                    float edge = 40f - Mathf.Max(Mathf.Abs(wx - center.x), Mathf.Abs(wz - center.z));
                    float factor = Smooth(edge / 13f);
                    h = baseH * factor;
                }
                else
                {
                    h = 0f; // застройка, поля, заводы и ориентиры стоят на ровных участках
                }
            }
            else
            {
                float outside = Mathf.Max(Mathf.Abs(wx), Mathf.Abs(wz)) - 240f;
                h = baseH * Smooth(outside / 22f);
            }

            if (h > 0f)
            {
                // Поляна лагеря.
                float campDist = Vector2.Distance(new Vector2(wx, wz), new Vector2(WorldLayout.Camp.x, WorldLayout.Camp.z));
                if (campDist < 34f)
                    h *= Smooth((campDist - 25f) / 9f);

                // Поляны лесных избушек.
                for (int i = 0; i < WorldLayout.CabinSites.Length; i++)
                {
                    Vector3 site = WorldLayout.CabinSites[i];
                    float dist = Vector2.Distance(new Vector2(wx, wz), new Vector2(site.x, site.z));
                    if (dist < 19f) h *= Smooth((dist - 11f) / 8f);
                }

                // Тропинка от лагеря к дороге.
                float pathDist = WorldLayout.DistanceToSegment(wx, wz, WorldLayout.CampPathStart, WorldLayout.CampPathEnd);
                if (pathDist < 8.5f) h *= Smooth((pathDist - 4.5f) / 4f);
            }

            // Коридоры всех дорог всегда ровные.
            foreach (float line in WorldLayout.RoadLines)
            {
                if (Mathf.Abs(wx - line) < 9.5f || Mathf.Abs(wz - line) < 9.5f) return 0f;
            }

            return Mathf.Max(0f, h);
        }
    }
}
