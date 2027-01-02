using System.Collections.Generic;
using UnityEngine;

namespace Core.Data
{
    [CreateAssetMenu(menuName = "MoshPit/Shop Settings")]
    public sealed class ShopSettingsData : ScriptableObject
    {
        [field: SerializeField] public List<ShopUpgradeData> Upgrades { get; private set; } = new()
        {
            new(ShopUpgradeKind.Heal, 5, 3, 0),
            new(ShopUpgradeKind.BaseDamage, 1, 5, 50),
            new(ShopUpgradeKind.DamageMultiplier, 25, 6, 50),
            new(ShopUpgradeKind.Armor, 2, 4, 50)
        };

        [field: SerializeField, Range(1, 3)] public int PassiveSlots { get; private set; } = 3;
        [field: SerializeField, Min(0)] public int RerollPrice { get; private set; } = 5;
        [field: SerializeField, Min(0)] public int CommonWeight { get; private set; } = 70;
        [field: SerializeField, Min(0)] public int UncommonWeight { get; private set; } = 25;
        [field: SerializeField, Min(0)] public int RareWeight { get; private set; } = 5;
        [field: SerializeField] public List<PassiveData> Passives { get; private set; } = new();

        public int GetWeight(PassiveRarity rarity) => Mathf.Max(0, rarity switch
        {
            PassiveRarity.Common => CommonWeight,
            PassiveRarity.Uncommon => UncommonWeight,
            PassiveRarity.Rare => RareWeight,
            _ => 0
        });
    }
}
