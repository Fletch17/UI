using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsWindow : MonoBehaviour
{
   private const string ButtonsVolume = "ButtonsVolume";
   private const string OverallVolume = "OverallVolume";
   private const string BackgroundVolume = "BackgroundVolume";
   private const float MinVolume = 0.0001f;

   [SerializeField] private AudioMixerGroup _masterMixer;
   [SerializeField] private Slider[] _volumeSliders;

   private bool _isVolumeOn = true;

   public void ChangeButtonsVolume(float volume)
   {
      SetVolumeParameter(ButtonsVolume, volume);
   }

   public void ChangeOverallVolume(float volume)
   {
      SetVolumeParameter(OverallVolume, volume);
   }

   public void ChangeBackgroundVolume(float volume)
   {
      SetVolumeParameter(BackgroundVolume, volume);
   }

   public void SwitchVolume()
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

   private void SetVolumeParameter(string parameterName, float volume)
   {
      volume = Mathf.Max(volume, MinVolume);

      _masterMixer.audioMixer.SetFloat(parameterName, Mathf.Log10(volume) * 20);
   }
}
