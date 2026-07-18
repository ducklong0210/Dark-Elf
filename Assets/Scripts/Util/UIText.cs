// UIText: Tiện ích hỗ trợ tìm nhanh các component Text/TMP trong con của GameObject và gán nội dung hiển thị

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIText : MonoBehaviour
{
    private static UIText _instance;

    public static UIText instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<UIText>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("UIText");
                    _instance = go.AddComponent<UIText>();
                }
            }

            return _instance;
        }
    }

    public void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    #region Helpers (Hàm hỗ trợ)

    /// <summary>
    /// Tìm và gán nội dung text cho TMP hoặc Text legacy
    /// </summary>
    public void SetText(GameObject parent, string childName, string content)
    {
        TMP_Text tmp = FindComponentInChild<TMP_Text>(parent, childName);
        if (tmp != null)
        {
            tmp.text = content;
            return;
        }
        // Tìm và gán nội dung text cho Text cũ
        Text legacy = FindComponentInChild<Text>(parent, childName);
        if (legacy != null)
        {
            legacy.text = content;
        }
    }

    /// <summary>
    /// Tìm và gán ảnh cho Image từ danh sách kéo thả hoặc thư mục Resources
    /// </summary>
    public void SetImage(GameObject parent, string childName, string imageName)
    {
        Image img = FindComponentInChild<Image>(parent, childName);
        if (img == null) return;
        //load từ thư mục Resources/UI/Products/
        Sprite loadedSprite = Resources.Load<Sprite>("UI/Products/" + imageName);
        if (loadedSprite != null)
        {
            img.sprite = loadedSprite;
        }
        else
        {
            Debug.LogWarning(
                $"ShopUIController: Không tìm thấy ảnh '{imageName}' trong shopSprites hay Resources/UI/Shop/");
        }
    }

    /// <summary>
    /// Tìm Component từ GameObject con dựa theo tên cụ thể (Hỗ trợ tìm kiếm đệ quy sâu)
    /// </summary>
    public T FindComponentInChild<T>(GameObject parent, string childName) where T : Component
    {
        T[] components = parent.GetComponentsInChildren<T>(true);
        foreach (T comp in components)
        {
            if (comp.gameObject.name == childName)
            {
                return comp;
            }
        }

        return null;
    }

    /// <summary>
    /// Tìm và kích hoạt/vô hiệu hóa các GameObject con làm huy hiệu nổi bật / bán chạy
    /// </summary>
    public void SetBadgeActive(GameObject parent, string badgeName, bool isActive)
    {
        Transform badge = FindChildRecursive(parent.transform, badgeName);
        if (badge == null)
        {
            badge = FindChildRecursive(parent.transform, badgeName + "Badge");
        }

        if (badge != null)
        {
            badge.gameObject.SetActive(isActive);
        }
    }

    /// <summary>
    /// Hàm phụ trợ tìm kiếm Transform con theo tên (đệ quy sâu)
    /// </summary>
    public Transform FindChildRecursive(Transform parent, string childName)
    {
        if (parent.name == childName) return parent;

        for (int i = 0; i < parent.childCount; i++)
        {
            Transform found = FindChildRecursive(parent.GetChild(i), childName);
            if (found != null) return found;
        }

        return null;
    }

    #endregion
}