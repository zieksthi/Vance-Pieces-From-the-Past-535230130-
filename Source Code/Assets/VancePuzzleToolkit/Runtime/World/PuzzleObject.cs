using UnityEngine;

namespace Vance.PuzzleToolkit
{
    /// <summary>
    /// Pasang ke objek apa pun (brankas, jam, rak, panel sekring...) lalu isi 'Definition'.
    /// Jenis mini-game mengikuti PuzzleDefinition.
    /// </summary>
    [AddComponentMenu("Vance Puzzle/Puzzle Object")]
    public class PuzzleObject : PuzzleInteractable
    {
        public PuzzleDefinition definition;

        public override string NodeName { get { return definition != null ? definition.name : objectName; } }
        public override string NodeFlag { get { return definition != null ? definition.FlagId : null; } }
        public override PuzzleRequirement Requirement { get { return definition != null ? definition.requirement : null; } }
        public override PuzzleReward Reward { get { return definition != null ? definition.reward : null; } }

        public override string Prompt
        {
            get
            {
                if (definition == null) return base.Prompt;
                return definition.verb + " " + definition.displayName;
            }
        }

        protected override void Awake()
        {
            if (definition != null && string.IsNullOrEmpty(nodeId)) nodeId = definition.puzzleId;
            base.Awake();
        }

        protected override void OnInteract()
        {
            if (definition == null) { Rt.Toast("PuzzleObject belum diberi Definition."); return; }
            if (!CheckRequirement()) return;

            if (definition.kind == PuzzleKind.ItemLock)
            {
                Rt.PlaySfx(Sfx.Unlock);
                Finish();
                return;
            }

            var screen = PuzzleScreens.Create(definition, OnMiniGameSolved);
            if (screen != null) Rt.OpenScreen(screen);
        }

        void OnMiniGameSolved()
        {
            // Passkey: jigsaw menghasilkan kode, lalu pemain mengetik kode itu di keypad.
            if (definition.kind == PuzzleKind.Jigsaw && !string.IsNullOrEmpty(definition.code))
            {
                var keypad = new KeypadScreen(definition, Finish);
                keypad.Title = definition.title;
                keypad.Instruction = "Masukkan kode yang terbentuk dari kepingan.";
                keypad.Hint = "";
                Rt.OpenScreen(keypad);
                return;
            }
            Finish();
        }

        /// <summary>Dipakai tombol TEST di Inspector (saat Play).</summary>
        public void TestOpen()
        {
            if (Rt == null) { Debug.LogWarning("[PuzzleToolkit] Tidak ada PuzzleRuntime di scene / belum Play."); return; }
            if (definition == null) return;
            if (definition.kind == PuzzleKind.ItemLock) { OnInteract(); return; }
            var screen = PuzzleScreens.Create(definition, OnMiniGameSolved);
            if (screen != null) Rt.OpenScreen(screen);
        }
    }
}
