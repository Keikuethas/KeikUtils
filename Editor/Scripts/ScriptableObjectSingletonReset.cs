using KeikUtils;

public static class ScriptableObjectSingletonReset
{
#if UNITY_EDITOR
    [UnityEditor.InitializeOnEnterPlayMode]
    private static void OnEnterPlayMode(UnityEditor.EnterPlayModeOptions options)
    {
        foreach (var action in SingletonRegistry.ResetActions)
            action.Invoke();
    }
#endif
}