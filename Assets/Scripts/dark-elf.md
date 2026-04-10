# 📁 Dark-Elf — Tài liệu Dự Án Chi Tiết

> ⚠️ **Luôn đọc file này trước mỗi lần fix lỗi!**
> Cập nhật cuối cùng: 2026-04-10

---

## 🗂️ Cấu trúc thư mục Scripts (Toàn bộ)

```
Assets/Scripts/
├── Coin/                        # [Chưa có script, dành cho hệ thống coin]
├── Core/                        # Hệ thống Core tái sử dụng (Player + Enemy dùng chung)
│   ├── Core.cs                  # Container chứa các CoreComponent
│   ├── IState.cs                # Interface chung cho mọi State
│   ├── StateMachine.cs          # KHÔNG PHẢI FSM — là Stat Modifier System (baseValue + modifiers)
│   └── Component/
│       ├── CoreComponent.cs     # Base class cho mọi component trong Core
│       ├── Movement.cs          # Xử lý di chuyển, flip, velocity
│       ├── CollisionSenses.cs   # Kiểm tra Ground, Wall, Ledge, Ceiling
│       └── Combat.cs            # Xử lý Damage và Knockback (IDamageable + IKnockbackable)
├── Enemies/                     # Toàn bộ AI enemy
│   ├── Core/
│   │   ├── Enemy.cs             # Base class cho mọi Enemy (IDamageable)
│   │   ├── EnemyState.cs        # Base class cho mọi EnemyState
│   │   └── EnemyStateMachine.cs # FSM quản lý state hiện tại của Enemy
│   ├── Interfaces/
│   │   ├── IDamageable.cs       # Interface: Damage(float), Die()
│   │   └── IKnockbackable.cs    # Interface: Knockback(Vector2, float, int)
│   ├── EnemyMove.cs             # Script patrol/attack đơn giản (LEGACY — không dùng FSM)
│   ├── SubStates/               # Generic enemy states (tái sử dụng cho mọi loại enemy)
│   │   ├── AttackState.cs       # Base attack state (TriggerAttack/FinishAttack)
│   │   ├── DeadState.cs         # State khi chết
│   │   ├── HurtState.cs         # State khi bị thương
│   │   ├── IdleState.cs         # Đứng yên, random thời gian, chuyển sang Move
│   │   ├── MoveState.cs         # Di chuyển qua lại trong phạm vi startPos ± moveDistance
│   │   ├── PlayerDetectedState.cs  # Phát hiện player, chuẩn bị tấn công
│   │   ├── LookForPlayerState.cs   # Tìm lại player sau khi mất dấu
│   │   └── Data/                # ScriptableObject data cho từng state
│   │       ├── D_Enemy.cs               # Base data: maxHealth, agroDistance, layers...
│   │       ├── D_IdleState.cs           # minIdleTime, maxIdleTime
│   │       ├── D_MoveState.cs           # movementSpeed, moveDistance
│   │       ├── D_HurtState.cs           # Data trạng thái hurt
│   │       ├── D_DeadState.cs           # Data trạng thái chết
│   │       ├── D_PlayerDetectedState.cs # longRangeActionTime
│   │       ├── D_LookForPlayerState.cs  # Data tìm player
│   │       └── D_RangedAttackState.cs   # projectile, speed, damage, travelDistance
│   └── EnemySpecific/
│       ├── Enemy2/
│       │   └── Enemy2.cs                        # [Rỗng — chưa implement]
│       └── Succubus/
│           ├── Succubus.cs                      # Enemy Succubus — kế thừa Enemy, khởi tạo các state
│           ├── Succubus_IdleState.cs            # Override IdleState cho Succubus
│           ├── Succubus_MoveState.cs            # Override MoveState cho Succubus
│           ├── Succubus_HurtState.cs            # Override HurtState cho Succubus
│           ├── Succubus_DeadState.cs            # Override DeadState cho Succubus
│           ├── Succubus_PlayerDetectedState.cs  # Override PlayerDetectedState
│           ├── Succubus_LookForPlayerState.cs   # Override LookForPlayerState
│           └── Data/                            # Asset data của Succubus (ScriptableObject .asset)
├── Generics/
│   └── GenericNotImplementedError.cs  # TryGet<T>(): kiểm tra null và log lỗi có tên
├── Intermediaries/              # Cầu nối Animation Event → Script logic
│   ├── AnimationToStateMachine.cs   # Animation Event → Enemy AttackState
│   ├── WeaponAnimationToWeapon.cs   # Animation Event → Weapon (Player)
│   └── WeaponHitboxToWeapon.cs      # Trigger Collider → AggressiveWeapon
├── Manager/
│   └── GameManager.cs           # [Rỗng — chưa implement]
├── Player/
│   ├── PlayerFiniteStateMachine/
│   │   ├── Player.cs            # MonoBehaviour chính: khởi tạo Core, states, xử lý Input
│   │   ├── PlayerState.cs       # Base class cho mọi PlayerState
│   │   └── PlayerStateMachine.cs # FSM: Initialize(), ChangeState()
│   ├── PlayerStats/             # [Thư mục tồn tại, chưa có script]
│   ├── SubStates/               # Các trạng thái cụ thể của Player
│   │   ├── PlayerIdleState.cs   # Đứng yên — chuyển sang Run/Attack/Kick/Jump
│   │   ├── PlayerRunState.cs    # Chạy — chuyển sang Attack/Kick/Jump/Idle
│   │   ├── PlayerJumpState.cs   # Nhảy — gravity biến thiên, variable jump cut
│   │   ├── PlayerAttackState.cs # Tấn công — hỗ trợ cả RunningAttack lẫn Normal Attack
│   │   ├── PlayerKickState.cs   # Đá — chờ animation xong mới chuyển state
│   │   ├── PlayerHurtState.cs   # Bị thương — trigger animation isHurt
│   │   └── PlayerDeathState.cs  # Chết — [chưa implement logic]
│   └── Data/
│       └── Weapons/             # ScriptableObject data asset của weapon Player
│           ├── newWeaponData.asset           # SO_Data (movementSpeed)
│           └── newAggressiveWeaponData.asset # SO_AggressiveWeaponData (attackDetails)
├── ScriptableObjects/
│   └── Weapons/
│       ├── SO_Data.cs                  # Base weapon data: movementSpeed
│       └── SO_AggressiveWeaponData.cs  # Kế thừa SO_Data, thêm attackDetails
├── Structs/
│   └── WeaponAttackDetails.cs  # Struct: damageAmount, knockbackStrength, knockbackAngle
└── Weapons/
    ├── Weapon.cs               # Base class: EnterWeapon/ExitWeapon, AnimationTrigger methods
    └── AggressiveWeapon.cs     # Kế thừa Weapon, gây dame + knockback cho target trong hitbox
```

