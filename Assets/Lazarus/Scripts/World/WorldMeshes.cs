using System.Collections.Generic;
using UnityEngine;

namespace Lazarus
{
    /// <summary>Небольшие процедурные меши: конусы для ёлок и треугольные фронтоны крыш.</summary>
    public static class WorldMeshes
    {
        private static Mesh unitCone;
        private static Mesh unitGable;

        public static Mesh UnitCone
        {
            get
            {
                if (unitCone == null) unitCone = CreateCone(10);
                return unitCone;
            }
        }

        public static Mesh UnitGable
        {
            get
            {
                if (unitGable == null) unitGable = CreateGable();
                return unitGable;
            }
        }

        private static Mesh CreateCone(int sides)
        {
            var vertices = new List<Vector3> { new Vector3(0f, 1f, 0f) };
            for (int i = 0; i < sides; i++)
            {
                float angle = i * Mathf.PI * 2f / sides;
                vertices.Add(new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)));
            }
            int baseCenter = vertices.Count;
            vertices.Add(Vector3.zero);

            var triangles = new List<int>();
            for (int i = 0; i < sides; i++)
            {
                int current = 1 + i;
                int next = 1 + (i + 1) % sides;
                triangles.Add(0); triangles.Add(next); triangles.Add(current);
                triangles.Add(baseCenter); triangles.Add(current); triangles.Add(next);
            }

            var mesh = new Mesh { name = "UnitCone" };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        // Треугольная призма: толщина 1 по X, ширина 1 по Z, высота 1 по Y (основание на y=0).
        private static Mesh CreateGable()
        {
            var v = new List<Vector3>
            {
                new Vector3(-0.5f, 0f, -0.5f), // A 0
                new Vector3(-0.5f, 0f, 0.5f),  // B 1
                new Vector3(-0.5f, 1f, 0f),    // C 2
                new Vector3(0.5f, 0f, -0.5f),  // D 3
                new Vector3(0.5f, 0f, 0.5f),   // E 4
                new Vector3(0.5f, 1f, 0f)      // F 5
            };
            var t = new List<int>
            {
                0, 1, 2,       // -X
                3, 5, 4,       // +X
                0, 5, 3, 0, 2, 5, // -Z скат
                1, 4, 5, 1, 5, 2  // +Z скат
            };

            var mesh = new Mesh { name = "UnitGable" };
            mesh.SetVertices(v);
            mesh.SetTriangles(t, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        public static GameObject Cone(string name, Vector3 localPosition, float radius, float height,
            Material material, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = new Vector3(radius, height, radius);
            go.AddComponent<MeshFilter>().sharedMesh = UnitCone;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            return go;
        }

        /// <summary>Треугольный фронтон: thickness по X, rise по Y, width по Z. Конёк направлен вдоль X.</summary>
        public static GameObject Gable(string name, Transform parent, Vector3 localPosition, float thickness,
            float rise, float width, Material material, float yaw = 0f)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            go.transform.localScale = new Vector3(thickness, rise, width);
            go.AddComponent<MeshFilter>().sharedMesh = UnitGable;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            return go;
        }
    }
}
