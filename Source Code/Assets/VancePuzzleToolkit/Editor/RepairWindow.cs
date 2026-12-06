using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Vance.PuzzleToolkit.EditorTools
{
    /// <summary>
    /// Perbaikan setelah paket diganti: membersihkan komponen rusak (Missing Script)
    /// dan memasang kembali bagian yang hilang.
    /// </summary>
    public class RepairWindow : VanceWindow
    {
        int missingCount = -1;
        readonly List<string> broken = new List<string>();

        [MenuItem("Vance/0. Perbaiki Scene", false, 0)]
        public static void Open()
        {
            var w = GetWindow<RepairWindow>("0. Perbaiki");
            w.minSize = new Vector2(400, 420);
            w.Scan();
        }

        protected override string Intro
        {
            get
            {
                return "Dipakai bila setelah mengganti paket, pemain / tombol / titik tengah layar hilang, " +
                       "atau Inspector menampilkan tulisan Missing (Mono Script).";
            }
        }

        protected override void Draw()
        {
            Head("1. Periksa Console dulu");
            Note("Kalau ada tulisan merah di Console, SEMUA script mati dan tidak ada yang berfungsi. " +
                 "Penyebab paling sering: ada dua folder toolkit sekaligus di dalam Assets. " +
                 "Hapus salah satunya, lalu lihat lagi Console.");
            if (GUILayout.Button("Buka jendela Console")) EditorApplication.ExecuteMenuItem("Window/General/Console");

            Head("2. Komponen rusak di scene ini");
            if (GUILayout.Button("Periksa Sekarang")) Scan();

            if (missingCount < 0) Note("Belum diperiksa.");
            else if (missingCount == 0) Ok("Tidak ada komponen rusak di scene ini.");
            else
            {
                Warn(missingCount + " komponen rusak ditemukan. Ini terjadi karena folder paket dihapus lalu disalin ulang, " +
                     "sehingga Unity menganggap script-nya sebagai script yang berbeda.");
                foreach (var n in broken) EditorGUILayout.LabelField("  " + n, EditorStyles.miniLabel);
                EditorGUILayout.Space(4);
                if (Big("Bersihkan Komponen Rusak")) Clean();
            }

            Head("3. Pasang ulang yang hilang");
            var rt = Object.FindObjectOfType<PuzzleRuntime>();
            var inter = Object.FindObjectOfType<PuzzleInteractor>();
            var player = Object.FindObjectOfType<MobilePlayerController>();

            EditorGUILayout.LabelField((rt != null ? "ADA" : "HILANG") + "   Pengatur permainan");
            EditorGUILayout.LabelField((inter != null ? "ADA" : "HILANG") + "   Interaksi di kamera");
            EditorGUILayout.LabelField((player != null ? "ADA" : "HILANG") + "   Pemain mobile");

            EditorGUILayout.Space(4);
            if (GUILayout.Button("Buka Vance > 1. Siapkan Scene")) SetupWindow.Open();
            Note("Di jendela itu: Buat Semuanya Sekaligus kalau pemain lama sudah dihapus, " +
                 "atau Pasang ke Pemain yang Sudah Ada kalau objek pemainnya masih utuh.");

            Head("4. Aset puzzle yang rusak");
            Note("Kalau aset di Assets/Puzzles menampilkan tulisan Missing Script, isinya tidak bisa dipulihkan. " +
                 "Hapus aset itu lalu buat ulang lewat Vance > 2. Puzzle. " +
                 "Mulai versi ini, paket sudah membawa file .meta sendiri, jadi masalah ini tidak terulang pada pembaruan berikutnya.");
        }

        void Scan()
        {
            broken.Clear();
            missingCount = 0;
            foreach (var go in Object.FindObjectsOfType<GameObject>(true))
            {
                int n = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);
                if (n <= 0) continue;
                missingCount += n;
                if (broken.Count < 30) broken.Add(go.name + "  (" + n + ")");
            }
            Repaint();
        }

        void Clean()
        {
            int removed = 0;
            foreach (var go in Object.FindObjectsOfType<GameObject>(true))
            {
                int n = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);
                if (n <= 0) continue;
                Undo.RegisterCompleteObjectUndo(go, "Bersihkan komponen rusak");
                removed += GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);
            }
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Scan();
            EditorUtility.DisplayDialog("Vance",
                removed + " komponen rusak dihapus.\n\nLanjut ke langkah 3 untuk memasang ulang pemain dan pengatur permainan.", "OK");
        }
    }
}
