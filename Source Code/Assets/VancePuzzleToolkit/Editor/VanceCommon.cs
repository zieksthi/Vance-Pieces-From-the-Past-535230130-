using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Vance.PuzzleToolkit.EditorTools
{
    /// <summary>Dasar semua jendela Vance: tampilan seragam dan fungsi yang sering dipakai.</summary>
    public abstract class VanceWindow : EditorWindow
    {
        public const string DataFolder = "Assets/Puzzles";
        protected Vector2 scroll;

        void OnHierarchyChange() { Repaint(); }
        void OnProjectChange() { Repaint(); }

        protected abstract void Draw();

        protected virtual string Intro { get { return null; } }

        void OnGUI()
        {
            scroll = EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.Space(6);
            if (!string.IsNullOrEmpty(Intro)) EditorGUILayout.HelpBox(Intro, MessageType.Info);
            Draw();
            EditorGUILayout.Space(14);
            EditorGUILayout.EndScrollView();
        }

        // ---------------------------------------------------------- tampilan
        protected static void Head(string text)
        {
            EditorGUILayout.Space(12);
            var st = new GUIStyle(EditorStyles.boldLabel);
            st.fontSize = 12;
            EditorGUILayout.LabelField(text, st);
            var r = EditorGUILayout.GetControlRect(false, 1);
            EditorGUI.DrawRect(r, new Color(0.5f, 0.5f, 0.5f, 0.35f));
            EditorGUILayout.Space(3);
        }

        protected static void Note(string text) { EditorGUILayout.HelpBox(text, MessageType.None); }
        protected static void Warn(string text) { EditorGUILayout.HelpBox(text, MessageType.Warning); }
        protected static void Ok(string text) { EditorGUILayout.HelpBox(text, MessageType.Info); }

        protected static bool Big(string label) { return GUILayout.Button(label, GUILayout.Height(30)); }

        /// <summary>Kotak berisi tombol dan penjelasan singkat di bawahnya.</summary>
        protected static bool Card(string button, string explanation, string example)
        {
            bool hit;
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                hit = GUILayout.Button(button, GUILayout.Height(26));
                EditorGUILayout.LabelField(explanation, EditorStyles.miniLabel);
                if (!string.IsNullOrEmpty(example))
                    EditorGUILayout.LabelField("Contoh: " + example, EditorStyles.miniLabel);
            }
            return hit;
        }

        /// <summary>Tampilkan objek yang sedang dipilih; mengembalikan objek itu bila ada.</summary>
        protected static GameObject SelectionBox(string whenSelected, string whenEmpty)
        {
            var sel = Selection.activeGameObject;
            bool has = sel != null && !EditorUtility.IsPersistent(sel);
            EditorGUILayout.HelpBox(has ? whenSelected + "\n" + sel.name : whenEmpty,
                                    has ? MessageType.Info : MessageType.None);
            return has ? sel : null;
        }

        protected static bool NeedsRuntime()
        {
            if (Object.FindObjectOfType<PuzzleRuntime>() != null) return false;
            Warn("Scene ini belum disiapkan. Buka Vance > 1. Siapkan Scene dulu.");
            if (GUILayout.Button("Buka Vance > 1. Siapkan Scene")) SetupWindow.Open();
            return true;
        }
    }

    public static class VanceUtil
    {
        public static void EnsureFolder(string path) { ProposalPresets.EnsureFolder(path); }

        public static T CreateAsset<T>(string baseName) where T : ScriptableObject
        {
            EnsureFolder(VanceWindow.DataFolder);
            var a = ScriptableObject.CreateInstance<T>();
            string path = AssetDatabase.GenerateUniqueAssetPath(VanceWindow.DataFolder + "/" + baseName + ".asset");
            AssetDatabase.CreateAsset(a, path);
            AssetDatabase.SaveAssets();
            Selection.activeObject = a;
            EditorGUIUtility.PingObject(a);
            return a;
        }

        public static PuzzleSettings Settings()
        {
            var s = AssetDatabase.LoadAssetAtPath<PuzzleSettings>(ProposalPresets.SettingsPath);
            if (s == null)
            {
                EnsureFolder(VanceWindow.DataFolder);
                s = ScriptableObject.CreateInstance<PuzzleSettings>();
                AssetDatabase.CreateAsset(s, ProposalPresets.SettingsPath);
                AssetDatabase.SaveAssets();
            }
            return s;
        }

        /// <summary>Objek tujuan: yang dipilih, atau kubus baru di tengah Scene View.</summary>
        public static GameObject Target(GameObject selected, string newName)
        {
            if (selected != null)
            {
                if (selected.GetComponent<PuzzleInteractable>() != null)
                {
                    EditorUtility.DisplayDialog("Vance",
                        "Objek '" + selected.name + "' sudah punya komponen Vance. Satu objek hanya boleh satu.\n\n" +
                        "Pilih objek lain, atau jangan pilih apa pun agar dibuatkan objek baru.", "OK");
                    return null;
                }
                return selected;
            }
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = newName;
            go.transform.localScale = Vector3.one * 0.5f;
            var sv = SceneView.lastActiveSceneView;
            go.transform.position = sv != null ? sv.pivot : Vector3.zero;
            Undo.RegisterCreatedObjectUndo(go, "Buat " + newName);
            return go;
        }

        public static T Attach<T>() where T : Component
        {
            var go = Target(Pick(), typeof(T).Name);
            if (go == null) return null;
            var c = go.GetComponent<T>();
            if (c == null) c = Undo.AddComponent<T>(go);
            Done(go);
            return c;
        }

        public static GameObject Pick()
        {
            var sel = Selection.activeGameObject;
            return sel != null && !EditorUtility.IsPersistent(sel) ? sel : null;
        }

        public static void Done(GameObject go)
        {
            Selection.activeGameObject = go;
            EditorSceneManager.MarkSceneDirty(go.scene);
        }

        public static string Slug(string s) { return PuzzleDefinition.Slug(s); }

        /// <summary>Pastikan ID puzzle tidak bentrok dengan yang sudah ada.</summary>
        public static string UniqueId(string id)
        {
            var used = new System.Collections.Generic.HashSet<string>();
            foreach (var g in AssetDatabase.FindAssets("t:PuzzleDefinition"))
            {
                var d = AssetDatabase.LoadAssetAtPath<PuzzleDefinition>(AssetDatabase.GUIDToAssetPath(g));
                if (d != null) used.Add(d.puzzleId);
            }
            if (!used.Contains(id)) return id;
            for (int i = 2; i < 999; i++)
                if (!used.Contains(id + "_" + i)) return id + "_" + i;
            return id + "_x";
        }
    }

    /// <summary>Dipakai menu klik-kanan di Hierarchy.</summary>
    public static class EditorUtil
    {
        public static T Attach<T>() where T : Component { return VanceUtil.Attach<T>(); }
    }
}
