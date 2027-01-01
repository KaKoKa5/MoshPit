using System.Collections.Generic;
using UnityEngine;

namespace Core.Data
{
    [CreateAssetMenu(menuName = "Music Data")]
    public class MusicData  : ScriptableObject
    {
        [field:SerializeField] public string MusicName { get; private set; }
        [field:SerializeField] public AudioClip Clip { get; private set; }
        [field:SerializeField] public float BPM { get; private set; }
        [field:SerializeField] public List<MusicSectionData> SectionData { get; private set; } = new();
        [field:SerializeField] public List<NoteGroupData>  NoteGroupData { get; private set; } = new();

        public void ReplaceBeatmap(List<NoteGroupData> groups)
        {
            NoteGroupData = groups ?? new List<NoteGroupData>();
        }
    }
}
