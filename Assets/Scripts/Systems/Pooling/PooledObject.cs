using UnityEngine;

namespace Systems.Pooling
{
    /// <summary>
    /// Helper component attached to each pooled instance to track ownership.
    /// Allows ObjectPool to verify a GameObject belongs to it before returning.
    /// </summary>
    public class PooledObject : MonoBehaviour
    {
        public ObjectPool OwnerPool { get; set; }
    }
}
