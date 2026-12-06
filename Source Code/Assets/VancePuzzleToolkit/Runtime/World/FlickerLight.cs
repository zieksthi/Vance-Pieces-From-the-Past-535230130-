using UnityEngine;

namespace Vance.PuzzleToolkit
{
    /// <summary>Watak kedipan lampu.</summary>
    public enum FlickerStyle
    {
        /// <summary>Nyala lilin atau perapian: naik-turun lembut, tidak pernah padam.</summary>
        Lilin,
        /// <summary>Lampu neon tua: tenang agak lama, lalu kedap-kedip cepat sesaat.</summary>
        Neon,
        /// <summary>Bohlam mau putus: padam mendadak sebentar-sebentar, tidak beraturan.</summary>
        BohlamRusak,
        /// <summary>Terang-redup pelan dan teratur, seperti tarikan napas.</summary>
        Nafas
    }

    /// <summary>
    /// Lampu berkedip. Pasang ke objek yang punya komponen Light.
    ///
    /// Terang aslinya dibaca sendiri saat permainan mulai, jadi Anda cukup menyetel
    /// lampunya seperti biasa di Inspector lalu menambahkan komponen ini. Nilai yang
    /// Anda pasang di Light tetap jadi terang maksimumnya.
    /// </summary>
    [AddComponentMenu("Vance Puzzle/Flicker Light")]
    [RequireComponent(typeof(Light))]
    public class FlickerLight : MonoBehaviour
    {
        [Header("Watak kedipan")]
        public FlickerStyle style = FlickerStyle.Neon;
        [Tooltip("Seberapa dalam redupnya. 1 = sampai benar-benar padam.")]
        [Range(0f, 1f)] public float amount = 0.7f;
        [Tooltip("Kecepatan. 1 = kecepatan wajar untuk watak yang dipilih.")]
        [Range(0.2f, 4f)] public float speed = 1f;
        [Tooltip("Terang paling rendah yang masih dibolehkan, sebagai bagian dari terang asli. " +
                 "Naikkan sedikit kalau ruangan jadi terlalu gelap saat lampu padam.")]
        [Range(0f, 0.5f)] public float minimum = 0f;

        [Header("Ikut berubah (opsional)")]
        [Tooltip("Jangkauan cahaya ikut mengecil saat redup, bukan cuma terangnya")]
        public bool affectRange;
        [Tooltip("Lampu ikut bergoyang sedikit. Cocok untuk lilin dan obor.")]
        [Range(0f, 0.15f)] public float sway;
        [Tooltip("Objek bohlam atau tabung neon, supaya bahannya ikut menyala-padam. " +
                 "Bahannya harus mencentang Emission.")]
        public Renderer emissiveTarget;
        [Tooltip("Warna menyala bahan tersebut saat terang penuh")]
        public Color emissiveColor = new Color(1f, 0.86f, 0.6f);
        [Tooltip("Dengung atau bunyi listrik. Volumenya ikut naik-turun bersama cahaya.")]
        public AudioSource buzz;

        [Header("Hemat tenaga")]
        [Tooltip("Hanya berkedip kalau pemain lebih dekat dari jarak ini. 0 = selalu berkedip.")]
        public float activeDistance = 25f;

        Light lamp;
        float baseIntensity, baseRange, baseVolume;
        Vector3 basePosition;
        float seed;

        // Dipakai watak Neon dan BohlamRusak
        float stateTimer;
        bool bursting;
        float burstTimer, burstLevel;

        // Mengubah warna lewat MaterialPropertyBlock, bukan lewat material.color:
        // menyentuh material langsung membuat Unity menyalin bahannya diam-diam,
        // dan salinan itu tidak pernah ikut terhapus sampai permainan ditutup.
        MaterialPropertyBlock block;
        static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        void Awake()
        {
            lamp = GetComponent<Light>();
            baseIntensity = lamp.intensity;
            baseRange = lamp.range;
            basePosition = transform.localPosition;
            if (buzz != null) baseVolume = buzz.volume;

            // Tiap lampu diberi titik awal berbeda, supaya beberapa lampu di satu
            // ruangan tidak berkedip serentak seperti satu saklar.
            seed = Random.Range(0f, 100f);
            stateTimer = Random.Range(0.5f, 3f);

            if (emissiveTarget != null) block = new MaterialPropertyBlock();
        }

        void OnDisable()
        {
            // Dikembalikan ke keadaan semula, supaya mematikan komponen ini tidak
            // meninggalkan lampu dalam keadaan setengah redup.
            if (lamp == null) return;
            lamp.intensity = baseIntensity;
            lamp.range = baseRange;
            transform.localPosition = basePosition;
            if (buzz != null) buzz.volume = baseVolume;
            Apply(1f);
        }

