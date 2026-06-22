# 🧠 Tài Liệu Phân Tích Kiến Thức Cốt Lõi Chi Tiết Nhất - Dự Án Dark-Elf

Tài liệu này cung cấp lời giải thích toàn diện, chi tiết mã nguồn và tư duy kiến trúc sâu sắc nhất về 4 cột trụ hệ thống trong dự án Unity **Dark-Elf**:
1. **Finite State Machine (FSM)** - Máy trạng thái quản lý hành vi nhân vật và AI.
2. **Component-Based Core System** - Hệ thống thành phần đóng gói vật lý, cảm biến và chiến đấu.
3. **Animation Events & Bridge System** - Cầu nối đồng bộ hóa hoạt ảnh với logic mã nguồn.
4. **Game Physics & Data Persistence** - Quản lý vật lý 2D nâng cao và lưu trữ dữ liệu bền vững.

---

## 🎮 1. Finite State Machine (FSM - Máy Trạng Thái Hữu Hạn)

### 1.1 Tại sao cần FSM trong lập trình Game?
Khi phát triển một trò chơi đi cảnh 2D (Platformer), nhân vật có rất nhiều hành vi phức tạp đan xen: đứng yên, chạy, nhảy lên, rơi xuống, lướt (dash), tấn công cận chiến, tấn công khi chạy, đá, bị thương, và chết.

Nếu không dùng FSM, mã nguồn sẽ rơi vào thảm họa **Spaghetti Code** (code mỳ ăn liền):
```csharp
// Ví dụ về Code tồi khi không dùng FSM
void Update() {
    if (isGrounded && !isAttacking && !isHurt) {
        // Xử lý chạy
    }
    if (jumpInput && isGrounded && !isDashing) {
        // Xử lý nhảy
    }
    // Cực kỳ khó bảo trì và dễ sinh lỗi xung đột hoạt ảnh!
}
```
**FSM giải quyết điều này bằng cách tách biệt mỗi trạng thái thành một Class độc lập kế thừa từ lớp cơ sở**. Nhân vật tại một thời điểm chỉ ở **duy nhất một trạng thái**.

### 1.2 Kiến trúc lớp và Vòng đời trạng thái (State Lifecycle)

Hệ thống FSM trong dự án được tổ chức bằng interface `IState` và các lớp thuần C# (không kế thừa `MonoBehaviour` để tăng tốc độ xử lý và dọn dẹp bộ nhớ tối ưu):

```
IState (Interface)
  └─ PlayerState (Abstract Class) ──> Các trạng thái Player cụ thể (PlayerRunState, PlayerJumpState...)
  └─ EnemyState (Abstract Class) ──> Các trạng thái Enemy cụ thể (Succubus_MoveState, Devil_MeleeAttackState...)
```

#### Mã nguồn cốt lõi của FSM Controller (`PlayerStateMachine.cs`):
```csharp
public class PlayerStateMachine
{
    public PlayerState CurrentState { get; private set; }

    public void Initialize(PlayerState startingState)
    {
        CurrentState = startingState;
        CurrentState.Enter();
    }

    public void ChangeState(PlayerState newState)
    {
        CurrentState.Exit(); // Dọn dẹp trạng thái cũ
        CurrentState = newState; // Gán trạng thái mới
        CurrentState.Enter(); // Khởi tạo trạng thái mới
    }
}
```

#### Vòng đời chi tiết của các phương thức trong `PlayerState.cs`:
1.  **`Enter()`**: Gọi **đúng 1 lần** khi thực thể chuyển từ trạng thái khác vào trạng thái này.
    *   *Nhiệm vụ:* Thiết lập tham số hoạt ảnh Animator (`SetBool`), reset các cờ điều kiện tạm thời, gán lực/vận tốc ban đầu, phát âm thanh hiệu ứng (SFX).
2.  **`Update()`**: Chạy **liên tục mỗi khung hình (Mỗi frame trong Update của MonoBehaviour)**.
    *   *Nhiệm vụ:* Đọc dữ liệu phím bấm (Input) và thực hiện kiểm tra các điều kiện để chuyển trạng thái.
