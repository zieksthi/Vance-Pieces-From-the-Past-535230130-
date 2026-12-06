using UnityEditor;
using UnityEngine;

namespace Vance.PuzzleToolkit.EditorTools
{
    // =====================================================================
    // 11. ENDING & PAPAN SKOR
    // =====================================================================
    public class EndingWindow : VanceWindow
    {
        [MenuItem("Vance/11. Ending & Papan Skor", false, 23)]
        public static void Open()
        {
            var w = GetWindow<EndingWindow>("11. Ending");
            w.minSize = new Vector2(400, 480);
        }

        protected override string Intro
        {
            get
            {
                return "Dua ending (GOOD dan BAD) yang ditentukan oleh waktu bermain, papan skor waktu " +
                       "tercepat, dan tombol LEWATI percakapan.";
            }
        }

        // Saat Play, waktu bermain di jendela ini ikut bergerak.
        void OnInspectorUpdate()
        {
            if (EditorApplication.isPlaying) Repaint();
        }

        protected override void Draw()
        {
            if (NeedsRuntime()) return;
            var rt = Object.FindObjectOfType<PuzzleRuntime>();

            var settings = rt.settings;
            if (settings == null)
            {
                Warn("Puzzle Runtime di scene ini belum memakai aset PuzzleSettings, jadi pengaturan " +
                     "ending tidak akan terbaca saat bermain.");
                if (GUILayout.Button("Pasang Assets/Puzzles/PuzzleSettings.asset ke Puzzle Runtime"))
                {
                    Undo.RecordObject(rt, "Pasang PuzzleSettings");
                    rt.settings = VanceUtil.Settings();
                    EditorUtility.SetDirty(rt);
                }
                return;
            }

            DrawEndings(settings);
            DrawInGame(rt);
            DrawLeaderboard();
            DrawPlayTest(rt);
        }

        // ------------------------------------------------------------------
        static void DrawEndings(PuzzleSettings settings)
        {
            var so = new SerializedObject(settings);
            so.Update();

            Head("Aturan ending");
            var min = so.FindProperty("goodEndingMinutes");
            EditorGUILayout.PropertyField(min, new GUIContent("Batas GOOD ending (menit)", min.tooltip));
            if (min.floatValue <= 0f)
                Note("Batas 0: tidak ada batas waktu, pemain selalu mendapat GOOD ending.");
            else
                Note("Tamat dalam " + VanceLeaderboard.FormatTime(min.floatValue * 60f) +
                     " atau kurang = GOOD ending. Lebih lama = BAD ending.\n\n" +
                     "Yang tidak dihitung: prolog di layar hitam, menu jeda, dan waktu saat aplikasi " +
                     "ditinggal ke latar belakang. Waktu berhenti tepat saat puzzle terakhir selesai, " +
                     "jadi dialog penutup tidak ikut dihitung.");

            Head("GOOD ending");
            Field(so, "goodEndingTitle", "Judul layar penutup");
            Field(so, "epilogue", "Epilog", true);
            Field(so, "endText", "Teks layar penutup");
            Field(so, "goodEndingTrack", "Lagu (nama di Music Player)");

            Head("BAD ending");
            Field(so, "badEndingTitle", "Judul layar penutup");
            Field(so, "badEpilogue", "Epilog", true);
            Field(so, "badEndText", "Teks layar penutup");
            Field(so, "badEndingTrack", "Lagu (nama di Music Player)");
            Field(so, "showGoodEndingHint", "Beri tahu batas waktunya");

            var bad = so.FindProperty("badEpilogue");
            if (bad != null && bad.arraySize == 0)
                Note("Epilog BAD masih kosong, jadi BAD ending memakai epilog GOOD. Isi supaya kedua " +
                     "ending terasa berbeda.");
            Note("Lagu boleh dikosongkan. Kalau diisi, namanya harus sama persis dengan nama di " +
                 "daftar Tracks pada Music Player (Vance > 6. Suara).");

            so.ApplyModifiedProperties();
        }

        static void DrawInGame(PuzzleRuntime rt)
        {
            Head("Dalam permainan");
            var ro = new SerializedObject(rt);
            ro.Update();
            Field(ro, "showTimer", "Tampilkan waktu di layar");
            Field(ro, "timerWarnPastLimit", "Waktu memerah setelah lewat batas");
            Field(ro, "showSkipButton", "Tombol LEWATI di dialog");
            Field(ro, "skipLabel", "Tulisan tombol lewati");
            Field(ro, "useLeaderboard", "Tulis nama & papan skor setelah tamat");
            ro.ApplyModifiedProperties();
            Note("Tombol LEWATI muncul di atas kotak dialog selama masih ada baris berikutnya. " +
                 "Baris yang dilewati tetap tercatat di LOG, dan hadiah dari dialog tetap diberikan.");
        }

