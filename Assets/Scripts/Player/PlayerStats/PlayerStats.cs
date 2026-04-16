using TMPro;
using UnityEngine;
using Image = UnityEngine.UI.Image;

public class PlayerStats : MonoBehaviour
{
    public Image fillBarHP;
    public Image fillBarMP;
    public TextMeshProUGUI valueTextHP;
    public TextMeshProUGUI valueTextMP;
    // lấy giá trị hiện tại chia cho giá trị max
    public void UpdateBarHP(float currentValue, float maxValue)
    {
        fillBarHP.fillAmount = (float) currentValue / (float) maxValue;
        valueTextHP.text = currentValue.ToString() + " / " + maxValue.ToString();
    }
    public void UpdateBarMP(float currentValue, float maxValue)
    {
        fillBarMP.fillAmount = (float) currentValue / (float) maxValue;
        valueTextMP.text = currentValue.ToString() + " / " + maxValue.ToString();
    }
    
}
