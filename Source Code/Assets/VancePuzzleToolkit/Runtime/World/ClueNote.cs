using UnityEngine;

namespace Vance.PuzzleToolkit
{
    /// <summary>Catatan / surat / petunjuk yang dibaca di layar. Bisa dibaca berulang.</summary>
    [AddComponentMenu("Vance Puzzle/Clue Note")]
    public class ClueNote : PuzzleInteractable
    {
        public string title = "CATATAN";
        [TextArea(4, 12)] public string body = "";
        [Tooltip("Gambar petunjuk (opsional)")]
        public Sprite image;
        public PuzzleRequirement requirement = new PuzzleRequirement();
        [Tooltip("Hadiah saat pertama kali selesai dibaca (item, flag, dialog, tujuan baru)")]
        public PuzzleReward reward = new PuzzleReward();

        public override string NodeName { get { return "Baca " + objectName; } }
        public override string NodeFlag { get { return "note_" + NodeId; } }
        public override PuzzleRequirement Requirement { get { return requirement; } }
        public override PuzzleReward Reward { get { return reward; } }
        protected override bool AllowRepeat { get { return true; } }

        protected override void Reset()
        {
            base.Reset();
            verb = "Baca";
        }

        protected override void OnInteract()
        {
            if (!CheckRequirement()) return;
            var s = new NoticeScreen(title, body, image);
            s.Closed = () => { if (!IsDone) Finish(); };
            Rt.OpenScreen(s);
        }
    }
}
