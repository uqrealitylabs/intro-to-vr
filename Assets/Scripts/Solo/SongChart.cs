using System;
using System.Collections.Generic;
using UnityEngine;

namespace IntroToVR.Boxing
{
    [Serializable]
    public struct SongChartNote
    {
        public const int LaneCount = 5;

        public float time;
        public HandSide hand;
        public PunchType punch;
        /// <summary>Hidden lane 0..4 across the ring. Negative = derive from hand.</summary>
        public int lane;
        public string comboName;

        public SongChartNote(
            float time, HandSide hand, PunchType punch, int lane = -1, string comboName = null)
        {
            this.time = time;
            this.hand = hand;
            this.punch = punch;
            this.lane = lane >= 0 ? Mathf.Clamp(lane, 0, LaneCount - 1) : DefaultLane(hand);
            this.comboName = comboName;
        }

        public PunchCue ToCue() => new(hand, punch);

        public static int DefaultLane(HandSide hand) => hand == HandSide.Left ? 1 : 3;

        /// <summary>
        /// Fan across all 5 arc lanes. Hand only nudges — never collapses to 2 columns.
        /// </summary>
        public static int LaneForCue(PunchCue cue, int salt)
        {
            // Primary: walk 0→4 so the ring fills evenly as the song plays.
            int lane = Mod(salt * 2 + (int)cue.Punch, LaneCount);

            // Light nudge toward the cue hand without locking a side.
            if (cue.Hand == HandSide.Left && lane == 4)
                lane = 0;
            else if (cue.Hand == HandSide.Right && lane == 0)
                lane = 4;

            return lane;
        }

        static int Mod(int value, int modulus)
        {
            int m = value % modulus;
            return m < 0 ? m + modulus : m;
        }
    }

    [Serializable]
    public sealed class SongChart
    {
        public string trackUrl;
        public string displayName;
        public float duration = 32f;
        public SongChartNote[] notes = Array.Empty<SongChartNote>();

        public int NoteCount => notes?.Length ?? 0;
    }

    /// <summary>
    /// Resolves SoundCloud track URLs to charts (+ optional local AudioClip stand-ins).
    /// </summary>
    [CreateAssetMenu(menuName = "IntroToVR/Song Chart Catalog", fileName = "SongChartCatalog")]
    public sealed class SongChartCatalog : ScriptableObject
    {
        public const string ResourcesPath = "Solo/SongChartCatalog";

        [Serializable]
        public sealed class Entry
        {
            public string trackUrl;
            public string displayName;
            public AudioClip clip;
            public TextAsset chartJson;
        }

        [SerializeField] Entry[] m_Entries = Array.Empty<Entry>();
        [SerializeField] float m_FallbackBpm = 120f;
        [SerializeField] int m_FallbackNotes = 32;

        public static SongChartCatalog Load() =>
            Resources.Load<SongChartCatalog>(ResourcesPath);

        public bool TryResolve(string trackUrl, out SongChart chart, out AudioClip clip)
        {
            chart = null;
            clip = null;
            if (m_Entries != null)
            {
                for (int i = 0; i < m_Entries.Length; i++)
                {
                    Entry entry = m_Entries[i];
                    if (entry == null || !UrlsMatch(entry.trackUrl, trackUrl))
                        continue;

                    clip = entry.clip;
                    chart = entry.chartJson != null
                        ? SongChartJson.Parse(entry.chartJson.text)
                        : null;
                    if (chart != null)
                    {
                        if (string.IsNullOrEmpty(chart.trackUrl))
                            chart.trackUrl = entry.trackUrl;
                        if (string.IsNullOrEmpty(chart.displayName))
                            chart.displayName = entry.displayName;
                        return true;
                    }
                }
            }

            string slug = MusicSlug(trackUrl);
            if (TryLoadChartFromResources(trackUrl, slug, out chart))
                return true;

            chart = BuildFallback(trackUrl, m_FallbackBpm, m_FallbackNotes);
            return chart != null;
        }

        /// <summary>Works even when no ScriptableObject asset has been baked yet.</summary>
        public static bool TryResolveUrl(string trackUrl, out SongChart chart, out AudioClip clip) =>
            TryResolveTrack(trackUrl, null, out chart, out clip);

