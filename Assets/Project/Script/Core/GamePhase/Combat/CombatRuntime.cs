using System.Collections.Generic;
using Core.Data;

namespace Core.GamePhase
{
    public class CombatRuntime
    {
        public ArtistData Artist { get; }
        public MusicData Music { get; }
        public int DifficultyIndex { get; }
        public float NoteSpeed { get; }
        public IReadOnlyList<EnnemyRuntime> Ennemies { get; }
        public int Combo { get; private set; }
        public int EnemyIndex { get; private set; }
        public int RemainingEnemies => Ennemies.Count - EnemyIndex;
        public bool IsBonus => RemainingEnemies == 0;
        public EnnemyRuntime CurrentEnemy => IsBonus ? null : Ennemies[EnemyIndex];

        public void IncreaseCombo() => Combo++;
        public void ResetCombo() => Combo = 0;

        public bool AdvanceEnemy()
        {
            if (CurrentEnemy == null || !CurrentEnemy.IsDefeated)
                return false;

            EnemyIndex++;
            return true;
        }

        public CombatRuntime(ArtistData artist, MusicData music, int difficultyIndex,
            float noteSpeed, List<EnnemyRuntime> ennemies)
        {
            Artist = artist;
            Music = music;
            DifficultyIndex = difficultyIndex;
            NoteSpeed = noteSpeed;
            Ennemies = ennemies.AsReadOnly();
            Combo = 0;
        }
    }
}
