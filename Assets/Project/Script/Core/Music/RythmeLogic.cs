using System;
using System.Collections.Generic;
using Core.Data;
using Core.Utilities;
using UnityEngine;

namespace Core.Music
{
    public enum TimingResult
    {
        Miss,
        Good,
        VeryGood,
        Perfect
    }

    public static class RythmeLogic
    {
        public static TimingResult GetTiming(double error, RhythmSettingsData settings)
        {
            double distance = Math.Abs(error);
            if (distance <= settings.PerfectWindow) return TimingResult.Perfect;
            if (distance <= settings.VeryGoodWindow) return TimingResult.VeryGood;
            if (distance <= settings.GoodWindow) return TimingResult.Good;
            return TimingResult.Miss;
        }

        public static float GetProgress(double songTime, double targetTime, float approach)
        {
            return Mathf.Clamp01((float)((songTime - targetTime + approach) / approach));
        }

        // Copy and sort the authored chart; never mutate the ScriptableObject during play.
        public static List<NoteGroupData> BuildChart(MusicData music, double duration, bool allowDebug)
        {
            if (music == null || duration <= 0)
                return new List<NoteGroupData>();

            var groups = music.NoteGroupData;
            if ((groups == null || groups.Count == 0) && allowDebug)
                return GenerateDebugChart(duration, music.BPM);

            var result = new List<NoteGroupData>();
            if (groups == null)
                return result;

            var sorted = new List<NoteGroupData>();
            foreach (var group in groups)
            {
                if (group != null && !float.IsNaN(group.Time) && !float.IsInfinity(group.Time) &&
                    group.Time >= 0f && group.Time < duration && group.Notes != null)
                    sorted.Add(group);
            }

            sorted.Sort((a, b) => a.Time.CompareTo(b.Time));
            foreach (var group in sorted)
            {
                var options = new List<NoteData>(2);
                bool sameTime = result.Count > 0 && Mathf.Abs(result[result.Count - 1].Time - group.Time) < 0.001f;
                float time = group.Time;
                if (sameTime)
                {
                    var previous = result[result.Count - 1];
                    time = previous.Time;
                    options.AddRange(previous.Notes);
                    result.RemoveAt(result.Count - 1);
                }

                foreach (var note in group.Notes)
                {
                    if (note == null || float.IsNaN(note.Position.x) || float.IsNaN(note.Position.y) ||
                        float.IsInfinity(note.Position.x) || float.IsInfinity(note.Position.y) ||
                        (note.Type != TypeOfEnum.NoteType.Attack && note.Type != TypeOfEnum.NoteType.Defense))
                        continue;

                    if (options.Exists(other => other.Type == note.Type))
                        continue;

                    options.Add(new NoteData(note.Position, note.Type));
                }

                if (options.Count > 0)
                    result.Add(new NoteGroupData(time, options.ToArray()));
            }

            return result;
        }

        // Generic, evenly spaced practice chart, NOT an analysis of the audio.
        public static List<NoteGroupData> GenerateDebugChart(double duration, float bpm)
        {
            var result = new List<NoteGroupData>();
            if (duration <= 0 || double.IsNaN(duration) || double.IsInfinity(duration))
                return result;

            if (float.IsNaN(bpm) || float.IsInfinity(bpm) || bpm <= 0)
                bpm = 120f;

            float spacing = Mathf.Clamp(60f / bpm, 0.25f, 1.5f);
            var positions = new[]
            {
                new Vector2(.27f, .68f), new Vector2(.73f, .38f),
                new Vector2(.28f, .35f), new Vector2(.70f, .72f),
                new Vector2(.50f, .50f), new Vector2(.35f, .85f)
            };

            for (float time = 0.5f; time < duration - 0.18 && result.Count < 4000; time += spacing)
            {
                int i = result.Count;
                var position = positions[i % positions.Length];
                if (i % 5 == 4)
                {
                    var other = new Vector2(position.x < .5f ? .82f : .18f, position.y < .5f ? .78f : .22f);
                    result.Add(new NoteGroupData(time, new[]
                    {
                        new NoteData(position, TypeOfEnum.NoteType.Attack),
                        new NoteData(other, TypeOfEnum.NoteType.Defense)
                    }));
                }
                else
                {
                    var type = i % 7 == 6 ? TypeOfEnum.NoteType.Defense : TypeOfEnum.NoteType.Attack;
                    result.Add(new NoteGroupData(time, new[] { new NoteData(position, type) }));
                }
            }

            return result;
        }
    }
}
