using UnityEngine;

namespace Core.Data
{
    [System.Serializable]
    public class NoteGroupData
    {
       [field:SerializeField] public float Time { get; private set;}
       [field:SerializeField] public NoteData[] Notes { get; private set;}
    }
}
