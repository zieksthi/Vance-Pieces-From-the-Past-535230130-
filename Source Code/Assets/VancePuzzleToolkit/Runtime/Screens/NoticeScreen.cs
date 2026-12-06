using UnityEngine;
using UnityEngine.UI;

namespace Vance.PuzzleToolkit
{
    /// <summary>Layar baca: catatan, surat, petunjuk, dan layar TAMAT.</summary>
    public class NoticeScreen : PuzzleScreen
    {
        readonly string body;
        readonly Sprite image;

        public NoticeScreen(string title, string body, Sprite image) : base(null, null)
        {
            Title = title; Instruction = ""; Hint = "";
            this.body = body ?? "";
            this.image = image;
        }

        protected override void BuildContent(RectTransform c)
        {
            float textX = 0f;
            if (image != null)
            {
                var img = UiKit.Img(c, "Image", Color.white);
                img.sprite = image;
                img.preserveAspect = true;
                UiKit.Set(img.rectTransform, new Vector2(0f, 0f), new Vector2(0.45f, 1f));
                textX = 0.5f;
            }
            var t = UiKit.Label(c, body, 34, TextAnchor.UpperLeft, UiKit.TextCol);
            UiKit.Set(t.rectTransform, new Vector2(textX, 0f), new Vector2(1f, 1f));
        }
    }
}
