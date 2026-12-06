using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Vance.PuzzleToolkit.EditorTools
{
    /// <summary>
    /// Otomatis menyinkronkan daftar Item &amp; Resep ke semua PuzzleSettings setiap kali
    /// aset item/resep dibuat, diubah, dipindah, atau dihapus. Pengguna tidak perlu klik "Sinkronkan".
    /// </summary>
    public class PuzzleAssetSync : AssetPostprocessor
    {
        static bool pending;

        static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            bool relevant = deleted.Length > 0 || movedFrom.Length > 0;
            if (!relevant)
            {
                foreach (var p in imported)
                {
                    if (!p.EndsWith(".asset")) continue;
                    var t = AssetDatabase.GetMainAssetTypeAtPath(p);
                    if (t == typeof(PuzzleItem) || t == typeof(PuzzleRecipe)) { relevant = true; break; }
                }
            }
            if (!relevant || pending) return;
            pending = true;
            EditorApplication.delayCall += () => { pending = false; SyncAll(); };
        }

        public static void SyncAll()
        {
            var items = AssetDatabase.FindAssets("t:PuzzleItem")
                .Select(g => AssetDatabase.LoadAssetAtPath<PuzzleItem>(AssetDatabase.GUIDToAssetPath(g)))
                .Where(x => x != null).ToList();
            var recipes = AssetDatabase.FindAssets("t:PuzzleRecipe")
                .Select(g => AssetDatabase.LoadAssetAtPath<PuzzleRecipe>(AssetDatabase.GUIDToAssetPath(g)))
                .Where(x => x != null).ToList();

            bool any = false;
            foreach (var g in AssetDatabase.FindAssets("t:PuzzleSettings"))
            {
                var s = AssetDatabase.LoadAssetAtPath<PuzzleSettings>(AssetDatabase.GUIDToAssetPath(g));
                if (s == null) continue;
                if (Same(s.items, items) && Same(s.recipes, recipes)) continue;
                s.items = new List<PuzzleItem>(items);
                s.recipes = new List<PuzzleRecipe>(recipes);
                EditorUtility.SetDirty(s);
                any = true;
            }
            if (any) AssetDatabase.SaveAssets();
        }

        static bool Same<T>(List<T> a, List<T> b) where T : Object
        {
            if (a == null || a.Count != b.Count) return false;
            for (int i = 0; i < a.Count; i++) if (a[i] != b[i]) return false;
            return true;
        }
    }
}
