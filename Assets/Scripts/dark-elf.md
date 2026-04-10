# 📁 Dark-Elf — Tài liệu Scripts (dark-elf.md)

> ⚠️ **Luôn đọc file này trước mỗi lần fix lỗi!**  
> Cập nhật cuối cùng: 2026-04-09

---

## 🗂️ Cấu trúc thư mục Scripts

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
│   │       ├── D_Enemy.cs       # Base data: maxHealth, agroDistance, layers...
│   │       ├── D_IdleState.cs   # minIdleTime, maxIdleTime
│   │       ├── D_MoveState.cs   # movementSpeed, moveDistance
│   │       ├── D_HurtState.cs   # Data trạng thái hurt
│   │       ├── D_DeadState.cs   # Data trạng thái chết
│   │       ├── D_PlayerDetectedState.cs  # longRangeActionTime
│   │       ├── D_LookForPlayerState.cs   # Data tìm player
│   │       └── D_RangedAttackState.cs    # projectile, speed, damage, travelDistance
│   └── EnemySpecific/
│       ├── Enemy2/
│       │   └── Enemy2.cs        # [Rỗng — chưa implement]
│       └── Succubus/
│           ├── Succubus.cs              # Enemy Succubus — kế thừa Enemy, khởi tạo các state
│           ├── Succubus_IdleState.cs    # Override IdleState cho Succubus
│           ├── Succubus_MoveState.cs    # Override MoveState cho Succubus
│           ├── Succubus_HurtState.cs    # Override HurtState cho Succubus
│           ├── Succubus_DeadState.cs    # Override DeadState cho Succubus
│           ├── Succubus_PlayerDetectedState.cs  # Override PlayerDetectedState
│           ├── Succubus_LookForPlayerState.cs   # Override LookForPlayerState
│           └── Data/            # Asset data của Succubus (ScriptableObject .asset files)
├── Generics/
│   └── GenericNotImplementedError.cs  # TryGet<T>(): kiểm tra null và log lỗi có tên
├── Intermediaries/              # Cầu nối Animation Event → Script logic
│   ├── AnimationToStateMachine.cs  # Animation Event → Enemy AttackState (TriggerAttack/FinishAttack)
│   ├── WeaponAnimationToWeapon.cs  # Animation Event → Weapon (Player)
│   └── WeaponHitboxToWeapon.cs     # Trigger Collider → AggressiveWeapon (add/remove detected)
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
│       └── SO_AggressiveWeaponData.cs  # Kế thừa SO_Data, thêm attackDetails (WeaponAttackDetails)
├── Structs/
│   └── WeaponAttackDetails.cs  # Struct: damageAmount, knockbackStrength, knockbackAngle
└── Weapons/
    ├── Weapon.cs               # Base class: EnterWeapon/ExitWeapon, AnimationTrigger methods
    └── AggressiveWeapon.cs     # Kế thừa Weapon, gây dame + knockback cho các target trong hitbox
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
  └─ [Weapon child] (WeaponAnimationToWeapon gắn ở đây hoặc Player)
       └─ AggressiveWeapon (SetActive theo Enter/ExitWeapon)
            └─ [Hitbox child]
                 ├─ Collider2D (IsTrigger = true)
                 └─ WeaponHitboxToWeapon