3.  **`FixedUpdate()`**: Chạy **theo tần suất vật lý cố định (thường là 50 lần/giây trong FixedUpdate của MonoBehaviour)**.
    *   *Nhiệm vụ:* Thực hiện di chuyển vật lý của Rigidbody2D, lật hướng mặt nhân vật (`Flip()`).
4.  **`Exit()`**: Gọi **đúng 1 lần** ngay trước khi thực thể thoát khỏi trạng thái này để chuyển sang trạng thái mới.
    *   *Nhiệm vụ:* Tắt tham số hoạt ảnh Animator (`SetBool` về false) để chuẩn bị cho trạng thái tiếp theo nhận quyền điều khiển.

---

### 1.3 Phân tích thực tế một chu trình chuyển trạng thái của Player
Khi người chơi đang đứng yên (`PlayerIdleState`) và bấm nút **Jump**:

```
[PlayerIdleState.Update] 
  └─ Phát hiện `JumpPressed && core.CollisionSenses.Ground`
  └─ Gọi `stateMachine.ChangeState(player.jumpState)`
      ├─ [PlayerIdleState.Exit] chạy: Tắt hoạt ảnh đứng yên `isIdle = false`
      ├─ [PlayerJumpState.Enter] chạy: 
      │    ├─ Bật hoạt ảnh nhảy `isJumping = true`
      │    ├─ Gán vận tốc đi lên: `core.Movement.SetVelocityY(player.jumpForce)`
      │    └─ Reset phím bấm: `JumpPressed = false`
```

---

## 📦 2. Component-Based Architecture & Core System (Hệ Thống Core)

### 2.1 Tư duy thiết kế "Composition over Inheritance" (Ưu tiên Lắp ráp hơn Thừa kế)
Trong kiến trúc truyền thống, lập trình viên thường bắt thực thể `Player` và `Enemy` thừa kế chung một lớp cha chứa đầy đủ code vật lý, máu, cảm biến. Điều này dẫn đến lớp cha bị phình to (gọi là God Class) và rất khó tùy biến khi quái vật có các thuộc tính quá khác nhau.

Dự án sử dụng giải pháp **Core System**:
*   `Player` và `Enemy` chỉ đóng vai trò điều hướng FSM và chứa dữ liệu chỉ số.
*   Tất cả các chức năng kỹ thuật được đóng gói thành các Component độc lập dạng GameObject con mang tên **`Core`**:

```
[Entity GameObject] (Chứa FSM, Animator, Script chính)
  └─ [Core GameObject] (Child GO chứa script Core.cs)
       ├─ Movement (Di chuyển vật lý, vận tốc Rigidbody2D)
       ├─ CollisionSenses (Cảm biến va chạm, mặt đất, tường, mép vực)
       └─ Combat (Nhận damage, áp dụng knockback đẩy lùi)
```

#### Mã nguồn cách các component con tự liên kết với Core (`CoreComponent.cs`):
```csharp
public class CoreComponent : MonoBehaviour
{
    protected Core core;

    protected virtual void Awake()
    {
        // Tự động tìm kiếm thành phần Core nằm trên GameObject cha trực tiếp
        core = transform.parent.GetComponent<Core>();
        if (core == null)
        {
            Debug.LogError("Không tìm thấy Core trên đối tượng cha của " + transform.name);
        }
    }
}
```

---

### 2.2 Chi tiết 3 Component quan trọng của Core

#### A. Component Di Chuyển (`Movement.cs`):
Điều khiển vận tốc của Rigidbody2D thông qua hệ thống trục tọa độ 2D.
*   Sử dụng thuộc tính `linearVelocity` mới của Unity thay cho `velocity` cũ để tối ưu hóa hiệu năng vật lý.
*   Quản lý hướng mặt của nhân vật (`FacingDirection` bằng `1` là quay phải, `-1` là quay trái).
*   Hàm `Flip()` xoay thực thể 180 độ quanh trục Y để đảo ngược hình ảnh và hướng va chạm một cách tự nhiên:
    ```csharp
    public void Flip()
    {
        FacingDirection *= -1;
        rb2d.transform.Rotate(0f, 180f, 0f);
    }
    ```

