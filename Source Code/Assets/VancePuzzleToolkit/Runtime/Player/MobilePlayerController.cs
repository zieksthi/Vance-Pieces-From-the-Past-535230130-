using UnityEngine;
using UnityEngine.UI;

namespace Vance.PuzzleToolkit
{
    [RequireComponent(typeof(CharacterController))]
    [AddComponentMenu("Vance Puzzle/Mobile Player Controller")]
    public class MobilePlayerController : MonoBehaviour
    {
        [Header("Kamera")]
        public Camera playerCamera;
        public float standEyeHeight = 1.65f;
        public float crouchEyeHeight = 0.95f;

        [Header("Lensa kamera")]
        public bool lockHorizontalFov;

        [Range(50f, 120f)]
        public float horizontalFov = 90f;

        [Range(0.01f, 0.3f)]
        public float nearClip = 0.06f;

        [Header("Kecepatan")]
        public float walkSpeed = 2.2f;
        public float runSpeed = 3.6f;
        public float crouchSpeed = 1.1f;

        [Range(0.5f, 1f)]
        public float runThreshold = 0.85f;

        [Header("Legacy Look Settings")]
        // Dipertahankan untuk kompatibilitas.
        // Panning ditangani oleh SimpleTouchLook.
        public float touchSensitivityX = 0.18f;
        public float touchSensitivityY = 0.18f;
        public float mouseSensitivity = 2.2f;

        [Range(0f, 89f)]
        public float maxLookUp = 75f;

        [Range(0f, 89f)]
        public float maxLookDown = 75f;

        public bool invertY;
        public bool useSettingsSensitivity = true;

        [Header("Fisika")]
        public float gravity = 18f;

        [Header("Kontrol layar")]
        public bool buildTouchControls = true;

        [Range(0.2f, 0.6f)]
        public float joystickAreaWidth = 0.42f;

        public bool joystickFollowsThumb = true;

        CharacterController cc;
        PlayerFootsteps steps;
        TouchJoystick joystick;
        Canvas canvas;

        float vy;
        float eyeHeight;
        bool crouching;

        int lastW;
        int lastH;

        public bool IsCrouching
        {
            get { return crouching; }
        }

        void Awake()
        {
            cc = GetComponent<CharacterController>();
            steps = GetComponent<PlayerFootsteps>();

            if (playerCamera == null)
            {
                playerCamera =
                    GetComponentInChildren<Camera>();
            }

            eyeHeight = standEyeHeight;

            if (playerCamera != null)
            {
                Vector3 p =
                    playerCamera.transform.localPosition;

                playerCamera.transform.localPosition =
                    new Vector3(p.x, eyeHeight, p.z);
            }

            ApplyLens();
        }

        void ApplyLens()
        {
            if (playerCamera == null)
                return;

            lastW = Screen.width;
            lastH = Screen.height;

            playerCamera.nearClipPlane =
                Mathf.Max(0.01f, nearClip);

            if (!lockHorizontalFov)
                return;

            float aspect = playerCamera.aspect;

            if (aspect < 0.01f)
                return;

            float h =
                Mathf.Clamp(horizontalFov, 40f, 120f) *
                Mathf.Deg2Rad;

            float v = 2f * Mathf.Atan(
                Mathf.Tan(h * 0.5f) / aspect
            );

            playerCamera.fieldOfView =
                Mathf.Clamp(
                    v * Mathf.Rad2Deg,
                    25f,
                    100f
                );
        }

        void Start()
        {
            if (
                steps != null &&
                steps.onCrouchChanged != null
            )
            {
                steps.onCrouchChanged.AddListener(
                    SetCrouch
                );
            }

            if (buildTouchControls)
                BuildControls();
        }

        void OnDestroy()
        {
            if (
                steps != null &&
                steps.onCrouchChanged != null
            )
            {
                steps.onCrouchChanged.RemoveListener(
                    SetCrouch
                );
            }
        }

        public void SetCrouch(bool value)
        {
            crouching = value;
        }

        void Update()
        {
            if (
                Screen.width != lastW ||
                Screen.height != lastH
            )
            {
                ApplyLens();
            }

            var rt = PuzzleRuntime.Instance;

            bool busy =
                rt != null && rt.IsBusy;

            if (
                canvas != null &&
                canvas.gameObject.activeSelf == busy
            )
            {
                canvas.gameObject.SetActive(!busy);
            }

            if (busy)
            {
                Fall(Vector3.zero);
                return;
            }

            // Kamera dikontrol SimpleTouchLook.
            // Script ini hanya mengurus movement.
            Move();
            Eye();
        }

