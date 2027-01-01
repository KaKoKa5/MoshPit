using System.Threading;
using Core.Data;
using Helteix.Tools.Phases;
using UnityEngine;

namespace Core.GamePhase
{
    public class SetupCombatPhase : Phase<bool>
    {
        private readonly FestivalData festival;
        private readonly ArtistData artist;
        private readonly MusicData music;
        private readonly int artistIndex;

        public CombatRuntime Combat { get; private set; }

        public SetupCombatPhase(FestivalData festival, ArtistData artist, MusicData music, int artistIndex)
        {
            this.festival = festival;
            this.artist = artist;
            this.music = music;
            this.artistIndex = artistIndex;
        }

        protected override async Awaitable<bool> Execute(CancellationToken token)
        {
            await Awaitable.NextFrameAsync(token);

            var logic = new CombatSetupLogic();
            Combat = logic.Setup(festival, artist, music, artistIndex);
            if (Combat == null)
                return false;

            Debug.Log($"Combat ready: {Combat.Artist.Name} - {Combat.Music.MusicName} | " +
                      $"Difficulty {Combat.DifficultyIndex} | Enemies {Combat.Ennemies.Count}");
            return true;
        }
    }
}
