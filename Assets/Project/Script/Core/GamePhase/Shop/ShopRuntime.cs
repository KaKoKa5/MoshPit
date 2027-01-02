using System;
using System.Collections.Generic;
using Core.Data;

namespace Core.GamePhase
{
    // One instance per run, shared by every visit. Never writes to ScriptableObjects.
    public sealed class ShopRuntime
    {
        public PlayerRuntime Player { get; }
        public ShopSettingsData Settings { get; }
        public IReadOnlyList<PassiveData> Offers { get; }

        internal readonly Dictionary<ShopUpgradeKind, int> PurchaseCounts = new();
        internal readonly List<PassiveData> Stock = new();
        internal readonly Random Random;
        internal bool Prepared;

        public ShopRuntime(PlayerRuntime player, ShopSettingsData settings, int? seed = null)
        {
            Player = player ?? throw new ArgumentNullException(nameof(player));
            Settings = settings != null ? settings : throw new ArgumentNullException(nameof(settings));
            Random = seed.HasValue ? new Random(seed.Value) : new Random();
            Offers = Stock.AsReadOnly();
        }

        public int PurchasesOf(ShopUpgradeKind kind) =>
            PurchaseCounts.TryGetValue(kind, out int count) ? count : 0;
    }
}
