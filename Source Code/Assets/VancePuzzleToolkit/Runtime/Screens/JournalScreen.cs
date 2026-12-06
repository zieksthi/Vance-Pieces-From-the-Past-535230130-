using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Vance.PuzzleToolkit
{
    /// <summary>
    /// LOG: percakapan yang sudah lewat dan puzzle yang sudah diselesaikan, dalam
    /// dua tab terpisah.
    ///
    /// Pemain escape room sering berhenti di tengah lalu lupa petunjuk yang
    /// disebut sebuah dialog beberapa menit sebelumnya. Tanpa catatan, satu-satunya
    /// jalan adalah mengulang dari awal. Layar inilah penggantinya.
    /// </summary>
    public class JournalScreen : PuzzleScreen
    {
        readonly List<string> talk, solved;

        // Diisi PuzzleRuntime dari kolom warna di Inspector, sebelum layar dibuka.
        public Color speakerColor = new Color(0.88f, 0.70f, 0.30f);
        public Color textColor = new Color(0.93f, 0.90f, 0.85f);
        public Color solvedColor = new Color(0.55f, 0.82f, 0.60f);
        public Color objectiveColor = new Color(0.70f, 0.67f, 0.62f);

        Text body;
        Button tabTalk, tabSolved;
        bool showingTalk = true;

        public JournalScreen(List<string> talk, List<string> solved) : base(null, null)
        {
            Title = "LOG";
            Instruction = "";
            Hint = "";
            this.talk = talk;
            this.solved = solved;
        }

        protected override void BuildContent(RectTransform c)
        {
            // ---- dua tab di atas
            var tabs = UiKit.Rect(c, "Tabs");
            UiKit.Set(tabs, new Vector2(0f, 0.88f), new Vector2(1f, 1f));

            tabTalk = Tab(tabs, "PERCAKAPAN", 0f, 0.49f, () => Switch(true));
            tabSolved = Tab(tabs, "PUZZLE SELESAI", 0.51f, 1f, () => Switch(false));

            // ---- isi, bisa digeser dengan jari
            var area = UiKit.Rect(c, "Area");
            UiKit.Set(area, new Vector2(0f, 0f), new Vector2(1f, 0.85f));
            body = UiKit.ScrollText(area, "", 25, UiKit.TextCol);
            body.lineSpacing = 1.3f;

            Switch(true);
        }

        static Button Tab(RectTransform parent, string label, float x0, float x1, System.Action onTap)
        {
            var b = UiKit.Btn(parent, label, onTap, UiKit.BtnCol, 24);
            UiKit.Set((RectTransform)b.transform, new Vector2(x0, 0.1f), new Vector2(x1, 0.9f));
            return b;
        }

        void Switch(bool toTalk)
        {
            showingTalk = toTalk;
            Paint(tabTalk, toTalk, speakerColor);
            Paint(tabSolved, !toTalk, solvedColor);

            var list = toTalk ? talk : solved;
            if (list == null || list.Count == 0)
            {
                body.text = toTalk
                    ? "Belum ada percakapan yang tercatat."
                    : "Belum ada puzzle yang diselesaikan.";
                body.color = new Color(0.6f, 0.58f, 0.55f);
                return;
            }

            body.color = textColor;

            // Yang terbaru di atas: itu yang paling sering dicari pemain saat
            // kembali bermain setelah lama berhenti.
            var sb = new System.Text.StringBuilder();
            for (int i = list.Count - 1; i >= 0; i--)
            {
                sb.Append(toTalk ? FormatTalk(list[i]) : FormatSolved(list[i]));
                if (i > 0) sb.Append("\n\n");
            }
            body.text = sb.ToString();
        }

        // ------------------------------------------------------------------
        /// <summary>
        /// Catatan disimpan sebagai dua bagian yang dipisah satu penanda, lalu baru
        /// diwarnai di sini. Jadi mengubah warna di Inspector langsung berlaku untuk
        /// seluruh catatan lama, bukan cuma yang dibuat setelahnya.
        ///
        /// Catatan dari simpanan versi lama tidak punya penanda itu dan ditampilkan
        /// apa adanya, supaya permainan yang sedang berjalan tidak kehilangan isinya.
        /// </summary>
        string FormatTalk(string entry)
        {
            int i = entry.IndexOf(PuzzleRuntime.LogSep);
            if (i < 0) return entry;

            string who = entry.Substring(0, i);
            string what = entry.Substring(i + 1);

            if (string.IsNullOrEmpty(who))
                return Tint("“" + what + "”", objectiveColor);      // narasi tanpa nama

            return "<b>" + Tint(who, speakerColor) + "</b>\n" + Tint(what, textColor);
        }

        string FormatSolved(string entry)
        {
            int i = entry.IndexOf(PuzzleRuntime.LogSep);
            if (i < 0) return entry;

            string name = entry.Substring(0, i);
            string next = entry.Substring(i + 1);

            string line = "<b>" + Tint(name, solvedColor) + "</b>";
            if (!string.IsNullOrEmpty(next))
                line += "\n" + Tint("Berikutnya: " + next, objectiveColor);
            return line;
        }

        static string Tint(string s, Color c)
        {
            return "<color=#" + ColorUtility.ToHtmlStringRGB(c) + ">" + s + "</color>";
        }

        static void Paint(Button b, bool active, Color accent)
        {
            if (b == null) return;
            var img = b.GetComponent<Image>();
            if (img != null)
                img.color = active
                    ? new Color(accent.r * 0.32f, accent.g * 0.32f, accent.b * 0.32f, 1f)
                    : UiKit.BtnCol;
            var t = b.GetComponentInChildren<Text>();
            if (t != null) t.color = active ? accent : new Color(0.7f, 0.68f, 0.64f);
        }

        /// <summary>Tab mana yang sedang terbuka. Dipakai untuk pemeriksaan.</summary>
        public bool ShowingTalk { get { return showingTalk; } }
    }
}