---

## 🧠 Kiến trúc tổng thể

### Finite State Machine (FSM)

Cả Player lẫn Enemy đều dùng FSM:
- **PlayerStateMachine** / **EnemyStateMachine**: quản lý `CurrentState`, gọi `Enter()` / `Exit()`
- Mỗi State tự quyết định khi nào chuyển sang State khác trong `Update()`
- State **không có MonoBehaviour** — chúng là object thuần C#

### Core System

`Core` là một **child GameObject** của Player/Enemy chứa các component:
- `Movement` — velocity, flip, FacingDirection
- `CollisionSenses` — ground/wall/ledge/ceiling check
- `Combat` — nhận damage + knockback (implements IDamageable & IKnockbackable)

### Weapon System (Player)

```
[Player GameObject]
  └─ [Core child]
       ├─ Movement
       ├─ CollisionSenses
       └─ Combat
  └─ [Weapon child]   ← WeaponAnimationToWeapon gắn ở Player hoặc đây
       └─ AggressiveWeapon  (SetActive(false) mặc định, bật khi Enter/ExitWeapon)
            └─ [Hitbox child]
                 ├─ Collider2D  (IsTrigger = true)
                 └─ WeaponHitboxToWeapon
```

**Luồng hoạt động Attack (từng bước chi tiết):**

| Bước | Mô tả |
|:----:|-------|
| 1 | Input → `Player.attackPressed = true` |
| 2 | `PlayerIdleState` hoặc `PlayerRunState` detect `AttackPressed` → `ChangeState(attackState)` |
| 3 | `PlayerAttackState.Enter()` → reset flags → `weapon.EnterWeapon()` → `PlayAttackAnimation()` |
| 4 | Animator chạy clip `isAttacking` hoặc `isRunningAttack` |
| 5 | Animation Event gọi `WeaponAnimationToWeapon.AnimationActionTrigger()` |
| 6 | → `weapon.AnimationActionTrigger()` → `AggressiveWeapon.CheckMeleeAttack()` |
| 7 | **Damage** từng `IDamageable` + **Knockback** từng `IKnockbackable` trong `detectedDamageables` |
| 8 | Frame cuối Animation Event gọi `WeaponAnimationToWeapon.AnimationFinishTrigger()` |
| 9 | → `weapon.AnimationFinishTrigger()` → `attackState.AnimationFinishTrigger()` → `isAbilityDone = true` |
| 10 | `PlayerAttackState.Update()` detect `isAbilityDone == true` → chuyển state tiếp theo |

---

## 🔧 Chi tiết từng file quan trọng

---

### `Player.cs`
**Vị trí:** `Player/PlayerFiniteStateMachine/Player.cs`
**Chức năng:** MonoBehaviour chính của nhân vật — trung tâm điều phối toàn bộ hệ thống.

