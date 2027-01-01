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
