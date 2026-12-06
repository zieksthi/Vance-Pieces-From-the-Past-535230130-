using System;
using UnityEngine;
using UnityEngine.UI;

namespace Vance.PuzzleToolkit
{
    /// <summary>Bagian yang sama untuk tiga layar penutup: tombol utama dan tombol TUTUP disembunyikan.</summary>
    static class EndingUi
    {
        public static readonly Color Muted = new Color(0.62f, 0.60f, 0.57f);
        static readonly Color DarkText = new Color(0.09f, 0.08f, 0.06f);

        /// <summary>
        /// Layar penutup punya satu tombol utama sendiri. Tombol TUTUP bawaan
        /// disembunyikan supaya pemain tidak bingung memilih di antara dua tombol.
        /// </summary>
        public static void HideClose(RectTransform root)
        {
            if (root == null) return;
            var t = root.Find("Box/Btn_TUTUP");
            if (t != null) t.gameObject.SetActive(false);
        }

        public static Button Primary(RectTransform parent, string label, Action onTap, Vector2 anchor, Vector2 size)
        {
            var b = UiKit.Btn(parent, label, onTap, UiKit.Accent, 28);
            var t = b.GetComponentInChildren<Text>();
            if (t != null) t.color = DarkText;
            UiKit.Place((RectTransform)b.transform, anchor, Vector2.zero, size);
            return b;
        }
    }

    /// <summary>Layar GOOD ENDING / BAD ENDING, berisi teks penutup dan waktu bermain.</summary>
    public class EndingScreen : PuzzleScreen
    {
        readonly bool good;
        readonly string heading, body, note, buttonLabel, unlockNote;
        readonly float seconds;

        /// <param name="note">Kalimat kecil di bawah waktu, mis. batas waktu GOOD ending. Boleh null.</param>
        /// <param name="unlockNote">Pemberitahuan hadiah yang baru terbuka, mis. GALERI. Boleh null.</param>
        public EndingScreen(bool good, string heading, string body, float seconds, string note, string buttonLabel,
                            string unlockNote = null)
            : base(null, null)
        {
            Title = ""; Instruction = ""; Hint = "";
            this.good = good;
            this.heading = string.IsNullOrEmpty(heading) ? (good ? "GOOD ENDING" : "BAD ENDING") : heading;
            this.body = body ?? "";
            this.seconds = seconds;
            this.note = note;
            this.buttonLabel = string.IsNullOrEmpty(buttonLabel) ? "LANJUT" : buttonLabel;
            this.unlockNote = unlockNote;
        }

        public bool IsGood { get { return good; } }

        protected override void BuildContent(RectTransform c)
        {
            EndingUi.HideClose(Root);
            UiKit.Set(c, new Vector2(0.06f, 0.05f), new Vector2(0.94f, 0.95f));

            Color main = good ? UiKit.Accent : LeaderboardView.BadCol;

            var h = UiKit.Label(c, heading, 76, TextAnchor.MiddleCenter, main);
            UiKit.Set(h.rectTransform, new Vector2(0f, 0.76f), new Vector2(1f, 1f));
            if (UiKit.SerifBold != null) h.font = UiKit.SerifBold;
            var sh = h.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.75f);
            sh.effectDistance = new Vector2(3f, -3f);

            var rule = UiKit.Img(c, "Rule", new Color(main.r, main.g, main.b, 0.4f));
            rule.raycastTarget = false;
            UiKit.Set(rule.rectTransform, new Vector2(0.42f, 0.735f), new Vector2(0.58f, 0.742f));

            var b = UiKit.Label(c, body, 30, TextAnchor.UpperCenter, UiKit.TextCol);
            UiKit.Set(b.rectTransform, new Vector2(0.04f, 0.47f), new Vector2(0.96f, 0.70f));

            var tl = UiKit.Label(c, "WAKTU BERMAIN", 22, TextAnchor.MiddleCenter, EndingUi.Muted);
            UiKit.Set(tl.rectTransform, new Vector2(0f, 0.38f), new Vector2(1f, 0.45f));

            var tv = UiKit.Label(c, VanceLeaderboard.FormatTime(seconds), 54, TextAnchor.MiddleCenter, UiKit.TextCol);
            UiKit.Set(tv.rectTransform, new Vector2(0f, 0.25f), new Vector2(1f, 0.38f));

            if (!string.IsNullOrEmpty(note))
            {
                var n = UiKit.Label(c, note, 23, TextAnchor.MiddleCenter, EndingUi.Muted);
                n.fontStyle = FontStyle.Italic;
                UiKit.Set(n.rectTransform, new Vector2(0.05f, 0.175f), new Vector2(0.95f, 0.245f));
            }

            if (!string.IsNullOrEmpty(unlockNote))
            {
                var u = UiKit.Label(c, unlockNote, 25, TextAnchor.MiddleCenter, UiKit.Accent);
                UiKit.Set(u.rectTransform, new Vector2(0.05f, 0.11f), new Vector2(0.95f, 0.175f));
            }

