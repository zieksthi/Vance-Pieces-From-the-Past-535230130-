using UnityEngine;
using UnityEngine.UI;

namespace Vance.PuzzleToolkit
{
    /// <summary>
    /// Hubungkan satu Slider di menu Pengaturan ke salah satu volume.
    /// Pasang komponen ini di objek yang sudah punya komponen Slider, lalu pilih Channel-nya.
    /// Tidak perlu menulis kode apa pun.
    /// </summary>
    [RequireComponent(typeof(Slider))]
    [AddComponentMenu("Vance Puzzle/Volume Slider")]
    public class VolumeSlider : MonoBehaviour
    {
        public enum Channel { Master, Music, Sfx }

        [Tooltip("Master = semua suara, Music = musik latar, Sfx = efek suara")]
        public Channel channel = Channel.Master;
        [Tooltip("Teks opsional untuk menampilkan angka persen")]
        public Text valueLabel;

        Slider slider;

        void Awake()
        {
            slider = GetComponent<Slider>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.wholeNumbers = false;
            slider.value = Get();
            UpdateLabel(slider.value);
            slider.onValueChanged.AddListener(OnChanged);
        }

        void OnDestroy()
        {
            if (slider != null) slider.onValueChanged.RemoveListener(OnChanged);
        }

        void OnChanged(float v)
        {
            switch (channel)
            {
                case Channel.Master: VanceAudio.Master = v; break;
                case Channel.Music: VanceAudio.Music = v; break;
                case Channel.Sfx: VanceAudio.Sfx = v; break;
            }
            VanceAudio.Save();
            UpdateLabel(v);
        }

        float Get()
        {
            switch (channel)
            {
                case Channel.Music: return VanceAudio.Music;
                case Channel.Sfx: return VanceAudio.Sfx;
                default: return VanceAudio.Master;
            }
        }

        void UpdateLabel(float v)
        {
            if (valueLabel != null) valueLabel.text = Mathf.RoundToInt(v * 100f) + "%";
        }
    }
}
