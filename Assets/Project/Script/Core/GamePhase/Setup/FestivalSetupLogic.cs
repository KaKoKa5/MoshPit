using System.Collections.Generic;
using Core.Data;
using UnityEngine;

namespace Core.GamePhase
{
    public class FestivalSetupLogic
    {
        private readonly FestivalData FestivalData;
        private readonly List<ArtistData> artistPlayList =  new List<ArtistData>();
        private readonly List<MusicData> festivalMusicData = new List<MusicData>();
        public IReadOnlyList<ArtistData> SelectedArtists => artistPlayList;
        public IReadOnlyList<MusicData> SelectedMusics => festivalMusicData;
        
        public FestivalSetupLogic(FestivalData festivalData) => this.FestivalData = festivalData;
        public bool SetupFestival(int maxMusics)
        {
            artistPlayList.Clear();
            festivalMusicData.Clear();

            if (FestivalData == null || FestivalData.FestivalArtists == null || maxMusics <= 0)
            {
                Debug.LogError("Invalid festival configuration");
                return false;
            }

            var artistAvailable = new List<ArtistData>();

            foreach (var artist in FestivalData.FestivalArtists)
            {
                if (artist != null && 
                    artist.artistPlayList != null && 
                    artist.artistPlayList.Exists(music => music != null) &&
                    !artistAvailable.Contains(artist))
                {
                    artistAvailable.Add(artist);
                }
            }

            if (artistAvailable.Count < maxMusics)
            {
                Debug.LogError("Not enough available artists");
                return false;
            }

            for (int i = 0; i < maxMusics; i++)
            {
                int artistIndex = Random.Range(0, artistAvailable.Count);
                ArtistData artist = artistAvailable[artistIndex];
                artistAvailable.RemoveAt(artistIndex);
                
                var availableMusics = artist.artistPlayList.FindAll(music => music != null);
                int musicIndex = Random.Range(0, availableMusics.Count);
                
                artistPlayList.Add(artist);
                festivalMusicData.Add(availableMusics[musicIndex]);
            }
            
            return true;
        }
    }
}