| Method | Chức năng |
|--------|-----------|
| `Awake()` | GetComponent các component, tạo toàn bộ State objects |
| `Update()` | Gọi `core.LogicUpdate()`, `stateMachine.CurrentState.Update()`, `HandleAnimation()`, `JoyStickInput()` |
| `FixedUpdate()` | Gọi `stateMachine.CurrentState.FixedUpdate()` |
| `HandleAnimation()` | Cập nhật `isGrounded` và `yVelocity` cho Animator mỗi frame |
| `JoyStickInput()` | Ưu tiên Joystick, fallback sang keyboard input |
| `ApplyVariableGravity()` | Trọng lực biến thiên: rơi nhanh hơn nhảy lên |
| `OnMove(InputValue)` | Unity Input System callback — xử lý di chuyển ngang |
| `OnJump(InputValue)` | Unity Input System callback — set `jumpPressed` / `jumpReleased` |
| `OnAttack(InputValue)` | Unity Input System callback — set `attackPressed = true` |
| `OnKick(InputValue)` | Unity Input System callback — set `kickPressed = true` |
| `ClickBtnAttack()` | UI Button callback — set `attackPressed = true` |
| `ClickBtnJump()` | UI Button callback — set `jumpPressed = true` |
| `ClickBtnKick()` | UI Button callback — set `kickPressed = true` |

> ⚠️ **Quan trọng:** `attackPressed` / `kickPressed` KHÔNG tự reset về `false`.
> Phải reset thủ công trong State ngay trước khi gọi `ChangeState()`.

---

### `PlayerState.cs`
**Vị trí:** `Player/PlayerFiniteStateMachine/PlayerState.cs`
**Chức năng:** Base abstract class — mọi PlayerState đều kế thừa class này.

| Property | Truy cập |
|----------|----------|
| `JumpPressed` | getter/setter → `player.jumpPressed` |
| `JumpReleased` | getter/setter → `player.jumpReleased` |
| `AttackPressed` | getter/setter → `player.attackPressed` |
| `KickPressed` | getter/setter → `player.kickPressed` |
| `RunPressed` | getter/setter → `player.runPressed` |
| `isAbilityDone` | Cờ báo animation đã hoàn thành |
| `AnimationFinishTrigger()` | Set `isAbilityDone = true` — gọi từ Weapon hoặc Animation Event |

---

### `PlayerStateMachine.cs`
**Vị trí:** `Player/PlayerFiniteStateMachine/PlayerStateMachine.cs`
**Chức năng:** Quản lý FSM của Player.

| Method | Chức năng |
|--------|-----------|
| `Initialize(PlayerState)` | Set `CurrentState` và gọi `Enter()` — dùng khi start game |
| `ChangeState(PlayerState)` | Gọi `Exit()` trên state cũ → gọi `Enter()` trên state mới |

---

### `PlayerIdleState.cs`
**Vị trí:** `Player/SubStates/PlayerIdleState.cs`
**Chức năng:** Trạng thái đứng yên — điểm xuất phát mặc định.

| Điều kiện kiểm tra | Chuyển sang State |
|--------------------|-------------------|
| `RunPressed && xInput != 0` | `PlayerRunState` |
| `AttackPressed` (reset về false trước) | `PlayerAttackState` |
| `KickPressed` (reset về false trước) | `PlayerKickState` |
| `JumpPressed` | `PlayerJumpState` |

**Animation:** Set `isIdle = true` khi Enter, `isIdle = false` khi Exit.

---

### `PlayerRunState.cs`
**Vị trí:** `Player/SubStates/PlayerRunState.cs`
**Chức năng:** Trạng thái chạy — di chuyển ngang có flip.

| Điều kiện kiểm tra | Chuyển sang State |
|--------------------|-------------------|
| `AttackPressed` (reset về false trước) | `PlayerAttackState` |
| `KickPressed` (reset về false trước) | `PlayerKickState` |
| `JumpPressed` | `PlayerJumpState` |
| `xInput == 0` | `PlayerIdleState` |

**FixedUpdate:** Gọi `movement.CheckIfShouldFlip(xInput)` và `movement.SetVelocityX(runSpeed)`.

> ⚠️ **Bug đã fix #3:** Phải reset `AttackPressed = false` và `KickPressed = false`
> ngay TRƯỚC khi `ChangeState()`, nếu không sẽ loop vô hạn.

---

### `PlayerJumpState.cs`
**Vị trí:** `Player/SubStates/PlayerJumpState.cs`
**Chức năng:** Nhảy với variable jump height và gravity biến thiên.

- **Variable Jump Cut:** nếu nhả nút nhảy sớm → giảm velocity Y → cắt chiều cao nhảy
- **Gravity:** khi rơi xuống, gravity được nhân thêm hệ số để nhân vật rơi tự nhiên hơn
- **Animation:** Set `isJumping = true` / `isGrounded` cập nhật liên tục qua `HandleAnimation()`

---

### `PlayerAttackState.cs`
**Vị trí:** `Player/SubStates/PlayerAttackState.cs`
**Chức năng:** Quản lý toàn bộ logic tấn công — phức tạp nhất trong các State.