        public static bool TryResolveTrack(
            string trackUrl, string displayName, out SongChart chart, out AudioClip clip)
        {
            clip = null;
            string slug = MusicSlug(trackUrl);
            if (string.IsNullOrEmpty(slug) && !string.IsNullOrEmpty(displayName))
                slug = SnakeCase(displayName);

            SongChartCatalog catalog = Load();
            if (catalog != null && catalog.TryResolve(trackUrl, out chart, out clip))
            {
                // Catalog fallback has no title — prefer the picker track name.
                if (chart != null
                    && !string.IsNullOrEmpty(displayName)
                    && (string.IsNullOrEmpty(chart.displayName)
                        || chart.displayName == "Chart"
                        || chart.displayName == "Fallback Groove"))
                    chart.displayName = displayName;
                return true;
            }

            if (TryLoadChartFromResources(trackUrl, slug, out chart))
                return true;

            chart = BuildFallback(trackUrl, 120f, 32, displayName);
            return chart != null;
        }

        public static string MusicSlug(string trackUrl)
        {
            if (string.IsNullOrEmpty(trackUrl))
                return null;
            string path = trackUrl.Trim().TrimEnd('/');
            int slash = path.LastIndexOf('/');
            string leaf = slash >= 0 ? path.Substring(slash + 1) : path;
            if (string.IsNullOrEmpty(leaf))
                return null;
            return leaf.Replace('-', '_').ToLowerInvariant();
        }

        public static string SnakeCase(string title)
        {
            if (string.IsNullOrEmpty(title))
                return null;
            var sb = new System.Text.StringBuilder(title.Length);
            foreach (char raw in title.Trim().ToLowerInvariant())
            {
                if (raw == '\'' || raw == '\u2019')
                    continue;
                if (char.IsLetterOrDigit(raw))
                {
                    sb.Append(raw);
                    continue;
                }

                if (sb.Length > 0 && sb[sb.Length - 1] != '_')
                    sb.Append('_');
            }

            while (sb.Length > 0 && sb[sb.Length - 1] == '_')
                sb.Length--;
            return sb.Length == 0 ? null : sb.ToString();
        }

        static bool TryLoadChartFromResources(string trackUrl, string slug, out SongChart chart)
        {
            chart = null;
            TextAsset[] files = Resources.LoadAll<TextAsset>("Solo/Charts");
            if (files == null || files.Length == 0)
                return false;

            if (string.IsNullOrEmpty(slug))
                slug = MusicSlug(trackUrl);

            for (int i = 0; i < files.Length; i++)
            {
                TextAsset file = files[i];
                // Skip non-JSON TextAssets (e.g. a README mistakenly left under Resources).
                if (file == null || !LooksLikeChartJson(file.text))
                    continue;

                // Prefer Resources filename match: eye_of_the_tiger.json → name "eye_of_the_tiger".
                if (!string.IsNullOrEmpty(slug)
                    && string.Equals(file.name, slug, StringComparison.OrdinalIgnoreCase))
                {
                    chart = SongChartJson.Parse(file.text);
                    if (chart != null)
                        return true;
                }

                SongChart parsed = SongChartJson.Parse(file.text);
                if (parsed == null)
                    continue;
                if (UrlsMatch(parsed.trackUrl, trackUrl)
                    || (!string.IsNullOrEmpty(slug) && string.Equals(MusicSlug(parsed.trackUrl), slug,
                        StringComparison.OrdinalIgnoreCase)))
                {
                    chart = parsed;
                    return true;
                }
            }

            return false;
        }

        static bool LooksLikeChartJson(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;
            string t = text.TrimStart();
            return t.Length > 0 && t[0] == '{';
        }

        public const float AuthoredWindowSeconds = 10f;
        public const float SessionSeconds = 180f;
        /// <summary>Music/cue-in before the first block is allowed to spawn.</summary>
        public const float CueInSeconds = 15f;

        /// <summary>Stable seed from song identity (slug / title) — same song ⇒ same sequence.</summary>
        public static int SeedForSong(string trackUrl, string displayName = null)
        {
            string key = MusicSlug(trackUrl) ?? SnakeCase(displayName) ?? trackUrl ?? "song";
            return unchecked((int)HashUrl(key));
        }

