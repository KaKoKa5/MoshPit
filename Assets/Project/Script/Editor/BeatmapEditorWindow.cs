using System;
using System.Collections.Generic;
using System.Reflection;
using Core.Data;
using Core.Music;
using Core.Utilities;
using UnityEditor;
using UnityEngine;

namespace MoshPit.Editor
{
    public sealed class BeatmapEditorWindow : EditorWindow
    {
        [SerializeField] private MusicData music;
        [SerializeField] private bool snapToBpm;
        [SerializeField] private TypeOfEnum.NoteType noteType;
        [SerializeField] private float cursorTime;
        [SerializeField] private float zoom = 1f;

        private int selected = -1;
        private int page;
        private float viewStart;
        private Vector2 scroll, listScroll;
        private AudioClip waveformClip;
        private float[] waveform;
        private Texture2D circleTexture;
        private bool playing;
        private double playStarted;
        private float playFrom;
        private string previewError;

        // Unity's internal audio preview API is only used in this editor assembly.
        private static readonly Type AudioUtil = FindAudioUtil();
        private const BindingFlags Flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        private static readonly MethodInfo PlayPreview = AudioUtil?.GetMethod("PlayPreviewClip", Flags,
            null, new[] { typeof(AudioClip), typeof(int), typeof(bool) }, null);
        private static readonly MethodInfo StopPreview = AudioUtil?.GetMethod("StopAllPreviewClips", Flags,
            null, Type.EmptyTypes, null);
        private static readonly MethodInfo PreviewSample = AudioUtil?.GetMethod("GetPreviewClipSamplePosition", Flags,
            null, Type.EmptyTypes, null);

        private static Type FindAudioUtil()
        {
            var direct = typeof(AudioImporter).Assembly.GetType("UnityEditor.AudioUtil");
            if (direct != null) return direct;
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                var type = assembly.GetType("UnityEditor.AudioUtil");
                if (type != null) return type;
            }
            return null;
        }

        private AudioClip Clip => music == null ? null : music.Clip;
        private float Length => Clip == null ? 0f : Clip.length;
        private List<NoteGroupData> Groups => music?.NoteGroupData ?? new List<NoteGroupData>();

        [MenuItem("Tools/MoshPit/Beatmap Editor")]
        public static void Open()
        {
            var window = GetWindow<BeatmapEditorWindow>("MoshPit Beatmap");
            window.minSize = new Vector2(560, 500);
            if (Selection.activeObject is MusicData data)
                window.SelectMusic(data);
            window.Show();
        }

        private void OnEnable()
        {
            EditorApplication.update += Tick;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            Undo.undoRedoPerformed += OnUndoRedo;
            if (music == null && Selection.activeObject is MusicData data)
                SelectMusic(data);
        }

        private void OnDisable()
        {
            StopAudio();
            EditorApplication.update -= Tick;
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            Undo.undoRedoPerformed -= OnUndoRedo;
            if (circleTexture != null)
                DestroyImmediate(circleTexture);
        }

