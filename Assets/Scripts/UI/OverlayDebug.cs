using System;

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
    public static bool ShowBombRings { get; private set; } = false;

    private static TextMeshProUGUI text;

    public static Action aOnZPressed;
    public static Action aOnXPressed;
    public static Action aOnCPressed;
    public static Action aOnVPressed;

    private InputMap inputMap;

    private void Awake()
    {
        text = GetComponentInChildren<TextMeshProUGUI>();
        text.fontSize = isEnabled ? 8.0f : 0.0f;

        inputMap = new InputMap();

        inputMap.Debug.Z.started += (ctx) => 
        {
            if (IsEnabled) aOnZPressed.Invoke();
        };

        inputMap.Debug.X.started += (ctx) => 
        {
            if (IsEnabled) aOnXPressed.Invoke();
        };

        inputMap.Debug.C.started += (ctx) => 
        {
            if (IsEnabled) aOnCPressed.Invoke();
        };

        inputMap.Debug.V.started += (ctx) =>
        {
            if (IsEnabled) aOnVPressed.Invoke();
        };

        inputMap.Misc.ToggleDebug.started += (ctx) => IsEnabled = !IsEnabled;
    }

    private void OnEnable()
    {
        inputMap.Enable();

        aOnZPressed += ToggleNoCosts;
        aOnXPressed += ToggleBombRings;
    }

    private void OnDisable()
    {
        aOnXPressed -= ToggleBombRings;
        aOnZPressed -= ToggleNoCosts;

        inputMap.Disable();
    }

    private void Update()
    {
        text.fontSize = isEnabled ? 8.0f : 0.0f;
        text.text = $"DEBUG MODE{(NoCosts ? "\nNo Costs" : "")}{(ShowBombRings ? "\nShow Bomb Rings" : "")}";
    }

    private void ToggleNoCosts()
    {
        NoCosts = !NoCosts;
    }

    private void ToggleBombRings()
    {
        ShowBombRings = !ShowBombRings;
    }
}
