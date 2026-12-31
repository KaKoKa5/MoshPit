using UnityEngine;

namespace Core.Data
{
    [CreateAssetMenu (menuName = "EnnemyData")]
    public class EnnemyData:ScriptableObject
    {
        [field: SerializeField] public string Name { get; private set; }
        [field: SerializeField] public GameObject EnnemyVisuel { get; private set; }
        [field: SerializeField] public RuntimeAnimatorController Animator { get; private set; }
    }
}