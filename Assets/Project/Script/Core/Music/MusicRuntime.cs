using System;
using Core.GamePhase;
using Core.Data;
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
        [SerializeField] private RhythmSettingsData rhythmSettings;

        [Header("Debug")]
        [SerializeField] private AudioClip debugClip;
        [SerializeField] private double debugMusicTime;

        private double startTime;
        private bool finishNotified;

        public bool HasMusic { get; private set; }
        public double MusicTime => HasMusic ? AudioSettings.dspTime - startTime : 0d;
        public double Duration { get; private set; }
        public AudioClip CurrentClip => HasMusic && audioSource != null ? audioSource.clip : null;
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

            float lead = rhythmSettings == null ? preRollDuration :
                rhythmSettings.ApproachForSpeed(phase.Combat.NoteSpeed) + 0.1f;
            PlayMusic(clip, lead);
        }

        public void PlayMusic(AudioClip clip, float minimumLead = 0f)
        {
            StopMusic();

            if (clip == null || clip.samples <= 0 || clip.frequency <= 0)
            {
                Debug.LogWarning("No valid music assigned to this MusicData or Debug Clip.");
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
            startTime = AudioSettings.dspTime + Mathf.Max(0.1f, preRollDuration, minimumLead);

            audioSource.PlayScheduled(startTime);
            HasMusic = true;
            finishNotified = false;

            Debug.Log($"Scheduled {clip.name} | Duration: {Duration:F2}s");
        }

        private void Update()
        {
            if (!HasMusic)
                return;

            debugMusicTime = Math.Min(MusicTime, Duration);

            CheckFinished();
        }

        public bool CheckFinished()
        {
            if (!HasFinished)
                return false;

            if (!finishNotified)
            {
                finishNotified = true;
                Debug.Log("Music Finished");
                OnMusicFinished?.Invoke();
            }

            return true;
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
