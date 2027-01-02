using System;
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
        [SerializeField] private PlayerSettingsData playerSettings;
        [SerializeField] private ShopSettingsData shopSettings;

        public event Action<bool> RunFinished;
        public PlayerRuntime Player { get; private set; }
        [SerializeField, Min(1)] private int artistsPerFestival = 4;

        private async void Start()
        {
            if (festivals == null || festivals.Length == 0 ||
                festivalRuntime == null || shopSettings == null || artistsPerFestival <= 0)
            {
                Debug.LogError("Configure festivals, FestivalRuntime and ShopSettings in GameManager");
                return;
            }

            if (!await PhaseFlow.Run<RunSetupPhase>())
                return;

            var player = new PlayerRuntime(playerSettings);
            Player = player;
            var shop = new ShopRuntime(player, shopSettings);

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

                        if (!await PhaseFlow.Run(new CombatPhase(setup.Combat, player)))
                        {
                            await PhaseFlow.Run<GameOverPhase>();
                            RunFinished?.Invoke(false);
                            return;
                        }

                        if (!await PhaseFlow.Run<ResultPhase>())
                            return;

                        if (artist + 1 == artistsPerFestival)
                            continue;

                        if (!await PhaseFlow.Run(new ShopSetupPhase(shop)))
                            return;

                        if (!await PhaseFlow.Run(new ShopPhase(shop)))
                            return;
                    }

                    if (!await PhaseFlow.Run<FestivalEndPhase>())
                        return;

                    player.Refill();
                }
                finally
                {
                    festivalRuntime.EndFestival();
                }
            }

            if (await PhaseFlow.Run<VictoryPhase>())
                RunFinished?.Invoke(true);
        }
    }
}
