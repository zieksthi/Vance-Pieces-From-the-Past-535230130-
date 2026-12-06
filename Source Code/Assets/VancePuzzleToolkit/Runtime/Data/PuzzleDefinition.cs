using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Vance.PuzzleToolkit
{
    public enum PuzzleKind
    {
        Keypad,     // input kode angka (brankas, pintu)
        Sequence,   // susun urutan (rak buku, piringan hitam)
        Clock,      // putar jarum jam
        RadioDial,  // setel frekuensi
        WireMatch,  // sambung kabel berwarna
        WireCircuit,// putar ubin sirkuit sampai arus tersambung
        Jigsaw,     // susun kepingan gambar (opsional dilanjut keypad)
        ItemLock    // tanpa mini-game: butuh item/flag
    }

    public enum WireDifficulty
    {
        Mudah,   // sisi kiri urut, kanan diacak
        Sedang,  // kedua sisi diacak
        Sulit    // kedua sisi diacak, harus urut, salah satu kali mengulang dari awal
    }

    [Serializable]
    public class SequenceEntry
    {
        [Tooltip("Tulisan pada kartu. Dipakai juga sebagai keterangan di bawah gambar.")]
        public string label = "A";
        [Tooltip("Gambar sampul buku / piringan hitam (opsional). Kosong = kartu warna polos.")]
        public Sprite image;
        [Tooltip("Warna kartu bila tidak memakai gambar")]
        public Color color = new Color(0.3f, 0.3f, 0.35f);
    }

    /// <summary>Data satu puzzle. Buat lewat Assets > Create > Vance Puzzle > Puzzle, atau window Vance > Puzzle Toolkit.</summary>
    [CreateAssetMenu(menuName = "Vance Puzzle/Puzzle", fileName = "Puzzle_Baru")]
    public class PuzzleDefinition : ScriptableObject
    {
        [Header("Identitas")]
        [Tooltip("ID unik tanpa spasi (huruf kecil, angka, underscore)")]
        public string puzzleId = "puzzle_baru";
        public string displayName = "Objek";
        public string verb = "Periksa";
        public PuzzleKind kind = PuzzleKind.Keypad;

        [Header("Teks layar puzzle")]
        public string title = "PUZZLE";
        [TextArea(1, 4)] public string instruction = "";
        [TextArea(1, 3)] public string hint = "";

        [Header("Keypad / Jigsaw+Kode")]
        public string code = "1234";
        [Tooltip("Izinkan huruf A-Z pada keypad (mekanik Cipher pada proposal). Kode boleh huruf dan angka.")]
        public bool allowLetters;

        [Header("Petunjuk yang bisa dibuka dari layar puzzle")]
        [Tooltip("Isi agar tombol PETUNJUK muncul. Pemain tidak perlu menghafal kode dari ruangan lain.")]
        [TextArea(2, 6)] public string clueText = "";
        public Sprite clueImage;

        [Header("Sequence")]
        [Tooltip("Isi dengan URUTAN YANG BENAR. Pemain akan melihatnya teracak.")]
        public List<SequenceEntry> sequence = new List<SequenceEntry>();
        [Tooltip("Tampilkan nomor posisi 1,2,3 di bawah kartu")]
        public bool sequenceShowNumbers = true;

        [Header("Clock")]
        [Range(1, 12)] public int clockHour = 3;
        [Tooltip("Kelipatan 5")] [Range(0, 55)] public int clockMinute = 0;

        [Header("Radio")]
        public float radioTarget = 104.5f;
        public float radioMin = 87.5f;
        public float radioMax = 108f;
        public float radioTolerance = 0.1f;

        [Header("Radio - suara (boleh dikosongkan)")]
        [Tooltip("Desis radio. Diputar berulang, makin kecil saat frekuensi mendekati target.")]
        public AudioClip radioStaticClip;
        [Tooltip("Siaran yang dicari: rekaman suara, pesan, musik. Diputar berulang, " +
                 "makin jelas saat frekuensi mendekati target.")]
        public AudioClip radioSignalClip;
        [Tooltip("Suara sekali saat frekuensi tepat, misal bunyi 'klik' atau pintu terbuka")]
        public AudioClip radioSolvedClip;
        [Tooltip("Volume suara radio")]
        [Range(0f, 1f)] public float radioVolume = 0.85f;

        [Header("WireMatch (sambung kabel)")]
        public Color[] wireColors = new Color[]
        {
            new Color(0.9f, 0.2f, 0.2f), new Color(0.2f, 0.45f, 0.95f),
            new Color(0.95f, 0.8f, 0.2f), new Color(0.25f, 0.8f, 0.35f)
        };
        public WireDifficulty wireDifficulty = WireDifficulty.Sedang;
        [Tooltip("Nama tiap kabel, mis. Merah, Biru. Dipakai untuk petunjuk urutan. Boleh dikosongkan.")]
        public string[] wireLabels = new string[0];

        [Header("WireCircuit (sirkuit putar)")]
        [Tooltip("Ukuran papan. 3 = mudah, 5 = sulit.")]
        [Range(3, 5)] public int circuitSize = 4;
        [Tooltip("Jumlah lampu yang harus menyala")]
        [Range(1, 3)] public int circuitBulbs = 1;

        [Header("Jigsaw")]
        [Tooltip("Gambar persegi. Kosong = kepingan bernomor")]
        public Texture2D jigsawImage;
        [Range(2, 4)] public int jigsawGrid = 2;

        [Header("Syarat & Hadiah")]
        public PuzzleRequirement requirement = new PuzzleRequirement();
        public PuzzleReward reward = new PuzzleReward();
        [TextArea(1, 2)] public string alreadySolvedMessage = "Sudah selesai.";

        public string FlagId { get { return "pz_" + Slug(puzzleId); } }

        public static string Slug(string s)
        {
            if (string.IsNullOrEmpty(s)) return "x";
            var sb = new StringBuilder();
            foreach (char c in s.Trim().ToLowerInvariant())
            {
                if ((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '_') sb.Append(c);
                else if (c == ' ' || c == '-') sb.Append('_');
            }
            return sb.Length == 0 ? "x" : sb.ToString();
        }

        /// <summary>Kembalikan daftar peringatan konfigurasi (kosong = OK).</summary>
        public List<string> Validate()
        {
            var w = new List<string>();
            if (string.IsNullOrWhiteSpace(puzzleId)) w.Add("Puzzle Id kosong.");
            switch (kind)
            {
                case PuzzleKind.Keypad:
                    CheckCode(w, true);
                    break;
                case PuzzleKind.Sequence:
                    if (sequence == null || sequence.Count < 2 || sequence.Count > 8) w.Add("Sequence harus berisi 2-8 entri.");
                    else
                    {
                        var seen = new HashSet<string>();
                        foreach (var e in sequence)
                        {
                            if (e == null || string.IsNullOrEmpty(e.label)) { w.Add("Ada entri Sequence dengan label kosong."); break; }
                            if (!seen.Add(e.label)) { w.Add("Label Sequence harus unik: '" + e.label + "' ganda."); break; }
                        }
                    }
                    break;
                case PuzzleKind.Clock:
                    if (clockMinute % 5 != 0) w.Add("Menit jam harus kelipatan 5.");
                    break;
                case PuzzleKind.RadioDial:
                    if (radioMin >= radioMax) w.Add("Radio Min harus lebih kecil dari Max.");
                    if (radioTarget < radioMin || radioTarget > radioMax) w.Add("Radio Target di luar rentang Min-Max.");
                    if (radioTolerance <= 0f) w.Add("Radio Tolerance harus > 0.");
                    break;
                case PuzzleKind.WireMatch:
                    if (wireColors == null || wireColors.Length < 2 || wireColors.Length > 6) w.Add("Jumlah warna kabel harus 2-6.");
                    if (wireLabels != null && wireLabels.Length > 0 && wireColors != null && wireLabels.Length != wireColors.Length)
                        w.Add("Jumlah Wire Labels harus sama dengan jumlah warna kabel, atau dikosongkan.");
                    break;
                case PuzzleKind.WireCircuit:
                    if (circuitBulbs >= circuitSize) w.Add("Jumlah lampu terlalu banyak untuk ukuran papan ini.");
                    break;
                case PuzzleKind.Jigsaw:
                    if (jigsawImage == null) w.Add("Gambar jigsaw kosong (akan dipakai kepingan bernomor).");
                    if (!string.IsNullOrEmpty(code)) CheckCode(w, false);
                    break;
                case PuzzleKind.ItemLock:
                    if (requirement == null || requirement.items == null || requirement.items.Length == 0)
                        if (requirement == null || requirement.flags == null || requirement.flags.Length == 0)
                            w.Add("ItemLock tanpa syarat item/flag akan langsung selesai saat disentuh.");
                    break;
            }
            return w;
        }

        void CheckCode(List<string> w, bool required)
        {
            if (string.IsNullOrEmpty(code)) { if (required) w.Add("Kode kosong."); return; }
            if (code.Length > 8) w.Add("Kode maksimal 8 karakter.");
            foreach (char c in code)
            {
                bool digit = c >= '0' && c <= '9';
                bool letter = c >= 'A' && c <= 'Z';
                if (digit) continue;
                if (letter && allowLetters) continue;
                w.Add(allowLetters
                    ? "Kode hanya boleh angka 0-9 dan huruf KAPITAL A-Z."
                    : "Kode hanya boleh angka 0-9. Centang 'Allow Letters' bila ingin memakai huruf.");
                break;
            }
        }
    }
}
