using UnityEngine;

namespace Vance.PuzzleToolkit
{
    /// <summary>Item yang bisa diambil pemain dan disimpan di inventory (kunci, sekring, potongan dokumen, dll).</summary>
    [CreateAssetMenu(menuName = "Vance Puzzle/Item", fileName = "Item_Baru")]
    public class PuzzleItem : ScriptableObject
    {
        [Tooltip("ID unik tanpa spasi. Kosong = memakai nama aset.")]
        public string itemId;
        public string displayName = "Item";
        [TextArea(2, 6)] public string description;
        [Tooltip("Ikon di inventory (opsional). Tanpa ikon, dipakai kotak berwarna.")]
        public Sprite icon;
        public Color color = new Color(0.85f, 0.7f, 0.3f);

        public string Id { get { return string.IsNullOrEmpty(itemId) ? name : itemId.Trim(); } }
        public string Label { get { return string.IsNullOrEmpty(displayName) ? name : displayName; } }
    }
}
