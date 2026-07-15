# Hướng Dẫn Chi Tiết Trạng Thái Enemy (Enemy State Machine Guide)

Tài liệu này giải thích chi tiết toàn bộ các trạng thái (State) của Enemy trong hệ thống State Machine, cách thức hoạt động, logic chuyển trạng thái và các mốc thời gian quy định.

---

## 1. Kiến Trúc Chung (Core State Machine)

Hệ thống điều khiển trạng thái của Enemy dựa trên mô hình **Finite State Machine (FSM)**:
*   [EnemyStateMachine](file:///c:/Users/Admin/Documents/GitHub/Dark-Elf/Assets/Scripts/Enemies/Core/EnemyStateMachine.cs): Lưu trữ trạng thái hiện tại (`CurrentState`) và thực hiện việc chuyển đổi trạng thái bằng phương thức `ChangeState()`.
*   [EnemyState](file:///c:/Users/Admin/Documents/GitHub/Dark-Elf/Assets/Scripts/Enemies/Core/EnemyState.cs): Lớp cơ sở (Base Class) của tất cả các trạng thái. Nó quản lý vòng đời của trạng thái:
    *   `Enter()`: Được gọi khi bắt đầu bước vào trạng thái. Thiết lập thời điểm bắt đầu (`startTime = Time.time`) và bật animation tương ứng (`animBoolName`).
    *   `Update()`: Chạy mỗi frame để xử lý logic trạng thái.
    *   `FixedUpdate()`: Chạy mỗi chu kỳ vật lý để xử lý di chuyển/phát hiện va chạm.
    *   `Exit()`: Được gọi khi rời khỏi trạng thái, dùng để tắt animation.

---

## 2. Chi Tiết Các Trạng Thái (SubStates)

### 2.1. Trạng Thái Đứng Yên: [IdleState](file:///c:/Users/Admin/Documents/GitHub/Dark-Elf/Assets/Scripts/Enemies/SubStates/IdleState.cs)
*   **Chức năng:** Enemy đứng yên tại chỗ để nghỉ ngơi tạm thời trước khi tiếp tục hành động tiếp theo.
*   **Cách hoạt động:**
    1. Khi đi vào state, vận tốc được đưa về `0` (`SetVelocityX(0)`).
    2. Một khoảng thời gian chờ ngẫu nhiên (`idleTime`) được tính toán ngẫu nhiên giữa khoảng `minIdleTime` và `maxIdleTime` từ file cấu hình của Enemy (`stateData`).
    3. Khi thời gian hiện tại vượt qua `startTime + idleTime`, trạng thái này kết thúc (`isIdleTimeOver = true`), máy trạng thái tự động chuyển sang trạng thái tiếp theo lưu trong biến `stateAfterIdle` (thường là quay lại `MoveState`).
*   **Logic Lật Hướng (Flip):** Nếu cờ hiệu `flipAfterIdle` được bật (thông qua phương thức `SetFlipAfterIdle(true, nextState)`), Enemy sẽ tự động quay đầu ngược lại ngay lúc `Exit()` khỏi trạng thái Idle.

---

### 2.2. Trạng Thái Tuần Tra: [MoveState](file:///c:/Users/Admin/Documents/GitHub/Dark-Elf/Assets/Scripts/Enemies/SubStates/MoveState.cs)
*   **Chức năng:** Enemy di chuyển tuần tra qua lại xung quanh vị trí xuất phát (`startPos`) để canh gác.
*   **Cách hoạt động:**
    1. Khi di chuyển, vận tốc được đặt cố định bằng `movementSpeed * FacingDirection`.
    2. Liên tục kiểm tra mép vực (`!LedgeVertical`) hoặc đụng tường phía trước (`WallFront`). Nếu gặp một trong hai chướng ngại này, nó sẽ chuyển ngay sang `IdleState` để nghỉ và quay đầu.
    3. **Giới hạn phạm vi tuần tra:** Enemy tính toán ranh giới bên phải (`rightBound = startPos.x + moveDistance`) và bên trái (`leftBound = startPos.x - moveDistance`). Nếu tọa độ X vượt qua ranh giới tuần tra này theo hướng đi tương ứng, nó sẽ tự động chuyển sang `IdleState`.
    4. **Định vị lại nhà (`CheckAndPointToHome()`):** Đảm bảo nếu vì lý do nào đó (như bị đẩy lùi) Enemy nằm ngoài vùng tuần tra, nó sẽ tự quay đầu hướng về phía vùng tuần tra ban đầu.

---

### 2.3. Trạng Thái Tìm Kiếm Player: [LookForPlayerState](file:///c:/Users/Admin/Documents/GitHub/Dark-Elf/Assets/Scripts/Enemies/SubStates/LookForPlayerState.cs)
*   **Chức năng:** Sau khi mất dấu hoặc chuẩn bị tuần tra, Enemy sẽ đứng yên tìm kiếm xung quanh bằng cách quay mặt qua lại.
*   **Cách hoạt động & Thời gian:**
    1. Enemy đứng yên (`SetVelocityX(0)`).
    2. Cứ sau mỗi khoảng thời gian `timeBetweenTurns` giây, Enemy thực hiện lật mặt (`Flip()`) một lần và tăng đếm `amountOfTurnsDone`.
    3. Khi số lần lật mặt đạt giới hạn `amountOfTurns`, Enemy chuyển cờ `isAllTurnsDone = true`.
    4. Chờ nốt lượt lật cuối cùng hết thời gian (`isAllTurnsTimeDone = true`), máy trạng thái sẽ chuyển ngược về `MoveState` để tuần tra tiếp.
    5. Trong suốt quá trình này, nếu phát hiện Player nằm trong phạm vi cảm biến (`CheckPlayerInMinAgroRange()`), Enemy sẽ ngay lập tức chuyển trạng thái sang `PlayerDetectedState`.

---

### 2.4. Trạng Thái Phát Hiện Player: [PlayerDetectedState](file:///c:/Users/Admin/Documents/GitHub/Dark-Elf/Assets/Scripts/Enemies/SubStates/PlayerDetectedState.cs)
*   **Chức năng:** Enemy phát hiện thấy Player và đứng quan sát trước khi đưa ra đòn tấn công phù hợp.
*   **Cách hoạt động & Logic Thời gian:**
    1. Enemy đứng yên tại chỗ (`SetVelocityX(0)`).
    2. Cảm biến của Enemy phân loại vị trí Player:
        *   **Tầm Cận Chiến (`performCloseRangeAction`):** Check qua `CheckPlayerInCloseRangeAction()`. Nếu Player ở quá gần, Enemy sẽ ngay lập tức chuyển sang trạng thái cận chiến `MeleeAttackState` **mà không cần thời gian chờ** (chỉ cần đòn đánh đã hoàn thành thời gian hồi chiêu `attackCoolDown`).
        *   **Tầm Xa (`performLongRangeAction`):** Yêu cầu chờ một khoảng thời gian bằng **`longRangeActionTime`** (mặc định là `1.5` giây trong ScriptableObject). Khi hết thời gian chờ này, cờ `performLongRangeAction` chuyển sang `true`, cho phép Enemy chuyển sang tấn công tầm xa (`RangedAttackState`) hoặc áp sát (`ChargeState`).
        *   **Mất dấu:** Nếu Player di chuyển quá xa ngoài tầm phát hiện tối đa (`!isPlayerInMaxAgroRange`), Enemy chuyển sang trạng thái tìm kiếm `LookForPlayerState`.

---

### 2.5. Trạng Thái Áp Sát Nhanh: [ChargeState](file:///c:/Users/Admin/Documents/GitHub/Dark-Elf/Assets/Scripts/Enemies/SubStates/ChargeState.cs)
*   **Chức năng:** Enemy lao nhanh về phía Player để rút ngắn khoảng cách.
*   **Cách hoạt động & Thời gian:**
    1. Vận tốc di chuyển của Enemy tăng vọt lên tốc độ đuổi bắt (`chargeSpeed * FacingDirection`).
    2. Trạng thái kết thúc khi đụng mép vực, đụng tường, hoặc Player lọt vào tầm cận chiến để tung đòn đánh cận chiến.
    3. Nếu không bị gián đoạn, hành động áp sát sẽ tự động kết thúc khi hết thời gian lao tới cấu hình sẵn: `Time.time >= startTime + stateData.chargeTime`.

---

### 2.6. Trạng Thái Tấn Công Cơ Bản: [AttackState](file:///c:/Users/Admin/Documents/GitHub/Dark-Elf/Assets/Scripts/Enemies/SubStates/AttackState.cs)
*   **Chức năng:** Trạng thái nền của các loại tấn công.
*   **Hoạt động & Thời gian:**
    *   Ngăn không cho Enemy di chuyển trong lúc đánh (`SetVelocityX(0)`).
    *   Lưu thời điểm kết thúc đòn đánh: `lastTimeAttack = Time.time` lúc `Exit()`. Biến này làm mốc để tính toán thời gian hồi đòn đánh kế tiếp:
        $$\text{Thời gian tấn công tiếp theo} \ge \text{lastTimeAttack} + \text{attackCoolDown}$$
    *   Hàm `TriggerAttack()` được gọi từ sự kiện Animation (Animation Event) để gây sát thương vật lý/bắn đạn thực tế.
    *   Hàm `FinishAttack()` được gọi để báo hiệu đòn đánh đã hoàn thành, cho phép chuyển sang trạng thái khác.

---

### 2.7. Trạng Thái Cận Chiến: [MeleeAttackState](file:///c:/Users/Admin/Documents/GitHub/Dark-Elf/Assets/Scripts/Enemies/SubStates/MeleeAttackState.cs)
*   **Chức năng:** Thực hiện đòn đánh cận chiến gây sát thương và đẩy lùi.
*   **Cách hoạt động:**
    1. Kế thừa `AttackState`. Thiết lập thời gian hồi chiêu `attackCoolDown` lấy từ dữ liệu cận chiến `stateData.attackCoolDown`.
    2. Khi nhận sự kiện đòn đánh (`TriggerAttack()`), nó quét một vùng tròn ảo tại `attackPosition` với bán kính cấu hình sẵn (`attackRadius`).
    3. Toàn bộ các đối tượng trúng phải nằm trong Layer của Player (`whatIsPlayer`) sẽ:
        *   Nhận sát thương (`attackDame`) nếu có component `IDamageable`.
        *   Bị đẩy lùi (`knockbackStrength`, góc `knocknackAngle`) nếu có component `IKnockbackable`.

---

### 2.8. Trạng Thái Bắn Tầm Xa: [RangedAttackState](file:///c:/Users/Admin/Documents/GitHub/Dark-Elf/Assets/Scripts/Enemies/SubStates/RangedAttackState.cs)
*   **Chức năng:** Thực hiện đòn bắn đạn tầm xa hướng về phía Player.
*   **Cách hoạt động:**
    1. Kế thừa `AttackState`. Thiết lập thời gian hồi chiêu `attackCoolDown` từ `stateData.attackCoolDown`.
    2. Khi nhận sự kiện bắn (`TriggerAttack()`), nó thực hiện sinh (`GameObject.Instantiate`) thực thể viên đạn (`projectile`) tại điểm định sẵn `attackPosition`.
    3. Gọi hàm `FireProjectile()` trên viên đạn và truyền vào các thông số tốc độ bay (`projectileSpeed`), tầm bay xa tối đa (`projectileTravelDistance`), và sát thương của đạn (`projectileDamage`).

---

### 2.9. Trạng Thái Bị Choáng / Nhận Sát Thương: [HurtState](file:///c:/Users/Admin/Documents/GitHub/Dark-Elf/Assets/Scripts/Enemies/SubStates/HurtState.cs)
*   **Chức năng:** Enemy bị đứng hình khi trúng đòn của Player.
*   **Cách hoạt động & Thời gian:**
    1. Đưa vận tốc Enemy về `0`.
    2. Giữ nguyên trạng thái chịu đòn trong khoảng thời gian choáng `hurtTime` giây.
    3. Khi `Time.time >= startTime + stateData.hurtTime`, Enemy hồi phục và tự động chuyển về trạng thái tuần tra `MoveState`.

---

### 2.10. Trạng Thái Chết: [DeadState](file:///c:/Users/Admin/Documents/GitHub/Dark-Elf/Assets/Scripts/Enemies/SubStates/DeadState.cs)
*   **Chức năng:** Enemy hết máu và ngã gục.
*   **Cách hoạt động:** Phát animation chết và ngừng hoàn toàn các xử lý di chuyển hay tấn công. Trạng thái này không tự chuyển đổi đi đâu khác trừ khi có hệ thống hồi sinh ngoài hồi sinh nó.

---

## 3. Tóm Tắt Các Biến Thời Gian Quan Trọng (Có Thể Cấu Hình Qua Inspector)

| Trạng thái | Biến thời gian | Tác dụng |
| :--- | :--- | :--- |
| **IdleState** | `minIdleTime` / `maxIdleTime` | Khoảng thời gian quái đứng yên ngẫu nhiên trước khi tuần tra tiếp. |
| **MoveState** | `moveDistance` | Khoảng cách di chuyển tối đa so với tọa độ xuất phát trước khi dừng lại đổi hướng. |
| **LookForPlayerState** | `timeBetweenTurns` | Thời gian giãn cách giữa mỗi lần lật mặt tìm kiếm Player. |
| **LookForPlayerState** | `amountOfTurns` | Số lần tự lật mặt tìm kiếm trước khi quyết định bỏ cuộc và đi tuần tra tiếp. |
| **PlayerDetectedState** | `longRangeActionTime` | **Thời gian chờ (delay)** từ lúc vừa phát hiện Player cho tới khi được phép tấn công tầm xa hoặc lao tới. (Mặc định: 1.5s). |
| **AttackState** | `attackCoolDown` | Thời gian giãn cách tối thiểu giữa 2 đòn đánh (Hồi chiêu đòn đánh). |
| **ChargeState** | `chargeTime` | Thời gian tối đa quái đuổi theo Player trước khi dừng lại hoặc chuyển hành động. |
| **HurtState** | `hurtTime` | Thời gian quái bị đơ/choáng khi bị dính sát thương. |
