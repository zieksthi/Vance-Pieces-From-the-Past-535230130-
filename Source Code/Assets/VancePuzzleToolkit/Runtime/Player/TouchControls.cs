using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Vance.PuzzleToolkit
{
    /// <summary>
    /// Joystick untuk berjalan, dipasang pada area lebar di sisi kiri layar.
    /// Lingkaran joystick berpindah ke tempat jempol menyentuh, jadi pemain tidak
    /// perlu membidik tepat ke lingkarannya.
    /// Dibuat otomatis oleh MobilePlayerController.
    /// </summary>
    public class TouchJoystick : MonoBehaviour,
        IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        const int None = -999;

        [Tooltip("Lingkaran besar joystick")]
        public RectTransform pad;
        [Tooltip("Lingkaran kecil yang digeser jempol")]
        public RectTransform knob;
        [Tooltip("Jarak geser maksimum, dalam piksel acuan")]
        public float radius = 75f;
        [Tooltip("Lingkaran joystick pindah ke tempat jempol menyentuh")]
        public bool followTouch = true;

        RectTransform area;
        Canvas canvas;
        int owner = None;
        Vector2 value, home;
        bool homeReady;

        public Vector2 Value { get { return value; } }

        void Awake()
        {
            area = (RectTransform)transform;
            canvas = GetComponentInParent<Canvas>();
        }

        void OnDisable() { Release(); }

        Camera Cam
        {
            get
            {
                return canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay
                    ? canvas.worldCamera : null;
            }
        }

        void Update()
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            // Pengaman: tanpa jari di layar, tidak mungkin joystick masih dipegang.
            if (owner != None && Input.touchCount == 0 && !Input.GetMouseButton(0)) Release();
#endif
            if (homeReady || pad == null) return;

            // Ukuran area baru diketahui setelah layout canvas selesai.
            var r = area.rect;
            if (r.width < 1f || r.height < 1f) return;
            home = new Vector2(-r.width * 0.5f + 170f, -r.height * 0.5f + 170f);
            pad.anchoredPosition = home;
            homeReady = true;
        }

        public void OnPointerDown(PointerEventData e)
        {
            if (owner != None) return;               // jari kedua diabaikan
            Vector2 local;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(area, e.position, Cam, out local)) return;
            owner = e.pointerId;
            if (followTouch && pad != null && homeReady) pad.anchoredPosition = local;
            Apply(local);
        }

        public void OnDrag(PointerEventData e)
        {
            if (e.pointerId != owner) return;
            Vector2 local;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(area, e.position, Cam, out local)) Apply(local);
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (e.pointerId == owner) Release();
        }

        void Release()
        {
            owner = None;
            value = Vector2.zero;
            if (knob != null) knob.anchoredPosition = Vector2.zero;
            if (followTouch && pad != null && homeReady) pad.anchoredPosition = home;
        }

        void Apply(Vector2 local)
        {
            if (pad == null) { value = Vector2.zero; return; }
            Vector2 v = Vector2.ClampMagnitude(local - pad.anchoredPosition, radius);
            if (knob != null) knob.anchoredPosition = v;
            value = v / Mathf.Max(1f, radius);
        }
    }

    /// <summary>
    /// Area usap untuk memutar pandangan, di sisi kanan layar.
    ///
    /// Sentuhan dibaca LANGSUNG dari layar, bukan lewat EventSystem. EventSystem
    /// memakai ulang nomor jari dan kadang tidak mengantarkan pesan "jari diangkat",
    /// sehingga ketukan berikutnya terhitung sebagai lanjutan usapan sebelumnya dan
    /// pandangan melompat ke titik yang diketuk. Dengan membaca sendiri, tiap jari
    /// punya sesi yang jelas: mulai saat menyentuh, selesai saat diangkat.
    ///
    /// Mengetuk tidak pernah memutar pandangan. Jari harus digeser melewati jarak
    /// ambang kecil dulu, dan jarak ambang itu sendiri tidak ikut diputar.
    ///
    /// Dibuat otomatis oleh MobilePlayerController.
    /// </summary>
    public class TouchLookArea : MonoBehaviour,
        IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        const int None = -999;
        const int MouseId = -1;

        [Tooltip("Daerah yang tidak boleh memutar pandangan. Kosong = dicari sendiri dari joystick.")]
        public RectTransform blockedArea;

        RectTransform area;
        Canvas canvas;
        TouchJoystick joystick;
        Vector2 delta, last, press;
        int finger = None;
        bool dragging;

        /// <summary>Jarak geser minimum sebelum pandangan ikut bergerak, dalam piksel layar.</summary>
        float DeadZone { get { return Mathf.Max(8f, Screen.height * 0.012f); } }

        void Awake()
        {
            area = (RectTransform)transform;
            canvas = GetComponentInParent<Canvas>();

            // Daerah joystick dicari sendiri, supaya area ini tetap aman walaupun
            // dipasang pada susunan lama yang areanya menutupi seluruh layar.
            if (canvas != null) joystick = canvas.GetComponentInChildren<TouchJoystick>(true);

            var g = GetComponent<Graphic>();
#if ENABLE_LEGACY_INPUT_MANAGER
            // Sentuhan dibaca sendiri, jadi area ini tidak perlu menangkap raycast.
            // Dengan begitu pengecekan "jari sedang di atas tombol" jadi akurat.
            if (g != null) g.raycastTarget = false;
#else
            if (g != null) g.raycastTarget = true;
#endif
        }

        void OnDisable()
        {
            finger = None;
            dragging = false;
            delta = Vector2.zero;
        }

        /// <summary>Jalur mana yang sedang dipakai, untuk pemeriksaan.</summary>
        public static string InputPath
        {
            get
            {
#if ENABLE_LEGACY_INPUT_MANAGER
                return "baca-langsung";
#else
                return "EventSystem";
#endif
            }
        }

        public int ActiveFinger { get { return finger == None ? -99 : finger; } }
        public bool Dragging { get { return dragging; } }
        public Vector2 LastApplied { get; private set; }

        /// <summary>Ambil gerakan sejak frame lalu, lalu reset.</summary>
        public Vector2 Consume()
        {
            var d = delta;
            delta = Vector2.zero;
            if (d.sqrMagnitude > 0.01f) LastApplied = d;
            return d;
        }

        // ------------------------------------------------------------------
        /// <summary>Persegi sebuah RectTransform dalam koordinat layar.</summary>
        Rect ScreenRectOf(RectTransform t)
        {
            var c = new Vector3[4];
            t.GetWorldCorners(c);
            Camera cam = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? canvas.worldCamera : null;
            Vector2 bl = RectTransformUtility.WorldToScreenPoint(cam, c[0]);
            Vector2 tr = RectTransformUtility.WorldToScreenPoint(cam, c[2]);
            return new Rect(Mathf.Min(bl.x, tr.x), Mathf.Min(bl.y, tr.y),
                            Mathf.Abs(tr.x - bl.x), Mathf.Abs(tr.y - bl.y));
        }

        Rect ScreenRect() { return ScreenRectOf(area); }

        /// <summary>Sentuhan di daerah joystick tidak boleh memutar pandangan.</summary>
        bool Blocked(Vector2 pos)
        {
            if (blockedArea != null && ScreenRectOf(blockedArea).Contains(pos)) return true;
            if (joystick == null) return false;
            if (ScreenRectOf((RectTransform)joystick.transform).Contains(pos)) return true;
            if (joystick.pad != null && ScreenRectOf(joystick.pad).Contains(pos)) return true;
            return false;
        }

        static bool OverUi(int id)
        {
            var es = EventSystem.current;
            if (es == null) return false;
            return id >= 0 ? es.IsPointerOverGameObject(id) : es.IsPointerOverGameObject();
        }

        void Begin(int id, Vector2 pos)
        {
            finger = id;
            press = pos;
            last = pos;
            dragging = false;
        }

        void Move(Vector2 pos)
        {
            if (!dragging)
            {
                // Masih dianggap ketukan. Pandangan diam.
                if ((pos - press).magnitude < DeadZone) return;
                dragging = true;
                last = pos;              // jarak ambang tidak ikut diputar
                return;
            }
            float limit = Mathf.Max(80f, Screen.height * 0.5f);
            delta += Vector2.ClampMagnitude(pos - last, limit);
            last = pos;
        }

        void End()
        {
            finger = None;
            dragging = false;
        }

