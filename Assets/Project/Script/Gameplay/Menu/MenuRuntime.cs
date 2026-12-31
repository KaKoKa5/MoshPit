using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Gameplay
{
    public class MenuRuntime  : MonoBehaviour
    {
        public MenuData menuData;
        
        public CanvasGroup CanvasOptionGroup { get; private set; }
        
        public event Action StartGame;
        public event Action ExitGame;
        public event Action OptionsMenu;
        
        public void StartButton()
        {
            SceneManager.LoadScene(menuData.GameScene);
            StartGame?.Invoke();
        }

        public void OptionsButton()
        {
            OptionsMenu?.Invoke();
        }

        public void ExitButton()
        {
            Application.Quit();
            ExitGame?.Invoke();
        }
    }
}
