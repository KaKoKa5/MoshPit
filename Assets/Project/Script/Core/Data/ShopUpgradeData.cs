using System;
using UnityEngine;

namespace Core.Data
{
    public enum ShopUpgradeKind { Heal, BaseDamage, DamageMultiplier, Armor }

    [Serializable]
    public sealed class ShopUpgradeData
    {
        [field: SerializeField] public ShopUpgradeKind Kind { get; private set; }
        [field: SerializeField, Min(1)] public int Amount { get; private set; }
        [field: SerializeField, Min(0)] public int BasePrice { get; private set; }
        [field: SerializeField, Min(0)] public int PriceIncreasePercent { get; private set; }

        public ShopUpgradeData(ShopUpgradeKind kind, int amount, int basePrice, int priceIncreasePercent)
        {
            Kind = kind;
            Amount = amount;
            BasePrice = basePrice;
            PriceIncreasePercent = priceIncreasePercent;
        }
    }
}
