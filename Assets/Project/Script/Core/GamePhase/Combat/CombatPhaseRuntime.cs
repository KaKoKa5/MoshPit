using Helteix.Tools.Phases.Listeners;
using UnityEngine;

namespace Core.GamePhase
{
    public class CombatPhaseRuntime : MonoPhaseListener<CombatPhase>
    {
        private CombatPhase currentPhase;
        private int ennemieCount;

        protected override void OnPhaseBegin(CombatPhase phase)
        {
            base.OnPhaseBegin(phase);
            currentPhase = phase;
            ennemieCount = 3;
            if (currentPhase == null)
                return;
            Debug.Log("Starting Combat Phase");
        }

        public void EnnemieDown()
        {
            var phase = currentPhase;
            if (phase == null)
            {
                Debug.Log("Not Combat Phase");
                return;
            }
            Debug.Log(ennemieCount + " : ennemie");
            ennemieCount--;
            if (ennemieCount < 0)
                phase.SetResult(true);
        }
        
        protected override void OnPhaseEnd(CombatPhase phase)
        {
            base.OnPhaseEnd(phase);
            currentPhase = null;
            Debug.Log("Finished Combat Phase");
        }
    }
}