using System.Collections.Generic;
using UnityEngine;

public class BuilderBoulder : MonoBehaviour
{
    [SerializeField] private uint nMinSides = 8;
    [SerializeField] private uint nMaxSides = 24;

    [SerializeField] private float minSize = 0.6f;
    [SerializeField] private float maxSize = 2.4f;

    private Mesh mesh;
    private new PolygonCollider2D collider;

    private MeshFilter filter;
    private new MeshRenderer renderer;

    [SerializeField] private Material material;

    private void Awake()
    {
        mesh = new Mesh();
        collider = GetComponent<PolygonCollider2D>();

        filter = GetComponent<MeshFilter>();
        filter.mesh = mesh;

        renderer = GetComponent<MeshRenderer>();
        renderer.sharedMaterial = material;

        int nSides = (int)Random.Range(nMinSides, nMaxSides);

        List<Vector2> points = GeneratePoints(nSides);

        FormMesh(points);
        FormCollider(points);
    }

    private void FormMesh(List<Vector2> points)
    {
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
    }

    private void FormCollider(List<Vector2> points)
    {
        collider.SetPath(0, points.ToArray());
    }

    private List<Vector2> GeneratePoints(int nSides)
    {
        List<float> valuesX = new(nSides);
        List<float> valuesY = new(nSides);

        for (int i = 0; i < nSides; i++)
        {
            float mag = Mathf.Lerp(minSize, maxSize, Random.value);
            valuesX.Add((Random.value - 0.5f) * mag);

            mag = Mathf.Lerp(minSize, maxSize, Random.value);
            valuesY.Add((Random.value - 0.5f) * mag);
        }

        valuesX.Sort();
        valuesY.Sort();

        List<float> relX = new(nSides);
        List<float> relY = new(nSides);

        Vector2 min = new(valuesX[         0], valuesY[         0]);
        Vector2 max = new(valuesX[nSides - 1], valuesY[nSides - 1]);

        float prevLeft = min.x;
        float prevRight = max.x;

        float prevBtm = min.y;
        float prevTop = max.y;

        for (int i = 0; i < nSides; i++)
        {
            float x = valuesX[i];
            float y = valuesY[i];

            bool compareFromMin = Random.value < 0.5f;

            relX.Add(compareFromMin ? x - prevLeft : prevRight - x);

            if (compareFromMin) prevLeft = x;
            else prevRight = x;

            compareFromMin = Random.value < 0.5f;

            relY.Add(compareFromMin ? y - prevBtm : prevTop - y);

            if (compareFromMin) prevBtm = y;
            else prevTop = y;
        }

        ShuffleList.Shuffle(relY);

        List<Vector2> relPointsSorted = new(nSides);
        for (int i = 0; i < nSides; i++)
        {
            float x = relX[i];
            float y = relY[i];

            relPointsSorted.Add(new Vector2(x, y));
        }

        relPointsSorted.Sort((a, b) => Mathf.Atan2(a.y, a.x).CompareTo(Mathf.Atan2(b.y, b.x)));

        List<Vector2> points = new(nSides);

        Vector2 pointsMin = Vector2.positiveInfinity;
        Vector2 pointCurr = Vector2.zero;

        for (int i = 0; i < nSides; i++)
        {
            Vector2 relPoint = relPointsSorted[i];

            points.Add(pointCurr);

            pointCurr += relPoint;
            pointsMin = Vector2.Min(pointCurr, pointsMin);
        }

        Vector2 translation = new(
            Random.Range(-3.0f, 3.0f),
            Random.Range(-3.0f, 3.0f)
        );

        Vector2 offset = min - pointsMin;
        for (int i = 0; i < nSides; i++) points[i] += offset + translation;

        return points;
    }
}
