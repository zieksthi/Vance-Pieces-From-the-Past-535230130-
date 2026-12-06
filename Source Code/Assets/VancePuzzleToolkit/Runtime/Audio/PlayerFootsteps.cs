using System;
using UnityEngine;
using UnityEngine.Events;

namespace Vance.PuzzleToolkit
{
    /// <summary>
    /// Suara langkah kaki, jongkok, dan mendarat untuk pemain.
    ///
    /// Pasang di objek PEMAIN (objek yang bergerak, bukan kamera).
    /// Script ini tidak menggerakkan pemain; ia hanya mendengarkan pergerakan yang sudah ada,
    /// jadi cocok dipakai dengan controller buatan Anda sendiri.
    ///
    /// Dari script gerak Anda, beri tahu keadaan pemain:
    ///     footsteps.SetRunning(true);
    ///     footsteps.SetCrouching(true);
    /// Atau centang "Deteksi Tombol Sendiri" agar script ini membaca Shift dan Ctrl langsung.
    /// </summary>
    [AddComponentMenu("Vance Puzzle/Player Footsteps (SFX)")]
    public class PlayerFootsteps : MonoBehaviour
    {
        [Serializable] public class BoolEvent : UnityEvent<bool> { }

        [Serializable]
        public class SurfaceSet
        {
            [Tooltip("Tag objek lantai, mis. 'Kayu', 'Ubin', 'Karpet'. Kosongkan untuk dipakai sebagai suara bawaan.")]
            public string groundTag = "";
            [Tooltip("Beberapa variasi suara agar tidak terdengar monoton. Isi 3-5 clip.")]
            public AudioClip[] clips = new AudioClip[0];
        }

        [Header("Suara langkah per jenis lantai")]
        [Tooltip("Isi minimal satu. Yang groundTag-nya kosong dipakai saat lantai tidak punya tag yang cocok.")]
        public SurfaceSet[] surfaces = new SurfaceSet[1];

        [Header("Jarak antar langkah (meter)")]
        [Tooltip("Makin kecil, makin sering terdengar")]
        public float walkStepDistance = 2.2f;
        public float runStepDistance = 2.8f;
        public float crouchStepDistance = 1.6f;

        [Header("Volume")]
        [Range(0f, 1f)] public float walkVolume = 0.55f;
        [Range(0f, 1f)] public float runVolume = 0.85f;
        [Range(0f, 1f)] public float crouchVolume = 0.25f;
        [Tooltip("Variasi nada agar tiap langkah terdengar sedikit berbeda")]
        [Range(0f, 0.3f)] public float pitchVariation = 0.12f;

        [Header("Suara jalan menerus (opsional)")]
        [Tooltip("Satu rekaman suara jalan yang diputar berulang selama pemain bergerak, " +
                 "dan berhenti begitu pemain diam. Kalau diisi, cara ini dipakai dan daftar " +
                 "variasi satu-langkah di atas diabaikan.")]
        public AudioClip walkLoopClip;
        [Tooltip("Lama suara memudar saat mulai jalan dan saat berhenti, dalam detik. " +
                 "Jangan 0: pemotongan mendadak terdengar seperti bunyi 'klik'.")]
        [Range(0.01f, 0.4f)] public float loopFade = 0.09f;
        [Tooltip("Nada dinaikkan saat berlari dan diturunkan saat jongkok, supaya satu " +
                 "rekaman saja terdengar cocok untuk ketiganya.")]
        public bool loopPitchByPace = true;

        [Header("Suara lain (opsional)")]
        public AudioClip crouchDownClip;
        public AudioClip crouchUpClip;
        public AudioClip landClip;
        public AudioClip jumpClip;
        [Range(0f, 1f)] public float otherVolume = 0.7f;

        [Header("Kontrol (mobile)")]
        [Tooltip("Tampilkan tombol JONGKOK di layar. Hubungkan On Crouch Changed ke script gerak Anda agar pemain benar-benar jongkok.")]
        public bool showCrouchButton = true;
        [Tooltip("Dipanggil saat pemain jongkok / berdiri. Pakai ini untuk menurunkan tinggi kamera dan kecepatan jalan.")]
        public BoolEvent onCrouchChanged = new BoolEvent();
        [Tooltip("Anggap pemain berlari bila kecepatannya melebihi angka di bawah (cocok untuk joystick mobile)")]
        public bool autoRunBySpeed = true;
        [Tooltip("Kecepatan minimum untuk dianggap berlari (meter/detik)")]
        public float runSpeed = 2.6f;

