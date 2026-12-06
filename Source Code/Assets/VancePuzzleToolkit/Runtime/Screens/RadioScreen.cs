using System;
using UnityEngine;
using UnityEngine.UI;

namespace Vance.PuzzleToolkit
{
    /// <summary>
    /// Setel frekuensi radio sampai jarum tepat pada angka petunjuk (Radio Signal).
    ///
    /// Kalau Puzzle Definition diisi suara, puzzle ini jadi puzzle telinga: desis
    /// terdengar saat frekuensi masih jauh, dan siaran yang dicari perlahan muncul
    /// saat frekuensi mendekat. Pemain bisa mencari sambil mendengarkan, tidak hanya
    /// melihat batang sinyal.
    /// </summary>
    public class RadioScreen : PuzzleScreen
    {
        readonly float target, min, max, tol;
        readonly int vMin, vMax;
        readonly AudioClip staticClip, signalClip, solvedClip;
        readonly float volume;

        RectTransform needle;
        Text freqText, signalText;
        Slider slider;
        AudioSource staticSrc, signalSrc;

        public RadioScreen(PuzzleDefinition def, Action onSolved) : base(def, onSolved)
        {
            target = def.radioTarget; min = def.radioMin; max = def.radioMax; tol = def.radioTolerance;
            vMin = Mathf.RoundToInt(min * 10f);
            vMax = Mathf.RoundToInt(max * 10f);
            // Kolom di puzzle ini menang; yang kosong diambil dari Audio Bank,
            // supaya suara radio cukup diisi sekali untuk semua puzzle radio.
            var bank = AudioBank.Current;
            staticClip = AudioBank.Pick(def.radioStaticClip, bank != null ? bank.radioStatic : null);
            signalClip = AudioBank.Pick(def.radioSignalClip, bank != null ? bank.radioSignal : null);
            solvedClip = AudioBank.Pick(def.radioSolvedClip, bank != null ? bank.radioSolved : null);
            volume = def.radioVolume;
        }

        protected override void BuildContent(RectTransform c)
        {
            var knob = UiKit.Circle(c, "Knob", new Color(0.2f, 0.19f, 0.22f));
            UiKit.Mid(knob.rectTransform, new Vector2(0.27f, 0.6f), new Vector2(240f, 240f));
            var ring = UiKit.Circle(knob.transform, "Ring", new Color(0.3f, 0.28f, 0.32f));
            UiKit.Mid(ring.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(200f, 200f));
            var nd = UiKit.Img(knob.transform, "Needle", UiKit.Accent);
            needle = nd.rectTransform;
            needle.anchorMin = new Vector2(0.5f, 0.5f); needle.anchorMax = new Vector2(0.5f, 0.5f);
            needle.pivot = new Vector2(0.5f, 0f);
            needle.anchoredPosition = Vector2.zero;
            needle.sizeDelta = new Vector2(10f, 100f);

            freqText = UiKit.Label(c, "", 72, TextAnchor.MiddleCenter, UiKit.Accent);
            UiKit.Set(freqText.rectTransform, new Vector2(0.52f, 0.5f), new Vector2(1f, 0.95f));
            signalText = UiKit.Label(c, "", 32, TextAnchor.MiddleCenter, UiKit.TextCol);
            UiKit.Set(signalText.rectTransform, new Vector2(0.52f, 0.28f), new Vector2(1f, 0.5f));

            var tune = UiKit.Rect(c, "Tune");
            UiKit.Set(tune, new Vector2(0.06f, 0f), new Vector2(0.94f, 0.2f));
            int start = (target - min < max - target) ? vMax - 10 : vMin + 10;
            start = Mathf.Clamp(start, vMin, vMax);
            slider = UiKit.MakeSlider(tune, vMin, vMax, true, start, v => OnTune(v, true));
            UiKit.Fill((RectTransform)slider.transform);

            BuildAudio(c);
            OnTune(start, false);
        }

        /// <summary>
        /// Dua pemutar suara menempel pada layar puzzle, jadi ikut terhapus sendiri
        /// saat puzzle ditutup. Tidak perlu AudioSource manual di scene.
        /// </summary>
        void BuildAudio(RectTransform c)
        {
            if (staticClip != null) staticSrc = MakeLoop(c, "RadioStatic", staticClip);
            if (signalClip != null) signalSrc = MakeLoop(c, "RadioSignal", signalClip);
        }

        static AudioSource MakeLoop(RectTransform parent, string name, AudioClip clip)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var s = go.AddComponent<AudioSource>();
            s.clip = clip;
            s.loop = true;
            s.playOnAwake = false;
            s.spatialBlend = 0f;        // 2D: terdengar sama di mana pun pemain berdiri
            s.volume = 0f;
            s.Play();
            return s;
        }

        void OnTune(float v, bool check)
        {
            float f = v / 10f;
            freqText.text = f.ToString("0.0") + " FM";
            float t = (v - vMin) / Mathf.Max(1f, vMax - vMin);
            needle.localRotation = Quaternion.Euler(0f, 0f, -Mathf.Lerp(-130f, 130f, t));

            float closeness = 1f - Mathf.Clamp01(Mathf.Abs(f - target) / Mathf.Max(0.5f, (max - min) * 0.15f));
            int bars = Mathf.RoundToInt(closeness * 20f);
            signalText.text = "SINYAL  " + new string('|', bars) + new string('.', 20 - bars);

            ApplyAudio(closeness);

            if (check && !Done)
            {
                Rt.PlaySfx(Sfx.Click);
                if (Mathf.Abs(f - target) <= tol + 0.001f)
                {
                    // Desis berhenti begitu siaran terkunci.
                    if (staticSrc != null) staticSrc.volume = 0f;
                    if (solvedClip != null) Rt.PlayClip(solvedClip);
                    Solve();
                }
            }
        }

        /// <summary>
        /// Desis dan siaran bertukar tempat: makin dekat frekuensinya, desis mengecil
        /// dan siaran menguat. Kalau hanya salah satu klip yang diisi, yang ada saja
        /// yang dipakai.
        /// </summary>
        void ApplyAudio(float closeness)
        {
            float vol = volume * VanceAudio.Sfx;
            // Dinaikkan pangkat supaya siaran baru terdengar saat benar-benar dekat.
            float near = Mathf.Pow(Mathf.Clamp01(closeness), 1.8f);

            if (staticSrc != null) staticSrc.volume = vol * Mathf.Lerp(1f, 0.12f, near);
            if (signalSrc != null) signalSrc.volume = vol * near;
        }
    }
}
