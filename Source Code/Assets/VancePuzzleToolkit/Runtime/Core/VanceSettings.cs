using System;
using UnityEngine;

namespace Vance.PuzzleToolkit
{
    /// <summary>
    /// Pengaturan tampilan dan kontrol: kecerahan layar dan kepekaan putaran kamera.
    /// Tersimpan otomatis di PlayerPrefs. Volume ada di VanceAudio.
    /// </summary>
    public static class VanceSettings
    {
        const string KeyBright = "vance_brightness";
        const string KeySens = "vance_sensitivity";

        static float brightness = -1f, sensitivity;

        public static event Action Changed;

        static void EnsureLoaded()
        {
            if (brightness >= 0f) return;
            brightness = PlayerPrefs.GetFloat(KeyBright, 0.55f);
            sensitivity = PlayerPrefs.GetFloat(KeySens, 0.5f);
        }

        /// <summary>0 = paling gelap, 1 = paling terang. 0.55 = normal.</summary>
        public static float Brightness
        {
            get { EnsureLoaded(); return brightness; }
            set { EnsureLoaded(); brightness = Mathf.Clamp01(value); Raise(); }
        }

        /// <summary>Kepekaan usapan layar untuk memutar kamera (0-1).</summary>
        public static float Sensitivity
        {
            get { EnsureLoaded(); return sensitivity; }
            set { EnsureLoaded(); sensitivity = Mathf.Clamp01(value); Raise(); }
        }

        /// <summary>Pengali yang dipakai kamera: 0.4x sampai 2.2x.</summary>
        public static float SensitivityScale { get { return Mathf.Lerp(0.4f, 2.2f, Sensitivity); } }

        /// <summary>Seberapa gelap lapisan hitam di layar (0 = tidak ada).</summary>
        public static float DarkOverlay { get { return Mathf.Clamp01((0.55f - Brightness) * 1.1f); } }

        static void Raise() { if (Changed != null) Changed(); }

        public static void Save()
        {
            EnsureLoaded();
            PlayerPrefs.SetFloat(KeyBright, brightness);
            PlayerPrefs.SetFloat(KeySens, sensitivity);
            PlayerPrefs.Save();
        }
    }
}
