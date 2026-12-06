using System.Collections;
using UnityEngine;

namespace Vance.PuzzleToolkit
{
    public enum DoorMotion
    {
        Swing,      // berputar pada engsel (pintu biasa)
        Slide,      // bergeser (rak buku, pintu geser, panel rahasia)
        Disappear   // langsung hilang (penghalang, puing)
    }

    /// <summary>
    /// Pintu, rak, gerbang, atau penghalang. Bisa terkunci oleh kunci (item),
    /// oleh puzzle yang harus selesai dulu, atau terbuka begitu saja.
    ///
    /// Cara termudah memasangnya: Vance &gt; Pintu &amp; Kunci.
    /// Tool itu membuat engsel otomatis supaya pintu berputar pada sisi yang benar.
    /// </summary>
    [AddComponentMenu("Vance Puzzle/Puzzle Door")]
    public class PuzzleDoor : PuzzleInteractable
    {
        [Header("Cara membuka")]
        public DoorMotion motion = DoorMotion.Swing;
        [Tooltip("Bagian yang bergerak. Kosong = objek ini sendiri. Untuk Swing, isi dengan objek engsel.")]
        public Transform movable;

        [Header("Swing (berputar)")]
        [Tooltip("Sudut membuka. Negatif untuk arah sebaliknya.")]
        public float swingAngle = 95f;

        [Header("Slide (bergeser)")]
        [Tooltip("Arah dan jarak geser, relatif terhadap pintu")]
        public Vector3 slideOffset = new Vector3(0f, 0f, 1.8f);

        [Header("Gerakan")]
        public float duration = 0.9f;
        [Tooltip("Boleh ditutup lagi setelah dibuka")]
        public bool canClose;
        [Tooltip("Menutup sendiri setelah sekian detik. 0 = tidak.")]
        public float autoCloseAfter;

        [Header("Kunci")]
        [Tooltip("Syarat agar pintu bisa dibuka. Kosongkan untuk pintu yang tidak terkunci.")]
        public PuzzleRequirement requirement = new PuzzleRequirement();
        [Tooltip("Hadiah saat pintu pertama kali terbuka")]
        public PuzzleReward reward = new PuzzleReward();

        [Header("Suara")]
        public AudioClip openClip;
        public AudioClip closeClip;
        [Tooltip("Dibunyikan saat pintu masih terkunci")]
        public AudioClip lockedClip;

        Vector3 closedPos;
        Quaternion closedRot;
        Coroutine co;
        bool open, animateNext;
        float closeTimer;
        float lastMoveTime = -10f;

        public bool IsOpen { get { return open; } }

        public override string NodeName { get { return objectName; } }
        public override string NodeFlag { get { return "door_" + NodeId; } }
        public override PuzzleRequirement Requirement { get { return requirement; } }
        public override PuzzleReward Reward { get { return reward; } }
        protected override bool AllowRepeat { get { return canClose; } }

        public override string Prompt
        {
            get
            {
                if (IsDone && canClose) return (open ? "Tutup " : "Buka ") + objectName;
                return verb + " " + objectName;
            }
        }

        protected override void Reset()
        {
            base.Reset();
            verb = "Buka";
            objectName = "Pintu";
            requirement.lockedMessage = "Pintu ini terkunci.";
            alreadyDoneMessage = "Sudah terbuka.";
        }

        protected override void Awake()
        {
            if (movable == null) movable = transform;
            closedPos = movable.localPosition;
            closedRot = movable.localRotation;
            base.Awake();
        }

        protected override void OnInteract()
        {
            if (IsDone)
            {
                // sudah pernah dibuka: tinggal buka-tutup
                if (!canClose) { Rt.Toast(alreadyDoneMessage); return; }
                // cegah sentuhan ganda / tap yang tidak sengaja langsung membalik pintu
                if (Time.unscaledTime - lastMoveTime < 0.6f) return;
                Toggle();
                return;
            }

            if (!Meets())
            {
                PlayDoorClip(lockedClip, BankLocked, Sfx.Locked);
                return;
            }

            animateNext = true;
            open = true;
            if (Rt != null) Rt.SetDoorOpen(NodeId, true);
            PlayDoorClip(openClip, BankOpen, Sfx.Unlock);
            Finish();
        }

        bool Meets()
        {
            string why;
            if (Rt.Meets(requirement, out why)) return true;
            Rt.Toast(why, 3f);
            return false;
        }

        /// <summary>Buka atau tutup. Bisa dipanggil dari UnityEvent objek lain (tuas, tombol).</summary>
        public void Toggle() { SetOpen(!open); }

