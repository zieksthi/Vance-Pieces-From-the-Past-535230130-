using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Vance.PuzzleToolkit
{
    public enum StartMode { NewGame, ContinueIfSaved, Manual }
    public enum Sfx { Click, Pickup, Unlock, Locked, Wrong, Success }

    /// <summary>Tempat pemain muncul kembali saat menekan LANJUTKAN.</summary>
    public enum ContinuePlace
    {
        /// <summary>Persis di tempat ia berhenti bermain.</summary>
        TempatTerakhir,
        /// <summary>Di depan puzzle terakhir yang berhasil diselesaikan.</summary>
        PuzzleTerakhir
    }

    /// <summary>
    /// Otak toolkit: state (flag + inventory), HUD, dialog, layar puzzle, audio, save.
    /// Cukup ada SATU di scene. Semua objek puzzle mencarinya lewat PuzzleRuntime.Instance.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Vance Puzzle/Puzzle Runtime")]
    public class PuzzleRuntime : MonoBehaviour
    {
        // ------------------------------------------------------------ Public API
        public static PuzzleRuntime Instance { get; private set; }

        /// <summary>Dipanggil setelah New Game / Continue; objek di scene menyegarkan tampilannya.</summary>
        public static event Action StateReloaded;

        public event Action ItemsChanged;
        public event Action ObjectiveChanged;
        public event Action BusyChanged;
        public event Action GameCompleted;
        /// <summary>Diminta kembali ke Menu Utama setelah layar TAMAT ditutup. Diisi oleh Game Menu UI.</summary>
        public event Action ReturnToMenu;
        public event Action<string> FlagSet;
        public event Action<IPuzzleNode> PuzzleSolved;

        [Header("Pengaturan")]
        public PuzzleSettings settings;
        public StartMode startMode = StartMode.NewGame;
        public bool autoSave = true;
        public string saveKey = "vance_puzzle_toolkit_save";
        [Tooltip("Pemain. Posisinya ikut disimpan dan dimuat. Boleh dikosongkan: " +
                 "kalau kosong, objek ber-Character Controller di scene dicari sendiri.")]
        public Transform playerRoot;
        [Tooltip("Simpan otomatis tiap sekian detik selama bermain. 0 = hanya saat puzzle selesai. " +
                 "Permainan juga selalu disimpan saat aplikasi ditutup atau ditinggal ke latar belakang.")]
        [Range(0f, 120f)] public float autoSaveSeconds = 20f;
        [Tooltip("Tempat pemain muncul saat menekan LANJUTKAN.\n" +
                 "Tempat Terakhir = persis di tempat ia berhenti bermain.\n" +
                 "Puzzle Terakhir = di depan puzzle terakhir yang berhasil diselesaikan.")]
        public ContinuePlace continuePlace = ContinuePlace.TempatTerakhir;
        public bool showHud = true;
        [Header("Crosshair (titik tengah layar)")]
        public bool showCrosshair = true;
        public float crosshairSize = 10f;
        public Color crosshairColor = new Color(1f, 1f, 1f, 0.6f);
        [Tooltip("Warna & ukuran saat mengarah ke objek yang bisa diinteraksi")]
        public Color crosshairActiveColor = new Color(1f, 0.85f, 0.3f, 1f);
        [Range(0f, 1f)] public float sfxVolume = 0.8f;

        [Header("Efek suara (kosong = pakai nada bawaan)")]
        [Tooltip("Saat tombol di layar diketuk")]
        public AudioClip clickClip;
        [Tooltip("Saat barang diambil")]
        public AudioClip pickupClip;
        [Tooltip("Saat kunci terbuka atau jawaban benar")]
        public AudioClip unlockClip;
        [Tooltip("Saat benda masih terkunci")]
        public AudioClip lockedClip;
        [Tooltip("Saat jawaban salah")]
        public AudioClip wrongClip;
        [Tooltip("Saat satu puzzle selesai")]
        public AudioClip successClip;

        [Header("Layar cutscene (prolog, epilog)")]
        [Tooltip("Prolog tampil di atas layar cutscene, lalu memudar ke permainan")]
        public bool blackoutPrologue = true;
        [Tooltip("Gambar latar cutscene. Kosongkan untuk latar buatan: gelap bergradasi " +
                 "dengan cahaya hangat yang bergerak pelan.")]
        public Texture cutsceneBackdrop;
        [Tooltip("Warna dasar latar cutscene. Jangan hitam pekat supaya tidak terasa kosong.")]
        public Color cutsceneColor = new Color(0.055f, 0.045f, 0.065f);
        [Tooltip("Kuatnya cahaya hangat di latar cutscene. 0 = tanpa cahaya.")]
        [Range(0f, 1f)] public float cutsceneGlow = 0.55f;
        [Tooltip("Kecepatan latar cutscene bergerak pelan. 0 = diam.")]
        [Range(0f, 0.1f)] public float cutsceneDrift = 0.022f;
        [Tooltip("Butiran debu halus yang melayang pelan di depan cahaya. 0 = tanpa debu.")]
        [Range(0, 24)] public int cutsceneDust = 10;
        [Tooltip("Bintik film tua. Sengaja sangat halus; 0 = bersih sama sekali.")]
        [Range(0f, 1f)] public float cutsceneGrain = 0.18f;
        [Tooltip("Lama layar memudar dari hitam ke permainan, dalam detik")]
        [Range(0f, 5f)] public float fadeInSeconds = 1.6f;
        [Tooltip("Lama layar memudar ke hitam sebelum epilog, dalam detik")]
        [Range(0f, 5f)] public float fadeOutSeconds = 1.6f;
        [Header("LOG (catatan perjalanan)")]
        [Tooltip("Tombol LOG di layar, untuk membaca ulang percakapan dan puzzle yang sudah selesai")]
        public bool showJournalButton = true;
        [Tooltip("Tulisan pada tombol dan judul layarnya")]
        public string journalLabel = "LOG";
        [Tooltip("Warna nama pembicara di tab Percakapan")]
        public Color logSpeakerColor = new Color(0.88f, 0.70f, 0.30f);
        [Tooltip("Warna isi percakapan")]
        public Color logTextColor = new Color(0.93f, 0.90f, 0.85f);
        [Tooltip("Warna nama puzzle di tab Puzzle Selesai")]
        public Color logSolvedColor = new Color(0.55f, 0.82f, 0.60f);
        [Tooltip("Warna baris tujuan berikutnya")]
        public Color logObjectiveColor = new Color(0.70f, 0.67f, 0.62f);
        [Tooltip("Jumlah catatan terakhir yang disimpan. Yang lebih lama dibuang, " +
                 "supaya file simpanan tidak membengkak.")]
        [Range(20, 400)] public int journalLimit = 150;

        [Tooltip("Kembali ke Menu Utama setelah layar TAMAT ditutup")]
        public bool returnToMenuOnEnd = true;

        [Header("Dialog")]
        [Tooltip("Tombol di atas kotak dialog untuk melewati sisa percakapan. " +
                 "Baris yang dilewati tetap tercatat di LOG.")]
        public bool showSkipButton = true;
        [Tooltip("Tulisan pada tombol lewati")]
        public string skipLabel = "LEWATI";

        [Header("Waktu bermain & papan skor")]
        [Tooltip("Tampilkan waktu bermain di pojok kanan atas layar")]
        public bool showTimer = true;
        [Tooltip("Waktu di layar berubah merah setelah melewati batas GOOD ending")]
        public bool timerWarnPastLimit = true;
        [Tooltip("Setelah tamat, pemain menulis nama lalu masuk papan skor di perangkat ini")]
        public bool useLeaderboard = true;

        public UnityEvent onGameCompleted;
        [Tooltip("Dipanggil saat pemain mendapat GOOD ending, sebelum epilog")]
        public UnityEvent onGoodEnding;
        [Tooltip("Dipanggil saat pemain mendapat BAD ending, sebelum epilog")]
        public UnityEvent onBadEnding;

        /// <summary>Dipanggil saat permainan tamat. true = GOOD ending, false = BAD ending.</summary>
        public event Action<bool> EndingReached;

        /// <summary>Waktu bermain sejauh ini, dalam detik. Tidak termasuk menu jeda dan prolog.</summary>
        public float PlayTime { get { return playTime; } }

        /// <summary>True kalau waktu bermain masih dalam batas GOOD ending.</summary>
        public bool IsOnGoodPace
        {
            get
            {
                float limit = settings != null ? settings.GoodEndingSeconds : 0f;
                return limit <= 0f || playTime <= limit;
            }
        }

        /// <summary>Ending terakhir yang didapat pemain di sesi ini: true = GOOD.</summary>
        public bool LastEndingGood { get { return lastEndingGood; } }

        public string Objective { get { return objective; } }
        public bool IsBusy { get { return dialogActive || screen != null || menuOpen; } }

        /// <summary>Diset oleh Game Menu UI. Saat true, pemain tidak bisa bergerak dan HUD disembunyikan.</summary>
        public bool MenuOpen
        {
            get { return menuOpen; }
            set
            {
                if (menuOpen == value) return;
                menuOpen = value;
                if (hudRoot != null) hudRoot.gameObject.SetActive(showHud && !menuOpen);
            }
        }
        public IReadOnlyList<PuzzleItem> Items { get { return items; } }
        public PuzzleItem SelectedItem { get { return selected; } }
        public bool HasSave { get { return PlayerPrefs.HasKey(saveKey); } }

        /// <summary>Catat pintu sedang terbuka atau tertutup. Dipanggil Puzzle Door sendiri.</summary>
        public void SetDoorOpen(string id, bool isOpen)
        {
            if (string.IsNullOrEmpty(id)) return;
            if (isOpen) openDoors.Add(id);
            else openDoors.Remove(id);
        }

        /// <summary>Apakah pintu ini tercatat sedang terbuka.</summary>
        public bool IsDoorOpen(string id)
        {
            return !string.IsNullOrEmpty(id) && openDoors.Contains(id);
        }
        /// <summary>True selama permainan berjalan: sudah dimulai dan belum tamat.</summary>
        public bool IsPlaying { get { return playing; } }
        public RectTransform ScreenRoot { get { return screenRoot; } }

        // ------------------------------------------------------------ State
        readonly HashSet<string> flags = new HashSet<string>();

        /// <summary>
        /// Pintu yang sedang terbuka. Disimpan terpisah dari flag "sudah tidak
        /// terkunci", karena keduanya berbeda: pintu yang pernah dibuka lalu ditutup
        /// lagi oleh pemain harus kembali dalam keadaan tertutup, bukan menganga.
        /// </summary>
        readonly HashSet<string> openDoors = new HashSet<string>();

        // Catatan perjalanan: percakapan dan puzzle yang sudah diselesaikan.
        readonly List<string> talkLog = new List<string>();
        readonly List<string> solvedLog = new List<string>();
        readonly List<PuzzleItem> items = new List<PuzzleItem>();
        readonly Dictionary<string, PuzzleItem> registry = new Dictionary<string, PuzzleItem>();
        string objective = "";
        PuzzleItem selected;

        // UI
        Canvas canvas;
        RectTransform hudRoot, invBar, screenRoot, dialogPanel;
        Text objectiveText, toastText, promptText, speakerText, bodyText;
        Image portrait;
        GameObject promptButton, crosshair;
        RectTransform toolBar;
        Image crosshairImg;
        Action promptAction;
        string currentPrompt;
        float toastTimer;
        PuzzleScreen screen;
        bool lastBusy, menuOpen;
        Image darkOverlay;
        Coroutine fadeRoutine;

        // Cutscene: satu lapisan berisi latar + hiasan, diredam lewat CanvasGroup
        // supaya seluruh lapisan ikut memudar sekaligus.
        RectTransform cutsceneRoot;
        CanvasGroup cutsceneGroup;
        RawImage cutsceneRaw;
        RectTransform glowWarm;
        Image glowImg;
        float glowAlpha;

        // Save
        bool playing, hasCheckpoint, warnedPlayerRoot;
        Vector3 checkPos;
        float checkYaw, saveTimer;
        string checkName = "";
        RawImage grainRaw;
        float grainTimer;
        RectTransform[] dustRects;
        Image[] dustImgs;
        Vector2[] dustPos;        // x, y dalam 0..1
        float[] dustRise, dustSway, dustPhase;
        float driftPhase;

        // Dialog
        readonly Queue<DialogLine> dialogQueue = new Queue<DialogLine>();
        readonly List<Action> dialogDone = new List<Action>();
        bool dialogActive;
        GameObject skipButton;

        // Waktu bermain
        float playTime;
        bool timerStopped, lastEndingGood;
        Text timerText;
        int shownSecond = -1;
        static readonly Color TimerLateColor = new Color(0.92f, 0.45f, 0.40f);

        // Audio
        AudioSource sfxSource, ambienceSource;
        float ambienceBase = 0.35f;
        readonly Dictionary<Sfx, AudioClip> clips = new Dictionary<Sfx, AudioClip>();

        [Serializable]
        public class SaveBlob
        {
            public List<string> flags = new List<string>();
            public List<string> items = new List<string>();
            public string objective;
            public bool hasPos;
            public float x, y, z, yaw;

            // Titik simpan di puzzle terakhir yang diselesaikan, terpisah dari posisi
            // terakhir pemain. Disimpan dua-duanya supaya pemain bisa mengganti pilihan
            // 'Continue Place' tanpa kehilangan salah satunya.
            public bool hasCheck;
            public float cx, cy, cz, cyaw;
            public string checkName;

            /// <summary>Id pintu yang sedang dalam keadaan terbuka saat disimpan.</summary>
            public List<string> openDoors = new List<string>();

            public List<string> talkLog = new List<string>();
            public List<string> solvedLog = new List<string>();

            /// <summary>Waktu bermain dalam detik. Simpanan versi lama tidak punya, jadi 0.</summary>
            public float playTime;
        }

        // ------------------------------------------------------------ Lifecycle
        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(this); return; }
            Instance = this;
            if (settings == null) settings = ScriptableObject.CreateInstance<PuzzleSettings>();
            if (settings.font != null) UiKit.Font = settings.font;
            BuildAudio();
            UiKit.EnsureEventSystem();
            BuildUi();
            VanceSettings.Changed += ApplyBrightness;
            ApplyBrightness();
            foreach (var it in settings.items) RegisterItem(it);
            foreach (var r in settings.recipes)
                if (r != null) { RegisterItem(r.itemA); RegisterItem(r.itemB); RegisterItem(r.result); }
        }

        void Start()
        {
            if (Instance != this) return;

            if (showJournalButton)
            {
                var b = AddHudButton(string.IsNullOrEmpty(journalLabel) ? "LOG" : journalLabel, OpenJournal);

                // Unity tidak menjamin urutan Start antar komponen, jadi tombol SENTER
                // dan JONGKOK bisa saja terpasang lebih dulu. Didorong ke urutan teratas
                // supaya LOG selalu berada di atas SENTER, bukan berpindah-pindah.
                if (b != null) b.transform.SetAsFirstSibling();
            }

            switch (startMode)
            {
                case StartMode.NewGame: NewGame(); break;
                case StartMode.ContinueIfSaved: if (HasSave) ContinueGame(); else NewGame(); break;
            }
        }

        void OnDestroy()
        {
            VanceSettings.Changed -= ApplyBrightness;
            if (Instance == this) Instance = null;
        }

        void ApplyBrightness()
        {
            if (darkOverlay == null) return;
            var c = darkOverlay.color;
            darkOverlay.color = new Color(c.r, c.g, c.b, VanceSettings.DarkOverlay);
        }

        /// <summary>
        /// Di Android, pemain hampir tidak pernah "keluar" lewat tombol di menu: ia
        /// menekan Home atau menggeser aplikasinya pergi. Unity memanggil ini pada
        /// kedua kejadian itu, dan inilah satu-satunya kesempatan terakhir menyimpan.
        /// </summary>
        void OnApplicationPause(bool paused)
        {
            if (paused) SaveIfPlaying();
        }

        void OnApplicationQuit() { SaveIfPlaying(); }

        void SaveIfPlaying()
        {
            if (playing && autoSave) SaveProgress();
        }

        /// <summary>Simpan berkala, supaya kemajuan tidak hilang walau aplikasi tertutup paksa.</summary>
        void TickAutoSave()
        {
            if (!playing || !autoSave || autoSaveSeconds <= 0.01f) return;
            if (IsBusy) return;                 // jangan menyimpan di tengah dialog atau puzzle
            saveTimer -= Time.unscaledDeltaTime;
            if (saveTimer <= 0f) SaveProgress();
        }

        /// <summary>
        /// Waktu bermain. Memakai Time.deltaTime, jadi berhenti sendiri saat menu
        /// jeda membuat Time.timeScale = 0. Saat aplikasi ditinggal ke latar belakang
        /// Update tidak berjalan, dan satu frame yang terlambat dibatasi 0,25 detik,
        /// jadi waktu di luar permainan tidak ikut terhitung.
        /// </summary>
        void TickPlayTime()
        {
            if (!playing || timerStopped || menuOpen) return;

            // Prolog di atas layar cutscene belum dihitung: pemain belum bisa apa-apa.
            if (cutsceneRoot != null && cutsceneRoot.gameObject.activeSelf) return;

            playTime += Mathf.Min(Time.deltaTime, 0.25f);
        }

        void TickTimerLabel()
        {
            if (timerText == null) return;
            bool visible = showTimer && playing;
            if (timerText.gameObject.activeSelf != visible) timerText.gameObject.SetActive(visible);
            if (!visible) return;

            int sec = Mathf.FloorToInt(playTime);
            if (sec == shownSecond) return;
            shownSecond = sec;
            timerText.text = "WAKTU  " + VanceLeaderboard.FormatTime(playTime);
            timerText.color = timerWarnPastLimit && !IsOnGoodPace ? TimerLateColor : UiKit.TextCol;
        }

        void Update()
        {
            TickAutoSave();
            TickAmbience();
            DriftCutscene();
            TickPlayTime();
            TickTimerLabel();

            if (toastTimer > 0f)
            {
                toastTimer -= Time.unscaledDeltaTime;
                if (toastTimer <= 0f) toastText.gameObject.SetActive(false);
            }
            bool busy = IsBusy;
            if (busy != lastBusy)
            {
                lastBusy = busy;
                if (BusyChanged != null) BusyChanged();
            }
            if (toolBar != null && toolBar.gameObject.activeSelf == busy) toolBar.gameObject.SetActive(!busy);
            bool showPrompt = !busy && !string.IsNullOrEmpty(currentPrompt);
            if (promptButton.activeSelf != showPrompt) promptButton.SetActive(showPrompt);
            bool showCh = showCrosshair && !busy;
            if (crosshair.activeSelf != showCh) crosshair.SetActive(showCh);
            if (showCh)
            {
                bool aim = !string.IsNullOrEmpty(currentPrompt);
                crosshairImg.color = aim ? crosshairActiveColor : crosshairColor;
                float sz = crosshairSize * (aim ? 1.8f : 1f);
                crosshairImg.rectTransform.sizeDelta = new Vector2(sz, sz);
            }
            hudRoot.gameObject.SetActive(showHud && !menuOpen);
        }

        // ------------------------------------------------------------ Game flow
        public void NewGame()
        {
            flags.Clear();
            items.Clear();
            selected = null;
            PlayerPrefs.DeleteKey(saveKey);
            objective = settings.startObjective ?? "";
            openDoors.Clear();
            talkLog.Clear();
            solvedLog.Clear();
            hasCheckpoint = false;
            checkName = "";
            playTime = 0f;
            timerStopped = false;
            shownSecond = -1;
            playing = true;
            saveTimer = autoSaveSeconds;
            CloseAllUi();
            ReloadState();
            bool hasPrologue = settings.prologue != null && settings.prologue.Length > 0;
            if (hasPrologue && blackoutPrologue)
            {
                // Prolog dibacakan di atas layar hitam, baru permainan muncul perlahan.
                SetBlackout(true);
                ShowDialog(settings.prologue, () => FadeFromBlack(fadeInSeconds, null));
            }
            else if (hasPrologue) ShowDialog(settings.prologue, null);
            else SetBlackout(false);
        }

        public void ContinueGame()
        {
            SetBlackout(false);          // tanpa prolog, permainan langsung terlihat
            if (!HasSave) { NewGame(); return; }
            SaveBlob b = null;
            try { b = JsonUtility.FromJson<SaveBlob>(PlayerPrefs.GetString(saveKey)); }
            catch (Exception e) { Debug.LogWarning("[PuzzleToolkit] Gagal memuat save: " + e.Message); }
            if (b == null) { NewGame(); return; }

            flags.Clear(); items.Clear(); selected = null;
            foreach (var f in b.flags) flags.Add(f);
            foreach (var id in b.items)
            {
                PuzzleItem it;
                if (registry.TryGetValue(id, out it)) items.Add(it);
                else Debug.LogWarning("[PuzzleToolkit] Item '" + id + "' pada save tidak ditemukan. Jalankan Vance > Puzzle Toolkit > Sinkronkan.");
            }
            objective = string.IsNullOrEmpty(b.objective) ? settings.startObjective : b.objective;

            openDoors.Clear();
            if (b.openDoors != null) foreach (var d in b.openDoors) openDoors.Add(d);

            talkLog.Clear();
            solvedLog.Clear();
            if (b.talkLog != null) talkLog.AddRange(b.talkLog);
            if (b.solvedLog != null) solvedLog.AddRange(b.solvedLog);

            hasCheckpoint = b.hasCheck;
            checkPos = new Vector3(b.cx, b.cy, b.cz);
            checkYaw = b.cyaw;
            checkName = b.checkName;

            // Waktu diteruskan, bukan dimulai dari nol.
            playTime = Mathf.Max(0f, b.playTime);
            timerStopped = false;
            shownSecond = -1;

            // Pilihan 'Puzzle Terakhir' baru bisa dipakai kalau titik simpannya ada.
            // Kalau pemain berhenti sebelum sempat menyelesaikan satu puzzle pun,
            // posisi terakhirnya tetap jauh lebih baik daripada kembali ke pintu masuk.
            bool useCheck = continuePlace == ContinuePlace.PuzzleTerakhir && b.hasCheck;

            if (useCheck) PlacePlayer(checkPos, checkYaw);
            else if (b.hasPos) PlacePlayer(new Vector3(b.x, b.y, b.z), b.yaw);

            CloseAllUi();
            ReloadState();
            playing = true;
            saveTimer = autoSaveSeconds;

            if (useCheck && !string.IsNullOrEmpty(checkName))
                Toast("Melanjutkan dari: " + checkName, 3f);
        }

        public void SaveProgress()
        {
            var b = new SaveBlob();
            b.flags.AddRange(flags);
            foreach (var it in items) b.items.Add(it.Id);
            b.objective = objective;

            var p = EnsurePlayerRoot();
            if (p != null)
            {
                b.hasPos = true;
                b.x = p.position.x; b.y = p.position.y; b.z = p.position.z;
                b.yaw = p.eulerAngles.y;
            }

            b.openDoors.AddRange(openDoors);
            b.talkLog.AddRange(talkLog);
            b.solvedLog.AddRange(solvedLog);

            b.hasCheck = hasCheckpoint;
            b.cx = checkPos.x; b.cy = checkPos.y; b.cz = checkPos.z;
            b.cyaw = checkYaw;
            b.checkName = checkName;
            b.playTime = playTime;

            PlayerPrefs.SetString(saveKey, JsonUtility.ToJson(b));
            PlayerPrefs.Save();
            saveTimer = autoSaveSeconds;
        }

        /// <summary>
        /// Pemain dicari sendiri kalau kolom Player Root dikosongkan. Tanpa ini,
        /// satu kolom kosong di Inspector membuat posisi tidak pernah ikut tersimpan,
        /// dan pemain selalu kembali ke titik awal scene setiap kali melanjutkan.
        /// </summary>
        public Transform EnsurePlayerRoot()
        {
            if (playerRoot != null) return playerRoot;

            var cc = FindObjectOfType<CharacterController>();
            if (cc != null) playerRoot = cc.transform;
            else
            {
                var cam = Camera.main;
                if (cam != null) playerRoot = cam.transform.root;
            }

            if (playerRoot != null && !warnedPlayerRoot)
            {
                warnedPlayerRoot = true;
                Debug.Log("[PuzzleToolkit] Player Root kosong, memakai '" + playerRoot.name +
                          "'. Isi kolom Player Root di Puzzle Runtime supaya pasti.", this);
            }
            return playerRoot;
        }

        /// <summary>
        /// Catat titik simpan di puzzle yang baru diselesaikan: posisi pemain saat itu,
        /// yang pasti berpijak di lantai dan menghadap ke puzzlenya.
        /// </summary>
        void RecordCheckpoint(string nodeName)
        {
            var p = EnsurePlayerRoot();
            if (p == null) return;
            hasCheckpoint = true;
            checkPos = p.position;
            checkYaw = p.eulerAngles.y;
            checkName = nodeName ?? "";
        }

        /// <summary>
        /// Pindahkan pemain ke satu titik dengan aman. Character Controller dimatikan
        /// sebentar, karena ia menolak perpindahan mendadak dan akan menarik pemain
        /// kembali ke tempat semula. Posisinya juga diturunkan ke lantai terdekat,
        /// supaya pemain tidak muncul melayang atau tertanam setengah badan.
        /// </summary>
        public void PlacePlayer(Vector3 pos, float yaw)
        {
            var p = EnsurePlayerRoot();
            if (p == null) return;

            RaycastHit hit;
            if (Physics.Raycast(pos + Vector3.up * 1.2f, Vector3.down, out hit, 6f,
                                ~0, QueryTriggerInteraction.Ignore))
                pos.y = hit.point.y + 0.06f;

            var cc = p.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            p.position = pos;
            p.rotation = Quaternion.Euler(0f, yaw, 0f);
            if (cc != null) cc.enabled = true;
        }

        void ReloadState()
        {
            RefreshInventory();
            RefreshObjective();
            if (StateReloaded != null) StateReloaded();
        }

        void CloseAllUi()
        {
            if (screen != null) { screen.Closed = null; CloseScreen(screen); }
            dialogQueue.Clear(); dialogDone.Clear();
            dialogActive = false;
            if (dialogPanel != null) dialogPanel.gameObject.SetActive(false);
            RefreshSkipButton();
        }

        // ------------------------------------------------------------ Flags & items
        public bool HasFlag(string f) { return !string.IsNullOrEmpty(f) && flags.Contains(f); }

        public void SetFlag(string f)
        {
            if (string.IsNullOrEmpty(f)) return;
            if (flags.Add(f) && FlagSet != null) FlagSet(f);
        }

        public bool HasItem(PuzzleItem it)
        {
            if (it == null) return false;
            for (int i = 0; i < items.Count; i++) if (items[i].Id == it.Id) return true;
            return false;
        }

        public void RegisterItem(PuzzleItem it)
        {
            if (it != null) registry[it.Id] = it;
        }

        public void AddItem(PuzzleItem it, bool silent)
        {
            if (it == null || HasItem(it)) return;
            RegisterItem(it);
            items.Add(it);
            RefreshInventory();
            if (!silent)
            {
                PlaySfx(Sfx.Pickup);
                Toast("Mendapat: " + it.Label, 2.5f);
                // Mengambil barang adalah kemajuan yang terasa. Kalau ini tidak ikut
                // disimpan, pemain yang berhenti setelah menyusuri satu ruangan akan
                // kembali dengan tangan kosong dan merasa usahanya hilang.
                if (autoSave && playing) SaveProgress();
            }
        }

        public void AddItem(PuzzleItem it) { AddItem(it, false); }

        public void RemoveItem(PuzzleItem it)
        {
            if (it == null) return;
            for (int i = items.Count - 1; i >= 0; i--)
                if (items[i].Id == it.Id) items.RemoveAt(i);
            if (selected != null && selected.Id == it.Id) selected = null;
            RefreshInventory();
        }

        public bool Combine(PuzzleItem a, PuzzleItem b)
        {
            if (a == null || b == null || settings.recipes == null) return false;
            foreach (var r in settings.recipes)
            {
                if (r == null || !r.Matches(a, b)) continue;
                if (r.consumeInputs) { RemoveItem(r.itemA); RemoveItem(r.itemB); }
                AddItem(r.result, true);
                PlaySfx(Sfx.Unlock);
                Toast(string.IsNullOrEmpty(r.message) ? "Item digabungkan: " + r.result.Label : r.message, 3.5f);
                if (autoSave) SaveProgress();
                return true;
            }
            PlaySfx(Sfx.Wrong);
            Toast("Kedua item ini tidak bisa digabungkan.", 2.5f);
            return false;
        }

        public bool Meets(PuzzleRequirement r, out string why)
        {
            why = null;
            if (r == null) return true;
            string msg = string.IsNullOrEmpty(r.lockedMessage) ? "Belum bisa dibuka sekarang." : r.lockedMessage;
            if (r.flags != null)
                foreach (var f in r.flags)
                    if (!string.IsNullOrEmpty(f) && !flags.Contains(f)) { why = msg; return false; }
            if (r.items != null)
                foreach (var it in r.items)
                    if (it != null && !HasItem(it)) { why = msg; return false; }
            return true;
        }

        /// <summary>Selesaikan sebuah langkah: konsumsi item, set flag, beri hadiah, simpan, tampilkan dialog.</summary>
        public void Complete(IPuzzleNode node)
        {
            var req = node.Requirement;
            var rw = node.Reward;
            if (req != null && req.consumeItems && req.items != null)
                foreach (var it in req.items) RemoveItem(it);

            SetFlag(node.NodeFlag);
            if (rw != null)
            {
                if (rw.flags != null) foreach (var f in rw.flags) SetFlag(f);
                if (rw.items != null) foreach (var it in rw.items) AddItem(it, false);
                if (!string.IsNullOrEmpty(rw.objective)) SetObjective(rw.objective);
                if (rw.clip != null) PlayClip(rw.clip);
            }
            if (PuzzleSolved != null) PuzzleSolved(node);
            var asItem = node as PuzzleInteractable;
            LogSolved(asItem != null ? asItem.LogName : node.NodeName,
                      rw != null ? rw.objective : null);
            RecordCheckpoint(node.NodeName);
            if (autoSave) SaveProgress();

            bool end = rw != null && rw.endsGame;

            // Waktu berhenti tepat saat puzzle terakhir selesai. Dialog penutup
            // sesudahnya tidak ikut dihitung, jadi pemain tidak kehilangan GOOD
            // ending hanya karena membaca pelan.
            if (end) timerStopped = true;

            if (rw != null && rw.dialog != null && rw.dialog.Length > 0) ShowDialog(rw.dialog, end ? (Action)EndGame : null);
            else if (end) EndGame();
        }

        void EndGame() { EndGameAs(null); }

        /// <summary>
        /// Tamatkan permainan sekarang juga, untuk mencoba ending di Play Mode.
        /// true = paksa GOOD ending, false = paksa BAD ending.
        /// </summary>
        public void FinishNow(bool good)
        {
            if (!playing) return;
            CloseAllUi();
            EndGameAs(good);
        }

        /// <summary>'forceGood' kosong = ending ditentukan dari waktu bermain.</summary>
        void EndGameAs(bool? forceGood)
        {
            if (!playing) return;     // jangan sampai tamat dua kali

            // Tamat. Simpanan dihapus supaya LANJUTKAN di Menu Utama mati sendiri:
            // melanjutkan permainan yang sudah selesai hanya memunculkan rumah kosong
            // tanpa satu pun teka-teki tersisa.
            playing = false;
            timerStopped = true;
            PlayerPrefs.DeleteKey(saveKey);
            PlayerPrefs.Save();

            float finalTime = playTime;
            bool good = forceGood.HasValue ? forceGood.Value : IsOnGoodPace;
            lastEndingGood = good;

            // Tamat dengan ending apa pun membuka GALERI untuk seterusnya.
            bool galleryNew = VanceGallery.Unlock() && VanceGallery.Count(settings) > 0;

            if (GameCompleted != null) GameCompleted();
            if (onGameCompleted != null) onGameCompleted.Invoke();
            if (EndingReached != null) EndingReached(good);
            if (good) { if (onGoodEnding != null) onGoodEnding.Invoke(); }
            else if (onBadEnding != null) onBadEnding.Invoke();

            string track = good ? settings.goodEndingTrack : settings.badEndingTrack;
            if (!string.IsNullOrEmpty(track) && MusicPlayer.I != null) MusicPlayer.I.Play(track);

            // BAD ending tanpa epilog sendiri memakai epilog GOOD, supaya tidak
            // ada ending yang tiba-tiba berhenti tanpa penutup.
            DialogLine[] epilogue = settings.epilogue;
            if (!good && HasLines(settings.badEpilogue)) epilogue = settings.badEpilogue;

            Action showEnd = () =>
            {
                var s = new EndingScreen(good,
                    good ? settings.goodEndingTitle : settings.badEndingTitle,
                    good ? settings.endText : settings.badEndText,
                    finalTime, good ? null : GoodEndingHint(),
                    useLeaderboard ? "LANJUT" : EndButtonLabel(),
                    galleryNew ? "BARU: GALERI terbuka di Menu Utama" : null);
                s.Closed = () =>
                {
                    if (useLeaderboard) OpenNameEntry(finalTime, good);
                    else FinishToMenu();
                };
                OpenScreen(s);
            };

            Action afterFade = () =>
            {
                if (HasLines(epilogue)) ShowDialog(epilogue, showEnd);
                else showEnd();
            };

            // Layar menghitam dulu, baru epilog dibacakan di atasnya.
            if (blackoutPrologue) FadeToBlack(fadeOutSeconds, afterFade);
            else afterFade();
        }

        static bool HasLines(DialogLine[] lines)
        {
            if (lines == null) return false;
            foreach (var l in lines)
                if (l != null && !string.IsNullOrEmpty(l.text)) return true;
            return false;
        }

        /// <summary>Kalimat di layar BAD ending yang memberi tahu cara mendapat GOOD ending.</summary>
        string GoodEndingHint()
        {
            if (!settings.showGoodEndingHint) return null;
            float limit = settings.GoodEndingSeconds;
            if (limit <= 0f) return null;

            float minutes = settings.goodEndingMinutes;
            string when = Mathf.Approximately(minutes, Mathf.Round(minutes))
                ? Mathf.RoundToInt(minutes) + " menit"
                : VanceLeaderboard.FormatTime(limit);
            string title = string.IsNullOrEmpty(settings.goodEndingTitle) ? "GOOD ENDING" : settings.goodEndingTitle;
            return "Tamatkan dalam " + when + " untuk melihat " + title + ".";
        }

        string EndButtonLabel() { return returnToMenuOnEnd ? "KE MENU UTAMA" : "SELESAI"; }

        /// <summary>Layar tulis nama, lalu papan skor dengan baris pemain disorot.</summary>
        void OpenNameEntry(float time, bool good)
        {
            var n = new NameEntryScreen(time, good, good ? settings.goodEndingTitle : settings.badEndingTitle);
            n.Closed = () =>
            {
                int rank = VanceLeaderboard.Add(n.EnteredName, time, good);
                var lb = new LeaderboardScreen(rank, true, EndButtonLabel());
                lb.Closed = FinishToMenu;
                OpenScreen(lb);
            };
            OpenScreen(n);
        }

        /// <summary>Setelah layar TAMAT ditutup: kembali ke Menu Utama.</summary>
        void FinishToMenu()
        {
            if (!returnToMenuOnEnd) { SetBlackout(false); return; }
            if (ReturnToMenu != null) ReturnToMenu();
            else SetBlackout(false);   // tidak ada menu di scene ini
        }

        // ------------------------------------------------------------ Layar cutscene
        /// <summary>
        /// Latar cutscene: bukan hitam pekat, tapi ruangan gelap bergradasi dengan
        /// cahaya hangat yang bergerak pelan, supaya prolog dan epilog terasa seperti
        /// adegan, bukan layar mati. Isi 'Cutscene Backdrop' kalau mau pakai gambar
        /// sendiri; kalau kosong, latarnya dibuat dari kode.
        /// </summary>
        void BuildCutsceneLayer(RectTransform root)
        {
            cutsceneRoot = UiKit.Rect(root, "Cutscene");
            UiKit.Fill(cutsceneRoot);
            cutsceneGroup = cutsceneRoot.gameObject.AddComponent<CanvasGroup>();
            cutsceneGroup.alpha = 0f;
            cutsceneGroup.blocksRaycasts = false;
            cutsceneGroup.interactable = false;

            // Warna dasar. Alpha dipaksa 1 supaya scene 3D tidak menembus.
            var bas = UiKit.Img(cutsceneRoot, "Base",
                new Color(cutsceneColor.r, cutsceneColor.g, cutsceneColor.b, 1f));
            UiKit.Fill(bas.rectTransform);
            bas.raycastTarget = false;

            if (cutsceneBackdrop != null)
            {
                cutsceneBackdrop.wrapMode = TextureWrapMode.Clamp;
                var rect = UiKit.Rect(cutsceneRoot, "Backdrop");
                UiKit.Fill(rect);
                cutsceneRaw = rect.gameObject.AddComponent<RawImage>();
                cutsceneRaw.texture = cutsceneBackdrop;
                cutsceneRaw.color = new Color(0.8f, 0.78f, 0.75f, 1f);
                cutsceneRaw.raycastTarget = false;
            }
            else
            {
                // Gradasi dari bawah: lantai gelap, langit-langit sedikit lebih terang.
                var grad = UiKit.Img(cutsceneRoot, "Gradient", new Color(0f, 0f, 0f, 0.55f));
                grad.sprite = UiKit.GradientSprite(false);
                grad.raycastTarget = false;
                UiKit.Fill(grad.rectTransform);
            }

            if (cutsceneGlow > 0.001f)
            {
                // SATU cahaya saja, besar dan lembut, agak ke bawah-tengah seperti
                // lampu jalan yang jauh. Dua cahaya atau berkas miring membuat layar
                // terlihat belang; satu sumber jauh lebih tenang dan rapi.
                var g = UiKit.Img(cutsceneRoot, "Glow",
                    new Color(0.60f, 0.46f, 0.24f, 0.9f * cutsceneGlow));
                g.sprite = UiKit.GlowSprite();
                g.raycastTarget = false;
                glowWarm = g.rectTransform;
                glowImg = g;
                glowAlpha = g.color.a;
                // Pusatnya di atas panel dialog, supaya cahayanya benar-benar terlihat
                // dan tidak separuh tertutup teks.
                UiKit.Set(glowWarm, new Vector2(0.02f, 0.05f), new Vector2(0.98f, 1.05f));
            }

            if (cutsceneDust > 0) BuildDust();

            var vig = UiKit.Img(cutsceneRoot, "Vignette", new Color(0f, 0f, 0f, 0.62f));
            vig.sprite = UiKit.VignetteSprite();
            vig.raycastTarget = false;
            UiKit.Fill(vig.rectTransform);

            if (cutsceneGrain > 0.001f) BuildGrain();

            cutsceneRoot.gameObject.SetActive(false);
        }

        /// <summary>
        /// Butiran debu. Sengaja kecil dan samar: yang dicari kesan udara berdebu
        /// tertimpa cahaya, bukan titik putih yang terlihat satu per satu. Semuanya
        /// berada di bagian tengah layar, menjauh dari sudut yang sudah gelap.
        /// </summary>
        void BuildDust()
        {
            int n = Mathf.Clamp(cutsceneDust, 1, 24);
            dustRects = new RectTransform[n];
            dustImgs = new Image[n];
            dustPos = new Vector2[n];
            dustRise = new float[n];
            dustSway = new float[n];
            dustPhase = new float[n];

            var holder = UiKit.Rect(cutsceneRoot, "Dust");
            UiKit.Fill(holder);

            for (int i = 0; i < n; i++)
            {
                float size = UnityEngine.Random.Range(2.5f, 5f);
                var d = UiKit.Circle(holder, "Mote", new Color(1f, 0.96f, 0.88f, 0.1f));
                d.raycastTarget = false;

                dustPos[i] = new Vector2(
                    UnityEngine.Random.Range(0.18f, 0.82f),
                    UnityEngine.Random.Range(0.18f, 0.82f));
                UiKit.Mid(d.rectTransform, dustPos[i], new Vector2(size, size));

                dustRects[i] = d.rectTransform;
                dustImgs[i] = d;
                dustRise[i] = UnityEngine.Random.Range(0.004f, 0.012f);
                dustSway[i] = UnityEngine.Random.Range(0.003f, 0.009f);
                dustPhase[i] = UnityEngine.Random.Range(0f, 10f);
            }
        }

        /// <summary>
        /// Bintik film tua. Teksturnya dibuat sendiri saat permainan mulai, lalu
        /// diulang sebesar satu titik per piksel layar supaya terlihat halus, bukan
        /// kotak-kotak. Nilai alpha-nya sengaja kecil: bintik film yang bagus itu
        /// baru terasa kalau dimatikan, bukan yang langsung terlihat.
        /// </summary>
        void BuildGrain()
        {
            const int N = 128;
            var tex = new Texture2D(N, N, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Bilinear;
            var px = new Color32[N * N];
            for (int i = 0; i < px.Length; i++)
            {
                // Dua kali undi lalu dirata-rata: sebagian besar titik jadi lemah,
                // yang terang hanya sesekali. Undi tunggal membuat layar penuh semut.
                float v = (UnityEngine.Random.value + UnityEngine.Random.value) * 0.5f;
                px[i] = new Color32(255, 250, 242, (byte)(v * v * 70f));
            }
            tex.SetPixels32(px);
            tex.Apply(false, false);

            var r = UiKit.Rect(cutsceneRoot, "Grain");
            UiKit.Fill(r);
            grainRaw = r.gameObject.AddComponent<RawImage>();
            grainRaw.texture = tex;
            grainRaw.color = new Color(1f, 1f, 1f, 0.16f * Mathf.Clamp01(cutsceneGrain));
            grainRaw.raycastTarget = false;

            // Satu titik tekstur kira-kira satu piksel layar.
            float tiles = Mathf.Max(4f, Screen.width / (float)N);
            grainRaw.uvRect = new Rect(0f, 0f, tiles, tiles * 0.6f);
        }

        /// <summary>
        /// Gerakan pelan latar cutscene. Jalan di waktu nyata supaya tetap bergerak
        /// walaupun permainan sedang dijeda.
        /// </summary>
        void DriftCutscene()
        {
            if (cutsceneRoot == null || !cutsceneRoot.gameObject.activeSelf) return;

            float dt = Time.unscaledDeltaTime;

            // Bintik film diganti beberapa kali per detik, bukan tiap frame: itu
            // yang membuatnya terasa seperti film, bukan seperti layar rusak.
            if (grainRaw != null)
            {
                grainTimer -= dt;
                if (grainTimer <= 0f)
                {
                    grainTimer = 0.07f;
                    var u = grainRaw.uvRect;
                    grainRaw.uvRect = new Rect(UnityEngine.Random.value * 10f,
                                               UnityEngine.Random.value * 10f, u.width, u.height);
                }
            }

            // Debu tetap melayang walaupun latarnya disetel diam, karena justru
            // debulah yang membuat adegan terasa bernyawa.
            if (dustRects != null)
            {
                for (int i = 0; i < dustRects.Length; i++)
                {
                    var r = dustRects[i];
                    if (r == null) continue;

                    dustPhase[i] += dt;

                    // Melayang naik di dalam bagian tengah layar saja, lalu muncul
                    // lagi dari bawah bagian itu.
                    // Naik 23-69 piksel per detik pada layar 720: cukup untuk terlihat
                    // melayang, belum sampai terlihat seperti salju yang jatuh terbalik.
                    float y = dustPos[i].y + dustRise[i] * dt * 8f;
                    if (y > 0.84f) y = 0.16f;
                    dustPos[i].y = y;

                    float x = dustPos[i].x + Mathf.Sin(dustPhase[i] * 0.5f) * dustSway[i] * dt * 8f;
                    dustPos[i].x = Mathf.Clamp(x, 0.14f, 0.86f);

                    r.anchorMin = dustPos[i];
                    r.anchorMax = dustPos[i];

                    // Muncul dan hilang pelan di ujung-ujung lintasannya, jadi tidak
                    // ada butiran yang tiba-tiba hadir atau lenyap begitu saja.
                    float edge = Mathf.InverseLerp(0.16f, 0.30f, y) *
                                 Mathf.InverseLerp(0.84f, 0.70f, y);
                    var c = dustImgs[i].color;
                    c.a = Mathf.Lerp(0.05f, 0.21f, 0.5f + 0.5f * Mathf.Sin(dustPhase[i] * 0.9f + i)) * edge;
                    dustImgs[i].color = c;
                }
            }

            if (cutsceneDrift <= 0.0001f) return;

            // Satu putaran penuh sekitar 14 detik pada nilai bawaan. Lebih lambat
            // dari itu dan gerakannya tidak terbaca sama sekali oleh mata.
            driftPhase += dt * cutsceneDrift * 3.2f;
            float s = Mathf.Sin(driftPhase * Mathf.PI * 2f);

            // Sumbu kedua sengaja berperiode ganjil terhadap yang pertama, supaya
            // lintasan cahaya tidak pernah mengulang jalur yang sama persis.
            float s2 = Mathf.Sin(driftPhase * Mathf.PI * 2f * 0.63f + 1.1f);

            if (cutsceneRaw != null)
            {
                // Gambar diperbesar sedikit lalu digeser, jadi tidak ada tepi kosong.
                cutsceneRaw.uvRect = new Rect(0.03f + s * 0.03f, 0.02f + s2 * 0.018f, 0.94f, 0.96f);
            }

            if (glowWarm != null)
            {
                // Bergeser mendatar dan tegak sekaligus, lalu terang-redup pelan.
                // Nyala yang naik-turun inilah yang paling terbaca sebagai "hidup".
                float dx = s * 0.05f, dy = s2 * 0.035f;
                UiKit.Set(glowWarm,
                    new Vector2(0.02f + dx, 0.05f + dy), new Vector2(0.98f + dx, 1.05f + dy));

                if (glowImg != null)
                {
                    var gc = glowImg.color;
                    gc.a = glowAlpha * (0.82f + 0.18f * s2);
                    glowImg.color = gc;
                }
            }
        }

        /// <summary>Tampilkan atau bersihkan layar cutscene seketika, tanpa animasi.</summary>
        public void SetBlackout(bool on)
        {
            if (cutsceneGroup == null) return;
            StopFade();
            cutsceneGroup.alpha = on ? 1f : 0f;
            cutsceneRoot.gameObject.SetActive(on);
        }

        /// <summary>Memudar dari hitam ke permainan.</summary>
        public void FadeFromBlack(float seconds, Action done) { Fade(1f, 0f, seconds, done); }

        /// <summary>Memudar dari permainan ke hitam.</summary>
        public void FadeToBlack(float seconds, Action done) { Fade(0f, 1f, seconds, done); }

        void StopFade()
        {
            if (fadeRoutine != null) { StopCoroutine(fadeRoutine); fadeRoutine = null; }
        }

        void Fade(float from, float to, float seconds, Action done)
        {
            if (cutsceneGroup == null) { if (done != null) done(); return; }
            StopFade();
            cutsceneRoot.gameObject.SetActive(true);
            if (!isActiveAndEnabled || seconds <= 0.01f)
            {
                cutsceneGroup.alpha = to;
                cutsceneRoot.gameObject.SetActive(to > 0.001f);
                if (done != null) done();
                return;
            }
            fadeRoutine = StartCoroutine(FadeRoutine(from, to, seconds, done));
        }

        IEnumerator FadeRoutine(float from, float to, float seconds, Action done)
        {
            float t = 0f;
            while (t < 1f)
            {
                // unscaled: tetap berjalan walaupun permainan sedang dijeda
                t += Time.unscaledDeltaTime / seconds;
                cutsceneGroup.alpha = Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t)));
                yield return null;
            }
            cutsceneGroup.alpha = to;
            cutsceneRoot.gameObject.SetActive(to > 0.001f);
            fadeRoutine = null;
            if (done != null) done();
        }

        public void SetObjective(string text)
        {
            objective = text ?? "";
            RefreshObjective();
            if (ObjectiveChanged != null) ObjectiveChanged();
        }

        // ------------------------------------------------------------ Screens
        public void OpenScreen(PuzzleScreen s)
        {
            if (s == null) return;
            if (screen != null) CloseScreen(screen);
            screen = s;
            s.Build(screenRoot, this);
            PlaySfx(Sfx.Click);
        }

        public void CloseScreen(PuzzleScreen s)
        {
            if (s == null || screen != s) return;
            screen = null;
            var go = s.RootObject;
            if (go != null) Destroy(go);
            s.RaiseClosed();
        }

        // ------------------------------------------------------------ Dialog
        public void ShowDialog(IList<DialogLine> lines, Action done)
        {
            bool any = false;
            if (lines != null)
                foreach (var l in lines)
                    if (l != null && !string.IsNullOrEmpty(l.text)) { dialogQueue.Enqueue(l); any = true; }
            if (!any) { if (done != null) done(); return; }
            if (done != null) dialogDone.Add(done);
            if (!dialogActive)
            {
                dialogActive = true;
                dialogPanel.gameObject.SetActive(true);
                NextLine();
            }
            else RefreshSkipButton();      // baris baru menyusul percakapan yang sedang tampil
        }

        /// <summary>
        /// Lewati sisa percakapan yang sedang tampil. Semua baris yang dilewati tetap
        /// dicatat di LOG, dan apa pun yang menunggu percakapan ini selesai (hadiah,
        /// epilog, layar berikutnya) tetap berjalan seperti biasa.
        /// </summary>
        public void SkipDialog()
        {
            if (!dialogActive) return;
            PlaySfx(Sfx.Click);
            while (dialogQueue.Count > 0)
            {
                var l = dialogQueue.Dequeue();
                if (l != null) LogTalk(l.speaker, l.text);
            }
            NextLine();
        }

        /// <summary>Tombol lewati hanya tampil kalau masih ada baris berikutnya.</summary>
        void RefreshSkipButton()
        {
            if (skipButton == null) return;
            bool show = showSkipButton && dialogActive && dialogQueue.Count > 0;
            if (skipButton.activeSelf != show) skipButton.SetActive(show);
        }

        public void Say(string speaker, string text, Action done)
        {
            ShowDialog(new[] { new DialogLine(speaker, text) }, done);
        }

        void NextLine()
        {
            if (dialogQueue.Count == 0)
            {
                dialogActive = false;
                dialogPanel.gameObject.SetActive(false);
                RefreshSkipButton();
                var list = new List<Action>(dialogDone);
                dialogDone.Clear();
                foreach (var a in list) a();
                return;
            }
            var l = dialogQueue.Dequeue();
            RefreshSkipButton();

            bool hasPortrait = l.portrait != null;
            portrait.gameObject.SetActive(hasPortrait);
            if (hasPortrait) portrait.sprite = l.portrait;
            float left = hasPortrait ? 0.15f : 0.03f;
            var sa = speakerText.rectTransform; sa.anchorMin = new Vector2(left, sa.anchorMin.y);
            var ba = bodyText.rectTransform; ba.anchorMin = new Vector2(left, ba.anchorMin.y);

            LogTalk(l.speaker, l.text);

            speakerText.text = l.speaker ?? "";
            speakerText.gameObject.SetActive(!string.IsNullOrEmpty(l.speaker));
            bodyText.text = l.text;
            bodyText.fontStyle = string.IsNullOrEmpty(l.speaker) ? FontStyle.Italic : FontStyle.Normal;
        }

        // ------------------------------------------------------------ Catatan perjalanan
        /// <summary>Catat satu baris percakapan.</summary>
        /// <summary>
        /// Pemisah dua bagian satu catatan. Catatan disimpan terpisah, bukan sebagai
        /// teks berwarna yang sudah jadi, supaya warnanya bisa Anda ubah kapan saja
        /// dan catatan lama ikut berubah, bukan hanya yang baru.
        /// </summary>
        public const char LogSep = '\u0001';

        public void LogTalk(string speaker, string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            Add(talkLog, (speaker ?? "") + LogSep + text);
        }

        /// <summary>Catat satu puzzle yang selesai, berikut tujuan berikutnya kalau ada.</summary>
        public void LogSolved(string nodeName, string nextObjective)
        {
            if (string.IsNullOrEmpty(nodeName)) return;
            Add(solvedLog, nodeName + LogSep + (nextObjective ?? ""));
        }

        /// <summary>
        /// Tambah satu catatan, dan buang yang paling lama kalau sudah melewati batas.
        /// Tanpa batas, permainan panjang membuat file simpanan terus membengkak dan
        /// makin lama ditulis tiap kali menyimpan otomatis.
        /// </summary>
        void Add(List<string> list, string line)
        {
            list.Add(line);
            int max = Mathf.Max(20, journalLimit);
            if (list.Count > max) list.RemoveRange(0, list.Count - max);
        }

        /// <summary>Buka layar catatan. Bisa dipanggil dari tombol mana pun.</summary>
        public void OpenJournal()
        {
            if (screen != null) return;          // sudah ada layar lain terbuka
            var j = new JournalScreen(talkLog, solvedLog);
            j.Title = string.IsNullOrEmpty(journalLabel) ? "LOG" : journalLabel;
            j.speakerColor = logSpeakerColor;
            j.textColor = logTextColor;
            j.solvedColor = logSolvedColor;
            j.objectiveColor = logObjectiveColor;
            OpenScreen(j);
        }

        public IReadOnlyList<string> TalkLog { get { return talkLog; } }
        public IReadOnlyList<string> SolvedLog { get { return solvedLog; } }

        // ------------------------------------------------------------ HUD helpers
        public void Toast(string msg, float seconds)
        {
            if (string.IsNullOrEmpty(msg)) return;
            toastText.text = msg;
            toastText.gameObject.SetActive(true);
            toastTimer = seconds;
        }

        public void Toast(string msg) { Toast(msg, 2.5f); }

        public void SetPrompt(string text, Action onTap)
        {
            currentPrompt = text;
            promptAction = onTap;
            if (!string.IsNullOrEmpty(text)) promptText.text = text;
        }

        /// <summary>
        /// Tambahkan tombol di sisi kanan bawah layar (untuk mobile): SENTER, JONGKOK, dan sebagainya.
        /// Kembaliannya bisa dipakai untuk mengganti teksnya:
        ///     go.GetComponentInChildren&lt;Text&gt;().text = "SENTER ON";
        /// </summary>
        public GameObject AddHudButton(string label, Action onTap)
        {
            var b = UiKit.Btn(toolBar, "", onTap, new Color(0.1f, 0.1f, 0.12f, 0.85f), 24);
            var rt = (RectTransform)b.transform;
            rt.sizeDelta = new Vector2(170f, 64f);
            var le = b.gameObject.AddComponent<LayoutElement>();
            le.preferredWidth = 170f; le.preferredHeight = 64f;
            UiKit.Label(b.transform, label, 26, TextAnchor.MiddleCenter, UiKit.TextCol);
            return b.gameObject;
        }

        public void RemoveHudButton(GameObject button)
        {
            if (button != null) Destroy(button);
        }

        /// <summary>Lama: tetap ada agar kode yang sudah memanggilnya tidak rusak.</summary>
        public GameObject SetToolButton(string label, Action onTap)
        {
            return onTap == null ? null : AddHudButton(label, onTap);
        }

        void RefreshObjective()
        {
            if (objectiveText != null)
                objectiveText.text = string.IsNullOrEmpty(objective) ? "" : "TUJUAN: " + objective;
        }

        void OnSlot(PuzzleItem it)
        {
            if (IsBusy) return;
            PlaySfx(Sfx.Click);
            if (selected == null)
            {
                selected = it;
                string d = string.IsNullOrEmpty(it.description) ? "" : "\n" + it.description;
                Toast(it.Label + d, 4f);
            }
            else if (selected.Id == it.Id) selected = null;
            else
            {
                var a = selected;
                selected = null;
                Combine(a, it);
            }
            RefreshInventory();
            if (ItemsChanged != null) ItemsChanged();
        }

        void RefreshInventory()
        {
            if (invBar == null) return;
            for (int i = invBar.childCount - 1; i >= 0; i--) Destroy(invBar.GetChild(i).gameObject);
            foreach (var it in items)
            {
                var item = it;
                bool sel = selected != null && selected.Id == item.Id;
                var b = UiKit.Btn(invBar, "", () => OnSlot(item), sel ? UiKit.Accent : UiKit.BtnCol, 16);
                var rt = (RectTransform)b.transform;
                rt.sizeDelta = new Vector2(100f, 100f);

                var icon = UiKit.Img(b.transform, "Icon", item.icon != null ? Color.white : item.color);
                UiKit.Set(icon.rectTransform, new Vector2(0.14f, 0.3f), new Vector2(0.86f, 0.9f));
                icon.raycastTarget = false;
                if (item.icon != null) { icon.sprite = item.icon; icon.preserveAspect = true; }

                var lb = UiKit.Label(b.transform, item.Label, 16, TextAnchor.LowerCenter, sel ? Color.black : UiKit.TextCol);
                UiKit.Set(lb.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0.3f));
            }
            if (ItemsChanged != null) ItemsChanged();
        }

        // ------------------------------------------------------------ Misc
        public void Delay(float seconds, Action a)
        {
            StartCoroutine(DelayRoutine(seconds, a));
        }

        IEnumerator DelayRoutine(float s, Action a)
        {
            yield return new WaitForSecondsRealtime(s);
            if (a != null) a();
        }

        // ------------------------------------------------------------ Audio
        public void PlaySfx(Sfx s)
        {
            AudioClip c;
            if (sfxSource != null && clips.TryGetValue(s, out c)) sfxSource.PlayOneShot(c, sfxVolume * VanceAudio.Sfx);
        }

        public void PlayClip(AudioClip c)
        {
            if (sfxSource != null && c != null) sfxSource.PlayOneShot(c, VanceAudio.Sfx);
        }

        void BuildAudio()
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;

            // Tiga tingkat: kolom di komponen ini menang, lalu Audio Bank, lalu nada
            // bawaan toolkit. Jadi game tidak pernah bisu walau belum ada file suara.
            var bk = AudioBank.Current;
            clips[Sfx.Click] = Sound(clickClip, bk != null ? bk.click : null, "click", 0.05f, 900f);
            clips[Sfx.Pickup] = Sound(pickupClip, bk != null ? bk.pickup : null, "pickup", 0.25f, 520f, 700f, 880f);
            clips[Sfx.Unlock] = Sound(unlockClip, bk != null ? bk.unlock : null, "unlock", 0.35f, 400f, 600f, 800f, 1000f);
            clips[Sfx.Locked] = Sound(lockedClip, bk != null ? bk.locked : null, "locked", 0.2f, 150f, 120f);
            clips[Sfx.Wrong] = Sound(wrongClip, bk != null ? bk.wrong : null, "wrong", 0.3f, 200f, 140f);
            clips[Sfx.Success] = Sound(successClip, bk != null ? bk.success : null, "success", 0.5f, 523f, 659f, 784f, 1047f);

            BuildAmbience(bk);
        }

        AudioClip Sound(AudioClip own, AudioClip fromBank, string name, float len, params float[] freq)
        {
            if (own != null) return own;
            if (fromBank != null) return fromBank;
            return Tone(name, len, freq);
        }

        /// <summary>
        /// Suara ruangan dari Audio Bank: angin, derit rumah tua, hujan di luar.
        /// Berbunyi terus dan ikut mengecil saat dialog atau puzzle terbuka, sama
        /// seperti musik, supaya percakapan tetap jelas terdengar.
        /// </summary>
        void BuildAmbience(AudioBank bk)
        {
            if (bk == null || bk.ambience == null) return;
            ambienceSource = gameObject.AddComponent<AudioSource>();
            ambienceSource.clip = bk.ambience;
            ambienceSource.loop = true;
            ambienceSource.playOnAwake = false;
            ambienceSource.spatialBlend = 0f;
            ambienceBase = bk.ambienceVolume;
            ambienceSource.volume = ambienceBase * VanceAudio.Sfx;
            ambienceSource.Play();
        }

        void TickAmbience()
        {
            if (ambienceSource == null) return;
            float target = ambienceBase * VanceAudio.Sfx * (IsBusy ? 0.35f : 1f);
            ambienceSource.volume = Mathf.MoveTowards(ambienceSource.volume, target,
                                                      Time.unscaledDeltaTime * 1.5f);
        }

        static AudioClip Tone(string name, float seconds, params float[] freqs)
        {
            const int rate = 22050;
            int n = (int)(rate * seconds);
            var data = new float[n];
            for (int i = 0; i < n; i++)
            {
                int seg = Mathf.Min(freqs.Length - 1, (int)((float)i / n * freqs.Length));
                float t = i / (float)rate;
                float env = Mathf.Clamp01(1f - (float)i / n);
                data[i] = Mathf.Sin(2f * Mathf.PI * freqs[seg] * t) * 0.3f * env;
            }
            var c = AudioClip.Create(name, n, 1, rate, false);
            c.SetData(data, 0);
            return c;
        }

        // ------------------------------------------------------------ UI build
        void BuildUi()
        {
            var go = new GameObject("PuzzleCanvas");
            go.transform.SetParent(transform, false);
            canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 500;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 1f;
            go.AddComponent<GraphicRaycaster>();
            var root = (RectTransform)go.transform;

            // lapisan gelap untuk pengaturan Kecerahan (di bawah semua UI)
            darkOverlay = UiKit.Img(root, "BrightnessOverlay", new Color(0f, 0f, 0f, 0f));
            UiKit.Fill(darkOverlay.rectTransform);
            darkOverlay.raycastTarget = false;

            // HUD
            hudRoot = UiKit.Rect(root, "HUD");
            UiKit.Fill(hudRoot);

            objectiveText = UiKit.Label(hudRoot, "", 24, TextAnchor.UpperLeft, UiKit.TextCol);
            UiKit.Place(objectiveText.rectTransform, new Vector2(0f, 1f), new Vector2(20f, -16f), new Vector2(700f, 70f));
            objectiveText.rectTransform.anchorMax = objectiveText.rectTransform.anchorMin;

            // Waktu bermain, di kanan atas tepat di sebelah kiri tombol jeda.
            timerText = UiKit.Label(hudRoot, "", 26, TextAnchor.MiddleRight, UiKit.TextCol);
            UiKit.Place(timerText.rectTransform, new Vector2(1f, 1f), new Vector2(-112f, -30f), new Vector2(240f, 44f));
            timerText.resizeTextForBestFit = false;
            var tsh = timerText.gameObject.AddComponent<Shadow>();
            tsh.effectColor = new Color(0f, 0f, 0f, 0.85f);
            tsh.effectDistance = new Vector2(2f, -2f);
            timerText.gameObject.SetActive(false);

            var dot = UiKit.Circle(hudRoot, "Crosshair", crosshairColor);
            UiKit.Mid(dot.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(crosshairSize, crosshairSize));
            crosshair = dot.gameObject;
            crosshairImg = dot;

            invBar = UiKit.Rect(hudRoot, "Inventory");
            invBar.anchorMin = new Vector2(0.12f, 0f); invBar.anchorMax = new Vector2(0.88f, 0f);
            invBar.pivot = new Vector2(0.5f, 0f);
            invBar.anchoredPosition = new Vector2(0f, 10f);
            invBar.sizeDelta = new Vector2(0f, 110f);
            var lay = invBar.gameObject.AddComponent<HorizontalLayoutGroup>();
            lay.childAlignment = TextAnchor.MiddleCenter;
            lay.spacing = 10f;
            lay.childControlWidth = false; lay.childControlHeight = false;
            lay.childForceExpandWidth = false; lay.childForceExpandHeight = false;

            var pb = UiKit.Btn(hudRoot, "", () => { if (promptAction != null) promptAction(); }, new Color(0.1f, 0.1f, 0.12f, 0.85f), 28);
            UiKit.Place((RectTransform)pb.transform, new Vector2(0.5f, 0f), new Vector2(0f, 135f), new Vector2(560f, 66f));
            promptText = UiKit.Label(pb.transform, "", 30, TextAnchor.MiddleCenter, UiKit.Accent);
            promptButton = pb.gameObject;
            promptButton.SetActive(false);

            toolBar = UiKit.Rect(hudRoot, "ToolButtons");
            UiKit.Place(toolBar, new Vector2(1f, 0f), new Vector2(-24f, 135f), new Vector2(170f, 0f));
            var vl = toolBar.gameObject.AddComponent<VerticalLayoutGroup>();
            vl.spacing = 10f;
            vl.childAlignment = TextAnchor.LowerRight;
            vl.childControlWidth = false; vl.childControlHeight = false;
            vl.childForceExpandWidth = false; vl.childForceExpandHeight = false;
            var fit = toolBar.gameObject.AddComponent<ContentSizeFitter>();
            fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Layar cutscene. Dibuat setelah HUD supaya menutupinya, dan sebelum
            // panel dialog supaya dialog tetap terbaca di atasnya.
            BuildCutsceneLayer(root);

            // Dialog
            var dp = UiKit.Img(root, "Dialog", new Color(0.05f, 0.05f, 0.07f, 0.92f));
            dialogPanel = dp.rectTransform;
            UiKit.Set(dialogPanel, new Vector2(0.08f, 0.04f), new Vector2(0.92f, 0.3f));
            var dbtn = dp.gameObject.AddComponent<Button>();
            dbtn.targetGraphic = dp;
            var nv = dbtn.navigation; nv.mode = Navigation.Mode.None; dbtn.navigation = nv;
            dbtn.onClick.AddListener(() => { PlaySfx(Sfx.Click); NextLine(); });
            portrait = UiKit.Img(dialogPanel, "Portrait", Color.white);
            portrait.preserveAspect = true;
            portrait.raycastTarget = false;
            UiKit.Set(portrait.rectTransform, new Vector2(0.015f, 0.08f), new Vector2(0.13f, 0.95f));
            portrait.gameObject.SetActive(false);

            speakerText = UiKit.Label(dialogPanel, "", 28, TextAnchor.UpperLeft, UiKit.Accent);
            UiKit.Set(speakerText.rectTransform, new Vector2(0.03f, 0.72f), new Vector2(0.97f, 0.97f));
            bodyText = UiKit.Label(dialogPanel, "", 30, TextAnchor.UpperLeft, UiKit.TextCol);
            UiKit.Set(bodyText.rectTransform, new Vector2(0.03f, 0.12f), new Vector2(0.97f, 0.72f));
            var hint = UiKit.Label(dialogPanel, "ketuk untuk lanjut", 18, TextAnchor.LowerRight, new Color(0.6f, 0.58f, 0.55f));
            UiKit.Set(hint.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.98f, 0.14f));

            // Tombol LEWATI, menempel di atas sudut kanan kotak dialog. Ia anak dari
            // kotak dialog, jadi ketukannya tidak ikut dihitung sebagai "lanjut".
            var sk = UiKit.Btn(dialogPanel, "", SkipDialog, new Color(0.05f, 0.05f, 0.07f, 0.92f), 0);
            var skr = (RectTransform)sk.transform;
            skr.anchorMin = new Vector2(1f, 1f);
            skr.anchorMax = new Vector2(1f, 1f);
            skr.pivot = new Vector2(1f, 0f);
            skr.anchoredPosition = new Vector2(0f, 10f);
            skr.sizeDelta = new Vector2(190f, 54f);
            var skl = UiKit.Label(sk.transform, string.IsNullOrEmpty(skipLabel) ? "LEWATI" : skipLabel,
                                  24, TextAnchor.MiddleCenter, UiKit.TextCol);
            UiKit.Set(skl.rectTransform, new Vector2(0.06f, 0f), new Vector2(0.78f, 1f));
            var chev = UiKit.Img(sk.transform, "Chevron", UiKit.Accent);
            chev.sprite = UiKit.BackIconSprite();
            chev.preserveAspect = true;
            chev.raycastTarget = false;
            chev.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 180f);   // menghadap kanan
            UiKit.Place(chev.rectTransform, new Vector2(1f, 0.5f), new Vector2(-18f, 0f), new Vector2(18f, 18f));
            skipButton = sk.gameObject;
            skipButton.SetActive(false);

            dialogPanel.gameObject.SetActive(false);

            // Layar puzzle
            screenRoot = UiKit.Rect(root, "Screens");
            UiKit.Fill(screenRoot);

            // Toast (paling atas)
            toastText = UiKit.Label(root, "", 28, TextAnchor.MiddleCenter, Color.white);
            UiKit.Set(toastText.rectTransform, new Vector2(0.2f, 0.78f), new Vector2(0.8f, 0.92f));
            var bg = toastText.gameObject.AddComponent<Shadow>();
            bg.effectColor = new Color(0f, 0f, 0f, 0.9f);
            toastText.gameObject.SetActive(false);
        }
    }
}