#### B. Component Cảm Biến Va Chạm (`CollisionSenses.cs`):
Sử dụng các hàm hình học tĩnh của Unity Physics2D để kiểm tra môi trường:
*   **`Ground` (Đất)**: Dùng `Physics2D.OverlapCircle` vẽ một hình tròn nhỏ tại vị trí chân nhân vật (`groundCheck.position`) với bán kính `groundCheckRadius` và kiểm tra xem có chạm vào lớp Layer mặt đất (`whatIsGround`) không.
*   **`WallFront` (Tường trước mặt)**: Dùng `Physics2D.Raycast` bắn một tia từ vị trí trước mặt nhân vật đi theo hướng quay mặt `FacingDirection` một khoảng cách ngắn. Nếu đụng Collider thuộc layer đất/tường, trả về `true`.
*   **`LedgeVertical` (Mép vực thẳng đứng)**: Bắn một tia Raycast hướng thẳng đứng xuống đất từ điểm nhô ra trước mặt. Nếu tia này không chạm gì (trả về `null`), quái vật sẽ nhận biết phía trước là vực sâu và dừng lại.

#### C. Component Chiến Đấu (`Combat.cs`):
Xử lý việc nhận sát thương và đẩy lùi.
*   Implement giao diện `IDamageable` và `IKnockbackable`.
*   Khi bị trúng đòn, nó gọi hàm `Damage(damageAmount)`:
    *   Trừ máu (nếu đối tượng là Player, nó sẽ báo cho `PlayerHealth` trừ máu và hiển thị chữ sát thương).
    *   Kích hoạt Event sự kiện `OnDamaged` để Player tự động chuyển sang trạng thái bị thương `PlayerHurtState`.
*   Áp dụng lực đẩy lùi (`Knockback`) bằng cách tính toán vector lực chéo dựa trên góc đẩy và hướng quay mặt của kẻ tấn công, đồng thời tạm thời khóa quyền di chuyển tự do (`CanSetVelocity = false`) cho đến khi tiếp đất an toàn.

---

## 🌉 3. Animation Events & Bridge System (Sự Kiện Hoạt Ảnh & Cầu Nối)

### 3.1 Tại sao cần lớp cầu nối (Bridge/Intermediary)?
Trong mô hình FSM của dự án, các lớp trạng thái (`PlayerAttackState`, `MeleeAttackState`) **không phải** là MonoBehaviour, do đó hệ thống hoạt ảnh (Animator) của Unity không thể trực tiếp gọi các phương thức của chúng khi chạy các clip hoạt ảnh chém kiếm/bắn cung.

Để giải quyết vấn đề này, dự án thiết lập các **Lớp cầu nối trung gian** thừa kế `MonoBehaviour` gắn trực tiếp trên GameObject chính của nhân vật:

```
[Unity Animator Timeline] (Chạy hoạt ảnh vung kiếm)
       │
       ▼ (Phát Event tại frame chém kiếm)
[WeaponAnimationToWeapon.cs] (Nhận tín hiệu từ Animator Event)
       │
       ▼ (Chuyển tiếp tín hiệu sang lớp logic C#)
[AggressiveWeapon.cs] -> Bật/tắt Collider, quét mục tiêu và gây sát thương
```

---

### 3.2 Bảng so sánh Sự kiện hoạt ảnh bắt buộc giữa Player và Enemy

Sự nhầm lẫn giữa sự kiện của người chơi và quái vật là lỗi phổ biến nhất khiến game bị crash hoặc nhân vật bị đơ cứng. 

