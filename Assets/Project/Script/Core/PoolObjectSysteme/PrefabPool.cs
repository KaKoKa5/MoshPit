using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Core.PoolObjectSysteme
{
    public static class PrefabPool
    {
        private const int MaxSize = 1640;
        private static readonly Dictionary<GameObject, ObjectPool<GameObject>> Pools = new();

        private static Transform poolRoot;
        private static int poolSceneHandle = -1;

        public static void Prewarm(GameObject prefab, int count)
        {
            var pool = GetPool(prefab);
            count = Mathf.Clamp(count, 0, MaxSize);

            if (pool.CountInactive >= count)
                return;

            var temp = new List<GameObject>(count);
            for (int i = 0; i < count; i++)
                temp.Add(GetValid(pool));

            foreach (var instance in temp)
                pool.Release(instance);
        }

        // UI: set the parent and configure the note before OnEnable.
        public static GameObject Get(GameObject prefab, Transform parent, Action<GameObject> setup = null)
        {
            var instance = Prepare(prefab, parent);
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.identity;
            return Activate(instance, setup);
        }

        // World space: enemies, particles, etc.
        public static GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation,
            Transform parent = null, Action<GameObject> setup = null)
        {
            var instance = Prepare(prefab, parent);
            instance.transform.SetPositionAndRotation(position, rotation);
            return Activate(instance, setup);
        }

        private static GameObject Prepare(GameObject prefab, Transform parent)
        {
            var instance = GetValid(GetPool(prefab));
            instance.transform.SetParent(parent, false);
            instance.transform.localScale = prefab.transform.localScale;
            instance.GetComponent<PooledInstance>().IsRented = true;
            return instance;
        }

        private static GameObject Activate(GameObject instance, Action<GameObject> setup)
        {
            try
            {
                setup?.Invoke(instance);
                instance.SetActive(true);
                return instance;
            }
            catch
            {
                Release(instance);
                throw;
            }
        }

        private static GameObject GetValid(ObjectPool<GameObject> pool)
        {
            GameObject instance;
            do
            {
                instance = pool.Get();
            }
            while (instance == null);

            return instance;
        }

        private static Transform GetRoot()
        {
            if (poolRoot != null)
                return poolRoot;

            // MOSHPIT uses a single gameplay scene. The inactive root keeps
            // prewarmed UI objects disabled until a caller configures them.
            var root = new GameObject("[PrefabPool]");
            root.SetActive(false);
            poolRoot = root.transform;
            poolSceneHandle = root.scene.handle;
            return poolRoot;
        }

        private static ObjectPool<GameObject> GetPool(GameObject prefab)
        {
            if (prefab == null)
                throw new ArgumentNullException(nameof(prefab));

            if (Pools.TryGetValue(prefab, out var pool))
                return pool;

            pool = new ObjectPool<GameObject>(
                createFunc: () =>
                {
                    var instance = Object.Instantiate(prefab, GetRoot(), false);
                    instance.SetActive(false);

                    if (!instance.TryGetComponent(out PooledInstance pooled))
                        pooled = instance.AddComponent<PooledInstance>();

                    pooled.Source = prefab;
                    pooled.IsRented = false;
                    return instance;
                },
                actionOnRelease: instance =>
                {
                    instance.SetActive(false);
                    instance.transform.SetParent(GetRoot(), false);
                },
                actionOnDestroy: instance =>
                {
                    if (instance != null)
                        Object.Destroy(instance);
                },
                collectionCheck: true,
                defaultCapacity: 8,
                maxSize: MaxSize);

            Pools.Add(prefab, pool);
            return pool;
        }

        public static void Release(GameObject instance)
        {
            if (instance == null ||
                !instance.TryGetComponent(out PooledInstance pooled) ||
                !pooled.IsRented ||
                pooled.Source == null ||
                !Pools.TryGetValue(pooled.Source, out var pool))
                return;

            // Mark it returned before disabling it, preventing a second release.
            pooled.IsRented = false;
            pool.Release(instance);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Init()
        {
            Pools.Clear();
            poolRoot = null;
            poolSceneHandle = -1;

            SceneManager.sceneUnloaded -= OnSceneUnloaded;
            SceneManager.sceneUnloaded += OnSceneUnloaded;
        }

        private static void OnSceneUnloaded(Scene scene)
        {
            if (scene.handle != poolSceneHandle)
                return;

            // Unity destroys the scene's root and its pooled objects.
            Pools.Clear();
            poolRoot = null;
            poolSceneHandle = -1;
        }
    }
}
