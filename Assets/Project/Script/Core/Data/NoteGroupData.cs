using System;
using UnityEngine;

namespace Core.Data
{
    [Serializable]
    public class NoteGroupData
    {
        [field: SerializeField] public float Time { get; private set; }
        [field: SerializeField] public NoteData[] Notes { get; private set; }

        public NoteGroupData(float time, NoteData[] notes)
        {
            Time = Mathf.Max(0, time);
            Notes = notes ?? Array.Empty<NoteData>();
        }
    }
}
