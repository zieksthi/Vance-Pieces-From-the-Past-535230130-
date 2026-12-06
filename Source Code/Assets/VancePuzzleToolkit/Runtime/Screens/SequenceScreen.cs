using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Vance.PuzzleToolkit
{
    /// <summary>
    /// Susun urutan: ketuk dua kartu untuk menukar posisinya.
    /// Kartu bisa berupa gambar (sampul buku / piringan hitam) atau warna polos.
    /// </summary>
    public class SequenceScreen : PuzzleScreen
    {
        readonly List<SequenceEntry> solution;
        readonly List<SequenceEntry> order;
        readonly bool showNumbers;
        int sel = -1;

        Image[] cards;      // latar kartu
        Image[] covers;     // gambar sampul
        Text[] captions;
        Outline[] marks;

        public SequenceScreen(PuzzleDefinition def, Action onSolved) : base(def, onSolved)
        {
            solution = new List<SequenceEntry>(def.sequence);
            showNumbers = def.sequenceShowNumbers;
            order = new List<SequenceEntry>(solution);

            var rng = new System.Random();
            int tries = 0;
            do
            {
                for (int i = order.Count - 1; i > 0; i--)
                {
                    int j = rng.Next(i + 1);
                    var t = order[i]; order[i] = order[j]; order[j] = t;
                }
                tries++;
            } while (IsSolved() && tries < 20);
            if (IsSolved() && order.Count > 1) { var t = order[0]; order[0] = order[1]; order[1] = t; }
        }

        bool IsSolved()
        {
            for (int i = 0; i < order.Count; i++)
                if (order[i].label != solution[i].label) return false;
            return true;
        }

        protected override void BuildContent(RectTransform c)
        {
            int n = order.Count;
            var row = UiKit.Rect(c, "Row");
            UiKit.Set(row, new Vector2(0f, 0.08f), new Vector2(1f, 1f));

            cards = new Image[n];
            covers = new Image[n];
            captions = new Text[n];
            marks = new Outline[n];

            for (int i = 0; i < n; i++)
            {
                int idx = i;

                var slot = UiKit.Rect(row, "Slot" + i);
                UiKit.Cell(slot, i, 0, n, 1, 7f);

                var b = UiKit.Btn(slot, "", () => Tap(idx), new Color(0.16f, 0.15f, 0.18f), 24);
                UiKit.Fill((RectTransform)b.transform);
                cards[i] = b.GetComponent<Image>();

                var mark = b.gameObject.AddComponent<Outline>();
                mark.effectColor = UiKit.Accent;
                mark.effectDistance = new Vector2(4f, -4f);
                mark.enabled = false;
                marks[i] = mark;

                var cover = UiKit.Img(b.transform, "Cover", Color.white);
                cover.preserveAspect = true;
                cover.raycastTarget = false;
                UiKit.Set(cover.rectTransform, new Vector2(0.06f, 0.20f), new Vector2(0.94f, 0.94f));
                covers[i] = cover;

                captions[i] = UiKit.Label(b.transform, "", 24, TextAnchor.MiddleCenter, Color.white);
                UiKit.Set(captions[i].rectTransform, new Vector2(0.02f, 0.02f), new Vector2(0.98f, 0.20f));

                if (showNumbers)
                {
                    var num = UiKit.Label(c, (i + 1).ToString(), 24, TextAnchor.MiddleCenter, new Color(0.65f, 0.63f, 0.6f));
                    UiKit.Cell(num.rectTransform, i, 0, n, 1, 2f);
                    var nr = num.rectTransform;
                    nr.anchorMax = new Vector2(nr.anchorMax.x, 0.08f);
                    nr.anchorMin = new Vector2(nr.anchorMin.x, 0f);
                    nr.offsetMin = new Vector2(2f, 0f);
                    nr.offsetMax = new Vector2(-2f, 0f);
                }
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
                var t = order[sel]; order[sel] = order[i]; order[i] = t;
                sel = -1;
                Refresh();
                if (IsSolved()) Solve();
                return;
            }
            Refresh();
        }

        void Refresh()
        {
            for (int i = 0; i < order.Count; i++)
            {
                var e = order[i];
                bool hasImage = e.image != null;

                covers[i].gameObject.SetActive(hasImage);
                if (hasImage) covers[i].sprite = e.image;

                cards[i].color = hasImage ? new Color(0.14f, 0.13f, 0.15f) : e.color;
                captions[i].text = e.label;
                captions[i].color = hasImage ? UiKit.TextCol : UiKit.Contrast(e.color);

                marks[i].enabled = i == sel;
                cards[i].rectTransform.localScale = i == sel ? new Vector3(1.05f, 1.05f, 1f) : Vector3.one;
            }

            if (!Done)
                SetStatus(sel >= 0
                    ? "Ketuk kartu lain untuk menukar posisinya."
                    : (string.IsNullOrEmpty(Hint) ? "Ketuk dua kartu untuk menukar posisinya." : Hint),
                    new Color(0.7f, 0.68f, 0.64f));
        }
    }
}
