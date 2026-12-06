using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Vance.PuzzleToolkit
{
    /// <summary>
    /// Tabel papan skor. Dipakai halaman PAPAN SKOR di Menu Utama dan layar papan
    /// skor setelah tamat, supaya keduanya persis sama.
    /// </summary>
    public static class LeaderboardView
    {
        public static readonly Color GoodCol = new Color(0.55f, 0.82f, 0.55f);
        public static readonly Color BadCol = new Color(0.90f, 0.45f, 0.40f);
        static readonly Color HeadCol = new Color(0.62f, 0.60f, 0.57f);

        // Kolom: peringkat, nama, waktu, ending, tanggal (bagian dari lebar tabel).
        static readonly float[] X = { 0f, 0.09f, 0.45f, 0.63f, 0.81f, 1f };

        /// <summary>
        /// Isi 'area' dengan tabel. 'highlight' = posisi catatan yang disorot
        /// (0 = peringkat 1), -1 kalau tidak ada. Catatan yang disorot tapi berada di
        /// luar baris yang tampil ditambahkan di baris paling bawah.
        /// </summary>
        public static void Build(RectTransform area, IReadOnlyList<VanceLeaderboard.Entry> entries,
                                 int highlight, int rows)
        {
            int count = entries == null ? 0 : entries.Count;
            if (count == 0)
            {
                var empty = UiKit.Label(area,
                    "Belum ada catatan waktu.\nSelesaikan permainan untuk masuk papan skor.",
                    28, TextAnchor.MiddleCenter, HeadCol);
                empty.fontStyle = FontStyle.Italic;
                return;
            }

            rows = Mathf.Max(1, rows);
            int shown = Mathf.Min(rows, count);
            bool extra = highlight >= shown && highlight < count;

            // Jumlah baris dibuat tetap, bukan mengikuti jumlah catatan, supaya
            // tinggi baris sama saja walau papan baru berisi dua nama.
            int total = 1 + rows + (extra ? 1 : 0);

            var head = UiKit.Rect(area, "Header");
            UiKit.Cell(head, 0, 0, 1, total, 2f);
            Cell(head, "#", 0, TextAnchor.MiddleCenter, HeadCol, 22);
            Cell(head, "NAMA", 1, TextAnchor.MiddleLeft, HeadCol, 22);
            Cell(head, "WAKTU", 2, TextAnchor.MiddleCenter, HeadCol, 22);
            Cell(head, "ENDING", 3, TextAnchor.MiddleCenter, HeadCol, 22);
            Cell(head, "TANGGAL", 4, TextAnchor.MiddleCenter, HeadCol, 22);

            var line = UiKit.Img(head, "Line", new Color(0.88f, 0.7f, 0.3f, 0.35f));
            line.raycastTarget = false;
            line.rectTransform.anchorMin = new Vector2(0f, 0f);
            line.rectTransform.anchorMax = new Vector2(1f, 0f);
            line.rectTransform.offsetMin = new Vector2(0f, -1f);
            line.rectTransform.offsetMax = new Vector2(0f, 1f);

            for (int i = 0; i < shown; i++)
                Row(area, 1 + i, total, entries[i], i, i == highlight);

            if (extra) Row(area, total - 1, total, entries[highlight], highlight, true);
        }

        static void Row(RectTransform area, int slot, int total, VanceLeaderboard.Entry e, int rank, bool hi)
        {
            if (e == null) return;
            var r = UiKit.Rect(area, "Row_" + (rank + 1));
            UiKit.Cell(r, 0, slot, 1, total, 2f);

            // Baris berselang sedikit lebih terang supaya mata tidak meloncat baris.
            Color bg = hi ? new Color(0.88f, 0.7f, 0.3f, 0.22f)
                          : (slot % 2 == 0 ? new Color(1f, 1f, 1f, 0.035f) : new Color(1f, 1f, 1f, 0f));
            var img = UiKit.Panel(r, "Bg", bg);
            img.raycastTarget = false;
            UiKit.Fill(img.rectTransform);

            Color txt = hi ? UiKit.Accent : UiKit.TextCol;
            Color rankCol = hi || rank < 3 ? UiKit.Accent : UiKit.TextCol;

            Cell(r, (rank + 1).ToString(), 0, TextAnchor.MiddleCenter, rankCol, 24);
            Cell(r, string.IsNullOrEmpty(e.name) ? VanceLeaderboard.DefaultName : e.name, 1, TextAnchor.MiddleLeft, txt, 24);
            Cell(r, VanceLeaderboard.FormatTime(e.seconds), 2, TextAnchor.MiddleCenter, txt, 24);
            Cell(r, e.good ? "GOOD" : "BAD", 3, TextAnchor.MiddleCenter, e.good ? GoodCol : BadCol, 22);
            Cell(r, e.date ?? "", 4, TextAnchor.MiddleCenter, hi ? UiKit.Accent : HeadCol, 20);
        }

        static Text Cell(RectTransform row, string text, int col, TextAnchor anchor, Color c, int size)
        {
            var t = UiKit.Label(row, text, size, anchor, c);
            t.supportRichText = false;            // nama pemain ditampilkan apa adanya
            UiKit.Set(t.rectTransform, new Vector2(X[col], 0f), new Vector2(X[col + 1], 1f));
            t.rectTransform.offsetMin = new Vector2(6f, 0f);
            t.rectTransform.offsetMax = new Vector2(-6f, 0f);
            return t;
        }
    }
}
