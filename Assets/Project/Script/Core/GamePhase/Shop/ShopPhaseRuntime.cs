using System;
using Helteix.Tools.Phases.Listeners;
using UnityEngine;

namespace Core.GamePhase
{
    public class ShopPhaseRuntime : MonoPhaseListener<ShopPhase>
    {
        private ShopPhase currentPhase;
        public event Action OnShopBegin;
        public event Action OnShopEnd;

        protected override void OnPhaseBegin(ShopPhase phase)
        {
            base.OnPhaseBegin(phase);
            currentPhase = phase;
            Debug.Log("Starting Shop Phase");
            OnShopBegin?.Invoke();
        }

        public void Continue()
        {
            var phase = currentPhase;
            if (phase == null)
                return;

            currentPhase = null;
            phase.SetResult(true);
        }

        protected override void OnPhaseEnd(ShopPhase phase)
        {
            base.OnPhaseEnd(phase);
            currentPhase = null;
            Debug.Log("Finished Shop Phase");
            OnShopEnd?.Invoke();
        }
    }
}
