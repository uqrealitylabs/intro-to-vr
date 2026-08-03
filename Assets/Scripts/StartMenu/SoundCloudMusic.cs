using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// SoundCloud music picks for StartMenu settings.
    /// Curated permalinks ship in Resources (no client secret in the Unity build).
    /// Optional oEmbed refresh for titles; streaming still needs a token broker.
    /// </summary>
    public static class SoundCloudMusic
    {
        public const string TrackIndexKey = "Boxing.SoundCloudTrackIndex";
        public const string TrackUrlKey = "Boxing.SoundCloudUrl";
        public const string VolumeKey = "Boxing.MusicVolume";
        public const string SwipeFeel01Key = "Boxing.SwipeFeel01"; // 0 soft → 1 sharp
        public const string PcConfirmKey = "Boxing.PcConfirmKey"; // 0 space, 1 enter, 2 e
        public const string PcMouseSwipeKey = "Boxing.PcMouseSwipe";
        public const string PcArrowKeysKey = "Boxing.PcArrowKeys";

        [Serializable]
        public class Track
        {
            public string title;
            public string artist;
            public string url;
        }

        [Serializable]
        class TrackList
        {
            public Track[] tracks;
        }

        static List<Track> s_Tracks;

        public static IReadOnlyList<Track> Tracks
        {
            get
            {
                EnsureLoaded();
                return s_Tracks;
            }
        }

        public static int Index
        {
            get
            {
                EnsureLoaded();
                if (s_Tracks.Count == 0)
                    return 0;
                return Mathf.Clamp(PlayerPrefs.GetInt(TrackIndexKey, 0), 0, s_Tracks.Count - 1);
            }
        }

        public static Track Current
        {
            get
            {
                EnsureLoaded();
                if (s_Tracks.Count == 0)
                    return new Track { title = "No tracks", artist = "—", url = "https://soundcloud.com" };
                return s_Tracks[Index];
            }
        }

        public static float Volume
        {
            get => PlayerPrefs.GetFloat(VolumeKey, 0.5f);
            set
            {
                PlayerPrefs.SetFloat(VolumeKey, Mathf.Clamp01(value));
                PlayerPrefs.Save();
            }
        }

        /// <summary>0 = soft swipe, 1 = sharp. Continuous range for the settings slider.</summary>
        public static float SwipeFeel01
        {
            get
            {
                if (PlayerPrefs.HasKey(SwipeFeel01Key))
                    return Mathf.Clamp01(PlayerPrefs.GetFloat(SwipeFeel01Key, 0.5f));
                // Migrate legacy 0/1/2 int if present.
                int legacy = PlayerPrefs.GetInt("Boxing.SwipeFeel", 1);
                float v = legacy <= 0 ? 0f : legacy >= 2 ? 1f : 0.5f;
                PlayerPrefs.SetFloat(SwipeFeel01Key, v);
                return v;
            }
            set
            {
                PlayerPrefs.SetFloat(SwipeFeel01Key, Mathf.Clamp01(value));
                PlayerPrefs.Save();
            }
        }

        public static string SwipeFeelLabel
        {
            get
            {
                float t = SwipeFeel01;
                if (t < 0.33f)
                    return "SOFT";
                if (t > 0.66f)
                    return "SHARP";
                return "NORMAL";
            }
        }

        public static int ConfirmKeyIndex
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(PcConfirmKey, 0), 0, 2);
            set
            {
                PlayerPrefs.SetInt(PcConfirmKey, Mathf.Clamp(value, 0, 2));
                PlayerPrefs.Save();
            }
        }

        public static string ConfirmKeyLabel => ConfirmKeyIndex switch
        {
            1 => "ENTER",
            2 => "E",
            _ => "SPACE",
        };

        public static bool MouseSwipeEnabled
        {
            get => PlayerPrefs.GetInt(PcMouseSwipeKey, 1) != 0;
            set
            {
                PlayerPrefs.SetInt(PcMouseSwipeKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool ArrowKeysEnabled
        {
            get => PlayerPrefs.GetInt(PcArrowKeysKey, 1) != 0;
            set
            {
                PlayerPrefs.SetInt(PcArrowKeysKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static Track Cycle(int delta)
        {
            EnsureLoaded();
            if (s_Tracks.Count == 0)
                return Current;
            int next = ((Index + delta) % s_Tracks.Count + s_Tracks.Count) % s_Tracks.Count;
            Select(next);
            return Current;
        }

        public static void Select(int index)
        {
            EnsureLoaded();
            if (s_Tracks.Count == 0)
                return;
            int i = ((index % s_Tracks.Count) + s_Tracks.Count) % s_Tracks.Count;
            PlayerPrefs.SetInt(TrackIndexKey, i);
            PlayerPrefs.SetString(TrackUrlKey, s_Tracks[i].url ?? string.Empty);
            PlayerPrefs.Save();
        }

        /// <summary>
        /// Public oEmbed metadata (no client secret). Fails soft if offline / blocked.
        /// </summary>
        public static void RefreshTitleViaOEmbed(Action<string> onTitle)
        {
            Track t = Current;
            if (string.IsNullOrEmpty(t.url) || onTitle == null)
                return;

            string endpoint = "https://soundcloud.com/oembed?format=json&url="
                + UnityWebRequest.EscapeURL(t.url);
            UnityWebRequest req = UnityWebRequest.Get(endpoint);
            var op = req.SendWebRequest();
            op.completed += _ =>
            {
                try
                {
                    if (req.result != UnityWebRequest.Result.Success)
                    {
                        onTitle(t.title);
                        return;
                    }

                    // Minimal parse: "title":"..."
                    string json = req.downloadHandler.text;
                    string title = ExtractJsonString(json, "title");
                    onTitle(string.IsNullOrEmpty(title) ? t.title : title);
                }
                finally
                {
                    req.Dispose();
                }
            };
        }

        static void EnsureLoaded()
        {
            if (s_Tracks != null)
                return;
            s_Tracks = new List<Track>();
            TextAsset asset = Resources.Load<TextAsset>("StartMenu/soundcloud_tracks");
            if (asset == null || string.IsNullOrEmpty(asset.text))
                return;
            TrackList list = JsonUtility.FromJson<TrackList>(asset.text);
            if (list?.tracks == null)
                return;
            for (int i = 0; i < list.tracks.Length; i++)
            {
                Track t = list.tracks[i];
                if (t != null && !string.IsNullOrEmpty(t.url))
                    s_Tracks.Add(t);
            }

            if (s_Tracks.Count > 0 && !PlayerPrefs.HasKey(TrackUrlKey))
                Select(Index);
        }

        static string ExtractJsonString(string json, string key)
        {
            string needle = "\"" + key + "\"";
            int k = json.IndexOf(needle, StringComparison.Ordinal);
            if (k < 0)
                return null;
            int colon = json.IndexOf(':', k + needle.Length);
            if (colon < 0)
                return null;
            int start = json.IndexOf('"', colon + 1);
            if (start < 0)
                return null;
            int end = start + 1;
            while (end < json.Length)
            {
                if (json[end] == '"' && json[end - 1] != '\\')
                    break;
                end++;
            }

            if (end >= json.Length)
                return null;
            return json.Substring(start + 1, end - start - 1);
        }
    }
}
