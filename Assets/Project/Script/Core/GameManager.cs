using Core.Data;
using Core.GamePhase;
using UnityEngine;
using Utilities;

namespace Core
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private FestivalData[] festivals;
        
        [SerializeField, Min(1)] private int festivalCount = 3;
        [SerializeField, Min(1)] private int artistsPerFestival = 4;

        private async void Start()
        {
            if (!await PhaseFlow.Run<RunSetupPhase>())
                return;

            for (int festival = 0; festival < festivals.Length; festival++)
            {
                Debug.Log($"Festival {festival + 1}/{festivalCount}");

                if (!await PhaseFlow.Run<FestivalSetupPhase>())
                    return;

                for (int artist = 0; artist < artistsPerFestival; artist++)
                {
                    Debug.Log($"Artist {artist + 1}/{artistsPerFestival}");

                    if (!await PhaseFlow.Run<SetupCombatPhase>())
                        return;

                    if (!await PhaseFlow.Run<CombatPhase>())
                    {
                        await PhaseFlow.Run<GameOverPhase>();
                        return;
                    }

                    if (!await PhaseFlow.Run<ResultPhase>())
                        return;

                    if (artist + 1 == artistsPerFestival)
                        continue;

                    if (!await PhaseFlow.Run<ShopSetupPhase>())
                        return;

                    if (!await PhaseFlow.Run<ShopPhase>())
                        return;
                }

                if (!await PhaseFlow.Run<FestivalEndPhase>())
                    return;
            }

            await PhaseFlow.Run<VictoryPhase>();
        }
    }
}
