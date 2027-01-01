using System;
using System.Collections.Generic;
using Core.Data;
using Helteix.Tools.Phases.Listeners;
using UnityEngine;

namespace Core.GamePhase
{
    public class FestivalRuntime : MonoPhaseListener<FestivalSetupPhase>
    {
        private FestivalSetupLogic logic;
        private FestivalData data;
        private FestivalSetupPhase currentPhase;

        public FestivalData CurrentFestival => data;
        public IReadOnlyList<ArtistData> SelectedArtists =>
            logic == null ? Array.Empty<ArtistData>() : logic.SelectedArtists;
        public IReadOnlyList<MusicData> SelectedMusics =>
            logic == null ? Array.Empty<MusicData>() : logic.SelectedMusics;

        public event Action<FestivalData> OnFestivalBegin;
        public event Action<FestivalData> OnFestivalEnd;

        protected override void OnPhaseBegin(FestivalSetupPhase phase)
        {
            base.OnPhaseBegin(phase);
            currentPhase = phase;
            data = phase.Festival;
            logic = new FestivalSetupLogic(data);

            if (!logic.SetupFestival(phase.ArtistCount))
            {
                currentPhase = null;
                data = null;
                logic = null;
                phase.SetResult(false);
                return;
            }

            Debug.Log($"Festival: {data.NameOfFestival}");
            for (int i = 0; i < SelectedArtists.Count; i++)
            {
                Debug.Log($"{i + 1}. {SelectedArtists[i].Name} - {SelectedMusics[i].MusicName}");
            }

            OnFestivalBegin?.Invoke(data);
        }

        public void Continue()
        {
            var phase = currentPhase;
            if (phase == null)
                return;

            currentPhase = null;
            phase.SetResult(true);
        }

        protected override void OnPhaseEnd(FestivalSetupPhase phase)
        {
            base.OnPhaseEnd(phase);
            currentPhase = null;
            Debug.Log("Festival Setup Finished");
        }

        public void EndFestival()
        {
            if (data == null)
                return;

            OnFestivalEnd?.Invoke(data);
            data = null;
            logic = null;
        }
    }
}
