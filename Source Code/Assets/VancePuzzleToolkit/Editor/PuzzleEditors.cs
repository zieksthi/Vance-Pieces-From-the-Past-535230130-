using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Vance.PuzzleToolkit.EditorTools
{
    /// <summary>Penggambar Inspector sederhana berlabel Bahasa Indonesia.</summary>
    public static class SimpleInspector
    {
        static readonly Dictionary<string, string> Labels = new Dictionary<string, string>
        {
            {"definition", "Data puzzle"},
            {"item", "Item yang diambil"},
            {"objectName", "Nama objek"},
            {"logName", "Nama di LOG (kosong = nama objek)"},
            {"title", "Judul"},
            {"body", "Isi catatan"},
            {"image", "Gambar (opsional)"},
            {"hideWhenTaken", "Sembunyikan setelah diambil"},
            {"movable", "Bagian yang bergerak (kosong = objek ini)"},
            {"openEuler", "Putaran saat terbuka (derajat)"},
            {"openOffset", "Geser saat terbuka"},
            {"duration", "Lama gerakan (detik)"},
            {"nodeId", "ID unik"},
            {"verb", "Kata kerja tombol"},
            {"interactDistance", "Jarak interaksi (meter)"},
            {"activateOnDone", "Nyalakan objek ini saat selesai"},
            {"deactivateOnDone", "Matikan objek ini saat selesai"},
            {"onDone", "Panggil fungsi saat selesai"},
            {"onReset", "Panggil fungsi saat belum selesai"},
            {"alreadyDoneMessage", "Pesan jika sudah selesai"},
            {"revealObjects", "Objek yang muncul saat disorot senter"},
            {"maxDistance", "Jarak maksimum (meter)"},
            {"maxAngle", "Sudut sorotan (derajat)"},
            {"keepRevealed", "Tetap terlihat setelah disorot"},
            {"flagOnReveal", "Penanda saat terlihat (opsional)"},
            {"dialog", "Aset percakapan"},
            {"autoOnEnter", "Otomatis saat pemain masuk area"},
            {"playerTag", "Tag objek pemain"},
            {"repeatable", "Boleh diulang"},
            {"motion", "Gerakan membuka"},
            {"swingAngle", "Sudut membuka (derajat)"},
            {"slideOffset", "Arah dan jarak geser"},
            {"canClose", "Boleh ditutup lagi"},
            {"autoCloseAfter", "Menutup sendiri setelah (detik), 0 = tidak"},
            {"openClip", "Suara membuka"},
            {"closeClip", "Suara menutup"},
            {"lockedClip", "Suara saat masih terkunci"}
        };

        static readonly HashSet<string> Advanced = new HashSet<string>
        {
            "nodeId", "verb", "interactDistance", "activateOnDone", "deactivateOnDone",
            "onDone", "onReset", "alreadyDoneMessage"
        };

        public static GUIContent L(string field)
        {
            string s;
            return new GUIContent(Labels.TryGetValue(field, out s) ? s : ObjectNames.NicifyVariableName(field));
        }

        public static void Note(string text) { EditorGUILayout.HelpBox(text, MessageType.None); }

        static void Sub(SerializedProperty parent, string field, string label)
        {
            var p = parent.FindPropertyRelative(field);
            if (p != null) EditorGUILayout.PropertyField(p, new GUIContent(label), true);
        }

        public static void Requirement(SerializedProperty prop)
        {
            if (prop == null) return;
            EditorGUILayout.LabelField("Syarat agar bisa dibuka (boleh dikosongkan)", EditorStyles.boldLabel);
            Sub(prop, "items", "Item yang harus dibawa pemain");
            Sub(prop, "consumeItems", "Item itu habis setelah dipakai");
            Sub(prop, "flags", "Penanda yang harus sudah ada");
            Sub(prop, "lockedMessage", "Pesan jika belum bisa dibuka");
        }

        public static void Reward(SerializedProperty prop)
        {
            if (prop == null) return;
            EditorGUILayout.LabelField("Hadiah setelah selesai (boleh dikosongkan)", EditorStyles.boldLabel);
            Sub(prop, "items", "Item yang didapat");
            Sub(prop, "flags", "Penanda yang diberikan");
            Sub(prop, "dialog", "Dialog yang tampil");
            Sub(prop, "objective", "Tujuan baru (teks di pojok layar)");
            Sub(prop, "clip", "Suara yang diputar");
            Sub(prop, "endsGame", "INI PUZZLE TERAKHIR (permainan tamat)");
        }

        /// <summary>Nama-nama penanda yang sudah dipakai oleh puzzle di proyek (untuk membantu ejaan).</summary>
        public static void KnownFlagsHelp()
        {
            var flags = new SortedSet<string>();
            foreach (var g in AssetDatabase.FindAssets("t:PuzzleDefinition"))
            {
                var d = AssetDatabase.LoadAssetAtPath<PuzzleDefinition>(AssetDatabase.GUIDToAssetPath(g));
                if (d == null) continue;
                flags.Add(d.FlagId);
                if (d.reward != null && d.reward.flags != null)
                    foreach (var f in d.reward.flags) if (!string.IsNullOrEmpty(f)) flags.Add(f);
            }
            string list = flags.Count == 0 ? "(belum ada)" : string.Join(", ", flags.ToArray());
            EditorGUILayout.HelpBox(
                "Penanda = nama bebas sebagai 'tanda' bahwa sesuatu sudah terjadi. Puzzle A memberi penanda, puzzle B memintanya. Ejaan harus sama persis.\n" +
                "Penanda yang sudah ada di proyek: " + list, MessageType.None);
        }

        /// <summary>Gambar semua kolom: yang utama dulu, lalu Syarat &amp; Hadiah, lalu lipatan 'Lanjutan'.</summary>
        public static void Draw(SerializedObject so, ref bool showAdvanced, params string[] skip)
        {
            var skipSet = new HashSet<string>(skip) { "m_Script", "requirement", "reward" };
            so.Update();

            var it = so.GetIterator();
            bool first = true;
            while (it.NextVisible(first))
            {
                first = false;
                string n = it.name;
                if (skipSet.Contains(n) || Advanced.Contains(n)) continue;
                EditorGUILayout.PropertyField(it, L(n), true);
            }

            var req = so.FindProperty("requirement");
            var rew = so.FindProperty("reward");
            if (req != null || rew != null)
            {
                EditorGUILayout.Space(8);
                Requirement(req);
                EditorGUILayout.Space(6);
                Reward(rew);
                KnownFlagsHelp();
            }

            EditorGUILayout.Space(6);
            showAdvanced = EditorGUILayout.Foldout(showAdvanced, "Lanjutan (jarang perlu diubah)", true);
            if (showAdvanced)
            {
                var it2 = so.GetIterator();
                bool f2 = true;
                while (it2.NextVisible(f2))
                {
                    f2 = false;
                    if (Advanced.Contains(it2.name) && !skipSet.Contains(it2.name))
                        EditorGUILayout.PropertyField(it2, L(it2.name), true);
                }
            }
            so.ApplyModifiedProperties();
        }
    }

    /// <summary>Inspector data puzzle: hanya kolom yang relevan, berlabel Indonesia.</summary>
    [CustomEditor(typeof(PuzzleDefinition))]
    public class PuzzleDefinitionEditor : Editor
    {
        void P(string field, string label)
        {
            var prop = serializedObject.FindProperty(field);
            if (prop != null) EditorGUILayout.PropertyField(prop, new GUIContent(label), true);
        }

        static void Head(string text)
        {
            EditorGUILayout.Space(8);
            EditorGUILayout.LabelField(text, EditorStyles.boldLabel);
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            var kindProp = serializedObject.FindProperty("kind");
            EditorGUILayout.PropertyField(kindProp, new GUIContent("Jenis puzzle"));
            var kind = (PuzzleKind)kindProp.enumValueIndex;

            Head("Nama & teks");
            P("displayName", "Nama objek (muncul di tombol)");
            P("verb", "Kata kerja tombol (mis. Buka, Periksa)");
            P("title", "Judul layar puzzle");
            P("instruction", "Petunjuk untuk pemain");
            P("hint", "Bantuan kecil di bawah layar");

            Head("Isi puzzle: " + Name(kind));
            switch (kind)
            {
                case PuzzleKind.Keypad:
                    P("allowLetters", "Izinkan huruf A-Z (mekanik Cipher)");
                    P("code", ((PuzzleDefinition)target).allowLetters
                        ? "Kode yang benar (angka / HURUF KAPITAL)"
                        : "Kode yang benar (angka saja)");
                    break;
                case PuzzleKind.Sequence:
                    P("sequence", "Urutan YANG BENAR (nanti diacak untuk pemain)");
                    P("sequenceShowNumbers", "Tampilkan nomor posisi");
                    SimpleInspector.Note("Tiap entri punya Label, Image, dan Color.\n" +
                        "- Isi Image dengan sampul buku atau piringan hitam. Label jadi keterangan di bawah gambar.\n" +
                        "- Kalau Image kosong, kartu memakai Color polos.\n" +
                        "Label tidak boleh ada yang sama.");
                    break;
                case PuzzleKind.Clock:
                    P("clockHour", "Jam yang benar (1-12)");
                    P("clockMinute", "Menit yang benar (kelipatan 5)");
                    break;
                case PuzzleKind.RadioDial:
                    P("radioTarget", "Frekuensi yang benar");
                    P("radioMin", "Frekuensi terendah"); P("radioMax", "Frekuensi tertinggi");
                    P("radioTolerance", "Toleransi (selisih yang masih dianggap benar)");
                    P("radioStaticClip", "Suara desis (loop)");
                    P("radioSignalClip", "Suara siaran yang dicari (loop)");
                    P("radioSolvedClip", "Suara sekali saat frekuensi tepat");
                    P("radioVolume", "Volume radio");
                    SimpleInspector.Note("Suara boleh dikosongkan. Kalau diisi, desis mengecil dan siaran " +
                        "menguat saat frekuensi mendekati yang benar, jadi pemain bisa mencari pakai telinga.\n" +
                        "Pemutarnya dibuat otomatis saat puzzle dibuka, tidak perlu Audio Source di scene.");
                    break;
                case PuzzleKind.WireMatch:
                    P("wireColors", "Warna kabel (2-6)");
                    break;
                case PuzzleKind.Jigsaw:
                    P("jigsawImage", "Gambar (persegi)");
                    P("jigsawGrid", "Jumlah kepingan per sisi (2 = 4 kepingan)");
                    P("code", "Kode setelah jigsaw (kosong = tanpa kode)");
                    break;
                case PuzzleKind.ItemLock:
                    SimpleInspector.Note("Tidak ada mini-game. Puzzle terbuka bila pemain membawa item / punya penanda yang diminta di bagian Syarat di bawah.");
                    break;
            }

            Head("Petunjuk di layar puzzle");
            P("clueText", "Teks petunjuk");
            P("clueImage", "Gambar petunjuk");
            SimpleInspector.Note("Kalau salah satu diisi, tombol PETUNJUK muncul di layar puzzle. Pemain tidak perlu bolak-balik menghafal kode.");

            EditorGUILayout.Space(8);
            SimpleInspector.Requirement(serializedObject.FindProperty("requirement"));
            EditorGUILayout.Space(6);
            SimpleInspector.Reward(serializedObject.FindProperty("reward"));
            P("alreadySolvedMessage", "Pesan jika sudah selesai");
            P("puzzleId", "ID unik (jangan sama dengan puzzle lain)");

            serializedObject.ApplyModifiedProperties();

            var d = (PuzzleDefinition)target;
            EditorGUILayout.Space(8);
            var warnings = d.Validate();
            if (warnings.Count == 0) EditorGUILayout.HelpBox("Isian sudah benar.", MessageType.Info);
            foreach (var w in warnings) EditorGUILayout.HelpBox(w, MessageType.Warning);
        }

        static string Name(PuzzleKind k)
        {
            switch (k)
            {
                case PuzzleKind.Keypad: return "Keypad kode";
                case PuzzleKind.Sequence: return "Susun urutan";
                case PuzzleKind.Clock: return "Jam";
                case PuzzleKind.RadioDial: return "Radio";
                case PuzzleKind.WireMatch: return "Sambung kabel";
                case PuzzleKind.WireCircuit: return "Sirkuit putar";
                case PuzzleKind.Jigsaw: return "Jigsaw";
                default: return "Butuh item";
            }
        }
    }

    /// <summary>Inspector semua objek puzzle di scene.</summary>
    [CustomEditor(typeof(PuzzleInteractable), true)]
    public class PuzzleInteractableEditor : Editor
    {
        bool advanced;
        Editor defEditor;

        void OnDisable()
        {
            if (defEditor != null) DestroyImmediate(defEditor);
        }

        public override void OnInspectorGUI()
        {
            var t = (PuzzleInteractable)target;
            var po = t as PuzzleObject;

            if (po != null)
            {
                serializedObject.Update();
                EditorGUILayout.PropertyField(serializedObject.FindProperty("definition"), SimpleInspector.L("definition"));
                serializedObject.ApplyModifiedProperties();

                if (po.definition == null)
                    EditorGUILayout.HelpBox("Isi 'Data puzzle' dengan aset puzzle. Cara termudah: Vance > Puzzle Toolkit, lalu klik salah satu tombol jenis puzzle.", MessageType.Warning);
                else
                {
                    CreateCachedEditor(po.definition, null, ref defEditor);
                    EditorGUILayout.Space(4);
                    defEditor.OnInspectorGUI();
                }
                EditorGUILayout.Space(8);
                SimpleInspector.Draw(serializedObject, ref advanced, "definition", "objectName");
            }
            else
            {
                var pk = t as ItemPickup;
                if (pk != null && pk.item == null)
                    EditorGUILayout.HelpBox("Isi 'Item yang diambil' dengan aset item (Vance > Puzzle Toolkit > Ambil Item).", MessageType.Warning);
                SimpleInspector.Draw(serializedObject, ref advanced);
            }

            Warn(t.activateOnDone, t.gameObject);
            Warn(t.deactivateOnDone, t.gameObject);

            EditorGUILayout.Space(8);
            if (Application.isPlaying)
            {
                if (GUILayout.Button("TES: interaksi sekarang", GUILayout.Height(28))) t.Interact();
            }
            else
                EditorGUILayout.HelpBox("Tekan Play, arahkan titik tengah ke objek ini, lalu tekan E (atau ketuk tombol di layar).", MessageType.None);
        }

        static void Warn(GameObject[] list, GameObject self)
        {
            if (list == null) return;
            foreach (var go in list)
                if (go == self)
                {
                    EditorGUILayout.HelpBox("Daftar 'nyalakan/matikan' berisi objek ini sendiri. Entri itu diabaikan; isi dengan objek lain.", MessageType.Warning);
                    return;
                }
        }
    }

    [CustomEditor(typeof(FlashlightReveal))]
    public class FlashlightRevealEditor : Editor
    {
        bool advanced;
        public override void OnInspectorGUI()
        {
            SimpleInspector.Note("Pasang di lukisan / dinding. Isi 'Objek yang muncul' dengan coretan atau angka yang awalnya disembunyikan. Objek itu hanya terlihat saat senter pemain menyorotnya.");
            SimpleInspector.Draw(serializedObject, ref advanced);
        }
    }

    public static class PuzzleMenus
    {
        [MenuItem("GameObject/Vance Puzzle/Puzzle Object", false, 21)]
        static void MPuzzle() { EditorUtil.Attach<PuzzleObject>(); }

        [MenuItem("GameObject/Vance Puzzle/Item Pickup", false, 22)]
        static void MPickup() { EditorUtil.Attach<ItemPickup>(); }

        [MenuItem("GameObject/Vance Puzzle/Clue Note", false, 23)]
        static void MNote() { EditorUtil.Attach<ClueNote>(); }

        [MenuItem("GameObject/Vance Puzzle/Puzzle Door", false, 24)]
        static void MDoor() { EditorUtil.Attach<PuzzleDoor>(); }

        [MenuItem("GameObject/Vance Puzzle/Flashlight Reveal", false, 25)]
        static void MReveal() { EditorUtil.Attach<FlashlightReveal>(); }

        [MenuItem("GameObject/Vance Puzzle/Dialog Trigger", false, 26)]
        static void MDialog() { EditorUtil.Attach<DialogTrigger>(); }
    }
}
