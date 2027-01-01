using System;
using Core.GamePhase;
using Helteix.Tools.Phases.Listeners;
using UnityEngine;

namespace Core.Music
{
    [RequireComponent(typeof(AudioSource))]
    public class MusicRuntime : MonoPhaseListener<CombatPhase>
    {
        [SerializeField] private AudioSource audioSource;

        [Header("Timing")]
        [SerializeField, Min(0.1f)] private float preRollDuration = 1.1f;

        [Header("Debug")]
        [SerializeField] private AudioClip debugClip;
        [SerializeField] private double debugMusicTime;

        private double startTime;
        private bool finishNotified;

        public bool HasMusic { get; private set; }
        public double MusicTime => HasMusic ? AudioSettings.dspTime - startTime : 0d;
        public double Duration { get; private set; }
        public bool HasFinished => HasMusic && MusicTime >= Duration;

        public event Action OnMusicFinished;

        protected override void OnPhaseBegin(CombatPhase phase)
        {
            base.OnPhaseBegin(phase);

            var clip = phase.Combat.Music.Clip;
            if (clip == null && debugClip != null)
            {
                clip = debugClip;
                Debug.Log($"Using debug clip for {phase.Combat.Music.MusicName}");
            }

            PlayMusic(clip);
        }

        public void PlayMusic(AudioClip clip)
        {
            StopMusic();

            if (clip == null)
            {
                Debug.LogWarning("No music assigned. Debug combat stays available.");
                return;
            }

            if (audioSource == null)
                audioSource = GetComponent<AudioSource>();

            audioSource.playOnAwake = false;
            audioSource.loop = false;
            audioSource.pitch = 1f;
            audioSource.spatialBlend = 0f;
            audioSource.clip = clip;

            Duration = (double)clip.samples / clip.frequency;
            startTime = AudioSettings.dspTime + Mathf.Max(0.1f, preRollDuration);

            audioSource.PlayScheduled(startTime);
            HasMusic = true;
            finishNotified = false;

            Debug.Log($"Scheduled {clip.name} | Duration: {Duration:F2}s");
        }

        private void Update()
        {
            if (!HasMusic)
                return;

            debugMusicTime = MusicTime;

            if (!finishNotified && HasFinished)
            {
                finishNotified = true;
                Debug.Log("Music Finished");
                OnMusicFinished?.Invoke();
            }
        }

        public void StopMusic()
        {
            if (audioSource != null)
                audioSource.Stop();

            HasMusic = false;
            finishNotified = false;
            Duration = 0d;
            debugMusicTime = 0d;
        }

        protected override void OnPhaseEnd(CombatPhase phase)
        {
            StopMusic();
            base.OnPhaseEnd(phase);
        }
    }
}
