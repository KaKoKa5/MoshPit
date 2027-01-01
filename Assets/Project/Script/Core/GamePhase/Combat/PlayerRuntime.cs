using Core.Data;
using UnityEngine;

namespace Core.GamePhase
{
    public sealed class PlayerRuntime
    {
        public int MaxHealth { get; }
        public int MaxArmor { get; }
        public int BaseDamage { get; }
        public int Health { get; private set; }
        public int Armor { get; private set; }
        public int Money { get; private set; }
        public int KoReward { get; }
        public int BonusReward { get; }
        public bool IsAlive => Health > 0;

        public PlayerRuntime(PlayerSettingsData settings)
        {
            MaxHealth = Mathf.Max(1, settings == null ? 30 : settings.MaxHealth);
            MaxArmor = Mathf.Max(0, settings == null ? 5 : settings.MaxArmor);
            BaseDamage = Mathf.Max(1, settings == null ? 1 : settings.BaseDamage);
            KoReward = Mathf.Max(0, settings == null ? 1 : settings.KoReward);
            BonusReward = Mathf.Max(0, settings == null ? 1 : settings.BonusReward);
            Refill();
        }

        public void TakeDamage(int amount)
        {
            amount = Mathf.Max(0, amount);
            int absorbed = Mathf.Min(Armor, amount);
            Armor -= absorbed;
            Health = Mathf.Max(0, Health - (amount - absorbed));
        }

        public void Earn(int amount)
        {
            Money += Mathf.Max(0, amount);
        }

        public void Refill()
        {
            Health = MaxHealth;
            Armor = MaxArmor;
        }
    }
}
