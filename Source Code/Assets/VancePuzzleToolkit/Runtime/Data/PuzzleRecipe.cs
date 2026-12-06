using UnityEngine;

namespace Vance.PuzzleToolkit
{
    /// <summary>Resep penggabungan item (Hidden Object &amp; Combine). Di inventory: ketuk item A lalu item B.</summary>
    [CreateAssetMenu(menuName = "Vance Puzzle/Recipe (Gabung Item)", fileName = "Recipe_Baru")]
    public class PuzzleRecipe : ScriptableObject
    {
        public PuzzleItem itemA;
        public PuzzleItem itemB;
        public PuzzleItem result;
        [Tooltip("Item A dan B hilang setelah digabung")]
        public bool consumeInputs = true;
        [TextArea(1, 3)] public string message = "Kedua item berhasil digabungkan.";

        public bool IsValid { get { return itemA != null && itemB != null && result != null; } }

        public bool Matches(PuzzleItem a, PuzzleItem b)
        {
            if (!IsValid || a == null || b == null) return false;
            return (itemA.Id == a.Id && itemB.Id == b.Id) || (itemA.Id == b.Id && itemB.Id == a.Id);
        }
    }
}
