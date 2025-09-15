using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonSound : MonoBehaviour
{
    public AudioSource myFx;
    public AudioClip clickFx;
    public float volume;
    public Slider sliderSound;
     void Start()
    {
        Load();
        ValueMusic();
    }

    public void ClickSound()
    {
        myFx.PlayOneShot(clickFx);
    }
    public void Slidersound()
    {
        volume = sliderSound.value;
        Save();
        ValueMusic();
    }
    private void ValueMusic()
    {
        myFx.volume = volume;
        sliderSound.value = volume;

    }
    private void Save()
    {
        PlayerPrefs.SetFloat("sound", volume);
    }
    private void Load()
    {
        volume = PlayerPrefs.GetFloat("sound", volume);
    }
}