```

**Luồng hoạt động Attack:**
1. Input → `Player.attackPressed = true`
2. `PlayerIdleState` hoặc `PlayerRunState` → `ChangeState(attackState)`
3. `PlayerAttackState.Enter()` → `weapon.EnterWeapon()` (kích hoạt Weapon GO)
4. Animation chạy → Animation Event gọi `WeaponAnimationToWeapon.AnimationActionTrigger()`
5. `→ weapon.AnimationActionTrigger()` → `AggressiveWeapon.CheckMeleeAttack()`
6. **Damage** từng `IDamageable` + **Knockback** từng `IKnockbackable` trong `detectedDamageables`
7. Animation kết thúc → `WeaponAnimationToWeapon.AnimationFinishTrigger()`
8. `→ weapon.AnimationFinishTrigger()` → `attackState.AnimationFinishTrigger()` → `isAbilityDone = true`
9. `PlayerAttackState.Update()` detect `isAbilityDone` → chuyển state tiếp theo

---

## 🔧 Chi tiết từng file quan trọng

### `Player.cs`
**Vị trí:** `Player/PlayerFiniteStateMachine/Player.cs`  
**Chức năng:** MonoBehaviour chính của nhân vật.
- `Awake()`: GetComponent các component, tạo mọi State
- `Update()`: gọi `core.LogicUpdate()`, `stateMachine.CurrentState.Update()`, `HandleAnimation()`, `JoyStickInput()`
- `FixedUpdate()`: gọi `stateMachine.CurrentState.FixedUpdate()`
- **Input callbacks**: `OnMove`, `OnJump`, `OnAttack`, `OnKick` (Unity Input System)
- **Button callbacks**: `ClickBtnAttack`, `ClickBtnJump`, `ClickBtnKick` (UI buttons)
- `JoyStickInput()`: ưu tiên Joystick, fallback sang keyboard
- `ApplyVariableGravity()`: trọng lực biến thiên (rơi nhanh hơn nhảy lên)

**⚠️ Lưu ý:** `attackPressed` / `kickPressed` KHÔNG tự reset — phải reset thủ công trong State khi dùng xong.

---

### `PlayerState.cs`
**Vị trí:** `Player/PlayerFiniteStateMachine/PlayerState.cs`  
**Chức năng:** Base abstract class cho mọi Player state.
- Properties tiện lợi: `JumpPressed`, `JumpReleased`, `AttackPressed`, `KickPressed`, `RunPressed` (getter/setter trực tiếp vào `player.*`)
- `isAbilityDone`: cờ báo animation đã xong
- `AnimationFinishTrigger()`: set `isAbilityDone = true`

---

### `PlayerAttackState.cs`
**Vị trí:** `Player/SubStates/PlayerAttackState.cs`  
**Chức năng:** Quản lý toàn bộ logic tấn công.

**Phân chia Update / FixedUpdate:**
| Method | Nội dung |
|--------|----------|
| `Update()` | Chỉ xử lý **logic**: kiểm tra `isAbilityDone`, check input, gọi `ChangeState` hoặc `RestartAttack` |
| `FixedUpdate()` | Chỉ xử lý **physics**: flip direction (Rigidbody transform), set velocity X |

**Các method quan trọng:**
- `Enter()`: reset flags, gọi `weapon.EnterWeapon()`, gọi `PlayAttackAnimation()`
- `PlayAttackAnimation()` *(private)*: reset `isAbilityDone/setVelocity/shouldCheckFlip`, set animation bool đúng loại (Normal/Running)
- `RestartAttack()` *(private)*: **KHÔNG** gọi `ChangeState` khi chain attack (tránh Animator stuck) — tắt bool hiện tại rồi gọi lại `PlayAttackAnimation()` trong cùng state
- `Exit()`: tắt cả 2 bool `isAttacking` + `isRunningAttack`, gọi `weapon.ExitWeapon()`
- `SetPlayerVelocity(float)` / `StopPlayerVelocity()`: điều khiển velocity từ Animation Event
- `SetFlipCheck(bool)`: tắt/bật flip kiểm tra trong lúc tấn công

**⚠️ Quan trọng — Animation Event cần thiết:**
- `AnimationFinishTrigger` ở **frame cuối** của clip `isAttacking` và `isRunningAttack`
- Gọi qua `WeaponAnimationToWeapon` → `Weapon.AnimationFinishTrigger()` → `attackState.AnimationFinishTrigger()` → `isAbilityDone = true`
- **Nếu thiếu event này** → `isAbilityDone` không bao giờ = true → nhân vật **kẹt trong AttackState mãi mãi**

---

### `PlayerKickState.cs`
**Vị trí:** `Player/SubStates/PlayerKickState.cs`  
**Chức năng:** Thực hiện đòn đá.
- Dùng `isAbilityDone` để chờ animation kết thúc (cần Animation Event gọi `FinishAttack`)
- `FixedUpdate()`: dừng nhân vật (`SetVelocityX(0)`) trong khi đá
- **⚠️ Quan trọng:** Animation kick **phải có Animation Event** gọi `AnimationFinishTrigger` ở cuối clip

---

### `Weapon.cs`
**Vị trí:** `Weapons/Weapon.cs`  
**Chức năng:** Base class cho mọi loại vũ khí.
- `Awake()`: tìm Animator từ parent, tự `SetActive(false)`
- `InitializeWeapon(PlayerAttackState, Core)`: gọi 1 lần từ constructor của PlayerAttackState
- `EnterWeapon()` / `ExitWeapon()`: SetActive bật/tắt
- Animation trigger methods (gọi từ WeaponAnimationToWeapon):
  - `AnimationFinishTrigger()` → `attackState.AnimationFinishTrigger()`
  - `AnimationActionTrigger()` → override trong AggressiveWeapon
  - `AnimationStartMovementTrigger()` → `attackState.SetPlayerVelocity(movementSpeed)`
  - `AnimationStopMovementTrigger()` → `attackState.SetPlayerVelocity(0f)`
  - `AnimationTurnOffFlipTrigger()` / `AnimationTurnOnFlipTigger()` → `attackState.SetFlipCheck()`

---

### `AggressiveWeapon.cs`
**Vị trí:** `Weapons/AggressiveWeapon.cs`  
**Chức năng:** Weapon có thể gây sát thương và knockback.
- `Awake()`: ép kiểu `weaponData` sang `SO_AggressiveWeaponData`
- `AnimationActionTrigger()`: gọi `CheckMeleeAttack()` → damage + knockback tất cả target trong hitbox
- `AddToDetected(Collider2D)`: khi hitbox collider `OnTriggerEnter2D`
- `RemoveFromDetected(Collider2D)`: khi hitbox collider `OnTriggerExit2D`
- Sử dụng `GetComponentInParent<IDamageable>()` để tìm component trên enemy

---

### `WeaponAnimationToWeapon.cs`
**Vị trí:** `Intermediaries/WeaponAnimationToWeapon.cs`  
**Chức năng:** Cầu nối giữa Animation Event (trên Player Animator) và Weapon script.  
**Setup:** Gắn lên Player GameObject (hoặc bất kỳ GO nào chứa Animator của Player).  
**Awake():** Tự tìm `Weapon` trong children (kể cả inactive).

---

### `WeaponHitboxToWeapon.cs`
**Vị trí:** `Intermediaries/WeaponHitboxToWeapon.cs`  
**Chức năng:** Cầu nối giữa Collider2D hitbox và AggressiveWeapon.  
**Setup:**
1. Tạo child GO dưới Weapon GO
2. Gắn `Collider2D (IsTrigger = true)` lên child
3. Gắn `WeaponHitboxToWeapon` lên cùng GO với Collider
4. Script tự tìm `AggressiveWeapon` trên parent

---

### `AnimationToStateMachine.cs`
**Vị trí:** `Intermediaries/AnimationToStateMachine.cs`  
**Chức năng:** Cầu nối Animation Event trên **Enemy** với `AttackState`.  
- `attackState` được gán trong `AttackState.Enter()`
- **⚠️ Không dùng cho Player** — chỉ dùng cho Enemy (Succubus, v.v)
- Có null-check để tránh NullReferenceException khi animation event bắn ngoài AttackState

---

### `Core.cs`
**Vị trí:** `Core/Core.cs`  
**Chức năng:** Container quản lý các CoreComponent.
- `Movement`, `CollisionSenses`, `Combat` được tìm bằng `GetComponentInChildren<>()`
- `LogicUpdate()`: gọi `Movement.LogicUpdate()` và (nếu có) `Combat.LogicUpdate()`
- **⚠️ Vị trí:** phải là child của Player/Enemy, không phải chính Player/Enemy

---

### `Movement.cs`
**Vị trí:** `Core/Component/Movement.cs`  
**Chức năng:** Quản lý toàn bộ di chuyển vật lý.
- `FacingDirection`: 1 (phải) hoặc -1 (trái)
- `CanSetVelocity`: cờ cho phép thay đổi velocity (tắt khi đang knockback)
- `CurrentVelocity`: cập nhật mỗi `LogicUpdate()`
- `SetVelocityX/Y/Zero()`: thay đổi velocity
- `SetVelocity(speed, angle, direction)`: dùng cho knockback
- `CheckIfShouldFlip(xInput)`: trigger `Flip()` nếu cần
- `Flip()`: nhân `FacingDirection *= -1`, rotate Y 180°

---

### `CollisionSenses.cs`
**Vị trí:** `Core/Component/CollisionSenses.cs`  
**Chức năng:** Kiểm tra va chạm bằng Physics2D.
- `Ground` (bool): OverlapCircle ở groundCheck
- `Ceiling` (bool): OverlapCircle ở ceilingCheck
- `WallFront` (bool): Raycast theo FacingDirection
- `WallBack` (bool): Raycast ngược FacingDirection
- `LedgeHorizontal` (bool): Raycast phát hiện vực ngang
- `LedgeVertical` (bool): Raycast phát hiện vực dọc
- **⚠️ KHÔNG dùng `core.CollisionSenses` như bool — phải dùng `.Ground`, `.WallFront`, v.v.**

---

### `Combat.cs`
**Vị trí:** `Core/Component/Combat.cs`  
**Chức năng:** Xử lý nhận sát thương và knockback.
- Implements `IDamageable` và `IKnockbackable`
- `Damage(float)`: log damage (chưa có HP thực)
- `Knockback(Vector2, float, int)`: apply velocity + tắt `CanSetVelocity`
- `CheckKnokback()`: phục hồi `CanSetVelocity` khi chạm đất

---

### `Enemy.cs`
**Vị trí:** `Enemies/Core/Enemy.cs`  
**Chức năng:** Base MonoBehaviour cho mọi enemy.
- Implements `IDamageable` (Damage + Die)
- `Damage(float)`: trừ `currentHealth`, trigger `isHurt`, gọi `Die()` nếu hết máu
- `Die()`: trigger `isDeath`, `Destroy(gameObject, 1f)`
- Check methods: `CheckPlayerInMinAgroRange()`, `CheckPlayerInMaxAgroRange()`, `CheckPlayerInCloseRangeAction()`

---

### `Succubus.cs`
**Vị trí:** `Enemies/EnemySpecific/Succubus/Succubus.cs`  
**Chức năng:** Enemy Succubus — concrete implementation kế thừa Enemy.
- Khởi tạo tất cả states trong `Awake()`
- `Start()`: `enemyStateMachine.Initialize(moveState)` — bắt đầu ở MoveState
- Có `D_RangedAttackState` nhưng chưa có RangedAttackState (đang phát triển)

---

### `StateMachine.cs`
**Vị trí:** `Core/StateMachine.cs`  
**⚠️ QUAN TRỌNG:** File này **KHÔNG phải** là FSM State Machine — đây là **Stat Modifier System**!
- Dùng để tính giá trị tổng = baseValue + sum(modifiers)
- **Không liên quan** đến Player/Enemy state transitions

---

## 🐛 Lịch sử Bug đã fix

### [2026-04-09] — Fix Attack System

| # | File | Lỗi | Sửa |
|---|------|-----|-----|
| 1 | `AnimationToStateMachine.cs` | `attackState.TriggerAttack()` crash nếu `attackState == null` (bị gán khi Enter AttackState) | Thêm null-check + warning log |
| 2 | `WeaponAnimationToWeapon.cs` | Dùng `Start()` nhưng Weapon bị `SetActive(false)` trước đó → có thể không tìm được | Chuyển sang `Awake()`, thêm null-check mọi method |
| 3 | `PlayerRunState.cs` | `attackPressed` / `kickPressed` không được reset → loop vô hạn khi giữ nút | Thêm `AttackPressed = false` / `KickPressed = false` trước ChangeState |
| 4 | `PlayerKickState.cs` | Không dùng `isAbilityDone` → bỏ qua animation, chuyển state ngay lập tức | Thêm `isAbilityDone = false` khi Enter, check `if (!isAbilityDone) return` trong Update |
| 5 | `Combat.cs` | `core.CollisionSenses` dùng như bool → compile/logic error | Đổi thành `core.CollisionSenses.Ground` |
| 6 | `PlayerIdleState.cs` | Attack/Kick input bị **comment out** hoàn toàn → không thể attack từ Idle | Uncomment và thêm proper reset logic |

### [2026-04-09 Update 2] — Fix Running Attack + KickState

| # | File | Lỗi | Sửa |
|---|------|-----|-----|
| 7 | `PlayerAttackState.cs` | `SetBool("isRunning", false)` không tắt đúng, set animation bool không đúng thứ tự → animation đơ | Tắt bool kia trước khi set bool mới, viết lại FixedUpdate rõ ràng hơn |
| 8 | `PlayerAttackState.cs` | `StopPlayerVelocity()` chưa tồn tại — `AnimationStopMovementTrigger` gọi `SetPlayerVelocity(0)` → bật `setVelocity=true` với value 0, override running slide | Thêm `StopPlayerVelocity()` chỉ tắt flag, không đặt velocity |
| 9 | `Weapon.cs` | `AnimationStopMovementTrigger` gọi `SetPlayerVelocity(0f)` thay vì `StopPlayerVelocity()` | Đổi sang `attackState.StopPlayerVelocity()` |
| 10 | `PlayerKickState.cs` | `base.Enter()` bị gọi **2 lần** do edit nhầm → state bị khởi tạo 2 lần | Xóa dòng `base.Enter()` thừa |

### [2026-04-09 Update 3] — Fix Chain Attack (nhấn attack lần 2 dừng animation)

| # | File | Lỗi | Sửa |
|---|------|-----|-----|
| 11 | `PlayerAttackState.cs` | Khi chain attack gọi `ChangeState(attackState)` trên cùng 1 object → `Exit()` set bool `false` rồi `Enter()` set bool `true` trong **cùng 1 frame** → Unity Animator không nhận ra reenter → animation đứng yên | Tách `PlayAttackAnimation()` và `RestartAttack()`: khi chain, **không gọi ChangeState** mà reset nội bộ trong cùng state |
| 12 | `PlayerAttackState.cs` | `CheckIfShouldFlip` (thao tác Rigidbody transform) đặt trong `Update()` → không đồng bộ với physics | Chuyển flip check sang `FixedUpdate()` |
| 13 | `PlayerKickState.cs` | User vô tình thêm lại `base.Enter()` lần 2 (dòng 18) | Xóa lại lần nữa |

---

## 🎮 Các Animation Parameter (Animator)

### Player Animator
| Parameter | Type | Dùng ở |
|-----------|------|--------|
| `isIdle` | Bool | PlayerIdleState |
| `isRunning` | Bool | PlayerRunState, PlayerAttackState |
| `isJumping` | Bool | PlayerJumpState |
| `isAttacking` | Bool | PlayerAttackState (Normal) |
| `isRunningAttack` | Bool | PlayerAttackState (Running) |
| `isKicking` | Trigger | PlayerKickState |
| `isHurt` | Trigger | PlayerHurtState |
| `isGrounded` | Bool | Player.HandleAnimation() |
| `yVelocity` | Float | Player.HandleAnimation() |

### Enemy Animator
| Parameter | Type | Dùng ở |
|-----------|------|--------|
| `isIdle` | Bool | IdleState |
| `isRunning` | Bool | MoveState |
| `isPlayerDetected` | Bool | PlayerDetectedState |
| `isLookForPlayer` | Bool | LookForPlayerState |
| `isHurt` | Bool/Trigger | HurtState + Enemy.Damage() |
| `isDeath` | Bool/Trigger | DeadState + Enemy.Die() |
| `yVelocity` | Float | Enemy.Update() |

---

## 🚧 TODO / Chưa hoàn thiện

- [ ] `GameManager.cs` — rỗng, chưa có logic game
- [ ] `Enemy2.cs` — rỗng, chưa implement
- [ ] `PlayerDeathState.cs` — chưa có logic xử lý chết
- [ ] `PlayerHurtState.cs` — không có `isAbilityDone`, không chuyển về Idle sau khi hurt
- [ ] `Succubus` — `D_RangedAttackState` đã có data nhưng chưa có `RangedAttackState` class
- [ ] HP system cho Player (Combat.cs chỉ `Debug.Log`, chưa trừ HP thực)
- [ ] `PlayerStats/` — thư mục rỗng
- [ ] `Coin/` — thư mục rỗng

---

## 📐 Setup Unity Inspector (checklist)

### Player GameObject
- `Player.cs` — gắn script + assign Joystick
- `PlayerInput` — setup Input Action Asset
- `Rigidbody2D`, `CapsuleCollider2D`, `BoxCollider2D`, `Animator`
- `WeaponAnimationToWeapon` — gắn ở đây (tìm Weapon trong children)

### Player > Core (child GO)
- `Core.cs`
- `Movement.cs`
- `CollisionSenses.cs` — assign: groundCheck, wallCheck, ledgeChecks, ceilingCheck transforms

### Player > Core > [Check Transforms]
- `GroundCheck`, `WallCheck`, `LedgeCheckHorizontal`, `LedgeCheckVertical`, `CeilingCheck`

### Player > Weapon (child GO)
- `AggressiveWeapon.cs` — assign `SO_AggressiveWeaponData` vào `weaponData`
- `Animator` (nếu weapon có animation riêng)

### Player > Weapon > Hitbox (child GO)
- `Collider2D` (IsTrigger = true)
- `WeaponHitboxToWeapon.cs`

### Enemy GameObject
- `Enemy.cs` (hoặc subclass như `Succubus.cs`)
- `AnimationToStateMachine.cs`
- `Animator`, `CapsuleCollider2D`

### Enemy > Core (child GO)
- `Core.cs`, `Movement.cs`, `CollisionSenses.cs`, `Combat.cs`
