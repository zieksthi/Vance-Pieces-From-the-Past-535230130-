using System;
using UnityEngine;
using UnityEngine.UI;

namespace Vance.PuzzleToolkit
{
    /// <summary>Putar jarum jam dan menit ke waktu tertentu (Clock Alignment).</summary>
    public class ClockScreen : PuzzleScreen
    {
        readonly int targetH, targetM;
        int h, m;
        RectTransform hHand, mHand;
        Text readout;

        public ClockScreen(PuzzleDefinition def, Action onSolved) : base(def, onSolved)
        {
            targetH = def.clockHour % 12;
            targetM = (def.clockMinute / 5) * 5;
            h = (targetH + 6) % 12;
            m = (targetM + 30) % 60;
        }

        static RectTransform Hand(Transform parent, float length, float width, Color col)
        {
            var img = UiKit.Img(parent, "Hand", col);
            var r = img.rectTransform;
            r.anchorMin = new Vector2(0.5f, 0.5f); r.anchorMax = new Vector2(0.5f, 0.5f);
            r.pivot = new Vector2(0.5f, 0f);
            r.anchoredPosition = Vector2.zero;
            r.sizeDelta = new Vector2(width, length);
            return r;
        }

        protected override void BuildContent(RectTransform c)
        {
            var face = UiKit.Circle(c, "Face", new Color(0.88f, 0.85f, 0.76f));
            UiKit.Mid(face.rectTransform, new Vector2(0.25f, 0.5f), new Vector2(340f, 340f));

            string[] nums = { "12", "3", "6", "9" };
            Vector2[] dirs = { Vector2.up, Vector2.right, Vector2.down, Vector2.left };
            for (int i = 0; i < 4; i++)
            {
                var t = UiKit.Label(face.transform, nums[i], 34, TextAnchor.MiddleCenter, new Color(0.15f, 0.12f, 0.1f));
                UiKit.Mid(t.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(60f, 50f));
                t.rectTransform.anchoredPosition = dirs[i] * 140f;
            }

            hHand = Hand(face.transform, 85f, 12f, new Color(0.12f, 0.1f, 0.1f));
            mHand = Hand(face.transform, 125f, 7f, new Color(0.6f, 0.12f, 0.12f));
            var dot = UiKit.Circle(face.transform, "Dot", new Color(0.12f, 0.1f, 0.1f));
            UiKit.Mid(dot.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(22f, 22f));

            var panel = UiKit.Rect(c, "Controls");
            UiKit.Set(panel, new Vector2(0.55f, 0.05f), new Vector2(0.97f, 0.95f));
            readout = UiKit.Label(panel, "", 64, TextAnchor.MiddleCenter, UiKit.Accent);
            UiKit.Set(readout.rectTransform, new Vector2(0f, 0.62f), new Vector2(1f, 1f));
            BuildRow(panel, "JAM", 0.31f, 0.62f, () => Change(-1, 0), () => Change(1, 0));
            BuildRow(panel, "MENIT", 0f, 0.31f, () => Change(0, -5), () => Change(0, 5));
            Refresh();
        }

        void BuildRow(RectTransform parent, string label, float y0, float y1, Action minus, Action plus)
        {
            var row = UiKit.Rect(parent, "Row_" + label);
            UiKit.Set(row, new Vector2(0f, y0), new Vector2(1f, y1));
            var bm = UiKit.Btn(row, "-", minus, UiKit.BtnCol, 44);
            UiKit.Cell((RectTransform)bm.transform, 0, 0, 3, 1, 6f);
            var lb = UiKit.Label(row, label, 28, TextAnchor.MiddleCenter, UiKit.TextCol);
            UiKit.Cell(lb.rectTransform, 1, 0, 3, 1, 4f);
            var bp = UiKit.Btn(row, "+", plus, UiKit.BtnCol, 44);
            UiKit.Cell((RectTransform)bp.transform, 2, 0, 3, 1, 6f);
        }

        void Change(int dh, int dm)
        {
            if (Done) return;
            Rt.PlaySfx(Sfx.Click);
            h = ((h + dh) % 12 + 12) % 12;
            m = ((m + dm) % 60 + 60) % 60;
            Refresh();
            if (h == targetH && m == targetM) Solve();
            else SetStatus(string.IsNullOrEmpty(Hint) ? "Atur jarum ke waktu yang tepat." : Hint, new Color(0.7f, 0.68f, 0.64f));
        }

        void Refresh()
        {
            hHand.localRotation = Quaternion.Euler(0f, 0f, -(h * 30f + m * 0.5f));
            mHand.localRotation = Quaternion.Euler(0f, 0f, -(m * 6f));
            int shown = h == 0 ? 12 : h;
            readout.text = shown.ToString("00") + ":" + m.ToString("00");
        }
    }
}