        [Header("Kontrol (keyboard, untuk tes di Editor)")]
        [Tooltip("Baca sendiri tombol Shift (lari) dan Ctrl (jongkok). Tidak berpengaruh di Android.")]
        public bool readKeysItself = false;
        public KeyCode runKey = KeyCode.LeftShift;
        public KeyCode crouchKey = KeyCode.LeftControl;
        [Tooltip("Kecepatan minimum agar dianggap berjalan (meter/detik)")]
        public float minSpeed = 0.4f;
        [Tooltip("Jarak raycast ke bawah untuk mengenali lantai")]
        public float groundCheckDistance = 1.6f;
        public LayerMask groundMask = ~0;

        AudioSource source, loopSource;
        CharacterController cc;
        Rigidbody rb;
        Vector3 lastPos;
        float travelled;
        bool crouching, running, grounded = true;
        int lastClipIndex = -1;
        GameObject crouchButton;

        public bool IsCrouching { get { return crouching; } }
        public bool IsRunning { get { return running; } }

        void Reset()
        {
            surfaces = new[] { new SurfaceSet() };
        }

        void Awake()
        {
            source = GetComponent<AudioSource>();
            if (source == null) source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;   // suara langkah pemain sendiri, tidak perlu 3D
            cc = GetComponent<CharacterController>();
            TakeFromBank();
            BuildLoopSource();
            rb = GetComponent<Rigidbody>();
            lastPos = transform.position;
        }

        /// <summary>
        /// Lengkapi dari Audio Bank. Hanya yang kosong yang diisi: kalau Anda sudah
        /// memasang suara langkah khusus di komponen ini, isinya tidak diganggu.
        /// </summary>
        void TakeFromBank()
        {
            var bank = AudioBank.Current;
            if (bank == null) return;

            walkLoopClip = AudioBank.Pick(walkLoopClip, bank.walkLoop);
            crouchDownClip = AudioBank.Pick(crouchDownClip, bank.crouchDown);
            crouchUpClip = AudioBank.Pick(crouchUpClip, bank.crouchUp);
            landClip = AudioBank.Pick(landClip, bank.land);

            if (bank.footsteps == null || bank.footsteps.Length == 0) return;

            // Suara bawaan adalah baris yang groundTag-nya kosong. Kalau belum ada
            // atau masih kosong, baris itulah yang diisi dari bank.
            if (surfaces == null || surfaces.Length == 0)
                surfaces = new SurfaceSet[] { new SurfaceSet() };

            foreach (var s in surfaces)
            {
                if (s == null || !string.IsNullOrEmpty(s.groundTag)) continue;
                if (s.clips == null || s.clips.Length == 0) s.clips = bank.footsteps;
                return;
            }

            var def = new SurfaceSet();
            def.clips = bank.footsteps;
            var list = new System.Collections.Generic.List<SurfaceSet>(surfaces);
            list.Add(def);
            surfaces = list.ToArray();
        }

        void Start()
        {
            var rt = PuzzleRuntime.Instance;
            if (rt != null && showCrouchButton)
            {
                crouchButton = rt.AddHudButton("JONGKOK", () => SetCrouching(!crouching));
                UpdateCrouchButton();
            }
        }

        void UpdateCrouchButton()
        {
            if (crouchButton == null) return;
            var t = crouchButton.GetComponentInChildren<UnityEngine.UI.Text>();
            if (t != null)
            {
                t.text = crouching ? "BERDIRI" : "JONGKOK";
                t.color = crouching ? UiKit.Accent : UiKit.TextCol;
            }
        }

        /// <summary>Panggil dari script gerak Anda saat pemain mulai/berhenti jongkok.</summary>
        public void SetCrouching(bool value)
        {
            if (crouching == value) return;
            crouching = value;
            PlayOne(value ? crouchDownClip : crouchUpClip, otherVolume);
            UpdateCrouchButton();
            if (onCrouchChanged != null) onCrouchChanged.Invoke(value);
        }

        /// <summary>Panggil dari script gerak Anda saat pemain mulai/berhenti berlari.</summary>
        public void SetRunning(bool value) { running = value; }

        /// <summary>Panggil saat pemain melompat (opsional).</summary>
        public void PlayJump() { PlayOne(jumpClip, otherVolume); }

        /// <summary>Panggil saat pemain mendarat (opsional). Otomatis jika memakai CharacterController.</summary>
        public void PlayLand() { PlayOne(landClip, otherVolume); }

        /// <summary>
        /// Pemutar terpisah untuk suara jalan menerus. Tidak memakai 'source' yang
        /// sama, karena source dipakai PlayOneShot untuk suara mendarat dan jongkok,
        /// dan dua-duanya harus bisa berbunyi bersamaan.
        /// </summary>
        void BuildLoopSource()
        {
            if (walkLoopClip == null) return;
            var go = new GameObject("WalkLoop");
            go.transform.SetParent(transform, false);
            loopSource = go.AddComponent<AudioSource>();
            loopSource.clip = walkLoopClip;
            loopSource.loop = true;
            loopSource.playOnAwake = false;
            loopSource.spatialBlend = 0f;
            loopSource.volume = 0f;
            loopSource.Play();          // terus berputar, volumenya saja yang diatur
        }