        static void DrawLeaderboard()
        {
            Head("Papan skor");
            var menu = Object.FindObjectOfType<GameMenuUI>();
            if (menu != null)
            {
                var mo = new SerializedObject(menu);
                mo.Update();
                Field(mo, "showLeaderboardButton", "Tombol PAPAN SKOR di Menu Utama");
                Field(mo, "allowLeaderboardReset", "Tombol HAPUS SEMUA di halaman itu");
                mo.ApplyModifiedProperties();
            }
            else Note("Menu belum dibuat. Tombol PAPAN SKOR muncul di Menu Utama setelah menu dibuat " +
                      "lewat Vance > 7. Menu & Tampilan.");

            Note("Papan skor disimpan di perangkat tempat game dimainkan, terpisah dari save game. " +
                 "Setiap HP punya papan skor sendiri. Daftar di bawah ini papan skor milik Editor, " +
                 "bukan milik HP Anda.");

            var list = VanceLeaderboard.Entries;
            if (list.Count == 0) EditorGUILayout.LabelField("  (kosong)", EditorStyles.miniLabel);
            int n = Mathf.Min(list.Count, VanceLeaderboard.ShowRows);
            for (int i = 0; i < n; i++)
            {
                var e = list[i];
                EditorGUILayout.LabelField("  " + (i + 1) + ".  " + e.name + "   " +
                                           VanceLeaderboard.FormatTime(e.seconds) + "   " +
                                           (e.good ? "GOOD" : "BAD") + "   " + e.date, EditorStyles.miniLabel);
            }
            if (list.Count > n)
                EditorGUILayout.LabelField("  ... dan " + (list.Count - n) + " lainnya", EditorStyles.miniLabel);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Isi 5 data contoh"))
                {
                    VanceLeaderboard.Add("ANDI", 612f, true);
                    VanceLeaderboard.Add("BUDI", 845f, true);
                    VanceLeaderboard.Add("CITRA", 1105f, true);
                    VanceLeaderboard.Add("DEWI", 1390f, false);
                    VanceLeaderboard.Add("EKO", 1712f, false);
                }
                if (GUILayout.Button("Hapus semua catatan") &&
                    EditorUtility.DisplayDialog("Vance", "Hapus semua catatan papan skor di Editor?", "Hapus", "Batal"))
                    VanceLeaderboard.Clear();
            }
            Note("Di HP, papan skor dihapus lewat tombol HAPUS SEMUA (kalau dinyalakan), atau lewat " +
                 "Pengaturan HP > Aplikasi > game ini > Hapus data. Cara kedua ikut menghapus save game.");
        }

        static void DrawPlayTest(PuzzleRuntime rt)
        {
            Head("Coba ending");
            if (!EditorApplication.isPlaying)
            {
                Note("Tekan Play lalu MULAI BARU. Tombol di sini bisa langsung menamatkan permainan " +
                     "dengan ending pilihan Anda, tanpa harus menyelesaikan semua puzzle.");
                return;
            }
            if (!rt.IsPlaying)
            {
                Note("Permainan belum berjalan. Tekan MULAI BARU atau LANJUTKAN dulu.");
                return;
            }

            EditorGUILayout.LabelField("Waktu bermain: " + VanceLeaderboard.FormatTime(rt.PlayTime) +
                                       (rt.IsOnGoodPace ? "   (masih GOOD ending)" : "   (sudah BAD ending)"));
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Tamat sekarang: GOOD", GUILayout.Height(26))) rt.FinishNow(true);
                if (GUILayout.Button("Tamat sekarang: BAD", GUILayout.Height(26))) rt.FinishNow(false);
            }
            Note("Hasil percobaan ini ikut masuk papan skor Editor. Hapus lewat tombol di atas kalau perlu.");
        }

        static void Field(SerializedObject so, string name, string label, bool children = false)
        {
            var p = so.FindProperty(name);
            if (p == null) return;
            EditorGUILayout.PropertyField(p, new GUIContent(label, p.tooltip), children);
        }
    }
}