| Thuộc tính | Tấn công của Người chơi (Player Attack) | Tấn công của Kẻ địch (Enemy Attack) |
|:---|:---|:---|
| **Script nhận sự kiện** | [WeaponAnimationToWeapon.cs](file:///Users/nguyenduclong/Documents/GitHub/Dark-Elf/Assets/Scripts/Intermediaries/WeaponAnimationToWeapon.cs) | [AnimationToStateMachine.cs](file:///Users/nguyenduclong/Documents/GitHub/Dark-Elf/Assets/Scripts/Intermediaries/AnimationToStateMachine.cs) |
| **Sự kiện gây sát thương**| `AnimationActionTrigger` | `TriggerAttack` |
| **Sự kiện báo kết thúc** | `AnimationFinishTrigger` | `FinishAttack` |
| **Cơ chế quét mục tiêu** | Dùng Collider vật lý dạng `IsTrigger = true` trên Hitbox vũ khí | Dùng vòng tròn quét toán học `Physics2D.OverlapCircleAll` |
| **Hậu quả nếu đặt sai** | Animator báo lỗi không tìm thấy hàm, nhân vật kẹt vĩnh viễn ở trạng thái chém | Quái vật đứng đơ ra và không bao giờ gây được sát thương cho Player |

---

### 3.3 Cách thức hoạt động của Hitbox vũ khí (`WeaponHitboxToWeapon.cs`)
*   Vũ khí của Player có một GameObject con chứa `Collider2D` thiết lập `Is Trigger = true` và script `WeaponHitboxToWeapon`.
*   Khi người chơi chém kiếm, GameObject vũ khí được bật lên (`SetActive(true)`).
*   Nếu quái vật nằm trong vùng Collider:
    1.  Hàm `OnTriggerEnter2D(Collider2D collision)` được gọi.
    2.  Nó gửi thông tin quái vật vào danh sách phát hiện của vũ khí: `aggressiveWeapon.AddToDetected(collision);`.
    3.  Khi frame đánh đến mốc `AnimationActionTrigger`, vũ khí duyệt qua danh sách quái đã lưu và thực hiện trừ máu.
    4.  Khi quái đi ra ngoài hoặc vũ khí tắt đi, hàm `OnTriggerExit2D` sẽ xóa quái khỏi danh sách phát hiện.

---

## 💾 4. Game Physics & Data Persistence (Vật Lý & Lưu Trữ Dữ Liệu)

### 4.1 Vận tốc trực tiếp (`linearVelocity`) và Lực tác dụng (`AddForce`)

Đây là điểm cốt lõi để sửa lỗi nhân vật bật nhảy không ổn định hoặc bay cao gấp đôi bình thường khi sử dụng bệ phóng lò xo (`JumpPad`).

*   **`rb.AddForce(force, ForceMode2D.Impulse)`**:
    *   *Cơ chế:* Cộng dồn lực đẩy vào vận tốc hiện tại của Rigidbody2D. Công thức tính vận tốc thay đổi là: $\Delta v = \frac{Force}{Mass}$.
    *   *Vấn đề:* Nếu nhân vật di chuyển nhanh hoặc có nhiều collider chạm vào vùng kích hoạt trong cùng một khoảnh khắc, hàm `AddForce` bị gọi 2-3 lần. Lực đẩy lập tức cộng dồn thành $\Delta v \times 2$ hoặc $\Delta v \times 3$, làm nhân vật bay vọt lên trời.
*   **`rb.linearVelocity = new Vector2(rb.linearVelocity.x, doNay)`**:
    *   *Cơ chế:* **Gán đứt đuôi** giá trị vận tốc trục Y của Rigidbody2D bằng đúng chỉ số `doNay` tại frame đó.
    *   *Ưu điểm:* Dù hàm có bị gọi trùng lặp bao nhiêu lần trong một phần nghìn giây, giá trị vận tốc trục Y vẫn bị ép về đúng mức cố định (`doNay`). Không có sự cộng dồn lực, độ cao bật nhảy luôn ổn định 100%.

---

### 4.2 Hiện tượng xung đột xuyên thấu vật lý (Physics Depenetration)
Trong Unity, khi hai Collider rắn (không chọn `Is Trigger`) đè lấn lên nhau do hoạt ảnh dịch chuyển hoặc giãn nở kích thước (Scale), công cụ vật lý PhysX/Box2D sẽ tự động thực hiện phép toán **Depenetration**:
1.  Unity phát hiện sự xuyên thấu giữa chân Player và bệ lò xo.
2.  Unity tính toán và áp dụng một lực đẩy cực lớn tức thời để đẩy Player ra ngoài, trả lại trạng thái không chồng lấn.
3.  Lực đẩy thụ động này vô tình cộng hưởng với lực nảy của lò xo, tạo ra lỗi bật nhảy siêu cao ngẫu nhiên.

#### Cách xử lý trong [JumpPad.cs](file:///Users/nguyenduclong/Documents/GitHub/Dark-Elf/Assets/Scripts/Environment/JumpPad.cs):
```csharp
// Khi Player chạm lò xo:
if (solidCollider != null)
{
    solidCollider.enabled = false; // Tắt ngay collider rắn để tránh xuyên thấu vật lý
    Invoke(nameof(EnableSolidCollider), 0.5f); // Bật lại sau 0.5 giây khi Player đã bay lên cao an toàn
}
```

---

### 4.3 Kiến trúc lưu trữ dữ liệu bền vững (`SaveManager.cs` & `PlayerData.cs`)

Hệ thống lưu trữ sử dụng lớp tĩnh Singleton để quản lý vòng đời dữ liệu từ đầu game cho đến khi tắt game.

#### Sơ đồ cấu trúc lưu trữ và đọc dữ liệu:
```
[Bật Game / Awake] 
       │
       ▼
[SaveManager.LoadDataStart()] 
       │
       ├─► Tìm thấy file PlayerSaveData.dat: Đọc chuỗi JSON -> Nạp vào currentPlayerData
       └─► Không thấy file: Khởi tạo mới currentPlayerData = new PlayerData() (Nạp các chỉ số mặc định)
```

#### Thiết lập chỉ số mặc định an toàn để tránh lỗi hiển thị bằng 0 hoặc NullReferenceException:
Khi khởi tạo `new PlayerData()`, nếu các trường dữ liệu như `currentHP`, `hpMax` không được gán sẵn giá trị, C# sẽ tự động gán bằng `0`. Điều này làm giao diện UI hiển thị 0/0 máu khi mới vào game lần đầu. 

Do đó, các chỉ số mặc định phải được thiết lập ngay khi khởi tạo đối tượng dữ liệu trong [PlayerData.cs](file:///Users/nguyenduclong/Documents/GitHub/Dark-Elf/Assets/Scripts/DataPersistence/Data/PlayerData.cs):
```csharp
public class PlayerData
{
    // Thiết lập sẵn giá trị mặc định cho nhân vật mới tinh
    public int hpMaxBase = 120;
    public int mpMaxBase = 120;
    public int damageBase = 20;

    public int hpMax = 120;
    public int mpMax = 120;
    public int currentHP = 120;
    public int currentMP = 120;
    public int damage = 20;
    
    public int coins = 0;
    public int diamons = 0;
    public int level = 1;

    public float x = -40f;
    public float y = 1f;
    public float z = 0f;
    
    public List<string> ownedItemIds = new List<string>();
    public string equippedWeaponId = "";
    // ... các trang bị khác
}
```

#### Tách biệt hóa logic ngoài Menu chính:
*   Tại Menu chính, trong phân cảnh **chưa tồn tại** đối tượng `Player` (Player = `null`).
*   Vì vậy, các shop bán hàng (`GoldShopManager`, `DiamondShopManager`) khi giao dịch mua bán thành công sẽ thực hiện cộng/trừ trực tiếp tiền và tăng chỉ số trực tiếp vào file lưu trữ thông qua `SaveManager.instance.currentPlayerData`.
*   Sau đó gọi lưu trực tiếp xuống ổ cứng:
    ```csharp
    SaveManager.instance.SavePlayerData();
    ```
    đảm bảo dữ liệu được cập nhật ngay lập tức mà không gây crash game do gọi nhầm vào thực thể Player không tồn tại.
