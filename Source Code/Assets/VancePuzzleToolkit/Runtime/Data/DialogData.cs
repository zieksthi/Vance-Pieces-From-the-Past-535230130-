using UnityEngine;

namespace Vance.PuzzleToolkit
{
    /// <summary>
    /// Satu percakapan: kumpulan baris dialog, lengkap dengan nama dan wajah karakter.
    /// Buat lewat Vance &gt; Dialog, atau Assets &gt; Create &gt; Vance Puzzle &gt; Dialog.
    /// </summary>
    [CreateAssetMenu(menuName = "Vance Puzzle/Dialog", fileName = "Dialog_Baru")]
    public class DialogData : ScriptableObject
    {
        [Tooltip("Nama pembicara yang dipakai bila baris tidak mengisinya sendiri. Kosongkan untuk narasi.")]
        public string defaultSpeaker = "Arthur";
        [Tooltip("Wajah yang dipakai bila baris tidak mengisinya sendiri")]
        public Sprite defaultPortrait;

        [Tooltip("Isi percakapan, berurutan dari atas")]
        public DialogLine[] lines = new DialogLine[0];

        [Header("Syarat & Hadiah")]
        public PuzzleRequirement requirement = new PuzzleRequirement();
        [Tooltip("Diberikan saat percakapan selesai pertama kali")]
        public PuzzleReward reward = new PuzzleReward();

        /// <summary>Baris siap pakai: yang kosong diisi nama dan wajah bawaan.</summary>
        public DialogLine[] Resolved()
        {
            if (lines == null) return new DialogLine[0];
            var outp = new DialogLine[lines.Length];
            for (int i = 0; i < lines.Length; i++)
            {
                var l = lines[i];
                if (l == null) { outp[i] = new DialogLine("", ""); continue; }
                string sp = string.IsNullOrEmpty(l.speaker) ? defaultSpeaker : l.speaker;
                var po = l.portrait != null ? l.portrait : defaultPortrait;
                outp[i] = new DialogLine(sp, l.text, po);
            }
            return outp;
        }
    }
}
