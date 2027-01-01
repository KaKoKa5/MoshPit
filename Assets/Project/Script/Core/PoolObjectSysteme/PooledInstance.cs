using UnityEngine;

namespace Core.PoolObjectSysteme
{
    [DisallowMultipleComponent]
    public class PooledInstance : MonoBehaviour
    {
        public GameObject Source { get; internal set; }
        public bool IsRented { get; internal set; }
    }
}
