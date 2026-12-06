using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Vance.PuzzleToolkit
{
    /// <summary>Helper pembuat UI uGUI lewat kode (tanpa prefab / aset eksternal).</summary>
    public static class UiKit
    {
        static Font font;
        static Sprite circle, rounded, vignette, glow, gradH, gradV, pauseIcon, backIcon;

        public static readonly Color Dim = new Color(0f, 0f, 0f, 0.8f);
        public static readonly Color PanelCol = new Color(0.09f, 0.08f, 0.1f, 0.98f);
        public static readonly Color Accent = new Color(0.88f, 0.7f, 0.3f);
        public static readonly Color BtnCol = new Color(0.22f, 0.2f, 0.25f, 1f);
        public static readonly Color TextCol = new Color(0.93f, 0.9f, 0.85f);
        public static readonly Color Good = new Color(0.4f, 0.85f, 0.45f);
        public static readonly Color Bad = new Color(0.95f, 0.35f, 0.3f);

        /// <summary>
        /// Font untuk SEMUA teks toolkit. Urutannya: font yang Anda pasang sendiri di
        /// PuzzleSettings, lalu font serif bawaan toolkit, lalu font bawaan Unity.
        /// Jadi tanpa mengatur apa pun, seluruh permainan sudah berhuruf serif.
        /// </summary>
        public static Font Font
        {
            get
            {
                if (font == null) font = Resources.Load<Font>(SerifName);
                if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                return font;
            }
            set { if (value != null) font = value; }
        }

        public const string SerifName = "VanceSerif";
        public const string SerifBoldName = "VanceSerifBold";

        static Font serifBold;
        static bool serifBoldLoaded;

        /// <summary>Serif tebal, untuk judul. Null kalau filenya tidak ada.</summary>
        public static Font SerifBold
        {
            get
            {
                if (!serifBoldLoaded)
                {
                    serifBoldLoaded = true;
                    serifBold = Resources.Load<Font>(SerifBoldName);
                }
                return serifBold;
            }
        }

        public static RectTransform Rect(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        public static void Set(RectTransform r, Vector2 min, Vector2 max)
        {
            r.anchorMin = min; r.anchorMax = max;
            r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
        }

        public static void Fill(RectTransform r) { Set(r, Vector2.zero, Vector2.one); }

        /// <summary>Tempatkan di sudut/tepi: pivot = anchor, pos relatif terhadap anchor.</summary>
        public static void Place(RectTransform r, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            r.anchorMin = anchor; r.anchorMax = anchor; r.pivot = anchor;
            r.anchoredPosition = pos; r.sizeDelta = size;
        }

        /// <summary>Ukuran tetap, berpusat di titik anchor (pivot tengah).</summary>
        public static void Mid(RectTransform r, Vector2 anchor, Vector2 size)
        {
            r.anchorMin = anchor; r.anchorMax = anchor; r.pivot = new Vector2(0.5f, 0.5f);
            r.anchoredPosition = Vector2.zero; r.sizeDelta = size;
        }

        /// <summary>Sel grid proporsional di dalam parent (baris 0 = paling atas).</summary>
        public static void Cell(RectTransform r, int col, int row, int cols, int rows, float pad)
        {
            float w = 1f / cols, h = 1f / rows;
            r.anchorMin = new Vector2(col * w, 1f - (row + 1) * h);
            r.anchorMax = new Vector2((col + 1) * w, 1f - row * h);
            r.offsetMin = new Vector2(pad, pad);
            r.offsetMax = new Vector2(-pad, -pad);
        }

        public static Image Img(Transform parent, string name, Color c)
        {
            var r = Rect(parent, name);
            var i = r.gameObject.AddComponent<Image>();
            i.color = c;
            return i;
        }

        public static Image Circle(Transform parent, string name, Color c)
        {
            var i = Img(parent, name, c);
            i.sprite = CircleSprite();
            return i;
        }

        public static Text Label(Transform parent, string text, int size, TextAnchor anchor, Color col)
        {
            var r = Rect(parent, "Text");
            var t = r.gameObject.AddComponent<Text>();
            t.font = Font;
            t.text = text;
            t.fontSize = size;
            t.alignment = anchor;
            t.color = col;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = 10;
            t.resizeTextMaxSize = size;
            t.raycastTarget = false;
            Fill(r);
            return t;
        }

        public static Button Btn(Transform parent, string text, Action onClick, Color col, int size)
        {
            var img = Img(parent, "Btn_" + text, col);
            img.sprite = RoundedSprite();
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 3.2f;
            var b = img.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            var cb = b.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(0.92f, 0.92f, 0.92f, 1f);
            cb.pressedColor = new Color(0.65f, 0.65f, 0.65f, 1f);
            cb.selectedColor = Color.white;
            b.colors = cb;
            var nav = b.navigation; nav.mode = Navigation.Mode.None; b.navigation = nav;
            if (!string.IsNullOrEmpty(text))
            {
                var t = Label(img.transform, text, size, TextAnchor.MiddleCenter, TextCol);
                t.rectTransform.offsetMin = new Vector2(4, 2);
                t.rectTransform.offsetMax = new Vector2(-4, -2);
            }
            b.onClick.AddListener(() =>
            {
                if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
                if (onClick != null) onClick();
            });
            return b;
        }

        public static Slider MakeSlider(Transform parent, float min, float max, bool whole, float value, Action<float> onChange)
        {
            var root = Rect(parent, "Slider");
            var bg = Img(root, "Background", new Color(0.2f, 0.2f, 0.23f, 1f));
            bg.rectTransform.anchorMin = new Vector2(0f, 0.35f);
            bg.rectTransform.anchorMax = new Vector2(1f, 0.65f);
            bg.rectTransform.offsetMin = Vector2.zero; bg.rectTransform.offsetMax = Vector2.zero;

            var fillArea = Rect(root, "Fill Area");
            fillArea.anchorMin = new Vector2(0f, 0.35f); fillArea.anchorMax = new Vector2(1f, 0.65f);
            fillArea.offsetMin = new Vector2(14, 0); fillArea.offsetMax = new Vector2(-14, 0);
            var fill = Img(fillArea, "Fill", Accent);
            fill.rectTransform.anchorMin = Vector2.zero;
            fill.rectTransform.anchorMax = new Vector2(0f, 1f);
            fill.rectTransform.sizeDelta = Vector2.zero;

            var area = Rect(root, "Handle Slide Area");
            area.anchorMin = Vector2.zero; area.anchorMax = Vector2.one;
            area.offsetMin = new Vector2(14, 0); area.offsetMax = new Vector2(-14, 0);
            var handle = Img(area, "Handle", TextCol);
            handle.sprite = CircleSprite();
            handle.rectTransform.anchorMin = Vector2.zero;
            handle.rectTransform.anchorMax = new Vector2(0f, 1f);
            handle.rectTransform.sizeDelta = new Vector2(44, 0);

            var s = root.gameObject.AddComponent<Slider>();
            s.fillRect = fill.rectTransform;
            s.handleRect = handle.rectTransform;
            s.targetGraphic = handle;
            s.direction = Slider.Direction.LeftToRight;
            s.minValue = min; s.maxValue = max;
            s.wholeNumbers = whole;
            s.value = value;
            s.onValueChanged.AddListener(v => { if (onChange != null) onChange(v); });
            return s;
        }

        /// <summary>Pastikan ada EventSystem + input module yang cocok (Input Manager lama atau Input System baru).</summary>
        public static void EnsureEventSystem()
        {
            if (UnityEngine.Object.FindObjectOfType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            var t = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (t != null) go.AddComponent(t); else go.AddComponent<StandaloneInputModule>();
#else
            go.AddComponent<StandaloneInputModule>();
#endif
        }

        // ------------------------------------------------------------------ bentuk
        static Sprite Make(Texture2D tex, Vector4 border)
        {
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height),
                new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
        }

        /// <summary>Kotak bersudut tumpul, dipakai dengan Image.type = Sliced.</summary>
        public static Sprite RoundedSprite()
        {
            if (rounded != null) return rounded;
            const int n = 48, r = 14;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = Mathf.Max(r - x - 0.5f, 0f, x + 0.5f - (n - r));
                    float dy = Mathf.Max(r - y - 0.5f, 0f, y + 0.5f - (n - r));
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    px[y * n + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(r - d + 0.5f));
                }
            tex.SetPixels(px);
            rounded = Make(tex, new Vector4(r, r, r, r));
            return rounded;
        }

        /// <summary>Gelap di tepi, bening di tengah. Beri warna hitam lalu tumpuk di atas latar.</summary>
        public static Sprite VignetteSprite()
        {
            if (vignette != null) return vignette;
            const int n = 96;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float c = (n - 1) * 0.5f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / c;
                    px[y * n + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(Mathf.Pow(d * 0.82f, 2.4f)));
                }
            tex.SetPixels(px);
            vignette = Make(tex, Vector4.zero);
            return vignette;
        }

        /// <summary>Pekat di tengah, memudar ke tepi. Untuk cahaya lembut di belakang judul.</summary>
        public static Sprite GlowSprite()
        {
            if (glow != null) return glow;
            const int n = 96;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float c = (n - 1) * 0.5f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Mathf.Clamp01(Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / c);
                    float a = 1f - d;
                    px[y * n + x] = new Color(1f, 1f, 1f, a * a);
                }
            tex.SetPixels(px);
            glow = Make(tex, Vector4.zero);
            return glow;
        }

        /// <summary>Pekat di tepi kiri (horizontal) atau tepi bawah (vertikal), memudar ke bening.</summary>
        public static Sprite GradientSprite(bool horizontal)
        {
            if (horizontal && gradH != null) return gradH;
            if (!horizontal && gradV != null) return gradV;

            const int n = 128;
            var tex = horizontal ? new Texture2D(n, 4, TextureFormat.RGBA32, false)
                                 : new Texture2D(4, n, TextureFormat.RGBA32, false);
            var px = new Color[n * 4];
            for (int i = 0; i < n; i++)
            {
                float a = Mathf.Clamp01(1f - (float)i / (n - 1f));
                a = a * a;
                for (int j = 0; j < 4; j++)
                    px[horizontal ? j * n + i : i * 4 + j] = new Color(1f, 1f, 1f, a);
            }
            tex.SetPixels(px);
            var s = Make(tex, Vector4.zero);
            if (horizontal) gradH = s; else gradV = s;
            return s;
        }

        /// <summary>Lambang jeda: dua batang tegak.</summary>
        public static Sprite PauseIconSprite()
        {
            if (pauseIcon != null) return pauseIcon;
            const int n = 32;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    bool bar = (x >= 7 && x <= 12) || (x >= 19 && x <= 24);
                    bool inside = y >= 5 && y <= 26;
                    px[y * n + x] = new Color(1f, 1f, 1f, bar && inside ? 1f : 0f);
                }
            tex.SetPixels(px);
            tex.filterMode = FilterMode.Point;
            pauseIcon = Make(tex, Vector4.zero);
            return pauseIcon;
        }

        /// <summary>Tanda panah ke kiri, untuk tombol kembali.</summary>
        public static Sprite BackIconSprite()
        {
            if (backIcon != null) return backIcon;
            const int n = 40;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float mid = (n - 1) * 0.5f;
            const float headEnd = 17f, shaftEnd = 35f, headHalf = 17f, shaftHalf = 5.5f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dy = Mathf.Abs(y - mid);
                    float limit;
                    if (x < headEnd) limit = (x + 0.5f) / headEnd * headHalf;       // mata panah
                    else if (x < shaftEnd) limit = shaftHalf;                        // batang
                    else limit = -1f;
                    px[y * n + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(limit - dy + 0.5f));
                }
            tex.SetPixels(px);
            backIcon = Make(tex, Vector4.zero);
            return backIcon;
        }

        /// <summary>Kotak bersudut tumpul siap pakai.</summary>
        public static Image Panel(Transform parent, string name, Color c)
        {
            var i = Img(parent, name, c);
            i.sprite = RoundedSprite();
            i.type = Image.Type.Sliced;
            i.pixelsPerUnitMultiplier = 2.4f;
            return i;
        }

        /// <summary>Teks panjang yang bisa digeser naik-turun dengan jari.</summary>
        public static Text ScrollText(RectTransform parent, string text, int size, Color col)
        {
            var viewport = Rect(parent, "Viewport");
            Fill(viewport);
            viewport.gameObject.AddComponent<RectMask2D>();
            // Gambar bening supaya usapan jari tertangkap, teks sendiri tidak menangkap sentuhan.
            var catcher = viewport.gameObject.AddComponent<Image>();
            catcher.color = new Color(1f, 1f, 1f, 0f);
            catcher.raycastTarget = true;

            var content = Rect(viewport, "Content");
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = Vector2.zero;

            var v = content.gameObject.AddComponent<VerticalLayoutGroup>();
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            var fit = content.gameObject.AddComponent<ContentSizeFitter>();
            fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var t = Label(content, text, size, TextAnchor.UpperLeft, col);
            t.resizeTextForBestFit = false;
            t.verticalOverflow = VerticalWrapMode.Overflow;

            var sr = parent.gameObject.AddComponent<ScrollRect>();
            sr.viewport = viewport;
            sr.content = content;
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.scrollSensitivity = 26f;
            return t;
        }

        public static Sprite CircleSprite()
        {
            if (circle != null) return circle;
            const int n = 64;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            float c = (n - 1) * 0.5f, r = n * 0.5f - 1f;
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                    float a = Mathf.Clamp01(r - d + 0.5f);
                    px[y * n + x] = new Color(1f, 1f, 1f, a);
                }
            tex.SetPixels(px);
            tex.Apply();
            circle = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
            return circle;
        }

        public static Color Contrast(Color c)
        {
            float l = 0.299f * c.r + 0.587f * c.g + 0.114f * c.b;
            return l > 0.55f ? new Color(0.08f, 0.08f, 0.08f) : new Color(0.96f, 0.96f, 0.96f);
        }
    }
}
