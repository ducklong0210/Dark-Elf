// CoreComponent: Lớp cơ sở cho các thành phần con thuộc hệ thống Core của nhân vật

using UnityEngine;

public class CoreComponent : MonoBehaviour
{
    protected Core core;

    // hàm khởi tạo, lấy core từ đối tượng cha
    protected virtual void Awake()
    {
        core = transform.parent.GetComponent<Core>();
        if (core == null)
        {
            Debug.LogError("Không có Core trên đối tượng cha");
        }
    }
}