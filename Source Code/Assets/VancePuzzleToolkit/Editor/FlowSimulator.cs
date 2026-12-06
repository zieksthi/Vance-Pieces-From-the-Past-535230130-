using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Vance.PuzzleToolkit.EditorTools
{
    public class FlowReport
    {
        public List<string> Order = new List<string>();
        public List<string> Problems = new List<string>();
        public bool EndReachable;
        public int Total, Reached;
    }

    /// <summary>
    /// Simulasi alur: mulai dari tangan kosong, selesaikan setiap langkah yang syaratnya terpenuhi,
    /// ulangi sampai tidak ada kemajuan. Menemukan langkah yang tidak pernah bisa dicapai (deadlock),
    /// syarat yang tidak pernah diberikan, ID ganda, dan ketiadaan puzzle penutup.
    /// Simulasi bersifat optimistis: item yang dikonsumsi dianggap tetap tersedia untuk langkah lain.
    /// </summary>
    public static class FlowSimulator
    {
        static bool Satisfied(PuzzleRequirement r, HashSet<string> flags, HashSet<string> items)
        {
            if (r == null) return true;
            if (r.flags != null) foreach (var f in r.flags) if (!string.IsNullOrEmpty(f) && !flags.Contains(f)) return false;
            if (r.items != null) foreach (var it in r.items) if (it != null && !items.Contains(it.Id)) return false;
            return true;
        }

        public static FlowReport Run()
        {
            var rep = new FlowReport();
            var nodes = new List<IPuzzleNode>();
            foreach (var mb in Object.FindObjectsOfType<MonoBehaviour>(true))
            {
                var n = mb as IPuzzleNode;
                if (n != null) nodes.Add(n);
            }
            rep.Total = nodes.Count;

            var recipes = AssetDatabase.FindAssets("t:PuzzleRecipe")
                .Select(g => AssetDatabase.LoadAssetAtPath<PuzzleRecipe>(AssetDatabase.GUIDToAssetPath(g)))
                .Where(r => r != null && r.IsValid).ToList();

            // Apa saja yang SECARA TEORI bisa diberikan (untuk pesan yang lebih jelas)
            var grantableFlags = new HashSet<string>();
            var grantableItems = new HashSet<string>();
            var flagOwners = new Dictionary<string, int>();
            foreach (var n in nodes)
            {
                if (!string.IsNullOrEmpty(n.NodeFlag))
                {
                    grantableFlags.Add(n.NodeFlag);
                    int c; flagOwners.TryGetValue(n.NodeFlag, out c); flagOwners[n.NodeFlag] = c + 1;
                }
                var rw = n.Reward;
                if (rw == null) continue;
                if (rw.flags != null) foreach (var f in rw.flags) if (!string.IsNullOrEmpty(f)) grantableFlags.Add(f);
                if (rw.items != null) foreach (var it in rw.items) if (it != null) grantableItems.Add(it.Id);
            }
            foreach (var r in recipes) grantableItems.Add(r.result.Id);

            foreach (var kv in flagOwners)
                if (kv.Value > 1) rep.Problems.Add("ID ganda: " + kv.Value + " langkah memakai flag '" + kv.Key + "'. Ubah Puzzle Id / Node Id agar unik.");

            // Simulasi
            var flags = new HashSet<string>();
            var items = new HashSet<string>();
            var done = new HashSet<IPuzzleNode>();
            bool progress = true;
            int guard = 0;
            while (progress && guard++ < 1000)
            {
                progress = false;
                foreach (var n in nodes)
                {
                    if (done.Contains(n) || !Satisfied(n.Requirement, flags, items)) continue;
                    done.Add(n);
                    rep.Order.Add(n.NodeName);
                    if (!string.IsNullOrEmpty(n.NodeFlag)) flags.Add(n.NodeFlag);
                    var rw = n.Reward;
                    if (rw != null)
                    {
                        if (rw.flags != null) foreach (var f in rw.flags) if (!string.IsNullOrEmpty(f)) flags.Add(f);
                        if (rw.items != null) foreach (var it in rw.items) if (it != null) items.Add(it.Id);
                        if (rw.endsGame) rep.EndReachable = true;
                    }
                    progress = true;
                }
                foreach (var r in recipes)
                    if (items.Contains(r.itemA.Id) && items.Contains(r.itemB.Id) && items.Add(r.result.Id)) progress = true;
            }
            rep.Reached = done.Count;

            foreach (var n in nodes)
            {
                if (done.Contains(n)) continue;
                var req = n.Requirement;
                var why = new List<string>();
                if (req != null && req.flags != null)
                    foreach (var f in req.flags)
                        if (!string.IsNullOrEmpty(f) && !flags.Contains(f))
                            why.Add(grantableFlags.Contains(f) ? "flag '" + f + "' (terkunci di belakang langkah lain / siklus)" : "flag '" + f + "' TIDAK PERNAH diberikan siapa pun");
                if (req != null && req.items != null)
                    foreach (var it in req.items)
                        if (it != null && !items.Contains(it.Id))
                            why.Add(grantableItems.Contains(it.Id) ? "item '" + it.Label + "' (terkunci di belakang langkah lain / siklus)" : "item '" + it.Label + "' TIDAK PERNAH diberikan siapa pun");
                rep.Problems.Add("TIDAK BISA DICAPAI: '" + n.NodeName + "' butuh " + string.Join(", ", why.ToArray()) + ".");
            }

            bool hasEnd = nodes.Any(n => n.Reward != null && n.Reward.endsGame);
            if (nodes.Count == 0) rep.Problems.Add("Tidak ada objek puzzle di scene yang terbuka.");
            else if (!hasEnd) rep.Problems.Add("Belum ada langkah dengan 'Ends Game' (permainan tidak punya akhir).");
            else if (!rep.EndReachable) rep.Problems.Add("Langkah penutup (Ends Game) ada, tetapi TIDAK bisa dicapai dari awal.");

            return rep;
        }
    }
}