**Phân chia rõ ràng Update / FixedUpdate:**

| Method | Chỉ xử lý |
|--------|-----------|
| `Update()` | **Logic** — kiểm tra `isAbilityDone`, check input chain attack, gọi `ChangeState` hoặc `RestartAttack` |
| `FixedUpdate()` | **Physics** — flip direction, set velocity X (Rigidbody) |

**Các method chi tiết:**

| Method | Mô tả chi tiết |
|--------|----------------|
| `Enter()` | Reset tất cả flags → gọi `weapon.EnterWeapon()` → gọi `PlayAttackAnimation()` |
| `PlayAttackAnimation()` *(private)* | Reset `isAbilityDone`, `setVelocity`, `shouldCheckFlip` → kiểm tra `isRunningAttack` hay `isAttacking` → set đúng bool Animator (tắt bool kia trước) |
| `RestartAttack()` *(private)* | **KHÔNG gọi `ChangeState`** khi chain attack — tắt bool hiện tại, reset flags nội bộ → gọi lại `PlayAttackAnimation()` trong cùng state |
| `Exit()` | Set `isAttacking = false`, `isRunningAttack = false` → gọi `weapon.ExitWeapon()` |
| `SetPlayerVelocity(float speed)` | Bật `setVelocity = true`, lưu `velocityX = speed` — apply trong FixedUpdate |
| `StopPlayerVelocity()` | Chỉ tắt flag `setVelocity = false` — **KHÔNG** đặt velocity (tránh override running slide) |
| `SetFlipCheck(bool value)` | Bật/tắt `shouldCheckFlip` — tắt khi đang tấn công để không flip ngược |

> ⚠️ **Animation Event bắt buộc trong clip `isAttacking` và `isRunningAttack`:**
> - **Frame đánh:** `AnimationActionTrigger` → gây damage
> - **Frame cuối:** `AnimationFinishTrigger` → set `isAbilityDone = true`
> - **Nếu thiếu** `AnimationFinishTrigger` → nhân vật **kẹt trong AttackState mãi mãi**!

> ⚠️ **Bug Chain Attack đã fix #11:** Không bao giờ gọi `ChangeState(attackState)`
> trên cùng object → dùng `RestartAttack()` để tránh Animator không nhận ra reenter.

---

### `PlayerKickState.cs`
**Vị trí:** `Player/SubStates/PlayerKickState.cs`
**Chức năng:** Thực hiện đòn đá — đợi animation xong mới chuyển state.

| Method | Nội dung |
|--------|----------|
| `Enter()` | Set `isAbilityDone = false` → Set Animator Trigger `isKicking` |
| `Update()` | `if (!isAbilityDone) return;` → khi xong chuyển sang `IdleState` |
| `FixedUpdate()` | `movement.SetVelocityX(0)` — dừng hoàn toàn trong khi đá |
| `Exit()` | Không làm gì đặc biệt |

> ⚠️ **Animation kick PHẢI có Animation Event** gọi `AnimationFinishTrigger` ở frame cuối clip.
> ⚠️ **Bug đã fix #10 + #13:** Không được gọi `base.Enter()` 2 lần — chỉ gọi 1 lần.

---

### `PlayerHurtState.cs`
**Vị trí:** `Player/SubStates/PlayerHurtState.cs`
**Chức năng:** Trạng thái bị thương.

- Trigger animation `isHurt`
- Được gọi từ `Combat.cs` khi Player nhận damage

> ⚠️ **TODO:** Chưa có `isAbilityDone` — hiện tại không tự chuyển về `IdleState` sau khi animation hurt xong.

---

### `PlayerDeathState.cs`
**Vị trí:** `Player/SubStates/PlayerDeathState.cs`

> ⚠️ **TODO:** Chưa implement. Cần: trigger `isDeath` animation, disable input, hiện Game Over UI.

---

### `Weapon.cs`
**Vị trí:** `Weapons/Weapon.cs`
**Chức năng:** Base abstract class cho mọi loại vũ khí.

| Method | Mô tả chi tiết |
|--------|----------------|
| `Awake()` | Tìm `Animator` từ parent (GetComponentInParent) → tự `SetActive(false)` |
| `InitializeWeapon(PlayerAttackState, Core)` | Gọi 1 lần từ constructor của PlayerAttackState → lưu reference |
| `EnterWeapon()` | `gameObject.SetActive(true)` |
| `ExitWeapon()` | `gameObject.SetActive(false)` |
| `AnimationFinishTrigger()` | Forward → `attackState.AnimationFinishTrigger()` |
| `AnimationActionTrigger()` | Virtual → override trong `AggressiveWeapon` để gây damage |
| `AnimationStartMovementTrigger()` | → `attackState.SetPlayerVelocity(weaponData.movementSpeed)` |
| `AnimationStopMovementTrigger()` | → `attackState.StopPlayerVelocity()` (**không phải** `SetPlayerVelocity(0)`) |
| `AnimationTurnOffFlipTrigger()` | → `attackState.SetFlipCheck(false)` |
| `AnimationTurnOnFlipTrigger()` | → `attackState.SetFlipCheck(true)` |