        /// <summary>
        /// Suara jalan menerus. Volumenya dinaikkan saat bergerak dan diturunkan saat
        /// diam, bukan di-Play dan Stop, supaya tidak ada bunyi 'klik' di awal dan
        /// akhir dan suaranya tidak selalu mulai dari detik nol.
        /// </summary>
        void TickWalkLoop(bool moving)
        {
            if (loopSource == null) return;

            float target = 0f;
            if (moving)
            {
                target = (crouching ? crouchVolume : (running ? runVolume : walkVolume))
                         * VanceAudio.Sfx;
            }

            float step = Time.deltaTime / Mathf.Max(0.01f, loopFade);
            loopSource.volume = Mathf.MoveTowards(loopSource.volume, target, step);

            if (loopPitchByPace)
                loopSource.pitch = crouching ? 0.82f : (running ? 1.22f : 1f);
        }

        void Update()
        {
            var rt = PuzzleRuntime.Instance;
            if (rt != null && rt.IsBusy)
            {
                // Dialog atau layar puzzle terbuka: pemain tidak sedang berjalan.
                TickWalkLoop(false);
                lastPos = transform.position;
                return;
            }

#if ENABLE_LEGACY_INPUT_MANAGER
            if (readKeysItself)
            {
                running = Input.GetKey(runKey);
                if (Input.GetKeyDown(crouchKey)) SetCrouching(true);
                if (Input.GetKeyUp(crouchKey)) SetCrouching(false);
            }
#endif
            // mendarat (hanya bila memakai CharacterController)
            if (cc != null)
            {
                if (cc.isGrounded && !grounded) PlayLand();
                grounded = cc.isGrounded;
            }

            // hitung jarak tempuh mendatar
            Vector3 pos = transform.position;
            Vector3 delta = pos - lastPos;
            delta.y = 0f;
            lastPos = pos;

            float dt = Mathf.Max(Time.deltaTime, 0.0001f);
            float speed = delta.magnitude / dt;
            if (autoRunBySpeed && !crouching) running = speed >= runSpeed;
            bool moving = speed >= minSpeed && (cc == null || cc.isGrounded);
            if (rb != null && !rb.isKinematic) moving = moving && Mathf.Abs(rb.velocity.y) < 2f;

            TickWalkLoop(moving);

            if (!moving) return;
            // Suara jalan menerus sudah mengurus semuanya; jangan ditumpuk lagi
            // dengan bunyi satu-langkah, nanti terdengar dua kaki sekaligus.
            if (loopSource != null) return;

            travelled += delta.magnitude;
            float need = crouching ? crouchStepDistance : (running ? runStepDistance : walkStepDistance);
            if (travelled < need) return;

            travelled = 0f;
            Step();
        }

        void Step()
        {
            var clips = ClipsForGround();
            if (clips == null || clips.Length == 0) return;

            int i = UnityEngine.Random.Range(0, clips.Length);
            if (clips.Length > 1 && i == lastClipIndex) i = (i + 1) % clips.Length;
            lastClipIndex = i;

            float vol = crouching ? crouchVolume : (running ? runVolume : walkVolume);
            PlayOne(clips[i], vol);
        }

        AudioClip[] ClipsForGround()
        {
            if (surfaces == null || surfaces.Length == 0) return null;

            string tag = null;
            RaycastHit hit;
            if (Physics.Raycast(transform.position + Vector3.up * 0.2f, Vector3.down,
                                out hit, groundCheckDistance, groundMask, QueryTriggerInteraction.Ignore))
                tag = hit.collider.tag;

            SurfaceSet fallback = null;
            if (!string.IsNullOrEmpty(tag))
                foreach (var s in surfaces)
                {
                    if (s == null) continue;
                    if (string.IsNullOrEmpty(s.groundTag)) { if (fallback == null) fallback = s; continue; }
                    if (s.groundTag == tag) return s.clips;
                }

            if (fallback != null) return fallback.clips;
            foreach (var s in surfaces) if (s != null && s.clips != null && s.clips.Length > 0) return s.clips;
            return null;
        }

        void PlayOne(AudioClip clip, float volume)
        {
            if (clip == null || source == null) return;
            source.pitch = 1f + UnityEngine.Random.Range(-pitchVariation, pitchVariation);
            source.PlayOneShot(clip, volume * VanceAudio.Sfx);
        }
    }
}
