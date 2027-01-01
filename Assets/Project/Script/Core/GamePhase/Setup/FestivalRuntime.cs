using System;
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
        
        public event Action OnFestivalBegin;
        public event Action OnFestivalEnd;

        private void Awake()
        {
            logic = new FestivalSetupLogic(data);
        }
        protected override void OnPhaseBegin(FestivalSetupPhase phase)
        {
            base.OnPhaseBegin(phase);
            logic.SetupFestival();
            currentPhase = phase;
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