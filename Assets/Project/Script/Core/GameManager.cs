using Core.Data;
using Core.GamePhase;
using UnityEngine;
using Utilities;

namespace Core
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private FestivalData[] festivals;
        [SerializeField] private FestivalRuntime festivalRuntime;
        [SerializeField, Min(1)] private int artistsPerFestival = 4;

        private async void Start()
        {
            if (festivals == null || festivals.Length == 0 ||
                festivalRuntime == null || artistsPerFestival <= 0)
            {
                Debug.LogError("Configure the festivals and FestivalRuntime in GameManager");
                return;
            }

            if (!await PhaseFlow.Run<RunSetupPhase>())
                return;

            for (int festival = 0; festival < festivals.Length; festival++)
            {
                Debug.Log($"Festival {festival + 1}/{festivals.Length}");

                try
                {
                    if (!await PhaseFlow.Run(new FestivalSetupPhase(festivals[festival], artistsPerFestival)))
                        return;

                    for (int artist = 0; artist < artistsPerFestival; artist++)
                    {
                        Debug.Log($"Artist {artist + 1}/{artistsPerFestival}");

                        var setup = new SetupCombatPhase(
                            festivalRuntime.CurrentFestival,
                            festivalRuntime.SelectedArtists[artist],
                            festivalRuntime.SelectedMusics[artist],
                            artist);

                        if (!await PhaseFlow.Run(setup))
                            return;

                        if (!await PhaseFlow.Run(new CombatPhase(setup.Combat)))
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
                finally
                {
                    festivalRuntime.EndFestival();
                }
            }

            await PhaseFlow.Run<VictoryPhase>();
        }
    }
}
