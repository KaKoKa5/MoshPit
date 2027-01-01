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
            ennemieCount = phase.Combat.Ennemies.Count;
            Debug.Log("Starting Combat Phase");
        }

        public void EnnemieDown()
        {
            if (currentPhase == null)
                return;

            ennemieCount--;
            Debug.Log(ennemieCount + " : ennemie");
            
            if (ennemieCount <= 0)
                Complete(true);
        }

        public void Defeat()
        {
            Complete(false);
        }

        private void Complete(bool result)
        {
            var phase = currentPhase;
            if (phase == null)
                return;

            currentPhase = null;
            phase.SetResult(result);
        }

        protected override void OnPhaseEnd(CombatPhase phase)
        {
            base.OnPhaseEnd(phase);
            currentPhase = null;
            Debug.Log("Finished Combat Phase");
        }
    }
}
