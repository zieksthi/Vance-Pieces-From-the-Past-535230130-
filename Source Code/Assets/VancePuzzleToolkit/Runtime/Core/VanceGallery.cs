using System;
using UnityEngine;

namespace Vance.PuzzleToolkit
{
    /// <summary>Satu gambar di menu GALERI.</summary>
    [Serializable]
    public class GalleryEntry
    {
        [Tooltip("Judul gambar, tampil di bawah gambar kecil dan di atas gambar besar")]
        public string title = "Gambar";
        [Tooltip("Gambarnya. Harus bertipe Sprite (2D and UI).")]
        public Sprite image;
        [Tooltip("Keterangan di bawah gambar besar. Boleh dikosongkan.")]
        [TextArea(2, 5)]
        public string caption = "";
    }

    /// <summary>
    /// Status kunci GALERI. Terbuka sekali untuk seterusnya setelah pemain menamatkan
    /// permainan, GOOD maupun BAD ending. Disimpan di perangkat, terpisah dari save
    /// game, jadi MULAI BARU tidak menguncinya lagi.
    /// </summary>
    public static class VanceGallery
    {
        public const string PrefsKey = "vance_gallery_unlocked";

        /// <summary>Sudah pernah dibuka dengan menamatkan permainan.</summary>
        public static bool IsUnlocked { get { return PlayerPrefs.GetInt(PrefsKey, 0) == 1; } }

        /// <summary>Galeri boleh dilihat: sudah dibuka, atau mode demo dinyalakan.</summary>
        public static bool IsOpen(PuzzleSettings s)
        {
            return (s != null && s.galleryAlwaysOpen) || IsUnlocked;
        }

        /// <summary>Buka galeri. Mengembalikan true kalau baru pertama kali terbuka.</summary>
        public static bool Unlock()
        {
            if (IsUnlocked) return false;
            PlayerPrefs.SetInt(PrefsKey, 1);
            PlayerPrefs.Save();
            return true;
        }

        /// <summary>Kunci lagi. Untuk mencoba dari awal.</summary>
        public static void Lock()
        {
            PlayerPrefs.DeleteKey(PrefsKey);
            PlayerPrefs.Save();
        }

        /// <summary>Jumlah gambar yang benar-benar terisi.</summary>
        public static int Count(PuzzleSettings s)
        {
            if (s == null || s.gallery == null) return 0;
            int n = 0;
            foreach (var g in s.gallery) if (g != null && g.image != null) n++;
            return n;
        }
    }
}
