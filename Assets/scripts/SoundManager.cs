using System;
using UnityEngine;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider sfxSlider;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        musicSlider.value = GameManager.manager.musicVol;
        sfxSlider.value = GameManager.manager.sfxVol;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetMusic()
    {
        GameManager.manager.musicVol = musicSlider.value;
        GameManager.manager.GetComponent<AudioSource>().volume = musicSlider.value;
    }

    public void SetSFX()
    {
        GameManager.manager.sfxVol = sfxSlider.value;
    }
    
    public void defaultLevel()
    {
        GameManager.manager.sfxVol = sfxSlider.value;
        GameManager.manager.musicVol = musicSlider.value;
        GameManager.manager.GetComponent<AudioSource>().volume = musicSlider.value;
        sfxSlider.value = 0.5f;
        musicSlider.value = 0.5f;

    }
}
