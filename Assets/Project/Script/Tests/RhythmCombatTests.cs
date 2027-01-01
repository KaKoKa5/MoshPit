using System.Collections.Generic;
using Core.Data;
using Core.GamePhase;
using Core.Music;
using Core.Utilities;
using NUnit.Framework;
using UnityEngine;

namespace MoshPit.Tests
{
    public class RhythmCombatTests
    {
        [TestCase(0.049, TimingResult.Perfect)]
        [TestCase(-0.075, TimingResult.VeryGood)]
        [TestCase(0.125, TimingResult.Good)]
        [TestCase(-0.151, TimingResult.Miss)]
        public void TimingIsSymmetric(double offset, TimingResult expected)
        {
            var settings = ScriptableObject.CreateInstance<RhythmSettingsData>();
            try
            {
                Assert.That(RythmeLogic.GetTiming(offset, settings), Is.EqualTo(expected));
            }
            finally
            {
                Object.DestroyImmediate(settings);
            }
        }

        [Test]
        public void ChartSortsAndCombinesChoicesWithoutMutatingAsset()
        {
            var music = ScriptableObject.CreateInstance<MusicData>();
            try
            {
                music.ReplaceBeatmap(new List<NoteGroupData>
                {
                    new(2f, new[] { new NoteData(Vector2.one, TypeOfEnum.NoteType.Attack) }),
                    new(1f, new[] { new NoteData(Vector2.zero, TypeOfEnum.NoteType.Attack) }),
                    new(1f, new[] { new NoteData(Vector2.one, TypeOfEnum.NoteType.Defense) }),
                    new(10f, new[] { new NoteData(Vector2.zero, TypeOfEnum.NoteType.Attack) })
                });
                var chart = RythmeLogic.BuildChart(music, 3d, false);
                Assert.That(chart.Count, Is.EqualTo(2));
                Assert.That(chart[0].Time, Is.EqualTo(1f));
                Assert.That(chart[0].Notes.Length, Is.EqualTo(2));
                Assert.That(music.NoteGroupData.Count, Is.EqualTo(4));
            }
            finally
            {
                Object.DestroyImmediate(music);
            }
        }

        [Test]
        public void SacrificeDefenseComboAndBonusUseTheSameCombatRules()
        {
            var enemy = new EnnemyRuntime(null, 4, 2);
            var combat = new CombatRuntime(null, null, 0, 1, new List<EnnemyRuntime> { enemy });
            var player = new PlayerRuntime(null);
            var logic = new CombatLogic(combat, player);

            logic.Resolve(TimingResult.Perfect, TypeOfEnum.NoteType.Attack, true);
            Assert.That(combat.Combo, Is.EqualTo(1));
            Assert.That(player.Armor, Is.EqualTo(3));
            Assert.That(enemy.Health, Is.EqualTo(3));

            logic.Resolve(TimingResult.VeryGood, TypeOfEnum.NoteType.Defense, true);
            Assert.That(combat.Combo, Is.EqualTo(2));
            Assert.That(player.Armor, Is.EqualTo(3));

            logic.Resolve(TimingResult.Perfect, TypeOfEnum.NoteType.Attack, false);
            Assert.That(combat.IsBonus, Is.True);
            Assert.That(player.Money, Is.EqualTo(player.KoReward));

            logic.Resolve(TimingResult.Good, TypeOfEnum.NoteType.Attack, true);
            Assert.That(combat.Combo, Is.EqualTo(3));
            Assert.That(player.Money, Is.EqualTo(player.KoReward + player.BonusReward));

            logic.Resolve(TimingResult.Miss, null, true);
            Assert.That(combat.Combo, Is.Zero);
            Assert.That(player.Armor, Is.EqualTo(3));
        }

        [Test]
        public void MissDamagesArmorBeforeHealthAndRefillKeepsMoney()
        {
            var player = new PlayerRuntime(null);
            player.Earn(4);
            var combat = new CombatRuntime(null, null, 0, 1,
                new List<EnnemyRuntime> { new(null, 10, 7) });
            var logic = new CombatLogic(combat, player);

            logic.Resolve(TimingResult.Perfect, TypeOfEnum.NoteType.Defense, false);
            logic.Resolve(TimingResult.Miss, null, false);
            Assert.That(combat.Combo, Is.Zero);
            Assert.That(player.Armor, Is.Zero);
            Assert.That(player.Health, Is.EqualTo(player.MaxHealth - 2));

            player.Refill();
            Assert.That(player.Health, Is.EqualTo(player.MaxHealth));
            Assert.That(player.Armor, Is.EqualTo(player.MaxArmor));
            Assert.That(player.Money, Is.EqualTo(4));
        }
    }
}