        private void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingEditMode)
                StopAudio();
        }

        private void OnUndoRedo()
        {
            selected = -1;
            Repaint();
        }

        private void SelectMusic(MusicData data)
        {
            StopAudio();
            music = data;
            cursorTime = 0f;
            selected = -1;
            page = 0;
            viewStart = 0;
            waveformClip = null;
            waveform = null;
            previewError = null;
            Repaint();
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("MOSHPIT   /   BEATMAP EDITOR", EditorStyles.boldLabel);

            EditorGUI.BeginChangeCheck();
            var data = (MusicData)EditorGUILayout.ObjectField("Music Data", music, typeof(MusicData), false);
            if (EditorGUI.EndChangeCheck())
                SelectMusic(data);

            if (music == null)
            {
                EditorGUILayout.HelpBox("Select a MusicData asset, or create one from Assets > Create > Music Data.", MessageType.Info);
                return;
            }

            scroll = EditorGUILayout.BeginScrollView(scroll);

            var serialized = new SerializedObject(music);
            serialized.Update();
            var oldClip = Clip;
            EditorGUILayout.PropertyField(serialized.FindProperty("<MusicName>k__BackingField"), new GUIContent("Track Name"));
            EditorGUILayout.PropertyField(serialized.FindProperty("<Clip>k__BackingField"), new GUIContent("Audio Clip"));
            EditorGUILayout.PropertyField(serialized.FindProperty("<BPM>k__BackingField"), new GUIContent("BPM"));
            serialized.ApplyModifiedProperties();

            if (oldClip != Clip)
            {
                StopAudio();
                cursorTime = 0;
                selected = -1;
                viewStart = 0;
                waveformClip = null;
                waveform = null;
            }

            if (Clip == null)
            {
                EditorGUILayout.HelpBox("Assign an AudioClip first. Your authored notes remain saved in the MusicData.", MessageType.Warning);
                EditorGUILayout.EndScrollView();
                return;
            }

            using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
            {
                DrawTransport();
                DrawTimeline();

                EditorGUILayout.Space(8);
                EditorGUILayout.LabelField("Place circles", EditorStyles.boldLabel);

                noteType = (TypeOfEnum.NoteType)GUILayout.Toolbar((int)noteType, new[] { "ATTACK (red)", "DEFENSE (blue)" });
                EditorGUILayout.BeginHorizontal();
                snapToBpm = EditorGUILayout.ToggleLeft("Snap to BPM", snapToBpm, GUILayout.Width(120));
                if (GUILayout.Button("New group"))
                    selected = -1;
                if (GUILayout.Button("Save asset"))
                    AssetDatabase.SaveAssets();
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.HelpBox("Click the arena to place a circle at the playhead. While paused, select a group and add the other color to make an attack/defense choice. Positions use normalized coordinates.", MessageType.Info);
                DrawArena();
                DrawSelected();
                DrawGroupList();
                DrawUtilities();

                EditorGUILayout.Space(8);
                serialized.Update();
                EditorGUILayout.PropertyField(serialized.FindProperty("<SectionData>k__BackingField"), new GUIContent("Musical sections"), true);
                serialized.ApplyModifiedProperties();
            }

            if (EditorApplication.isPlayingOrWillChangePlaymode)
                EditorGUILayout.HelpBox("Stop Play Mode before editing a beatmap.", MessageType.Info);

            EditorGUILayout.EndScrollView();
        }

        private void DrawTransport()
        {
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button(playing ? "Pause" : "Play", GUILayout.Width(90)))
            {
                if (playing) StopAudio();
                else PlayAt(cursorTime >= Length ? 0 : cursorTime);
            }
            if (GUILayout.Button("Restart", GUILayout.Width(90)))
            {
                if (playing) PlayAt(0f);
                else Seek(0f);
            }

            EditorGUILayout.LabelField($"{cursorTime:F3} / {Length:F3} s", GUILayout.MinWidth(120));
            float newTime = EditorGUILayout.DelayedFloatField(cursorTime, GUILayout.Width(85));
            if (!Mathf.Approximately(newTime, cursorTime))
                Seek(newTime);
            EditorGUILayout.EndHorizontal();

            float slider = GUILayout.HorizontalSlider(cursorTime, 0f, Length);
            if (Mathf.Abs(slider - cursorTime) > 0.0001f)
                Seek(slider);

            if (!string.IsNullOrEmpty(previewError))
                EditorGUILayout.HelpBox(previewError, MessageType.Warning);
        }

        private void DrawTimeline()
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Timeline", EditorStyles.boldLabel, GUILayout.Width(70));
            zoom = EditorGUILayout.Slider("Zoom", zoom, 1, 16);
            EditorGUILayout.EndHorizontal();

            float range = Mathf.Max(.001f, Length / zoom);
            float maxStart = Mathf.Max(0f, Length - range);
            viewStart = Mathf.Clamp(viewStart, 0f, maxStart);
            if (maxStart > 0f)
                viewStart = GUILayout.HorizontalSlider(viewStart, 0, maxStart);

            if (waveformClip != Clip)
                RebuildWaveform();

            Rect rect = GUILayoutUtility.GetRect(200, 104, GUILayout.ExpandWidth(true));
            EditorGUI.DrawRect(rect, new Color(.09f, .10f, .13f));
            var grid = new Color(.25f, .27f, .32f);
            if (waveform != null && waveform.Length > 0)
            {
                int columns = Mathf.Max(1, Mathf.FloorToInt(rect.width));
                for (int x = 0; x < columns; x++)
                {
                    float t = viewStart + range * x / columns;
                    int i = Mathf.Clamp(Mathf.FloorToInt(t / Length * waveform.Length), 0, waveform.Length - 1);
                    float h = waveform[i] * rect.height * .44f;
                    EditorGUI.DrawRect(new Rect(rect.x + x, rect.center.y - h, 1, h * 2), grid);
                }
            }

            float beat = music.BPM > 0 && !float.IsNaN(music.BPM) && !float.IsInfinity(music.BPM) ? 60f / music.BPM : 0f;
            if (beat >= .05f && range / beat < 200)
            {
                float t = Mathf.Ceil(viewStart / beat) * beat;
                for (int i = 0; i < 201 && t <= viewStart + range; i++, t += beat)
                {
                    float x = rect.x + (t - viewStart) / range * rect.width;
                    EditorGUI.DrawRect(new Rect(x, rect.y, 1, rect.height), new Color(1, 1, 1, .10f));
                }
            }

            var groups = Groups;
            for (int i = 0; i < groups.Count; i++)
            {
                var group = groups[i];
                if (group == null || group.Time < viewStart || group.Time > viewStart + range) continue;
                float x = rect.x + (group.Time - viewStart) / range * rect.width;
                bool attack = ContainsType(group, TypeOfEnum.NoteType.Attack);
                bool defense = ContainsType(group, TypeOfEnum.NoteType.Defense);
                if (attack) EditorGUI.DrawRect(new Rect(x - 2, rect.y + 3, 4, rect.height * .45f), AttackColor);
                if (defense) EditorGUI.DrawRect(new Rect(x - 2, rect.center.y, 4, rect.height * .45f), DefenseColor);
                if (i == selected) EditorGUI.DrawRect(new Rect(x - 3, rect.y, 6, 3), Color.white);
            }

            if (cursorTime >= viewStart && cursorTime <= viewStart + range)
            {
                float x = rect.x + (cursorTime - viewStart) / range * rect.width;
                EditorGUI.DrawRect(new Rect(x, rect.y, 2, rect.height), Color.yellow);
            }

            var evt = Event.current;
            if (GUI.enabled && evt.type == EventType.MouseDown && evt.button == 0 && rect.Contains(evt.mousePosition))
            {
                float time = viewStart + Mathf.Clamp01((evt.mousePosition.x - rect.x) / rect.width) * range;
                int closest = -1;
                float distance = range / Mathf.Max(1, rect.width) * 7f;
                for (int i = 0; i < groups.Count; i++)
                {
                    if (groups[i] == null) continue;
                    float d = Mathf.Abs(groups[i].Time - time);
                    if (d <= distance) { distance = d; closest = i; }
                }

                if (closest >= 0)
                    SelectGroup(closest);
                else
                    Seek(time);
                evt.Use();
            }

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField($"{viewStart:F2}s  -  {viewStart + range:F2}s", EditorStyles.miniLabel);
            if (waveform == null && GUILayout.Button("Rebuild waveform", GUILayout.Width(150)))
                RebuildWaveform();
            EditorGUILayout.EndHorizontal();
        }

        private static readonly Color AttackColor = new(.95f, .18f, .25f);
        private static readonly Color DefenseColor = new(.18f, .5f, 1f);

        private void DrawArena()
        {
            Rect rect = GUILayoutUtility.GetRect(200, 270, GUILayout.ExpandWidth(true));
            EditorGUI.DrawRect(rect, new Color(.08f, .09f, .12f));
            var placement = new Rect(rect.x + 24, rect.y + 24, Mathf.Max(1, rect.width - 48), rect.height - 48);
            EditorGUI.DrawRect(placement, new Color(.12f, .13f, .17f));
            for (int i = 1; i < 4; i++)
            {
                EditorGUI.DrawRect(new Rect(rect.x + rect.width * i / 4f, rect.y, 1, rect.height), new Color(1, 1, 1, .08f));
                EditorGUI.DrawRect(new Rect(rect.x, rect.y + rect.height * i / 4f, rect.width, 1), new Color(1, 1, 1, .08f));
            }

            var groups = Groups;
            if (selected >= 0 && selected < groups.Count && !playing)
                DrawGroup(placement, groups[selected], 1f);
            else
            {
                foreach (var group in groups)
                {
                    if (group == null) continue;
                    float distance = Mathf.Abs(group.Time - cursorTime);
                    if (distance <= .16f)
                        DrawGroup(placement, group, Mathf.Lerp(1f, .35f, distance / .16f));
                }
            }

            var evt = Event.current;
            if (GUI.enabled && evt.type == EventType.MouseDown && evt.button == 0 && rect.Contains(evt.mousePosition))
            {
                var pos = new Vector2(Mathf.Clamp01((evt.mousePosition.x - placement.x) / placement.width),
                    Mathf.Clamp01(1f - (evt.mousePosition.y - placement.y) / placement.height));
                PlaceNote(pos);
                evt.Use();
            }
        }

        private void DrawGroup(Rect rect, NoteGroupData group, float opacity)
        {
            if (group?.Notes == null)
                return;

            if (circleTexture == null)
            {
                circleTexture = new Texture2D(64, 64, TextureFormat.RGBA32, false);
                circleTexture.hideFlags = HideFlags.HideAndDontSave;
                var pixels = new Color32[64 * 64];
                for (int y = 0; y < 64; y++)
                for (int x = 0; x < 64; x++)
                {
                    float radius = Vector2.Distance(new Vector2(x, y), new Vector2(31.5f, 31.5f));
                    pixels[y * 64 + x] = new Color32(255, 255, 255, (byte)(radius <= 30f ? 255 : 0));
                }
                circleTexture.SetPixels32(pixels);
                circleTexture.Apply();
            }

            foreach (var note in group.Notes)
            {
                if (note == null) continue;
                float size = 44f;
                var center = new Vector2(rect.x + Mathf.Clamp01(note.Position.x) * rect.width,
                    rect.y + (1f - Mathf.Clamp01(note.Position.y)) * rect.height);
                var target = new Rect(center.x - size / 2, center.y - size / 2, size, size);
                var oldColor = GUI.color;
                Color color = note.Type == TypeOfEnum.NoteType.Attack ? AttackColor : DefenseColor;
                color.a = opacity;
                GUI.color = color;
                GUI.DrawTexture(target, circleTexture, ScaleMode.StretchToFill);
                GUI.color = oldColor;
                GUI.Label(target, note.Type == TypeOfEnum.NoteType.Attack ? "HIT" : "BLOCK",
                    new GUIStyle(EditorStyles.whiteMiniLabel) { alignment = TextAnchor.MiddleCenter });
            }
        }

        private static bool ContainsType(NoteGroupData group, TypeOfEnum.NoteType type)
        {
            if (group?.Notes == null) return false;
            foreach (var note in group.Notes)
                if (note != null && note.Type == type) return true;
            return false;
        }

        private void PlaceNote(Vector2 position)
        {
            var groups = new List<NoteGroupData>(Groups);
            int index = !playing && selected >= 0 && selected < groups.Count ? selected : -1;
            float time = index >= 0 ? groups[index].Time : cursorTime;
            if (index < 0 && snapToBpm && music.BPM > 0 && !float.IsInfinity(music.BPM))
            {
                float beat = 60f / music.BPM;
                time = Mathf.Round(time / beat) * beat;
            }
            time = Mathf.Clamp(time, 0f, Mathf.Max(0, Length - .001f));

            if (index < 0)
                index = groups.FindIndex(group => group != null && Mathf.Abs(group.Time - time) < .001f);

            var options = new List<NoteData>();
            if (index >= 0 && groups[index]?.Notes != null)
            {
                foreach (var note in groups[index].Notes)
                    if (note != null && note.Type != noteType) options.Add(note);
            }
            options.Add(new NoteData(position, noteType));

            if (index >= 0) groups.RemoveAt(index);
            var replacement = new NoteGroupData(time, options.ToArray());
            groups.Add(replacement);
            Commit(groups, replacement, "Place note");
        }

        private void DrawSelected()
        {
            var groups = Groups;
            if (selected < 0 || selected >= groups.Count || groups[selected] == null)
                return;

            var group = groups[selected];
            EditorGUILayout.LabelField($"Selected group #{selected + 1}", EditorStyles.boldLabel);
            if (group.Notes != null && group.Notes.Length == 2 && group.Notes[0] != null && group.Notes[1] != null &&
                Vector2.Distance(group.Notes[0].Position, group.Notes[1].Position) < .20f)
                EditorGUILayout.HelpBox("The two choices are close together; move one so both circles remain clickable.", MessageType.Warning);
            float time = EditorGUILayout.DelayedFloatField("Impact (seconds)", group.Time);

            if (!Mathf.Approximately(time, group.Time))
            {
                var copy = new List<NoteGroupData>(groups);
                copy.RemoveAt(selected);
                time = Mathf.Clamp(time, 0, Mathf.Max(0, Length - .001f));
                var options = new List<NoteData>(group.Notes ?? Array.Empty<NoteData>());
                var otherIndex = copy.FindIndex(other => other != null && Mathf.Abs(other.Time - time) < .001f);
                if (otherIndex >= 0)
                {
                    foreach (var note in copy[otherIndex].Notes ?? Array.Empty<NoteData>())
                        if (note != null && !options.Exists(option => option != null && option.Type == note.Type))
                            options.Add(note);
                    copy.RemoveAt(otherIndex);
                }

                var replacement = new NoteGroupData(time, options.ToArray());
                copy.Add(replacement);
                Commit(copy, replacement, "Move group");
                return;
            }

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Remove attack"))
                RemoveType(TypeOfEnum.NoteType.Attack);
            if (GUILayout.Button("Remove defense"))
                RemoveType(TypeOfEnum.NoteType.Defense);
            if (GUILayout.Button("Delete group"))
            {
                var copy = new List<NoteGroupData>(groups);
                if (selected >= 0 && selected < copy.Count)
                    copy.RemoveAt(selected);
                Commit(copy, null, "Delete group");
            }
            EditorGUILayout.EndHorizontal();
        }

        private void RemoveType(TypeOfEnum.NoteType type)
        {
            var groups = new List<NoteGroupData>(Groups);
            if (selected < 0 || selected >= groups.Count)
                return;
            var group = groups[selected];
            var options = new List<NoteData>(group.Notes ?? Array.Empty<NoteData>());
            options.RemoveAll(note => note == null || note.Type == type);
            groups.RemoveAt(selected);
            NoteGroupData replacement = options.Count > 0 ? new NoteGroupData(group.Time, options.ToArray()) : null;
            if (replacement != null) groups.Add(replacement);
            Commit(groups, replacement, "Remove note");
        }

        private void DrawGroupList()
        {
            var groups = Groups;
            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField($"{groups.Count} note groups", EditorStyles.boldLabel);

            const int perPage = 40;
            int pages = Mathf.Max(1, Mathf.CeilToInt(groups.Count / (float)perPage));
            page = Mathf.Clamp(page, 0, pages - 1);
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("<", GUILayout.Width(35))) page = Mathf.Max(0, page - 1);
            EditorGUILayout.LabelField($"Page {page + 1}/{pages}");
            if (GUILayout.Button(">", GUILayout.Width(35))) page = Mathf.Min(pages - 1, page + 1);
            EditorGUILayout.EndHorizontal();

            listScroll = EditorGUILayout.BeginScrollView(listScroll, GUILayout.Height(150));
            for (int i = page * perPage; i < Mathf.Min(groups.Count, (page + 1) * perPage); i++)
            {
                var group = groups[i];
                if (group == null) continue;
                bool attack = ContainsType(group, TypeOfEnum.NoteType.Attack);
                bool defense = ContainsType(group, TypeOfEnum.NoteType.Defense);
                string type = attack && defense ? "ATTACK / DEFENSE" : attack ? "ATTACK" : "DEFENSE";
                if (GUILayout.Button($"{(i == selected ? "> " : "   ")}{i + 1:000}   {group.Time:F3}s   {type}"))
                    SelectGroup(i);
            }
            EditorGUILayout.EndScrollView();
        }

        private void DrawUtilities()
        {
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Generate practice chart"))
            {
                if (Groups.Count == 0 || EditorUtility.DisplayDialog("Replace chart?",
                        "This creates evenly spaced practice notes from the BPM, not a beat analysis.", "Replace", "Cancel"))
                    Commit(RythmeLogic.GenerateDebugChart(Length, music.BPM), null, "Generate practice chart");
            }

            if (GUILayout.Button("Clear all notes") &&
                EditorUtility.DisplayDialog("Clear chart?", "Remove every note group? Undo is available.", "Clear", "Cancel"))
                Commit(new List<NoteGroupData>(), null, "Clear chart");
            EditorGUILayout.EndHorizontal();
        }

        private void Commit(List<NoteGroupData> groups, NoteGroupData selection, string undoName)
        {
            Undo.RecordObject(music, undoName);
            groups.RemoveAll(group => group == null);
            groups.Sort((a, b) => a.Time.CompareTo(b.Time));
            music.ReplaceBeatmap(groups);
            EditorUtility.SetDirty(music);
            selected = selection == null ? -1 : groups.IndexOf(selection);
            if (selected >= 0)
            {
                page = selected / 40;
                if (!playing) cursorTime = selection.Time;
            }
            Repaint();
        }

        private void SelectGroup(int index)
        {
            var groups = Groups;
            if (index < 0 || index >= groups.Count || groups[index] == null)
                return;

            StopAudio();
            selected = index;
            cursorTime = Mathf.Clamp(groups[index].Time, 0, Length);
            page = selected / 40;
        }

        private void RebuildWaveform()
        {
            waveformClip = Clip;
            waveform = null;
            if (Clip == null || Clip.samples <= 0 || Clip.channels <= 0)
                return;

            // Sample a bounded number of small windows instead of allocating the whole song.
            if (Clip.loadState == AudioDataLoadState.Unloaded)
            {
                try { Clip.LoadAudioData(); }
                catch (Exception) { return; }
            }
            const int columns = 512;
            int frames = Mathf.Min(256, Clip.samples);
            var buffer = new float[frames * Clip.channels];
            var result = new float[columns];
            for (int i = 0; i < columns; i++)
            {
                int offset = Mathf.RoundToInt((Clip.samples - frames) * (i / (float)(columns - 1)));
                try { if (!Clip.GetData(buffer, offset)) return; }
                catch (Exception) { return; }
                float peak = 0;
                foreach (float sample in buffer)
                    peak = Mathf.Max(peak, Mathf.Abs(sample));
                result[i] = Mathf.Clamp01(peak);
            }

            waveform = result;
        }

        private void Seek(float time)
        {
            selected = -1;
            cursorTime = Mathf.Clamp(time, 0f, Length);
            if (playing)
            {
                if (cursorTime >= Length) StopAudio();
                else PlayAt(cursorTime);
            }
        }

        private void PlayAt(float time)
        {
            StopAudio();
            if (Clip == null || Length <= 0 || PlayPreview == null || StopPreview == null)
            {
                previewError = "Audio preview API is unavailable. You can still scrub and place notes.";
                return;
            }
            try
            {
                cursorTime = Mathf.Clamp(time, 0, Mathf.Max(0, Length - .001f));
                int sample = Mathf.Clamp(Mathf.FloorToInt(cursorTime * Clip.frequency), 0, Clip.samples - 1);
                PlayPreview.Invoke(null, new object[] { Clip, sample, false });
                playFrom = cursorTime;
                playStarted = EditorApplication.timeSinceStartup;
                previewError = null;
                playing = true;
                selected = -1;
            }
            catch (Exception exception)
            {
                previewError = "Cannot play preview: " + exception.GetBaseException().Message;
                playing = false;
            }
        }

        private void StopAudio()
        {
            if (playing)
            {
                try { StopPreview?.Invoke(null, null); }
                catch (Exception) { }
            }
            playing = false;
        }

        private void Tick()
        {
            if (!playing)
                return;
            if (Clip == null)
            {
                StopAudio();
                return;
            }

            float estimate = playFrom + (float)(EditorApplication.timeSinceStartup - playStarted);
            float position = estimate;
            try
            {
                if (PreviewSample?.Invoke(null, null) is int sample && sample > 0)
                {
                    float audible = sample / (float)Clip.frequency;
                    if (audible >= playFrom && Mathf.Abs(audible - estimate) < 1f)
                        position = audible;
                }
            }
            catch (Exception) { }

            cursorTime = Mathf.Clamp(position, 0, Length);
            if (estimate >= Length + .1f || cursorTime >= Length)
            {
                cursorTime = Length;
                StopAudio();
            }

            float range = Length / Mathf.Max(1f, zoom);
            if (cursorTime > viewStart + range || cursorTime < viewStart)
                viewStart = Mathf.Clamp(cursorTime - range * .15f, 0, Mathf.Max(0, Length - range));

            Repaint();
        }
    }
}