---

### `AggressiveWeapon.cs`
**Vị trí:** `Weapons/AggressiveWeapon.cs`
**Chức năng:** Weapon gây sát thương và knockback cho enemy.

| Method | Mô tả chi tiết |
|--------|----------------|
| `Awake()` | Base `Awake()` + ép kiểu `weaponData` sang `SO_AggressiveWeaponData` |
| `AnimationActionTrigger()` | Override → gọi `CheckMeleeAttack()` |
| `CheckMeleeAttack()` | Lặp qua `detectedDamageables` → gọi `Damage()` + `Knockback()` trên từng target |
| `AddToDetected(Collider2D)` | `OnTriggerEnter2D` từ hitbox child → thêm vào list |
| `RemoveFromDetected(Collider2D)` | `OnTriggerExit2D` từ hitbox child → xóa khỏi list |

**Cách tìm component trên enemy:**
```csharp
// Dùng GetComponentInParent để tìm IDamageable/IKnockbackable trên enemy GO
IDamageable damageable = col.GetComponentInParent<IDamageable>();
IKnockbackable knockbackable = col.GetComponentInParent<IKnockbackable>();
```

---

### `WeaponAnimationToWeapon.cs`
**Vị trí:** `Intermediaries/WeaponAnimationToWeapon.cs`
**Chức năng:** Cầu nối Animation Event (Player Animator) → Weapon script.

- **Gắn lên:** Player GameObject (hoặc bất kỳ GO nào chứa Animator của Player)
- **Awake():** Tìm `Weapon` trong children kể cả inactive (`GetComponentInChildren<Weapon>(true)`)
- **Tất cả method** đều có null-check trước khi forward:

```csharp
// Ví dụ null-check pattern
public void AnimationFinishTrigger() {
    if (weapon == null) return;
    weapon.AnimationFinishTrigger();
}
```

| Method nhận từ Animation Event | Forward sang |
|-------------------------------|--------------|
| `AnimationFinishTrigger()` | `weapon.AnimationFinishTrigger()` |
| `AnimationActionTrigger()` | `weapon.AnimationActionTrigger()` |
| `AnimationStartMovementTrigger()` | `weapon.AnimationStartMovementTrigger()` |
| `AnimationStopMovementTrigger()` | `weapon.AnimationStopMovementTrigger()` |
| `AnimationTurnOffFlipTrigger()` | `weapon.AnimationTurnOffFlipTrigger()` |
| `AnimationTurnOnFlipTrigger()` | `weapon.AnimationTurnOnFlipTrigger()` |

---

### `WeaponHitboxToWeapon.cs`
**Vị trí:** `Intermediaries/WeaponHitboxToWeapon.cs`
**Chức năng:** Cầu nối Collider2D hitbox → AggressiveWeapon (add/remove detected targets).

**Setup (các bước thực hiện trong Unity):**
1. Tạo child GO dưới Weapon GO (đặt tên: `Hitbox`)
2. Gắn `Collider2D` (IsTrigger = true) lên child GO
3. Gắn `WeaponHitboxToWeapon.cs` lên cùng GO với Collider
4. Script tự tìm `AggressiveWeapon` trên parent qua `GetComponentInParent<AggressiveWeapon>()`

```csharp
private void OnTriggerEnter2D(Collider2D col) {
    aggressiveWeapon.AddToDetected(col);
}
private void OnTriggerExit2D(Collider2D col) {
    aggressiveWeapon.RemoveFromDetected(col);
}
```

---

### `AnimationToStateMachine.cs`
**Vị trí:** `Intermediaries/AnimationToStateMachine.cs`
**Chức năng:** Cầu nối Animation Event trên **Enemy** → `AttackState`.

- `attackState` reference được gán trong `AttackState.Enter()` (không phải Awake)
- **Chỉ dùng cho Enemy** — không dùng cho Player (Player dùng `WeaponAnimationToWeapon`)
- Có null-check để tránh NullReferenceException khi event bắn ngoài AttackState

```csharp
// Pattern null-check
public void TriggerAttack() {
    if (attackState == null) {
        Debug.LogWarning("attackState is null!");
        return;
    }
    attackState.TriggerAttack();
}
```

---

### `Core.cs`
**Vị trí:** `Core/Core.cs`
**Chức năng:** Container quản lý tất cả CoreComponent trên một entity.

| Method | Mô tả |
|--------|-------|
| `Awake()` | Tìm `Movement`, `CollisionSenses`, `Combat` bằng `GetComponentInChildren<>()` |
| `LogicUpdate()` | Gọi `Movement.LogicUpdate()` (cập nhật `CurrentVelocity`) + `Combat.LogicUpdate()` nếu có |

