using System;

namespace Vance.PuzzleToolkit
{
    /// <summary>Pabrik layar puzzle berdasarkan jenis PuzzleDefinition.</summary>
    public static class PuzzleScreens
    {
        public static PuzzleScreen Create(PuzzleDefinition def, Action onSolved)
        {
            switch (def.kind)
            {
                case PuzzleKind.Keypad: return new KeypadScreen(def, onSolved);
                case PuzzleKind.Sequence: return new SequenceScreen(def, onSolved);
                case PuzzleKind.Clock: return new ClockScreen(def, onSolved);
                case PuzzleKind.RadioDial: return new RadioScreen(def, onSolved);
                case PuzzleKind.WireMatch: return new WireScreen(def, onSolved);
                case PuzzleKind.WireCircuit: return new WireCircuitScreen(def, onSolved);
                case PuzzleKind.Jigsaw: return new JigsawScreen(def, onSolved);
            }
            return null;
        }
    }
}
