using UnityEngine;
using UnityEngine.Events;

namespace Vance.PuzzleToolkit
{
    /// <summary>
    /// Dasar semua objek interaktif di scene. Tidak dipasang langsung; pakai PuzzleObject,
    /// ItemPickup, ClueNote, atau PuzzleDoor.
    /// </summary>
    public abstract class PuzzleInteractable : MonoBehaviour, IPuzzleNode
    {
        [Header("Identitas")]
        [Tooltip("ID unik tanpa spasi. Otomatis dari nama objek.")]
        public string nodeId;
        public string objectName = "Objek";
        public string verb = "Periksa";
        [Tooltip("Jarak maksimum interaksi (meter)")]
        public float interactDistance = 3f;
        [Tooltip("Nama yang ditulis di LOG saat langkah ini selesai. Kosong = memakai " +
                 "nama objek di atas. Isi kalau Anda ingin kalimatnya lebih bercerita, " +
                 "misalnya \"Brankas loteng terbuka\" alih-alih \"Brankas Loteng\".")]
        public string logName = "";

        /// <summary>Nama untuk LOG: 'logName' kalau diisi, kalau tidak nama biasa.</summary>
        public virtual string LogName
        {
            get { return string.IsNullOrEmpty(logName) ? NodeName : logName; }
        }

        [Header("Setelah selesai")]
        [Tooltip("Objek yang dinyalakan saat selesai. Jangan isi objek ini sendiri.")]
        public GameObject[] activateOnDone;
        [Tooltip("Objek yang dimatikan saat selesai. Jangan isi objek ini sendiri.")]
        public GameObject[] deactivateOnDone;
        [Tooltip("Dipanggil saat selesai dan saat save yang sudah selesai dimuat")]
        public UnityEvent onDone;
        [Tooltip("Dipanggil saat game baru/lanjut dimulai dan langkah ini belum selesai")]
        public UnityEvent onReset;
        [TextArea(1, 2)] public string alreadyDoneMessage = "Sudah selesai.";

        bool[] initActivate, initDeactivate;
        Renderer[] rends;
        Collider[] cols;

        // ---------------------------------------------------------- IPuzzleNode
        public string NodeId { get { return string.IsNullOrEmpty(nodeId) ? PuzzleDefinition.Slug(name) : PuzzleDefinition.Slug(nodeId); } }
        public virtual string NodeName { get { return objectName; } }
        public abstract string NodeFlag { get; }
        public abstract PuzzleRequirement Requirement { get; }
        public abstract PuzzleReward Reward { get; }

        public virtual string Prompt { get { return verb + " " + objectName; } }
        protected virtual bool AllowRepeat { get { return false; } }

        protected PuzzleRuntime Rt { get { return PuzzleRuntime.Instance; } }
        public bool IsDone { get { return Rt != null && Rt.HasFlag(NodeFlag); } }
        /// <summary>Dipakai PuzzleInteractor: tampilkan prompt hanya jika masih bisa diinteraksi.</summary>
        public bool Available { get { return !IsDone || AllowRepeat; } }

        // ---------------------------------------------------------- Lifecycle
        protected virtual void Reset()
        {
            nodeId = PuzzleDefinition.Slug(name);
            objectName = name;
        }

        protected virtual void Awake()
        {
            initActivate = Snapshot(activateOnDone);
            initDeactivate = Snapshot(deactivateOnDone);
            EnsureCollider();
            rends = GetComponentsInChildren<Renderer>(true);
            cols = GetComponentsInChildren<Collider>(true);
        }

        protected virtual void OnEnable() { PuzzleRuntime.StateReloaded += OnReload; }
        protected virtual void OnDisable() { PuzzleRuntime.StateReloaded -= OnReload; }
        protected virtual void Start() { ApplyState(IsDone); }

        void OnReload()
        {
            bool d = IsDone;
            ApplyState(d);
            if (d) { if (onDone != null) onDone.Invoke(); }
            else if (onReset != null) onReset.Invoke();
        }

        // ---------------------------------------------------------- Interaksi
        public void Interact()
        {
            var rt = Rt;
            if (rt == null || rt.IsBusy) return;
            if (IsDone && !AllowRepeat)
            {
                rt.Toast(string.IsNullOrEmpty(alreadyDoneMessage) ? "Sudah selesai." : alreadyDoneMessage);
                return;
            }
            OnInteract();
        }

        protected abstract void OnInteract();

        protected bool CheckRequirement()
        {
            string why;
            if (Rt.Meets(Requirement, out why)) return true;
            Rt.PlaySfx(Sfx.Locked);
            Rt.Toast(why, 3f);
            return false;
        }

        /// <summary>Tandai selesai: efek di scene, lalu hadiah + dialog lewat runtime.</summary>
        protected void Finish()
        {
            ApplyState(true);
            if (onDone != null) onDone.Invoke();
            Rt.Complete(this);
        }

        // ---------------------------------------------------------- Tampilan
        protected void ApplyState(bool done)
        {
            Apply(activateOnDone, initActivate, done, true);
            Apply(deactivateOnDone, initDeactivate, done, false);
            OnApplyDone(done);
        }

        protected virtual void OnApplyDone(bool done) { }

        /// <summary>Sembunyikan/tampilkan visual + collider objek ini (dipakai ItemPickup).</summary>
        protected void SetVisible(bool visible)
        {
            if (rends != null) foreach (var r in rends) if (r != null) r.enabled = visible;
            if (cols != null) foreach (var c in cols) if (c != null) c.enabled = visible;
        }

        void Apply(GameObject[] list, bool[] init, bool done, bool doneValue)
        {
            if (list == null || init == null) return;
            for (int i = 0; i < list.Length && i < init.Length; i++)
            {
                var go = list[i];
                if (go == null || go == gameObject) continue;
                go.SetActive(done ? doneValue : init[i]);
            }
        }

        static bool[] Snapshot(GameObject[] list)
        {
            var r = new bool[list == null ? 0 : list.Length];
            for (int i = 0; i < r.Length; i++) r[i] = list[i] != null && list[i].activeSelf;
            return r;
        }

        void EnsureCollider()
        {
            if (GetComponentInChildren<Collider>() != null) return;
            var box = gameObject.AddComponent<BoxCollider>();
            var rs = GetComponentsInChildren<Renderer>();
            if (rs.Length == 0) { box.size = Vector3.one * 0.6f; return; }
            Bounds b = rs[0].bounds;
            for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
            Vector3 ls = transform.lossyScale;
            box.center = transform.InverseTransformPoint(b.center);
            box.size = new Vector3(
                b.size.x / Mathf.Max(0.0001f, Mathf.Abs(ls.x)),
                b.size.y / Mathf.Max(0.0001f, Mathf.Abs(ls.y)),
                b.size.z / Mathf.Max(0.0001f, Mathf.Abs(ls.z)));
        }

#if UNITY_EDITOR
        protected virtual string GizmoTitle { get { return GetType().Name; } }

        void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.95f, 0.8f, 0.2f);
            Gizmos.DrawWireCube(transform.position, Vector3.one * 0.5f);
            UnityEditor.Handles.Label(transform.position + Vector3.up * 0.5f, GizmoTitle + ": " + NodeName);
        }
#endif
    }
}
