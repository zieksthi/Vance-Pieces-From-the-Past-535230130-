using System;
using UnityEngine;
using UnityEngine.UI;

namespace Vance.PuzzleToolkit
{
    /// <summary>Dasar semua layar puzzle (modal): judul, instruksi, area konten, status, tombol tutup.</summary>
    public abstract class PuzzleScreen
    {
        public string Title, Instruction, Hint;
        /// <summary>Dipanggil setelah layar ditutup (selesai maupun dibatalkan).</summary>
        public Action Closed;

        protected PuzzleRuntime Rt;
        protected string ClueText;
        protected Sprite ClueImage;
        protected RectTransform Root, Content;
        protected Text Status;
        protected bool Done;
        readonly Action onSolved;

        protected PuzzleScreen(PuzzleDefinition def, Action onSolved)
        {
            if (def != null)
            {
                Title = def.title; Instruction = def.instruction; Hint = def.hint;
                ClueText = def.clueText; ClueImage = def.clueImage;
            }
            this.onSolved = onSolved;
        }

        public GameObject RootObject { get { return Root != null ? Root.gameObject : null; } }

        public void Build(RectTransform parent, PuzzleRuntime rt)
        {
            Rt = rt;
            var dim = UiKit.Img(parent, "PuzzleScreen", UiKit.Dim);
            UiKit.Fill(dim.rectTransform);
            Root = dim.rectTransform;

            var box = UiKit.Img(Root, "Box", UiKit.PanelCol);
            UiKit.Set(box.rectTransform, new Vector2(0.06f, 0.05f), new Vector2(0.94f, 0.95f));

            var t = UiKit.Label(box.transform, Title ?? "", 40, TextAnchor.MiddleCenter, UiKit.Accent);
            UiKit.Set(t.rectTransform, new Vector2(0.14f, 0.89f), new Vector2(0.86f, 0.99f));

            var ins = UiKit.Label(box.transform, Instruction ?? "", 26, TextAnchor.UpperCenter, UiKit.TextCol);
            UiKit.Set(ins.rectTransform, new Vector2(0.08f, 0.76f), new Vector2(0.92f, 0.89f));

            Content = UiKit.Rect(box.transform, "Content");
            UiKit.Set(Content, new Vector2(0.06f, 0.15f), new Vector2(0.94f, 0.76f));

            Status = UiKit.Label(box.transform, Hint ?? "", 24, TextAnchor.MiddleCenter, new Color(0.7f, 0.68f, 0.64f));
            UiKit.Set(Status.rectTransform, new Vector2(0.08f, 0.02f), new Vector2(0.92f, 0.14f));

            var close = UiKit.Btn(box.transform, "TUTUP", Close, UiKit.BtnCol, 24);
            UiKit.Place((RectTransform)close.transform, new Vector2(1f, 1f), new Vector2(-14f, -14f), new Vector2(130f, 52f));

            if (!string.IsNullOrEmpty(ClueText) || ClueImage != null)
            {
                var clue = UiKit.Btn(box.transform, "PETUNJUK", ShowClue, UiKit.BtnCol, 22);
                UiKit.Place((RectTransform)clue.transform, new Vector2(0f, 1f), new Vector2(14f, -14f), new Vector2(150f, 52f));
            }

            BuildContent(Content);
        }

        protected abstract void BuildContent(RectTransform content);

        public void Close()
        {
            if (Rt != null) Rt.CloseScreen(this);
        }

        public void RaiseClosed()
        {
            var c = Closed; Closed = null;
            if (c != null) c();
        }

        /// <summary>Tampilkan catatan petunjuk tanpa menutup puzzle.</summary>
        void ShowClue()
        {
            if (clueOpen != null) return;
            var dim = UiKit.Img(Root, "CluePopup", new Color(0f, 0f, 0f, 0.86f));
            UiKit.Fill(dim.rectTransform);
            clueOpen = dim.gameObject;

            var box = UiKit.Img(dim.transform, "Box", UiKit.PanelCol);
            UiKit.Set(box.rectTransform, new Vector2(0.12f, 0.12f), new Vector2(0.88f, 0.88f));

            var t = UiKit.Label(box.transform, "PETUNJUK", 36, TextAnchor.MiddleCenter, UiKit.Accent);
            UiKit.Set(t.rectTransform, new Vector2(0.05f, 0.86f), new Vector2(0.95f, 0.98f));

            float x = 0.06f;
            if (ClueImage != null)
            {
                var img = UiKit.Img(box.transform, "Clue", Color.white);
                img.sprite = ClueImage;
                img.preserveAspect = true;
                UiKit.Set(img.rectTransform, new Vector2(0.06f, 0.20f), new Vector2(0.45f, 0.84f));
                x = 0.50f;
            }
            var body = UiKit.Label(box.transform, ClueText ?? "", 28, TextAnchor.UpperLeft, UiKit.TextCol);
            UiKit.Set(body.rectTransform, new Vector2(x, 0.20f), new Vector2(0.94f, 0.84f));

            var ok = UiKit.Btn(box.transform, "TUTUP PETUNJUK", CloseClue, UiKit.BtnCol, 24);
            UiKit.Place((RectTransform)ok.transform, new Vector2(0.5f, 0f), new Vector2(0f, 18f), new Vector2(320f, 56f));
        }

        GameObject clueOpen;

        void CloseClue()
        {
            if (clueOpen == null) return;
            UnityEngine.Object.Destroy(clueOpen);
            clueOpen = null;
        }

        protected void SetStatus(string text, Color c)
        {
            if (Status == null) return;
            Status.text = text; Status.color = c;
        }

        protected void Wrong(string msg)
        {
            Rt.PlaySfx(Sfx.Wrong);
            SetStatus(msg, UiKit.Bad);
        }

        protected void Solve()
        {
            if (Done) return;
            Done = true;
            SetStatus("BENAR!", UiKit.Good);
            Rt.PlaySfx(Sfx.Success);
            Rt.Delay(0.8f, () =>
            {
                Rt.CloseScreen(this);
                if (onSolved != null) onSolved();
            });
        }
    }
}
