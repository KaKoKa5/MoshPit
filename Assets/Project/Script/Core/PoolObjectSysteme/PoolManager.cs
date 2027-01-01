using System;
using UnityEngine;

namespace Core.PoolObjectSysteme
{
    public class PoolManager : MonoBehaviour
    {
        public void Prewarm(GameObject prefab, int count = 64)
        {
            PrefabPool.Prewarm(prefab, count);
        }

        public GameObject Spawn(GameObject prefab, Transform parent, Action<GameObject> setup = null)
        {
            return PrefabPool.Get(prefab, parent, setup);
        }

        public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation,
            Transform parent = null, Action<GameObject> setup = null)
        {
            return PrefabPool.Get(prefab, position, rotation, parent, setup);
        }

        public void Release(GameObject instance)
        {
            PrefabPool.Release(instance);
        }
    }
}
