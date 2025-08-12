using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class Slidr : MonoBehaviour
{
    [SerializeField] private string soundName; // AudioMixer 파라미터 이름
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider slider;

    private void Start()
    {
        if (audioMixer.GetFloat(soundName, out float dB))
        {
            float linearValue = Mathf.Pow(10f, dB / 20f);
            slider.value = linearValue;
        }

        // 슬라이더 값이 바뀔 때 SetLevel 자동 연결
        slider.onValueChanged.AddListener(SetLevel);
    }

    public void SetLevel(float value)
    {
        float dB = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20;
        audioMixer.SetFloat(soundName, dB);
    }
}

