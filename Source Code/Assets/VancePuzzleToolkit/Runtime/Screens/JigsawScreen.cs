using System;
using UnityEngine;
using UnityEngine.UI;

namespace Vance.PuzzleToolkit
{
    /// <summary>Susun kepingan gambar: ketuk dua kepingan untuk menukar. Opsional dilanjut keypad (lihat PuzzleObject).</summary>
    public class JigsawScreen : PuzzleScreen
    {
        readonly int N;
        readonly Texture2D tex;
        readonly int[] order;
        RawImage[] slots;
        Text[] nums;
        int sel = -1;

        public JigsawScreen(PuzzleDefinition def, Action onSolved) : base(def, onSolved)
        {
            N = Mathf.Clamp(def.jigsawGrid, 2, 4);
            tex = def.jigsawImage;
            int total = N * N;
            order = new int[total];
            for (int i = 0; i < total; i++) order[i] = i;
            var rng = new System.Random();
            int tries = 0;
            do
            {
                for (int i = total - 1; i > 0; i--)
                {
                    int j = rng.Next(i + 1);
                    int t = order[i]; order[i] = order[j]; order[j] = t;
                }
                tries++;
            } while (IsSolved() && tries < 20);
            if (IsSolved()) { int t = order[0]; order[0] = order[1]; order[1] = t; }
        }

        bool IsSolved()
        {
            for (int i = 0; i < order.Length; i++) if (order[i] != i) return false;
            return true;
        }

        protected override void BuildContent(RectTransform c)
        {
            var board = UiKit.Rect(c, "Board");
            UiKit.Mid(board, new Vector2(0.5f, 0.5f), new Vector2(380f, 380f));
            slots = new RawImage[order.Length];
            nums = new Text[order.Length];
            for (int i = 0; i < order.Length; i++)
            {
                int idx = i;
                var r = UiKit.Rect(board, "Piece" + i);
                var raw = r.gameObject.AddComponent<RawImage>();
                raw.texture = tex;
                var b = r.gameObject.AddComponent<Button>();
                b.targetGraphic = raw;
                var nav = b.navigation; nav.mode = Navigation.Mode.None; b.navigation = nav;
                b.onClick.AddListener(() => Tap(idx));
                UiKit.Cell(r, i % N, i / N, N, N, 2f);
                slots[i] = raw;
                nums[i] = UiKit.Label(r, "", 40, TextAnchor.MiddleCenter, Color.white);
            }
            Refresh();
        }

        void Tap(int i)
        {
            if (Done) return;
            Rt.PlaySfx(Sfx.Click);
            if (sel < 0) sel = i;
            else if (sel == i) sel = -1;
            else
            {
                int t = order[sel]; order[sel] = order[i]; order[i] = t;
                sel = -1;
                Refresh();
                if (IsSolved()) Solve();
                return;
            }
            Refresh();
        }

        void Refresh()
        {
            float s = 1f / N;
            for (int i = 0; i < order.Length; i++)
            {
                int p = order[i];
                slots[i].uvRect = new Rect((p % N) * s, 1f - ((p / N) + 1) * s, s, s);
                if (tex == null)
                {
                    slots[i].color = Color.HSVToRGB((p * 0.13f) % 1f, 0.35f, 0.6f);
                    nums[i].text = (p + 1).ToString();
                }
                else
                {
                    slots[i].color = Color.white;
                    nums[i].text = "";
                }
                slots[i].rectTransform.localScale = i == sel ? new Vector3(0.93f, 0.93f, 1f) : Vector3.one;
            }
            if (!Done) SetStatus(string.IsNullOrEmpty(Hint) ? "Ketuk dua kepingan untuk menukarnya." : Hint, new Color(0.7f, 0.68f, 0.64f));
        }
    }
}
