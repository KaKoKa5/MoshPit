using Core.GamePhase;
using Helteix.Tools.Phases;
using UnityEngine;

namespace Core
{
    public class GameManager : MonoBehaviour
    {
        private async void Awake()
        {
            var wasSetup = new FestivalSetupPhase();
            var completed = await wasSetup.Run();
            if (completed)
            {}

        }
    }
}