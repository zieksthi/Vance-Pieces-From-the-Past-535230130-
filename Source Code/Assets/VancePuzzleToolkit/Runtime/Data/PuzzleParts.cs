using System;
using UnityEngine;

namespace Vance.PuzzleToolkit
{
    [Serializable]
    public class DialogLine
    {
        [Tooltip("Kosongkan untuk narasi")] public string speaker;
        [TextArea(1, 4)] public string text;
        [Tooltip("Gambar wajah karakter (opsional)")] public Sprite portrait;

        public DialogLine() { }
        public DialogLine(string speaker, string text) { this.speaker = speaker; this.text = text; }
        public DialogLine(string speaker, string text, Sprite portrait)
        {
            this.speaker = speaker; this.text = text; this.portrait = portrait;
        }
    }

    /// <summary>Syarat agar sebuah objek/puzzle bisa dibuka.</summary>
    [Serializable]
    public class PuzzleRequirement
    {
        [Tooltip("Flag yang harus sudah ada (diberikan oleh puzzle/objek lain)")]
        public string[] flags = new string[0];
        [Tooltip("Item yang harus ada di inventory")]
        public PuzzleItem[] items = new PuzzleItem[0];
        [Tooltip("Item di atas hilang dari inventory saat berhasil")]
        public bool consumeItems;
        [TextArea(1, 3)] public string lockedMessage = "Belum bisa dibuka sekarang.";

        public bool IsEmpty
        {
            get
            {
                bool f = flags == null || flags.Length == 0;
                bool i = items == null || items.Length == 0;
                return f && i;
            }
        }
    }

    /// <summary>Apa yang didapat pemain saat puzzle/objek selesai.</summary>
    [Serializable]
    public class PuzzleReward
    {
        public PuzzleItem[] items = new PuzzleItem[0];
        [Tooltip("Flag yang di-set (dipakai sebagai syarat objek lain)")]
        public string[] flags = new string[0];
        [Tooltip("Dialog yang tampil setelah selesai")]
        public DialogLine[] dialog = new DialogLine[0];
        [Tooltip("Mengganti teks TUJUAN di HUD (kosong = tidak diubah)")]
        public string objective;
        [Tooltip("Suara yang diputar saat selesai (mis. rekaman radio)")]
        public AudioClip clip;
        [Tooltip("Memulai Epilog / mengakhiri permainan")]
        public bool endsGame;

        public PuzzleReward WithItem(PuzzleItem extra)
        {
            var r = new PuzzleReward();
            r.flags = flags;
            r.dialog = dialog;
            r.objective = objective;
            r.clip = clip;
            r.endsGame = endsGame;
            int n = items == null ? 0 : items.Length;
            var list = new PuzzleItem[n + (extra != null ? 1 : 0)];
            for (int i = 0; i < n; i++) list[i] = items[i];
            if (extra != null) list[n] = extra;
            r.items = list;
            return r;
        }
    }

    /// <summary>Semua hal di scene yang menjadi satu langkah dalam rantai puzzle.</summary>
    public interface IPuzzleNode
    {
        string NodeName { get; }
        /// <summary>Flag yang di-set saat langkah ini selesai (boleh kosong).</summary>
        string NodeFlag { get; }
        PuzzleRequirement Requirement { get; }
        PuzzleReward Reward { get; }
    }
}
