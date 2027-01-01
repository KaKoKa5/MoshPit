using UnityEngine;

namespace Core.Data
{
    [System.Serializable]
    public class MusicSectionData
    {
        [field:SerializeField] public string SectionName { get; private set; }
        [field:SerializeField] public float StartTime { get; private set; }
    }
}
