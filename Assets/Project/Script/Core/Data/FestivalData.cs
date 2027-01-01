using System.Collections.Generic;
using UnityEngine;

namespace Core.Data
{
    [CreateAssetMenu(menuName = "Festival Data")]
    public class FestivalData : ScriptableObject
    {
        [field:SerializeField] public string NameOfFestival {get; private set;}
        [field:SerializeField] public Sprite FestivalImageBG {get; private set;}
        [field:SerializeField] public Sprite PublicVisuel {get; private set;}
        
        [field:SerializeField] public DifficultyData DifficultyOfTheFestival {get; private set;}
        [field:SerializeField] public List<ArtistData> FestivalArtists {get; private set;}
        [field:SerializeField] public List<EnnemyData> EnnemyDatas {get; private set;}
    }
}