        public void SetOpen(bool value)
        {
            if (open == value) return;
            open = value;
            lastMoveTime = Time.unscaledTime;
            if (Rt != null) Rt.SetDoorOpen(NodeId, open);
            PlayDoorClip(open ? openClip : closeClip, open ? BankOpen : BankClose,
                         open ? Sfx.Unlock : Sfx.Click);
            StartAnimation();
            closeTimer = open && autoCloseAfter > 0f ? autoCloseAfter : 0f;
        }

        void Update()
        {
            if (closeTimer <= 0f) return;
            closeTimer -= Time.deltaTime;
            if (closeTimer <= 0f && open) SetOpen(false);
        }

        protected override void OnApplyDone(bool done)
        {
            if (movable == null) return;

            // 'done' hanya berarti pintu ini SUDAH TIDAK TERKUNCI, bukan sedang
            // terbuka. Keadaan buka-tutupnya disimpan sendiri, supaya pintu yang
            // pemain tutup lagi tidak menganga semua begitu permainan dilanjutkan.
            open = done && (animateNext || Rt == null || Rt.IsDoorOpen(NodeId));

            if (open && animateNext && isActiveAndEnabled)
            {
                animateNext = false;
                StartAnimation();
                closeTimer = autoCloseAfter > 0f ? autoCloseAfter : 0f;
                return;
            }
            animateNext = false;
            Stop();
            ApplyInstant(open);      // keadaan buka-tutup, bukan status terkunci
        }

        void ApplyInstant(bool o)
        {
            switch (motion)
            {
                case DoorMotion.Swing:
                    movable.localRotation = o ? closedRot * Quaternion.Euler(0f, swingAngle, 0f) : closedRot;
                    movable.localPosition = closedPos;
                    break;
                case DoorMotion.Slide:
                    movable.localPosition = o ? closedPos + slideOffset : closedPos;
                    movable.localRotation = closedRot;
                    break;
                case DoorMotion.Disappear:
                    movable.gameObject.SetActive(!o);
                    break;
            }
        }

        void StartAnimation()
        {
            if (motion == DoorMotion.Disappear || !isActiveAndEnabled) { ApplyInstant(open); return; }
            Stop();
            co = StartCoroutine(Animate(open));
        }

        void Stop()
        {
            if (co != null) { StopCoroutine(co); co = null; }
        }

        IEnumerator Animate(bool opening)
        {
            Vector3 p0 = movable.localPosition;
            Quaternion r0 = movable.localRotation;
            Vector3 p1 = motion == DoorMotion.Slide && opening ? closedPos + slideOffset : closedPos;
            Quaternion r1 = motion == DoorMotion.Swing && opening ? closedRot * Quaternion.Euler(0f, swingAngle, 0f) : closedRot;

            float t = 0f, d = Mathf.Max(0.05f, duration);
            while (t < 1f)
            {
                t += Time.deltaTime / d;
                float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));
                movable.localPosition = Vector3.Lerp(p0, p1, k);
                movable.localRotation = Quaternion.Slerp(r0, r1, k);
                yield return null;
            }
            co = null;
        }

        /// <summary>
        /// Tiga tingkat: kolom di pintu ini menang, lalu suara pintu dari Audio Bank,
        /// lalu nada bawaan toolkit. 'fromBank' sudah dipilih pemanggil, supaya di
        /// sini tidak perlu menebak-nebak suara mana yang sedang dimainkan.
        /// </summary>
        void PlayDoorClip(AudioClip clip, AudioClip fromBank, Sfx fallback)
        {
            if (Rt == null) return;
            if (clip == null) clip = fromBank;
            if (clip != null) Rt.PlayClip(clip);
            else Rt.PlaySfx(fallback);
        }

        AudioClip BankOpen { get { var b = AudioBank.Current; return b != null ? b.doorOpen : null; } }
        AudioClip BankClose { get { var b = AudioBank.Current; return b != null ? b.doorClose : null; } }
        AudioClip BankLocked { get { var b = AudioBank.Current; return b != null ? b.doorLocked : null; } }

#if UNITY_EDITOR
        protected override string GizmoTitle { get { return "PINTU (" + motion + ")"; } }

        void OnDrawGizmosSelected()
        {
            var m = movable != null ? movable : transform;
            Gizmos.color = new Color(1f, 0.8f, 0.2f, 0.9f);
            if (motion == DoorMotion.Slide)
                Gizmos.DrawLine(m.position, m.TransformPoint(m.InverseTransformPoint(m.position) + slideOffset));
            if (motion == DoorMotion.Swing)
            {
                Gizmos.DrawSphere(m.position, 0.08f);
                Gizmos.DrawRay(m.position, m.rotation * Quaternion.Euler(0f, swingAngle, 0f) * Vector3.forward);
            }
        }
#endif
    }
}
