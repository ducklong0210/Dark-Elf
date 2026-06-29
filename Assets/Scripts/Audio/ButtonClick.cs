// ButtonClick: Tự động gắn âm thanh click nút UI cho Button component khi được nhấn

using UnityEngine;
using UnityEngine.UI;

public class ButtonClick : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        VoiceButtonClick();
    }

    // Đăng ký sự kiện phát SFX click cho nút bấm UI
    public void VoiceButtonClick()
    {
        Button btn = GetComponent<Button>();
        if (btn != null)
        {
            // thêm voice khi click
            btn.onClick.AddListener(() =>
            {
                if (AudioManager.instance != null)
                {
                    AudioManager.instance.PlaySFX(AudioManager.instance.clipToButton);
                }
            });
        }
    }
}