> ⚠️ **Vị trí bắt buộc:** `Core` phải là **child GO** của Player/Enemy.
> Nếu gắn trực tiếp lên Player/Enemy, `GetComponentInChildren` sẽ tìm sai.

---

### `Movement.cs`
**Vị trí:** `Core/Component/Movement.cs`
**Chức năng:** Quản lý toàn bộ di chuyển vật lý của entity.

| Property | Kiểu | Mô tả |
|----------|------|-------|
| `FacingDirection` | int | 1 (phải) hoặc -1 (trái) |
| `CanSetVelocity` | bool | Cờ cho phép thay đổi velocity — tắt khi đang chịu knockback |
| `CurrentVelocity` | Vector2 | Cache velocity của Rigidbody — cập nhật mỗi `LogicUpdate()` |

| Method | Mô tả |
|--------|-------|
| `LogicUpdate()` | Cập nhật `CurrentVelocity = rb.velocity` |
| `SetVelocityX(float)` | Đặt velocity trục X (nếu `CanSetVelocity`) |
| `SetVelocityY(float)` | Đặt velocity trục Y (nếu `CanSetVelocity`) |
| `SetVelocityZero()` | Dừng hoàn toàn |
| `SetVelocity(speed, angle, direction)` | Tính velocity vector từ angle + direction — dùng cho knockback |
| `CheckIfShouldFlip(xInput)` | Nếu `xInput != FacingDirection` → gọi `Flip()` |
| `Flip()` | `FacingDirection *= -1` → rotate Y 180° trên transform |

---

### `CollisionSenses.cs`
**Vị trí:** `Core/Component/CollisionSenses.cs`
**Chức năng:** Kiểm tra va chạm bằng `Physics2D` — cung cấp bool properties cho các State.

| Property | Phương pháp kiểm tra | Mô tả |
|----------|---------------------|-------|
| `Ground` | `OverlapCircle` tại `groundCheck` | Đang đứng trên mặt đất |
| `Ceiling` | `OverlapCircle` tại `ceilingCheck` | Đang chạm trần |
| `WallFront` | `Raycast` theo `FacingDirection` | Tường phía trước mặt |
| `WallBack` | `Raycast` ngược `FacingDirection` | Tường phía sau lưng |
| `LedgeHorizontal` | `Raycast` phát hiện vực ngang | Mép vực theo chiều ngang |
| `LedgeVertical` | `Raycast` phát hiện vực dọc | Mép vực theo chiều dọc |

> ⚠️ **Cách dùng đúng:**
> ```csharp
> // ✅ Đúng
> if (core.CollisionSenses.Ground) { ... }
> // ❌ Sai — CollisionSenses là class, không phải bool
> if (core.CollisionSenses) { ... }
> ```

---

### `Combat.cs`
**Vị trí:** `Core/Component/Combat.cs`
**Chức năng:** Xử lý nhận sát thương và knockback cho Player/Enemy.

- Implements `IDamageable` và `IKnockbackable`
- Được entity (Player/Enemy) gán vào Core child GO

| Method | Mô tả |
|--------|-------|
| `Damage(float amount)` | `Debug.Log` damage (⚠️ TODO: chưa trừ HP thực) |
| `Knockback(Vector2 angle, float strength, int direction)` | Apply velocity qua `movement.SetVelocity()` + tắt `movement.CanSetVelocity = false` |
| `CheckKnockback()` | Trong `LogicUpdate()` — phục hồi `CanSetVelocity = true` khi `CollisionSenses.Ground == true` |

---

### `Enemy.cs`
**Vị trí:** `Enemies/Core/Enemy.cs`
**Chức năng:** Base MonoBehaviour cho mọi loại enemy.

- Implements `IDamageable` (Damage + Die) — là target của weapon attack

| Method | Mô tả |
|--------|-------|
| `Damage(float amount)` | `currentHealth -= amount` → trigger `isHurt` → nếu `currentHealth <= 0` → `Die()` |
| `Die()` | Set `isDeath` trigger → `Destroy(gameObject, 1f)` |
| `CheckPlayerInMinAgroRange()` | `Physics2D.OverlapCircle` với `minAgroDistance` |
| `CheckPlayerInMaxAgroRange()` | `Physics2D.OverlapCircle` với `maxAgroDistance` |
| `CheckPlayerInCloseRangeAction()` | `Physics2D.OverlapCircle` với `closeRangeActionDistance` |

---

### `EnemyState.cs`
**Vị trí:** `Enemies/Core/EnemyState.cs`
**Chức năng:** Base abstract class cho mọi Enemy state — tương tự `PlayerState.cs`.

- Constructor nhận `Enemy entity`, `EnemyStateMachine stateMachine`, `Animator anim`, string animBoolName
- Vòng đời: `Enter()` → `Update()` loop → `Exit()`
- `isAnimationFinished`: cờ báo animation enemy xong

