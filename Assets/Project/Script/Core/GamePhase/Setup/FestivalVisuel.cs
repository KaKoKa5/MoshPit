using System;
using System.Collections.Generic;
using Core.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Core.GamePhase
{
    [RequireComponent(typeof(FestivalRuntime))]
    public class FestivalVisuel : MonoBehaviour
    {
        private FestivalRuntime festivalRuntime;

        [SerializeField] private Image festivalImage;
        [SerializeField] private Image publicImage;

        public IReadOnlyList<ArtistData> FestivalArtists { get; private set; } =
            Array.Empty<ArtistData>();

        private void Awake()
        {
            festivalRuntime = GetComponent<FestivalRuntime>();
        }

        private void OnEnable()
        {
            festivalRuntime.OnFestivalBegin += SetupVisuel;
            festivalRuntime.OnFestivalEnd += ClearVisuel;
        }

        private void OnDisable()
        {
            festivalRuntime.OnFestivalBegin -= SetupVisuel;
            festivalRuntime.OnFestivalEnd -= ClearVisuel;
        }

        private void SetupVisuel(FestivalData dataVisuel)
        {
            if (festivalImage != null)
                festivalImage.sprite = dataVisuel.FestivalImageBG;

            if (publicImage != null)
                publicImage.sprite = dataVisuel.PublicVisuel;

            FestivalArtists = festivalRuntime.SelectedArtists;
        }

        private void ClearVisuel(FestivalData obj)
        {
            if (festivalImage != null)
                festivalImage.sprite = null;

            if (publicImage != null)
                publicImage.sprite = null;

            FestivalArtists = Array.Empty<ArtistData>();
        }
    }
}
