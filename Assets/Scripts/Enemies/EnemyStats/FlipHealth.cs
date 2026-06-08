using UnityEngine;

public class FlipHealth : MonoBehaviour
{
    private Transform mainCameraTransform;
    private float originalLocalScaleX;

    void Start()
    {
        if (Camera.main != null)
        {
            mainCameraTransform = Camera.main.transform;
        }

        // Tự động lưu lại giá trị Scale X gốc mà bạn đã chỉnh trong Inspector 
        originalLocalScaleX = Mathf.Abs(transform.localScale.x);
    }

    void LateUpdate()
    {
        // Giữ thanh máu luôn nhìn thẳng về phía Camera màn hình
        if (mainCameraTransform != null)
        {
            transform.LookAt(transform.position + mainCameraTransform.rotation * Vector3.forward,
                mainCameraTransform.rotation * Vector3.up);
        }

        // Khóa không cho thanh máu bị đảo chiều khi quái quay mặt
        if (transform.parent != null)
        {
            // Kiểm tra xem con quái (parent) đang có Scale X âm hay dương
            float parentScaleX = transform.parent.localScale.x;

            Vector3 currentScale = transform.localScale;

            // Nếu quái quay sang hướng âm, ta nhân thêm dấu tương ứng để thanh máu luôn giữ giá trị dương ngoài thế giới
            currentScale.x = originalLocalScaleX * Mathf.Sign(parentScaleX);

            transform.localScale = currentScale;
        }
    }
}