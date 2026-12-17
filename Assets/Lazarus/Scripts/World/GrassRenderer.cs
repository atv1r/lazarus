using System.Collections.Generic;
using UnityEngine;

namespace Lazarus
{
    /// <summary>
    /// Инстансированная трава: каждый пучок — шесть изогнутых заострённых лезвий,
    /// а не плоские таблички. Тысячи пучков рисуются пачками без отдельных GameObject,
    /// сгруппированы по чанкам и отсекаются по дистанции, чтобы не тратить кадры на дальний план.
    /// </summary>
    public class GrassRenderer : MonoBehaviour
    {
        private class Batch
        {
            public Matrix4x4[] Matrices;
            public Material Material;
            public Vector3 Center;
            public float Radius;
        }

        private const int MaxInstances = 1023;
        private const float DrawDistance = 140f;

        private Mesh tuftMesh;
        private readonly List<Batch> batches = new List<Batch>();
        private readonly Dictionary<long, List<Matrix4x4>[]> chunks = new Dictionary<long, List<Matrix4x4>[]>();
        private float chunkSize = 48f;

        public int TuftCount { get; private set; }
        public int BatchCount => batches.Count;

        private static long ChunkKey(int cx, int cz)
        {
            return ((long)(cx + 4096) << 32) ^ (uint)(cz + 4096);
        }

        /// <summary>Начать накопление пучков. Каждый Add попадает в свой чанк и оттенок.</summary>
        public void Begin(float chunkSizeMeters)
        {
            chunkSize = Mathf.Max(8f, chunkSizeMeters);
            chunks.Clear();
            batches.Clear();
            TuftCount = 0;
        }

        public void Add(int shade, Matrix4x4 matrix)
        {
            int cx = Mathf.FloorToInt(matrix.m03 / chunkSize);
            int cz = Mathf.FloorToInt(matrix.m23 / chunkSize);
            long key = ChunkKey(cx, cz);
            if (!chunks.TryGetValue(key, out var shades))
            {
                shades = new List<Matrix4x4>[ShadeCount];
                for (int i = 0; i < ShadeCount; i++) shades[i] = new List<Matrix4x4>();
                chunks[key] = shades;
            }
            shades[shade].Add(matrix);
        }

        private const int ShadeCount = 5;

        /// <summary>Собрать пачки матриц из накопленных чанков.</summary>
        public void End(MaterialLibrary library)
        {
            tuftMesh = CreateTuftMesh();
            batches.Clear();
            TuftCount = 0;

            foreach (var pair in chunks)
            {
                var shades = pair.Value;
                // Центр чанка восстанавливаем из ключа.
                int cx = (int)(pair.Key >> 32) - 4096;
                int cz = (int)(pair.Key & 0xffffffff) - 4096;
                Vector3 center = new Vector3((cx + 0.5f) * chunkSize, 4f, (cz + 0.5f) * chunkSize);
                float radius = chunkSize * 0.72f + 16f;

                for (int shade = 0; shade < shades.Length; shade++)
                {
                    var source = shades[shade];
                    if (source.Count == 0) continue;

                    Material material = library.GrassBlade(shade);
                    int offset = 0;
                    while (offset < source.Count)
                    {
                        int count = Mathf.Min(MaxInstances, source.Count - offset);
                        var matrices = new Matrix4x4[count];
                        source.CopyTo(offset, matrices, 0, count);
                        batches.Add(new Batch { Matrices = matrices, Material = material, Center = center, Radius = radius });
                        offset += count;
                        TuftCount += count;
                    }
                }
            }
        }

        private void Update()
        {
            if (tuftMesh == null || batches.Count == 0) return;
            Camera cam = Camera.main;
            if (cam == null) return;

            Vector3 cameraPos = cam.transform.position;
            float limit = DrawDistance;
            for (int i = 0; i < batches.Count; i++)
            {
                Batch batch = batches[i];
                float reach = limit + batch.Radius;
                if ((cameraPos - batch.Center).sqrMagnitude > reach * reach) continue;
                Graphics.DrawMeshInstanced(tuftMesh, 0, batch.Material, batch.Matrices, batch.Matrices.Length);
            }
        }

        private static Mesh CreateTuftMesh()
        {
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var triangles = new List<int>();

            // Семь лезвий: густой объёмный пучок, который хорошо читается с любой стороны.
            const int bladeCount = 7;

            for (int b = 0; b < bladeCount; b++)
            {
                // Золотое сечение разносит лезвия по кругу, чтобы пучок был объёмным.
                float angle = b * 2.399963f + 0.6f;
                Vector3 outward = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                float radius = b == 0 ? 0.03f : 0.10f + 0.045f * (b % 3);
                Vector3 root = outward * radius;

                Vector3 side = Vector3.Cross(Vector3.up, outward);
                if (side.sqrMagnitude < 0.001f) side = Vector3.right;
                side.Normalize();

                float height = 0.66f + 0.10f * ((b * 7) % 5);
                float baseWidth = 0.095f + 0.02f * (b % 3);
                float midWidth = baseWidth * 0.62f;
                float lean = 0.26f + 0.08f * (b % 4);

                Vector3 midCenter = root + Vector3.up * (height * 0.55f) + outward * (lean * 0.38f);
                Vector3 tip = root + Vector3.up * height + outward * lean;

                Vector3 baseLeft = root - side * (baseWidth * 0.5f);
                Vector3 baseRight = root + side * (baseWidth * 0.5f);
                Vector3 midLeft = midCenter - side * (midWidth * 0.5f);
                Vector3 midRight = midCenter + side * (midWidth * 0.5f);

                int i0 = vertices.Count;
                vertices.Add(baseLeft);
                vertices.Add(baseRight);
                vertices.Add(midLeft);
                vertices.Add(midRight);
                vertices.Add(tip);

                for (int n = 0; n < 5; n++) normals.Add(Vector3.up);

                triangles.Add(i0);
                triangles.Add(i0 + 1);
                triangles.Add(i0 + 3);
                triangles.Add(i0);
                triangles.Add(i0 + 3);
                triangles.Add(i0 + 2);
                triangles.Add(i0 + 2);
                triangles.Add(i0 + 3);
                triangles.Add(i0 + 4);
            }

            var mesh = new Mesh { name = "GrassTuft" };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetTriangles(triangles, 0);

            // Огромные границы: инстансированные пачки не должны отсекаться, когда камера смотрит в сторону.
            mesh.bounds = new Bounds(Vector3.zero, new Vector3(4000f, 120f, 4000f));
            return mesh;
        }
    }
}
