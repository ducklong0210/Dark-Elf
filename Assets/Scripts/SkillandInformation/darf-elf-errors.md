# 🚨 Darf-Elf — Danh Sách Lỗi & TODO

> **Lưu ý:** File này chứa các lỗi đã biết, các vấn đề cần fix (TODO) và những phần chưa hoàn thiện trong hệ thống.
---

## 🐛 Lịch sử Bug đã fix

### [2026-04-09] - Fix Attack System (Đợt 1)

| # | File bị lỗi | Mô tả lỗi | Cách sửa |
|:-:|-------------|-----------|----------|
| 1 | `AnimationToStateMachine.cs` | `attackState.TriggerAttack()` crash NullReferenceException vì `attackState` chưa được gán (chỉ gán khi Enter AttackState) | Thêm null-check + `Debug.LogWarning` trước khi gọi |
| 2 | `WeaponAnimationToWeapon.cs` | Dùng `Start()` để tìm Weapon nhưng Weapon đã bị `SetActive(false)` → không tìm được | Chuyển sang `Awake()`, dùng `GetComponentInChildren<Weapon>(true)` (kể cả inactive) + null-check mọi method |
| 3 | `PlayerRunState.cs` | `attackPressed`/`kickPressed` không reset → mỗi frame tiếp theo trong state mới vẫn thấy pressed → loop vô hạn | Thêm `AttackPressed = false` / `KickPressed = false` ngay trước `ChangeState()` |
| 4 | `PlayerKickState.cs` | Không check `isAbilityDone` → bỏ qua toàn bộ animation, chuyển state ngay lập tức | Thêm `isAbilityDone = false` trong `Enter()`, thêm `if (!isAbilityDone) return;` trong `Update()` |
| 5 | `Combat.cs` | `core.CollisionSenses` dùng như bool → compile error hoặc logic sai | Đổi thành `core.CollisionSenses.Ground` |
| 6 | `PlayerIdleState.cs` | Toàn bộ Attack/Kick input check bị **comment out** → không thể attack từ Idle | Uncomment + thêm proper reset logic |

### [2026-04-09] - Fix Running Attack + KickState (Đợt 2)

| # | File bị lỗi | Mô tả lỗi | Cách sửa |
|:-:|-------------|-----------|----------|
| 7 | `PlayerAttackState.cs` | Không tắt bool cũ trước khi set bool mới → Animator nhận 2 bool = true cùng lúc → animation đơ | Luôn tắt bool kia trước: `SetBool("isRunningAttack", false)` rồi mới `SetBool("isAttacking", true)` |
| 8 | `PlayerAttackState.cs` | `AnimationStopMovementTrigger` gọi `SetPlayerVelocity(0)` → bật `setVelocity=true` với value=0 → override running slide animation | Thêm method riêng `StopPlayerVelocity()` chỉ tắt flag `setVelocity = false` mà không đặt value |
| 9 | `Weapon.cs` | `AnimationStopMovementTrigger()` gọi `attackState.SetPlayerVelocity(0f)` sai | Đổi sang `attackState.StopPlayerVelocity()` |
| 10 | `PlayerKickState.cs` | `base.Enter()` bị gọi **2 lần** do paste nhầm → state bị init 2 lần, animation bẩn | Xóa dòng `base.Enter()` thừa (chỉ giữ lại 1) |

### [2026-04-09] - Fix Chain Attack (Đợt 3)

