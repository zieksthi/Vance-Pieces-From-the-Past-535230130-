using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Vance.PuzzleToolkit.EditorTools
{
    /// <summary>
    /// Membuat paket aset contoh dari Bab 3.1.2.4 proposal "Vance: Pieces From the Past":
    /// 5 mekanik x 2 puzzle = 11 puzzle (1A,1B,2A,2B,3A,3B,4A,4B,5A,5B,5C).
    /// Rantai syarat/hadiah hanyalah contoh yang masuk akal; sesuaikan dengan flowchart (Lampiran 1) Anda.
    /// </summary>
    public static class ProposalPresets
    {
        public const string Folder = "Assets/Puzzles/Proposal";
        public const string SettingsPath = "Assets/Puzzles/PuzzleSettings.asset";

        // ------------------------------------------------------------------ default per jenis
        public static void ApplyDefaults(PuzzleDefinition d)
        {
            switch (d.kind)
            {
                case PuzzleKind.Keypad: d.code = "1234"; d.instruction = "Masukkan kode."; break;
                case PuzzleKind.Sequence:
                    d.sequence = Seq(new[] { "A", "B", "C", "D" },
                        new[] { Col(0.85f, 0.25f, 0.25f), Col(0.25f, 0.45f, 0.9f), Col(0.9f, 0.8f, 0.25f), Col(0.3f, 0.75f, 0.4f) });
                    d.instruction = "Susun urutan yang benar."; break;
                case PuzzleKind.Clock: d.clockHour = 3; d.clockMinute = 0; d.instruction = "Putar jarum ke waktu yang tepat."; break;
                case PuzzleKind.RadioDial: d.radioTarget = 104.5f; d.instruction = "Setel frekuensi sesuai petunjuk."; break;
                case PuzzleKind.WireMatch: d.instruction = "Sambungkan kabel dengan warna yang sama."; break;
                case PuzzleKind.WireCircuit:
                    d.instruction = "Putar potongan kabel sampai arus sampai ke lampu.";
                    d.circuitSize = 4; d.circuitBulbs = 1; break;
                case PuzzleKind.Jigsaw: d.code = ""; d.jigsawGrid = 2; d.instruction = "Susun kepingan gambar."; break;
                case PuzzleKind.ItemLock: d.instruction = ""; d.verb = "Gunakan"; break;
            }
        }

        static Color Col(float r, float g, float b) { return new Color(r, g, b); }

        static List<SequenceEntry> Seq(string[] labels, Color[] cols)
        {
            var l = new List<SequenceEntry>();
            for (int i = 0; i < labels.Length; i++) l.Add(new SequenceEntry { label = labels[i], color = cols[i % cols.Length] });
            return l;
        }

        // ------------------------------------------------------------------ helpers aset
        public static void EnsureFolder(string path)
        {
            var parts = path.Split('/');
            string cur = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = cur + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(cur, parts[i]);
                cur = next;
            }
        }

        static T Save<T>(T obj, string name) where T : ScriptableObject
        {
            string p = AssetDatabase.GenerateUniqueAssetPath(Folder + "/" + name + ".asset");
            AssetDatabase.CreateAsset(obj, p);
            return obj;
        }

        static PuzzleItem Item(string id, string label, string desc, Color c)
        {
            var it = ScriptableObject.CreateInstance<PuzzleItem>();
            it.itemId = id; it.displayName = label; it.description = desc; it.color = c;
            return Save(it, "Item_" + id);
        }

        static PuzzleDefinition Def(string id, string display, string verb, PuzzleKind kind, string title, string instr, string hint)
        {
            var d = ScriptableObject.CreateInstance<PuzzleDefinition>();
            d.kind = kind;
            ApplyDefaults(d);
            d.puzzleId = id; d.displayName = display; d.verb = verb;
            d.title = title; d.instruction = instr; d.hint = hint;
            return d;
        }

        static PuzzleRequirement Req(string[] flags, PuzzleItem[] items, bool consume, string msg)
        {
            return new PuzzleRequirement
            {
                flags = flags ?? new string[0],
                items = items ?? new PuzzleItem[0],
                consumeItems = consume,
                lockedMessage = msg
            };
        }

        static DialogLine[] Say(string speaker, string text)
        {
            return new[] { new DialogLine(speaker, text) };
        }

        // ------------------------------------------------------------------ paket lengkap
        public static bool CreateAll(bool markers, out string message)
        {
            if (AssetDatabase.IsValidFolder(Folder) && AssetDatabase.FindAssets("t:PuzzleDefinition", new[] { Folder }).Length > 0)
            {
                message = "Folder " + Folder + " sudah berisi puzzle. Hapus/ganti nama folder itu dulu jika ingin membuat ulang paket contoh.";
                return false;
            }
            EnsureFolder(Folder);

            const string who = "Arthur";
            var gold = Col(0.9f, 0.75f, 0.3f);
            var paper = Col(0.9f, 0.88f, 0.8f);

            // ---- Item
            var kunciLaci = Item("kunci_laci", "Kunci Laci", "Kunci kecil yang disembunyikan di dalam vas. Mungkin untuk laci dokumen rahasia.", gold);
            var dokA = Item("dokumen_a", "Dokumen (Sobek A)", "Setengah bagian dokumen investigasi. Bagian lainnya hilang.", paper);
            var dokB = Item("dokumen_b", "Dokumen (Sobek B)", "Setengah bagian lain dari dokumen yang robek.", paper);
            var dokFull = Item("dokumen_utuh", "Dokumen Utuh", "Dokumen yang sudah utuh. Tertulis: sandi brankas adalah tanggal yang dilingkari pada kalender (ubah teks ini sesuai ceritamu).", paper);
            var jurnal = Item("jurnal", "Jurnal Investigasi", "Catatan korban. Ada urutan warna: Merah, Biru, Hijau, Kuning, Ungu.", Col(0.5f, 0.35f, 0.25f));
            var sekring = Item("sekring", "Sekring Cadangan", "Sekring cadangan untuk panel server.", Col(0.8f, 0.5f, 0.2f));
            var kunciBase = Item("kunci_basement", "Kunci Basement", "Kunci pintu kecil menuju basement.", gold);
            var keping = Item("kepingan_jigsaw", "Kepingan Kode", "Kepingan jigsaw dari brankas loteng. Untuk sandi pintu utama.", Col(0.6f, 0.8f, 0.9f));

            // ---- Resep (1B Document Pieces)
            var recipe = ScriptableObject.CreateInstance<PuzzleRecipe>();
            recipe.itemA = dokA; recipe.itemB = dokB; recipe.result = dokFull;
            recipe.message = "Kedua sobekan cocok! Dokumen kini utuh dan bisa dibaca.";
            Save(recipe, "Recipe_dokumen");

            // ---- 1A: laci dokumen (kunci dari vas)
            var laci = Def("laci_dokumen", "Laci Dokumen", "Buka", PuzzleKind.ItemLock, "LACI DOKUMEN", "", "");
            laci.requirement = Req(new[] { "listrik_menyala" }, new[] { kunciLaci }, true, "Laci ini terkunci. Mungkin ada kuncinya di vas-vas bawah.");
            laci.reward = new PuzzleReward { items = new[] { dokB }, dialog = Say(who, "Ada setengah dokumen lagi di dalam laci...") };
            Save(laci, "Puzzle_1A_LaciDokumen");

            // ---- 2A: jam
            var jam = Def("jam_dinding", "Jam Dinding Antik", "Putar", PuzzleKind.Clock, "JAM DINDING", "Atur waktu sesuai estimasi kematian korban.", "Waktu ada pada dokumen estimasi kematian.");
            jam.clockHour = 2; jam.clockMinute = 40;
            jam.reward = new PuzzleReward { items = new[] { jurnal }, dialog = Say(who, "Kompartemen rahasia di balik jam terbuka. Ada sebuah jurnal.") };
            Save(jam, "Puzzle_2A_Jam");

            // ---- 3A: rak buku
            var rak = Def("rak_buku", "Rak Buku", "Susun", PuzzleKind.Sequence, "SUSUNAN RAK BUKU", "Susun buku sesuai urutan di jurnal.", "Lihat urutan warna di jurnal investigasi.");
            rak.sequence = Seq(new[] { "Merah", "Biru", "Hijau", "Kuning", "Ungu" },
                new[] { Col(0.85f, 0.2f, 0.2f), Col(0.2f, 0.4f, 0.9f), Col(0.25f, 0.7f, 0.35f), Col(0.95f, 0.8f, 0.25f), Col(0.6f, 0.3f, 0.75f) });
            rak.requirement = Req(null, new[] { jurnal }, false, "Rak buku ini terasa menyimpan sesuatu... tetapi urutannya belum jelas.");
            rak.reward = new PuzzleReward { flags = new[] { "lorong_terbuka" }, objective = "Masuk ke Ruang Panel.", dialog = Say(who, "Rak bergeser. Ada lorong tersembunyi!") };
            Save(rak, "Puzzle_3A_RakBuku");

            // ---- 4A: fusebox
            var fuse = Def("kotak_sekring", "Kotak Sekring", "Periksa", PuzzleKind.WireMatch, "KOTAK SEKRING", "Sambungkan kabel dengan warna yang sama.", "");
            fuse.wireDifficulty = WireDifficulty.Sedang;
            fuse.wireLabels = new[] { "Merah", "Biru", "Kuning", "Hijau" };
            fuse.requirement = Req(new[] { "lorong_terbuka" }, null, false, "Belum menemukan jalan ke ruang panel.");
            fuse.reward = new PuzzleReward { flags = new[] { "listrik_menyala" }, objective = "Naik ke Lantai 2.", dialog = Say(who, "Listrik menyala di seluruh mansion.") };
            Save(fuse, "Puzzle_4A_Fusebox");

            // ---- 3B: piringan hitam
            var vinyl = Def("piringan_hitam", "Rak Piringan Hitam", "Susun", PuzzleKind.Sequence, "KOLEKSI PIRINGAN HITAM", "Susun dari tahun rilis terlawas hingga terbaru.", "Lihat tahun pada sampul.");
            vinyl.sequence = Seq(new[] { "1965", "1972", "1981", "1994", "2003" },
                new[] { Col(0.35f, 0.3f, 0.45f), Col(0.4f, 0.35f, 0.3f), Col(0.3f, 0.4f, 0.4f), Col(0.45f, 0.3f, 0.35f), Col(0.3f, 0.3f, 0.5f) });
            vinyl.sequenceShowNumbers = true;
            vinyl.requirement = Req(new[] { "listrik_menyala" }, null, false, "Pemutar dan rak ini belum berfungsi tanpa listrik.");
            vinyl.reward = new PuzzleReward { flags = new[] { "server_terbuka" }, dialog = Say(who, "Akses ke Ruang Server terbuka.") };
            Save(vinyl, "Puzzle_3B_Vinyl");

            // ---- 4B: connecting cable (sekring cadangan)
            var server = Def("komputer_server", "Komputer Server", "Pasang", PuzzleKind.ItemLock, "KOMPUTER SERVER", "", "");
            server.requirement = Req(new[] { "server_terbuka" }, new[] { sekring }, true, "Komputer mati. Sepertinya sekringnya dicabut.");
            server.reward = new PuzzleReward { flags = new[] { "komputer_menyala" }, objective = "Cari tahu rahasia di loteng.", dialog = Say(who, "Layar menyala dan memutar rekaman bukti kejadian.") };
            Save(server, "Puzzle_4B_ConnectingCable");

            // ---- 5A: safebox
            var brankas = Def("brankas_pribadi", "Brankas Pribadi", "Buka", PuzzleKind.Keypad, "BRANKAS", "Masukkan kombinasi PIN.", "Tanggal penting yang dilingkari pada kalender.");
            brankas.code = "1407";
            brankas.requirement = Req(null, new[] { dokFull }, false, "Brankas terkunci PIN. Petunjuknya mungkin ada pada dokumen korban.");
            brankas.reward = new PuzzleReward { items = new[] { kunciBase }, dialog = Say(who, "Di dalamnya ada sebuah kunci kecil.") };
            Save(brankas, "Puzzle_5A_Brankas");

            // ---- 2B: radio
            var radio = Def("radio_komunikasi", "Radio Tua", "Setel", PuzzleKind.RadioDial, "RADIO KOMUNIKASI", "Setel frekuensi sesuai catatan.", "Catatan kecil di dekat radio menyebut angka.");
            radio.radioTarget = 104.5f;
            radio.requirement = Req(null, new[] { kunciBase }, false, "Pintu basement terkunci.");
            radio.reward = new PuzzleReward { flags = new[] { "rekaman_terakhir" }, objective = "Kembali ke pintu utama.", dialog = Say("Rekaman", "...kembalilah ke pintu utama. Semua kepingan menunggumu di sana...") };
            Save(radio, "Puzzle_2B_Radio");

            // ---- 5C: brankas loteng
            var loteng = Def("brankas_loteng", "Brankas Loteng", "Buka", PuzzleKind.Keypad, "BRANKAS LOTENG", "Masukkan jumlah objek pada lukisan.", "Sorotkan senter ke lukisan usang.");
            loteng.code = "3";
            loteng.requirement = Req(new[] { "komputer_menyala" }, null, false, "Brankas besi ini berdebu dan terkunci.");
            loteng.reward = new PuzzleReward { items = new[] { keping }, dialog = Say(who, "Sebuah kepingan jigsaw!") };
            Save(loteng, "Puzzle_5C_AtticSafe");

            // ---- 5B: passkey endgame
            var pass = Def("passkey_endgame", "Panel Pintu Utama", "Periksa", PuzzleKind.Jigsaw, "PASSKEY", "Susun kepingan untuk melihat kodenya.", "");
            pass.code = "7291"; pass.jigsawGrid = 2;
            pass.requirement = Req(new[] { "rekaman_terakhir" }, new[] { keping }, false, "Panel sandi pintu utama. Belum lengkap.");
            pass.reward = new PuzzleReward { endsGame = true, dialog = Say(who, "Pintu utama terbuka. Akhirnya...") };
            Save(pass, "Puzzle_5B_Passkey");

            // ---- Settings
            var settings = AssetDatabase.LoadAssetAtPath<PuzzleSettings>(SettingsPath);
            if (settings == null)
            {
                EnsureFolder("Assets/Puzzles");
                settings = ScriptableObject.CreateInstance<PuzzleSettings>();
                AssetDatabase.CreateAsset(settings, SettingsPath);
            }
            settings.startObjective = "Temukan petunjuk di Lantai 1.";
            settings.prologue = new[]
            {
                new DialogLine("", "Pintu mansion tertutup di belakangku. Panel sandi di depannya menyala redup."),
                new DialogLine(who, "Aku harus menemukan kepingan-kepingan masa lalu itu untuk keluar dari sini.")
            };
            settings.epilogue = new[] { new DialogLine("", "Udara malam menyambutnya. Masa lalu akhirnya terungkap.") };
            settings.endText = "Terima kasih sudah bermain.";
            settings.badEpilogue = new[] { new DialogLine("", "Pintu itu terbuka, tetapi terlambat. Sebagian kenangan ikut hilang bersama malam.") };
            settings.badEndText = "Kamu berhasil keluar, tetapi terlambat.";
            Sync(settings);
            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssets();

            if (markers) CreateMarkers(kunciLaci, dokA, sekring);
            AssetDatabase.Refresh();
            message = "Paket contoh dibuat di " + Folder + " (10 puzzle + 8 item + 1 resep). 1B (Document Pieces) berjalan lewat item + resep.";
            return true;
        }

        // ------------------------------------------------------------------ settings sync
        public static void Sync(PuzzleSettings s)
        {
            s.items = AssetDatabase.FindAssets("t:PuzzleItem")
                .Select(g => AssetDatabase.LoadAssetAtPath<PuzzleItem>(AssetDatabase.GUIDToAssetPath(g)))
                .Where(x => x != null).ToList();
            s.recipes = AssetDatabase.FindAssets("t:PuzzleRecipe")
                .Select(g => AssetDatabase.LoadAssetAtPath<PuzzleRecipe>(AssetDatabase.GUIDToAssetPath(g)))
                .Where(x => x != null).ToList();
            EditorUtility.SetDirty(s);
        }

        // ------------------------------------------------------------------ penanda di scene
        static void CreateMarkers(PuzzleItem kunciLaci, PuzzleItem dokA, PuzzleItem sekring)
        {
            var sv = SceneView.lastActiveSceneView;
            Vector3 origin = sv != null ? sv.pivot : Vector3.zero;
            var parent = new GameObject("PuzzleMarkers_Proposal");
            parent.transform.position = origin;
            Undo.RegisterCreatedObjectUndo(parent, "Create puzzle markers");

            var defs = AssetDatabase.FindAssets("t:PuzzleDefinition", new[] { Folder })
                .Select(g => AssetDatabase.LoadAssetAtPath<PuzzleDefinition>(AssetDatabase.GUIDToAssetPath(g)))
                .Where(d => d != null).OrderBy(d => d.name).ToList();

            int idx = 0;
            foreach (var d in defs)
            {
                var go = Marker(parent.transform, "Puzzle_" + d.puzzleId, idx++);
                var po = go.AddComponent<PuzzleObject>();
                po.definition = d; po.nodeId = d.puzzleId; po.objectName = d.displayName;
            }

            var vas = Marker(parent.transform, "Vas_KunciLaci", idx++);
            var p1 = vas.AddComponent<ItemPickup>();
            p1.item = kunciLaci; p1.nodeId = "vas_kunci"; p1.objectName = "Vas Antik"; p1.verb = "Periksa";

            var meja = Marker(parent.transform, "Meja_DokumenA", idx++);
            var p2 = meja.AddComponent<ItemPickup>();
            p2.item = dokA; p2.nodeId = "meja_dokumen"; p2.objectName = "Dokumen di Meja";
            p2.requirement = Req(new[] { "listrik_menyala" }, null, false, "Ruangan ini gelap tanpa listrik.");

            var tool = Marker(parent.transform, "Perkakas_Sekring", idx++);
            var p3 = tool.AddComponent<ItemPickup>();
            p3.item = sekring; p3.nodeId = "kotak_perkakas"; p3.objectName = "Kotak Perkakas";
            p3.requirement = Req(new[] { "listrik_menyala" }, null, false, "Masih gelap di sini.");

            var lukisan = Marker(parent.transform, "Lukisan_Loteng", idx++);
            var fr = lukisan.AddComponent<FlashlightReveal>();
            var clue = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            clue.name = "Coretan_Jawaban_3 (ganti dengan gambar coretanmu)";
            clue.transform.SetParent(lukisan.transform, false);
            clue.transform.localScale = Vector3.one * 0.4f;
            clue.transform.localPosition = new Vector3(0f, 0.7f, 0f);
            Object.DestroyImmediate(clue.GetComponent<Collider>());
            clue.SetActive(false);
            fr.revealObjects = new[] { clue };

            Selection.activeGameObject = parent;
            EditorSceneManager.MarkSceneDirty(parent.scene);
        }

        static GameObject Marker(Transform parent, string name, int index)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(index * 1.5f, 0.25f, 0f);
            go.transform.localScale = Vector3.one * 0.5f;
            return go;
        }
    }
}
