using UnityEngine;

namespace Vance.PuzzleToolkit
{
    /// <summary>Item yang bisa diambil (kunci di vas, setengah dokumen, sekring cadangan, dll).</summary>
    [AddComponentMenu("Vance Puzzle/Item Pickup")]
    public class ItemPickup : PuzzleInteractable
    {
        public PuzzleItem item;
        [Tooltip("Opsional: syarat sebelum item bisa diambil")]
        public PuzzleRequirement requirement = new PuzzleRequirement();
        [Tooltip("Hadiah tambahan selain item (flag, dialog, tujuan baru)")]
        public PuzzleReward reward = new PuzzleReward();
        [Tooltip("Sembunyikan model setelah diambil")]
        public bool hideWhenTaken = true;

        public override string NodeName { get { return item != null ? "Ambil " + item.Label : objectName; } }
        public override string NodeFlag { get { return "pick_" + NodeId; } }
        public override PuzzleRequirement Requirement { get { return requirement; } }
        public override PuzzleReward Reward { get { return reward.WithItem(item); } }

        public override string Prompt { get { return "Ambil " + (item != null ? item.Label : objectName); } }

        protected override void Reset()
        {
            base.Reset();
            verb = "Ambil";
        }

        protected override void OnInteract()
        {
            if (item == null) { Rt.Toast("ItemPickup belum diberi Item."); return; }
            if (!CheckRequirement()) return;
            Finish();
        }

        protected override void OnApplyDone(bool done)
        {
            if (hideWhenTaken) SetVisible(!done);
        }
    }
}
