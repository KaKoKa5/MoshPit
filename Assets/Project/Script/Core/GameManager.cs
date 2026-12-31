using Core.GamePhase;
using Helteix.Tools.Phases;
using UnityEngine;
using Utilities;

namespace Core
{
    public class GameManager : MonoBehaviour
    {
        private async void Awake()
        {
            PhaseFlow.Run<RunSetupPhase>(StartFestival);
        }

        private async Awaitable StartFestival()
        {
            PhaseFlow.Run<FestivalSetupPhase>(SetupCombat);
        }

        private async Awaitable SetupCombat()
        {
            PhaseFlow.Run<SetupCombatPhase>(StartCombat);
        }
        
        private async Awaitable StartCombat()
        {
            PhaseFlow.Run<CombatPhase>(Result);
        }

        private async Awaitable Result()
        {
            PhaseFlow.Run<ResultPhase>(ShopSetupPhase);
        }

        private async Awaitable ShopSetupPhase()
        {
            PhaseFlow.Run<ShopSetupPhase>(ShopPhase);
        }

        private async Awaitable ShopPhase()
        {
            PhaseFlow.Run<ShopPhase>().
        }
    }
}