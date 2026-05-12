using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PolygonCollider2D))]
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class Boulder : MonoBehaviour
{
    [SerializeField] private uint nMinSides = 8;
    [SerializeField] private uint nMaxSides = 24;

    [SerializeField] private Vector2 sizeMin = new (0.6f, 0.6f);
    [SerializeField] private Vector2 sizeMax = new (2.4f, 2.4f);

    [SerializeField] private Material material;
    private MaterialPropertyBlock block;

    private Mesh mesh;
    private new PolygonCollider2D collider;

    private MeshFilter filter;
    private new MeshRenderer renderer;

    private static readonly int bIdSeed = Shader.PropertyToID("_Seed");
    private static readonly int bIdOffset = Shader.PropertyToID("_Offset");

    private void Awake()
    {
        mesh = new Mesh();
        collider = GetComponent<PolygonCollider2D>();

        filter = GetComponent<MeshFilter>();
        filter.mesh = mesh;

        renderer = GetComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        
        block = new MaterialPropertyBlock();
    }

    public void Generate()
    {
        int nSides = (int)Random.Range(nMinSides, nMaxSides);

        List<Vector2> points = AlgoPavelPolygon.Generate(nSides, sizeMin, sizeMax);
        UpdateComponents(points);
    }

    public void Split(Vector2 contactPoint, Vector3 direction)
    {
        // TODO
    }

    private void UpdateComponents(List<Vector2> points)
    {
        // Update mesh

        mesh.Clear();

        Vector3[] vertices = new Vector3[points.Count];
        for (int i = 0; i < points.Count; i++)
        {
            Vector2 point = points[i];
            vertices[i] = (Vector3)point;
        }

        int[] indices = new int[points.Count * 3];
        for (int iIn = 1, iOut = 0; iIn < points.Count - 1; iIn++, iOut += 3)
        {
            indices[iOut] = 0;
            indices[iOut + 1] = iIn;
            indices[iOut + 2] = iIn + 1;
        }

        mesh.vertices = vertices;
        mesh.triangles = indices;

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        // Update collider
        collider.SetPath(0, points.ToArray());

        // Update shader
        renderer.GetPropertyBlock(block);

        Vector2 seed = points[0];

        if (seed.x < 0.0f) seed.x *= -1.0f;
        if (seed.y < 0.0f) seed.y *= -1.0f;
        
        if (seed.x < 0.01f) seed.x += 0.01f;
        if (seed.y < 0.01f) seed.y += 0.01f;
        
        block.SetVector(bIdSeed, seed);
        block.SetVector(bIdOffset, Vector2.zero);

        renderer.SetPropertyBlock(block);
    }
}
