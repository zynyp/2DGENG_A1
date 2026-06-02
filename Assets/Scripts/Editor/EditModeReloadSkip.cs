#if UNITY_EDITOR

using UnityEditor;
using UnityEditor.Compilation;

[InitializeOnLoad]
public static class EditModeReloadSkip
{
    private static bool needsReload;

    static EditModeReloadSkip()
    {
        CompilationPipeline.compilationStarted += OnCompilationStarted;
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;

        needsReload = true;
    }

    private static void OnCompilationStarted(object _)
    {
        EditorApplication.LockReloadAssemblies();
        needsReload = true;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (!needsReload) return;
        needsReload = false;

        if (state != PlayModeStateChange.ExitingEditMode) return;
        
        EditorApplication.UnlockReloadAssemblies();
        AssetDatabase.Refresh();
    }
}

#endif
