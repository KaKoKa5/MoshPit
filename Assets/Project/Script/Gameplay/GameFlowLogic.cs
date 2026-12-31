using Core.GamePhase;
using UnityEngine;

namespace Gameplay
{
    public class GameFlowLogic
    {
        public async Awaitable Run()
        {
            var festivalPhase = new FestivalSetupPhase();
            var result = await festivalPhase.Run();

            if (!result.value)
                return;

            Debug.Log("Next Phase : Combat Setup");
        }
    }
}