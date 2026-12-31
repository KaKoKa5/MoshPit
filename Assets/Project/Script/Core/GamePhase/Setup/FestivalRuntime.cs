using Helteix.Tools.Phases.Listeners;
using UnityEngine;

namespace Core.GamePhase
{
    public class FestivalRuntime : MonoPhaseListener<FestivalSetupPhase>
    {
        private FestivalSetupPhase currentPhase;

        protected override void OnPhaseBegin(FestivalSetupPhase phase)
        {
            base.OnPhaseBegin(phase);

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