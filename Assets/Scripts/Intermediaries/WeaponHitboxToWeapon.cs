// WeaponHitboxToWeapon: Lớp trung gian chuyển tiếp các va chạm trigger từ Hitbox của vũ khí lên AggressiveWeapon để lưu danh sách địch

using UnityEngine;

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