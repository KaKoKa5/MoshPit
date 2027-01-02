using System.Threading;
using Helteix.Tools.Phases;
using UnityEngine;

namespace Core.GamePhase
{
    public sealed class ShopSetupPhase : Phase<bool>
    {
        public ShopRuntime Shop { get; }

        public ShopSetupPhase(ShopRuntime shop) => Shop = shop;

        protected override async Awaitable<bool> Execute(CancellationToken token)
        {
            await Awaitable.NextFrameAsync(token);
            if (Shop == null || !Shop.Player.IsAlive) return false;
            new ShopLogic(Shop).Prepare();
            return true;
        }
    }
}