            EndingUi.Primary(c, buttonLabel, Close, new Vector2(0.5f, 0f), new Vector2(300f, 60f));
        }
    }

    /// <summary>Pemain mengetik namanya untuk papan skor. Nama dicatat saat layar ditutup.</summary>
    public class NameEntryScreen : PuzzleScreen
    {
        readonly float seconds;
        readonly bool good;
        readonly string endingLabel;
        InputField input;
        string typed = "";

        public NameEntryScreen(float seconds, bool good, string endingLabel) : base(null, null)
        {
            Title = "PAPAN SKOR"; Instruction = ""; Hint = "";
            this.seconds = seconds;
            this.good = good;
            this.endingLabel = string.IsNullOrEmpty(endingLabel) ? (good ? "GOOD ENDING" : "BAD ENDING") : endingLabel;
        }

        /// <summary>Nama yang sudah dirapikan. Kosong menjadi "PEMAIN".</summary>
        public string EnteredName { get { return VanceLeaderboard.CleanName(typed); } }

        protected override void BuildContent(RectTransform c)
        {
            EndingUi.HideClose(Root);
            UiKit.Set(c, new Vector2(0.06f, 0.05f), new Vector2(0.94f, 0.88f));

            var ask = UiKit.Label(c, "Tulis namamu untuk dicatat di papan skor", 30, TextAnchor.MiddleCenter, UiKit.TextCol);
            UiKit.Set(ask.rectTransform, new Vector2(0f, 0.86f), new Vector2(1f, 1f));

            var tv = UiKit.Label(c, VanceLeaderboard.FormatTime(seconds), 52, TextAnchor.MiddleCenter, UiKit.TextCol);
            UiKit.Set(tv.rectTransform, new Vector2(0f, 0.66f), new Vector2(1f, 0.84f));

            var ev = UiKit.Label(c, endingLabel, 26, TextAnchor.MiddleCenter, good ? LeaderboardView.GoodCol : LeaderboardView.BadCol);
            UiKit.Set(ev.rectTransform, new Vector2(0f, 0.57f), new Vector2(1f, 0.66f));

            BuildField(c);

            var cap = UiKit.Label(c, "Maksimal " + VanceLeaderboard.MaxNameLength + " huruf. Papan skor tersimpan di perangkat ini.",
                                  20, TextAnchor.MiddleCenter, EndingUi.Muted);
            UiKit.Set(cap.rectTransform, new Vector2(0f, 0.25f), new Vector2(1f, 0.32f));

            EndingUi.Primary(c, "SIMPAN", Close, new Vector2(0.5f, 0f), new Vector2(300f, 60f));
        }

        void BuildField(RectTransform c)
        {
            var field = UiKit.Panel(c, "NameField", new Color(0.16f, 0.15f, 0.18f, 1f));
            UiKit.Set(field.rectTransform, new Vector2(0.22f, 0.35f), new Vector2(0.78f, 0.52f));

            var area = UiKit.Rect(field.transform, "TextArea");
            UiKit.Fill(area);
            area.offsetMin = new Vector2(20f, 6f);
            area.offsetMax = new Vector2(-20f, -6f);

            var text = UiKit.Label(area, "", 34, TextAnchor.MiddleCenter, UiKit.TextCol);
            text.resizeTextForBestFit = false;
            text.supportRichText = false;

            var ph = UiKit.Label(area, "Ketuk untuk menulis nama", 28, TextAnchor.MiddleCenter, new Color(0.5f, 0.48f, 0.45f));
            ph.resizeTextForBestFit = false;
            ph.fontStyle = FontStyle.Italic;

            input = field.gameObject.AddComponent<InputField>();
            input.targetGraphic = field;
            input.textComponent = text;
            input.placeholder = ph;
            input.contentType = InputField.ContentType.Standard;
            input.lineType = InputField.LineType.SingleLine;
            input.characterLimit = VanceLeaderboard.MaxNameLength;
            var nav = input.navigation; nav.mode = Navigation.Mode.None; input.navigation = nav;
            input.onValueChanged.AddListener(v => typed = v ?? "");

            // InputField dibuat lewat kode: dinyalakan ulang sekali supaya ia
            // mendaftarkan teks dan placeholder yang baru saja dipasang.
            field.gameObject.SetActive(false);
            field.gameObject.SetActive(true);
        }
    }

    /// <summary>Papan skor yang tampil setelah nama disimpan.</summary>
    public class LeaderboardScreen : PuzzleScreen
    {
        readonly int highlight;
        readonly bool afterFinish;
        readonly string buttonLabel;

        /// <param name="highlight">Posisi catatan pemain (0 = peringkat 1), -1 kalau tidak ada.</param>
        /// <param name="afterFinish">True kalau dibuka tepat setelah tamat.</param>
        public LeaderboardScreen(int highlight, bool afterFinish, string buttonLabel) : base(null, null)
        {
            Title = "PAPAN SKOR"; Instruction = ""; Hint = "";
            this.highlight = highlight;
            this.afterFinish = afterFinish;
            this.buttonLabel = string.IsNullOrEmpty(buttonLabel) ? "SELESAI" : buttonLabel;
        }

        protected override void BuildContent(RectTransform c)
        {
            EndingUi.HideClose(Root);
            UiKit.Set(c, new Vector2(0.04f, 0.04f), new Vector2(0.96f, 0.88f));

            var area = UiKit.Rect(c, "Table");
            UiKit.Set(area, new Vector2(0f, 0.15f), new Vector2(1f, 1f));
            LeaderboardView.Build(area, VanceLeaderboard.Entries, highlight, VanceLeaderboard.ShowRows);

            string info = "";
            if (highlight >= 0)
                info = "Peringkatmu: #" + (highlight + 1) + " dari " + VanceLeaderboard.Count;
            else if (afterFinish)
                info = "Waktumu belum masuk " + VanceLeaderboard.Keep + " besar.";

            if (info.Length > 0)
            {
                var r = UiKit.Label(c, info, 26, TextAnchor.MiddleLeft, UiKit.Accent);
                UiKit.Set(r.rectTransform, new Vector2(0.01f, 0f), new Vector2(0.62f, 0.12f));
            }

            EndingUi.Primary(c, buttonLabel, Close, new Vector2(1f, 0f), new Vector2(300f, 60f));
        }
    }
}
