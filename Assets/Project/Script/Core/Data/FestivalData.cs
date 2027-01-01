using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Core.Data
{
    [CreateAssetMenu(menuName = "Festival Data")]
    public class FestivalData : ScriptableObject
    {
        [field:SerializeField] public string NameOfFestival {get; private set;}
        [field:SerializeField] public Image FestivalImageBG {get; private set;}
        [field:SerializeField] public Sprite PublicVisuel {get; private set;}
        
        [field:SerializeField] public DifficultyData DifficultyOfTheFestival {get; private set;}
        [field:SerializeField] public List<ArtistData> FestivalArtists {get; private set;}
        [field:SerializeField] public List<EnnemyData> EnnemyDatas {get; private set;}
    }
}