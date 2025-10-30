using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeChanger : MonoBehaviour
{
    private const float MinVolume = 0.0001f;

    [SerializeField] private AudioMixerGroup _masterMixerGroup;

    private Slider _slider;

    private void Awake()
    {
        _slider = GetComponent<Slider>();
    }

     private void OnEnable()
    {
        _slider.onValueChanged.AddListener(SetVolumeParameter);
    }

    private void OnDisable()
    {
        _slider.onValueChanged.RemoveAllListeners();
    }

    private void SetVolumeParameter(float volume)
    {
        volume = Mathf.Max(volume, MinVolume);

        _masterMixerGroup.audioMixer.SetFloat(_masterMixerGroup.name, Mathf.Log10(volume) * 20);
    }
}
