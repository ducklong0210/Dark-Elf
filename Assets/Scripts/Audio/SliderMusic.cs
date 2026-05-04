using UnityEngine;
using UnityEngine.UI;

public class SliderMusic : MonoBehaviour
{
    public Slider musicSlider;
    public Slider vfxSlider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Khi mở Menu, lấy giá trị đã lưu gán ngược lại cho thanh Slider
        if (PlayerPrefs.HasKey("MusicVolume"))
            musicSlider.value = PlayerPrefs.GetFloat("MusicVolume");
            
        if (PlayerPrefs.HasKey("VFXVolume"))
            vfxSlider.value = PlayerPrefs.GetFloat("VFXVolume");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
