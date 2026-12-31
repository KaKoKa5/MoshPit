using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay
{
    public class MenuVisual : MonoBehaviour
    {
        [SerializeField] private MenuData menuData;

        [SerializeField] private Image titleVisual;
        [SerializeField] private Image backgroundVisual;

        [SerializeField] private List<Button> allButtons;

        private void Start()
        {
            SetupVisuals();
        }

        private void SetupVisuals()
        {
            titleVisual.sprite = menuData.TitleVisuel;
            backgroundVisual.sprite = menuData.BackgroundVisuel;

            foreach (Button button in allButtons)
            {
                button.image.sprite = menuData.BouttonVisuel;
            }
        }
    }
}