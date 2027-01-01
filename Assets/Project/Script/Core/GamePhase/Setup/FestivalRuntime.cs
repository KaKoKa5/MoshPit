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
        [SerializeField] private FestivalData data;
        private FestivalSetupPhase currentPhase;
        
        public FestivalData CurrentFestival => data;

        public IReadOnlyList<ArtistData> SelectedArtists 
            => logic.SelectedArtists;

        public IReadOnlyList<MusicData> SelectedMusics 
            => logic.SelectedMusics;
        
        public event Action<FestivalData> OnFestivalBegin;
        public event Action<FestivalData> OnFestivalEnd;

        private void Awake()
        {
            logic = new FestivalSetupLogic(data);
        }
        protected override void OnPhaseBegin(FestivalSetupPhase phase)
        {
            base.OnPhaseBegin(phase);
            currentPhase = phase;

            if (!logic.SetupFestival(4))
            {
                currentPhase = null;
                phase.SetResult(false);
                return;
            }
            OnFestivalBegin?.Invoke(data);
            Debug.Log("Festival Setup Started");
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
    }
}