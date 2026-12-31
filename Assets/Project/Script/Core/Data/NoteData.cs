using Core.Utilities;
using UnityEngine;
using Utilities;

namespace Core.Data
{
    [CreateAssetMenu(menuName = "Note Data")]
    public class NoteData : ScriptableObject
    {
        [field:SerializeField] public Vector2 Position { get; private set;}
        [field:SerializeField] public TypeOfEnum.NoteType Type { get; private set;}
    }
}