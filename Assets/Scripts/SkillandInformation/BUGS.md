# Dark-Elf — Danh Sách Lỗi

## 🔴 LỖI QUAN TRỌNG — FIX NGAY

### 1. MoveState.cs — Lỗi Compiler (Dòng 24)
- **Vấn đề:** `ChangeState()` thiếu tham số
- **Fix:**
```csharp
if (enemy.CheckPlayerInMinAgroRange())
{
    enemyStateMachine.ChangeState(enemy.playerDetectedState);
}
```

### 2. LookForPlayerState.cs — Không Có Logic
- **Vấn đề:** Chỉ check player, không chuyển state → state treo mãi
- **Fix:** Thêm logic:
  - Nếu tìm thấy → chuyển sang `playerDetectedState`
  - Nếu timeout (3-5 giây) → quay về `moveState`

### 3. Succubus.cs — Thiếu Gán States
- **Vấn đề:** Chỉ gán 2/6 states → gây NullReferenceException
- **Fix:** Gán đủ cả 6:
  - ✅ `enemyIdleState`
  - ✅ `enemyMoveState`
  - ❌ `enemyAttackState` ← THIẾU
  - ❌ `enemyHurtState` ← THIẾU
  - ❌ `enemyDeadState` ← THIẾU

---

## 🟡 LỖI TRUNG BÌ

### 4. HurtState.cs — Không Biết Exit
- **Vấn đề:** Chưa implement logic thoát state
- **Fix:** Thêm timeout hoặc animation event để chuyển sang state khác

### 5. PlayerDetectedState.cs — Dòng Chưa Xong (Dòng 43)
- **Vấn đề:** `isDetectingLedge = core. ` ← comment không xong
- **Fix:** `isDetectingLedge = core.CollisionSenses.LedgeVertical;`

### 6. MeleeAttackState.cs — Chưa Có Damage Logic
- **Vấn đề:** `TriggerAttack()` trống
- **Fix:** Thêm detection + damage call

---

## 🟢 NHỎ

### 7. Succubus_HurtState.cs & Succubus_DeadState.cs
- **Vấn đề:** Override rỗng
- **Fix:** Xóa nếu không cần

### 8. Weapon.cs — Typo
- **Vấn đề:** `AnimationTurnOnFlipTigger` → `AnimationTurnOnFlipTrigger`

---

## ✅ CÁC LỖI ĐÃ FIX MỚI NHẤT (Đồng bộ Coin, Diamond, Shop & Scene Loading)

