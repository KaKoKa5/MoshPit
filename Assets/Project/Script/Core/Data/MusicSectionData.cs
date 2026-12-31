using UnityEngine;

namespace Core.Data
{
    [CreateAssetMenu(menuName = "Section Data")]
    public class MusicSectionData : ScriptableObject
    {
        [field:SerializeField] public string SectionName { get; private set; }
        [field:SerializeField] public float StartTime { get; private set; }
    }
}