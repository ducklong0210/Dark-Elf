using TMPro;
using UnityEngine;
using Image = UnityEngine.UI.Image;

public class PlayerStats : MonoBehaviour
{
    public Image fillBarHP;
    public Image fillBarMP;
    public TextMeshProUGUI valueTextHP;

    public TextMeshProUGUI valueTextMP;

private void Awake(){
    UpdateBarHP(SaveManager.instance.currentPlayerData.currentHP, SaveManager.instance.currentPlayerData.hpMax);
    UpdateBarMP(SaveManager.instance.currentPlayerData.currentMP, SaveManager.instance.currentPlayerData.mpMax);
}

    // lấy giá trị hiện tại chia cho giá trị max
    public void UpdateBarHP(float currentValue, float maxValue)
    {
        fillBarHP.fillAmount = (float)currentValue / (float)maxValue;
        float hpLost = ((float)maxValue - (float)currentValue);
        valueTextHP.text = ((float)maxValue - hpLost).ToString();
    }

    public void UpdateBarMP(float currentValue, float maxValue)
    {
        fillBarMP.fillAmount = (float)currentValue / (float)maxValue;
        float mpLost = ((float)maxValue - (float)currentValue);
        valueTextMP.text = ((float)maxValue - mpLost).ToString();
    }
}