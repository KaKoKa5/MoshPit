using Core.Utilities;
using UnityEngine;

namespace Core.Data
{
    [CreateAssetMenu ( menuName = "Difficulty Data" )]
    public class DifficultyData : ScriptableObject
    {
        [field:SerializeField] public TypeOfEnum.DifficultyType DifficultyType{ get; private set;}
        [field:SerializeField] public int EnnemyCount{ get; private set;}
        [field:SerializeField] public int EnnemyHealth{ get; private set;}
        [field:SerializeField] public int EnnemyDammage{ get; private set;}
        [field:SerializeField] public float NoteSpeed{ get; private set;}
        

    }
}