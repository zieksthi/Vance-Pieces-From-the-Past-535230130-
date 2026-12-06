using UnityEngine;

namespace Vance.PuzzleToolkit
{
    /// <summary>
    /// Ganti musik otomatis saat pemain memasuki area tertentu (mis. masuk Basement).
    /// Pasang di objek kosong, beri Box Collider, centang "Is Trigger", lalu besarkan sampai menutupi ruangan.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    [AddComponentMenu("Vance Puzzle/Music Zone")]
    public class MusicZone : MonoBehaviour
    {
        [Tooltip("Nama lagu di daftar Tracks milik Music Player")]
        public string trackName = "basement";
        [Tooltip("Nama lagu saat pemain keluar dari area ini. Kosongkan untuk membiarkan lagu tetap berjalan.")]
        public string trackOnExit = "";
        [Tooltip("Tag objek pemain")]
        public string playerTag = "Player";

        void Reset()
        {
            var c = GetComponent<Collider>();
            if (c != null) c.isTrigger = true;
        }

        void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag(playerTag) || MusicPlayer.I == null) return;
            MusicPlayer.I.Play(trackName);
        }

        void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag(playerTag) || MusicPlayer.I == null) return;
            if (!string.IsNullOrEmpty(trackOnExit)) MusicPlayer.I.Play(trackOnExit);
        }

#if UNITY_EDITOR
        void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.3f, 0.7f, 1f, 0.15f);
            var c = GetComponent<BoxCollider>();
            if (c != null)
            {
                Gizmos.matrix = transform.localToWorldMatrix;
                Gizmos.DrawCube(c.center, c.size);
            }
        }
#endif
    }
}
