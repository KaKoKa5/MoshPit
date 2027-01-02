using System.Collections.Generic;
using System.Linq;
using Core.Data;
using Core.GamePhase;
using Core.Music;
using Core.Utilities;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MoshPit.Tests
{
    public sealed class ShopTests
    {
        private ShopSettingsData settings;
        private PlayerRuntime player;
        private ShopRuntime shop;
        private ShopLogic logic;

        [SetUp]
        public void SetUp()
        {
            // Use an independent test instance; never mutate project assets.
            settings = ScriptableObject.CreateInstance<ShopSettingsData>();
            player = new PlayerRuntime(null);
            shop = new ShopRuntime(player, settings, 42);
            logic = new ShopLogic(shop);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var passive in settings.Passives)
                if (passive != null) Object.DestroyImmediate(passive);
            Object.DestroyImmediate(settings);
        }

        private PassiveData AddPassive(string name, PassiveEffect effect, int amount = 1, int price = 3)
        {
            var card = ScriptableObject.CreateInstance<PassiveData>();
            using (var serialized = new SerializedObject(card))
            {
                serialized.FindProperty("<DisplayName>k__BackingField").stringValue = name;
                serialized.FindProperty("<Effect>k__BackingField").enumValueIndex = (int)effect;
                serialized.FindProperty("<Amount>k__BackingField").intValue = amount;
                serialized.FindProperty("<Price>k__BackingField").intValue = price;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
            settings.Passives.Add(card);
            return card;
        }

        [Test]
        public void PurchasesSpendMoneyAndPricePersistsAcrossVisits()
        {
            player.Earn(30);
            var upgrade = logic.GetUpgrade(ShopUpgradeKind.BaseDamage);
            Assert.That(logic.PriceFor(upgrade), Is.EqualTo(5));
            Assert.That(logic.TryBuyUpgrade(ShopUpgradeKind.BaseDamage, out _), Is.True);
            Assert.That(player.BaseDamage, Is.EqualTo(2));
            Assert.That(player.Money, Is.EqualTo(25));
            var laterVisit = new ShopLogic(shop);
            laterVisit.Prepare();
            Assert.That(laterVisit.PriceFor(upgrade), Is.EqualTo(8));
            Assert.That(laterVisit.TryBuyUpgrade(ShopUpgradeKind.BaseDamage, out _), Is.True);
            Assert.That(laterVisit.PriceFor(upgrade), Is.EqualTo(10));
            Assert.That(player.BaseDamage, Is.EqualTo(3));
            Assert.That(player.Money, Is.EqualTo(17));
        }

        [Test]
        public void RejectedPurchaseDoesNotSpendMoneyOrIncreasePrice()
        {
            player.Earn(4);
            Assert.That(logic.TryBuyUpgrade(ShopUpgradeKind.Heal, out _), Is.False);
            Assert.That(logic.TryBuyUpgrade(ShopUpgradeKind.BaseDamage, out _), Is.False);
            Assert.That(player.Money, Is.EqualTo(4));
            Assert.That(shop.PurchasesOf(ShopUpgradeKind.Heal), Is.Zero);
            Assert.That(shop.PurchasesOf(ShopUpgradeKind.BaseDamage), Is.Zero);
            Assert.That(player.TrySpend(-1), Is.False);
        }

        [Test]
        public void HealClampsAndArmorUpgradeSurvivesRefill()
        {
            player.Earn(20);
            player.TakeDamage(7);
            Assert.That(player.Health, Is.EqualTo(28));
            Assert.That(logic.TryBuyUpgrade(ShopUpgradeKind.Heal, out _), Is.True);
            Assert.That(player.Health, Is.EqualTo(30));
            Assert.That(logic.TryBuyUpgrade(ShopUpgradeKind.Armor, out _), Is.True);
            Assert.That(player.Armor, Is.EqualTo(2));
            Assert.That(player.MaxArmor, Is.EqualTo(7));
            player.TakeDamage(10);
            player.Refill();
            Assert.That(player.Armor, Is.EqualTo(7));
            Assert.That(player.Money, Is.EqualTo(13));
        }

        [Test]
        public void PowerUpgradeAppliesToActualCombatDamage()
        {
            player.Earn(20);
            Assert.That(logic.TryBuyUpgrade(ShopUpgradeKind.BaseDamage, out _), Is.True);
            Assert.That(logic.TryBuyUpgrade(ShopUpgradeKind.DamageMultiplier, out _), Is.True);
            Assert.That(player.DamageMultiplierPercent, Is.EqualTo(125));
            Assert.That(player.CalculateDamage(4), Is.EqualTo(10));
            var enemy = new EnnemyRuntime(null, 100, 1);
            var fight = new CombatRuntime(null, null, 0, 1, new List<EnnemyRuntime> { enemy });
            var combat = new CombatLogic(fight, player);
            for (int i = 0; i < 3; i++)
                combat.Resolve(TimingResult.Perfect, TypeOfEnum.NoteType.Defense, true);
            combat.Resolve(TimingResult.Perfect, TypeOfEnum.NoteType.Attack, false);
            Assert.That(enemy.Health, Is.EqualTo(90));
        }

        [Test]
        public void StockIsPersistentRerollOffersSomethingNewAndOwnedCardsCannotReturn()
        {
            AddPassive("A", PassiveEffect.BaseDamage);
            AddPassive("B", PassiveEffect.MaxArmor);
            AddPassive("C", PassiveEffect.DamageMultiplier);
            AddPassive("D", PassiveEffect.HealOnKo);
            AddPassive("E", PassiveEffect.MoneyOnKo);
            player.Earn(30);
            logic.Prepare();
            var before = shop.Offers.ToArray();
            Assert.That(before.Length, Is.EqualTo(3));
            Assert.That(before.Distinct().Count(), Is.EqualTo(3));

            var nextVisit = new ShopLogic(shop);
            nextVisit.Prepare();
            CollectionAssert.AreEqual(before, shop.Offers);

            var bought = before[0];
            Assert.That(logic.TryBuyPassive(bought, out _), Is.True);
            Assert.That(logic.TryBuyPassive(bought, out _), Is.False);
            Assert.That(player.Money, Is.EqualTo(27));
            Assert.That(player.OwnedPassives.Count, Is.EqualTo(1));
            Assert.That(logic.TryReroll(out _), Is.True);
            Assert.That(player.Money, Is.EqualTo(22));
            Assert.That(shop.Offers.Contains(bought), Is.False);
            Assert.That(shop.Offers.Any(p => !before.Contains(p)), Is.True);
        }

        [Test]
        public void NoAlternativeStockMeansNoPaidReroll()
        {
            AddPassive("Only card", PassiveEffect.ArmorOnPerfectBlock);
            player.Earn(20);
            logic.Prepare();
            Assert.That(logic.CanReroll(), Is.False);
            Assert.That(logic.TryReroll(out _), Is.False);
            Assert.That(player.Money, Is.EqualTo(20));
        }

        [Test]
        public void PassiveRestoresArmorOnlyOnPerfectDefense()
        {
            var passive = AddPassive("Guard", PassiveEffect.ArmorOnPerfectBlock);
            player.Earn(3);
            logic.Prepare();
            Assert.That(logic.TryBuyPassive(passive, out _), Is.True);
            player.TakeDamage(3);
            var fight = new CombatRuntime(null, null, 0, 1,
                new List<EnnemyRuntime> { new(null, 100, 1) });
            var combat = new CombatLogic(fight, player);
            combat.Resolve(TimingResult.Good, TypeOfEnum.NoteType.Defense, true);
            Assert.That(player.Armor, Is.EqualTo(2));
            combat.Resolve(TimingResult.Perfect, TypeOfEnum.NoteType.Defense, true);
            Assert.That(player.Armor, Is.EqualTo(3));
        }

        [Test]
        public void KoPassiveRewardsAndHealsWithoutResurrectingPlayer()
        {
            var heal = AddPassive("Heal", PassiveEffect.HealOnKo, 2);
            var money = AddPassive("Cash", PassiveEffect.MoneyOnKo, 1);
            player.Earn(6);
            logic.Prepare();
            Assert.That(logic.TryBuyPassive(heal, out _), Is.True);
            Assert.That(logic.TryBuyPassive(money, out _), Is.True);
            player.TakeDamage(10);
            var fight = new CombatRuntime(null, null, 0, 1,
                new List<EnnemyRuntime> { new(null, 1, 1) });
            new CombatLogic(fight, player).Resolve(TimingResult.Perfect, TypeOfEnum.NoteType.Attack, false);
            Assert.That(player.Health, Is.EqualTo(27));
            Assert.That(player.Money, Is.EqualTo(2));
            player.TakeDamage(1000);
            player.RewardKo();
            Assert.That(player.IsAlive, Is.False);
        }
    }
}