        public static bool TryLoadAuthored(string trackUrl, string displayName, out SongChart chart)
        {
            chart = null;
            string slug = MusicSlug(trackUrl);
            if (string.IsNullOrEmpty(slug))
                slug = SnakeCase(displayName);

            SongChartCatalog catalog = Load();
            if (catalog != null && catalog.TryGetAuthoredEntry(trackUrl, out chart))
                return true;

            return TryLoadChartFromResources(trackUrl, slug, out chart);
        }

        bool TryGetAuthoredEntry(string trackUrl, out SongChart chart)
        {
            chart = null;
            if (m_Entries == null)
                return false;

            for (int i = 0; i < m_Entries.Length; i++)
            {
                Entry entry = m_Entries[i];
                if (entry == null || entry.chartJson == null || !UrlsMatch(entry.trackUrl, trackUrl))
                    continue;

                chart = SongChartJson.Parse(entry.chartJson.text);
                if (chart != null)
                    return true;
            }

            return false;
        }

        public static SongChart BuildFallback(
            string trackUrl, float bpm, int noteCount, string displayName = null)
        {
            float beat = 60f / Mathf.Max(40f, bpm);
            int seed = SeedForSong(trackUrl, displayName);
            var notes = new List<SongChartNote>(noteCount);
            var seq = new PunchSequenceGenerator(seed, DifficultySettings.UseBoxerMoves);
            for (int i = 0; i < Mathf.Max(1, noteCount); i++)
            {
                PunchCue cue = seq.Next();
                notes.Add(new SongChartNote(
                    (i + 1) * beat, cue.Hand, cue.Punch,
                    SongChartNote.LaneForCue(cue, seed + i), seq.CurrentComboName));
            }

            return new SongChart
            {
                trackUrl = trackUrl ?? string.Empty,
                displayName = string.IsNullOrEmpty(displayName) ? "Chart" : displayName,
                duration = (noteCount + 2) * beat,
                notes = notes.ToArray(),
            };
        }

        /// <summary>
        /// Song + difficulty seeded sequence. Optional chart JSON only supplies the first
        /// <paramref name="authoredSeconds"/>; the rest uses boxing combos (not hardcoded charts).
        /// </summary>
        public static SongChart BuildPlayableSession(
            string trackUrl,
            string displayName,
            SongChart authoredIntro = null,
            float authoredSeconds = AuthoredWindowSeconds,
            float sessionSeconds = SessionSeconds,
            float bpm = 120f)
        {
            float beat = DifficultySettings.NoteInterval * (120f / Mathf.Max(40f, bpm));
            int seed = SeedForSong(trackUrl, displayName)
                ^ ((int)DifficultySettings.Current * 397);
            var notes = new List<SongChartNote>(512);
            bool keptAuthored = false;

            if (authoredIntro?.notes != null)
            {
                for (int i = 0; i < authoredIntro.notes.Length; i++)
                {
                    SongChartNote n = authoredIntro.notes[i];
                    if (n.time > authoredSeconds)
                        continue;
                    // JSON may omit lane (JsonUtility → 0); always place intros on song lanes.
                    n.lane = SongChartNote.LaneForCue(n.ToCue(), seed + i);
                    notes.Add(n);
                    keptAuthored = true;
                }
            }

            float t = keptAuthored ? authoredSeconds : 0f;
            if (notes.Count > 0)
                t = Mathf.Max(t, notes[notes.Count - 1].time + beat * 0.5f);
            else
                t = beat;

            var seq = new PunchSequenceGenerator(seed, DifficultySettings.UseBoxerMoves);
            int gen = 0;
            while (t <= sessionSeconds)
            {
                PunchCue cue = seq.Next();
                if (DifficultySettings.Current == GameDifficulty.Easy
                    && cue.Punch == PunchType.Uppercut
                    && (gen & 1) == 0)
                {
                    cue = new PunchCue(cue.Hand, PunchType.Jab);
                }

                notes.Add(new SongChartNote(
                    t, cue.Hand, cue.Punch,
                    SongChartNote.LaneForCue(cue, seed + gen), seq.CurrentComboName));
                t += beat;
                gen++;
            }

            // Cue-in: music plays first; shift every note so blocks start after CueInSeconds.
            for (int i = 0; i < notes.Count; i++)
            {
                SongChartNote n = notes[i];
                n.time += CueInSeconds;
                notes[i] = n;
            }

            return new SongChart
            {
                trackUrl = trackUrl ?? string.Empty,
                displayName = string.IsNullOrEmpty(displayName)
                    ? (authoredIntro?.displayName ?? "Chart")
                    : displayName,
                duration = sessionSeconds + CueInSeconds,
                notes = notes.ToArray(),
            };
        }

