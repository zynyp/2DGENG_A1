using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PolygonCollider2D))]
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(Rigidbody2D))]
public class Boulder : MonoBehaviour
{
    [SerializeField] private uint nMinSides = 12;
    [SerializeField] private uint nMaxSides = 36;

    [SerializeField] private Vector2 sizeMin = new (0.6f, 0.6f);
    [SerializeField] private Vector2 sizeMax = new (2.4f, 2.4f);

    [SerializeField] private Material material;
    private MaterialPropertyBlock block;

    private Mesh mesh;
    private new PolygonCollider2D collider;

    private MeshFilter filter;
    private new MeshRenderer renderer;

    private Rigidbody2D body;

    private static readonly int bIdSeed = Shader.PropertyToID("_Seed");
    private Vector2 seed;

    private List<Vector2> points;

    [SerializeField] private float areaMin = 0.01f;
    
    public Vector2 Center
    {
        get
        {
            return mesh.bounds.center;
        }

        private set
        {}
    }

    private void Awake()
    {
        mesh = new Mesh();
        collider = GetComponent<PolygonCollider2D>();

        filter = GetComponent<MeshFilter>();
        filter.mesh = mesh;

        renderer = GetComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        
        block = new MaterialPropertyBlock();

        body = GetComponent<Rigidbody2D>();
    }

    public void Generate()
    {
        int nSides = (int)Random.Range(nMinSides, nMaxSides);
        points = Algorithms.PolygonPavelValtr(nSides, sizeMin, sizeMax);

        seed = new Vector2(Random.Range(1.0f, 10.0f), Random.Range(1.0f, 10.0f));

        UpdateComponents();
        UpdateShader();
    }

    public void Split(Vector2 contactPoint, Vector3 direction)
    {
        contactPoint = transform.InverseTransformPoint(contactPoint);
        direction = transform.InverseTransformDirection(direction);

        List<Vector2> pointsA = new();
        List<Vector2> pointsB = new();

        Vector2 normal = new Vector2(-direction.y, direction.x).normalized;

        int nSides = points.Count;
        for (int i = 0; i < nSides; i++)
        {
            Vector2 pCurr = points[i];
            Vector2 pNext = points[(i + 1) % nSides];

            bool isCurrForA = Vector2.Dot(pCurr - contactPoint, normal) >= 0;
            bool isNextForB = Vector2.Dot(pNext - contactPoint, normal) >= 0;

            if (isCurrForA) pointsA.Add(pCurr);
            else pointsB.Add(pCurr);

            // current and next points are not along the same side - will get split.
            if (isCurrForA != isNextForB)
            {
                Vector2 pIntersection = ComputeIntersectionPoint(pCurr, pNext, contactPoint, direction);

                pointsA.Add(pIntersection);
                pointsB.Add(pIntersection);
            }
        }

        float areaA = 0.0f;
        if (pointsA.Count >= 3)
        {
            int nPoints = pointsA.Count;

            Vector2 center = Vector2.zero;

            foreach (Vector2 point in pointsA) center += point;
            center /= nPoints;

            List<Vector2> pointsCopy = new(nPoints);
            for (int i = 0; i < nPoints; i++) pointsCopy.Add(pointsA[i] - center);

            for (int i = 0, j = 1; i < nPoints; i++)
            {
                Vector2 pointCurr = pointsCopy[i];
                Vector2 pointNext = pointsCopy[j];

                areaA += VectorUtils.Cross(pointCurr, pointNext);

                j++;
                if (j >= nPoints) j = 0;
            }

            areaA = Mathf.Abs(areaA) / 2.0f;
        }

        float areaB = 0.0f;
        if (pointsB.Count >= 3)
        {
            int nPoints = pointsB.Count;

            Vector2 center = Vector2.zero;

            foreach (Vector2 point in pointsB) center += point;
            center /= nPoints;

            List<Vector2> pointsCopy = new(nPoints);
            for (int i = 0; i < nPoints; i++) pointsCopy.Add(pointsB[i] - center);

            for (int i = 0, j = 1; i < nPoints; i++)
            {
                Vector2 pointCurr = pointsCopy[i];
                Vector2 pointNext = pointsCopy[j];

                areaB += VectorUtils.Cross(pointCurr, pointNext);

                j++;
                if (j >= nPoints) j = 0;
            }

            areaB = Mathf.Abs(areaB) / 2.0f;
        }

        bool isBigEnoughA = areaA >= areaMin;
        if (isBigEnoughA)
        {
            GameObject objA = Instantiate(this.gameObject, transform.parent);
            if (objA.TryGetComponent<Boulder>(out Boulder bA))
            {
                bA.points = pointsA;
                bA.seed = seed;

                bA.UpdateComponents();
                bA.UpdateShader();
            }

            objA.transform.position = transform.position;

            if (objA.TryGetComponent<Rigidbody2D>(out Rigidbody2D bodyA))
            {
                bodyA.linearVelocity = body.linearVelocity;
                bodyA.angularVelocity = body.angularVelocity;
            }

            objA.SetActive(true);
        }

        bool isBigEnoughB = areaB >= areaMin;
        if (isBigEnoughB)
        {
            GameObject objB = Instantiate(this.gameObject, transform.parent);

            if (objB.TryGetComponent<Boulder>(out Boulder bB))
            {
                bB.points = pointsB;
                bB.seed = seed;

                bB.UpdateComponents();
                bB.UpdateShader();
            }

            objB.transform.position = transform.position;

            if (objB.TryGetComponent<Rigidbody2D>(out Rigidbody2D bodyB))
            {
                bodyB.linearVelocity = body.linearVelocity;
                bodyB.angularVelocity = body.angularVelocity;
            }

            objB.SetActive(true);
        }

        Destroy(this.gameObject);
    }

    private void UpdateComponents()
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
    }

    private void UpdateShader()
    {
        renderer.GetPropertyBlock(block);

        if (seed.x < 0.0f) seed.x *= -1.0f;
        if (seed.y < 0.0f) seed.y *= -1.0f;

        if (seed.x < 0.01f) seed.x += 0.01f;
        if (seed.y < 0.01f) seed.y += 0.01f;

        block.SetVector(bIdSeed, seed);

        renderer.SetPropertyBlock(block);
    }

    private Vector2 ComputeIntersectionPoint(Vector2 segA, Vector2 segB, Vector2 point, Vector3 direction)
    {
        Vector2 r = segB - segA;
        Vector2 s = (Vector2)direction;

        float rxs = VectorUtils.Cross(r, s);

        if (Mathf.Abs(rxs) < Mathf.Epsilon) return segA;

        float t = Mathf.Clamp(VectorUtils.Cross(point - segA, s) / rxs, 0.0f, 1.0f);

        return segA + t * r;
    }
}
