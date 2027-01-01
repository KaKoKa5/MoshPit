using System;
using System.Collections.Generic;
using Core.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Core.GamePhase
{
    public class FestivalVisuel : MonoBehaviour
    {
        private FestivalRuntime  festivalRuntime;
        
        private string festivalName;
        private Image festivalImage;
        private Sprite publicVisuel;
        private List<ArtistData> festivalArtists;

        private void Awake()
        {
            festivalRuntime = GetComponent<FestivalRuntime>();
        }

        private void OnEnable()
        {
            if (festivalRuntime != null)
            {
                festivalRuntime.OnFestivalBegin += SetupVisuel;
                festivalRuntime.OnFestivalEnd += ClearVisuel;
            }
        }

        private void OnDisable()
        {
            if (festivalRuntime != null)
            {
                festivalRuntime.OnFestivalBegin -= SetupVisuel;
                festivalRuntime.OnFestivalEnd -= ClearVisuel;
            }
        }


        private void SetupVisuel(FestivalData dataVisuel)
        {
            festivalName = dataVisuel.NameOfFestival;
            festivalImage = dataVisuel.FestivalImageBG;
            publicVisuel = dataVisuel.PublicVisuel;
            festivalArtists = dataVisuel.FestivalArtists;
        }

        private void ClearVisuel(FestivalData obj)
        {
            festivalName = null;
            festivalImage = null;
            publicVisuel = null;
            festivalArtists = null;
        }
    }
}