        static bool UrlsMatch(string a, string b)
        {
            if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b))
                return false;
            return string.Equals(Normalize(a), Normalize(b), StringComparison.OrdinalIgnoreCase);
        }

        static string Normalize(string url) =>
            url.Trim().TrimEnd('/').ToLowerInvariant();

        static uint HashUrl(string url)
        {
            unchecked
            {
                uint h = 2166136261u;
                if (url == null)
                    return h;
                for (int i = 0; i < url.Length; i++)
                    h = (h ^ url[i]) * 16777619u;
                return h;
            }
        }
    }

    public static class SongChartJson
    {
        [Serializable]
        class File
        {
            public string trackUrl;
            public string displayName;
            public float duration;
            public Note[] notes;
        }

        [Serializable]
        class Note
        {
            public float time;
            public string hand;
            public string punch;
            public int lane = -1;
            public string comboName;
        }

        public static SongChart Parse(string json)
        {
            if (string.IsNullOrEmpty(json))
                return null;

            string trimmed = json.TrimStart();
            if (trimmed.Length == 0 || trimmed[0] != '{')
                return null;

            File file;
            try
            {
                file = JsonUtility.FromJson<File>(json);
            }
            catch (ArgumentException)
            {
                return null;
            }

            if (file?.notes == null || file.notes.Length == 0)
                return null;

            var notes = new SongChartNote[file.notes.Length];
            for (int i = 0; i < file.notes.Length; i++)
            {
                Note n = file.notes[i];
                notes[i] = new SongChartNote(
                    n.time,
                    ParseHand(n.hand),
                    ParsePunch(n.punch),
                    n.lane,
                    n.comboName);
            }

            Array.Sort(notes, (a, b) => a.time.CompareTo(b.time));
            return new SongChart
            {
                trackUrl = file.trackUrl ?? string.Empty,
                displayName = file.displayName ?? "Chart",
                duration = file.duration > 0f ? file.duration : notes[^1].time + 2f,
                notes = notes,
            };
        }

        static HandSide ParseHand(string value) =>
            string.Equals(value, "right", StringComparison.OrdinalIgnoreCase)
                ? HandSide.Right
                : HandSide.Left;

        static PunchType ParsePunch(string value)
        {
            if (string.Equals(value, "hook", StringComparison.OrdinalIgnoreCase))
                return PunchType.Hook;
            if (string.Equals(value, "uppercut", StringComparison.OrdinalIgnoreCase))
                return PunchType.Uppercut;
            return PunchType.Jab;
        }
    }

    public enum GameDifficulty
    {
        Easy = 0,
        Normal = 1,
        Hard = 2,
    }

    public static class DifficultySettings
    {
        public const string PrefsKey = "Boxing.Difficulty";

        public static GameDifficulty Current
        {
            get => (GameDifficulty)Mathf.Clamp(PlayerPrefs.GetInt(PrefsKey, (int)GameDifficulty.Normal), 0, 2);
            set
            {
                PlayerPrefs.SetInt(PrefsKey, (int)value);
                PlayerPrefs.Save();
            }
        }

        public static string Label => Current switch
        {
            GameDifficulty.Easy => "EASY",
            GameDifficulty.Hard => "HARD",
            _ => "NORMAL",
        };

        public static float LeadTime => Current switch
        {
            GameDifficulty.Easy => 2.8f,
            GameDifficulty.Hard => 1.15f,
            _ => 2f,
        };

        public static float PlaybackPitch => Current switch
        {
            GameDifficulty.Easy => 0.9f,
            GameDifficulty.Hard => 1.15f,
            _ => 1f,
        };

        /// <summary>Seconds between generated cues (before BPM scale).</summary>
        public static float NoteInterval => Current switch
        {
            GameDifficulty.Easy => 0.7f,
            GameDifficulty.Hard => 0.38f,
            _ => 0.5f,
        };

        public static bool UseBoxerMoves => Current != GameDifficulty.Easy;

        public static GameDifficulty Cycle(int delta)
        {
            int n = ((int)Current + delta) % 3;
            if (n < 0)
                n += 3;
            Current = (GameDifficulty)n;
            return Current;
        }
    }
}
