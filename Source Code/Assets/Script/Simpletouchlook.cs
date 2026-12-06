
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;

[AddComponentMenu("Vance Puzzle/Simple Touch Look")]
[DefaultExecutionOrder(-200)]
public class SimpleTouchLook : MonoBehaviour
{
    private const int NoPointer = -99;
    private const int MousePointer = -1;

    [Header("References")]
    public Transform body;
    public Camera cam;
    public bool reparentCamera = true;

    [Header("Touch Control")]
    [Range(0.02f, 0.5f)]
    public float sensitivity = 0.13f;

    [Range(0f, 40f)]
    public float deadZone = 12f;

    [Range(0f, 0.15f)]
    public float smoothing = 0.025f;

    [Range(0f, 0.7f)]
    public float leftZone = 0.42f;

    public bool invertY = false;

    [Header("Vertical Look Limits")]
    [Range(0f, 89f)]
    public float maxLookUp = 78f;

    [Range(0f, 89f)]
    public float maxLookDown = 78f;

    [Header("Compatibility")]
    public bool silenceOldMobileLook = true;
    public bool disableRootMotion = true;
    public int targetFrameRate = 60;

    private float yaw;
    private float pitch;

    private Vector2 queuedPixels;
    private Vector2 remainingDegrees;

    private int pointerId = NoPointer;
    private Vector2 startPosition;
    private Vector2 lastPosition;

    private bool dragging;
    private bool ready;

    private float PixelScale
    {
        get
        {
            return 1080f / Mathf.Max(1f, Screen.height);
        }
    }

    private void Awake()
    {
        if (body == null)
        {
            CharacterController controller =
                GetComponentInParent<CharacterController>();

            body = controller != null
                ? controller.transform
                : transform;
        }

        if (cam == null)
        {
            cam = body.GetComponentInChildren<Camera>(true);

            if (cam == null)
                cam = GetComponentInChildren<Camera>(true);
        }

        if (cam == null || body == null)
        {
            Debug.LogError(
                "SimpleTouchLook: Body atau Camera belum diatur.",
                this
            );

            enabled = false;
            return;
        }

        Vector3 forward = cam.transform.forward;

        Vector3 planar =
            Vector3.ProjectOnPlane(forward, Vector3.up);

        if (planar.sqrMagnitude < 0.0001f)
        {
            planar =
                Vector3.ProjectOnPlane(
                    body.forward,
                    Vector3.up
                );
        }

        if (planar.sqrMagnitude < 0.0001f)
            planar = Vector3.forward;

        yaw =
            Mathf.Atan2(planar.x, planar.z) *
            Mathf.Rad2Deg;

        pitch = Mathf.Clamp(
            -Mathf.Atan2(
                forward.y,
                Mathf.Max(0.0001f, planar.magnitude)
            ) * Mathf.Rad2Deg,
            -maxLookUp,
            maxLookDown
        );

        if (reparentCamera && cam.transform.parent != body)
        {
            cam.transform.SetParent(body, true);
        }

        SetLookRotation();

        ready = true;

        if (silenceOldMobileLook)
            SilenceOldControllerLook();

        if (disableRootMotion)
        {
            foreach (
                Animator anim in
                body.GetComponentsInChildren<Animator>(true)
            )
            {
                if (anim != null)
                    anim.applyRootMotion = false;
            }
        }

        if (targetFrameRate > 0)
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = targetFrameRate;
        }
    }

    private void SilenceOldControllerLook()
    {
        foreach (
            MonoBehaviour behaviour in
            body.GetComponentsInChildren<MonoBehaviour>(true)
        )
        {
            if (behaviour == null || behaviour == this)
                continue;

            System.Type type = behaviour.GetType();

            if (type.Name != "MobilePlayerController")
                continue;

            ZeroFloatMember(
                behaviour, type, "touchSensitivityX"
            );

            ZeroFloatMember(
                behaviour, type, "touchSensitivityY"
            );

            ZeroFloatMember(
                behaviour, type, "mouseSensitivity"
            );
        }
    }

    private static void ZeroFloatMember(
        object component,
        System.Type type,
        string name
    )
    {
        FieldInfo field = type.GetField(
            name,
            BindingFlags.Instance |
            BindingFlags.Public |
            BindingFlags.NonPublic
        );

        if (field != null &&
            field.FieldType == typeof(float) &&
            !field.IsInitOnly)
        {
            field.SetValue(component, 0f);
            return;
        }

        PropertyInfo property = type.GetProperty(
            name,
            BindingFlags.Instance |
            BindingFlags.Public
        );

        if (property != null &&
            property.PropertyType == typeof(float) &&
            property.CanWrite)
        {
            property.SetValue(component, 0f, null);
        }
    }

    private void OnDisable()
    {
        ResetGesture();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
            ResetGesture();
    }

    private void ResetGesture()
    {
        pointerId = NoPointer;
        dragging = false;
        queuedPixels = Vector2.zero;
        remainingDegrees = Vector2.zero;
    }

    private void Update()
    {
        if (!ready)
            return;

#if ENABLE_LEGACY_INPUT_MANAGER

        if (Input.touchCount > 0)
        {
            ReadTouches();
        }
        else
        {
            if (pointerId >= 0)
                ResetGesture();

            ReadMouse();
        }

#endif

        ApplyInputRotation();
    }

