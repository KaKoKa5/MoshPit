using UnityEngine;

namespace Core.Data
{
    public enum PassiveRarity { Common, Uncommon, Rare }
    public enum PassiveEffect
    {
        BaseDamage, DamageMultiplier, MaxArmor, HealOnKo, MoneyOnKo, ArmorOnPerfectBlock
    }

    [CreateAssetMenu(menuName = "MoshPit/Passive")]
    public sealed class PassiveData : ScriptableObject
    {
        [field: SerializeField] public string DisplayName { get; private set; }
        [field: SerializeField] public Sprite Icon { get; private set; }
        [field: SerializeField] public PassiveRarity Rarity { get; private set; }
        [field: SerializeField] public PassiveEffect Effect { get; private set; }
        [field: SerializeField, Min(1)] public int Amount { get; private set; } = 1;
        [field: SerializeField, Min(0)] public int Price { get; private set; } = 5;

        public string EffectDescription => Effect switch
        {
            PassiveEffect.BaseDamage => $"+{Amount} base damage",
            PassiveEffect.DamageMultiplier => $"+{Amount}% outgoing damage",
            PassiveEffect.MaxArmor => $"+{Amount} max armor",
            PassiveEffect.HealOnKo => $"Heal {Amount} HP per KO",
            PassiveEffect.MoneyOnKo => $"+{Amount}$ per KO",
            PassiveEffect.ArmorOnPerfectBlock => $"+{Amount} armor on perfect blocks",
            _ => "Unknown effect"
        };
    }
}
