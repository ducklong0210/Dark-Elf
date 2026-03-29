using UnityEngine;

// WeaponHitboxToWeapon: Cầu nối giữa Collider hitbox của weapon và AggressiveWeapon
//
// SETUP TRONG UNITY:
// 1. Tạo child GameObject dưới Weapon GameObject
// 2. Gắn Collider2D (Is Trigger = true) lên child đó
// 3. Gắn script này lên cùng GameObject với Collider
// 4. Collider sẽ tự động tìm AggressiveWeapon trên parent
public class WeaponHitboxToWeapon : MonoBehaviour
{
    private AggressiveWeapon weapon;

    private void Awake()
    {
        // Leo lên tìm AggressiveWeapon trên parent
        weapon = GetComponentInParent<AggressiveWeapon>();
        if (weapon == null)
        {
            Debug.LogError("WeaponHitboxToWeapon: Không tìm thấy AggressiveWeapon trên parent GameObject!");
        }
    }

    // Khi hitbox chạm vào enemy → thêm vào danh sách mục tiêu
    private void OnTriggerEnter2D(Collider2D collision)
    {
        weapon.AddToDetected(collision);
    }

    // Khi hitbox rời khỏi enemy → xoá khỏi danh sách mục tiêu
    private void OnTriggerExit2D(Collider2D collision)
    {
        weapon.RemoveFromDetected(collision);
    }
}
