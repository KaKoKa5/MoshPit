using Core.Utilities;
using UnityEngine;

namespace Core.Data
{
    [System.Serializable]
    public class NoteData
    {
        [field:SerializeField] public Vector2 Position { get; private set;}
        [field:SerializeField] public TypeOfEnum.NoteType Type { get; private set;}
    }
}
