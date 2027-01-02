using System;
using Core.Data;
using Helteix.Tools.Phases.Listeners;
using UnityEngine;

namespace Core.GamePhase
{
    public class ShopPhaseRuntime : MonoPhaseListener<ShopPhase>
    {
        private ShopPhase currentPhase;
        public ShopRuntime Shop => currentPhase?.Shop;
        public ShopLogic Logic { get; private set; }
        public string Feedback { get; private set; }
        public event Action OnShopBegin;
        public event Action OnShopChanged;
        public event Action OnShopEnd;

        protected override void OnPhaseBegin(ShopPhase phase)
        {
            base.OnPhaseBegin(phase);
            if (phase.Shop == null)
            {
                phase.SetResult(false);
                return;
            }

            currentPhase = phase;
            Logic = new ShopLogic(phase.Shop);
            Logic.Prepare();
            Feedback = "";
            Debug.Log("Starting Shop Phase");
            OnShopBegin?.Invoke();
        }

        public void BuyUpgrade(ShopUpgradeKind kind)
        {
            if (currentPhase == null) return;
            Logic.TryBuyUpgrade(kind, out string message);
            Notify(message);
        }

        public void BuyPassive(int index)
        {
            if (currentPhase == null || index < 0 || index >= Shop.Offers.Count) return;
            Logic.TryBuyPassive(Shop.Offers[index], out string message);
            Notify(message);
        }

        public void Reroll()
        {
            if (currentPhase == null) return;
            Logic.TryReroll(out string message);
            Notify(message);
        }

        private void Notify(string message)
        {
            Feedback = message;
            OnShopChanged?.Invoke();
        }

        public void Continue()
        {
            var phase = currentPhase;
            if (phase == null)
                return;

            currentPhase = null;
            Logic = null;
            phase.SetResult(true);
        }

        protected override void OnPhaseEnd(ShopPhase phase)
        {
            base.OnPhaseEnd(phase);
            currentPhase = null;
            Logic = null;
            Debug.Log("Finished Shop Phase");
            OnShopEnd?.Invoke();
        }
    }
}
