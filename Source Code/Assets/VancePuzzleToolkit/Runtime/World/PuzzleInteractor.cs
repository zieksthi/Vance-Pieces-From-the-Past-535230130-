using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Vance.PuzzleToolkit
{
    /// <summary>
    /// Pasang di KAMERA pemain (first-person). Menembak raycast ke depan, menampilkan prompt,
    /// dan memicu interaksi (tombol E, atau ketuk tombol prompt di layar). Juga mengelola senter (tombol F).
    /// </summary>
    [AddComponentMenu("Vance Puzzle/Puzzle Interactor")]
    public class PuzzleInteractor : MonoBehaviour
    {
        public static PuzzleInteractor Instance { get; private set; }

        public float maxDistance = 3.2f;
        public KeyCode interactKey = KeyCode.E;
        public KeyCode flashlightKey = KeyCode.F;
        public LayerMask mask = ~0;
        [Tooltip("Buat lampu senter otomatis jika 'Flashlight' kosong")]
        public bool createFlashlight = true;
        public Light flashlight;
        public bool flashlightOn;
        [Tooltip("Tampilkan tombol SENTER di layar (untuk mobile)")]
        public bool showFlashlightButton = true;

        [Header("Baterai senter")]
        [Tooltip("Senter memakai baterai: habis saat dinyalakan, terisi lagi saat dimatikan. " +
                 "Matikan kalau senter boleh menyala terus.")]
        public bool useBattery = true;
        [Tooltip("Lama senter bisa menyala terus-menerus, dalam detik")]
        [Range(5f, 120f)] public float batterySeconds = 30f;
        [Tooltip("Lama baterai terisi penuh kembali, dalam detik")]
        [Range(3f, 120f)] public float rechargeSeconds = 18f;
        [Tooltip("Baterai minimum sebelum senter boleh dinyalakan lagi setelah habis. " +
                 "Mencegah senter kedap-kedip di sisa baterai tipis.")]
        [Range(0.05f, 0.9f)] public float minChargeToUse = 0.25f;
        [Tooltip("Cahaya ikut meredup saat baterai tinggal sedikit")]
        public bool dimOnLowBattery = true;

        PuzzleInteractable target;
        GameObject flashButton;
        Image batteryFill;
        float charge = 1f;        // 0..1
        bool blocked;             // baterai habis, tunggu sampai minChargeToUse
        float baseIntensity = 2.4f;

        /// <summary>Sisa baterai senter, 0..1. Bisa dipakai untuk HUD sendiri.</summary>
        public float FlashlightCharge { get { return charge; } }
        /// <summary>True saat baterai habis dan senter belum boleh dinyalakan lagi.</summary>
        public bool FlashlightRecharging { get { return blocked; } }
        readonly RaycastHit[] hits = new RaycastHit[24];
        static readonly IComparer<RaycastHit> ByDistance = Comparer<RaycastHit>.Create((a, b) => a.distance.CompareTo(b.distance));

        public bool FlashlightOn { get { return flashlightOn; } }
        public PuzzleInteractable Target { get { return target; } }

        void Awake()
        {
            Instance = this;
            if (flashlight == null && createFlashlight) flashlight = MakeLight();
            if (flashlight != null) baseIntensity = flashlight.intensity;
            ApplyFlashlight();
        }

        void Start()
        {
            var rt = PuzzleRuntime.Instance;
            if (rt != null && showFlashlightButton)
            {
                flashButton = rt.AddHudButton("SENTER", ToggleFlashlight);
                if (useBattery) BuildBatteryBar();
                UpdateButtonLabel();
            }
        }

        /// <summary>Garis tipis di bawah tombol SENTER: sisa baterai.</summary>
        void BuildBatteryBar()
        {
            var holder = UiKit.Rect(flashButton.transform, "Battery");
            holder.anchorMin = new Vector2(0.08f, 0.035f);
            holder.anchorMax = new Vector2(0.92f, 0.035f);
            holder.pivot = new Vector2(0f, 0f);
            holder.offsetMin = Vector2.zero;
            holder.offsetMax = new Vector2(0f, 6f);

            var track = UiKit.Img(holder, "Track", new Color(1f, 1f, 1f, 0.14f));
            UiKit.Fill(track.rectTransform);
            track.raycastTarget = false;

            batteryFill = UiKit.Img(holder, "Fill", UiKit.Accent);
            UiKit.Fill(batteryFill.rectTransform);
            batteryFill.raycastTarget = false;
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        Light MakeLight()
        {
            var go = new GameObject("Flashlight");
            go.transform.SetParent(transform, false);
            var l = go.AddComponent<Light>();
            l.type = LightType.Spot;
            l.range = 14f;
            l.spotAngle = 55f;
            l.intensity = 2.4f;
            l.shadows = LightShadows.None;
            return l;
        }

        public void ToggleFlashlight()
        {
            var rt = PuzzleRuntime.Instance;

            if (!flashlightOn && useBattery && blocked)
            {
                // Baterai masih terlalu tipis. Tidak ada gunanya menyalakan senter
                // yang langsung mati lagi satu detik kemudian.
                if (rt != null)
                {
                    rt.PlaySfx(Sfx.Locked);
                    rt.Toast("Baterai senter " + Mathf.RoundToInt(charge * 100f) + "%, tunggu sampai " +
                             Mathf.RoundToInt(minChargeToUse * 100f) + "%", 2f);
                }
                return;
            }

            flashlightOn = !flashlightOn;
            ApplyFlashlight();
            if (rt != null) rt.PlaySfx(Sfx.Click);
        }

        void ApplyFlashlight()
        {
            if (flashlight != null)
            {
                flashlight.enabled = flashlightOn;
                // Cahaya meredup di seperempat baterai terakhir.
                float k = !useBattery || !dimOnLowBattery
                    ? 1f
                    : Mathf.Lerp(0.45f, 1f, Mathf.Clamp01(charge / 0.25f));
                flashlight.intensity = baseIntensity * k;
            }
            UpdateButtonLabel();
        }

        /// <summary>
        /// Baterai terkuras saat senter menyala dan terisi lagi saat dimatikan.
        /// Begitu habis, senter mati sendiri dan baru bisa dinyalakan lagi setelah
        /// terisi sampai 'Min Charge To Use'.
        /// </summary>
        void TickBattery()
        {
            if (!useBattery) { charge = 1f; blocked = false; return; }

            float dt = Time.deltaTime;
            if (flashlightOn)
            {
                charge -= dt / Mathf.Max(1f, batterySeconds);
                if (charge <= 0f)
                {
                    charge = 0f;
                    blocked = true;
                    flashlightOn = false;
                    var rt = PuzzleRuntime.Instance;
                    if (rt != null)
                    {
                        rt.PlaySfx(Sfx.Locked);
                        rt.Toast("Baterai senter habis", 2f);
                    }
                }
                ApplyFlashlight();
            }
            else if (charge < 1f)
            {
                charge = Mathf.Min(1f, charge + dt / Mathf.Max(1f, rechargeSeconds));
                if (blocked && charge >= minChargeToUse) blocked = false;
                UpdateButtonLabel();
            }
        }

        void UpdateButtonLabel()
        {
            if (flashButton == null) return;

            var t = flashButton.GetComponentInChildren<Text>();
            if (t != null)
            {
                if (!useBattery)
                {
                    t.text = flashlightOn ? "SENTER \u25CF" : "SENTER";
                    t.color = flashlightOn ? UiKit.Accent : UiKit.TextCol;
                }
                else
                {
                    int pct = Mathf.RoundToInt(charge * 100f);
                    t.text = blocked ? "SENTER " + pct + "%"
                           : flashlightOn ? "SENTER \u25CF " + pct + "%"
                           : "SENTER " + pct + "%";
                    t.color = blocked ? new Color(0.55f, 0.35f, 0.32f)
                            : flashlightOn ? UiKit.Accent : UiKit.TextCol;
                }
            }

            if (batteryFill != null)
            {
                var r = batteryFill.rectTransform;
                r.anchorMin = Vector2.zero;
                r.anchorMax = new Vector2(Mathf.Clamp01(charge), 1f);
                r.offsetMin = Vector2.zero;
                r.offsetMax = Vector2.zero;
                batteryFill.color = blocked ? new Color(0.7f, 0.33f, 0.28f)
                                  : charge < 0.25f ? new Color(0.85f, 0.55f, 0.25f)
                                  : UiKit.Accent;
            }
        }

        void Update()
        {
            TickBattery();

            var rt = PuzzleRuntime.Instance;
            if (rt == null) return;

            if (rt.IsBusy) { SetTarget(null, rt); return; }

            SetTarget(Scan(), rt);

#if ENABLE_LEGACY_INPUT_MANAGER
            if (target != null && Input.GetKeyDown(interactKey)) target.Interact();
            if (Input.GetKeyDown(flashlightKey)) ToggleFlashlight();
#endif
        }

        PuzzleInteractable Scan()
        {
            int n = Physics.RaycastNonAlloc(transform.position, transform.forward, hits, maxDistance, mask, QueryTriggerInteraction.Collide);
            if (n == 0) return null;
            Array.Sort(hits, 0, n, ByDistance);
            Transform self = transform.root;
            for (int i = 0; i < n; i++)
            {
                var col = hits[i].collider;
                if (col == null || col.transform.IsChildOf(self)) continue;
                var t = col.GetComponentInParent<PuzzleInteractable>();
                if (t == null || !t.Available) return null;
                return hits[i].distance <= t.interactDistance ? t : null;
            }
            return null;
        }

        void SetTarget(PuzzleInteractable t, PuzzleRuntime rt)
        {
            // Prompt dicek ulang tiap frame: teks "Buka"/"Tutup" ikut berubah setelah pintu bergerak
            if (t == target)
            {
                if (t != null) rt.SetPrompt(t.Prompt, t.Interact);
                return;
            }
            target = t;
            if (t == null) rt.SetPrompt(null, null);
            else rt.SetPrompt(t.Prompt, t.Interact);
        }
    }
}
