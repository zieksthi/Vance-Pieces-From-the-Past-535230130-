using System;
using UnityEngine;

namespace Vance.PuzzleToolkit
{
    /// <summary>
    /// Pemutar musik latar (BGM) dengan pergantian lagu yang halus (crossfade).
    ///
    /// Pasang di objek kosong bernama "Music" (satu saja per scene, otomatis bertahan antar scene).
    /// Isi daftar Tracks di Inspector, lalu panggil dari mana saja:
    ///     MusicPlayer.I.Play("basement");
    ///     MusicPlayer.I.Stop(2f);
    /// </summary>
    [AddComponentMenu("Vance Puzzle/Music Player (BGM)")]
    public class MusicPlayer : MonoBehaviour
    {
        [Serializable]
        public class Track
        {
            [Tooltip("Nama bebas untuk dipanggil dari kode atau Music Zone, mis. 'menu', 'mansion', 'basement'")]
            public string name = "mansion";
            public AudioClip clip;
            [Range(0f, 1f)] [Tooltip("Volume khusus lagu ini (kalau ada lagu yang terlalu keras)")]
            public float volume = 1f;
            public bool loop = true;
        }

        public static MusicPlayer I { get; private set; }

        [Header("Daftar lagu")]
        public Track[] tracks = new Track[0];

        [Header("Pengaturan")]
        [Tooltip("Nama lagu yang diputar saat scene dimulai. Kosongkan jika tidak mau langsung berbunyi.")]
        public string playOnStart = "";
        [Tooltip("Lama pergantian lagu (detik)")]
        public float fadeSeconds = 1.5f;
        [Tooltip("Jangan hancurkan objek ini saat pindah scene")]
        public bool keepBetweenScenes = true;

        [Header("Pelankan saat puzzle / dialog terbuka")]
        public bool duckWhenBusy = true;
        [Range(0f, 1f)] public float duckLevel = 0.35f;

        AudioSource a, b;      // dua sumber untuk crossfade
        Track current;
        float fade = 1f;       // 0..1, progres fade ke sumber 'a'
        float duck = 1f;

        public string CurrentTrack { get { return current != null ? current.name : ""; } }

        void Awake()
        {
            if (I != null && I != this) { Destroy(gameObject); return; }
            I = this;
            if (keepBetweenScenes && transform.parent == null) DontDestroyOnLoad(gameObject);
            a = Make("MusicA");
            b = Make("MusicB");
            VanceAudio.Changed += ApplyVolume;
            MergeBank();
        }

        /// <summary>
        /// Ambil lagu dari Audio Bank untuk nama yang belum ada di daftar Tracks.
        /// Daftar di komponen ini tetap menang, jadi lagu khusus yang sudah Anda
        /// pasang di sini tidak akan tertimpa isi bank.
        /// </summary>
        void MergeBank()
        {
            var bank = AudioBank.Current;
            if (bank == null) return;

            var merged = new System.Collections.Generic.List<Track>();
            var taken = new System.Collections.Generic.HashSet<string>();

            if (tracks != null)
                foreach (var t in tracks)
                    if (t != null && !string.IsNullOrEmpty(t.name))
                    {
                        merged.Add(t);
                        if (t.clip != null) taken.Add(t.name);
                    }

            foreach (var t in bank.BuildTracks())
                if (!taken.Contains(t.name)) merged.Add(t);

            tracks = merged.ToArray();
        }

        void Start()
        {
            if (!string.IsNullOrEmpty(playOnStart)) Play(playOnStart, 0f);
        }

        void OnDestroy()
        {
            VanceAudio.Changed -= ApplyVolume;
            if (I == this) I = null;
        }

        AudioSource Make(string n)
        {
            var go = new GameObject(n);
            go.transform.SetParent(transform, false);
            var s = go.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.spatialBlend = 0f;   // musik tidak terpengaruh posisi
            s.loop = true;
            s.volume = 0f;
            return s;
        }

        /// <summary>Putar lagu berdasarkan namanya. Lagu yang sedang berbunyi memudar halus.</summary>
        public void Play(string trackName) { Play(trackName, fadeSeconds); }

        public void Play(string trackName, float seconds)
        {
            if (string.IsNullOrEmpty(trackName)) { Stop(seconds); return; }
            if (current != null && current.name == trackName && a.isPlaying) return;

            Track t = null;
            foreach (var x in tracks)
                if (x != null && x.name == trackName) { t = x; break; }

            if (t == null || t.clip == null)
            {
                Debug.LogWarning("[MusicPlayer] Lagu '" + trackName + "' tidak ada di daftar Tracks (atau Clip-nya kosong).");
                return;
            }
            Swap(t, seconds);
        }

        /// <summary>Hentikan musik dengan memudar.</summary>
        public void Stop() { Stop(fadeSeconds); }

        public void Stop(float seconds)
        {
            Swap(null, seconds);
        }

        void Swap(Track t, float seconds)
        {
            // sumber lama pindah ke 'b' lalu memudar, lagu baru masuk lewat 'a'
            var tmp = b; b = a; a = tmp;
            current = t;
            if (t != null)
            {
                a.clip = t.clip;
                a.loop = t.loop;
                a.time = 0f;
                a.Play();
            }
            else a.clip = null;

            fade = seconds <= 0.01f ? 1f : 0f;
            ApplyVolume();
        }

        void Update()
        {
            if (fade < 1f)
            {
                fade += Time.unscaledDeltaTime / Mathf.Max(0.05f, fadeSeconds);
                if (fade >= 1f) { fade = 1f; b.Stop(); }
                ApplyVolume();
            }

            if (duckWhenBusy)
            {
                var rt = PuzzleRuntime.Instance;
                float target = (rt != null && rt.IsBusy) ? duckLevel : 1f;
                if (!Mathf.Approximately(duck, target))
                {
                    duck = Mathf.MoveTowards(duck, target, Time.unscaledDeltaTime * 2f);
                    ApplyVolume();
                }
            }
        }

        void ApplyVolume()
        {
            float g = VanceAudio.Music * duck;
            a.volume = g * fade * (current != null ? current.volume : 1f);
            b.volume = g * (1f - fade);
        }
    }
}
