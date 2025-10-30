using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundSwitcher : MonoBehaviour
{
    [SerializeField] private Slider[] _volumeSliders;

    private Button _button;
    private bool _isVolumeOn = true;

    private void Awake()
    {
        _button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        _button.onClick.AddListener(SwitchVolume);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveAllListeners();
    }

    private void SwitchVolume()
    {
        _isVolumeOn = !_isVolumeOn;

        if (_isVolumeOn)
        {
            foreach (var slider in _volumeSliders)
            {
                slider.value = slider.maxValue;
            }
        }
        else
        {
            foreach (var slider in _volumeSliders)
            {
                slider.value = slider.minValue;
            }
        }

        foreach (var slider in _volumeSliders)
        {
            slider.interactable = _isVolumeOn;
        }
    }
}
