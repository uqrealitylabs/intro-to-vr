using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// CDN MP3 playback + chart timeline. Files are {snake_case_title}.mp3 under music_cdn.json.
    /// </summary>
    public sealed class SongChartPlayer : MonoBehaviour
    {
        public const string CdnPrefsUrlKey = "Boxing.MusicCdnBaseUrl";
        const string k_CdnConfig = "Solo/music_cdn";

        static readonly Dictionary<string, AudioClip> s_ClipCache = new();

        AudioSource m_Source;
        SongChart m_Chart;
        AudioClip m_TestGroove;
        UnityWebRequest m_ActiveReq;
        float m_SilentTime;
        bool m_Running;
        bool m_Previewing;
        Coroutine m_FetchRoutine;
        int m_FetchGen;

        public SongChart Chart => m_Chart;
        public bool IsRunning => m_Running;
        public bool IsPlayingAudio => m_Source != null && m_Source.isPlaying;
        public bool IsPreviewing => m_Previewing;
        public string PlayingSlug { get; private set; } = string.Empty;
        public string LastStatus { get; private set; } = string.Empty;

        public void SetStatus(string status) => LastStatus = status ?? string.Empty;

        public float TimelineTime
        {
            get
            {
                if (m_Source != null && m_Source.clip != null && m_Source.isPlaying)
                    return m_Source.time / Mathf.Max(0.01f, m_Source.pitch);
                return m_SilentTime;
            }
        }

        public static string BaseUrl
        {
            get
            {
                if (PlayerPrefs.HasKey(CdnPrefsUrlKey))
                {
                    string prefs = PlayerPrefs.GetString(CdnPrefsUrlKey, string.Empty);
                    if (!string.IsNullOrEmpty(prefs))
                        return prefs.TrimEnd('/');
                }

                TextAsset asset = Resources.Load<TextAsset>(k_CdnConfig);
                if (asset != null && !string.IsNullOrEmpty(asset.text))
                {
                    var cfg = JsonUtility.FromJson<CdnConfig>(asset.text);
                    if (cfg != null && !string.IsNullOrEmpty(cfg.baseUrl))
                        return cfg.baseUrl.TrimEnd('/');
                }

                return string.Empty;
            }
            set
            {
                PlayerPrefs.SetString(CdnPrefsUrlKey, value ?? string.Empty);
                PlayerPrefs.Save();
            }
        }

        public static bool IsConfigured => !string.IsNullOrEmpty(BaseUrl);

        public static string SnakeCaseName(string title)
        {
            if (string.IsNullOrEmpty(title))
                return null;

            var sb = new StringBuilder(title.Length);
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

        public static string SlugForTrack(SoundCloudMusic.Track track)
        {
            if (track == null)
                return null;
            return SnakeCaseName(track.title) ?? SongChartCatalog.MusicSlug(track.url);
        }

        public static string UrlForSlug(string slug)
        {
            if (string.IsNullOrEmpty(slug) || !IsConfigured)
                return null;
            return BaseUrl + "/" + slug + ".mp3";
        }

        public void Configure(AudioSource source)
        {
            m_Source = source;
            if (m_Source == null)
                return;
            m_Source.playOnAwake = false;
            m_Source.loop = false;
            m_Source.spatialBlend = 0f;
            m_Source.volume = Mathf.Max(0.35f, SoundCloudMusic.Volume);
            AudioListener.volume = 1f;
        }

        public void Preview(SoundCloudMusic.Track track) =>
            PlayTrack(track, preview: true, chart: null);

        public void Begin(SongChart chart, SoundCloudMusic.Track track) =>
            PlayTrack(track ?? SoundCloudMusic.Current, preview: false, chart);

        public void Restart()
        {
            if (!m_Running || m_Source == null || m_Source.clip == null)
                return;
            m_SilentTime = 0f;
            m_Source.Stop();
            m_Source.time = 0f;
            m_Source.pitch = DifficultySettings.PlaybackPitch;
            m_Source.Play();
        }

        public void Stop()
        {
            CancelFetch();
            m_Running = false;
            m_Previewing = false;
            PlayingSlug = string.Empty;
            if (m_Source != null)
            {
                m_Source.Stop();
                m_Source.clip = null;
            }
        }

        public void StopPreview()
        {
            if (!m_Previewing)
                return;
            Stop();
        }

        public void PauseAudio()
        {
            if (m_Source != null && m_Source.isPlaying)
                m_Source.Pause();
        }

        public void ResumeAudio()
        {
            if (m_Source != null && m_Source.clip != null && m_Running)
                m_Source.UnPause();
        }

        void PlayTrack(SoundCloudMusic.Track track, bool preview, SongChart chart)
        {
            CancelFetch();

            string slug = SlugForTrack(track);
            if (string.IsNullOrEmpty(slug))
            {
                StartLocal(chart, EnsureTestGroove(), preview, "groove");
                LastStatus = "No track slug — using local groove.";
                return;
            }

            PlayingSlug = slug;
            m_Previewing = preview;
            m_Running = !preview;

            if (s_ClipCache.TryGetValue(slug, out AudioClip cached) && cached != null)
            {
                StartLocal(chart, cached, preview, slug);
                LastStatus = $"Playing {slug}";
                return;
            }

            if (!IsConfigured)
            {
                StartLocal(chart, EnsureTestGroove(), preview, "groove");
                LastStatus = "No CDN — using local groove.";
                return;
            }

            m_FetchRoutine = StartCoroutine(FetchAndPlay(slug, preview, chart, ++m_FetchGen));
        }

        IEnumerator FetchAndPlay(string slug, bool preview, SongChart chart, int gen)
        {
            EnsureSource();
            string url = UrlForSlug(slug);
            LastStatus = $"Downloading {slug}.mp3…";

            // Download raw bytes first — Unity's remote MPEG decoder often fails on large files.
            m_ActiveReq = UnityWebRequest.Get(url);
            m_ActiveReq.timeout = 120;
            yield return m_ActiveReq.SendWebRequest();

            if (gen != m_FetchGen)
                yield break;

            if (m_ActiveReq.result != UnityWebRequest.Result.Success
                || m_ActiveReq.downloadHandler?.data == null
                || m_ActiveReq.downloadHandler.data.Length < 1024)
            {
                string err = m_ActiveReq != null
                    ? $"{m_ActiveReq.responseCode} {m_ActiveReq.error}"
                    : "download failed";
                ClearRequest();
                m_FetchRoutine = null;
                FailToGroove(chart, preview, err);
                yield break;
            }

            byte[] bytes = m_ActiveReq.downloadHandler.data;
            ClearRequest();

            string path = Path.Combine(Application.temporaryCachePath, "boxing_" + slug + ".mp3");
            try
            {
                File.WriteAllBytes(path, bytes);
            }
            catch (Exception ex)
            {
                m_FetchRoutine = null;
                FailToGroove(chart, preview, "cache write: " + ex.Message);
                yield break;
            }

            string fileUrl = new Uri(path).AbsoluteUri;
            LastStatus = $"Decoding {slug}.mp3…";

            AudioClip clip = null;
            AudioType[] types = { AudioType.MPEG, AudioType.UNKNOWN };
            for (int i = 0; i < types.Length; i++)
            {
                if (gen != m_FetchGen)
                    yield break;

                m_ActiveReq = UnityWebRequestMultimedia.GetAudioClip(fileUrl, types[i]);
                m_ActiveReq.timeout = 120;
                var handler = (DownloadHandlerAudioClip)m_ActiveReq.downloadHandler;
                handler.streamAudio = false;
                handler.compressed = false;
                yield return m_ActiveReq.SendWebRequest();

                if (gen != m_FetchGen)
                    yield break;

                if (m_ActiveReq.result == UnityWebRequest.Result.Success)
                {
                    clip = DownloadHandlerAudioClip.GetContent(m_ActiveReq);
                    ClearRequest();
                    if (clip != null && clip.length > 0.25f)
                        break;
                    clip = null;
                }
                else
                {
                    ClearRequest();
                }
            }

            m_FetchRoutine = null;

            if (clip == null)
            {
                FailToGroove(chart, preview, "decode failed");
                yield break;
            }

            clip.name = slug;
            s_ClipCache[slug] = clip;
            if (gen != m_FetchGen)
                yield break;

            StartLocal(chart, clip, preview, slug);
            LastStatus = $"Playing {slug}";
        }

        void FailToGroove(SongChart chart, bool preview, string reason)
        {
            LastStatus = reason;
            if (!preview)
            {
                StartLocal(chart, EnsureTestGroove(), preview: false, "groove");
                LastStatus += " — groove fallback";
            }
            else
            {
                PlayingSlug = string.Empty;
                m_Previewing = false;
            }
        }

        void StartLocal(SongChart chart, AudioClip clip, bool preview, string slug)
        {
            EnsureSource();
            m_Chart = chart;
            m_SilentTime = 0f;
            m_Previewing = preview;
            m_Running = !preview;
            PlayingSlug = slug ?? string.Empty;
            m_Source.Stop();
            m_Source.clip = clip;
            m_Source.loop = preview;
            m_Source.pitch = preview ? 1f : DifficultySettings.PlaybackPitch;
            m_Source.volume = Mathf.Clamp01(Mathf.Max(0.55f, SoundCloudMusic.Volume));
            m_Source.Play();
        }

        void Update()
        {
            if (!m_Running || m_Previewing)
                return;

            // Keep timeline advancing after the clip ends so 3‑minute charts finish.
            if (m_Source != null && m_Source.clip != null && m_Source.isPlaying)
                m_SilentTime = m_Source.time / Mathf.Max(0.01f, m_Source.pitch);
            else
                m_SilentTime += Time.deltaTime * DifficultySettings.PlaybackPitch;
        }

        void OnDestroy() => CancelFetch();

        void CancelFetch()
        {
            m_FetchGen++;
            if (m_FetchRoutine != null)
            {
                StopCoroutine(m_FetchRoutine);
                m_FetchRoutine = null;
            }

            ClearRequest();
        }

        void ClearRequest()
        {
            if (m_ActiveReq == null)
                return;
            if (!m_ActiveReq.isDone)
                m_ActiveReq.Abort();
            m_ActiveReq.Dispose();
            m_ActiveReq = null;
        }

        void EnsureSource()
        {
            if (m_Source != null)
                return;
            m_Source = gameObject.GetComponent<AudioSource>() ?? gameObject.AddComponent<AudioSource>();
            Configure(m_Source);
        }

        AudioClip EnsureTestGroove()
        {
            if (m_TestGroove != null)
                return m_TestGroove;
            m_TestGroove = BuildTestGroove(24, 120);
            return m_TestGroove;
        }

        public static AudioClip BuildTestGroove(int seconds, int bpm)
        {
            const int sampleRate = 22050;
            int sampleCount = Mathf.Max(sampleRate, seconds * sampleRate);
            var data = new float[sampleCount];
            float beat = 60f / Mathf.Max(60, bpm);
            for (int i = 0; i < sampleCount; i++)
            {
                float t = i / (float)sampleRate;
                float beatT = t % beat;
                float kickEnv = beatT < 0.1f ? 1f - beatT / 0.1f : 0f;
                data[i] = Mathf.Sin(2f * Mathf.PI * (70f + 40f * kickEnv) * t) * kickEnv * 0.7f;
            }

            AudioClip clip = AudioClip.Create("BoxingTestGroove", sampleCount, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        [Serializable]
        class CdnConfig
        {
            public string baseUrl;
        }
    }
}
