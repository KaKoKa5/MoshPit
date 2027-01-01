using Core.Utilities;
using UnityEngine;

namespace Core.Data
{
    [System.Serializable]
    public class NoteData
    {
        [field: SerializeField] public Vector2 Position { get; private set; }
        [field: SerializeField] public TypeOfEnum.NoteType Type { get; private set; }

        public NoteData(Vector2 position, TypeOfEnum.NoteType type)
        {
            Position = new Vector2(Mathf.Clamp01(position.x), Mathf.Clamp01(position.y));
            Type = type;
        }
    }
}