        void Move()
        {
            Vector2 input =
                joystick != null
                ? joystick.Value
                : Vector2.zero;

#if ENABLE_LEGACY_INPUT_MANAGER

            Vector2 key = new Vector2(
                Input.GetAxisRaw("Horizontal"),
                Input.GetAxisRaw("Vertical")
            );

            if (key.sqrMagnitude > input.sqrMagnitude)
            {
                input =
                    Vector2.ClampMagnitude(key, 1f);
            }

#endif

            float mag = input.magnitude;

            float speed = crouching
                ? crouchSpeed
                : (
                    mag >= runThreshold
                    ? runSpeed
                    : walkSpeed
                );

            // FIX:
            // Ambil arah berdasarkan kamera yang sedang aktif.
            Vector3 forward =
                playerCamera != null
                ? playerCamera.transform.forward
                : transform.forward;

            // Hilangkan gerakan vertikal.
            // Joystick tidak membuat pemain terbang
            // ketika kamera mendongak atau menunduk.
            forward.y = 0f;

            if (forward.sqrMagnitude < 0.0001f)
            {
                forward = transform.forward;
                forward.y = 0f;
            }

            if (forward.sqrMagnitude > 0.0001f)
                forward.Normalize();
            else
                forward = Vector3.forward;

            // Arah kanan mengikuti kamera.
            Vector3 right =
                Vector3.Cross(Vector3.up, forward);

            // Gerakan relatif terhadap pandangan.
            Vector3 dir =
                right * input.x +
                forward * input.y;

            if (dir.sqrMagnitude > 1f)
                dir.Normalize();

            Fall(
                dir *
                speed *
                Mathf.Min(1f, mag * 1.4f)
            );
        }

        void Fall(Vector3 horizontal)
        {
            if (cc.isGrounded && vy < 0f)
                vy = -2f;

            vy -= gravity * Time.deltaTime;

            cc.Move(
                (horizontal + Vector3.up * vy) *
                Time.deltaTime
            );
        }

        void Eye()
        {
            float target =
                crouching
                ? crouchEyeHeight
                : standEyeHeight;

            if (Mathf.Approximately(eyeHeight, target))
                return;

            eyeHeight = Mathf.MoveTowards(
                eyeHeight,
                target,
                Time.deltaTime * 2.5f
            );

            if (playerCamera != null)
            {
                Vector3 p =
                    playerCamera.transform.localPosition;

                playerCamera.transform.localPosition =
                    new Vector3(
                        p.x,
                        eyeHeight,
                        p.z
                    );
            }

            cc.height =
                Mathf.Max(0.6f, eyeHeight + 0.15f);

            cc.center = new Vector3(
                cc.center.x,
                cc.height * 0.5f,
                cc.center.z
            );
        }

        void BuildControls()
        {
            UiKit.EnsureEventSystem();

            GameObject go =
                new GameObject("TouchControls");

            go.transform.SetParent(transform, false);

            canvas = go.AddComponent<Canvas>();
            canvas.renderMode =
                RenderMode.ScreenSpaceOverlay;

            canvas.sortingOrder = 300;

            CanvasScaler scaler =
                go.AddComponent<CanvasScaler>();

            scaler.uiScaleMode =
                CanvasScaler.ScaleMode.ScaleWithScreenSize;

            scaler.referenceResolution =
                new Vector2(1280f, 720f);

            scaler.matchWidthOrHeight = 1f;

            go.AddComponent<GraphicRaycaster>();

            RectTransform root =
                (RectTransform)go.transform;

            float split = Mathf.Clamp(
                joystickAreaWidth,
                0.2f,
                0.6f
            );

            // JOYSTICK AREA - KIRI

            var joyArea = UiKit.Img(
                root,
                "JoystickArea",
                new Color(0, 0, 0, 0)
            );

            UiKit.Set(
                joyArea.rectTransform,
                Vector2.zero,
                new Vector2(split, 1f)
            );

            var pad = UiKit.Circle(
                joyArea.transform,
                "Joystick",
                new Color(1f, 1f, 1f, 0.13f)
            );

            pad.raycastTarget = false;

            UiKit.Mid(
                pad.rectTransform,
                new Vector2(0.5f, 0.5f),
                new Vector2(200f, 200f)
            );

            var knob = UiKit.Circle(
                pad.transform,
                "Knob",
                new Color(1f, 1f, 1f, 0.35f)
            );

            knob.raycastTarget = false;

            UiKit.Mid(
                knob.rectTransform,
                new Vector2(0.5f, 0.5f),
                new Vector2(90f, 90f)
            );

            joystick =
                joyArea.gameObject
                .AddComponent<TouchJoystick>();

            joystick.pad = pad.rectTransform;
            joystick.knob = knob.rectTransform;

            joystick.radius = 75f;

            joystick.followTouch =
                joystickFollowsThumb;

            // Tidak membuat LookArea transparan.
            // Sisi kanan layar diproses langsung
            // oleh SimpleTouchLook.
        }
    }
}