#if ENABLE_LEGACY_INPUT_MANAGER

    private void ReadTouches()
    {
        if (pointerId == MousePointer)
            ResetGesture();

        bool activeFingerFound = false;

        if (pointerId >= 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch t = Input.GetTouch(i);

                if (t.fingerId != pointerId)
                    continue;

                activeFingerFound = true;

                if (
                    t.phase == TouchPhase.Ended ||
                    t.phase == TouchPhase.Canceled
                )
                {
                    ResetGesture();
                }
                else if (
                    t.phase == TouchPhase.Moved ||
                    t.phase == TouchPhase.Stationary
                )
                {
                    ProcessPosition(t.position);
                }

                break;
            }

            if (!activeFingerFound)
                ResetGesture();

            return;
        }

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch t = Input.GetTouch(i);

            if (t.phase != TouchPhase.Began)
                continue;

            if (t.position.x < Screen.width * leftZone)
                continue;

            if (IsOverUi(t.fingerId))
                continue;

            BeginGesture(t.fingerId, t.position);
            break;
        }
    }

    private void ReadMouse()
    {
        if (pointerId == NoPointer)
        {
            if (!Input.GetMouseButtonDown(0))
                return;

            Vector2 point = Input.mousePosition;

            if (
                point.x < Screen.width * leftZone ||
                IsOverUi(MousePointer)
            )
            {
                return;
            }

            BeginGesture(MousePointer, point);
            return;
        }

        if (pointerId != MousePointer)
            return;

        if (Input.GetMouseButton(0))
            ProcessPosition(Input.mousePosition);
        else
            ResetGesture();
    }

#endif

    private static bool IsOverUi(int id)
    {
        EventSystem es = EventSystem.current;

        if (es == null)
            return false;

        return id >= 0
            ? es.IsPointerOverGameObject(id)
            : es.IsPointerOverGameObject();
    }

    private void BeginGesture(int id, Vector2 position)
    {
        pointerId = id;
        startPosition = position;
        lastPosition = position;

        dragging = false;

        queuedPixels = Vector2.zero;
        remainingDegrees = Vector2.zero;
    }

    private void ProcessPosition(Vector2 position)
    {
        if (!dragging)
        {
            float threshold = deadZone / PixelScale;

            if (
                (position - startPosition).sqrMagnitude <
                threshold * threshold
            )
            {
                return;
            }

            dragging = true;
            lastPosition = position;
            return;
        }

        Vector2 delta = position - lastPosition;
        lastPosition = position;

        float maxDelta =
            Mathf.Max(80f, Screen.height * 0.5f);

        queuedPixels +=
            Vector2.ClampMagnitude(delta, maxDelta);
    }

    private void ApplyInputRotation()
    {
        Vector2 target =
            queuedPixels * sensitivity * PixelScale;

        queuedPixels = Vector2.zero;
        remainingDegrees += target;

        Vector2 applied = remainingDegrees;

        if (smoothing > 0.0001f)
        {
            float dt =
                Mathf.Min(Time.unscaledDeltaTime, 0.1f);

            float alpha =
                1f - Mathf.Exp(-dt / smoothing);

            applied *= alpha;
        }

        remainingDegrees -= applied;

        if (remainingDegrees.sqrMagnitude < 0.000001f)
            remainingDegrees = Vector2.zero;

        yaw = Mathf.Repeat(
            yaw + applied.x,
            360f
        );

        float vertical =
            invertY ? -applied.y : applied.y;

        pitch = Mathf.Clamp(
            pitch - vertical,
            -maxLookUp,
            maxLookDown
        );

        SetLookRotation();
    }

    private void LateUpdate()
    {
        if (!ready)
            return;

        SetLookRotation();
    }

    private void SetLookRotation()
    {
        // Rotasi horizontal mengikuti badan player.
        body.rotation =
            Quaternion.Euler(0f, yaw, 0f);

        // Kamera memiliki yaw dan pitch, tanpa roll.
        cam.transform.rotation =
            Quaternion.Euler(pitch, yaw, 0f);
    }
}
