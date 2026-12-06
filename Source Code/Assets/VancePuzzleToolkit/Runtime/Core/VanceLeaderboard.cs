using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Vance.PuzzleToolkit
{
    /// <summary>
    /// Papan skor waktu tercepat, tersimpan di perangkat ini (PlayerPrefs).
    ///
    /// Game ini offline, jadi tidak ada satu database bersama: setiap HP punya
    /// papan skornya sendiri, dan semua orang yang bermain di HP yang sama masuk
    /// ke papan yang sama. Data ini terpisah dari save game, jadi MULAI BARU dan
    /// tamat tidak menghapusnya.
    /// </summary>
    public static class VanceLeaderboard
    {
        public const string PrefsKey = "vance_leaderboard";

        /// <summary>Panjang nama maksimum di papan skor.</summary>
        public const int MaxNameLength = 12;

        /// <summary>Jumlah baris yang ditampilkan di papan skor.</summary>
        public const int ShowRows = 10;

        /// <summary>
        /// Jumlah catatan yang disimpan. Lebih banyak dari yang ditampilkan, supaya
        /// pemain di luar 10 besar tetap tahu peringkatnya.
        /// </summary>
        public const int Keep = 200;

        public const string DefaultName = "PEMAIN";

        [Serializable]
        public class Entry
        {
            public string name;
            /// <summary>Waktu bermain dalam detik.</summary>
            public float seconds;
            /// <summary>True = GOOD ending, false = BAD ending.</summary>
            public bool good;
            /// <summary>Tanggal tamat, dd/MM/yy.</summary>
            public string date;
        }

        [Serializable]
        public class Blob
        {
            public List<Entry> entries = new List<Entry>();
        }

        static List<Entry> cache;

        /// <summary>Dipanggil setiap kali isi papan skor berubah.</summary>
        public static event Action Changed;

        /// <summary>Semua catatan, sudah urut dari yang tercepat.</summary>
        public static IReadOnlyList<Entry> Entries
        {
            get { Load(); return cache; }
        }

        public static int Count { get { Load(); return cache.Count; } }

        static void Load()
        {
            if (cache != null) return;
            cache = new List<Entry>();
            if (!PlayerPrefs.HasKey(PrefsKey)) return;

            try
            {
                var b = JsonUtility.FromJson<Blob>(PlayerPrefs.GetString(PrefsKey));
                if (b != null && b.entries != null)
                    foreach (var e in b.entries)
                        if (e != null && e.seconds > 0f) cache.Add(e);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[PuzzleToolkit] Papan skor tidak bisa dibaca, dimulai dari kosong: " + ex.Message);
            }

            // OrderBy stabil: waktu yang sama tetap urut sesuai siapa yang lebih dulu tamat.
            cache = cache.OrderBy(x => x.seconds).ToList();
        }

        static void Save()
        {
            var b = new Blob();
            b.entries.AddRange(cache);
            PlayerPrefs.SetString(PrefsKey, JsonUtility.ToJson(b));
            PlayerPrefs.Save();
            if (Changed != null) Changed();
        }

        /// <summary>
        /// Tambah satu catatan. Mengembalikan posisinya (0 = peringkat 1), atau -1
        /// kalau waktunya terlalu lambat untuk masuk daftar yang disimpan.
        /// </summary>
        public static int Add(string playerName, float seconds, bool goodEnding)
        {
            Load();
            var e = new Entry
            {
                name = CleanName(playerName),
                seconds = Mathf.Max(0.01f, seconds),
                good = goodEnding,
                date = DateTime.Now.ToString("dd/MM/yy", CultureInfo.InvariantCulture)
            };

            // Disisipkan setelah semua waktu yang sama atau lebih cepat: kalau
            // waktunya sama persis, yang lebih dulu tamat tetap di atas.
            int at = cache.Count;
            for (int i = 0; i < cache.Count; i++)
                if (cache[i].seconds > e.seconds) { at = i; break; }
            cache.Insert(at, e);

            if (cache.Count > Keep) cache.RemoveRange(Keep, cache.Count - Keep);
            Save();
            return at < Keep ? at : -1;
        }

        /// <summary>Hapus semua catatan di perangkat ini.</summary>
        public static void Clear()
        {
            cache = new List<Entry>();
            PlayerPrefs.DeleteKey(PrefsKey);
            PlayerPrefs.Save();
            if (Changed != null) Changed();
        }

        /// <summary>
        /// Rapikan nama ketikan pemain: tanpa spasi di ujung, tanpa tanda &lt; &gt;
        /// (supaya tidak dibaca sebagai format teks), maksimal 12 huruf.
        /// </summary>
        public static string CleanName(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return DefaultName;
            var sb = new StringBuilder(raw.Length);
            foreach (char c in raw)
            {
                if (c == '<' || c == '>' || char.IsControl(c)) continue;
                sb.Append(c);
            }
            string s = sb.ToString().Trim();
            if (s.Length > MaxNameLength) s = s.Substring(0, MaxNameLength).TrimEnd();
            return s.Length == 0 ? DefaultName : s;
        }

        /// <summary>Waktu sebagai mm:ss, atau j:mm:ss kalau lewat satu jam.</summary>
        public static string FormatTime(float seconds)
        {
            int total = Mathf.Max(0, Mathf.FloorToInt(seconds));
            int h = total / 3600;
            int m = (total % 3600) / 60;
            int s = total % 60;
            return h > 0
                ? string.Format(CultureInfo.InvariantCulture, "{0}:{1:00}:{2:00}", h, m, s)
                : string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}", m, s);
        }
    }
}
