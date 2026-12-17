using System.Collections.Generic;
using UnityEngine;

namespace Lazarus
{
    /// <summary>
    /// Тропинка как единая плавная лента: изгиб Безье, живая неровная ширина,
    /// приподнятая середина и следование рельефу. Никаких кубов и разрывов.
    /// </summary>
    public static class PathMesh
    {
        public static GameObject Create(Transform parent, Vector3 from, Vector3 to, float width, Material material,
            int seed, System.Func<float, float, float> groundHeight, float bend = 0f, int samples = 10)
        {
            Vector3 flatDelta = new Vector3(to.x - from.x, 0f, to.z - from.z);
            float length = flatDelta.magnitude;
            if (length < 0.4f) return null;

            Vector3 dir = flatDelta / length;
            Vector3 side = new Vector3(dir.z, 0f, -dir.x);
            Vector3 p0 = new Vector3(from.x, 0f, from.z);
            Vector3 p2 = new Vector3(to.x, 0f, to.z);
            Vector3 control = (p0 + p2) * 0.5f + side * bend;

            int count = Mathf.Max(4, samples);
            var vertices = new List<Vector3>();
            var uv = new List<Vector2>();
            var triangles = new List<int>();
            float seedOffset = (seed % 97) * 0.37f;

            for (int i = 0; i <= count; i++)
            {
                float t = (float)i / count;
                float it = 1f - t;
                Vector3 center = it * it * p0 + 2f * it * t * control + t * t * p2;

                Vector3 tangent = (2f * it * (control - p0) + 2f * t * (p2 - control));
                tangent.y = 0f;
                if (tangent.sqrMagnitude < 0.0001f) tangent = dir;
                tangent.Normalize();
                Vector3 right = new Vector3(tangent.z, 0f, -tangent.x);

                // Ширина «дышит» по длине, концы чуть заужены, чтобы тропинка естественно вписывалась.
                float noise = Mathf.PerlinNoise(t * 4.5f + seedOffset, seedOffset * 0.7f);
                float taper = Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI);
                float widthFactor = 0.8f + 0.34f * noise + 0.12f * taper;
                float half = width * 0.5f * widthFactor;

                // Лёгкое петляние краёв.
                float wobble = (Mathf.PerlinNoise(seedOffset + 11.3f, t * 3.1f) - 0.5f) * width * 0.28f;
                Vector3 mid = center + right * wobble;

                Vector3 leftPoint = mid - right * half;
                Vector3 rightPoint = mid + right * half;
                leftPoint.y = groundHeight(leftPoint.x, leftPoint.z) + 0.035f;
                rightPoint.y = groundHeight(rightPoint.x, rightPoint.z) + 0.035f;
                Vector3 centerPoint = mid;
                centerPoint.y = groundHeight(mid.x, mid.z) + 0.06f;

                vertices.Add(leftPoint);
                vertices.Add(centerPoint);
                vertices.Add(rightPoint);
                uv.Add(new Vector2(0f, t * length * 0.25f));
                uv.Add(new Vector2(0.5f, t * length * 0.25f));
                uv.Add(new Vector2(1f, t * length * 0.25f));
            }

            for (int i = 0; i < count; i++)
            {
                int cur = i * 3;
                int next = cur + 3;
                // Левая полоса.
                triangles.Add(cur); triangles.Add(next); triangles.Add(next + 1);
                triangles.Add(cur); triangles.Add(next + 1); triangles.Add(cur + 1);
                // Правая полоса.
                triangles.Add(cur + 1); triangles.Add(next + 1); triangles.Add(next + 2);
                triangles.Add(cur + 1); triangles.Add(next + 2); triangles.Add(cur + 2);
            }

            var mesh = new Mesh { name = "PathRibbon" };
            mesh.SetVertices(vertices);
            mesh.SetUVs(0, uv);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            var go = new GameObject("Dirt path");
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = true;
            return go;
        }
    }
}
