using System.Collections.Generic;
using UnityEngine;

namespace Core.Data
{
    [CreateAssetMenu(menuName = "Artist Data")]
    public class ArtistData : ScriptableObject
    {
        [field:SerializeField] public string Name { get; private set;}
        [field: SerializeField] public Sprite Logo { get; private set;}
        [field: SerializeField] public List<MusicData> artistPlayList { get; private set;}
    }
}