#if ENABLE_LEGACY_INPUT_MANAGER
        void Update()
        {
            if (Input.touchCount > 0) { ReadTouches(); return; }
            if (finger >= 0) End();                  // semua jari sudah diangkat
            ReadMouse();
        }

        void ReadTouches()
        {
            if (finger == MouseId) End();            // ganti dari mouse ke sentuhan

            Rect r = ScreenRect();
            bool seen = false;

            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch t = Input.GetTouch(i);

                if (finger == None)
                {
                    if (t.phase != TouchPhase.Began) continue;
                    if (!r.Contains(t.position)) continue;     // di luar area kamera
                    if (Blocked(t.position)) continue;         // jari ada di daerah joystick
                    if (OverUi(t.fingerId)) continue;          // jari sedang di atas tombol
                    Begin(t.fingerId, t.position);
                    seen = true;
                    continue;
                }

                if (t.fingerId != finger) continue;
                seen = true;

                if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) { End(); return; }
                Move(t.position);
            }

            // Jari pemilik tidak ada lagi di daftar, padahal tidak pernah berpamitan.
            if (finger >= 0 && !seen) End();
        }

        void ReadMouse()
        {
            if (finger == None)
            {
                if (!Input.GetMouseButtonDown(0)) return;
                Vector2 p = Input.mousePosition;
                if (!ScreenRect().Contains(p) || Blocked(p) || OverUi(MouseId)) return;
                Begin(MouseId, p);
                return;
            }
            if (finger != MouseId) return;
            if (Input.GetMouseButton(0)) Move(Input.mousePosition);
            else End();
        }

        // EventSystem tidak dipakai saat sentuhan dibaca langsung.
        public void OnPointerDown(PointerEventData e) { }
        public void OnDrag(PointerEventData e) { }
        public void OnPointerUp(PointerEventData e) { }
#else
        // Input System baru tanpa Input Manager lama: pakai EventSystem,
        // tetap dengan sesi per jari dan jarak ambang yang sama.
        public void OnPointerDown(PointerEventData e)
        {
            // Selalu mulai sesi baru. Kalau sesi lama tidak pernah ditutup karena
            // pesan "jari diangkat" hilang, sentuhan ini tetap dihitung dari nol.
            Begin(e.pointerId, e.position);
        }

        public void OnDrag(PointerEventData e)
        {
            if (e.pointerId == finger) Move(e.position);
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (e.pointerId == finger) End();
        }
#endif
    }
}
