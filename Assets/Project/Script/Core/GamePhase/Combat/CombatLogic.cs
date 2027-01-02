using Core.Music;
using Core.Utilities;

namespace Core.GamePhase
{
    public sealed class CombatLogic
    {
        private readonly CombatRuntime combat;
        private readonly PlayerRuntime player;

        public CombatLogic(CombatRuntime combat, PlayerRuntime player)
        {
            this.combat = combat;
            this.player = player;
        }

        public string Resolve(TimingResult timing, TypeOfEnum.NoteType? note, bool hasDefense)
        {
            if (!player.IsAlive)
                return "DEFEAT";

            if (timing == TimingResult.Miss || !note.HasValue)
            {
                combat.ResetCombo();
                if (combat.CurrentEnemy != null)
                    player.TakeDamage(combat.CurrentEnemy.Damage);
                return "MISS";
            }

            if (timing == TimingResult.Perfect || timing == TimingResult.VeryGood)
                combat.IncreaseCombo();

            string label = timing == TimingResult.VeryGood ? "VERY GOOD" : timing.ToString().ToUpperInvariant();

            // Remaining groups are bonus notes, never an additional attack.
            if (combat.IsBonus)
            {
                player.Earn(player.BonusReward);
                return $"{label}  +{player.BonusReward}$";
            }

            var enemy = combat.CurrentEnemy;
            if (note.Value == TypeOfEnum.NoteType.Defense)
            {
                int restored = timing == TimingResult.Perfect ? player.RestoreArmor(player.ArmorOnPerfectBlock) : 0;
                return restored > 0 ? $"{label}  BLOCK +{restored} ARMOR" : $"{label}  BLOCK";
            }

            // The player picked attack instead of the simultaneous defense.
            // Damage still applies even if the punch is also a KO.
            if (hasDefense)
                player.TakeDamage(enemy.Damage);

            int damage = player.CalculateDamage(combat.Combo);
            enemy.TakeDamage(damage);
            if (combat.AdvanceEnemy())
            {
                player.RewardKo();
                return combat.IsBonus ? $"{label}  KO - BONUS!" : $"{label}  KO";
            }

            return $"{label}  -{damage} HP";
        }

        public void DebugKnockOut()
        {
            var enemy = combat.CurrentEnemy;
            if (enemy == null || !player.IsAlive)
                return;

            enemy.TakeDamage(enemy.Health);
            if (combat.AdvanceEnemy())
                player.RewardKo();
        }
    }
}
