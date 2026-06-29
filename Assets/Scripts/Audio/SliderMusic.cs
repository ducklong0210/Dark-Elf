// SliderMusic: Liên kết Slider UI với AudioManager để thay đổi âm lượng Nhạc/VFX và lưu vào PlayerPrefs

using UnityEngine;
using UnityEngine.UI;

public class SliderMusic : MonoBehaviour
{
    public enum VolumeType
    {
        Music,
        VFX
    }

    public VolumeType type; // Chọn loại âm thanh 
    private Slider slider;

    void Awake()
    {
        slider = GetComponent<Slider>();
    }

    void Start()
    {
        // 1. Đồng bộ giá trị hiển thị trên Slider khi vừa vào Scene
        if (type == VolumeType.Music)
            slider.value = PlayerPrefs.GetFloat("MusicVolume", 0.75f);
        else
            slider.value = PlayerPrefs.GetFloat("VFXVolume", 0.75f);
        // 2. Lắng nghe sự kiện sau đó gán vào Slider
        slider.onValueChanged.AddListener(HandleSliderChange);
    }

    // Xử lý sự kiện khi thanh trượt Slider thay đổi giá trị
    private void HandleSliderChange(float value)
    {
        if (AudioManager.instance == null) return;

        if (type == VolumeType.Music)
            AudioManager.instance.SetMusicVolume(value); // Gọi qua instance 
        else
            AudioManager.instance.SetVFXVolume(value);
    }
}