---

### `EnemyStateMachine.cs`
**Vị trí:** `Enemies/Core/EnemyStateMachine.cs`
**Chức năng:** FSM của Enemy.

| Method | Chức năng |
|--------|-----------|
| `Initialize(EnemyState)` | Set `CurrentState` → gọi `Enter()` |
| `ChangeState(EnemyState)` | Gọi `Exit()` state cũ → gọi `Enter()` state mới |

---

### `Succubus.cs`
**Vị trí:** `Enemies/EnemySpecific/Succubus/Succubus.cs`
**Chức năng:** Concrete Enemy Succubus — kế thừa `Enemy`.

| Method | Mô tả |
|--------|-------|
| `Awake()` | Khởi tạo tất cả state objects: `idleState`, `moveState`, `hurtState`, `deadState`, `playerDetectedState`, `lookForPlayerState` |
| `Start()` | `enemyStateMachine.Initialize(moveState)` — bắt đầu ở MoveState |

**States của Succubus:**

| State | Class |
|-------|-------|
| Idle | `Succubus_IdleState` |
| Move | `Succubus_MoveState` |
| Hurt | `Succubus_HurtState` |
| Dead | `Succubus_DeadState` |
| PlayerDetected | `Succubus_PlayerDetectedState` |
| LookForPlayer | `Succubus_LookForPlayerState` |
| RangedAttack | ⚠️ Có data `D_RangedAttackState` nhưng **chưa có class** |

---

### `StateMachine.cs`
**Vị trí:** `Core/StateMachine.cs`

> ⚠️ **QUAN TRỌNG — Đừng nhầm lẫn!**
> File này **KHÔNG phải** là FSM State Machine của Player hay Enemy.
> Đây là **Stat Modifier System** (hệ thống chỉ số RPG):
> - Lưu `baseValue` (float)
> - Lưu list `modifiers`
> - Tính `GetValue()` = `baseValue + sum(modifiers)`
> **Hoàn toàn không liên quan** đến Player/Enemy state transitions.

---

### `SO_Data.cs`
**Vị trí:** `ScriptableObjects/Weapons/SO_Data.cs`

```csharp
[CreateAssetMenu(fileName = "newWeaponData", menuName = "Data/Weapon Data/Base Data")]
public class SO_Data : ScriptableObject {
    public float movementSpeed;  // Tốc độ di chuyển khi dùng vũ khí này
}
```

---

### `SO_AggressiveWeaponData.cs`
**Vị trí:** `ScriptableObjects/Weapons/SO_AggressiveWeaponData.cs`

```csharp
[CreateAssetMenu(fileName = "newAggressiveWeaponData", menuName = "Data/Weapon Data/Aggressive Weapon Data")]
public class SO_AggressiveWeaponData : SO_Data {
    public WeaponAttackDetails[] attackDetails;  // Mảng thông tin từng đòn đánh
}
```

---

### `WeaponAttackDetails.cs`
**Vị trí:** `Structs/WeaponAttackDetails.cs`

```csharp
[System.Serializable]
public struct WeaponAttackDetails {
    public float damageAmount;        // Lượng sát thương gây ra
    public float knockbackStrength;   // Lực bắn văng
    public Vector2 knockbackAngle;    // Hướng knockback (angle vector)
}
```

---

### `GenericNotImplementedError.cs`
**Vị trí:** `Generics/GenericNotImplementedError.cs`

```csharp
// Utility dùng để kiểm tra null khi GetComponent
public static T TryGet<T>(Component component) where T : Component {
    T result = component.GetComponent<T>();
    if (result == null)
        Debug.LogError($"No {typeof(T)} found on {component.gameObject.name}!");
    return result;
}
```

---

### `IDamageable.cs`
**Vị trí:** `Enemies/Interfaces/IDamageable.cs`

```csharp
public interface IDamageable {
    void Damage(float amount);
    void Die();
}
```
**Ai implement:** `Enemy.cs`, `Combat.cs` (cho Player)

---

### `IKnockbackable.cs`
**Vị trí:** `Enemies/Interfaces/IKnockbackable.cs`

```csharp
public interface IKnockbackable {
    void Knockback(Vector2 angle, float strength, int direction);
}
```
**Ai implement:** `Combat.cs` (cho Player và Enemy)

---

## 🎮 Các Animation Parameter (Animator)

### Player Animator

| Parameter | Type | Set bởi | Mục đích |
|-----------|------|---------|----------|
| `isIdle` | Bool | PlayerIdleState | Đứng yên |
| `isRunning` | Bool | PlayerRunState + PlayerAttackState | Chạy / Running Attack |
| `isJumping` | Bool | PlayerJumpState | Nhảy |
| `isAttacking` | Bool | PlayerAttackState | Tấn công thường |
| `isRunningAttack` | Bool | PlayerAttackState | Tấn công khi chạy |
| `isKicking` | **Trigger** | PlayerKickState | Đá |
| `isHurt` | **Trigger** | PlayerHurtState | Bị thương |
| `isGrounded` | Bool | Player.HandleAnimation() | Đang đứng trên đất |
| `yVelocity` | Float | Player.HandleAnimation() | Velocity Y — điều khiển blend nhảy/rơi |