        void Update()
        {
            if (lamp == null) return;

            if (activeDistance > 0.01f && !PlayerNear())
            {
                // Jauh dari pemain: lampu dibiarkan menyala tenang. Tidak ada yang
                // melihat kedipannya, jadi tidak perlu dihitung tiap frame.
                lamp.intensity = baseIntensity;
                return;
            }

            float t = Time.time * speed;
            float level;

            switch (style)
            {
                case FlickerStyle.Lilin: level = Candle(t); break;
                case FlickerStyle.Neon: level = Fluorescent(); break;
                case FlickerStyle.BohlamRusak: level = DyingBulb(); break;
                default: level = Breathing(t); break;
            }

            // amount menentukan seberapa jauh redupnya boleh turun dari terang penuh.
            level = Mathf.Lerp(1f, level, Mathf.Clamp01(amount));
            level = Mathf.Max(level, minimum);

            Apply(level);
        }

        // ------------------------------------------------------------ watak
        /// <summary>
        /// Derau Perlin, bukan Random: nilainya berubah mulus dari frame ke frame,
        /// jadi nyalanya bergoyang seperti api, tidak meloncat-loncat.
        /// </summary>
        float Candle(float t)
        {
            float a = Mathf.PerlinNoise(seed, t * 2.2f);
            float b = Mathf.PerlinNoise(seed + 31f, t * 5.7f);
            return Mathf.Clamp01(0.62f + a * 0.3f + b * 0.12f);
        }

        /// <summary>
        /// Neon tua: lama tenang, lalu satu rentetan kedip cepat. Justru jeda
        /// panjangnya yang membuat rentetan itu terasa mengagetkan.
        /// </summary>
        float Fluorescent()
        {
            float dt = Time.deltaTime * speed;

            if (!bursting)
            {
                stateTimer -= dt;
                if (stateTimer <= 0f)
                {
                    bursting = true;
                    burstTimer = Random.Range(0.18f, 0.7f);
                }
                return 1f;
            }

            burstTimer -= dt;
            if (burstTimer <= 0f)
            {
                bursting = false;
                stateTimer = Random.Range(2.5f, 9f);
                return 1f;
            }

            // Di dalam rentetan, nyalanya diundi ulang beberapa kali per detik.
            burstLevel -= dt;
            if (burstLevel <= 0f)
            {
                burstLevel = Random.Range(0.02f, 0.09f);
                return Random.value < 0.45f ? Random.Range(0f, 0.15f) : Random.Range(0.75f, 1f);
            }
            return lamp.intensity / Mathf.Max(0.0001f, baseIntensity);
        }

        /// <summary>Bohlam mau putus: menyala tenang, sesekali padam sekejap.</summary>
        float DyingBulb()
        {
            stateTimer -= Time.deltaTime * speed;
            if (stateTimer > 0f) return bursting ? 0.04f : 1f;

            bursting = !bursting;
            stateTimer = bursting ? Random.Range(0.04f, 0.22f)    // padam sekejap
                                  : Random.Range(0.6f, 4.5f);     // menyala agak lama
            return bursting ? 0.04f : 1f;
        }

        float Breathing(float t)
        {
            return 0.55f + 0.45f * Mathf.Sin(t * 1.6f + seed);
        }

        // ------------------------------------------------------------ terapkan
        void Apply(float level)
        {
            lamp.intensity = baseIntensity * level;
            if (affectRange) lamp.range = baseRange * Mathf.Lerp(0.72f, 1f, level);

            if (sway > 0.0001f)
            {
                float t = Time.time * speed;
                transform.localPosition = basePosition + new Vector3(
                    (Mathf.PerlinNoise(seed, t * 1.7f) - 0.5f) * sway,
                    (Mathf.PerlinNoise(seed + 11f, t * 1.3f) - 0.5f) * sway,
                    (Mathf.PerlinNoise(seed + 23f, t * 1.9f) - 0.5f) * sway);
            }

            if (buzz != null) buzz.volume = baseVolume * Mathf.Lerp(0.25f, 1f, level);

            if (emissiveTarget != null && block != null)
            {
                emissiveTarget.GetPropertyBlock(block);
                block.SetColor(EmissionId, emissiveColor * level);
                emissiveTarget.SetPropertyBlock(block);
            }
        }

        bool PlayerNear()
        {
            var rt = PuzzleRuntime.Instance;
            Transform p = rt != null && rt.playerRoot != null ? rt.playerRoot : null;
            if (p == null)
            {
                var cam = Camera.main;
                if (cam == null) return true;      // tidak tahu pemain di mana, anggap dekat
                p = cam.transform;
            }
            return (p.position - transform.position).sqrMagnitude <= activeDistance * activeDistance;
        }

#if UNITY_EDITOR
        void OnDrawGizmosSelected()
        {
            if (activeDistance <= 0.01f) return;
            Gizmos.color = new Color(1f, 0.85f, 0.4f, 0.35f);
            Gizmos.DrawWireSphere(transform.position, activeDistance);
        }
#endif
    }
}
