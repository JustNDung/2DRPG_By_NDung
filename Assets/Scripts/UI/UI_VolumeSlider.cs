using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class UI_VolumeSlider : MonoBehaviour
{
    public Slider slide;
    public string parameterName;
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private float multiplier;
    
    /// <summary>
    /// Sets the volume of the mixer group to the value of the slider, using a logarithmic scale.
    /// </summary>
    /// <param name="value">The value of the slider, between 0 and 1.</param>
    public void SliderValue(float value) {
        mixer.SetFloat(parameterName, Mathf.Log10(value) * multiplier);
    }

    public void LoadSlider(float value) {
        if (value >= 0.001f) {
            slide.value = value;
        }
    }
}