### Enemy Animator

| Parameter | Type | Set bởi | Mục đích |
|-----------|------|---------|----------|
| `isIdle` | Bool | IdleState | Đứng yên |
| `isRunning` | Bool | MoveState | Di chuyển |
| `isPlayerDetected` | Bool | PlayerDetectedState | Đã thấy player |
| `isLookForPlayer` | Bool | LookForPlayerState | Đang tìm player |
| `isHurt` | Bool/Trigger | HurtState + Enemy.Damage() | Bị thương |
| `isDeath` | Bool/Trigger | DeadState + Enemy.Die() | Chết |
| `yVelocity` | Float | Enemy.Update() | Velocity Y |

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

---

## 🚧 TODO / Chưa hoàn thiện

| Ưu tiên | File/Tính năng | Việc cần làm |
|---------|----------------|--------------|
| 🔴 Cao | `PlayerHurtState.cs` | Thêm `isAbilityDone`, tự chuyển về Idle sau khi animation hurt kết thúc |
| 🔴 Cao | `Combat.cs` → `Damage()` | Thêm HP thực cho Player (hiện chỉ Debug.Log) |
| 🔴 Cao | `PlayerDeathState.cs` | Implement logic chết: disable input, trigger animation, hiện Game Over UI |
| 🟡 Trung | `Succubus` → `RangedAttackState` | Tạo class `RangedAttackState` + tích hợp với `D_RangedAttackState` data đã có |
| 🟡 Trung | `GameManager.cs` | Implement: quản lý scene, điểm số, game state (Playing/Paused/GameOver) |
| 🟡 Trung | `PlayerStats/` | Tạo HP system, stats cho Player |
| 🟢 Thấp | `Enemy2.cs` | Implement enemy thứ 2 |
| 🟢 Thấp | `Coin/` | Implement hệ thống coin: pickup, counter, UI |

---

## 📐 Setup Unity Inspector (Checklist đầy đủ)

### Player GameObject
- [ ] `Player.cs` — gắn script + assign `Joystick` reference
- [ ] `PlayerInput` component — setup Input Action Asset
- [ ] `Rigidbody2D` — Gravity Scale: 1, Freeze Rotation Z
- [ ] `CapsuleCollider2D` — collider chính của nhân vật
- [ ] `BoxCollider2D` — trigger detect (nếu dùng)
- [ ] `Animator` — assign Animator Controller
- [ ] `WeaponAnimationToWeapon.cs` — gắn ở đây (tự tìm Weapon trong children kể cả inactive)

### Player > Core (child GO — tên đặt: "Core")
- [ ] `Core.cs`
- [ ] `Movement.cs`
- [ ] `CollisionSenses.cs` — assign tất cả transform check points:
  - `groundCheck` Transform
  - `wallCheck` Transform
  - `ledgeCheckHorizontal` Transform
  - `ledgeCheckVertical` Transform
  - `ceilingCheck` Transform
- [ ] `Combat.cs`

### Player > Core > Check Transforms (child GOs)
- [ ] `GroundCheck` — đặt ở chân nhân vật
- [ ] `WallCheck` — đặt ở trước mặt nhân vật
- [ ] `LedgeCheckHorizontal` — đặt ở sát mép ngang
- [ ] `LedgeCheckVertical` — đặt ở sát mép dọc
- [ ] `CeilingCheck` — đặt ở đầu nhân vật

### Player > Weapon (child GO — tên đặt: "Weapon")
- [ ] `AggressiveWeapon.cs` — assign `SO_AggressiveWeaponData` vào field `weaponData`
- [ ] `Animator` (nếu weapon có animation riêng)

### Player > Weapon > Hitbox (child GO — tên đặt: "Hitbox")
- [ ] `Collider2D` — set `IsTrigger = true`, điều chỉnh size hit range
- [ ] `WeaponHitboxToWeapon.cs`
- [ ] Layer: phải được thiết lập để trigger với enemy layer

### Enemy GameObject (ví dụ: Succubus)
- [ ] `Succubus.cs` (hoặc subclass enemy tương ứng) — assign tất cả D_ data ScriptableObjects
- [ ] `AnimationToStateMachine.cs`
- [ ] `Animator` — assign Animator Controller của Succubus
- [ ] `CapsuleCollider2D`
- [ ] `Rigidbody2D`

### Enemy > Core (child GO — tên đặt: "Core")
- [ ] `Core.cs`
- [ ] `Movement.cs`
- [ ] `CollisionSenses.cs` — assign các transform check points
- [ ] `Combat.cs`
