using System.Collections.Generic;
using Core.Data;
using UnityEngine;

namespace Core.GamePhase
{
    public class CombatSetupLogic
    {
        public CombatRuntime Setup(FestivalData festival, ArtistData artist,
            MusicData music, int artistIndex)
        {
            if (festival == null || artist == null || music == null || artistIndex < 0)
            {
                Debug.LogError("Invalid combat configuration");
                return null;
            }

            var difficulty = festival.DifficultyOfTheFestival;
            if (difficulty == null || difficulty.EnnemyCount <= 0 ||
                difficulty.EnnemyHealth <= 0 || difficulty.EnnemyDammage < 0 ||
                difficulty.NoteSpeed <= 0)
            {
                Debug.LogError($"Invalid difficulty for {festival.NameOfFestival}");
                return null;
            }

            var availableEnnemies = festival.EnnemyDatas?.FindAll(ennemy => ennemy != null);
            if (availableEnnemies == null || availableEnnemies.Count == 0)
            {
                Debug.LogError($"No enemies available for {festival.NameOfFestival}");
                return null;
            }

            var ennemies = new List<EnnemyRuntime>();
            for (int i = 0; i < difficulty.EnnemyCount; i++)
            {
                var ennemy = availableEnnemies[Random.Range(0, availableEnnemies.Count)];
                ennemies.Add(new EnnemyRuntime(ennemy, difficulty.EnnemyHealth, difficulty.EnnemyDammage));
            }

            int difficultyIndex = (int)difficulty.DifficultyType * 80 + artistIndex * 20;

            return new CombatRuntime(artist, music, difficultyIndex, difficulty.NoteSpeed, ennemies);
        }
    }
}
