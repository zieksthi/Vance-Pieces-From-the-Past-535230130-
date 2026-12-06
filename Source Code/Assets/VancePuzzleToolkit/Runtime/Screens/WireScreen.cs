using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Vance.PuzzleToolkit
{
    /// <summary>
    /// Panel sekring: ketuk terminal kiri, lalu terminal kanan yang sewarna.
    /// Kabel digambar melengkung seperti kabel sungguhan.
    ///
    /// Tingkat kesulitan:
    /// - Mudah: sisi kiri urut, kanan diacak
    /// - Sedang: kedua sisi diacak
    /// - Sulit: kedua sisi diacak, harus disambung berurutan, satu kesalahan mengulang dari awal
    /// </summary>
    public class WireScreen : PuzzleScreen
    {
        readonly Color[] cols;
        readonly string[] labels;
        readonly WireDifficulty level;
        readonly int n;
        readonly int[] leftOrder, rightOrder;   // isi = indeks warna

        Button[] left, right;
        Image[] leftDot, rightDot;
        RectTransform wireLayer;
        bool[] leftDone, rightDone;
        int selLeft = -1, connected;

        public WireScreen(PuzzleDefinition def, Action onSolved) : base(def, onSolved)
        {
            cols = def.wireColors;
            labels = def.wireLabels;
            level = def.wireDifficulty;
            n = cols.Length;

            leftOrder = new int[n];
            rightOrder = new int[n];
            for (int i = 0; i < n; i++) { leftOrder[i] = i; rightOrder[i] = i; }

            var rng = new System.Random();
            Shuffle(rightOrder, rng);
            if (level != WireDifficulty.Mudah) Shuffle(leftOrder, rng);
        }

        static void Shuffle(int[] a, System.Random rng)
        {
            int tries = 0;
            bool same;
            do
            {
                for (int i = a.Length - 1; i > 0; i--)
                {
                    int j = rng.Next(i + 1);
                    int t = a[i]; a[i] = a[j]; a[j] = t;
                }
                same = true;
                for (int i = 0; i < a.Length; i++) if (a[i] != i) { same = false; break; }
                tries++;
            } while (same && tries < 20);
        }

        string NameOf(int colorIndex)
        {
            if (labels != null && colorIndex < labels.Length && !string.IsNullOrEmpty(labels[colorIndex]))
                return labels[colorIndex];
            return "kabel ke-" + (colorIndex + 1);
        }

        protected override void BuildContent(RectTransform c)
        {
            // papan sekring
            var board = UiKit.Img(c, "Board", new Color(0.13f, 0.13f, 0.15f));
            UiKit.Set(board.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 1f));
            board.raycastTarget = false;

            wireLayer = UiKit.Rect(board.transform, "Wires");
            UiKit.Fill(wireLayer);

            left = new Button[n]; right = new Button[n];
            leftDot = new Image[n]; rightDot = new Image[n];
            leftDone = new bool[n]; rightDone = new bool[n];

            var lc = UiKit.Rect(board.transform, "Left");
            UiKit.Set(lc, new Vector2(0.02f, 0f), new Vector2(0.26f, 1f));
            var rc = UiKit.Rect(board.transform, "Right");
            UiKit.Set(rc, new Vector2(0.74f, 0f), new Vector2(0.98f, 1f));

            for (int i = 0; i < n; i++)
            {
                int row = i;
                left[i] = Terminal(lc, row, cols[leftOrder[i]], true, () => TapLeft(row), out leftDot[i]);
                right[i] = Terminal(rc, row, cols[rightOrder[i]], false, () => TapRight(row), out rightDot[i]);
            }

            SetStatus(StartHint(), new Color(0.7f, 0.68f, 0.64f));
        }

        string StartHint()
        {
            if (!string.IsNullOrEmpty(Hint)) return Hint;
            if (level == WireDifficulty.Sulit)
                return "Sambungkan berurutan: " + NameOf(0) + " lebih dulu. Salah satu kali, semua lepas.";
            return "Ketuk terminal kiri, lalu terminal kanan dengan warna yang sama.";
        }

        /// <summary>Satu terminal: sekrup bulat berwarna dengan pelat logam.</summary>
        Button Terminal(RectTransform parent, int row, Color col, bool isLeft, Action onTap, out Image dot)
        {
            var slot = UiKit.Rect(parent, "Slot" + row);
            UiKit.Cell(slot, 0, row, 1, n, 6f);

            var b = UiKit.Btn(slot, "", onTap, new Color(0.26f, 0.26f, 0.29f), 20);
            UiKit.Fill((RectTransform)b.transform);

            dot = UiKit.Circle(b.transform, "Dot", col);
            dot.raycastTarget = false;
            var dr = dot.rectTransform;
            dr.anchorMin = new Vector2(isLeft ? 0.62f : 0.06f, 0.18f);
            dr.anchorMax = new Vector2(isLeft ? 0.94f : 0.38f, 0.82f);
            dr.offsetMin = Vector2.zero; dr.offsetMax = Vector2.zero;

            var txt = UiKit.Label(b.transform, "", 18, isLeft ? TextAnchor.MiddleLeft : TextAnchor.MiddleRight, UiKit.TextCol);
            UiKit.Set(txt.rectTransform, new Vector2(isLeft ? 0.06f : 0.40f, 0f), new Vector2(isLeft ? 0.58f : 0.94f, 1f));
            txt.text = (row + 1).ToString();

            return b;
        }

        void TapLeft(int i)
        {
            if (Done || leftDone[i]) return;
            Rt.PlaySfx(Sfx.Click);
            selLeft = i;
            for (int k = 0; k < n; k++)
                leftDot[k].rectTransform.localScale = k == i ? new Vector3(1.3f, 1.3f, 1f) : Vector3.one;
            SetStatus("Sekarang pilih terminal kanan yang sewarna.", new Color(0.7f, 0.68f, 0.64f));
        }

        void TapRight(int r)
        {
            if (Done || rightDone[r]) return;
            if (selLeft < 0) { SetStatus("Pilih terminal kiri dulu.", new Color(0.7f, 0.68f, 0.64f)); return; }

            int colorIndex = leftOrder[selLeft];
            bool colorOk = rightOrder[r] == colorIndex;
            bool orderOk = level != WireDifficulty.Sulit || colorIndex == connected;

            if (colorOk && orderOk)
            {
                Rt.PlaySfx(Sfx.Click);
                DrawCable(selLeft, r, cols[colorIndex]);
                leftDone[selLeft] = true; rightDone[r] = true;
                leftDot[selLeft].rectTransform.localScale = Vector3.one;
                ClearSelection();
                connected++;
                SetStatus(connected + " dari " + n + " tersambung.", UiKit.Good);
                if (connected == n) Solve();
                return;
            }

            if (!colorOk) Wrong("Warna tidak cocok.");
            else Wrong("Urutan salah. Yang berikutnya adalah " + NameOf(connected) + ".");

            if (level == WireDifficulty.Sulit) ResetAll();
            else ClearSelection();
        }

        void ClearSelection()
        {
            selLeft = -1;
            for (int k = 0; k < n; k++) leftDot[k].rectTransform.localScale = Vector3.one;
        }

        void ResetAll()
        {
            for (int i = wireLayer.childCount - 1; i >= 0; i--)
                UnityEngine.Object.Destroy(wireLayer.GetChild(i).gameObject);
            for (int i = 0; i < n; i++) { leftDone[i] = false; rightDone[i] = false; }
            connected = 0;
            ClearSelection();
        }

        // ---------------------------------------------------------------- gambar kabel
        void DrawCable(int leftRow, int rightRow, Color col)
        {
            float w = Content.rect.width, h = Content.rect.height;
            if (w < 10f) w = 900f;
            if (h < 10f) h = 380f;

            Vector2 a = Point(0.10f, leftRow, w, h);
            Vector2 b = Point(0.90f, rightRow, w, h);
            Vector2 a2 = new Vector2(a.x + w * 0.10f, a.y);
            Vector2 b2 = new Vector2(b.x - w * 0.10f, b.y);

            var dark = new Color(col.r * 0.45f, col.g * 0.45f, col.b * 0.45f);
            Segment(a, a2, dark, 16f);
            Segment(a2, b2, dark, 16f);
            Segment(b2, b, dark, 16f);
            Segment(a, a2, col, 10f);
            Segment(a2, b2, col, 10f);
            Segment(b2, b, col, 10f);
            Joint(a2, col); Joint(b2, col);
        }

        Vector2 Point(float xFraction, int row, float w, float h)
        {
            return new Vector2((xFraction - 0.5f) * w, (0.5f - (row + 0.5f) / n) * h);
        }

        void Segment(Vector2 a, Vector2 b, Color col, float thickness)
        {
            var img = UiKit.Img(wireLayer, "Seg", col);
            img.raycastTarget = false;
            var r = img.rectTransform;
            r.anchorMin = new Vector2(0.5f, 0.5f);
            r.anchorMax = new Vector2(0.5f, 0.5f);
            r.pivot = new Vector2(0f, 0.5f);
            r.anchoredPosition = a;
            Vector2 d = b - a;
            r.sizeDelta = new Vector2(d.magnitude, thickness);
            r.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
        }

        void Joint(Vector2 p, Color col)
        {
            var img = UiKit.Circle(wireLayer, "Joint", col);
            img.raycastTarget = false;
            var r = img.rectTransform;
            r.anchorMin = new Vector2(0.5f, 0.5f);
            r.anchorMax = new Vector2(0.5f, 0.5f);
            r.pivot = new Vector2(0.5f, 0.5f);
            r.anchoredPosition = p;
            r.sizeDelta = new Vector2(12f, 12f);
        }
    }
}