| # | File bị lỗi | Mô tả lỗi | Cách sửa |
|:-:|-------------|-----------|----------|
| 11 | `PlayerAttackState.cs` | Chain attack gọi `ChangeState(attackState)` trên cùng object → `Exit()` tắt bool, `Enter()` bật bool, tất cả trong **1 frame** → Animator không nhận thay đổi → animation freeze | Tạo `RestartAttack()` — không gọi `ChangeState`, chỉ reset nội bộ trong cùng state + gọi lại `PlayAttackAnimation()` |
| 12 | `PlayerAttackState.cs` | `CheckIfShouldFlip` (thao tác Rigidbody) đặt trong `Update()` → không đồng bộ physics | Chuyển toàn bộ flip check sang `FixedUpdate()` |
| 13 | `PlayerKickState.cs` | `base.Enter()` bị thêm lại lần nữa (lần 2 sau fix #10) | Xóa lần nữa |

### [2026-04-19] - Fix Combat Detection (Player → Enemy + Enemy → Player)

| # | File bị lỗi | Mô tả lỗi | Cách sửa |
|:-:|-------------|-----------|----------|
| 14 | `AggressiveWeapon.cs` | `GetComponentInParent<IDamageable>()` tìm **LÊN** hierarchy, nhưng `Combat` (IDamageable/IKnockbackable) nằm trên Core **CHILD** của Enemy → không tìm thấy → enemy không nhận damage lẫn knockback | Đổi sang `collision.transform.root.GetComponentInChildren<IDamageable>()` — tìm từ root xuống children |
| 15 | `MeleeAttackState.cs` | `obj.GetComponent<IDamageable>()` chỉ tìm trên **cùng GO** với Collider, nhưng Player's `Combat` nằm trên Core child → không tìm thấy | Đổi sang `obj.transform.root.GetComponentInChildren<IDamageable>()` — tìm từ root xuống children |

---

### [2026-06-11] - Fix Currency Sync, Shop UI, Scale, and Scene Loading

| # | File bị lỗi | Mô tả lỗi | Cách sửa |
|:-:|-------------|-----------|----------|
| 16 | `GameManager.cs` | Không ẩn UI gameplay khi chuyển về MenuNew, làm đè nút ảo và hiển thị tiền lên Menu chính. | Thêm `"MenuNew"` vào danh sách kiểm tra các scene dạng Menu trong `OnSceneLoaded()`. |
| 17 | `UIManager.cs` | Không hiển thị tiền ở Menu chính do phụ thuộc `CoinManager.instance` / `DiamonManager.instance` (chỉ có ở Gameplay). | Đổi sang đọc trực tiếp từ dữ liệu bền vững `SaveManager.instance.currentPlayerData`. |
| 18 | `ShopGemUIController.cs` | Gói hàng nhân bản bị tàng hình vì Prefab lưu Local Scale mặc định là `(0, 0, 0)`. | Thêm dòng code ép buộc `localScale = Vector3.one` ngay sau khi `Instantiate()`. |
| 19 | `DiamondShopManager.cs` / `GoldShopManager.cs` | Yêu cầu phải có `Player.instance` và gameplay managers mới cộng tiền và lưu game, lỗi khi gọi ở màn Menu. | Thay thế bằng việc cộng/trừ trực tiếp vào `SaveManager.instance.currentPlayerData` và tự động ghi đè file lưu trữ `SaveManager.instance.SavePlayerData()` lập tức. |
| 20 | `UIManager.cs` | Nguy cơ crash NullReferenceException khi truy xuất HP của người chơi trước khi null-check dữ liệu lưu trữ. | Đặt điều kiện chặn `if (SaveManager.instance == null || SaveManager.instance.currentPlayerData == null) return;` ở đầu `Start()`. |

---

### [2026-06-30] - Fix Controls, Kick Damage, and Shop UI references (Đợt 5 - Hôm Nay)

| # | File bị lỗi | Mô tả lỗi | Cách sửa |
|:-:|-------------|-----------|----------|
| 21 | `PlayerInputHandler.cs` | Lỗi hết hạn Buffer của đòn Dash ngay lập tức trong cùng frame khi nhấn phím, do check so sánh với `player.lastDashTime` thay vì thời điểm nhấn phím thực tế. | Đổi so sánh thời gian trong hàm `Update()` sang `dashPressTime` để buffer hoạt động chính xác. |
| 22 | `PlayerInputHandler.cs` | Đăng ký 2 bộ Input Handler (trên Player cho bàn phím và trên UI Canvas cho Touch) ghi đè phím của nhau làm nhân vật không nhận phím. | Chuyển đổi các biến ghi nhận thời điểm bấm nút (`attackPressTime`, `kickPressTime`, `dashPressTime`) thành `static` để đồng bộ thời gian giữa bàn phím và touch. |
| 23 | `WeaponAnimationToWeapon.cs` | Nhân vật bị kẹt cứng ở trạng thái đá (KickState) không tự động thoát về Idle/Run được. | Sửa đổi sự kiện kết thúc hoạt ảnh `AnimationFinishTrigger()` để gửi tiếp tín hiệu hoàn thành sang State Machine đang hoạt động của Player (`Player.instance.stateMachine.CurrentState`). |
| 24 | `PlayerKickState.cs` | Đòn đá không gây sát thương lên quái vì không kích hoạt được collider/hitbox của vũ khí. | Bổ sung lệnh `player.weapon.EnterWeapon()` trong `Enter()` và `player.weapon.ExitWeapon()` trong `Exit()` của KickState để bật/tắt collider trong hoạt ảnh đá. |
| 25 | `AggressiveWeapon.cs` | Đòn đá gây sát thương bằng đúng sát thương của thanh kiếm đang cầm (Vũ khí trang bị). | Sửa đổi hàm `CheckMeleeAttack()` để kiểm tra nếu người chơi đang đá (`PlayerKickState`), sẽ bỏ qua chỉ số vũ khí và dùng lực đá cơ bản `15` + sát thương gốc nhân vật. |
| 26 | `WeaponShopManager.cs` / `DiamondShopManager.cs` / `GoldShopManager.cs` | Lỗi UnassignedReferenceException trỏ vào UI (`failBuy`) khi mua hàng sau khi load/chuyển scene. | Chuyển đổi logic Singleton: Khi scene mới được load, đối tượng Shop mới sẽ bàn giao các tham chiếu UI của scene hiện tại cho instance duy nhất rồi mới tự hủy. |
| 27 | `WeaponShopManager.cs` / `DiamondShopManager.cs` / `GoldShopManager.cs` | Tràn bộ nhớ đối tượng (Object Leak) do người dùng comment out lệnh hủy bản sao Shop Manager (`Destroy(gameObject)`) trong khối `else` của hàm Awake. | Khuyến cáo khôi phục `Destroy(gameObject)` trong phần `else` để tránh nhân bản hàng chục đối tượng Shop chạy song song khi chuyển cảnh liên tục. |

---

## 🚧 TODO / Chưa hoàn thiện

| Ưu tiên | File/Tính năng | Việc cần làm |
|---------|----------------|--------------| 
| 🔴 Cao | `PlayerDeathState.cs` | Implement logic chết: trigger `isDeath` animation, disable input, hiện Game Over UI |
| ✅ Đã xong | Player Attack Animation | Animation Event `AnimationActionTrigger` + `AnimationFinishTrigger` đã được thêm đúng |
| 🟡 Trung | `RangedAttackState.cs` | Implement logic bắn projectile + tích hợp D_RangedAttackState data |
| 🟡 Trung | `Weapon.cs` | Fix typo: `AnimationTurnOnFlipTigger` → `AnimationTurnOnFlipTrigger` |
| 🟡 Trung | `Combat.cs` | Phân biệt Player Combat vs Enemy Combat rõ hơn (hiện tại check PlayerHealth singleton) |
| 🟡 Trung | Enemy Hurt/Dead | Succubus_HurtState và Succubus_DeadState chưa có logic chuyển state (trống) |
| 🟢 Thấp | `Enemy2.cs` | Implement enemy thứ 2 |
| ✅ Đã xong | `PlayerCollision.cs` | Đã có CoinManager/DiamonManager và liên kết UI hiển thị đầy đủ |
| 🟢 Thấp | `StateMachine.cs` | Tích hợp Stat Modifier System vào PlayerStats/Enemy |

---



---


# 📋 Phân Tích & Tối Ưu Hóa Hệ Thống Enemy

> **Cập nhật:** 2026-04-14  
> **Trạng thái code:** ⚠️ **CHƯA ỔN** — Nhiều logic chưa hoàn thiện, có thừa, có lỗi

---

## 🚨 TÓCHỂ ĐỀ CHÍNH

### **1️⃣ LookForPlayerState — CHƯA IMPLEMENT XONG (CRITICAL)**

**File:** `SubStates/LookForPlayerState.cs`  
**Vấn đề:** BaseClass chỉ check `isPlayerInMinAgroRange` nhưng **không chuyển state** → **Logic treo**

```csharp
// ❌ Hiện tại (SubStates/LookForPlayerState.cs)
public override void Update()
{
    base.Update();
    // ⚠️ KHÔNG CÓ LOGIC → State treo mãi mãi!
}

public override void FixedUpdate()
{
    base.FixedUpdate();
    isPlayerInMinAgroRange = enemy.CheckPlayerInMinAgroRange();
    // ⚠️ Chỉ check, không làm gì
}
```

**Impact:** Succubus bay vào LookForPlayerState mà không bao giờ thoát → **Game freeze**

---

### **2️⃣ Succubus — GÁN THIẾU STATES VÀO BASE CLASS (HIGH)**

**File:** `Succubus.cs` — Awake()

```csharp
// ❌ Hiện tại — Chỉ gán 2/6 states
base.enemyIdleState = this.idleState;
base.enemyMoveState = this.moveState;
// ❌ THIẾU:
// base.enemyAttackState = this.meleeAttackState;
// base.enemyHurtState = this.hurtState;
// base.enemyDeadState = this.deadState;
```

**Consequence:**
- MoveState gọi `enemy.enemyIdleState.SetFlipAfterIdle()` ✅ OK
- AggressiveWeapon hay HurtState gọi `enemy.enemyHurtState` → **NullRef** ❌
- Nếu add logic vào DeadState mà quên gán → **NullRef** ❌

---

### **3️⃣ MoveState — BUG COMPILER ERROR (HIGH)**

**File:** `SubStates/MoveState.cs` — Line 24

```csharp
// ❌ Thiếu tham số!
if (enemy.CheckPlayerInMinAgroRange())
{
    enemyStateMachine.ChangeState();  // ← ERROR: Missing required parameter!
}
```

**Fix:**
```csharp
// ✅ 
if (enemy.CheckPlayerInMinAgroRange())
{
    // Tùy logic: chuyển sang PlayerDetected (Succubus) hay AttackState?
    if (enemy.playerDetectedState != null)
        enemyStateMachine.ChangeState(enemy.playerDetectedState);
}
```

---

### **4️⃣ HurtState — CHƯA IMPLEMENT (MEDIUM)**

**File:** `SubStates/HurtState.cs`

```csharp
public class HurtState : EnemyState
{
    // ...
    public override void Update()
    {
        base.Update();
        // ⚠️ KHÔNG CÓ LOGIC
        // Không biết khi nào thoát state!
        // Không tracking animation finish!
    }
}
```

**Problem:** Sau khi animation hurt play xong, enemy không tự chuyển sang state tiếp theo

**Fix pattern:** Giống như IdleState + PlayerDetectedState:
```csharp
private bool isHurtTimeOver;

public override void Update()
{
    base.Update();
    
    // Chờ khi hurt animation xong (trigger từ Animation Event)
    // Hoặc theo thời gian cố định:
    if (Time.time >= startTime + stateData.hurtDuration)
    {
        isHurtTimeOver = true;
        if (enemy.currentHealth > 0)
        {
            enemyStateMachine.ChangeState(enemy.playerDetectedState);
            // Hoặc moveState nếu player xa
        }
    }
}
```

---

### **5️⃣ Succubus_HurtState & Succubus_DeadState — THỪA CODE (LOW)**

**File:** `EnemySpecific/Succubus/Succubus_HurtState.cs` & `Succubus_DeadState.cs`

```csharp
// ❌ Thừa — Chỉ override không làm gì cả
public override void Update()
{
    base.Update();  // ← Chỉ gọi base, không add logic
}

public override void FixedUpdate()
{
    base.FixedUpdate();  // ← Chỉ gọi base, không add logic
}
```

**Action:**  
- Xóa toàn bộ override khống không cần thiết
- Giữ lại chỉ khi có logic Succubus-specific

---

### **6️⃣ MeleeAttackState — BASE CLASS CHƯA IMPLEMENT (MEDIUM)**

**File:** `SubStates/MeleeAttackState.cs`

```csharp
public class MeleeAttackState : AttackState
{
    public override void TriggerAttack()
    {
        base.TriggerAttack();
        // ⚠️ BASE class không implement
    }
}
```

**Need:** Implement actual damage logic trong base hay Succubus-specific?

**Recommendation:**  
```csharp
// SubStates/MeleeAttackState.cs
public override void TriggerAttack()
{
    // Gọi Collider detection (như AggressiveWeapon làm cho Player)
    Collider2D[] hits = Physics2D.OverlapCircleAll(attachPosition.position, stateData.attackRadius, 
        stateData.whatIsPlayer);
    
    foreach (var hit in hits)
    {
        var target = hit.GetComponent<IDamageable>();
        if (target != null)
        {
            target.Damage(stateData.damageAmount);
        }
    }
}
```

---

### **7️⃣ PlayerDetectedState — THIẾU COMPLETION (MEDIUM)**

**File:** `SubStates/PlayerDetectedState.cs` — Line 43

```csharp
public override void FixedUpdate()
{
    // ...
    // isDetectingLedge = core.  // ❌ Comment chưa xong!
}
```

**Fix:**
```csharp
isDetectingLedge = core.CollisionSenses.LedgeVertical;
```

---

## 🎯 PATTERN INCONSISTENCY

### **Pattern 1: IdleState** (✅ MODEL TỐTTRONG CÁCH THIẾT KẾ)

```csharp
// Design: Tham số hóa state tiếp theo
public void SetFlipAfterIdle(bool flip, EnemyState nextState)
{
    flipAfterIdle = flip;
    stateAfterIdle = nextState;  // ← Generic, reusable!
}

public override void Update()
{
    if (Time.time > startTime + idleTime)
    {
        if (stateAfterIdle != null)
            enemyStateMachine.ChangeState(stateAfterIdle);
    }
}
```

**Ưu điểm:**  
- ✅ Generic — MoveState có thể dùng
- ✅ Flexible — bất kỳ state nào cũng chuyển sang được
- ✅ Tái sử dụng cao

---

### **Pattern 2: LookForPlayerState** (❌ CHƯA IMPLEMENT)

```csharp
// ❌ BASE CLASS KHÔNG CÓ LOGIC
// CHỈ CHECK, KHÔNG CHUYỂN STATE
```

**Cần thiết kế như nào?** → Xem phần "DESIGN RECOMMENDATION" dưới

---

## 💡 DESIGN RECOMMENDATION: LookForPlayerState

### **3 Cách Thiết Kế Có Thể:**

#### **Cách 1: State Machine Rotation + Timeout (RECOMMENDED)**

**Ý tưởng:** Quay từng direction cố định (trái/phải) để tìm player, sau Timeout = trở về Move

```csharp
public class LookForPlayerState : EnemyState
{
    protected D_LookForPlayerState stateData;
    protected bool isPlayerInMinAgroRange;
    protected bool isLookTimeOver;
    
    protected float lookTimer;
    protected int lookDirection = 1;  // 1 (phải) hoặc -1 (trái)

    public override void Enter()
    {
        base.Enter();
        core.Movement.SetVelocityX(0f);
        lookTimer = 0f;
        isLookTimeOver = false;
    }

    public override void Update()
    {
        base.Update();
        
        // Kiểm tra player mỗi frame
        isPlayerInMinAgroRange = enemy.CheckPlayerInMinAgroRange();
        
        if (isPlayerInMinAgroRange)
        {
            // ✅ Tìm thấy → chuyển PlayerDetected
            enemyStateMachine.ChangeState(enemy.playerDetectedState);
            return;
        }
        
        // Timeout check
        lookTimer += Time.deltaTime;
        if (lookTimer >= stateData.lookDuration)
        {
            isLookTimeOver = true;
            // ✅ Timeout → quay lại MoveState
            enemyStateMachine.ChangeState(enemy.enemyMoveState);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        
        // Quay mặt để tìm
        if (!isPlayerInMinAgroRange && !isLookTimeOver)
        {
            core.Movement.Flip();  // Quay lại quay lại
        }
    }
}
```

**D_LookForPlayerState data:**
```csharp
public class D_LookForPlayerState
{
    public float lookDuration = 3f;  // Tìm trong 3 giây
}
```

---

#### **Cách 2: Raycast Quay + Jump Over Ledge (ADVANCED)**

**Ý tưởng:** Nếu có ledge → jump qua, tiếp tục tìm

```csharp
public override void Update()
{
    isPlayerInMinAgroRange = enemy.CheckPlayerInMinAgroRange();
    
    if (isPlayerInMinAgroRange)
    {
        enemyStateMachine.ChangeState(enemy.playerDetectedState);
        return;
    }
    
    // Timeout
    if (Time.time >= startTime + stateData.lookDuration)
    {
        enemyStateMachine.ChangeState(enemy.enemyMoveState);
    }
}

public override void FixedUpdate()
{
    // Nếu phía trước có ledge → jump
    if (core.CollisionSenses.LedgeVertical)
    {
        // ← Tùy logic jump của enemy
        // core.Movement.SetVelocity(new Vector2(..., jumpForce));
    }
    else
    {
        core.Movement.Flip();  // Tiếp tục quay tìm
    }
}
```

---

#### **Cách 3: Combine với PlayerDetectedState (SIMPLEST)**

**Ý tưởng:** PlayerDetectedState vừa tấn công vừa có timeout tìm player

```csharp
// Không cần LookForPlayerState riêng!
// Bỏ logic chuyển sang LookForPlayerState trong Succubus_PlayerDetectedState

// ❌ Xóa:
else if (!isPlayerInMaxAgroRange)
{
    enemyStateMachine.ChangeState(succubus.lookForPlayerState);
}

// ✅ Thay bằng:
else if (!isPlayerInMaxAgroRange)
{
    // Quay lại MoveState luôn
    enemyStateMachine.ChangeState(succubus.moveState);
}
```

**Ưu/Nhược:**
- ✅ Simple, ít state, ít code
- ❌ Không smart tìm player

---

## ✅ ACTION PLAN (Ưu tiên từ cao xuống thấp)

### **TIER 1 — FIX URGENTLY (Khắc phục ngay)**

| # | File | Issue | Fix |
|---|------|-------|-----|
| 1 | `MoveState.cs:24` | Missing param | Add state param to `ChangeState()` |
| 2 | `LookForPlayerState.cs` | No logic | Implement Cách 1 (Rotation + Timeout) |
| 3 | `Succubus.cs:Awake()` | Incomplete assign | Add `enemyAttackState`, `hurtState` assign |

---

### **TIER 2 — FIX SOON (Fix trong vòng 1 ngày)**

| # | File | Issue | Action |
|---|------|-------|--------|
| 4 | `HurtState.cs` | No exit logic | Add timeout + state transition |
| 5 | `PlayerDetectedState.cs:43` | Incomplete | Complete `isDetectingLedge` check |
| 6 | `MeleeAttackState.cs` | No damage logic | Implement TriggerAttack damage |

---

### **TIER 3 — OPTIMIZE (Nếu có thời gian)**

| # | File | Issue | Action |
|---|---|---|---|
| 7 | `Succubus_HurtState.cs` | Redundant | Remove if no Succubus-specific logic |
| 8 | `Succubus_DeadState.cs` | Redundant | Remove if no Succubus-specific logic |
| 9 | `Succubus_MeleeAttackState.cs` | Override only | Extract to method if complex |
| 10 | `Succubus_LookForPlayerState.cs` | Empty | Remove sau khi implement base class |

---

## 📐 RECOMMENDED ARCHITECTURE FIX

```
LAYER 1: Base Generic States (SubStates/)
├── IdleState ✅ (Ready)
├── MoveState ❌ (Bug L24)
├── LookForPlayerState ❌ (No logic)
├── PlayerDetectedState 🟡 (Incomplete L43)
├── ChargeState ✅ (Ready)
├── AttackState 🟡 (No damage logic)
├── HurtState ❌ (No exit)
└── DeadState ✅ (Ready)

LAYER 2: Succubus-Specific (EnemySpecific/Succubus/)
├── Succubus_IdleState ✅ (Thin wrapper)
├── Succubus_MoveState ✅ (Thin wrapper)
├── Succubus_MeleeAttackState 🟡 (Add damage logic)
├── Succubus_ChargeState ✅ (Thin wrapper)
├── Succubus_PlayerDetectedState ✅ (Thin wrapper)
├── Succubus_LookForPlayerState ⚠️ (REMOVE — base will handle)
├── Succubus_HurtState ⚠️ (REMOVE — base will handle)
└── Succubus_DeadState ✅ (Keep if needed)

LAYER 3: Base Succubus (Succubus.cs)
├── Properties: 6 states declared ✅
├── Assignment: 2/6 states assigned ❌
└── Action: Assign all 6 in Awake() method

LAYER 4: Base Enemy (Enemy.cs)
├── Properties: 4 generic states ✅
└── Assignment: Verify in Start() ✅
```

---

## 🔄 FLOW DIAGRAM — STATE TRANSITIONS

```
┌─────────────────────────────────────────────────────────┐
│                    ENEMY STATE FLOW                       │
└─────────────────────────────────────────────────────────┘

START
  │
  ▼
┌────────┐
│ IDLE   │ ◄──────────────────────────────────┐
└────────┘                                     │
  │                                            │
  │ timer over + no player                    │
  │                                            │
  ▼                                            │
┌────────┐                                     │
│ MOVE   │────────────────────────┐            │
└────────┘                        │            │
  │                               │            │
  │ reached edge                  │            │
  │                               │            │
  └─────► timer → IDLE ────────────────┘      │
                                        │       │
                              player    │       │
                              detected! │       │
                                        │       │
  ┌────────────────────────────────────┼───────┘
  │                                    │
  ▼                                    ▼
┌────────────────┐            ┌──────────────────┐
│ PLAYER DETECTED│            │ LOOK FOR PLAYER  │ ◄─┐
└────────────────┘            └──────────────────┘   │
  │                              │                   │
  ├─ CLOSE?──► MELEE ATTACK      │ timeout           │
  │                              └───────────► MOVE ─┘
  ├─ LONG?───► CHARGE
  │
  └─ LOST?───► LOOK FOR PLAYER ──────┐
                                      │
                    player found ◄────┘

ANYTIME:
  * Take Damage? ──► HURT STATE ──► return to previous

  * Health = 0? ──► DEAD STATE ──► Destroy
```

---

## 📊 CODE QUALITY SUMMARY

| Aspect | Status | Notes |
|--------|--------|-------|
| **Logic Completeness** | 🔴 40% | LookForPlayer, HurtState chưa implement |
| **Bug Count** | 🔴 3 | MoveState param, incomplete Data, missing assign |
| **Code Redundancy** | 🟡 30% | Empty Succubus overrides |
| **Design Consistency** | 🟡 50% | IdleState pattern tốt nhưng chưa generalize |
| **Maintainability** | 🟡 60% | Base classes tốt, detail implementation không rõ ràng |

---

## 🎓 KEY LESSONS

✅ **GOOD:**
- Clear state hierarchy (Base → Generic → Specific)
- Animation event callback pattern works
- IdleState parameterization is flexible

❌ **BAD:**
- Incomplete implementations left mid-way
- Assignments not fully propagated to base
- Logic scattered (some in base, some in Succubus)

⚡ **TO IMPROVE:**
1. **Complete all base state implementations** (no empty Update/FixedUpdate)
2. **Add null-check guards** throughout state transitions
3. **Document state transition rules** in each class
4. **Use consistent patterns** (IdleState model) across all states
5. **Minimize empty Succubus overrides** — only override when logic differs

---

> **Next Step:** Apply TIER 1 fixes above, test flow, then optimize TIER 2-3.
