using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay
{
    [CreateAssetMenu(menuName = "Gameplay/Menu Data")]
    public class MenuData : ScriptableObject
    {
        [Header("Menu Data")]
        [field:SerializeField] public Sprite TitleVisuel { get;private set; }
        [field:SerializeField] public Sprite BackgroundVisuel { get;private set; }
        [field:SerializeField] public Sprite BouttonVisuel { get;private set; }
        [field:SerializeField] public string GameScene { get; private set; }
    }
}
