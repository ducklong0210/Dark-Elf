using UnityEngine;
using UnityEngine.UI;

public class ButtonClick : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        VoiceButtonClick();
    }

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
