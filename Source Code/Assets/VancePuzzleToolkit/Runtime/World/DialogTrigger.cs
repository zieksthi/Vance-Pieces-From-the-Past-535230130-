using UnityEngine;

namespace Vance.PuzzleToolkit
{
    /// <summary>
    /// Memunculkan percakapan. Dua cara pakai:
    /// - **Saat diajak bicara**: pemain mendekat lalu menekan tombol (default).
    /// - **Saat pemain lewat**: centang "Otomatis saat pemain masuk", beri Box Collider bercentang Is Trigger.
    /// </summary>
    [AddComponentMenu("Vance Puzzle/Dialog Trigger")]
    public class DialogTrigger : PuzzleInteractable
    {
        [Header("Percakapan")]
        public DialogData dialog;

        [Header("Cara memicu")]
        [Tooltip("Dialog jalan sendiri saat pemain memasuki area. Objek butuh Collider dengan Is Trigger.")]
        public bool autoOnEnter;
        [Tooltip("Tag objek pemain, untuk mode otomatis")]
        public string playerTag = "Player";
        [Tooltip("Boleh diulang. Kalau tidak dicentang, hanya sekali seumur permainan.")]
        public bool repeatable;

        bool running;

        public override string NodeName { get { return "Bicara: " + objectName; } }
        public override string NodeFlag { get { return "talk_" + NodeId; } }
        public override PuzzleRequirement Requirement { get { return dialog != null ? dialog.requirement : null; } }
        public override PuzzleReward Reward { get { return dialog != null ? dialog.reward : null; } }
        protected override bool AllowRepeat { get { return repeatable; } }

        protected override void Reset()
        {
            base.Reset();
            verb = "Bicara";
            alreadyDoneMessage = "Tidak ada yang perlu dibicarakan lagi.";
        }

        protected override void OnInteract()
        {
            Play();
        }

        void OnTriggerEnter(Collider other)
        {
            if (!autoOnEnter || running) return;
            if (!other.CompareTag(playerTag)) return;
            if (IsDone && !repeatable) return;
            if (Rt == null || Rt.IsBusy) return;
            Play();
        }

        void Play()
        {
            if (dialog == null) { if (Rt != null) Rt.Toast("Dialog Trigger belum diberi aset Dialog."); return; }
            if (!CheckRequirement()) return;

            running = true;
            bool first = !IsDone;
            Rt.ShowDialog(dialog.Resolved(), () =>
            {
                running = false;
                if (first) Finish();
            });
        }

#if UNITY_EDITOR
        protected override string GizmoTitle { get { return autoOnEnter ? "DIALOG (otomatis)" : "DIALOG"; } }
#endif
    }
}
