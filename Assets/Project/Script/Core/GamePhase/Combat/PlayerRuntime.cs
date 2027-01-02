using System;
using System.Collections.Generic;
using Core.Data;
using UnityEngine;

namespace Core.GamePhase
{
    public sealed class PlayerRuntime
    {
        private readonly List<PassiveData> ownedPassives = new();
        public IReadOnlyList<PassiveData> OwnedPassives { get; }
        public int MaxHealth { get; }
        public int MaxArmor { get; private set; }
        public int BaseDamage { get; private set; }
        // Percentage points, e.g. 125 = x1.25. Upgrades add rather than compound.
        public int DamageMultiplierPercent { get; private set; }
        public int Health { get; private set; }
        public int Armor { get; private set; }
        public int Money { get; private set; }
        public int KoReward { get; private set; }
        public int BonusReward { get; }
        public int HealOnKo { get; private set; }
        public int ArmorOnPerfectBlock { get; private set; }
        public bool IsAlive => Health > 0;

        public PlayerRuntime(PlayerSettingsData settings)
        {
            MaxHealth = Mathf.Max(1, settings == null ? 30 : settings.MaxHealth);
            MaxArmor = Mathf.Max(0, settings == null ? 5 : settings.MaxArmor);
            BaseDamage = Mathf.Max(1, settings == null ? 1 : settings.BaseDamage);
            DamageMultiplierPercent = Mathf.Max(100, settings == null ? 100 : settings.DamageMultiplierPercent);
            Money = Mathf.Max(0, settings == null ? 0 : settings.StartingMoney);
            KoReward = Mathf.Max(0, settings == null ? 1 : settings.KoReward);
            BonusReward = Mathf.Max(0, settings == null ? 1 : settings.BonusReward);
            OwnedPassives = ownedPassives.AsReadOnly();
            Refill();
        }

        public int CalculateDamage(int combo)
        {
            double damage = (double)BaseDamage * Math.Max(1, combo) * DamageMultiplierPercent / 100d;
            return (int)Math.Min(int.MaxValue, Math.Max(1d, Math.Round(damage, MidpointRounding.AwayFromZero)));
        }

        public void TakeDamage(int amount)
        {
            amount = Mathf.Max(0, amount);
            int absorbed = Mathf.Min(Armor, amount);
            Armor -= absorbed;
            Health = Mathf.Max(0, Health - (amount - absorbed));
        }

        public void Earn(int amount) => Money = AddPositive(Money, amount);

        public bool TrySpend(int amount)
        {
            if (amount < 0 || Money < amount) return false;
            Money -= amount;
            return true;
        }

        public int Heal(int amount)
        {
            if (!IsAlive) return 0;
            int restored = Mathf.Clamp(amount, 0, MaxHealth - Health);
            Health += restored;
            return restored;
        }

        public int RestoreArmor(int amount)
        {
            if (!IsAlive) return 0;
            int restored = Mathf.Clamp(amount, 0, MaxArmor - Armor);
            Armor += restored;
            return restored;
        }

        internal void AddBaseDamage(int amount) => BaseDamage = AddPositive(BaseDamage, amount);
        internal void AddDamageMultiplier(int amount) =>
            DamageMultiplierPercent = AddPositive(DamageMultiplierPercent, amount);

        internal void AddMaxArmor(int amount)
        {
            int previous = MaxArmor;
            MaxArmor = AddPositive(MaxArmor, amount);
            RestoreArmor(MaxArmor - previous);
        }

        public bool HasPassive(PassiveData passive) => ownedPassives.Contains(passive);

        internal bool TryAcquirePassive(PassiveData passive)
        {
            if (!IsAlive || passive == null || passive.Amount <= 0 || HasPassive(passive)) return false;
            switch (passive.Effect)
            {
                case PassiveEffect.BaseDamage: AddBaseDamage(passive.Amount); break;
                case PassiveEffect.DamageMultiplier: AddDamageMultiplier(passive.Amount); break;
                case PassiveEffect.MaxArmor: AddMaxArmor(passive.Amount); break;
                case PassiveEffect.HealOnKo: HealOnKo = AddPositive(HealOnKo, passive.Amount); break;
                case PassiveEffect.MoneyOnKo: KoReward = AddPositive(KoReward, passive.Amount); break;
                case PassiveEffect.ArmorOnPerfectBlock:
                    ArmorOnPerfectBlock = AddPositive(ArmorOnPerfectBlock, passive.Amount);
                    break;
                default: return false;
            }
            ownedPassives.Add(passive);
            return true;
        }

        public void RewardKo()
        {
            Earn(KoReward);
            Heal(HealOnKo);
        }

        public void Refill()
        {
            Health = MaxHealth;
            Armor = MaxArmor;
        }

        private static int AddPositive(int value, int amount) =>
            (int)Math.Min(int.MaxValue, (long)value + Math.Max(0, amount));
    }
}
