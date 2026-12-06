using System.Collections.Generic;
using UnityEngine;

namespace Vance.PuzzleToolkit
{
    /// <summary>Pengaturan global toolkit: teks awal/akhir, daftar item dan resep.</summary>
    [CreateAssetMenu(menuName = "Vance Puzzle/Settings", fileName = "PuzzleSettings")]
    public class PuzzleSettings : ScriptableObject
    {
        [Header("Identitas game (untuk Main Menu)")]
        public string gameTitle = "VANCE";
        public string gameSubtitle = "Pieces From the Past";
        [TextArea(4, 12)]
        public string aboutText =
            "Vance: Pieces From the Past\n\n" +
            "Game teka-teki escape room naratif. Pemain berperan sebagai Arthur Vance " +
            "yang menyelidiki kematian saudaranya di dalam sebuah mansion tua.\n\n" +
            "Cara bermain:\n" +
            "- Joystick kiri untuk berjalan\n" +
            "- Usap layar untuk melihat sekeliling\n" +
            "- Ketuk tombol yang muncul untuk berinteraksi\n" +
            "- Tombol SENTER untuk menyalakan senter\n\n" +
            "Dibuat sebagai tugas akhir.";

        [Header("Cerita")]
        [Tooltip("Teks TUJUAN awal di HUD")]
        public string startObjective = "Cari jalan keluar dari mansion.";
        [Tooltip("Dialog saat New Game dimulai (Prolog)")]
        public DialogLine[] prologue = new DialogLine[0];
        [Tooltip("Epilog GOOD ending: dialog setelah layar menghitam saat permainan tamat")]
        public DialogLine[] epilogue = new DialogLine[0];
        [Tooltip("Teks di layar penutup GOOD ending")]
        [TextArea(2, 6)]
        public string endText = "Terima kasih sudah bermain.";

        [Header("Ending (ditentukan oleh waktu bermain)")]
        [Tooltip("Tamat dalam waktu ini (menit) = GOOD ending. Lebih lama = BAD ending.\n" +
                 "0 = tidak ada batas, pemain selalu mendapat GOOD ending.")]
        [Min(0f)] public float goodEndingMinutes = 20f;
        [Tooltip("Judul besar di layar penutup GOOD ending")]
        public string goodEndingTitle = "GOOD ENDING";
        [Tooltip("Judul besar di layar penutup BAD ending")]
        public string badEndingTitle = "BAD ENDING";
        [Tooltip("Epilog BAD ending. Kosong = memakai Epilog GOOD ending di atas.")]
        public DialogLine[] badEpilogue = new DialogLine[0];
        [Tooltip("Teks di layar penutup BAD ending")]
        [TextArea(2, 6)]
        public string badEndText = "Kamu berhasil keluar, tetapi terlambat.";
        [Tooltip("Pada BAD ending, beri tahu pemain batas waktu untuk mendapat GOOD ending")]
        public bool showGoodEndingHint = true;
        [Tooltip("Nama lagu di Music Player yang diputar saat GOOD ending. Kosong = musik tidak diganti.")]
        public string goodEndingTrack = "";
        [Tooltip("Nama lagu di Music Player yang diputar saat BAD ending. Kosong = musik tidak diganti.")]
        public string badEndingTrack = "";

        [Header("Galeri (terbuka setelah tamat)")]
        [Tooltip("Gambar di menu GALERI: konsep art, karakter, ruangan, dan sebagainya. " +
                 "Terbuka setelah pemain menamatkan permainan sekali, GOOD maupun BAD ending.")]
        public List<GalleryEntry> gallery = new List<GalleryEntry>();
        [Tooltip("Galeri langsung terbuka tanpa harus tamat. Untuk demo ke penguji; " +
                 "matikan lagi sebelum build final.")]
        public bool galleryAlwaysOpen = false;

        /// <summary>Batas GOOD ending dalam detik. 0 = tidak ada batas.</summary>
        public float GoodEndingSeconds { get { return Mathf.Max(0f, goodEndingMinutes) * 60f; } }

        [Header("Item & Resep (isi otomatis lewat Vance > Puzzle Toolkit > Sinkronkan)")]
        public List<PuzzleItem> items = new List<PuzzleItem>();
        public List<PuzzleRecipe> recipes = new List<PuzzleRecipe>();

        [Header("Tampilan")]
        [Tooltip("Font UI. Kosong = font bawaan Unity")]
        public Font font;
    }
}
