using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class MaterialRing : MonoBehaviour
{
    private new MeshRenderer renderer;
    private MaterialPropertyBlock block;

    public float padding = 0.0f;
    public float thickness = 0.05f;
    
    public Color color = Color.white;
    
    public float angStartDeg = 0.0f;
    public float angEndDeg = 360.0f;
    
    public float scale = 1.0f;
    public Vector2 offset = Vector2.zero;

    public float angOffsetDeg = 0.0f;

    private readonly static int fIdPadding = Shader.PropertyToID("_Padding");
    private readonly static int fIdThickness = Shader.PropertyToID("_Thickness");

    private readonly static int cIdColor = Shader.PropertyToID("_Color");

    private readonly static int fIdAngStartDeg = Shader.PropertyToID("_AngStartDeg");
    private readonly static int fIdAngEndDeg = Shader.PropertyToID("_AngEndDeg");

    private readonly static int fIdScale = Shader.PropertyToID("_Scale");
    private readonly static int v2IdOffset = Shader.PropertyToID("_Offset");

    private readonly static int fIdAngOffsetDeg = Shader.PropertyToID("_AngOffsetDeg");

    private void Awake()
    {
        renderer = GetComponent<MeshRenderer>();
        block = new();
    }

    private void Start()
    {
        Update();
    }

    public void Update()
    {
        renderer.GetPropertyBlock(block);

        block.SetFloat(fIdPadding, padding);
        block.SetFloat(fIdThickness, thickness);

        block.SetColor(cIdColor, color);

        block.SetFloat(fIdAngStartDeg, angStartDeg);
        block.SetFloat(fIdAngEndDeg, angEndDeg);

        block.SetFloat(fIdScale, scale * Mathf.Max(transform.localScale.x, transform.localScale.y));
        block.SetVector(v2IdOffset, offset + (Vector2)transform.position);

        block.SetFloat(fIdAngOffsetDeg, angOffsetDeg + transform.rotation.eulerAngles.z);

        renderer.SetPropertyBlock(block);
    }
}
