using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Vance.PuzzleToolkit
{
    /// <summary>
    /// Menu Utama, Tentang, Pengaturan, dan Jeda - sesuai modul pada proposal.
    /// Semua tampilan dibuat lewat kode, tidak perlu menyusun UI manual.
    ///
    /// Pasang di objek kosong bernama "GameMenu" (satu per scene).
    /// Saat Play, Menu Utama muncul lebih dulu; permainan baru mulai setelah
    /// pemain menekan MULAI BARU atau LANJUTKAN.
    /// </summary>
    [AddComponentMenu("Vance Puzzle/Game Menu UI")]
    public class GameMenuUI : MonoBehaviour
    {
        [Header("Alur")]
        [Tooltip("Tampilkan Menu Utama saat scene dimulai")]
        public bool startWithMainMenu = true;
        [Tooltip("Tampilkan tombol KELUAR di Menu Utama (tidak berfungsi di Editor)")]
        public bool showQuitButton = false;
        [Tooltip("Tombol jeda di pojok kanan atas saat bermain")]
        public bool showPauseButton = true;

        [Header("Tampilan Menu Utama")]
        [Tooltip("Gambar latar menu, harus gambar yang bisa disambung (seamless). Kosongkan untuk latar polos gelap.")]
        public Texture backgroundTexture;
        [Tooltip("Seberapa gelap gambar latar. 1 = terang apa adanya.")]
        [Range(0.15f, 1f)] public float backgroundBrightness = 0.65f;
        [Tooltip("Berapa kali gambar diulang dari atas ke bawah layar")]
        [Range(1f, 6f)] public float backgroundTiling = 2.4f;
        [Tooltip("Kecepatan geser latar ke kanan. 0 = diam.")]
        [Range(-0.3f, 0.3f)] public float backgroundScroll = 0.035f;
        [Tooltip("Teks kecil di pojok kiri bawah menu. Kosongkan kalau tidak perlu.")]
        public string footerText = "";

        [Tooltip("Judul dan tombol muncul bergantian saat Menu Utama terbuka")]
        public bool menuIntro = true;

        [Header("Judul di Menu Utama")]
        [Tooltip("Font khusus judul. Kosong = memakai serif tebal bawaan toolkit.")]
        public Font titleFont;
        [Tooltip("Jarak antar huruf judul. 0 = rapat biasa, 1 = paling renggang.")]
        [Range(0f, 1f)] public float titleLetterSpacing = 0.8f;
        [Tooltip("Bayangan dan garis tepi tipis, supaya judul tetap terbaca di atas gambar latar")]
        public bool titleShadow = true;

        [Header("Menu Tentang")]
        [Tooltip("Judul di bagian atas halaman")]
        public string aboutTitle = "About";
        [Tooltip("Isi utama halaman TENTANG. Kalau dikosongkan, teks diambil dari aset PuzzleSettings.")]
        [TextArea(6, 20)]
        public string aboutText = "";
        [Tooltip("Baris nama di kiri bawah: pengembang dan dosen pembimbing. Satu baris satu orang.")]
        [TextArea(3, 8)]
        public string aboutCredits =
            "Developer : Nama\n" +
            "Dosen Pembimbing 1 : Nama + Gelar\n" +
            "Dosen Pembimbing 2 : Nama + Gelar";
        [Tooltip("Logo di kanan bawah halaman TENTANG. Kosongkan kalau tidak perlu.")]
        public Sprite aboutLogo;
        [Tooltip("Logo kedua di kanan bawah, mis. logo FTI UNTAR. Diletakkan di sebelah " +
                 "kiri logo pertama. Kosongkan kalau cukup satu.")]
        public Sprite aboutLogo2;
        [Tooltip("Besar logo, sebagai bagian dari tinggi layar")]
        [Range(0.12f, 0.45f)] public float aboutLogoSize = 0.26f;

        [Header("Papan Skor")]
        [Tooltip("Tombol PAPAN SKOR di Menu Utama")]
        public bool showLeaderboardButton = true;
        [Tooltip("Tombol HAPUS SEMUA di halaman PAPAN SKOR (perlu dua ketukan). " +
                 "Bawaannya mati supaya pengunjung pameran tidak bisa menghapus papan skor.")]
        public bool allowLeaderboardReset = false;

        [Header("Galeri")]
        [Tooltip("Tombol GALERI di Menu Utama. Hanya muncul kalau galeri di PuzzleSettings berisi gambar.")]
        public bool showGalleryButton = true;

        [Header("Musik (nama lagu di Music Player)")]
        public string menuTrack = "menu";
        public string gameTrack = "mansion";

        PuzzleRuntime rt;
        Canvas canvas;
        GameObject pauseButtonRoot;
        RectTransform mainPanel, settingsPanel, aboutPanel, pausePanel, confirmPanel, leaderboardPanel;
        RectTransform leaderboardArea;
        Text resetLabel;
        bool resetArmed;
        Coroutine resetRoutine;

        // Galeri
        RectTransform galleryPanel, galleryGrid, galleryFooter, viewerPanel;
        Image viewerImage;
        Text viewerTitle, viewerCaption, viewerCount;
        Button galleryButton;
        int galleryPage, viewerIndex;
        const int GalleryCols = 4, GalleryRows = 2;
        RectTransform titleRect, buttonsRect, footerRect;
        Image spine;
        Coroutine introRoutine;
        readonly System.Collections.Generic.List<CanvasGroup> buttonGroups =
            new System.Collections.Generic.List<CanvasGroup>();
        Button continueButton;
        bool paused, started;

        RawImage bgRaw;
        RectTransform bgRect;
        float bgOffset;

        static readonly Color Ink = new Color(0.045f, 0.045f, 0.055f);
        static readonly Color Muted = new Color(0.62f, 0.60f, 0.57f);

        // ------------------------------------------------------------------
        void Awake()
        {
            rt = FindObjectOfType<PuzzleRuntime>();
            if (rt != null)
            {
                if (startWithMainMenu) rt.startMode = StartMode.Manual;
                rt.ReturnToMenu += BackToMainMenu;   // dipanggil setelah layar TAMAT ditutup
            }
            UiKit.EnsureEventSystem();
            Build();
        }

        void Start()
        {
            if (startWithMainMenu) ShowMainMenu();
            else { started = true; CloseMenus(); }
        }

        void OnDestroy()
        {
            if (rt != null) rt.ReturnToMenu -= BackToMainMenu;
        }

        void Update()
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                // Tombol kembali di Android juga terbaca sebagai Escape. Saat
                // konfirmasi keluar terbuka, tombol itu harus membatalkan.
                if (viewerPanel != null && viewerPanel.gameObject.activeSelf) CloseViewer();
                else if (galleryPanel != null && galleryPanel.gameObject.activeSelf) CloseGallery();
                else if (leaderboardPanel != null && leaderboardPanel.gameObject.activeSelf) CloseLeaderboard();
                else if (confirmPanel != null && confirmPanel.gameObject.activeSelf) CancelQuit();
                else if (paused) Resume();
                else if (!mainPanel.gameObject.activeSelf && rt != null && !rt.IsBusy) Pause();
            }
#endif
            // Latar bergerak pelan ke kanan selama Menu Utama terbuka
            if (bgRaw != null && mainPanel != null && mainPanel.gameObject.activeSelf)
            {
                bgOffset += backgroundScroll * Time.unscaledDeltaTime;
                if (bgOffset > 1f) bgOffset -= 1f;
                else if (bgOffset < -1f) bgOffset += 1f;
                ApplyBackgroundUv();
            }

            if (pauseButtonRoot == null) return;

            // Tombol jeda hanya muncul saat benar-benar sedang bermain:
            // tidak saat menu terbuka, tidak saat dialog / layar puzzle sedang tampil.
            bool menuShowing = canvas != null && canvas.gameObject.activeSelf;
            bool busy = rt != null && rt.IsBusy;
            bool visible = showPauseButton && started && !paused && !menuShowing && !busy;
            if (pauseButtonRoot.activeSelf != visible) pauseButtonRoot.SetActive(visible);
        }

        // ------------------------------------------------------------------ alur
        public void ShowMainMenu()
        {
            paused = false;
            Time.timeScale = 1f;
            if (rt != null) rt.MenuOpen = true;
            Show(mainPanel);
            PlayIntro();
            if (continueButton != null)
            {
                bool has = rt != null && rt.HasSave;
                continueButton.interactable = has;
                var t = continueButton.GetComponentInChildren<Text>();
                if (t != null) t.color = has ? UiKit.TextCol : new Color(0.45f, 0.43f, 0.41f);
            }
            RefreshGalleryButton();
            PlayTrack(menuTrack);
        }

        // ------------------------------------------------------------------ intro
        /// <summary>
        /// Judul, garis tegak, lalu tombol-tombol muncul bergantian. Gerakannya pendek
        /// dan cuma sekali di awal, bukan animasi berulang yang nanti menjengkelkan
        /// buat pemain yang sering bolak-balik ke menu.
        /// </summary>
        void PlayIntro()
        {
            if (introRoutine != null) { StopCoroutine(introRoutine); introRoutine = null; }
            if (!menuIntro || !isActiveAndEnabled) { ResetIntro(); return; }
            introRoutine = StartCoroutine(IntroRoutine());
        }

        /// <summary>Kembalikan semuanya ke keadaan terlihat penuh.</summary>
        void ResetIntro()
        {
            SetGroup(titleRect, 1f, 0f);
            SetGroup(buttonsRect, 1f, 0f);
            SetGroup(footerRect, 1f, 0f);
            if (spine != null) spine.rectTransform.localScale = Vector3.one;
            foreach (var g in buttonGroups)
                if (g != null) { g.alpha = 1f; g.blocksRaycasts = true; }
        }

        IEnumerator IntroRoutine()
        {
            // Mulai dari keadaan tersembunyi dan sedikit bergeser ke kiri.
            SetGroup(titleRect, 0f, -46f);
            SetGroup(buttonsRect, 0f, -28f);
            SetGroup(footerRect, 0f, 0f);
            foreach (var g in buttonGroups)
                if (g != null) { g.alpha = 0f; g.blocksRaycasts = false; }
            if (spine != null) spine.rectTransform.localScale = new Vector3(1f, 0f, 1f);

            yield return Slide(titleRect, 0.45f, -46f);

            // Garis tegak "ditarik" dari atas ke bawah.
            if (spine != null)
            {
                float t = 0f;
                while (t < 1f)
                {
                    t += Time.unscaledDeltaTime / 0.35f;
                    spine.rectTransform.localScale = new Vector3(1f, Mathf.SmoothStep(0f, 1f, t), 1f);
                    yield return null;
                }
                spine.rectTransform.localScale = Vector3.one;
            }

            StartCoroutine(Slide(buttonsRect, 0.3f, -28f));

            // Tombol menyala satu per satu dari atas.
            foreach (var g in buttonGroups)
            {
                if (g == null) continue;
                StartCoroutine(FadeGroup(g, 0.28f));
                float w = 0f;
                while (w < 0.07f) { w += Time.unscaledDeltaTime; yield return null; }
            }

            yield return Slide(footerRect, 0.3f, 0f);
            introRoutine = null;
        }

        IEnumerator Slide(RectTransform r, float seconds, float fromX)
        {
            if (r == null) yield break;
            var g = GroupOf(r);
            float t = 0f;
            while (t < 1f)
            {
                t += Time.unscaledDeltaTime / Mathf.Max(0.05f, seconds);
                float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));
                if (g != null) g.alpha = k;
                r.anchoredPosition = new Vector2(Mathf.Lerp(fromX, 0f, k), r.anchoredPosition.y);
                yield return null;
            }
            if (g != null) g.alpha = 1f;
            r.anchoredPosition = new Vector2(0f, r.anchoredPosition.y);
        }

        static IEnumerator FadeGroup(CanvasGroup g, float seconds)
        {
            g.blocksRaycasts = true;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.unscaledDeltaTime / Mathf.Max(0.05f, seconds);
                g.alpha = Mathf.Clamp01(t);
                yield return null;
            }
            g.alpha = 1f;
        }

        static CanvasGroup GroupOf(RectTransform r)
        {
            if (r == null) return null;
            var g = r.GetComponent<CanvasGroup>();
            return g != null ? g : r.gameObject.AddComponent<CanvasGroup>();
        }

        static void SetGroup(RectTransform r, float alpha, float x)
        {
            if (r == null) return;
            var g = GroupOf(r);
            if (g != null) g.alpha = alpha;
            r.anchoredPosition = new Vector2(x, r.anchoredPosition.y);
        }

        public void NewGame()
        {
            if (rt != null) { rt.MenuOpen = false; rt.NewGame(); }
            StartPlaying();
        }

        public void ContinueGame()
        {
            if (rt != null) { rt.MenuOpen = false; rt.ContinueGame(); }
            StartPlaying();
        }

        void StartPlaying()
        {
            started = true;
            CloseMenus();
            PlayTrack(gameTrack);
        }

        public void Pause()
        {
            if (paused) return;
            paused = true;
            if (rt != null) rt.MenuOpen = true;
            Show(pausePanel);
            Time.timeScale = 0f;
        }

        public void Resume()
        {
            paused = false;
            Time.timeScale = 1f;
            if (rt != null) rt.MenuOpen = false;
            CloseMenus();
        }

        public void BackToMainMenu()
        {
            Time.timeScale = 1f;
            // Disimpan dulu: scene dimuat ulang setelah ini, dan apa pun yang belum
            // tersimpan akan hilang tanpa pemain pernah diberi tahu.
            if (rt != null && rt.IsPlaying && rt.autoSave) rt.SaveProgress();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        /// <summary>
        /// Tombol KELUAR tidak langsung menutup permainan. Keluar itu tidak bisa
        /// dibatalkan, jadi satu ketukan yang tidak sengaja di HP tidak boleh
        /// langsung membuang permainan yang sedang berjalan.
        /// </summary>
        public void AskQuit()
        {
            backTo = paused ? pausePanel : mainPanel;
            Show(confirmPanel);
        }

        void CancelQuit()
        {
            Show(backTo != null ? backTo : mainPanel);
        }

        public void Quit()
        {
            // Simpan dulu kalau sedang bermain: setelah ini aplikasi benar-benar tertutup.
            if (rt != null && rt.IsPlaying && rt.autoSave) rt.SaveProgress();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        void PlayTrack(string n)
        {
            if (MusicPlayer.I != null && !string.IsNullOrEmpty(n)) MusicPlayer.I.Play(n);
        }

        void Show(RectTransform panel)
        {
            mainPanel.gameObject.SetActive(panel == mainPanel);
            settingsPanel.gameObject.SetActive(panel == settingsPanel);
            aboutPanel.gameObject.SetActive(panel == aboutPanel);
            pausePanel.gameObject.SetActive(panel == pausePanel);
            confirmPanel.gameObject.SetActive(panel == confirmPanel);
            leaderboardPanel.gameObject.SetActive(panel == leaderboardPanel);
            galleryPanel.gameObject.SetActive(panel == galleryPanel);
            canvas.gameObject.SetActive(panel != null);
        }

        void CloseMenus()
        {
            Show(null);
            canvas.gameObject.SetActive(false);
            if (rt != null) rt.MenuOpen = false;
        }

        /// <summary>Tombol PENGATURAN tahu harus kembali ke mana.</summary>
        void OpenSettings()
        {
            backTo = paused ? pausePanel : mainPanel;
            Show(settingsPanel);
        }

        void OpenAbout()
        {
            backTo = paused ? pausePanel : mainPanel;
            Show(aboutPanel);
        }

        RectTransform backTo;

        void CloseSettings()
        {
            VanceAudio.Save();
            VanceSettings.Save();
            Show(backTo != null ? backTo : mainPanel);
        }

        void CloseAbout() { Show(backTo != null ? backTo : mainPanel); }

        /// <summary>Halaman PAPAN SKOR, isinya dibaca ulang setiap kali dibuka.</summary>
        public void OpenLeaderboard()
        {
            backTo = paused ? pausePanel : mainPanel;
            DisarmReset();
            RefreshLeaderboard();
            Show(leaderboardPanel);
        }

        void CloseLeaderboard()
        {
            DisarmReset();
            Show(backTo != null ? backTo : mainPanel);
        }

        void RefreshLeaderboard()
        {
            if (leaderboardArea == null) return;
            for (int i = leaderboardArea.childCount - 1; i >= 0; i--)
                Destroy(leaderboardArea.GetChild(i).gameObject);
            LeaderboardView.Build(leaderboardArea, VanceLeaderboard.Entries, -1, VanceLeaderboard.ShowRows);
        }

        /// <summary>
        /// Hapus papan skor dengan dua ketukan. Ketukan pertama hanya meminta
        /// konfirmasi, dan permintaan itu batal sendiri setelah beberapa detik.
        /// </summary>
        void TapReset()
        {
            if (!resetArmed)
            {
                resetArmed = true;
                if (resetLabel != null) resetLabel.text = "KETUK LAGI UNTUK HAPUS";
                if (resetRoutine != null) StopCoroutine(resetRoutine);
                resetRoutine = StartCoroutine(DisarmLater(3f));
                return;
            }
            VanceLeaderboard.Clear();
            DisarmReset();
            RefreshLeaderboard();
        }

        IEnumerator DisarmLater(float seconds)
        {
            yield return new WaitForSecondsRealtime(seconds);
            resetRoutine = null;
            DisarmReset();
        }

        void DisarmReset()
        {
            resetArmed = false;
            if (resetRoutine != null) { StopCoroutine(resetRoutine); resetRoutine = null; }
            if (resetLabel != null) resetLabel.text = "HAPUS SEMUA";
        }

        // ------------------------------------------------------------------ UI
        void Build()
        {
            canvas = MakeCanvas("MenuCanvas", 700);   // di atas HUD (500) dan kontrol sentuh (300)
            var root = (RectTransform)canvas.transform;

            mainPanel = BuildMain(root);
            settingsPanel = BuildSettings(root);
            aboutPanel = BuildAbout(root);
            pausePanel = BuildPause(root);
            confirmPanel = BuildConfirmQuit(root);
            leaderboardPanel = BuildLeaderboard(root);
            galleryPanel = BuildGallery(root);
            Show(null);

            BuildPauseButton();
        }

        Canvas MakeCanvas(string name, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            var c = go.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = order;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 1f;
            go.AddComponent<GraphicRaycaster>();
            return c;
        }

        PuzzleSettings S
        {
            get { return rt != null && rt.settings != null ? rt.settings : null; }
        }

        // ------------------------------------------------------------------ tombol jeda
        /// <summary>Tombol bundar berlambang jeda di pojok kanan atas, pada canvas sendiri.</summary>
        void BuildPauseButton()
        {
            var c = MakeCanvas("PauseButtonCanvas", 600);
            pauseButtonRoot = c.gameObject;
            var root = (RectTransform)c.transform;

            var b = UiKit.Btn(root, "", Pause, new Color(0.08f, 0.08f, 0.1f, 0.78f), 0);
            var img = b.GetComponent<Image>();
            img.sprite = UiKit.CircleSprite();
            img.type = Image.Type.Simple;
            UiKit.Place((RectTransform)b.transform, new Vector2(1f, 1f), new Vector2(-20f, -20f), new Vector2(76f, 76f));

            var ring = UiKit.Circle(b.transform, "Ring", new Color(0.88f, 0.7f, 0.3f, 0.28f));
            ring.raycastTarget = false;
            UiKit.Set(ring.rectTransform, new Vector2(0.06f, 0.06f), new Vector2(0.94f, 0.94f));

            var inner = UiKit.Circle(b.transform, "Inner", new Color(0.08f, 0.08f, 0.1f, 0.95f));
            inner.raycastTarget = false;
            UiKit.Set(inner.rectTransform, new Vector2(0.11f, 0.11f), new Vector2(0.89f, 0.89f));

            var icon = UiKit.Img(b.transform, "Icon", UiKit.TextCol);
            icon.sprite = UiKit.PauseIconSprite();
            icon.raycastTarget = false;
            UiKit.Set(icon.rectTransform, new Vector2(0.32f, 0.3f), new Vector2(0.68f, 0.7f));

            pauseButtonRoot.SetActive(false);
        }

        /// <summary>
        /// Menghitung potongan tekstur yang ditampilkan, supaya gambar mengulang
        /// tanpa gepeng pada layar apa pun. Nilai x negatif membuatnya bergeser ke kanan.
        /// </summary>
        void ApplyBackgroundUv()
        {
            if (bgRaw == null || bgRect == null || backgroundTexture == null) return;

            float rw = bgRect.rect.width, rh = bgRect.rect.height;
            if (rw < 1f || rh < 1f) { rw = 1280f; rh = 720f; }

            float tw = Mathf.Max(1, backgroundTexture.width);
            float th = Mathf.Max(1, backgroundTexture.height);

            float high = Mathf.Max(0.5f, backgroundTiling);
            float wide = high * (rw / rh) * (th / tw);
            bgRaw.uvRect = new Rect(-bgOffset, 0f, wide, high);
        }

        // ------------------------------------------------------------------ menu utama
        RectTransform BuildMain(RectTransform root)
        {
            // Alpha dipaksa 1 supaya scene 3D di belakangnya tidak menembus sama sekali.
            var p = UiKit.Img(root, "MainMenu", new Color(Ink.r, Ink.g, Ink.b, 1f)).rectTransform;
            UiKit.Fill(p);

            if (backgroundTexture != null)
            {
                float k = backgroundBrightness;
                backgroundTexture.wrapMode = TextureWrapMode.Repeat;

                bgRect = UiKit.Rect(p, "Background");
                UiKit.Fill(bgRect);
                bgRaw = bgRect.gameObject.AddComponent<RawImage>();
                bgRaw.texture = backgroundTexture;
                bgRaw.color = new Color(k, k, k, 1f);
                bgRaw.raycastTarget = false;
                ApplyBackgroundUv();

                // Cahaya hangat dari kanan atas, meniru sorotan jendela
                var beam = UiKit.Img(p, "Beam", new Color(0.62f, 0.46f, 0.20f, 0.30f));
                beam.sprite = UiKit.GlowSprite();
                beam.raycastTarget = false;
                UiKit.Set(beam.rectTransform, new Vector2(0.52f, 0.18f), new Vector2(1.18f, 1.35f));
            }

            // Lapisan gelap dari tepi kiri supaya judul dan tombol tetap terbaca
            var scrim = UiKit.Img(p, "Scrim", new Color(Ink.r, Ink.g, Ink.b, backgroundTexture != null ? 0.97f : 0.6f));
            scrim.sprite = UiKit.GradientSprite(true);
            scrim.raycastTarget = false;
            UiKit.Set(scrim.rectTransform, Vector2.zero, new Vector2(0.70f, 1f));

            if (backgroundTexture == null)
            {
                // Tanpa gambar latar: cahaya hangat samar di belakang judul agar tidak hitam rata
                var gl = UiKit.Img(p, "Glow", new Color(0.55f, 0.40f, 0.16f, 0.16f));
                gl.sprite = UiKit.GlowSprite();
                gl.raycastTarget = false;
                UiKit.Set(gl.rectTransform, new Vector2(-0.25f, 0.10f), new Vector2(0.72f, 1.3f));
            }

            var vig = UiKit.Img(p, "Vignette", new Color(0f, 0f, 0f, 0.7f));
            vig.sprite = UiKit.VignetteSprite();
            vig.raycastTarget = false;
            UiKit.Fill(vig.rectTransform);

            // ---- kolom kiri
            var side = UiKit.Rect(p, "Side");
            UiKit.Set(side, new Vector2(0.07f, 0.08f), new Vector2(0.50f, 0.92f));

            string title = S != null ? S.gameTitle : "VANCE";
            string sub = S != null ? S.gameSubtitle : "Pieces From the Past";

            // Huruf awal judul, sangat samar dan sangat besar, di belakang semuanya.
            // Memberi kedalaman pada kolom kiri tanpa menambah satu gambar pun.
            if (!string.IsNullOrEmpty(title))
            {
                var ghost = UiKit.Label(side, title.Substring(0, 1).ToUpperInvariant(), 300,
                                        TextAnchor.MiddleCenter, new Color(0.88f, 0.7f, 0.3f, 0.055f));
                if (UiKit.SerifBold != null) ghost.font = UiKit.SerifBold;
                // Dibatasi di belakang judul saja. Kalau dibiarkan turun sampai ke
                // daftar tombol, hurufnya mengganggu bacaan walau sudah sangat samar.
                UiKit.Set(ghost.rectTransform, new Vector2(-0.14f, 0.60f), new Vector2(0.58f, 1.06f));
            }

            // Garis tegak tipis sepanjang kolom: judul dan tombol jadi terbaca
            // sebagai satu susunan, bukan dua kelompok yang kebetulan berdekatan.
            spine = UiKit.Img(side, "Spine", new Color(0.88f, 0.7f, 0.3f, 0.32f));
            spine.raycastTarget = false;
            var sp = spine.rectTransform;
            sp.anchorMin = new Vector2(0f, 0.08f);
            sp.anchorMax = new Vector2(0f, 0.97f);
            sp.pivot = new Vector2(0f, 1f);          // tumbuh dari atas ke bawah
            sp.offsetMin = new Vector2(-18f, 0f);
            sp.offsetMax = new Vector2(-16f, 0f);

            // ---- blok judul, dianimasikan sebagai satu kesatuan
            var titleBlock = UiKit.Rect(side, "TitleBlock");
            UiKit.Set(titleBlock, new Vector2(0f, 0.66f), new Vector2(1f, 1f));

            // Garis aksen tipis di atas judul. Ukurannya tetap dalam piksel, jadi tidak ikut melar.
            var mark = UiKit.Img(titleBlock, "Mark", UiKit.Accent);
            UiKit.Place(mark.rectTransform, new Vector2(0f, 0.87f), new Vector2(5f, 0f), new Vector2(44f, 3f));

            var t = UiKit.Label(titleBlock, Spaced(title, titleLetterSpacing), 84, TextAnchor.MiddleLeft, UiKit.Accent);
            UiKit.Set(t.rectTransform, new Vector2(0f, 0.35f), new Vector2(1f, 0.84f));
            StyleTitle(t);

            // Subjudul dirapatkan setengahnya: teks kecil yang serenggang judul
            // jadi susah dibaca, apalagi di layar HP.
            var st = UiKit.Label(titleBlock, Spaced(sub, titleLetterSpacing * 0.5f), 27, TextAnchor.UpperLeft, Muted);
            UiKit.Set(st.rectTransform, new Vector2(0.007f, 0.10f), new Vector2(1f, 0.31f));
            st.fontStyle = FontStyle.Italic;

            var rule = UiKit.Img(titleBlock, "Rule", new Color(0.88f, 0.7f, 0.3f, 0.3f));
            UiKit.Place(rule.rectTransform, new Vector2(0f, 0.03f), new Vector2(5f, 0f), new Vector2(215f, 2f));

            // ---- tombol: tinggi tetap, jadi jumlahnya tidak mengubah ukuran tombol
            bool withGallery = HasGallery;
            int count = 4 + (showLeaderboardButton ? 1 : 0) + (withGallery ? 1 : 0) + (showQuitButton ? 1 : 0);

            // Makin banyak tombol, makin rapat, supaya deretnya tidak menabrak teks
            // pojok bawah. Lima tombol tetap setinggi semula.
            float btnGap = count >= 6 ? 8f : 11f;
            float btnHeight = Mathf.Min(58f, (360f - (count - 1) * btnGap) / count);

            var col = UiKit.Rect(side, "Buttons");
            col.anchorMin = new Vector2(0f, 0.60f);
            col.anchorMax = new Vector2(0.90f, 0.60f);
            col.pivot = new Vector2(0f, 1f);
            col.sizeDelta = new Vector2(0f, count * btnHeight + (count - 1) * btnGap);
            col.anchoredPosition = Vector2.zero;

            var v = col.gameObject.AddComponent<VerticalLayoutGroup>();
            v.spacing = btnGap;
            v.childAlignment = TextAnchor.UpperLeft;
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;

            MenuButton(col, "MULAI BARU", NewGame, true, btnHeight);
            continueButton = MenuButton(col, "LANJUTKAN", ContinueGame, false, btnHeight);
            if (showLeaderboardButton) MenuButton(col, "PAPAN SKOR", OpenLeaderboard, false, btnHeight);
            if (withGallery) galleryButton = MenuButton(col, "GALERI", OpenGallery, false, btnHeight);
            MenuButton(col, "PENGATURAN", OpenSettings, false, btnHeight);
            MenuButton(col, "TENTANG", OpenAbout, false, btnHeight);
            if (showQuitButton) MenuButton(col, "KELUAR", AskQuit, false, btnHeight);

            // Tiap tombol diberi CanvasGroup sendiri supaya bisa menyala bergantian.
            // Posisinya tidak diutak-atik, karena itu urusan VerticalLayoutGroup.
            buttonGroups.Clear();
            foreach (Transform child in col)
                buttonGroups.Add(GroupOf((RectTransform)child));

            if (!string.IsNullOrEmpty(footerText))
            {
                var f = UiKit.Label(p, footerText, 19, TextAnchor.LowerLeft, new Color(0.42f, 0.40f, 0.38f));
                UiKit.Set(f.rectTransform, new Vector2(0.07f, 0.015f), new Vector2(0.6f, 0.06f));
                footerRect = f.rectTransform;
            }

            titleRect = titleBlock;
            buttonsRect = col;
            return p;
        }

        /// <summary>
        /// Beri jarak antar huruf dengan menyisipkan spasi tipis. uGUI tidak punya
        /// pengaturan jarak huruf, padahal justru jarak renggang itulah yang membuat
        /// judul terasa seperti judul film, bukan sekadar tulisan besar. Spasi antar
        /// kata digandakan supaya batas katanya tetap terbaca.
        /// </summary>
        static string Spaced(string s, float amount)
        {
            if (string.IsNullOrEmpty(s) || amount < 0.05f) return s;

            // U+2009 spasi tipis, U+200A spasi rambut.
            string gap = amount >= 0.75f ? " " : " ";
            var sb = new System.Text.StringBuilder(s.Length * 3);
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                // Jarak disisipkan juga di sekitar spasi. Kalau tidak, hanya huruf
                // yang merenggang sementara jarak antar kata tetap, dan kata-katanya
                // terlihat menyatu jadi satu baris panjang yang susah dibaca.
                if (i > 0) sb.Append(gap);
                sb.Append(c);
            }
            return sb.ToString();
        }

        /// <summary>
        /// Judul: serif tebal, sedikit bayangan supaya terangkat dari latar, dan
        /// garis tepi tipis supaya tetap terbaca di atas gambar latar yang ramai.
        /// </summary>
        void StyleTitle(Text t)
        {
            if (titleFont != null) t.font = titleFont;
            else if (UiKit.SerifBold != null) t.font = UiKit.SerifBold;
            else t.fontStyle = FontStyle.Bold;

            if (!titleShadow) return;

            var sh = t.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.75f);
            sh.effectDistance = new Vector2(3f, -3f);

            var ol = t.gameObject.AddComponent<Outline>();
            ol.effectColor = new Color(0.12f, 0.07f, 0.02f, 0.65f);
            ol.effectDistance = new Vector2(1.4f, -1.4f);
        }

        /// <summary>Tombol menu. 'primary' memberi warna aksen untuk pilihan utama.</summary>
        static Button MenuButton(RectTransform col, string label, Action onClick, bool primary, float height = 54f)
        {
            var face = primary ? UiKit.Accent : new Color(0.16f, 0.15f, 0.18f, 0.96f);
            var b = UiKit.Btn(col, label, onClick, face, 28);

            var text = b.GetComponentInChildren<Text>();
            if (text != null)
            {
                text.color = primary ? new Color(0.09f, 0.08f, 0.06f) : UiKit.TextCol;
                text.alignment = TextAnchor.MiddleLeft;
                text.rectTransform.offsetMin = new Vector2(26f, 2f);
                text.rectTransform.offsetMax = new Vector2(-18f, -2f);
            }

            // Batang aksen di tepi kiri. Pada tombol utama dibuat penuh dan tebal,
            // jadi mata langsung jatuh ke sana lebih dulu.
            var bar = UiKit.Img(b.transform, "Bar",
                primary ? new Color(0.25f, 0.18f, 0.05f, 0.9f) : new Color(0.88f, 0.7f, 0.3f, 0.6f));
            bar.raycastTarget = false;
            UiKit.Set(bar.rectTransform,
                primary ? new Vector2(0f, 0f) : new Vector2(0f, 0.2f),
                primary ? new Vector2(0.016f, 1f) : new Vector2(0.011f, 0.8f));

            // Tanda panah kecil di tepi kanan: memberi kesan tombolnya menuju ke suatu
            // tempat, dan membuat deretnya tidak terlihat seperti kotak-kotak kosong.
            var chev = UiKit.Img(b.transform, "Chevron",
                primary ? new Color(0.12f, 0.1f, 0.06f, 0.75f) : new Color(0.88f, 0.7f, 0.3f, 0.42f));
            chev.sprite = UiKit.BackIconSprite();
            chev.preserveAspect = true;
            chev.raycastTarget = false;
            chev.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 180f);   // menghadap kanan
            UiKit.Place(chev.rectTransform, new Vector2(1f, 0.5f), new Vector2(-18f, 0f), new Vector2(16f, 16f));

            var le = b.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;
            le.flexibleHeight = 0f;
            return b;
        }

        // ------------------------------------------------------------------ panel lain
        /// <summary>
        /// Latar panel. Nilai alpha 1 berarti scene di belakangnya tertutup rapat.
        /// Hanya panel Jeda yang dibuat tembus pandang, supaya pemain tetap melihat
        /// permainannya sedang berhenti.
        /// </summary>
        static RectTransform Dim(RectTransform root, string name, float alpha)
        {
            var img = UiKit.Img(root, name, new Color(0.03f, 0.03f, 0.04f, alpha));
            UiKit.Fill(img.rectTransform);
            return img.rectTransform;
        }

        /// <summary>Kolom tombol di tengah layar (dipakai panel Jeda).</summary>
        static RectTransform CenterColumn(RectTransform parent, float width, float top, float bottom)
        {
            var col = UiKit.Rect(parent, "Column");
            col.anchorMin = new Vector2(0.5f, bottom);
            col.anchorMax = new Vector2(0.5f, top);
            col.pivot = new Vector2(0.5f, 0.5f);
            col.sizeDelta = new Vector2(width, 0f);
            col.anchoredPosition = Vector2.zero;
            var v = col.gameObject.AddComponent<VerticalLayoutGroup>();
            v.spacing = 12f;
            v.childAlignment = TextAnchor.UpperCenter;
            v.childControlWidth = true; v.childControlHeight = false;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            return col;
        }

        /// <summary>
        /// Konfirmasi keluar. Tombol TIDAK dibuat sebagai pilihan utama dan diletakkan
        /// lebih dulu, supaya ketukan asal justru membatalkan, bukan menutup permainan.
        /// </summary>
        RectTransform BuildConfirmQuit(RectTransform root)
        {
            var p = Dim(root, "ConfirmQuit", 0.94f);

            var t = UiKit.Label(p, "KELUAR DARI GAME?", 46, TextAnchor.MiddleCenter, UiKit.Accent);
            UiKit.Set(t.rectTransform, new Vector2(0.08f, 0.60f), new Vector2(0.92f, 0.74f));

            var rule = UiKit.Img(p, "Rule", new Color(0.88f, 0.7f, 0.3f, 0.3f));
            UiKit.Set(rule.rectTransform, new Vector2(0.44f, 0.585f), new Vector2(0.56f, 0.592f));

            var note = UiKit.Label(p, "Kemajuan permainan disimpan otomatis.", 24,
                                   TextAnchor.UpperCenter, Muted);
            UiKit.Set(note.rectTransform, new Vector2(0.1f, 0.49f), new Vector2(0.9f, 0.565f));

            var col = CenterColumn(p, 420f, 0.42f, 0.18f);
            MenuButton(col, "TIDAK, KEMBALI", CancelQuit, true);
            MenuButton(col, "YA, KELUAR", Quit, false);
            return p;
        }

        RectTransform BuildPause(RectTransform root)
        {
            var p = Dim(root, "Pause", 0.86f);

            var t = UiKit.Label(p, "JEDA", 58, TextAnchor.MiddleCenter, UiKit.Accent);
            UiKit.Set(t.rectTransform, new Vector2(0.1f, 0.76f), new Vector2(0.9f, 0.9f));

            var rule = UiKit.Img(p, "Rule", new Color(0.88f, 0.7f, 0.3f, 0.3f));
            UiKit.Set(rule.rectTransform, new Vector2(0.42f, 0.745f), new Vector2(0.58f, 0.752f));

            var col = CenterColumn(p, 430f, 0.68f, 0.14f);
            MenuButton(col, "LANJUTKAN BERMAIN", Resume, true);
            MenuButton(col, "PENGATURAN", OpenSettings, false);
            MenuButton(col, "TENTANG", OpenAbout, false);
            MenuButton(col, "KE MENU UTAMA", BackToMainMenu, false);
            return p;
        }

        /// <summary>Teks TENTANG: dari komponen ini kalau diisi, kalau tidak dari PuzzleSettings.</summary>
        string AboutBody()
        {
            if (!string.IsNullOrEmpty(aboutText)) return aboutText;
            return S != null ? S.aboutText : "";
        }

        /// <summary>
        /// Panah kembali di kiri atas halaman. Dipakai halaman TENTANG dan
        /// PENGATURAN supaya keduanya persis sama, tidak ada lagi tombol
        /// "KEMBALI" bergaya lain di bawah.
        /// </summary>
        static void BackArrow(RectTransform box, Action onClick)
        {
            var back = UiKit.Btn(box, "", onClick, new Color(1f, 1f, 1f, 0f), 0);
            UiKit.Place((RectTransform)back.transform, new Vector2(0f, 1f), new Vector2(0f, 0f), new Vector2(96f, 76f));
            var arrow = UiKit.Img(back.transform, "Arrow", UiKit.TextCol);
            arrow.sprite = UiKit.BackIconSprite();
            arrow.preserveAspect = true;
            arrow.raycastTarget = false;
            UiKit.Set(arrow.rectTransform, new Vector2(0.1f, 0.18f), new Vector2(0.78f, 0.82f));
        }

        /// <summary>Judul halaman, posisi sama untuk TENTANG dan PENGATURAN.</summary>
        static void PageTitle(RectTransform box, string text)
        {
            var t = UiKit.Label(box, text, 54, TextAnchor.MiddleCenter, UiKit.Accent);
            UiKit.Set(t.rectTransform, new Vector2(0.2f, 0.84f), new Vector2(0.8f, 1f));
        }

        /// <summary>
        /// Halaman TENTANG: panah kembali di kiri atas, judul di tengah atas,
        /// isi teks di tengah, nama-nama di kiri bawah, logo di kanan bawah.
        /// </summary>
        RectTransform BuildAbout(RectTransform root)
        {
            var p = Dim(root, "About", 1f);
            var box = UiKit.Rect(p, "Box");
            UiKit.Set(box, new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.95f));

            BackArrow(box, CloseAbout);
            PageTitle(box, aboutTitle);

            // ---- isi teks, bisa digeser kalau panjang
            var area = UiKit.Rect(box, "TextArea");
            UiKit.Set(area, new Vector2(0.1f, 0.34f), new Vector2(0.9f, 0.80f));
            UiKit.ScrollText(area, AboutBody(), 25, UiKit.TextCol);

            // ---- logo kanan bawah, berjajar dari kanan ke kiri
            float logoRight = 0.98f;
            float edge = 1f;
            edge = AddLogo(box, "Logo", aboutLogo, edge, ref logoRight);
            AddLogo(box, "Logo2", aboutLogo2, edge, ref logoRight);

            // ---- nama-nama kiri bawah
            if (!string.IsNullOrEmpty(aboutCredits))
            {
                var cr = UiKit.Label(box, aboutCredits, 27, TextAnchor.LowerLeft, UiKit.TextCol);
                cr.resizeTextForBestFit = false;
                cr.lineSpacing = 1.25f;
                UiKit.Set(cr.rectTransform, new Vector2(0f, 0.03f), new Vector2(logoRight, 0.30f));
            }

            return p;
        }

        /// <summary>
        /// Satu logo di deret kanan bawah. Dipasang menempel ke tepi 'right', lalu
        /// mengembalikan tepi baru untuk logo berikutnya, jadi logo kedua otomatis
        /// berjajar di sebelah kirinya tanpa saling menimpa. 'creditsEdge' ikut
        /// bergeser supaya tulisan nama di kiri bawah tidak menabrak logo.
        /// </summary>
        float AddLogo(RectTransform box, string name, Sprite sprite, float right, ref float creditsEdge)
        {
            if (sprite == null) return right;

            float w = Mathf.Clamp(aboutLogoSize, 0.12f, 0.45f);
            var logo = UiKit.Img(box, name, Color.white);
            logo.sprite = sprite;
            logo.preserveAspect = true;      // rasio terjaga, logo tidak gepeng
            logo.raycastTarget = false;
            UiKit.Set(logo.rectTransform, new Vector2(right - w, 0.03f), new Vector2(right, 0.03f + w));

            creditsEdge = right - w - 0.03f;
            return right - w - 0.02f;        // sedikit jarak ke logo berikutnya
        }


        // ------------------------------------------------------------------ galeri
        /// <summary>Tombol GALERI hanya ada kalau galerinya berisi gambar.</summary>
        bool HasGallery { get { return showGalleryButton && VanceGallery.Count(S) > 0; } }

        /// <summary>Tombol GALERI yang masih terkunci tetap bisa diketuk, tapi terlihat redup.</summary>
        void RefreshGalleryButton()
        {
            if (galleryButton == null) return;
            bool open = VanceGallery.IsOpen(S);
            var t = galleryButton.GetComponentInChildren<Text>();
            if (t == null) return;
            t.text = open ? "GALERI" : "GALERI  (TERKUNCI)";
            t.color = open ? UiKit.TextCol : new Color(0.45f, 0.43f, 0.41f);
        }

        public void OpenGallery()
        {
            backTo = paused ? pausePanel : mainPanel;
            galleryPage = 0;
            CloseViewer();
            RefreshGallery();
            Show(galleryPanel);
        }

        void CloseGallery()
        {
            CloseViewer();
            Show(backTo != null ? backTo : mainPanel);
        }

        /// <summary>Gambar yang terisi saja, supaya baris kosong di Inspector tidak jadi kotak hampa.</summary>
        System.Collections.Generic.List<GalleryEntry> GalleryItems()
        {
            var list = new System.Collections.Generic.List<GalleryEntry>();
            if (S != null && S.gallery != null)
                foreach (var g in S.gallery) if (g != null && g.image != null) list.Add(g);
            return list;
        }

        /// <summary>
        /// Halaman GALERI: panah kembali di kiri atas, judul di tengah atas, lalu
        /// gambar kecil 4 x 2 per halaman. Isinya dibuat ulang setiap kali dibuka.
        /// </summary>
        RectTransform BuildGallery(RectTransform root)
        {
            var p = Dim(root, "Gallery", 1f);
            var box = UiKit.Rect(p, "Box");
            UiKit.Set(box, new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.95f));

            BackArrow(box, CloseGallery);
            PageTitle(box, "GALERI");

            galleryGrid = UiKit.Rect(box, "Grid");
            UiKit.Set(galleryGrid, new Vector2(0.03f, 0.13f), new Vector2(0.97f, 0.82f));

            galleryFooter = UiKit.Rect(box, "Footer");
            UiKit.Set(galleryFooter, new Vector2(0.03f, 0.01f), new Vector2(0.97f, 0.11f));

            viewerPanel = BuildViewer(p);
            return p;
        }

        void RefreshGallery()
        {
            if (galleryGrid == null) return;
            Clear(galleryGrid);
            Clear(galleryFooter);

            var items = GalleryItems();
            bool open = VanceGallery.IsOpen(S);
            int perPage = GalleryCols * GalleryRows;
            int pages = Mathf.Max(1, (items.Count + perPage - 1) / perPage);
            galleryPage = Mathf.Clamp(galleryPage, 0, pages - 1);

            int first = galleryPage * perPage;
            for (int k = 0; k < perPage && first + k < items.Count; k++)
            {
                int index = first + k;
                var cell = UiKit.Rect(galleryGrid, "Cell_" + (index + 1));
                UiKit.Cell(cell, k % GalleryCols, k / GalleryCols, GalleryCols, GalleryRows, 10f);
                if (open) GalleryTile(cell, items[index], index);
                else LockedTile(cell);
            }

            if (!open)
            {
                // Kotak terkunci tetap ditampilkan sejumlah gambar aslinya: pemain
                // jadi tahu ada sesuatu yang menunggu di balik tamat.
                var msg = UiKit.Label(galleryFooter,
                    "Tamatkan permainan sekali, GOOD atau BAD ending, untuk membuka galeri.",
                    24, TextAnchor.MiddleCenter, UiKit.Accent);
                msg.fontStyle = FontStyle.Italic;
                return;
            }

            if (pages <= 1) return;

            var prev = ArrowButton(galleryFooter, false, () => { galleryPage--; RefreshGallery(); });
            UiKit.Place((RectTransform)prev.transform, new Vector2(0.5f, 0.5f), new Vector2(-130f, 0f), new Vector2(70f, 56f));
            prev.interactable = galleryPage > 0;
            SetArrowAlpha(prev);

            var num = UiKit.Label(galleryFooter, (galleryPage + 1) + " / " + pages, 26, TextAnchor.MiddleCenter, UiKit.TextCol);
            UiKit.Place(num.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(160f, 56f));
            num.rectTransform.pivot = new Vector2(0.5f, 0.5f);

            var next = ArrowButton(galleryFooter, true, () => { galleryPage++; RefreshGallery(); });
            UiKit.Place((RectTransform)next.transform, new Vector2(0.5f, 0.5f), new Vector2(130f, 0f), new Vector2(70f, 56f));
            next.interactable = galleryPage < pages - 1;
            SetArrowAlpha(next);
        }

        void GalleryTile(RectTransform cell, GalleryEntry g, int index)
        {
            var b = UiKit.Btn(cell, "", () => OpenViewer(index), UiKit.PanelCol, 0);
            UiKit.Fill((RectTransform)b.transform);

            var img = UiKit.Img(b.transform, "Image", Color.white);
            img.sprite = g.image;
            img.preserveAspect = true;
            img.raycastTarget = false;
            UiKit.Set(img.rectTransform, new Vector2(0.05f, 0.24f), new Vector2(0.95f, 0.95f));

            var t = UiKit.Label(b.transform, string.IsNullOrEmpty(g.title) ? "" : g.title, 22, TextAnchor.MiddleCenter, UiKit.TextCol);
            UiKit.Set(t.rectTransform, new Vector2(0.04f, 0.02f), new Vector2(0.96f, 0.22f));
        }

        static void LockedTile(RectTransform cell)
        {
            var bg = UiKit.Panel(cell, "Locked", new Color(0.12f, 0.11f, 0.13f, 1f));
            UiKit.Fill(bg.rectTransform);
            bg.raycastTarget = false;

            var q = UiKit.Label(bg.transform, "?", 80, TextAnchor.MiddleCenter, new Color(0.88f, 0.7f, 0.3f, 0.35f));
            UiKit.Set(q.rectTransform, new Vector2(0f, 0.24f), new Vector2(1f, 0.95f));

            var t = UiKit.Label(bg.transform, "TERKUNCI", 20, TextAnchor.MiddleCenter, new Color(0.5f, 0.48f, 0.45f));
            UiKit.Set(t.rectTransform, new Vector2(0.04f, 0.02f), new Vector2(0.96f, 0.22f));
        }

        /// <summary>Gambar besar satu layar penuh, dengan panah ke gambar sebelum dan sesudahnya.</summary>
        RectTransform BuildViewer(RectTransform parent)
        {
            var p = Dim(parent, "Viewer", 0.97f);
            var box = UiKit.Rect(p, "Box");
            UiKit.Set(box, new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.95f));

            BackArrow(box, CloseViewer);

            viewerTitle = UiKit.Label(box, "", 40, TextAnchor.MiddleCenter, UiKit.Accent);
            UiKit.Set(viewerTitle.rectTransform, new Vector2(0.12f, 0.87f), new Vector2(0.88f, 1f));

            viewerImage = UiKit.Img(box, "Image", Color.white);
            viewerImage.preserveAspect = true;
            viewerImage.raycastTarget = false;
            UiKit.Set(viewerImage.rectTransform, new Vector2(0.09f, 0.19f), new Vector2(0.91f, 0.86f));

            viewerCaption = UiKit.Label(box, "", 24, TextAnchor.UpperCenter, UiKit.TextCol);
            UiKit.Set(viewerCaption.rectTransform, new Vector2(0.12f, 0.02f), new Vector2(0.88f, 0.17f));

            viewerCount = UiKit.Label(box, "", 20, TextAnchor.LowerRight, Muted);
            UiKit.Set(viewerCount.rectTransform, new Vector2(0.88f, 0.02f), new Vector2(1f, 0.1f));

            var prev = ArrowButton(box, false, () => StepViewer(-1));
            UiKit.Place((RectTransform)prev.transform, new Vector2(0f, 0.52f), Vector2.zero, new Vector2(80f, 96f));
            var next = ArrowButton(box, true, () => StepViewer(1));
            UiKit.Place((RectTransform)next.transform, new Vector2(1f, 0.52f), Vector2.zero, new Vector2(80f, 96f));

            p.gameObject.SetActive(false);
            return p;
        }

        void OpenViewer(int index)
        {
            var items = GalleryItems();
            if (items.Count == 0 || viewerPanel == null) return;
            viewerIndex = Mathf.Clamp(index, 0, items.Count - 1);
            ShowViewerItem(items);
            viewerPanel.gameObject.SetActive(true);
        }

        void StepViewer(int step)
        {
            var items = GalleryItems();
            if (items.Count == 0) return;
            // Berputar: setelah gambar terakhir kembali ke yang pertama.
            viewerIndex = (viewerIndex + step + items.Count) % items.Count;
            ShowViewerItem(items);
        }

        void ShowViewerItem(System.Collections.Generic.List<GalleryEntry> items)
        {
            var g = items[viewerIndex];
            viewerImage.sprite = g.image;
            viewerTitle.text = g.title ?? "";
            viewerCaption.text = g.caption ?? "";
            viewerCount.text = (viewerIndex + 1) + " / " + items.Count;
        }

        void CloseViewer()
        {
            if (viewerPanel != null) viewerPanel.gameObject.SetActive(false);
        }

        /// <summary>Tombol panah bening. 'right' = menghadap kanan.</summary>
        static Button ArrowButton(RectTransform parent, bool right, Action onClick)
        {
            var b = UiKit.Btn(parent, "", onClick, new Color(1f, 1f, 1f, 0f), 0);
            var arrow = UiKit.Img(b.transform, "Arrow", UiKit.TextCol);
            arrow.sprite = UiKit.BackIconSprite();
            arrow.preserveAspect = true;
            arrow.raycastTarget = false;
            UiKit.Set(arrow.rectTransform, new Vector2(0.2f, 0.25f), new Vector2(0.8f, 0.75f));
            if (right) arrow.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 180f);
            return b;
        }

        /// <summary>Panah yang tidak bisa dipakai dibuat samar.</summary>
        static void SetArrowAlpha(Button b)
        {
            var a = b.transform.Find("Arrow");
            if (a == null) return;
            var img = a.GetComponent<Image>();
            if (img != null) img.color = b.interactable ? UiKit.TextCol : new Color(1f, 1f, 1f, 0.15f);
        }

        static void Clear(RectTransform r)
        {
            if (r == null) return;
            for (int i = r.childCount - 1; i >= 0; i--) Destroy(r.GetChild(i).gameObject);
        }

        /// <summary>
        /// Halaman PAPAN SKOR. Susunannya sama dengan TENTANG dan PENGATURAN:
        /// panah kembali di kiri atas, judul di tengah atas.
        /// </summary>
        RectTransform BuildLeaderboard(RectTransform root)
        {
            var p = Dim(root, "Leaderboard", 1f);
            var box = UiKit.Rect(p, "Box");
            UiKit.Set(box, new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.95f));

            BackArrow(box, CloseLeaderboard);
            PageTitle(box, "PAPAN SKOR");

            leaderboardArea = UiKit.Rect(box, "Table");
            UiKit.Set(leaderboardArea, new Vector2(0.04f, 0.11f), new Vector2(0.96f, 0.82f));

            var note = UiKit.Label(box, "Waktu tercepat di perangkat ini. Menu jeda tidak ikut dihitung.",
                                   20, TextAnchor.MiddleLeft, Muted);
            UiKit.Set(note.rectTransform, new Vector2(0.04f, 0.01f), new Vector2(0.66f, 0.08f));

            if (allowLeaderboardReset)
            {
                var b = UiKit.Btn(box, "", TapReset, new Color(0.16f, 0.15f, 0.18f, 0.96f), 0);
                UiKit.Place((RectTransform)b.transform, new Vector2(1f, 0f), new Vector2(0f, 4f), new Vector2(320f, 52f));
                resetLabel = UiKit.Label(b.transform, "HAPUS SEMUA", 22, TextAnchor.MiddleCenter, LeaderboardView.BadCol);
            }
            return p;
        }

        RectTransform BuildSettings(RectTransform root)
        {
            var p = Dim(root, "Settings", 1f);

            // Susunan sengaja dibuat sama dengan halaman TENTANG: kotak seukuran
            // yang sama, panah kembali di kiri atas, judul di tengah atas.
            var box = UiKit.Rect(p, "Box");
            UiKit.Set(box, new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.95f));

            BackArrow(box, CloseSettings);
            PageTitle(box, "PENGATURAN");

            var card = UiKit.Panel(box, "Card", UiKit.PanelCol);
            UiKit.Set(card.rectTransform, new Vector2(0.06f, 0.06f), new Vector2(0.94f, 0.80f));

            var rows = UiKit.Rect(card.transform, "Rows");
            UiKit.Set(rows, new Vector2(0.06f, 0.08f), new Vector2(0.94f, 0.92f));

            Row(rows, 0, 5, "Volume Utama", VanceAudio.Master, v => VanceAudio.Master = v);
            Row(rows, 1, 5, "Musik (BGM)", VanceAudio.Music, v => VanceAudio.Music = v);
            Row(rows, 2, 5, "Efek Suara (SFX)", VanceAudio.Sfx, v => VanceAudio.Sfx = v);
            Row(rows, 3, 5, "Kecerahan", VanceSettings.Brightness, v => VanceSettings.Brightness = v);
            Row(rows, 4, 5, "Sensitivitas Kamera", VanceSettings.Sensitivity, v => VanceSettings.Sensitivity = v);
            return p;
        }

        static void Row(RectTransform parent, int index, int total, string label, float value, Action<float> setter)
        {
            var row = UiKit.Rect(parent, "Row_" + label);
            UiKit.Cell(row, 0, index, 1, total, 6f);

            var lb = UiKit.Label(row, label, 26, TextAnchor.MiddleLeft, UiKit.TextCol);
            UiKit.Set(lb.rectTransform, new Vector2(0f, 0f), new Vector2(0.34f, 1f));

            var valueText = UiKit.Label(row, Mathf.RoundToInt(value * 100f) + "%", 24, TextAnchor.MiddleRight, UiKit.Accent);
            UiKit.Set(valueText.rectTransform, new Vector2(0.88f, 0f), new Vector2(1f, 1f));

            var holder = UiKit.Rect(row, "SliderHolder");
            UiKit.Set(holder, new Vector2(0.36f, 0.15f), new Vector2(0.86f, 0.85f));
            var s = UiKit.MakeSlider(holder, 0f, 1f, false, value, v =>
            {
                setter(v);
                valueText.text = Mathf.RoundToInt(v * 100f) + "%";
            });
            UiKit.Fill((RectTransform)s.transform);
        }
    }
}
