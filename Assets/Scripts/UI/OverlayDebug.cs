using UnityEngine;
using TMPro;

public class OverlayDebug : MonoBehaviour
{
    private static bool isEnabled = false;
    public static bool IsEnabled
    {
        get
        {
            return isEnabled;
        }

        set
        {
            isEnabled = value;
            text.fontSize = isEnabled ? 8.0f : 0.0f;
        }
    }

    public static bool NoCosts { get; private set; } = false;

    private static GameObject instance;
    private static TextMeshProUGUI text;

    private InputMap inputMap;

    private void Awake()
    {
        instance = this.gameObject;

        text = GetComponentInChildren<TextMeshProUGUI>();
        text.fontSize = isEnabled ? 8.0f : 0.0f;

        inputMap = new InputMap();

        inputMap.Debug.Z.started += (ctx) => NoCosts = !NoCosts;
        inputMap.Misc.ToggleDebug.started += (ctx) => IsEnabled = !IsEnabled;
    }

    private void OnEnable()
    {
        inputMap.Enable();
    }

    private void OnDisable()
    {
        inputMap.Disable();
    }

    private void Update()
    {
        text.fontSize = isEnabled ? 8.0f : 0.0f;
        text.text = $"| DEBUG MODE | {(NoCosts ? "No Costs" : "")}";
    }
}
