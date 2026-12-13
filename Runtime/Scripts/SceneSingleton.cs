using UnityEngine;

namespace KeikUtils
{
    public abstract class SceneSingleton<T> where T : MonoBehaviour
    {
        private static T instance;
        private static readonly string singletonName = typeof(T).Name;

        protected static T CreateInstance()
        {
            GameObject gameObject = new(singletonName);
            return gameObject.AddComponent<T>();
        }

        public static T Value
        {
            get
            {
                if (instance == null)
                    instance = CreateInstance();

                return instance;
            }
        }
    }
}
