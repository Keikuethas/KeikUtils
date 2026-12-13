using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace KeikUtils
{
    // Registry to auto-reset all singletons when in editor
    internal static class SingletonRegistry
    {
        public static readonly List<Action> ResetActions = [];
    }

    public abstract class ScriptableObjectSingleton<T> : ScriptableObject
        where T : ScriptableObjectSingleton<T>
    {
        private static T _instance;
        private static string _cachedPath;
        private static AsyncOperationHandle<T> _handle;

        public static bool HasInstance => _instance != null;

        public static T Instance
        {
            get
            {
                if (_instance == null)
                    throw new InvalidOperationException(
                        $"[{typeof(T).Name}] Instance referenced before InitializeAsync() call. " +
                        $"Call await {typeof(T).Name}.InitializeAsync() in the app entry point.");
                return _instance;
            }
        }

        // Called once for every type T
        static ScriptableObjectSingleton()
        {
            SingletonRegistry.ResetActions.Add(ResetSingleton);
        }

        public static async Task InitializeAsync()
        {
            if (_instance != null) return;

            string path = GetResourcePath();
            var op = Addressables.LoadAssetAsync<T>(path);
            await op.Task;

            if (op.Result == null)
            {
                Debug.LogError(
                    $"[{typeof(T).Name}] Asset not found in path: '{path}'. " +
                    $"Check Addressables settings or path in the attribute [ScriptableSingletonPath].");
                return;
            }

            _handle = op;
            _instance = op.Result;
        }

        private static string GetResourcePath()
        {
            if (_cachedPath != null) return _cachedPath;

            var attr = typeof(T).GetCustomAttribute<ScriptableSingletonPathAttribute>(inherit: false);
            _cachedPath = attr?.Path ?? $"Config/{typeof(T).Name}";
            return _cachedPath;
        }

        public static void ResetSingleton()
        {
            if (_handle.IsValid())
                Addressables.Release(_handle);

            _instance = null;
            _cachedPath = null;
            _handle = default;
        }
    }
}