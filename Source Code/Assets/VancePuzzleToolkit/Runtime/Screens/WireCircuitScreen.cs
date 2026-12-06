using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Vance.PuzzleToolkit
{
    /// <summary>
    /// Sirkuit putar: papan berisi potongan kabel yang bisa diputar.
    /// Pemain memutar tiap ubin sampai arus dari sumber listrik sampai ke semua lampu.
    /// Jauh lebih sulit daripada WireMatch, dan tata letaknya diacak ulang setiap kali dibuka.
    /// </summary>
    public class WireCircuitScreen : PuzzleScreen
    {
        const int Up = 1, Right = 2, Down = 4, Left = 8;

        readonly int N;
        readonly int[] mask;      // sambungan dasar tiap ubin
        readonly int[] rot;       // 0..3, tiap langkah 90 derajat
        readonly bool[] isBulb;
        readonly int sourceCell;

        RectTransform[] spin;     // bagian yang berputar
        Image[] plate;
        Image[] bulbLamp;
        Image[][] bars;

        public WireCircuitScreen(PuzzleDefinition def, Action onSolved) : base(def, onSolved)
        {
            N = Mathf.Clamp(def.circuitSize, 3, 5);
            int total = N * N;
            mask = new int[total];
            rot = new int[total];
            isBulb = new bool[total];
            sourceCell = (N - 1) * N;                       // kiri bawah

            var rng = new System.Random();
            BuildMaze(rng);
            PickBulbs(Mathf.Clamp(def.circuitBulbs, 1, N - 1), rng);
            Scramble(rng);
        }

        // ---------------------------------------------------------------- pembuatan
        /// <summary>Pohon acak yang menghubungkan semua ubin, supaya tiap ubin berguna.</summary>
        void BuildMaze(System.Random rng)
        {
            int total = N * N;
            var visited = new bool[total];
            var stack = new Stack<int>();
            stack.Push(sourceCell);
            visited[sourceCell] = true;

            var dirs = new[] { Up, Right, Down, Left };
            while (stack.Count > 0)
            {
                int cur = stack.Peek();
                var open = new List<int>();
                foreach (var d in dirs)
                {
                    int nb = Neighbor(cur, d);
                    if (nb >= 0 && !visited[nb]) open.Add(d);
                }
                if (open.Count == 0) { stack.Pop(); continue; }

                int pick = open[rng.Next(open.Count)];
                int next = Neighbor(cur, pick);
                mask[cur] |= pick;
                mask[next] |= Opposite(pick);
                visited[next] = true;
                stack.Push(next);
            }
        }

        /// <summary>Lampu diletakkan pada ubin terjauh dari sumber.</summary>
        void PickBulbs(int count, System.Random rng)
        {
            var dist = new int[N * N];
            for (int i = 0; i < dist.Length; i++) dist[i] = -1;
            var q = new Queue<int>();
            q.Enqueue(sourceCell); dist[sourceCell] = 0;
            while (q.Count > 0)
            {
                int c = q.Dequeue();
                foreach (var d in new[] { Up, Right, Down, Left })
                {
                    if ((mask[c] & d) == 0) continue;
                    int nb = Neighbor(c, d);
                    if (nb < 0 || dist[nb] >= 0) continue;
                    dist[nb] = dist[c] + 1;
                    q.Enqueue(nb);
                }
            }

            var leaves = new List<int>();
            for (int i = 0; i < mask.Length; i++)
                if (i != sourceCell && Bits(mask[i]) == 1) leaves.Add(i);
            leaves.Sort((a, b) => dist[b].CompareTo(dist[a]));

            int placed = 0;
            foreach (var leaf in leaves)
            {
                if (placed >= count) break;
                isBulb[leaf] = true;
                placed++;
            }
            if (placed == 0)
            {
                int far = 0;
                for (int i = 0; i < dist.Length; i++) if (dist[i] > dist[far]) far = i;
                isBulb[far] = true;
            }
        }

        void Scramble(System.Random rng)
        {
            int tries = 0;
            do
            {
                for (int i = 0; i < rot.Length; i++)
                    rot[i] = i == sourceCell ? rot[i] : rng.Next(4);
                tries++;
            } while (AllLit() && tries < 30);
            if (AllLit()) rot[(sourceCell + 1) % rot.Length] = (rot[(sourceCell + 1) % rot.Length] + 1) % 4;
        }

        // ---------------------------------------------------------------- logika
        static int Opposite(int d)
        {
            if (d == Up) return Down;
            if (d == Down) return Up;
            if (d == Left) return Right;
            return Left;
        }

        static int Bits(int m)
        {
            int c = 0;
            while (m != 0) { c += m & 1; m >>= 1; }
            return c;
        }

        int Neighbor(int cell, int dir)
        {
            int r = cell / N, c = cell % N;
            if (dir == Up) r--;
            else if (dir == Down) r++;
            else if (dir == Left) c--;
            else c++;
            if (r < 0 || r >= N || c < 0 || c >= N) return -1;
            return r * N + c;
        }

        /// <summary>Sambungan ubin setelah diputar.</summary>
        int Current(int cell)
        {
            int m = mask[cell];
            for (int i = 0; i < rot[cell]; i++) m = ((m << 1) | (m >> 3)) & 15;
            return m;
        }

        bool[] Powered()
        {
            var on = new bool[N * N];
            var q = new Queue<int>();
            q.Enqueue(sourceCell); on[sourceCell] = true;
            while (q.Count > 0)
            {
                int c = q.Dequeue();
                int m = Current(c);
                foreach (var d in new[] { Up, Right, Down, Left })
                {
                    if ((m & d) == 0) continue;
                    int nb = Neighbor(c, d);
                    if (nb < 0 || on[nb]) continue;
                    if ((Current(nb) & Opposite(d)) == 0) continue;
                    on[nb] = true;
                    q.Enqueue(nb);
                }
            }
            return on;
        }

        bool AllLit()
        {
            var on = Powered();
            for (int i = 0; i < isBulb.Length; i++)
                if (isBulb[i] && !on[i]) return false;
            return true;
        }

        // ---------------------------------------------------------------- tampilan
        protected override void BuildContent(RectTransform c)
        {
            var board = UiKit.Img(c, "Board", new Color(0.11f, 0.12f, 0.12f));
            float size = 380f;
            UiKit.Mid(board.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(size, size));
            board.raycastTarget = false;

            int total = N * N;
            spin = new RectTransform[total];
            plate = new Image[total];
            bulbLamp = new Image[total];
            bars = new Image[total][];

            for (int i = 0; i < total; i++)
            {
                int cell = i;
                var b = UiKit.Btn(board.transform, "", () => Rotate(cell), new Color(0.17f, 0.18f, 0.19f), 20);
                UiKit.Cell((RectTransform)b.transform, i % N, i / N, N, N, 3f);
                plate[i] = b.GetComponent<Image>();

                var holder = UiKit.Rect(b.transform, "Spin");
                UiKit.Fill(holder);
                spin[i] = holder;

                var list = new List<Image>();
                foreach (var d in new[] { Up, Right, Down, Left })
                    if ((mask[i] & d) != 0) list.Add(Bar(holder, d));
                bars[i] = list.ToArray();

                if (i == sourceCell)
                {
                    var src = UiKit.Circle(b.transform, "Source", new Color(0.95f, 0.78f, 0.25f));
                    src.raycastTarget = false;
                    UiKit.Mid(src.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(34f, 34f));
                    var t = UiKit.Label(src.transform, "+", 28, TextAnchor.MiddleCenter, Color.black);
                    UiKit.Fill(t.rectTransform);
                }
                else if (isBulb[i])
                {
                    var lamp = UiKit.Circle(b.transform, "Bulb", new Color(0.3f, 0.3f, 0.3f));
                    lamp.raycastTarget = false;
                    UiKit.Mid(lamp.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(34f, 34f));
                    bulbLamp[i] = lamp;
                }
            }
            Refresh();
        }

        /// <summary>Satu potong kabel dari tengah ubin ke salah satu sisi.</summary>
        Image Bar(RectTransform parent, int dir)
        {
            var img = UiKit.Img(parent, "Bar", new Color(0.42f, 0.42f, 0.45f));
            img.raycastTarget = false;
            var r = img.rectTransform;
            r.anchorMin = new Vector2(0.5f, 0.5f);
            r.anchorMax = new Vector2(0.5f, 0.5f);
            r.pivot = new Vector2(0.5f, 0f);
            r.anchoredPosition = Vector2.zero;
            r.sizeDelta = new Vector2(13f, 44f);

            float z = 0f;
            if (dir == Right) z = -90f;
            else if (dir == Down) z = 180f;
            else if (dir == Left) z = 90f;
            r.localRotation = Quaternion.Euler(0f, 0f, z);
            return img;
        }

        void Rotate(int cell)
        {
            if (Done) return;
            Rt.PlaySfx(Sfx.Click);
            rot[cell] = (rot[cell] + 1) % 4;
            Refresh();
            if (AllLit()) Solve();
        }

        void Refresh()
        {
            var on = Powered();
            var live = new Color(0.98f, 0.82f, 0.3f);
            var dead = new Color(0.42f, 0.42f, 0.45f);

            int lit = 0, totalBulbs = 0;
            for (int i = 0; i < spin.Length; i++)
            {
                spin[i].localRotation = Quaternion.Euler(0f, 0f, -90f * rot[i]);
                foreach (var bar in bars[i]) bar.color = on[i] ? live : dead;
                plate[i].color = on[i] ? new Color(0.21f, 0.2f, 0.17f) : new Color(0.17f, 0.18f, 0.19f);

                if (!isBulb[i]) continue;
                totalBulbs++;
                if (on[i]) lit++;
                if (bulbLamp[i] != null)
                    bulbLamp[i].color = on[i] ? new Color(1f, 0.95f, 0.55f) : new Color(0.3f, 0.3f, 0.3f);
            }

            if (!Done)
                SetStatus(lit + " dari " + totalBulbs + " lampu menyala." +
                          (string.IsNullOrEmpty(Hint) ? "  Ketuk ubin untuk memutarnya." : "  " + Hint),
                          lit == totalBulbs ? UiKit.Good : new Color(0.7f, 0.68f, 0.64f));
        }
    }
}
