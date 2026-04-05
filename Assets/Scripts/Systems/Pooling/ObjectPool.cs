using System.Collections.Generic;
using UnityEngine;

namespace Systems.Pooling
{
    /// <summary>
    /// Pre-instantiates and manages a pool of GameObjects for efficient runtime reuse.
    /// </summary>
    public class ObjectPool : MonoBehaviour
    {
        [SerializeField] private GameObject prefab;
        [SerializeField] private int initialSize = 10;

        private List<GameObject> pool = new List<GameObject>();

        /// <summary>Returns the total number of instances currently managed by the pool.</summary>
        public int PoolSize => pool.Count;

        private void Awake()
        {
            for (int i = 0; i < initialSize; i++)
            {
                CreateInstance();
            }
        }

        /// <summary>
        /// Returns an available (inactive) instance from the pool.
        /// If none is available, a new instance is instantiated and added to the pool.
        /// </summary>
        public GameObject GetObject()
        {
            foreach (var obj in pool)
            {
                if (!obj.activeSelf)
                {
                    obj.SetActive(true);
                    return obj;
                }
            }

            // No inactive instance found — grow the pool
            var newObj = CreateInstance();
            newObj.SetActive(true);
            return newObj;
        }

        /// <summary>
        /// Returns a GameObject to the pool by deactivating it.
        /// Logs a warning if the object does not belong to this pool.
        /// </summary>
        public void ReturnObject(GameObject obj)
        {
            var pooled = obj != null ? obj.GetComponent<PooledObject>() : null;
            if (pooled == null || pooled.OwnerPool != this)
            {
                Debug.LogWarning($"[ObjectPool] ReturnObject called with a GameObject that does not belong to this pool: {obj}");
                return;
            }

            obj.SetActive(false);
        }

        private GameObject CreateInstance()
        {
            var instance = Instantiate(prefab);
            var pooled = instance.AddComponent<PooledObject>();
            pooled.OwnerPool = this;
            instance.SetActive(false);
            pool.Add(instance);
            return instance;
        }
    }
}