### 9. GameManager.cs — Giao diện Gameplay đè lên Menu chính
- **Vấn đề:** `GameManager.cs` chỉ ẩn các UI Gameplay khi chuyển về các Scene mang tên `"Menu"`, `"Launch"`, hoặc `""`. Tuy nhiên, Scene Menu mới của game lại tên là `"MenuNew"`. Vì GameManager không nhận diện được `"MenuNew"`, nó coi đây là màn chơi gameplay nên kích hoạt tất cả các nút ảo và hiển thị tiền đè lên giao diện Menu chính.
- **Cách sửa:** Đã thêm điều kiện kiểm tra tên `"MenuNew"` vào hàm `OnSceneLoaded` của [GameManager.cs](file:///Users/nguyenduclong/Documents/GitHub/Dark-Elf/Assets/Scripts/Manager/GameManager.cs).

### 10. UIManager.cs — Không hiển thị số Vàng và Kim Cương ở màn Menu
- **Vấn đề:** `UIManager.cs` chỉ gán text hiển thị Vàng và Kim Cương khi `CoinManager.instance` hoặc `DiamonManager.instance` khác `null`. Tuy nhiên, các manager này chỉ tồn tại trong màn chơi, dẫn đến việc giao diện Menu chính luôn hiển thị rỗng hoặc sai thông tin tiền tệ.
- **Cách sửa:** Đổi sang gán trực tiếp từ dữ liệu lưu trữ `SaveManager.instance.currentPlayerData` (vốn đã được nạp sẵn khi bật game) và thêm null-check an toàn để tránh crash khi chưa tạo dữ liệu.

### 11. ShopGemUIController.cs — Gói sản phẩm trong Shop bị tàng hình (Scale 0,0,0)
- **Vấn đề:** Prefab `ShopItem_Template` khi được đóng gói làm Prefab bị lưu giá trị Scale mặc định là `(0, 0, 0)`. Khi instantiated chạy code tạo danh sách shop, các gói hàng thừa kế tỉ lệ này nên bị thu nhỏ tuyệt đối và không hiển thị trên màn hình.
- **Cách sửa:** Đã thêm dòng code ép buộc Local Scale về `Vector3.one` (`X:1, Y:1, Z:1`) trực tiếp sau khi Instantiate trong script [ShopGemUIController.cs](file:///Users/nguyenduclong/Documents/GitHub/Dark-Elf/Assets/Scripts/Shop/ShopGemUIController.cs).

### 12. Diamond/Gold Shop Giao dịch thất bại / Không lưu ở màn hình Menu
- **Vấn đề:** Khi click mua/đổi sản phẩm, các manager (`DiamondShopManager`, `GoldShopManager`) cố gắng gọi `DiamonManager.instance` để cộng tiền và `Player.instance.SaveDataPlayer()` để lưu game. Ở ngoài Menu, các đối tượng này đều bằng `null` khiến giao dịch bị lỗi và không ghi vào file Save.
- **Cách sửa:** Sửa đổi để cộng/trừ trực tiếp vào bộ nhớ chính `SaveManager.instance.currentPlayerData`, tự động gọi ghi file ổ cứng `SaveManager.instance.SavePlayerData()` lập tức và chỉ đồng bộ ngược lại các gameplay managers nếu chúng tồn tại trong scene hiện hành.

### 13. UIManager.cs — Nguy cơ NullReferenceException khi kiểm tra HP
- **Vấn đề:** Code cũ kiểm tra `SaveManager.instance.currentPlayerData.currentHP > 0` trước khi xác minh `currentPlayerData` khác null, gây crash game nếu người chơi chưa có file save.
- **Cách sửa:** Đã đặt điều kiện chặn an toàn ở đầu hàm `Start()` của [UIManager.cs](file:///Users/nguyenduclong/Documents/GitHub/Dark-Elf/Assets/Scripts/UI/UIManager.cs).

---

## ✅ TODO

| Item | Ưu tiên | Trạng thái |
|------|---------|------------|
| PlayerDeathState — implement chết | 🔴 Cao | Chưa xong |
| RangedAttackState — bắn projectile | 🟡 Trung | Chưa xong |
| Enemy2 — enemy thứ 2 | 🟢 Thấp | Chưa xong |

---

## 🔍 CẢNH BÁO TRÀN BỘ NHỚ & ĐỀ XUẤT NÂNG CẤP HỆ THỐNG

### 1. Tràn bộ nhớ đối tượng (Object Leak) từ các Shop Managers (Cảnh Báo Đỏ 🔴)
* **Vấn đề hiện tại:** Trong Awake của các file `WeaponShopManager.cs`, `DiamondShopManager.cs`, và `GoldShopManager.cs`, khối lệnh hủy bản sao trùng lặp `Destroy(gameObject)` đang bị comment out hoặc xóa đi (chỉ gọi `return`).
* **Hậu quả:** Mỗi lần người chơi đổi cảnh, chơi lại màn hoặc quay về Menu chính, Unity sẽ sinh thêm một bản sao mới của các Shop này mà không hề hủy đi. Sau vài lần chuyển cảnh, bộ nhớ sẽ bị tràn vì tích tụ hàng chục GameObject rác chạy ngầm song song, gây suy giảm FPS nghiêm trọng và xung đột logic nút bấm.
* **Cách khắc phục:** Khôi phục lại lệnh `Destroy(gameObject);` trong khối `else` sau khi đã chuyển giao tham chiếu UI sang cho thực thể Singleton.

### 2. Tràn bộ nhớ phân bổ (Garbage Collection Spikes) từ Projectiles (Đề xuất 🟡)
* **Vấn đề hiện tại:** Mỗi lần quái vật (như `DemonArcher`) bắn tên, một GameObject đạn mới được tạo bằng lệnh `Instantiate` và sau đó bị `Destroy` khi găm vào đất hoặc trúng Player. Việc gọi liên tục Instantiate/Destroy tạo ra áp lực cực lớn cho Garbage Collector của Unity, gây ra hiện tượng giật giật màn hình (micro-stuttering) trên điện thoại cấu hình yếu.
* **Cách nâng cấp:** Triển khai mẫu thiết kế **Object Pooling** (Bể chứa đối tượng) cho mũi tên và đạn. Thay vì hủy, ta chỉ tắt hoạt động đạn (`SetActive(false)`) và tái sử dụng nó khi bắn đợt tiếp theo.

### 3. Sự phụ thuộc cứng (Tight Coupling) giữa Logic Mua Hàng và UI Panels (Đề xuất 🟢)
* **Vấn đề hiện tại:** Lớp logic `WeaponShopManager` trực tiếp lưu trữ và bật/tắt các đối tượng UI như `suceessBuy` hay `failBuy`. Khi chuyển đổi giao diện hoặc thiết kế lại UI, ta rất dễ gặp lỗi mất gán biến (NullReference).
* **Cách nâng cấp:** Sử dụng mẫu sự kiện **Event-Driven Architecture** (Cơ chế sự kiện). Khi mua hàng thành công hoặc thất bại, Manager chỉ cần kích hoạt một sự kiện (ví dụ `onBuySuccess` hoặc `onBuyFail` kiểu `UnityEvent` hoặc `System.Action`), còn việc hiển thị Panel nào sẽ do các Script UI phụ trách lắng nghe và thực hiện. Cách này tách biệt hoàn toàn logic tính tiền và logic đồ họa UI.


