using System;
using System.Collections.Generic;
using Core.Data;
using UnityEngine;

namespace Core.GamePhase
{
    public sealed class ShopLogic
    {
        private readonly ShopRuntime shop;
        private PlayerRuntime Player => shop.Player;
        private ShopSettingsData Settings => shop.Settings;
        public int RerollPrice => Mathf.Max(0, Settings.RerollPrice);

        public ShopLogic(ShopRuntime shop) => this.shop = shop;

        public void Prepare()
        {
            if (shop.Prepared) return;
            ReplaceStock(BuildStock(false));
            shop.Prepared = true;
        }

        public ShopUpgradeData GetUpgrade(ShopUpgradeKind kind)
        {
            if (Settings.Upgrades == null) return null;
            foreach (var upgrade in Settings.Upgrades)
                if (upgrade != null && upgrade.Kind == kind && upgrade.Amount > 0)
                    return upgrade;
            return null;
        }

        public int PriceFor(ShopUpgradeData upgrade)
        {
            if (upgrade == null) return int.MaxValue;
            // Linear proportional increase based on the original price, rounded upwards.
            double factor = 1d + Math.Max(0, upgrade.PriceIncreasePercent) / 100d *
                shop.PurchasesOf(upgrade.Kind);
            return (int)Math.Min(int.MaxValue, Math.Ceiling(Math.Max(0, upgrade.BasePrice) * factor));
        }

        public bool CanBuyUpgrade(ShopUpgradeKind kind)
        {
            var upgrade = GetUpgrade(kind);
            return upgrade != null && Player.IsAlive &&
                (kind != ShopUpgradeKind.Heal || Player.Health < Player.MaxHealth) &&
                Player.Money >= PriceFor(upgrade);
        }

        public bool TryBuyUpgrade(ShopUpgradeKind kind, out string message)
        {
            message = "Upgrade unavailable";
            var upgrade = GetUpgrade(kind);
            if (upgrade == null || !Player.IsAlive) return false;
            if (kind == ShopUpgradeKind.Heal && Player.Health >= Player.MaxHealth)
            {
                message = "Already at full health";
                return false;
            }
            int price = PriceFor(upgrade);
            if (!Player.TrySpend(price))
            {
                message = "Not enough money";
                return false;
            }

            switch (kind)
            {
                case ShopUpgradeKind.Heal:
                    message = $"+{Player.Heal(upgrade.Amount)} HP";
                    break;
                case ShopUpgradeKind.BaseDamage:
                    Player.AddBaseDamage(upgrade.Amount);
                    message = $"+{upgrade.Amount} base damage";
                    break;
                case ShopUpgradeKind.DamageMultiplier:
                    Player.AddDamageMultiplier(upgrade.Amount);
                    message = $"+{upgrade.Amount}% outgoing damage";
                    break;
                case ShopUpgradeKind.Armor:
                    Player.AddMaxArmor(upgrade.Amount);
                    message = $"+{upgrade.Amount} max armor";
                    break;
                default:
                    Player.Earn(price);
                    return false;
            }

            shop.PurchaseCounts[kind] = shop.PurchasesOf(kind) == int.MaxValue
                ? int.MaxValue : shop.PurchasesOf(kind) + 1;
            return true;
        }

        public bool CanBuyPassive(PassiveData passive) =>
            Player.IsAlive && passive != null && passive.Amount > 0 &&
            shop.Stock.Contains(passive) && !Player.HasPassive(passive) &&
            Player.Money >= Math.Max(0, passive.Price);

        public bool TryBuyPassive(PassiveData passive, out string message)
        {
            message = "Passive unavailable";
            if (!CanBuyPassive(passive)) return false;
            int price = Math.Max(0, passive.Price);
            if (!Player.TrySpend(price)) return false;
            if (!Player.TryAcquirePassive(passive))
            {
                Player.Earn(price);
                return false;
            }

            // Keep the offer in its slot, marked as sold, until a paid reroll.
            message = $"{passive.DisplayName} equipped";
            return true;
        }

        public bool CanReroll()
        {
            if (!Player.IsAlive || Player.Money < RerollPrice) return false;
            foreach (var candidate in EligiblePassives())
                if (!shop.Stock.Contains(candidate)) return true;
            return false;
        }

        public bool TryReroll(out string message)
        {
            message = "No new offers available";
            if (Player.Money < RerollPrice)
            {
                message = "Not enough money";
                return false;
            }
            if (!CanReroll()) return false;
            var offers = BuildStock(true);
            if (offers.Count == 0 || !Player.TrySpend(RerollPrice)) return false;
            ReplaceStock(offers);
            message = "New passive offers";
            return true;
        }

        private List<PassiveData> EligiblePassives()
        {
            var candidates = new List<PassiveData>();
            if (Settings.Passives == null) return candidates;
            foreach (var passive in Settings.Passives)
                if (passive != null && passive.Amount > 0 && !Player.HasPassive(passive) &&
                    Settings.GetWeight(passive.Rarity) > 0 && !candidates.Contains(passive))
                    candidates.Add(passive);
            return candidates;
        }

        private List<PassiveData> BuildStock(bool forceNewOffer)
        {
            var pool = EligiblePassives();
            var result = new List<PassiveData>();
            int count = Mathf.Clamp(Settings.PassiveSlots, 1, 3);
            // Guarantee that paying for a reroll actually shows at least one new passive.
            if (forceNewOffer)
            {
                var fresh = pool.FindAll(p => !shop.Stock.Contains(p));
                if (fresh.Count > 0)
                {
                    var picked = Draw(fresh);
                    result.Add(picked);
                    pool.Remove(picked);
                }
            }

            while (result.Count < count && pool.Count > 0)
            {
                var picked = Draw(pool);
                result.Add(picked);
                pool.Remove(picked);
            }
            // Avoid always putting the guaranteed new offer into slot one.
            for (int i = result.Count - 1; i > 0; i--)
            {
                int j = shop.Random.Next(i + 1);
                (result[i], result[j]) = (result[j], result[i]);
            }
            return result;
        }

        private PassiveData Draw(List<PassiveData> candidates)
        {
            // First draw a rarity, then a card within that rarity; adding cards does
            // not artificially increase the chance of their rarity.
            var rarities = new List<PassiveRarity>();
            double totalWeight = 0;
            foreach (var candidate in candidates)
            {
                if (rarities.Contains(candidate.Rarity)) continue;
                rarities.Add(candidate.Rarity);
                totalWeight += Settings.GetWeight(candidate.Rarity);
            }
            double roll = shop.Random.NextDouble() * totalWeight;
            var rarity = rarities[rarities.Count - 1];
            foreach (var possible in rarities)
            {
                roll -= Settings.GetWeight(possible);
                if (roll < 0)
                {
                    rarity = possible;
                    break;
                }
            }
            var sameRarity = candidates.FindAll(p => p.Rarity == rarity);
            return sameRarity[shop.Random.Next(sameRarity.Count)];
        }

        private void ReplaceStock(List<PassiveData> offers)
        {
            shop.Stock.Clear();
            shop.Stock.AddRange(offers);
        }
    }
}
