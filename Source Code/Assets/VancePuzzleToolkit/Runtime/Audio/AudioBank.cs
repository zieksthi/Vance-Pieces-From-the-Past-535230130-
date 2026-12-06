using UnityEngine;

namespace Vance.PuzzleToolkit
{
    /// <summary>
    /// Satu tempat untuk SEMUA suara dalam permainan: musik latar, efek suara,
    /// suara pintu, langkah kaki, radio, dan suara ruangan.
    ///
    /// Aset ini diletakkan di folder Resources, jadi semua komponen menemukannya
    /// sendiri tanpa perlu diseret satu per satu ke Inspector. Isi lewat jendela
    /// Vance &gt; 6. Suara.
    ///
    /// Aturannya sederhana: kolom suara pada masing-masing komponen tetap menang
    /// kalau diisi. Bank ini dipakai untuk yang dikosongkan. Jadi Anda bisa menaruh
    /// semuanya di sini, lalu mengganti satu-dua suara khusus di objek tertentu
    /// (misalnya pintu besi yang bunyinya harus beda) tanpa mengubah yang lain.
    /// </summary>
    [CreateAssetMenu(menuName = "Vance Puzzle/Audio Bank (Semua Suara)", fileName = "VanceAudioBank")]
    public class AudioBank : ScriptableObject
    {
        /// <summary>Nama aset dan nama file di folder Resources.</summary>
        public const string AssetName = "VanceAudioBank";

        [Header("Musik latar (BGM)")]
        [Tooltip("Diputar di Menu Utama")]
        public AudioClip menuMusic;
        [Tooltip("Diputar saat permainan dimulai")]
        public AudioClip gameMusic;
        [Tooltip("Dipakai Music Zone bernama 'basement'")]
        public AudioClip basementMusic;
        [Tooltip("Dipakai Music Zone bernama 'attic'")]
        public AudioClip atticMusic;
        [Tooltip("Lagu tambahan dengan nama bebas, dipanggil lewat Music Zone atau MusicPlayer.I.Play(nama)")]
        public MusicPlayer.Track[] extraMusic = new MusicPlayer.Track[0];

        [Header("Efek suara umum")]
        [Tooltip("Ketuk tombol")]
        public AudioClip click;
        [Tooltip("Mengambil barang")]
        public AudioClip pickup;
        [Tooltip("Kunci terbuka atau jawaban benar")]
        public AudioClip unlock;
        [Tooltip("Benda masih terkunci")]
        public AudioClip locked;
        [Tooltip("Jawaban salah")]
        public AudioClip wrong;
        [Tooltip("Satu puzzle selesai")]
        public AudioClip success;

        [Header("Pintu")]
        public AudioClip doorOpen;
        public AudioClip doorClose;
        [Tooltip("Pintu ditarik tapi masih terkunci. Kosong = memakai efek suara 'Locked' di atas.")]
        public AudioClip doorLocked;

        [Header("Langkah kaki")]
        [Tooltip("Suara jalan yang diputar berulang selama pemain bergerak, dan berhenti " +
                 "begitu pemain diam. Kalau diisi, kolom ini dipakai dan daftar variasi " +
                 "di bawahnya diabaikan.")]
        public AudioClip walkLoop;
        [Tooltip("Cara satuan: 3-5 variasi satu langkah, dibunyikan bergantian tiap sekian " +
                 "meter. Dipakai kalau Suara Jalan di atas dikosongkan.")]
        public AudioClip[] footsteps = new AudioClip[0];
        public AudioClip crouchDown;
        public AudioClip crouchUp;
        public AudioClip land;

        [Header("Puzzle radio")]
        [Tooltip("Dipakai puzzle Radio yang kolom suaranya sendiri dikosongkan")]
        public AudioClip radioStatic;
        public AudioClip radioSignal;
        public AudioClip radioSolved;

        [Header("Suara ruangan (ambience)")]
        [Tooltip("Berbunyi terus selama bermain: angin, derit rumah tua, hujan di luar. " +
                 "Diputar berulang dan ikut mengecil saat dialog atau puzzle terbuka.")]
        public AudioClip ambience;
        [Range(0f, 1f)] public float ambienceVolume = 0.35f;

        // ------------------------------------------------------------------
        static AudioBank current;
        static bool searched;

        /// <summary>
        /// Bank yang sedang dipakai. Dicari sekali dari folder Resources, lalu diingat.
        /// Mengembalikan null kalau aset banknya memang belum dibuat, dan itu bukan
        /// kesalahan: semua komponen tetap jalan memakai kolomnya masing-masing.
        /// </summary>
        public static AudioBank Current
        {
            get
            {
                if (current != null) return current;
                if (searched) return null;
                searched = true;
                current = Resources.Load<AudioBank>(AssetName);
                return current;
            }
            set { current = value; searched = true; }
        }

        /// <summary>Dipanggil editor setelah aset bank dibuat atau dihapus.</summary>
        public static void Forget() { current = null; searched = false; }

        /// <summary>Clip pertama yang tidak kosong. Memudahkan aturan "punya sendiri menang".</summary>
        public static AudioClip Pick(AudioClip own, AudioClip fromBank)
        {
            return own != null ? own : fromBank;
        }

        /// <summary>Isi bank untuk sebuah nama lagu, atau null kalau tidak ada.</summary>
        public AudioClip MusicByName(string trackName)
        {
            if (string.IsNullOrEmpty(trackName)) return null;
            switch (trackName)
            {
                case "menu": return menuMusic;
                case "mansion": return gameMusic;
                case "basement": return basementMusic;
                case "attic": return atticMusic;
            }
            if (extraMusic != null)
                foreach (var t in extraMusic)
                    if (t != null && t.name == trackName) return t.clip;
            return null;
        }

        /// <summary>Semua lagu di bank ini sebagai daftar siap pakai MusicPlayer.</summary>
        public MusicPlayer.Track[] BuildTracks()
        {
            var list = new System.Collections.Generic.List<MusicPlayer.Track>();
            Add(list, "menu", menuMusic);
            Add(list, "mansion", gameMusic);
            Add(list, "basement", basementMusic);
            Add(list, "attic", atticMusic);
            if (extraMusic != null)
                foreach (var t in extraMusic)
                    if (t != null && t.clip != null && !string.IsNullOrEmpty(t.name)) list.Add(t);
            return list.ToArray();
        }

        static void Add(System.Collections.Generic.List<MusicPlayer.Track> list, string name, AudioClip clip)
        {
            if (clip == null) return;
            var t = new MusicPlayer.Track();
            t.name = name;
            t.clip = clip;
            t.volume = 1f;
            t.loop = true;
            list.Add(t);
        }

        /// <summary>Berapa clip yang sudah diisi. Dipakai jendela editor untuk melapor.</summary>
        public int FilledCount
        {
            get
            {
                int n = 0;
                AudioClip[] single = { menuMusic, gameMusic, basementMusic, atticMusic,
                                       click, pickup, unlock, locked, wrong, success,
                                       doorOpen, doorClose, doorLocked,
                                       walkLoop, crouchDown, crouchUp, land,
                                       radioStatic, radioSignal, radioSolved, ambience };
                foreach (var c in single) if (c != null) n++;
                if (footsteps != null) foreach (var c in footsteps) if (c != null) n++;
                if (extraMusic != null) foreach (var t in extraMusic) if (t != null && t.clip != null) n++;
                return n;
            }
        }
    }
}
