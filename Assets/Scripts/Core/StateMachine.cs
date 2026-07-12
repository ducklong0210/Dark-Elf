// // StateMachine: Hệ thống quản lý thuộc tính chỉ số cơ bản của nhân vật và áp dụng các modifier cộng dồn chỉ số

// using System.Collections.Generic;
// using UnityEngine;

// // hàm này chưa setup
// public class StateMachine
// {
//     [SerializeField] private float baseValue; // Giá trị cơ bản (VD: Sức mạnh gốc = 10)
//     private List<float> modifiers = new List<float>();

//     // Lấy giá trị thuộc tính cuối cùng sau khi đã cộng tất cả các modifier
//     public float GetValue()
//     {
//         float finalValue = baseValue;
//         foreach (float mod in modifiers)
//         {
//             finalValue += mod;
//         }

//         return finalValue;
//     }

//     // Thêm một giá trị modifier mới
//     public void AddModifier(float modifier)
//     {
//         if (modifier != 0)
//             modifiers.Add(modifier);
//     }

//     // Xóa một giá trị modifier hiện tại
//     public void RemoveModifier(float modifier)
//     {
//         if (modifier != 0)
//             modifiers.Remove(modifier);
//     }
// }

