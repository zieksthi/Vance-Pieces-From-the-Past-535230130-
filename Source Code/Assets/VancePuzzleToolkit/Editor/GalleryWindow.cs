using UnityEditor;
using UnityEngine;

namespace Vance.PuzzleToolkit.EditorTools
{
    // =====================================================================
    // 12. GALERI
    // =====================================================================
    public class GalleryWindow : VanceWindow
    {
        [MenuItem("Vance/12. Galeri", false, 24)]
        public static void Open()
        {
            var w = GetWindow<GalleryWindow>("12. Galeri");
            w.minSize = new Vector2(400, 460);
        }

        protected override string Intro
        {
            get
            {
                return "Hadiah setelah tamat: halaman GALERI di Menu Utama berisi gambar pilihan Anda, " +
                       "misalnya konsep art, karakter, dan ruangan mansion. Galeri terbuka setelah pemain " +
                       "menamatkan permainan sekali, GOOD maupun BAD ending.";
            }
        }

        protected override void Draw()
        {
            if (NeedsRuntime()) return;
            var rt = Object.FindObjectOfType<PuzzleRuntime>();
            var settings = rt.settings;
            if (settings == null)
            {
                Warn("Puzzle Runtime di scene ini belum memakai aset PuzzleSettings, jadi isi galeri " +
                     "tidak akan terbaca saat bermain.");
                if (GUILayout.Button("Pasang Assets/Puzzles/PuzzleSettings.asset ke Puzzle Runtime"))
                {
                    Undo.RecordObject(rt, "Pasang PuzzleSettings");
                    rt.settings = VanceUtil.Settings();
                    EditorUtility.SetDirty(rt);
                }
                return;
            }

            Head("Tambah gambar");
            DropArea(settings);
            Note("Gambar harus bertipe Sprite (2D and UI): klik file gambarnya di Project, ubah " +
                 "Texture Type di Inspector, lalu Apply. Judul diisi otomatis dari nama file, " +
                 "dan bisa Anda ganti di bawah.");

            Head("Isi galeri");
            var so = new SerializedObject(settings);
            so.Update();
            var list = so.FindProperty("gallery");
            EditorGUILayout.PropertyField(list, new GUIContent("Gambar (" + list.arraySize + ")", list.tooltip), true);
            int filled = VanceGallery.Count(settings);
            if (list.arraySize > filled)
                Warn((list.arraySize - filled) + " baris belum berisi gambar, dan tidak akan ditampilkan.");
            if (filled == 0)
                Note("Galeri masih kosong, jadi tombol GALERI belum muncul di Menu Utama.");
            else
                Note(filled + " gambar. Di dalam game, galeri menampilkan 8 gambar per halaman, " +
                     "dan setiap gambar bisa diketuk untuk dilihat besar.");

            Head("Mode demo");
            var demo = so.FindProperty("galleryAlwaysOpen");
            EditorGUILayout.PropertyField(demo, new GUIContent("Buka tanpa harus tamat", demo.tooltip));
            so.ApplyModifiedProperties();
            if (settings.galleryAlwaysOpen)
                Warn("Galeri terbuka untuk semua orang tanpa harus tamat. Bagus untuk demo ke penguji, " +
                     "tapi matikan lagi sebelum build final supaya galeri tetap jadi hadiah.");

            Head("Menu Utama");
            var menu = Object.FindObjectOfType<GameMenuUI>();
            if (menu != null)
            {
                var mo = new SerializedObject(menu);
                mo.Update();
                var p = mo.FindProperty("showGalleryButton");
                EditorGUILayout.PropertyField(p, new GUIContent("Tombol GALERI di Menu Utama", p.tooltip));
                mo.ApplyModifiedProperties();
                Note("Sebelum terbuka, tombolnya tetap tampil dengan tulisan GALERI (TERKUNCI). Isinya " +
                     "berupa kotak bertanda tanya sebanyak jumlah gambar, supaya pemain tahu ada hadiah " +
                     "yang menunggu.");
            }
            else Note("Menu belum dibuat. Buat dulu lewat Vance > 7. Menu & Tampilan.");

            Head("Coba di Editor");
            EditorGUILayout.LabelField("Status galeri di Editor: " +
                                       (VanceGallery.IsUnlocked ? "TERBUKA" : "TERKUNCI"));
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Buka galeri")) VanceGallery.Unlock();
                if (GUILayout.Button("Kunci lagi")) VanceGallery.Lock();
            }
            Note("Status ini milik Editor saja. Di HP, galeri terbuka setelah pemain tamat. " +
                 "Perubahan terlihat saat Menu Utama dibuka lagi.");
        }

        /// <summary>Kotak untuk menyeret banyak gambar sekaligus dari jendela Project.</summary>
        static void DropArea(PuzzleSettings settings)
        {
            var rect = GUILayoutUtility.GetRect(0f, 54f, GUILayout.ExpandWidth(true));
            GUI.Box(rect, "Seret satu atau beberapa gambar ke sini", EditorStyles.helpBox);

            var e = Event.current;
            if (!rect.Contains(e.mousePosition)) return;
            if (e.type != EventType.DragUpdated && e.type != EventType.DragPerform) return;

            bool any = false;
            foreach (var o in DragAndDrop.objectReferences) if (ToSprite(o) != null) any = true;
            DragAndDrop.visualMode = any ? DragAndDropVisualMode.Copy : DragAndDropVisualMode.Rejected;

            if (e.type == EventType.DragPerform)
            {
                DragAndDrop.AcceptDrag();
                int added = 0, skipped = 0;
                Undo.RecordObject(settings, "Tambah gambar galeri");
                if (settings.gallery == null) settings.gallery = new System.Collections.Generic.List<GalleryEntry>();
                foreach (var o in DragAndDrop.objectReferences)
                {
                    var sp = ToSprite(o);
                    if (sp == null) { skipped++; continue; }
                    settings.gallery.Add(new GalleryEntry { title = Pretty(o.name), image = sp, caption = "" });
                    added++;
                }
                EditorUtility.SetDirty(settings);
                if (skipped > 0)
                    EditorUtility.DisplayDialog("Vance",
                        added + " gambar ditambahkan. " + skipped + " file dilewati karena bukan Sprite.\n\n" +
                        "Ubah Texture Type file itu menjadi Sprite (2D and UI), Apply, lalu seret lagi.", "OK");
            }
            e.Use();
        }

        /// <summary>Sprite langsung, atau Sprite di dalam file gambar yang diseret.</summary>
        static Sprite ToSprite(Object o)
        {
            var sp = o as Sprite;
            if (sp != null) return sp;
            if (o is Texture2D)
                return AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GetAssetPath(o));
            return null;
        }

        /// <summary>"konsep_ruang_tamu" menjadi "Konsep Ruang Tamu".</summary>
        static string Pretty(string fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return "Gambar";
            var words = fileName.Replace('_', ' ').Replace('-', ' ').Split(' ');
            var sb = new System.Text.StringBuilder();
            foreach (var w in words)
            {
                if (w.Length == 0) continue;
                if (sb.Length > 0) sb.Append(' ');
                sb.Append(char.ToUpperInvariant(w[0]));
                if (w.Length > 1) sb.Append(w.Substring(1));
            }
            return sb.Length == 0 ? "Gambar" : sb.ToString();
        }
    }
}
