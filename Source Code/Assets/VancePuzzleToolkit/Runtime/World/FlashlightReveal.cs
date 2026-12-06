using UnityEngine;

namespace Vance.PuzzleToolkit
{
    /// <summary>
    /// Petunjuk tersembunyi yang hanya terlihat saat senter pemain menyorot objek ini
    /// (mis. lukisan usang di loteng yang menyimpan kode brankas).
    /// Pasang di lukisan; isi 'Reveal Objects' dengan coretan/angka yang awalnya disembunyikan.
    /// </summary>
    [AddComponentMenu("Vance Puzzle/Flashlight Reveal")]
    public class FlashlightReveal : MonoBehaviour, IPuzzleNode
    {
        [Tooltip("Objek yang muncul saat disorot senter (awalnya disembunyikan)")]
        public GameObject[] revealObjects;
        public float maxDistance = 4f;
        [Tooltip("Sudut maksimum antara arah pandang dan objek (derajat)")]
        public float maxAngle = 28f;
        [Tooltip("Tetap terlihat setelah pernah disorot")]
        public bool keepRevealed;
        [Tooltip("Flag yang di-set saat pertama kali terlihat (opsional)")]
        public string flagOnReveal = "";

        bool shown;
        readonly PuzzleRequirement noReq = new PuzzleRequirement();
        readonly PuzzleReward noReward = new PuzzleReward();

        public string NodeName { get { return "Sorot " + name; } }
        public string NodeFlag { get { return flagOnReveal; } }
        public PuzzleRequirement Requirement { get { return noReq; } }
        public PuzzleReward Reward { get { return noReward; } }

        void OnEnable() { PuzzleRuntime.StateReloaded += Reload; }
        void OnDisable() { PuzzleRuntime.StateReloaded -= Reload; }
        void Start() { Show(false); }

        void Reload()
        {
            var rt = PuzzleRuntime.Instance;
            bool keep = keepRevealed && rt != null && rt.HasFlag(flagOnReveal);
            Show(keep);
        }

        void Update()
        {
            var rt = PuzzleRuntime.Instance;
            var fl = PuzzleInteractor.Instance;
            bool lit = rt != null && fl != null && fl.FlashlightOn && !rt.IsBusy && IsLit(fl.transform);
            if (lit)
            {
                Show(true);
                if (rt != null && !string.IsNullOrEmpty(flagOnReveal)) rt.SetFlag(flagOnReveal);
            }
            else if (shown && !keepRevealed) Show(false);
        }

        bool IsLit(Transform cam)
        {
            Vector3 c = transform.position;
            var rs = GetComponentsInChildren<Renderer>();
            if (rs.Length > 0)
            {
                Bounds b = rs[0].bounds;
                for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
                c = b.center;
            }
            Vector3 d = c - cam.position;
            if (d.magnitude > maxDistance) return false;
            return Vector3.Angle(cam.forward, d) <= maxAngle;
        }

        void Show(bool on)
        {
            shown = on;
            if (revealObjects == null) return;
            foreach (var go in revealObjects)
                if (go != null && go != gameObject) go.SetActive(on);
        }

#if UNITY_EDITOR
        void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.4f, 0.8f, 1f);
            Gizmos.DrawWireSphere(transform.position, 0.35f);
            UnityEditor.Handles.Label(transform.position + Vector3.up * 0.5f, "FlashlightReveal");
        }
#endif
    }
}
