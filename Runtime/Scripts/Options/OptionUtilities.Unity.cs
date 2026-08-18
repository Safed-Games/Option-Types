#if UNITY_2022_1_OR_NEWER
using System;
using UnityEngine;

namespace SafedGames.UnionTypes.Options
{
    public static partial class OptionUtilities
    {
        public static Option<GameObject> FindGameObject(string name) =>
            Option<GameObject>.AutoOption(GameObject.Find(name));

        public static Option<GameObject> FindGameObjectWithTag(string tag)
        {
            try
            {
                return Option<GameObject>.AutoOption(GameObject.FindGameObjectWithTag(tag));
            }
            catch (UnityException e)
            {
                Debug.LogError(e.Message);
                return None<GameObject>.Object;
            }
        }

        public static Option<GameObject[]> FindGameObjectsWithTag(string tag)
        {
            try
            {
                return Option<GameObject[]>.AutoOption(GameObject.FindGameObjectsWithTag(tag));
            }
            catch (Exception e)
            {
                Debug.LogError(e.Message);
                return None<GameObject[]>.Object;
            }
        }

        public static Option<Camera> FindMainCamera() =>
            Option<Camera>.AutoOption(Camera.main);

        public static Option<T> FindComponent<T>(this GameObject target) where T : Component =>
            target.TryGetComponent<T>(out var found) ? Some<T>.Of(found) : None<T>.Object;

        public static Option<T> FindComponent<T>(this Component target) where T : Component =>
            target.gameObject.FindComponent<T>();
    }
}
#endif
