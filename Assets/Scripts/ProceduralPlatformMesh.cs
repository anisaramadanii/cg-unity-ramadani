using UnityEngine;
using System.Collections.Generic;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class ProceduralPlatformMesh : MonoBehaviour
{
    public float radius = 0.8f;
    public float height = 0.2f;

    void OnEnable()
    {
        GenerateMesh();
    }

    void GenerateMesh()
    {
        Mesh mesh = new Mesh();
        mesh.name = "Hexagonal Platform";

        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();
        List<Vector2> uvs = new List<Vector2>();

        vertices.Add(new Vector3(0, height, 0));
        vertices.Add(Vector3.zero);

        uvs.Add(new Vector2(0.5f, 0.5f));
        uvs.Add(new Vector2(0.5f, 0.5f));

        for (int i = 0; i < 6; i++)
        {
            float angle = i * Mathf.PI / 3f;

            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;

            vertices.Add(new Vector3(x, height, z));
            vertices.Add(new Vector3(x, 0, z));

            Vector2 uv = new Vector2(
                x / (2 * radius) + 0.5f,
                z / (2 * radius) + 0.5f);

            uvs.Add(uv);
            uvs.Add(uv);
        }

        for (int i = 0; i < 6; i++)
        {
            int next = (i + 1) % 6;

            int top = 2 + i * 2;
            int bottom = top + 1;

            int nextTop = 2 + next * 2;
            int nextBottom = nextTop + 1;

            triangles.AddRange(new int[]
            {
                0, nextTop, top,
                1, bottom, nextBottom,
                top, nextTop, bottom,
                nextTop, nextBottom, bottom
            });
        }

        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.uv = uvs.ToArray();

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().sharedMesh = mesh;
    }
}
