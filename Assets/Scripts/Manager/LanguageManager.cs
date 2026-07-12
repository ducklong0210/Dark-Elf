using System.Collections;
using UnityEngine;
using UnityEngine.Localization.Settings;

public class LanguageManager : MonoBehaviour
{
    private bool isChanging = false;

    void Start()
    {
        // khởi tạo ngôn ngu là 0 nếu chưa lưu dữ liệu có rồi sẽ lấy ra
        int savedLanguage = PlayerPrefs.GetInt("Language", 0);
        StartCoroutine(SetLocaleID(savedLanguage));
    }

    // Hàm này gắn vào Button Tiếng Việt
    public void ChangeToVietnamese()
    {
        if (isChanging) return;
        StartCoroutine(SetLocaleID(0));
    }

    // Hàm này gắn vào Button Tiếng Anh
    public void ChangeToEnglish()
    {
        if (isChanging) return;
        StartCoroutine(SetLocaleID(1));
    }

    IEnumerator SetLocaleID(int localeID)
    {
        isChanging = true;

        // Đợi hệ thống Localization nạp xong toàn bộ cấu hình nền
        yield return LocalizationSettings.InitializationOperation;

        // Kiểm tra xem ID truyền vào có hợp lệ với danh sách ngôn ngữ hiện tại không
        if (localeID >= 0 && localeID < LocalizationSettings.AvailableLocales.Locales.Count)
        {
            // Thực hiện chuyển đổi ngôn ngữ hiển thị
            LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[localeID];
            Debug.Log($"Đã đổi sang ngôn ngữ: {LocalizationSettings.SelectedLocale.LocaleName}");

            // Lưu lại giá trị vào PlayerPrefs để lưu giữ trạng thái cho lần mở game tiếp theo
            PlayerPrefs.SetInt("Language", localeID);
            PlayerPrefs.Save();
        }
        else
        {
            Debug.LogError($"Locale ID {localeID} không tồn tại trong Localization Settings!");
        }

        isChanging = false;
    }
}