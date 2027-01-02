using Helteix.Tools.Phases;

namespace Core.GamePhase
{
    public class ShopPhase : PhaseCompletionSource<bool>
    {
        public ShopRuntime Shop { get; }

        public ShopPhase(ShopRuntime shop) => Shop = shop;
    }
}
