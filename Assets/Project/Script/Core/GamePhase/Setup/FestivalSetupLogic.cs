using System.Collections.Generic;
using Core.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Core.GamePhase
{
    public class FestivalSetupLogic
    {
        private readonly FestivalData FestivalData;
        private string festivalName;
        private Image festivalImage;
        private Sprite publicVisuel;
        private List<ArtistData> festivalArtists;

        private readonly List<ArtistData> artistPlayList;
        private readonly List<MusicData> festivalMusicData;
        
        public IReadOnlyList<ArtistData> SelectedArtists => artistPlayList;
        public IReadOnlyList<MusicData> SelectedMusics => festivalMusicData;
        
        public FestivalSetupLogic(FestivalData festivalData) => this.FestivalData = festivalData;
        
        public void SetupFestival()
        {
            
            festivalName = FestivalData.NameOfFestival;
            festivalImage = FestivalData.FestivalImageBG;
            publicVisuel = FestivalData.PublicVisuel;
            festivalArtists = FestivalData.FestivalArtists;
            
            festivalMusicData.Clear();
        }

        public bool SetupFestival(int maxMusics)
        {
            artistPlayList.Clear();
            festivalMusicData.Clear();

            var artistAvailable = new List<ArtistData>();

            foreach (var artist in FestivalData.FestivalArtists)
            {
                if (artist != null && 
                    artist.artistPlayList != null && 
                    artist.artistPlayList.Count > 0 &&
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
                int artistIndex = Random.Range(0, artistPlayList.Count);
                ArtistData artist = artistPlayList[artistIndex];
                artistAvailable.RemoveAt(artistIndex);
                
                int musicIndex = Random.Range(0, artist.artistPlayList.Count);
                
                artistPlayList.Add(artist);
                festivalMusicData.Add(artist.artistPlayList[musicIndex]);
            }
            
            return true;
        }
    }
}