using UnityEngine;

namespace Core.Data
{
    [CreateAssetMenu(menuName = "MoshPit/Player Settings")]
    public class PlayerSettingsData : ScriptableObject
    {
        [field: SerializeField, Min(1)] public int MaxHealth { get; private set; } = 30;
        [field: SerializeField, Min(0)] public int MaxArmor { get; private set; } = 5;
        [field: SerializeField, Min(1)] public int BaseDamage { get; private set; } = 1;
        [field: SerializeField, Min(100)] public int DamageMultiplierPercent { get; private set; } = 100;
        [field: SerializeField, Min(0)] public int StartingMoney { get; private set; } = 0;
        [field: SerializeField, Min(0)] public int KoReward { get; private set; } = 1;
        [field: SerializeField, Min(0)] public int BonusReward { get; private set; } = 1;
    }
}
