using System;
using UnityEngine;

namespace Vance.PuzzleToolkit
{
    /// <summary>
    /// Pengatur volume global: Master, Musik, dan Efek Suara (SFX).
    /// Nilainya tersimpan otomatis di PlayerPrefs, jadi tetap sama saat game dibuka lagi.
    ///
    /// Dipakai dari kode:
    ///     VanceAudio.Music = 0.5f;      // 0 sampai 1
    ///     VanceAudio.Save();
    /// Atau tanpa kode: pasang komponen VolumeSlider ke Slider di menu Pengaturan Anda.
    /// </summary>
    public static class VanceAudio
    {
        const string KeyMaster = "vance_vol_master";
        const string KeyMusic = "vance_vol_music";
        const string KeySfx = "vance_vol_sfx";

        static float master = -1f, music, sfx;

        /// <summary>Dipanggil setiap volume berubah (MusicPlayer ikut menyesuaikan).</summary>
        public static event Action Changed;

        static void EnsureLoaded()
        {
            if (master >= 0f) return;
            master = PlayerPrefs.GetFloat(KeyMaster, 1f);
            music = PlayerPrefs.GetFloat(KeyMusic, 0.6f);
            sfx = PlayerPrefs.GetFloat(KeySfx, 0.9f);
            AudioListener.volume = master;
        }

        /// <summary>Volume keseluruhan (0-1).</summary>
        public static float Master
        {
            get { EnsureLoaded(); return master; }
            set { EnsureLoaded(); master = Mathf.Clamp01(value); AudioListener.volume = master; Raise(); }
        }

        /// <summary>Volume musik latar (0-1).</summary>
        public static float Music
        {
            get { EnsureLoaded(); return music; }
            set { EnsureLoaded(); music = Mathf.Clamp01(value); Raise(); }
        }

        /// <summary>Volume efek suara: langkah kaki, pintu, puzzle (0-1).</summary>
        public static float Sfx
        {
            get { EnsureLoaded(); return sfx; }
            set { EnsureLoaded(); sfx = Mathf.Clamp01(value); Raise(); }
        }

        static void Raise() { if (Changed != null) Changed(); }

        /// <summary>Simpan ke PlayerPrefs. Panggil setelah pemain selesai menggeser slider.</summary>
        public static void Save()
        {
            EnsureLoaded();
            PlayerPrefs.SetFloat(KeyMaster, master);
            PlayerPrefs.SetFloat(KeyMusic, music);
            PlayerPrefs.SetFloat(KeySfx, sfx);
            PlayerPrefs.Save();
        }

        /// <summary>Kembalikan ke nilai awal.</summary>
        public static void ResetToDefault()
        {
            master = 1f; music = 0.6f; sfx = 0.9f;
            AudioListener.volume = master;
            Save();
            Raise();
        }
    }
}
