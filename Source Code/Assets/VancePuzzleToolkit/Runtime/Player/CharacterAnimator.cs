using UnityEngine;

namespace Vance.PuzzleToolkit
{
    /// <summary>
    /// Menjalankan animasi karakter (diam, jalan, lari, jongkok) berdasarkan gerakan pemain.
    ///
    /// Pasang di objek Pemain (yang punya CharacterController). Model karakter beranimasi
    /// menjadi anak objek ini, dan komponen Animator-nya dicari otomatis.
    ///
    /// Animator harus punya parameter: Speed (float) dan IsCrouching (bool).
    /// Animator seperti itu bisa dibuat otomatis lewat Vance &gt; Puzzle Toolkit, bagian KARAKTER.
    /// </summary>
    [AddComponentMenu("Vance Puzzle/Character Animator")]
    public class CharacterAnimator : MonoBehaviour
    {
        [Header("Model")]
        [Tooltip("Kosongkan untuk mencari Animator di dalam objek ini")]
        public Animator animator;

        [Header("Nama parameter di Animator")]
        public string speedParam = "Speed";
        public string crouchParam = "IsCrouching";
        public string groundedParam = "";   // kosongkan jika Animator Anda tidak punya

        [Header("Kecepatan")]
        [Tooltip("Kecepatan lari (meter/detik). Dipakai untuk mengubah kecepatan menjadi nilai 0-1.")]
        public float runSpeed = 3.6f;
        [Tooltip("Makin kecil makin cepat animasi berganti")]
        public float smoothing = 0.12f;

        [Header("Game first-person")]
        [Tooltip("Sembunyikan model dari kamera pemain, tetapi bayangannya tetap terlihat. Nyalakan untuk game orang-pertama.")]
        public bool shadowOnly = true;

        CharacterController cc;
        MobilePlayerController mobile;
        PlayerFootsteps steps;
        Vector3 lastPos;
        float speed01, velocity;

        void Awake()
        {
            if (animator == null) animator = GetComponentInChildren<Animator>();
            cc = GetComponent<CharacterController>();
            mobile = GetComponent<MobilePlayerController>();
            steps = GetComponent<PlayerFootsteps>();
            lastPos = transform.position;
            if (shadowOnly) ApplyShadowOnly();
        }

        void ApplyShadowOnly()
        {
            foreach (var r in GetComponentsInChildren<Renderer>(true))
            {
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;

                // Kamera orang-pertama tidak pernah melihat model, sehingga Unity berhenti
                // menghitung ulang batas mesh dan bayangannya ikut membeku. Baris ini mencegahnya.
                var smr = r as SkinnedMeshRenderer;
                if (smr != null) smr.updateWhenOffscreen = true;
            }
        }

        void Update()
        {
            if (animator == null) return;

            float dt = Mathf.Max(Time.deltaTime, 0.0001f);
            Vector3 delta = transform.position - lastPos;
            delta.y = 0f;
            lastPos = transform.position;

            var rt = PuzzleRuntime.Instance;
            float raw = (rt != null && rt.IsBusy) ? 0f : Mathf.Clamp01(delta.magnitude / dt / Mathf.Max(0.1f, runSpeed));
            speed01 = Mathf.SmoothDamp(speed01, raw, ref velocity, smoothing);

            if (!string.IsNullOrEmpty(speedParam)) animator.SetFloat(speedParam, speed01);

            if (!string.IsNullOrEmpty(crouchParam))
            {
                bool crouch = mobile != null ? mobile.IsCrouching : (steps != null && steps.IsCrouching);
                animator.SetBool(crouchParam, crouch);
            }

            if (!string.IsNullOrEmpty(groundedParam) && cc != null)
                animator.SetBool(groundedParam, cc.isGrounded);
        }
    }
}
