using System;
using UnityEngine;
using UnityEngine.UI;

namespace Vance.PuzzleToolkit
{
    /// <summary>Keypad angka. Dipakai oleh brankas, pintu, dan Jigsaw+Kode.</summary>
    public class KeypadScreen : PuzzleScreen
    {
        readonly string code;
        readonly bool letters;
        string entered = "";
        Text display;

        public KeypadScreen(PuzzleDefinition def, Action onSolved) : base(def, onSolved)
        {
            code = def != null && def.code != null ? def.code : "";
            letters = def != null && def.allowLetters;
        }

        protected override void BuildContent(RectTransform c)
        {
            display = UiKit.Label(c, "", 68, TextAnchor.MiddleCenter, UiKit.Accent);
            UiKit.Set(display.rectTransform, new Vector2(0.2f, 0.8f), new Vector2(0.8f, 1f));

            var pad = UiKit.Rect(c, "Pad");
            string[] keys;
            int cols;
            if (letters)
            {
                UiKit.Set(pad, new Vector2(0.02f, 0f), new Vector2(0.98f, 0.8f));
                keys = new[]
                {
                    "1","2","3","4","5","6","7","8","9","0",
                    "A","B","C","D","E","F","G","H","I","J",
                    "K","L","M","N","O","P","Q","R","S","T",
                    "U","V","W","X","Y","Z","HAPUS","OK"
                };
                cols = 10;
            }
            else
            {
                UiKit.Set(pad, new Vector2(0.3f, 0f), new Vector2(0.7f, 0.8f));
                keys = new[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "HAPUS", "0", "OK" };
                cols = 3;
            }
            int rows = Mathf.CeilToInt(keys.Length / (float)cols);
            for (int i = 0; i < keys.Length; i++)
            {
                string k = keys[i];
                Color col = k == "OK" ? new Color(0.25f, 0.5f, 0.3f) : (k == "HAPUS" ? new Color(0.5f, 0.25f, 0.22f) : UiKit.BtnCol);
                var b = UiKit.Btn(pad, k, () => Press(k), col, letters ? 26 : 36);
                UiKit.Cell((RectTransform)b.transform, i % cols, i / cols, cols, rows, 4f);
            }
            Refresh();
        }

        void Press(string k)
        {
            if (Done) return;
            Rt.PlaySfx(Sfx.Click);
            if (k == "HAPUS") entered = "";
            else if (k == "OK")
            {
                if (entered == code) { Solve(); return; }
                Wrong("Kode salah.");
                entered = "";
            }
            else if (entered.Length < code.Length) entered += k;
            Refresh();
        }

        void Refresh()
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < code.Length; i++)
            {
                sb.Append(i < entered.Length ? entered[i].ToString() : "_");
                if (i < code.Length - 1) sb.Append(' ');
            }
            display.text = sb.ToString();
        }
    }
}
