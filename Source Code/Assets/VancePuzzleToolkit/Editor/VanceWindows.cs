using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Vance.PuzzleToolkit.EditorTools
{
    // =====================================================================
    // 1. SIAPKAN SCENE
    // =====================================================================
    public class SetupWindow : VanceWindow
    {
        [MenuItem("Vance/1. Siapkan Scene", false, 1)]
        public static void Open()
        {
            var w = GetWindow<SetupWindow>("1. Siapkan Scene");
            w.minSize = new Vector2(360, 380);
        }

        protected override string Intro
        {
            get { return "Dikerjakan sekali per scene. Setelah ini, lanjut ke tool lain di menu Vance."; }
        }

        protected override void Draw()
        {
            var rt = Object.FindObjectOfType<PuzzleRuntime>();
            var player = Object.FindObjectOfType<MobilePlayerController>();
            var inter = Object.FindObjectOfType<PuzzleInteractor>();

            Head("Keadaan scene ini");
            Row("Pengatur permainan", rt != null);
            Row("Kamera bisa berinteraksi", inter != null);
            Row("Pemain mobile", player != null);

            if (rt != null && inter != null)
            {
                EditorGUILayout.Space(6);
                Ok("Scene sudah siap dipakai.");
                if (GUILayout.Button("Pilih pengatur permainan")) Selection.activeGameObject = rt.gameObject;
                if (GUILayout.Button("Ubah judul game, prolog, epilog")) Selection.activeObject = VanceUtil.Settings();

                EyeHeight(player);
                return;
            }

            Head("Belum punya pemain sama sekali");
            if (Card("Buat Semuanya Sekaligus", "Pemain mobile (joystick + usap layar), kamera, interaksi, suara langkah, dan pengatur permainan.", null))
                CreateEverything();

            Head("Sudah punya pemain sendiri");
            Note("Pilih KAMERA pemain Anda di Hierarchy, lalu tekan tombol di bawah.");
            var cam = GuessCamera();
            EditorGUILayout.LabelField("Kamera yang akan dipakai: " + (cam != null ? cam.name : "(tidak ada)"));
            if (Big("Pasang ke Pemain yang Sudah Ada")) SetupExisting();
        }


        // ==================================================================
        /// <summary>
        /// Tinggi mata pemain, lengkap dengan alat ukur. Keluhan "pemainnya terasa
        /// pendek" lebih sering datang dari ruangan yang dimodelkan kebesaran
        /// daripada dari angka tinggi matanya, jadi di sini keduanya bisa dibandingkan
        /// langsung sebelum angkanya diubah.
        /// </summary>
        static void EyeHeight(MobilePlayerController player)
        {
            Head("Tinggi mata pemain");

            if (player == null)
            {
                Note("Objek pemain belum ketemu.");
                return;
            }

            EditorGUI.BeginChangeCheck();
            float stand = EditorGUILayout.Slider("Berdiri (meter)", player.standEyeHeight, 1.2f, 2.1f);
            float crouch = EditorGUILayout.Slider("Jongkok (meter)", player.crouchEyeHeight, 0.6f, 1.5f);
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(player, "Ubah tinggi mata");
                player.standEyeHeight = stand;
                player.crouchEyeHeight = Mathf.Min(crouch, stand - 0.1f);
                EditorUtility.SetDirty(player);
                ApplyEyeNow(player);
            }

            Note("Tinggi mata orang dewasa sekitar 1,60-1,75 meter, bukan tinggi badannya. " +
                 "Saat Play berjalan, perubahan di sini langsung terlihat.");

            // ---- periksa titik nol objek pemain
            var cc = player.GetComponent<CharacterController>();
            if (cc != null)
            {
                float footOffset = cc.center.y - cc.height * 0.5f;
                if (Mathf.Abs(footOffset) > 0.05f)
                {
                    Warn("Titik nol objek pemain tidak berada di telapak kakinya (selisih " +
                         footOffset.ToString("0.00") + " m). Tinggi mata dihitung dari titik nol itu, " +
                         "jadi pandangan ikut meleset sebanyak itu juga.\n\n" +
                         "Perbaiki dengan menyetel Center = (0, " + (cc.height * 0.5f).ToString("0.00") +
                         ", 0) pada Character Controller.");
                    if (GUILayout.Button("Betulkan Center-nya sekarang"))
                    {
                        Undo.RecordObject(cc, "Betulkan center");
                        cc.center = new Vector3(cc.center.x, cc.height * 0.5f, cc.center.z);
                        EditorUtility.SetDirty(cc);
                    }
                }
                else
                {
                    EditorGUILayout.LabelField("Tinggi kapsul pemain: " + cc.height.ToString("0.00") + " m",
                                               EditorStyles.miniLabel);
                }
            }

            // ---- alat ukur
            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Ukur benda di scene", EditorStyles.boldLabel);
            Note("Pilih sebuah objek di Hierarchy, misalnya daun pintu atau meja. " +
                 "Kalau pintu Anda jauh lebih tinggi dari 2 meter, yang kekecilan bukan pemainnya, " +
                 "melainkan ruangannya yang dimodelkan kebesaran.");

            var sel = Selection.activeGameObject;
            if (sel == null) { EditorGUILayout.LabelField("(belum ada objek terpilih)"); return; }

            var rends = sel.GetComponentsInChildren<Renderer>();
            if (rends.Length == 0)
            {
                EditorGUILayout.LabelField(sel.name + ": tidak punya bentuk yang bisa diukur");
                return;
            }

            Bounds bb = rends[0].bounds;
            for (int i = 1; i < rends.Length; i++) bb.Encapsulate(rends[i].bounds);

            EditorGUILayout.LabelField(sel.name + "  -  tinggi " + bb.size.y.ToString("0.00") +
                                       " m, lebar " + bb.size.x.ToString("0.00") +
                                       " m, tebal " + bb.size.z.ToString("0.00") + " m");

            if (bb.size.y > 2.6f && bb.size.y < 12f)
                Warn("Setinggi " + bb.size.y.ToString("0.0") + " meter. Pintu sungguhan sekitar 2 meter. " +
                     "Kalau ini memang pintu, seluruh ruangan kemungkinan berskala " +
                     (bb.size.y / 2.05f).ToString("0.0") + "x terlalu besar. Mengecilkan modelnya jauh lebih " +
                     "baik daripada meninggikan pemain, karena semua jarak dan kecepatan jalan ikut benar.");
        }

        /// <summary>Terapkan tinggi mata baru saat Play sedang berjalan.</summary>
        static void ApplyEyeNow(MobilePlayerController player)
        {
            if (!Application.isPlaying || player.playerCamera == null) return;
            var p = player.playerCamera.transform.localPosition;
            player.playerCamera.transform.localPosition =
                new Vector3(p.x, player.standEyeHeight, p.z);
        }

        static void Row(string label, bool ok)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Label(ok ? "OK" : "belum", GUILayout.Width(45));
                GUILayout.Label(label);
            }
        }

        static GameObject GuessCamera()
        {
            var sel = VanceUtil.Pick();
            if (sel != null && sel.GetComponent<Camera>() != null) return sel;
            var cam = Camera.main;
            if (cam != null) return cam.gameObject;
            var any = Object.FindObjectOfType<Camera>();
            return any != null ? any.gameObject : null;
        }

        public static PuzzleRuntime EnsureRuntime()
        {
            var rt = Object.FindObjectOfType<PuzzleRuntime>();
            if (rt == null)
            {
                var go = new GameObject("PuzzleRuntime");
                rt = go.AddComponent<PuzzleRuntime>();
                Undo.RegisterCreatedObjectUndo(go, "Siapkan scene");
                EditorSceneManager.MarkSceneDirty(go.scene);
            }
            if (rt.settings == null)
            {
                rt.settings = VanceUtil.Settings();
                EditorUtility.SetDirty(rt);
            }
            return rt;
        }

        static void CreateEverything()
        {
            var body = new GameObject("Player");
            var sv = SceneView.lastActiveSceneView;
            body.transform.position = (sv != null ? sv.pivot : Vector3.zero) + Vector3.up * 0.1f;
            var cc = body.AddComponent<CharacterController>();
            cc.height = 1.8f; cc.radius = 0.3f; cc.center = new Vector3(0f, 0.9f, 0f);

            var camGo = new GameObject("PlayerCamera");
            camGo.transform.SetParent(body.transform, false);
            camGo.transform.localPosition = new Vector3(0f, 1.65f, 0f);
            var cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.05f;
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<PuzzleInteractor>();

            body.AddComponent<PlayerFootsteps>();
            body.AddComponent<MobilePlayerController>();
            try { body.tag = "Player"; } catch { }
            Undo.RegisterCreatedObjectUndo(body, "Buat pemain");

            foreach (var other in Object.FindObjectsOfType<AudioListener>())
                if (other.gameObject != camGo) other.enabled = false;

            var rt = EnsureRuntime();
            rt.playerRoot = body.transform;
            EditorUtility.SetDirty(rt);
            VanceUtil.Done(body);

            EditorUtility.DisplayDialog("Vance",
                "Selesai.\n\n- Joystick kiri untuk berjalan\n- Usap layar untuk melihat ke segala arah\n" +
                "- Tombol SENTER dan JONGKOK muncul di kanan bawah\n\nLanjut ke Vance > 2. Puzzle.", "OK");
        }

        static void SetupExisting()
        {
            var cam = GuessCamera();
            if (cam == null)
            {
                EditorUtility.DisplayDialog("Vance", "Tidak ada kamera di scene. Pilih kamera pemain Anda dulu.", "OK");
                return;
            }
            if (cam.GetComponent<PuzzleInteractor>() == null) Undo.AddComponent<PuzzleInteractor>(cam);

            var rt = EnsureRuntime();
            if (rt.playerRoot == null) rt.playerRoot = cam.transform.root;
            EditorUtility.SetDirty(rt);
            VanceUtil.Done(cam);

            EditorUtility.DisplayDialog("Vance",
                "Interaksi dipasang di kamera '" + cam.name + "'.\n\n" +
                "Agar pemain berhenti saat puzzle terbuka, tambahkan di awal Update() script gerak Anda:\n\n" +
                "var rt = Vance.PuzzleToolkit.PuzzleRuntime.Instance;\nif (rt != null && rt.IsBusy) return;", "OK");
        }
    }

    // =====================================================================
    // 2. PUZZLE
    // =====================================================================
    public class PuzzleWindow : VanceWindow
    {
        struct Kind
        {
            public PuzzleKind kind; public string button, what, example;
            public Kind(PuzzleKind k, string b, string w, string e) { kind = k; button = b; what = w; example = e; }
        }

        static readonly Kind[] Kinds =
        {
            new Kind(PuzzleKind.Keypad,    "Keypad Kode",   "Pemain mengetik kode angka (atau huruf) lalu menekan OK.", "Brankas (5A), Brankas Loteng (5C)"),
            new Kind(PuzzleKind.Sequence,  "Susun Urutan",  "Ketuk dua benda untuk menukar posisinya.",                 "Rak Buku (3A), Piringan Hitam (3B)"),
            new Kind(PuzzleKind.Clock,     "Jam",           "Putar jarum jam dan menit ke waktu tertentu.",             "Jam Dinding Antik (2A)"),
            new Kind(PuzzleKind.RadioDial, "Radio",         "Geser frekuensi sampai jarum tepat.",                      "Radio Komunikasi (2B)"),
            new Kind(PuzzleKind.WireMatch, "Sambung Kabel", "Sambungkan kabel kiri ke kanan yang sewarna.",             "Kotak Sekring (4A)"),
            new Kind(PuzzleKind.Jigsaw,    "Jigsaw",        "Susun kepingan gambar. Bisa dilanjut keypad kode.",        "Passkey Pintu Utama (5B)"),
            new Kind(PuzzleKind.ItemLock,  "Butuh Item",    "Tanpa mini-game. Terbuka bila pemain membawa item.",       "Laci berkunci (1A), Slot Sekring (4B)")
        };

        [MenuItem("Vance/2. Puzzle", false, 2)]
        public static void Open()
        {
            var w = GetWindow<PuzzleWindow>("2. Puzzle");
            w.minSize = new Vector2(380, 520);
        }

        protected override string Intro
        {
            get { return "Pilih objek di Hierarchy, lalu klik jenis puzzle. Tanpa memilih apa pun, dibuatkan kubus penanda."; }
        }

        protected override void Draw()
        {
            if (NeedsRuntime()) return;
            var sel = SelectionBox("Puzzle dipasang ke:", "Tidak ada objek terpilih - akan dibuat kubus baru.");

            Head("Jenis puzzle");
            foreach (var k in Kinds)
                if (Card(k.button, k.what, k.example)) Create(k.kind, sel);

            Head("Puzzle di scene ini");
            var list = Object.FindObjectsOfType<PuzzleObject>(true).OrderBy(t => t.name).ToArray();
            if (list.Length == 0) { Note("Belum ada."); return; }
            foreach (var p in list)
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    string kind = p.definition != null ? p.definition.kind.ToString() : "belum diisi";
                    GUILayout.Label(kind + "  -  " + p.name, GUILayout.ExpandWidth(true));
                    if (GUILayout.Button("Pilih", GUILayout.Width(48)))
                    {
                        Selection.activeGameObject = p.gameObject;
                        EditorGUIUtility.PingObject(p.gameObject);
                    }
                    if (GUILayout.Button("Lihat", GUILayout.Width(48)) && SceneView.lastActiveSceneView != null)
                    {
                        Selection.activeGameObject = p.gameObject;
                        SceneView.lastActiveSceneView.FrameSelected();
                    }
                }
            }
        }

        static void Create(PuzzleKind kind, GameObject sel)
        {
            string baseName = sel != null ? sel.name : kind.ToString();
            var go = VanceUtil.Target(sel, "Puzzle_" + baseName);
            if (go == null) return;

            var d = ScriptableObject.CreateInstance<PuzzleDefinition>();
            d.kind = kind;
            ProposalPresets.ApplyDefaults(d);
            d.puzzleId = VanceUtil.UniqueId(VanceUtil.Slug(baseName));
            d.displayName = baseName;
            d.title = baseName.ToUpperInvariant();

            VanceUtil.EnsureFolder(DataFolder);
            string path = AssetDatabase.GenerateUniqueAssetPath(DataFolder + "/Puzzle_" + VanceUtil.Slug(baseName) + ".asset");
            AssetDatabase.CreateAsset(d, path);
            AssetDatabase.SaveAssets();

            var po = Undo.AddComponent<PuzzleObject>(go);
            po.definition = d;
            po.nodeId = d.puzzleId;
            po.objectName = d.displayName;
            EditorUtility.SetDirty(po);
            VanceUtil.Done(go);
        }
    }

    // =====================================================================
    // 3. PINTU & KUNCI
    // =====================================================================
    public class DoorWindow : VanceWindow
    {
        DoorMotion motion = DoorMotion.Swing;
        int hingeSide;          // 0 = kiri, 1 = kanan
        bool canClose = true;

        [MenuItem("Vance/3. Pintu & Kunci", false, 3)]
        public static void Open()
        {
            var w = GetWindow<DoorWindow>("3. Pintu");
            w.minSize = new Vector2(380, 460);
        }

        protected override string Intro
        {
            get { return "Pilih objek pintu, rak, atau penghalang di Hierarchy, lalu tekan Buat Pintu. Engsel dipasang otomatis."; }
        }

        protected override void Draw()
        {
            if (NeedsRuntime()) return;
            var sel = SelectionBox("Pintu dibuat dari:", "Tidak ada objek terpilih - akan dibuat kubus sebagai pintu.");

            Head("Cara membuka");
            motion = (DoorMotion)EditorGUILayout.EnumPopup("Gerakan", motion);
            Note(Describe(motion));

            if (motion == DoorMotion.Swing)
            {
                hingeSide = EditorGUILayout.Popup("Posisi engsel", hingeSide, new[] { "Kiri", "Kanan" });
                Note("Engsel dibuat otomatis di tepi pintu, jadi pintu berputar seperti pintu sungguhan, bukan berputar di tengah.");
            }
            canClose = EditorGUILayout.ToggleLeft("Boleh ditutup lagi setelah dibuka", canClose);

            EditorGUILayout.Space(6);
            if (Big("Buat Pintu")) Create(sel);

            Head("Mengunci pintu")
            ;
            Note("Setelah pintu dibuat, isi bagian Syarat di Inspector:\n" +
                 "- Kunci fisik: isi 'Item yang harus dibawa pemain' dengan item kunci, dan centang 'Item itu habis setelah dipakai'.\n" +
                 "- Terkunci sampai puzzle selesai: isi 'Penanda yang harus sudah ada' dengan penanda dari puzzle itu.\n" +
                 "- Tidak terkunci: kosongkan keduanya.");

            Head("Pintu di scene ini");
            var list = Object.FindObjectsOfType<PuzzleDoor>(true).OrderBy(t => t.name).ToArray();
            if (list.Length == 0) { Note("Belum ada."); return; }
            foreach (var d in list)
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    bool locked = d.requirement != null && !d.requirement.IsEmpty;
                    GUILayout.Label((locked ? "terkunci" : "bebas") + "  -  " + d.motion + "  -  " + d.name, GUILayout.ExpandWidth(true));
                    if (GUILayout.Button("Pilih", GUILayout.Width(48)))
                    {
                        Selection.activeGameObject = d.gameObject;
                        EditorGUIUtility.PingObject(d.gameObject);
                    }
                }
            }
        }

        static string Describe(DoorMotion m)
        {
            switch (m)
            {
                case DoorMotion.Swing: return "Berputar pada engsel. Untuk pintu kamar, pintu utama, gerbang.";
                case DoorMotion.Slide: return "Bergeser lurus. Untuk rak buku yang menggeser, pintu geser, panel rahasia.";
                default: return "Langsung hilang. Untuk penghalang, papan kayu, puing.";
            }
        }

        void Create(GameObject sel)
        {
            var door = VanceUtil.Target(sel, "Pintu");
            if (door == null) return;

            if (motion == DoorMotion.Swing)
            {
                var pivot = MakeHinge(door, hingeSide == 0 ? -1 : 1);
                var pd = Undo.AddComponent<PuzzleDoor>(pivot);
                pd.motion = DoorMotion.Swing;
                pd.movable = pivot.transform;
                pd.swingAngle = hingeSide == 0 ? 95f : -95f;
                pd.objectName = door.name;
                pd.nodeId = VanceUtil.Slug(door.name);
                pd.canClose = canClose;
                EditorUtility.SetDirty(pd);
                VanceUtil.Done(pivot);
            }
            else
            {
                var pd = Undo.AddComponent<PuzzleDoor>(door);
                pd.motion = motion;
                pd.movable = door.transform;
                pd.objectName = door.name;
                pd.nodeId = VanceUtil.Slug(door.name);
                pd.canClose = canClose && motion == DoorMotion.Slide;
                if (motion == DoorMotion.Slide) pd.slideOffset = SlideGuess(door);
                EditorUtility.SetDirty(pd);
                VanceUtil.Done(door);
            }
        }

        /// <summary>Bungkus pintu dengan objek engsel di tepinya, lalu kembalikan objek engsel itu.</summary>
        static GameObject MakeHinge(GameObject door, int side)
        {
            Bounds lb = LocalBounds(door);
            Vector3 hingeLocal = new Vector3(lb.center.x + side * lb.extents.x, lb.center.y, lb.center.z);

            var pivot = new GameObject(door.name + "_Engsel");
            pivot.transform.SetParent(door.transform.parent, false);
            pivot.transform.position = door.transform.TransformPoint(hingeLocal);
            pivot.transform.rotation = door.transform.rotation;
            Undo.RegisterCreatedObjectUndo(pivot, "Buat engsel");
            Undo.SetTransformParent(door.transform, pivot.transform, "Pasang pintu ke engsel");
            return pivot;
        }

        /// <summary>Batas objek dalam ruang lokalnya sendiri.</summary>
        static Bounds LocalBounds(GameObject go)
        {
            var filters = go.GetComponentsInChildren<MeshFilter>();
            if (filters.Length == 0) return new Bounds(Vector3.zero, Vector3.one * 0.5f);

            bool first = true;
            var b = new Bounds();
            foreach (var mf in filters)
            {
                if (mf.sharedMesh == null) continue;
                var mb = mf.sharedMesh.bounds;
                for (int i = 0; i < 8; i++)
                {
                    var corner = mb.center + Vector3.Scale(mb.extents, Corner(i));
                    var local = go.transform.InverseTransformPoint(mf.transform.TransformPoint(corner));
                    if (first) { b = new Bounds(local, Vector3.zero); first = false; }
                    else b.Encapsulate(local);
                }
            }
            return first ? new Bounds(Vector3.zero, Vector3.one * 0.5f) : b;
        }

        static Vector3 Corner(int i)
        {
            return new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1);
        }

        /// <summary>Tebak arah geser: sepanjang sisi terpanjang pintu.</summary>
        static Vector3 SlideGuess(GameObject go)
        {
            var b = LocalBounds(go);
            return b.size.x >= b.size.z
                ? new Vector3(b.size.x * 0.95f, 0f, 0f)
                : new Vector3(0f, 0f, b.size.z * 0.95f);
        }
    }

    // =====================================================================
    // 4. DIALOG
    // =====================================================================
    public class DialogWindow : VanceWindow
    {
        DialogData editing;
        string speaker = "Arthur";
        string line = "";
        Vector2 listScroll;

        [MenuItem("Vance/4. Dialog", false, 4)]
        public static void Open()
        {
            var w = GetWindow<DialogWindow>("4. Dialog");
            w.minSize = new Vector2(400, 520);
        }

        protected override string Intro
        {
            get { return "Buat percakapan, lalu pasang ke objek atau area di scene."; }
        }

        protected override void Draw()
        {
            Head("Percakapan yang sedang dibuat");
            editing = (DialogData)EditorGUILayout.ObjectField("Aset dialog", editing, typeof(DialogData), false);
            if (editing == null)
            {
                Note("Belum ada. Buat yang baru, atau seret aset dialog yang sudah ada ke kolom di atas.");
                if (Big("Buat Dialog Baru")) editing = VanceUtil.CreateAsset<DialogData>("Dialog");
                return;
            }

            var so = new SerializedObject(editing);
            so.Update();
            EditorGUILayout.PropertyField(so.FindProperty("defaultSpeaker"), new GUIContent("Nama pembicara"));
            EditorGUILayout.PropertyField(so.FindProperty("defaultPortrait"), new GUIContent("Wajah karakter"));
            so.ApplyModifiedProperties();

            Head("Isi percakapan");
            var lines = editing.lines;
            if (lines.Length == 0) Note("Belum ada baris. Tulis di bawah lalu tekan Tambah.");

            listScroll = EditorGUILayout.BeginScrollView(listScroll, GUILayout.MaxHeight(200));
            for (int i = 0; i < lines.Length; i++)
            {
                var l = lines[i];
                using (new EditorGUILayout.HorizontalScope(EditorStyles.helpBox))
                {
                    string who = string.IsNullOrEmpty(l.speaker) ? editing.defaultSpeaker : l.speaker;
                    GUILayout.Label((i + 1) + ". " + who + ": " + l.text, EditorStyles.wordWrappedMiniLabel);
                    if (GUILayout.Button("x", GUILayout.Width(22))) { RemoveAt(i); break; }
                }
            }
            EditorGUILayout.EndScrollView();

            Head("Tambah baris");
            speaker = EditorGUILayout.TextField("Pembicara (opsional)", speaker);
            EditorGUILayout.LabelField("Kalimat");
            line = EditorGUILayout.TextArea(line, GUILayout.Height(54));
            Note("Kosongkan Pembicara untuk memakai nama bawaan. Tulis tanda minus saja untuk narasi tanpa nama.");
            using (new EditorGUI.DisabledScope(string.IsNullOrWhiteSpace(line)))
                if (Big("Tambah Baris")) AddLine();

            Head("Pasang ke scene");
            var sel = SelectionBox("Dipasang ke:", "Tidak ada objek terpilih - akan dibuat kubus penanda.");
            if (Card("Dialog Saat Diajak Bicara", "Pemain mendekat lalu menekan tombol di layar.", "NPC, foto, telepon"))
                Attach(sel, false);
            if (Card("Dialog Saat Pemain Lewat", "Berjalan sendiri saat pemain memasuki area. Dibuatkan kotak tak terlihat.", "monolog saat masuk ruangan"))
                Attach(sel, true);

            Head("Hadiah setelah bicara");
            Note("Dialog juga bisa memberi item, penanda, atau mengganti teks TUJUAN. Klik aset dialognya, lalu isi bagian Reward di Inspector.");
            if (GUILayout.Button("Pilih aset dialog ini")) Selection.activeObject = editing;
        }

        void AddLine()
        {
            Undo.RecordObject(editing, "Tambah baris dialog");
            var list = editing.lines.ToList();
            string sp = speaker != null && speaker.Trim() == "-" ? "" : speaker;
            list.Add(new DialogLine(sp, line.Trim()));
            editing.lines = list.ToArray();
            EditorUtility.SetDirty(editing);
            AssetDatabase.SaveAssets();
            line = "";
            GUI.FocusControl(null);
        }

        void RemoveAt(int i)
        {
            Undo.RecordObject(editing, "Hapus baris dialog");
            var list = editing.lines.ToList();
            list.RemoveAt(i);
            editing.lines = list.ToArray();
            EditorUtility.SetDirty(editing);
            AssetDatabase.SaveAssets();
        }

        void Attach(GameObject sel, bool auto)
        {
            var go = VanceUtil.Target(sel, auto ? "AreaDialog" : "Dialog_" + editing.name);
            if (go == null) return;

            var t = Undo.AddComponent<DialogTrigger>(go);
            t.dialog = editing;
            t.objectName = editing.name;
            t.nodeId = VanceUtil.Slug(editing.name);
            t.autoOnEnter = auto;
            if (auto)
            {
                var box = go.GetComponent<BoxCollider>();
                if (box == null) box = Undo.AddComponent<BoxCollider>(go);
                box.isTrigger = true;
                box.size = new Vector3(4f, 3f, 4f);
                var r = go.GetComponent<Renderer>();
                if (r != null) r.enabled = false;
            }
            EditorUtility.SetDirty(t);
            VanceUtil.Done(go);
        }
    }

    // =====================================================================
    // 5. ITEM & CATATAN
    // =====================================================================
    public class ItemWindow : VanceWindow
    {
        [MenuItem("Vance/5. Item & Catatan", false, 5)]
        public static void Open()
        {
            var w = GetWindow<ItemWindow>("5. Item");
            w.minSize = new Vector2(380, 420);
        }

        protected override string Intro
        {
            get { return "Benda yang bisa diambil, catatan yang bisa dibaca, dan penggabungan dua item."; }
        }

        protected override void Draw()
        {
            if (NeedsRuntime()) return;
            var sel = SelectionBox("Dipasang ke:", "Tidak ada objek terpilih - akan dibuat kubus penanda.");

            Head("Objek di scene");
            if (Card("Item yang Bisa Diambil", "Masuk ke inventory pemain. Aset itemnya dibuat sekaligus.", "kunci di vas, sobekan dokumen, sekring"))
                CreatePickup(sel);
            if (Card("Catatan / Petunjuk", "Teks atau gambar yang dibaca di layar. Bisa dibaca berulang.", "jurnal korban, kalender, catatan frekuensi"))
                VanceUtil.Attach<ClueNote>();
            if (Card("Petunjuk Senter", "Coretan yang hanya terlihat saat disorot senter.", "lukisan di loteng untuk kode brankas (5C)"))
                VanceUtil.Attach<FlashlightReveal>();

            Head("Suasana");
            if (Card("Lampu Berkedip", "Pasang ke objek yang punya Light. Pilih wataknya di Inspector: " +
                     "lilin, neon tua, bohlam mau putus, atau terang-redup pelan.",
                     "lampu lorong yang kedap-kedip, perapian di ruang tamu"))
                AttachFlicker(sel);

            Head("Penggabungan item");
            if (Card("Buat Resep Gabung", "Item A + item B = item C. Pemain menggabungkannya di inventory.", "dua sobekan dokumen jadi dokumen utuh (1B)"))
                VanceUtil.CreateAsset<PuzzleRecipe>("Recipe");

            Head("Item di proyek ini");
            var items = AssetDatabase.FindAssets("t:PuzzleItem")
                .Select(g => AssetDatabase.LoadAssetAtPath<PuzzleItem>(AssetDatabase.GUIDToAssetPath(g)))
                .Where(x => x != null).OrderBy(x => x.name).ToArray();
            if (items.Length == 0) { Note("Belum ada."); return; }
            foreach (var it in items)
                using (new EditorGUILayout.HorizontalScope())
                {
                    GUILayout.Label(it.Label + "   (" + it.Id + ")", GUILayout.ExpandWidth(true));
                    if (GUILayout.Button("Pilih", GUILayout.Width(48))) Selection.activeObject = it;
                }
        }

        /// <summary>
        /// Lampu berkedip harus menempel pada objek yang punya Light. Kalau objek
        /// terpilih belum punya, dibuatkan Point Light hangat supaya langsung terlihat
        /// hasilnya saat ditekan Play.
        /// </summary>
        static void AttachFlicker(GameObject sel)
        {
            GameObject go = sel;
            if (go == null)
            {
                go = new GameObject("LampuBerkedip");
                var sv = SceneView.lastActiveSceneView;
                go.transform.position = sv != null ? sv.pivot : Vector3.zero;
                Undo.RegisterCreatedObjectUndo(go, "Buat lampu berkedip");
            }

            var light = go.GetComponent<Light>();
            if (light == null)
            {
                light = Undo.AddComponent<Light>(go);
                light.type = LightType.Point;
                light.range = 7f;
                light.intensity = 1.6f;
                light.color = new Color(1f, 0.87f, 0.66f);
                light.shadows = LightShadows.Soft;
            }

            if (go.GetComponent<FlickerLight>() == null) Undo.AddComponent<FlickerLight>(go);
            VanceUtil.Done(go);
        }

        static void CreatePickup(GameObject sel)
        {
            string baseName = sel != null ? sel.name : "Item";
            var go = VanceUtil.Target(sel, "Ambil_" + baseName);
            if (go == null) return;

            var item = ScriptableObject.CreateInstance<PuzzleItem>();
            item.itemId = VanceUtil.Slug(baseName);
            item.displayName = baseName;
            VanceUtil.EnsureFolder(DataFolder);
            string path = AssetDatabase.GenerateUniqueAssetPath(DataFolder + "/Item_" + VanceUtil.Slug(baseName) + ".asset");
            AssetDatabase.CreateAsset(item, path);
            AssetDatabase.SaveAssets();
            PuzzleAssetSync.SyncAll();

            var pk = Undo.AddComponent<ItemPickup>(go);
            pk.item = item;
            pk.nodeId = VanceUtil.Slug(baseName);
            pk.objectName = baseName;
            pk.verb = "Ambil";
            EditorUtility.SetDirty(pk);
            VanceUtil.Done(go);
        }
    }

    // =====================================================================
    // 6. SUARA
    // =====================================================================
    public class AudioWindow : VanceWindow
    {
        [MenuItem("Vance/6. Suara", false, 6)]
        public static void Open()
        {
            var w = GetWindow<AudioWindow>("6. Suara");
            w.minSize = new Vector2(420, 560);
        }

        protected override string Intro
        {
            get
            {
                return "Satu tempat untuk semua suara. Seret file Anda ke kotak-kotaknya, " +
                       "dan semua objek di scene memakainya sendiri tanpa perlu diatur satu per satu.";
            }
        }

        const string BankFolder = "Assets/Puzzles/Resources";
        SerializedObject so;
        AudioBank bank;

        protected override void Draw()
        {
            bank = FindBank();

            if (bank == null)
            {
                Note("Audio Bank belum ada. Satu aset ini menampung SEMUA suara permainan: " +
                     "musik, efek suara, pintu, langkah kaki, radio, dan suara ruangan.\n\n" +
                     "Aset dibuat di " + BankFolder + " supaya ditemukan sendiri saat permainan berjalan.");
                if (Big("Buat Audio Bank")) CreateBank();
                return;
            }

            if (so == null || so.targetObject != bank) so = new SerializedObject(bank);
            so.Update();

            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField(bank.FilledCount + " suara terpasang", EditorStyles.miniBoldLabel);
                if (GUILayout.Button("Pilih asetnya", GUILayout.Width(100))) Selection.activeObject = bank;
            }

            SceneStatus();

            Head("Musik latar (BGM)");
            Note("Yang dikosongkan berarti tidak ada musik di bagian itu.");
            P("menuMusic", "Menu Utama");
            P("gameMusic", "Dalam Permainan");
            P("basementMusic", "Basement");
            P("atticMusic", "Loteng / Attic");

            EditorGUILayout.Space(2);
            P("extraMusic", "Lagu tambahan");
            Note("Lagu tambahan dipanggil lewat Area Ganti Musik atau dari kode, sesuai namanya.");
            if (GUILayout.Button("Buat Area Ganti Musik di scene")) AddZone();

            Head("Efek suara");
            Note("Yang dikosongkan tetap berbunyi memakai nada bawaan toolkit, jadi permainan tidak pernah bisu.");
            P("click", "Ketuk tombol");
            P("pickup", "Ambil barang");
            P("unlock", "Kunci terbuka / benar");
            P("locked", "Masih terkunci");
            P("wrong", "Jawaban salah");
            P("success", "Puzzle selesai");

            Head("Pintu");
            P("doorOpen", "Pintu dibuka");
            P("doorClose", "Pintu ditutup");
            P("doorLocked", "Pintu terkunci");

            Head("Langkah kaki");
            Note("Ada dua cara, pilih salah satu.\n\n" +
                 "CARA 1 - Suara jalan menerus. Satu rekaman suara jalan yang berputar " +
                 "selama pemain bergerak dan berhenti begitu pemain diam. Paling mudah: " +
                 "cukup satu file.\n\n" +
                 "CARA 2 - Variasi satu langkah. Isi 3-5 file, dibunyikan bergantian tiap " +
                 "beberapa langkah. Lebih terdengar alami, tapi butuh file yang pas.\n\n" +
                 "Kalau Suara Jalan diisi, cara itu yang dipakai dan daftar di bawahnya diabaikan.");

            P("walkLoop", "Suara jalan (menerus)");

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Atau, variasi satu langkah:", EditorStyles.miniBoldLabel);
            ClipListDrop(so.FindProperty("footsteps"), "suara langkah");
            EditorGUILayout.Space(2);
            P("crouchDown", "Jongkok turun");
            P("crouchUp", "Jongkok bangun");
            P("land", "Mendarat");

            Head("Puzzle radio");
            Note("Dipakai semua puzzle Radio yang kolom suaranya sendiri dikosongkan.");
            P("radioStatic", "Desis radio");
            P("radioSignal", "Siaran yang dicari");
            P("radioSolved", "Saat frekuensi tepat");

            Head("Suara ruangan");
            Note("Berbunyi terus selama bermain: angin, derit rumah tua, hujan di luar. " +
                 "Ikut mengecil saat dialog atau puzzle terbuka.");
            P("ambience", "Suara ruangan");
            P("ambienceVolume", "Volumenya");

            so.ApplyModifiedProperties();

            Volumes();

            Head("Kalau ada satu objek yang suaranya harus beda");
            Note("Isi kolom suara di objeknya sendiri. Kolom di objek selalu menang, " +
                 "dan bank ini hanya dipakai untuk yang dikosongkan. Jadi pintu besi di basement " +
                 "bisa punya bunyi sendiri tanpa mengubah pintu-pintu lain.");

            Head("Catatan untuk Android");
            Note("Klik file musik yang panjang, atur Load Type = Streaming dan Compression Format = Vorbis. " +
                 "Untuk suara pendek seperti langkah kaki, pakai Decompress On Load. " +
                 "Format OGG lebih kecil daripada MP3 dan loop-nya tidak terpotong.");
        }

        // ==================================================================
        /// <summary>Satu baris isian, labelnya dalam bahasa yang sama dengan jendela ini.</summary>
        void P(string field, string label)
        {
            var p = so.FindProperty(field);
            if (p != null) EditorGUILayout.PropertyField(p, new GUIContent(label), true);
        }

        /// <summary>
        /// Bank menyimpan suaranya, tapi suara tetap butuh pemutar di scene. Baris ini
        /// memberi tahu kalau pemutarnya belum ada, supaya tidak bingung kenapa sudah
        /// diisi tapi tidak terdengar.
        /// </summary>
        void SceneStatus()
        {
            var mp = Object.FindObjectOfType<MusicPlayer>();
            var fs = Object.FindObjectOfType<PlayerFootsteps>();
            if (mp != null && fs != null) return;

            EditorGUILayout.Space(4);
            Note("Suaranya tersimpan di bank, tapi belum ada yang memutarnya di scene ini:\n" +
                 (mp == null ? "- Pemutar musik (objek Music) belum ada\n" : "") +
                 (fs == null ? "- Suara langkah kaki di objek pemain belum ada\n" : ""));
            if (Big("Pasang Pemutar di Scene")) Prepare();
        }

        void Volumes()
        {
            var rt = Object.FindObjectOfType<PuzzleRuntime>();
            var fs = Object.FindObjectOfType<PlayerFootsteps>();
            if (rt == null && fs == null) return;

            Head("Volume");
            Note("Pemain mengatur Volume Utama, Musik, dan Efek Suara sendiri lewat menu Pengaturan, " +
                 "dan pilihannya tersimpan otomatis. Yang di bawah ini batas atasnya.");

            if (rt != null)
            {
                EditorGUI.BeginChangeCheck();
                float sv = EditorGUILayout.Slider("Efek suara", rt.sfxVolume, 0f, 1f);
                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(rt, "Ubah volume");
                    rt.sfxVolume = sv;
                    EditorUtility.SetDirty(rt);
                }
            }

            if (fs != null)
            {
                EditorGUI.BeginChangeCheck();
                float wv = EditorGUILayout.Slider("Langkah jalan", fs.walkVolume, 0f, 1f);
                float rv = EditorGUILayout.Slider("Langkah lari", fs.runVolume, 0f, 1f);
                float cv = EditorGUILayout.Slider("Langkah jongkok", fs.crouchVolume, 0f, 1f);
                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(fs, "Ubah volume langkah");
                    fs.walkVolume = wv; fs.runVolume = rv; fs.crouchVolume = cv;
                    EditorUtility.SetDirty(fs);
                }
            }
        }

        // ==================================================================
        /// <summary>Kotak lebar yang menerima beberapa file suara sekaligus.</summary>
        void ClipListDrop(SerializedProperty arr, string what)
        {
            if (arr == null) return;

            var box = GUILayoutUtility.GetRect(0, 54, GUILayout.ExpandWidth(true));
            GUI.Box(box, arr.arraySize == 0
                ? "Seret file " + what + " ke sini (boleh beberapa sekaligus)"
                : arr.arraySize + " " + what + " terpasang - seret lagi untuk menambah",
                EditorStyles.helpBox);

            var e = Event.current;
            if (box.Contains(e.mousePosition) &&
                (e.type == EventType.DragUpdated || e.type == EventType.DragPerform))
            {
                bool any = false;
                foreach (var o in DragAndDrop.objectReferences) if (o is AudioClip) any = true;
                DragAndDrop.visualMode = any ? DragAndDropVisualMode.Copy : DragAndDropVisualMode.Rejected;

                if (e.type == EventType.DragPerform && any)
                {
                    DragAndDrop.AcceptDrag();
                    foreach (var o in DragAndDrop.objectReferences)
                    {
                        var c = o as AudioClip;
                        if (c == null || Contains(arr, c)) continue;
                        arr.InsertArrayElementAtIndex(arr.arraySize);
                        arr.GetArrayElementAtIndex(arr.arraySize - 1).objectReferenceValue = c;
                    }
                }
                e.Use();
            }

            for (int i = 0; i < arr.arraySize; i++)
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField("  " + (i + 1) + ".", GUILayout.Width(32));
                EditorGUILayout.PropertyField(arr.GetArrayElementAtIndex(i), GUIContent.none);
                bool remove = GUILayout.Button("Hapus", GUILayout.Width(56));
                EditorGUILayout.EndHorizontal();
                if (remove)
                {
                    // Elemen berisi objek perlu dihapus dua kali: yang pertama hanya
                    // mengosongkannya, yang kedua baru membuang barisnya.
                    var el = arr.GetArrayElementAtIndex(i);
                    if (el.objectReferenceValue != null) arr.DeleteArrayElementAtIndex(i);
                    arr.DeleteArrayElementAtIndex(i);
                    break;
                }
            }
        }

        static bool Contains(SerializedProperty arr, AudioClip c)
        {
            for (int i = 0; i < arr.arraySize; i++)
                if (arr.GetArrayElementAtIndex(i).objectReferenceValue == c) return true;
            return false;
        }

        // ==================================================================
        static AudioBank FindBank()
        {
            var guids = AssetDatabase.FindAssets("t:AudioBank");
            foreach (var g in guids)
            {
                var b = AssetDatabase.LoadAssetAtPath<AudioBank>(AssetDatabase.GUIDToAssetPath(g));
                if (b != null) return b;
            }
            return null;
        }

        static void CreateBank()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Puzzles"))
                AssetDatabase.CreateFolder("Assets", "Puzzles");
            if (!AssetDatabase.IsValidFolder(BankFolder))
                AssetDatabase.CreateFolder("Assets/Puzzles", "Resources");

            var bank = ScriptableObject.CreateInstance<AudioBank>();
            AssetDatabase.CreateAsset(bank, BankFolder + "/" + AudioBank.AssetName + ".asset");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            AudioBank.Forget();
            Selection.activeObject = bank;

            EditorUtility.DisplayDialog("Vance",
                "Audio Bank dibuat di " + BankFolder + ".\n\n" +
                "Jangan pindahkan keluar dari folder Resources: di situlah permainan mencarinya " +
                "saat berjalan di HP.", "OK");
        }

        static void Prepare()
        {
            var rt = SetupWindow.EnsureRuntime();

            if (Object.FindObjectOfType<MusicPlayer>() == null)
            {
                var go = new GameObject("Music");
                go.AddComponent<MusicPlayer>();
                Undo.RegisterCreatedObjectUndo(go, "Pasang musik");
            }

            if (Object.FindObjectOfType<PlayerFootsteps>() == null)
            {
                GameObject go = rt.playerRoot != null ? rt.playerRoot.gameObject : null;
                if (go == null)
                {
                    var player = Object.FindObjectOfType<MobilePlayerController>();
                    if (player != null) go = player.gameObject;
                }
                if (go == null)
                {
                    var cam = Camera.main;
                    if (cam != null) go = cam.transform.root.gameObject;
                }
                if (go == null)
                {
                    EditorUtility.DisplayDialog("Vance",
                        "Objek pemain belum ketemu.\n\nBuat pemain dulu lewat Vance > 1. Siapkan Scene, " +
                        "lalu buka jendela ini lagi.", "OK");
                    return;
                }
                Undo.AddComponent<PlayerFootsteps>(go);
            }

            EditorUtility.DisplayDialog("Vance",
                "Siap. Pemutarnya sudah terpasang, dan isinya diambil sendiri dari Audio Bank " +
                "saat permainan dijalankan.", "OK");
        }

        static void AddZone()
        {
            var go = new GameObject("MusicZone");
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(6f, 4f, 6f);
            go.AddComponent<MusicZone>();
            var sv = SceneView.lastActiveSceneView;
            go.transform.position = sv != null ? sv.pivot : Vector3.zero;
            Undo.RegisterCreatedObjectUndo(go, "Buat music zone");
            VanceUtil.Done(go);
        }
    }

    // =====================================================================
    // 7. MENU & TAMPILAN
    // =====================================================================
    public class MenuWindow : VanceWindow
    {
        [MenuItem("Vance/7. Menu & Tampilan", false, 7)]
        public static void Open()
        {
            var w = GetWindow<MenuWindow>("7. Menu");
            w.minSize = new Vector2(380, 420);
        }

        protected override string Intro
        {
            get { return "Menu Utama, Tentang, Pengaturan, dan Jeda - sesuai modul pada proposal."; }
        }

        protected override void Draw()
        {
            if (NeedsRuntime()) return;

            Head("Menu permainan");
            var menu = Object.FindObjectOfType<GameMenuUI>();
            if (menu == null)
            {
                Note("Yang dibuat sekaligus:\n" +
                     "- Menu Utama: MULAI BARU, LANJUTKAN, PAPAN SKOR, GALERI, PENGATURAN, TENTANG, KELUAR\n" +
                     "- Pengaturan: Volume Utama, Musik, Efek Suara, Kecerahan, Sensitivitas\n" +
                     "- Tentang: teks penjelasan game, bisa Anda tulis sendiri\n" +
                     "- Jeda: tombol berlambang jeda di pojok kanan atas saat bermain");
                if (Big("Buat Menu")) Create();
            }
            else
            {
                Ok("Menu sudah ada di scene ini.");
                if (GUILayout.Button("Pilih objek GameMenu (atur lagu menu)")) Selection.activeGameObject = menu.gameObject;

                Head("Tampilan Menu Utama");
                EditorGUI.BeginChangeCheck();
                var bg = (Texture)EditorGUILayout.ObjectField("Gambar latar", menu.backgroundTexture, typeof(Texture), false);
                float bright = menu.backgroundBrightness, tiling = menu.backgroundTiling, scroll = menu.backgroundScroll;
                if (bg != null)
                {
                    bright = EditorGUILayout.Slider("Kecerahan latar", bright, 0.15f, 1f);
                    tiling = EditorGUILayout.Slider("Jumlah ulangan", tiling, 1f, 6f);
                    scroll = EditorGUILayout.Slider("Kecepatan geser", scroll, -0.3f, 0.3f);
                }
                bool quitBtn = EditorGUILayout.Toggle("Tombol KELUAR", menu.showQuitButton);
                bool pauseBtn = EditorGUILayout.Toggle("Tombol jeda kanan atas", menu.showPauseButton);
                string footer = EditorGUILayout.TextField("Teks pojok bawah", menu.footerText);
                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(menu, "Ubah tampilan menu");
                    menu.backgroundTexture = bg;
                    menu.backgroundBrightness = bright;
                    menu.backgroundTiling = tiling;
                    menu.backgroundScroll = scroll;
                    menu.showQuitButton = quitBtn;
                    menu.showPauseButton = pauseBtn;
                    menu.footerText = footer;
                    EditorUtility.SetDirty(menu);
                }
                Note("Gambar latarnya harus bisa disambung (seamless) supaya gerakannya mulus. " +
                     "Klik file gambarnya di Project, pastikan Wrap Mode = Repeat, lalu Apply. " +
                     "Kecepatan geser positif berarti bergerak ke kanan, 0 berarti diam.");

                Head("Judul di Menu Utama");
                EditorGUI.BeginChangeCheck();
                var tf = (Font)EditorGUILayout.ObjectField("Font judul", menu.titleFont, typeof(Font), false);
                float spacing = EditorGUILayout.Slider("Jarak antar huruf", menu.titleLetterSpacing, 0f, 1f);
                bool tsh = EditorGUILayout.Toggle("Bayangan judul", menu.titleShadow);
                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(menu, "Ubah judul menu");
                    menu.titleFont = tf;
                    menu.titleLetterSpacing = spacing;
                    menu.titleShadow = tsh;
                    EditorUtility.SetDirty(menu);
                }
                Note("Font judul boleh dikosongkan: toolkit memakai serif tebal bawaannya. " +
                     "Jarak antar huruf yang renggang membuat judul terasa seperti judul film, " +
                     "bukan sekadar tulisan besar.\n\n" +
                     "Tulisan judulnya sendiri diambil dari Game Title dan Game Subtitle di aset " +
                     "PuzzleSettings, bukan dari sini.");

                Head("Menu Tentang");
                Note("Susunannya: panah kembali di kiri atas, judul di tengah atas, isi teks di tengah, " +
                     "nama-nama di kiri bawah, logo di kanan bawah.");

                EditorGUI.BeginChangeCheck();
                string judul = EditorGUILayout.TextField("Judul halaman", menu.aboutTitle);
                var logo = (Sprite)EditorGUILayout.ObjectField("Logo 1 (paling kanan)", menu.aboutLogo, typeof(Sprite), false);
                var logo2 = (Sprite)EditorGUILayout.ObjectField("Logo 2 (di kirinya)", menu.aboutLogo2, typeof(Sprite), false);
                float logoSize = menu.aboutLogoSize;
                if (logo != null || logo2 != null)
                    logoSize = EditorGUILayout.Slider("Besar logo", logoSize, 0.12f, 0.45f);
                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(menu, "Ubah halaman Tentang");
                    menu.aboutTitle = judul;
                    menu.aboutLogo = logo;
                    menu.aboutLogo2 = logo2;
                    menu.aboutLogoSize = logoSize;
                    EditorUtility.SetDirty(menu);
                }
                Note("Dua logo berjajar di kanan bawah: Logo 1 menempel ke tepi kanan, Logo 2 di sebelah " +
                     "kirinya. Misalnya logo kampus dan logo FTI UNTAR. Isi satu saja kalau cukup satu.\n\n" +
                     "Keduanya harus bertipe Sprite (2D and UI), sama seperti gambar latar. Rasio gambar " +
                     "tetap terjaga, jadi logo yang tidak persegi tidak akan gepeng, dan slider Besar Logo " +
                     "berlaku untuk keduanya.");

                EditorGUILayout.Space(6);
                EditorGUILayout.LabelField("Isi teks di tengah", EditorStyles.boldLabel);
                Note("Kalau dikosongkan, teks diambil dari aset PuzzleSettings.");
                EditorGUI.BeginChangeCheck();
                string about = EditorGUILayout.TextArea(menu.aboutText, GUILayout.MinHeight(130));
                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(menu, "Ubah teks Tentang");
                    menu.aboutText = about;
                    EditorUtility.SetDirty(menu);
                }

                EditorGUILayout.Space(6);
                EditorGUILayout.LabelField("Nama-nama di kiri bawah", EditorStyles.boldLabel);
                Note("Satu baris satu orang, misalnya: Developer : Nama");
                EditorGUI.BeginChangeCheck();
                string credits = EditorGUILayout.TextArea(menu.aboutCredits, GUILayout.MinHeight(70));
                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(menu, "Ubah nama di Tentang");
                    menu.aboutCredits = credits;
                    EditorUtility.SetDirty(menu);
                }
                if (string.IsNullOrEmpty(menu.aboutText) && GUILayout.Button("Isi dengan teks dari PuzzleSettings"))
                {
                    var s = VanceUtil.Settings();
                    if (s != null)
                    {
                        Undo.RecordObject(menu, "Ubah teks Tentang");
                        menu.aboutText = s.aboutText;
                        EditorUtility.SetDirty(menu);
                        GUI.FocusControl(null);
                    }
                }
            }

            Head("Isi teks lain");
            if (GUILayout.Button("Ubah judul game dan subjudul"))
                Selection.activeObject = VanceUtil.Settings();
            if (GUILayout.Button("Ubah Prolog, Epilog, dan tujuan awal"))
                Selection.activeObject = VanceUtil.Settings();

            Head("Tampilan dalam permainan");
            var rt = Object.FindObjectOfType<PuzzleRuntime>();
            if (rt != null && GUILayout.Button("Atur titik tengah layar (crosshair)"))
                Selection.activeGameObject = rt.gameObject;
            Note("Kecerahan layar dan sensitivitas kamera diatur pemain lewat menu Pengaturan, dan tersimpan otomatis.");
        }

        static void Create()
        {
            var rt = SetupWindow.EnsureRuntime();
            var go = new GameObject("GameMenu");
            go.AddComponent<GameMenuUI>();
            Undo.RegisterCreatedObjectUndo(go, "Buat menu");
            rt.startMode = StartMode.Manual;
            EditorUtility.SetDirty(rt);
            VanceUtil.Done(go);
            EditorUtility.DisplayDialog("Vance",
                "Menu dibuat.\n\nTekan Play: Menu Utama muncul lebih dulu. Permainan mulai setelah MULAI BARU ditekan.", "OK");
        }
    }

    // =====================================================================
    // 8. PERIKSA ALUR
    // =====================================================================
    public class FlowWindow : VanceWindow
    {
        FlowReport report;

        [MenuItem("Vance/8. Periksa Alur Permainan", false, 20)]
        public static void Open()
        {
            var w = GetWindow<FlowWindow>("8. Periksa Alur");
            w.minSize = new Vector2(400, 420);
        }

        protected override string Intro
        {
            get { return "Mensimulasikan permainan dari tangan kosong, lalu menandai puzzle yang mustahil dicapai."; }
        }

        protected override void Draw()
        {
            if (Big("Jalankan Pemeriksaan")) report = FlowSimulator.Run();
            if (report == null) return;

            Head("Hasil");
            EditorGUILayout.LabelField("Langkah tercapai: " + report.Reached + " dari " + report.Total);
            if (report.Problems.Count == 0 && report.EndReachable)
                Ok("Aman. Semua bisa dicapai dan permainan punya akhir.");
            foreach (var p in report.Problems) Warn(p);

            if (report.Order.Count == 0) return;
            Head("Urutan main yang mungkin");
            for (int i = 0; i < report.Order.Count; i++)
                EditorGUILayout.LabelField("  " + (i + 1) + ". " + report.Order[i], EditorStyles.miniLabel);
        }
    }

    // =====================================================================
    // 9. PAKET CONTOH PROPOSAL
    // =====================================================================
    public class PresetWindow : VanceWindow
    {
        bool markers = true;

        [MenuItem("Vance/9. Paket Contoh Proposal", false, 21)]
        public static void Open()
        {
            var w = GetWindow<PresetWindow>("9. Paket Contoh");
            w.minSize = new Vector2(400, 360);
        }

        protected override string Intro
        {
            get { return "Membuat semua puzzle yang disebut di proposal beserta item, resep, dan rantai syaratnya."; }
        }

        protected override void Draw()
        {
            Head("Isi paket");
            Note("1A Kunci di Vas, 1B Dokumen Robek, 2A Jam Dinding, 2B Radio, 3A Rak Buku, 3B Piringan Hitam, " +
                 "4A Kotak Sekring, 4B Sambungan Kabel, 5A Brankas, 5B Passkey Jigsaw, 5C Brankas Loteng.");
            markers = EditorGUILayout.ToggleLeft("Buat juga kubus penanda di scene untuk langsung dicoba", markers);

            EditorGUILayout.Space(6);
            if (Big("Buat Paket Contoh")) Create();

            Head("Catatan");
            Note("Rantai syarat dan semua kode (brankas 1407, jam 02:40, radio 104.5) hanya contoh. " +
                 "Sesuaikan dengan flowchart di Lampiran 1 proposal Anda.");
        }

        void Create()
        {
            string msg;
            bool ok = ProposalPresets.CreateAll(markers, out msg);
            if (ok)
            {
                SetupWindow.EnsureRuntime();
                PuzzleAssetSync.SyncAll();
            }
            EditorUtility.DisplayDialog("Vance", msg, "OK");
        }
    }
}
