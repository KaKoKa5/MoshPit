using System.Collections.Generic;
using Core.Data;
using Core.GamePhase;
using Core.PoolObjectSysteme;
using Core.Utilities;
using Helteix.Tools.Phases.Listeners;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Core.Music
{
    public class RythmeRuntime : MonoPhaseListener<CombatPhase>
    {
        [SerializeField] private MusicRuntime musicRuntime;
        [SerializeField] private CombatPhaseRuntime combatRuntime;
        [SerializeField] private RhythmVisual visual;
        [SerializeField] private RhythmSettingsData settings;
        [SerializeField] private NoteVisual notePrefab;
        [SerializeField, Min(0)] private int prewarmCount = 32;
        [SerializeField] private bool allowDebugChart = true;

        private sealed class ActiveGroup
        {
            public int Id;
            public NoteGroupData Data;
            public readonly List<NoteVisual> Views = new(2);
            public bool HasDefense;
        }

        private readonly List<ActiveGroup> active = new();
        private List<NoteGroupData> chart;
        private CombatPhase currentPhase;
        private int nextNote;
        private int lastInputFrame = -1;
        private float approach;
        private bool initialized;

        private bool IsCombatActive => currentPhase != null && combatRuntime != null && combatRuntime.Combat != null;

        protected override void OnPhaseBegin(CombatPhase phase)
        {
            base.OnPhaseBegin(phase);

            currentPhase = phase;
            initialized = false;
            nextNote = 0;
            lastInputFrame = -1;
            ClearNotes();

            if (visual != null)
                visual.ShowCombat(phase);
        }

        private void Update()
        {
            if (!IsCombatActive)
                return;

            if (!initialized && !InitializeChart())
                return;

            double now = musicRuntime.MusicTime;
            double judgedTime = now - settings.InputOffset;

            // Resolve groups in chart order. If a frame was skipped, no note
            // can disappear without its miss being counted.
            while (active.Count > 0 && judgedTime > active[0].Data.Time + settings.GoodWindow)
            {
                ResolveGroup(0, TimingResult.Miss, null);
                if (!IsCombatActive) return;
            }

            bool songFinished = musicRuntime.CheckFinished();
            if (!IsCombatActive) return;
            while (nextNote < chart.Count && (songFinished || now >= chart[nextNote].Time - approach))
            {
                int groupIndex = nextNote++;
                var group = chart[groupIndex];

                if (judgedTime > group.Time + settings.GoodWindow || songFinished)
                {
                    combatRuntime.ResolveNote(TimingResult.Miss, null, HasDefense(group));
                    if (!IsCombatActive) return;
                }
                else
                {
                    SpawnGroup(groupIndex, group);
                }
            }

            if (songFinished)
            {
                while (active.Count > 0)
                {
                    ResolveGroup(0, TimingResult.Miss, null);
                    if (!IsCombatActive) return;
                }

                combatRuntime.FinishSong();
                return;
            }

            foreach (var group in active)
            {
                float progress = RythmeLogic.GetProgress(now, group.Data.Time, approach);
                foreach (var view in group.Views)
                    view.SetProgress(progress);
            }

            visual.Refresh(combatRuntime, now, musicRuntime.Duration);
        }

        private bool InitializeChart()
        {
            if (musicRuntime == null || settings == null || notePrefab == null || visual == null)
            {
                Debug.LogError("Configure RythmeRuntime in PlayScene");
                combatRuntime.Defeat();
                return false;
            }

            if (!musicRuntime.HasMusic)
            {
                Debug.LogError("No audio clip for this combat");
                combatRuntime.Defeat();
                return false;
            }

            chart = RythmeLogic.BuildChart(currentPhase.Combat.Music, musicRuntime.Duration, allowDebugChart);
            if (chart.Count == 0)
            {
                Debug.LogError("No playable notes. Open Tools/MoshPit/Beatmap Editor to place notes.");
                combatRuntime.Defeat();
                return false;
            }

            if (currentPhase.Combat.Music.NoteGroupData == null || currentPhase.Combat.Music.NoteGroupData.Count == 0)
                Debug.LogWarning("Using a generic practice chart. Create an authored beatmap for the real rhythm.");

            approach = settings.ApproachForSpeed(currentPhase.Combat.NoteSpeed);
            PrefabPool.Prewarm(notePrefab.gameObject, prewarmCount);
            initialized = true;
            return true;
        }

        private void SpawnGroup(int groupIndex, NoteGroupData data)
        {
            var group = new ActiveGroup { Id = groupIndex, Data = data, HasDefense = HasDefense(data) };
            active.Add(group);

            foreach (var note in data.Notes)
            {
                var instance = PrefabPool.Get(notePrefab.gameObject, visual.NotesRoot, go =>
                {
                    go.GetComponent<NoteVisual>().Configure(groupIndex, note, visual.NotesRoot, OnTap);
                });
                group.Views.Add(instance.GetComponent<NoteVisual>());
            }
        }

        private void OnTap(NoteVisual note)
        {
            if (!IsCombatActive || !initialized || musicRuntime.HasFinished || lastInputFrame == Time.frameCount)
                return;

            // Ignore extra fingers while another finger is already held down.
            var touchscreen = Touchscreen.current;
            if (touchscreen != null)
            {
                int pressed = 0;
                foreach (var touch in touchscreen.touches)
                    if (touch.press.isPressed) pressed++;
                if (pressed > 1) return;
            }

            // Input events can run before Update; account for already-expired notes first.
            double judgedTime = musicRuntime.MusicTime - settings.InputOffset;
            while (active.Count > 0 && judgedTime > active[0].Data.Time + settings.GoodWindow)
            {
                ResolveGroup(0, TimingResult.Miss, null);
                if (!IsCombatActive) return;
            }

            int index = active.FindIndex(group => group.Id == note.GroupId);
            if (index < 0)
                return;

            lastInputFrame = Time.frameCount;
            double error = judgedTime - active[index].Data.Time;
            var timing = RythmeLogic.GetTiming(error, settings);
            ResolveGroup(index, timing, note.Type);
        }

        private void ResolveGroup(int index, TimingResult timing, TypeOfEnum.NoteType? type)
        {
            var group = active[index];
            active.RemoveAt(index);

            foreach (var view in group.Views)
            {
                if (view == null) continue;
                view.ResetNote();
                PrefabPool.Release(view.gameObject);
            }

            // A group resolves once even when it contains both attack and defense.
            combatRuntime.ResolveNote(timing, type, group.HasDefense);
        }

        private static bool HasDefense(NoteGroupData group)
        {
            foreach (var note in group.Notes)
                if (note.Type == TypeOfEnum.NoteType.Defense) return true;
            return false;
        }

        private void ClearNotes()
        {
            foreach (var group in active)
            foreach (var view in group.Views)
            {
                if (view == null) continue;
                view.ResetNote();
                PrefabPool.Release(view.gameObject);
            }

            active.Clear();
        }

        protected override void OnPhaseEnd(CombatPhase phase)
        {
            currentPhase = null;
            initialized = false;
            ClearNotes();
            chart = null;

            if (visual != null)
                visual.HideCombat();

            base.OnPhaseEnd(phase);
        }
    }
}
