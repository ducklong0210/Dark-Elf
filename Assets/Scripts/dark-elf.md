# 📁 Dark-Elf — Tài liệu Dự Án Chi Tiết

> ⚠️ **Luôn đọc file này trước mỗi lần fix lỗi!**
> Cập nhật cuối cùng: 2026-04-19

---

## 🗂️ Cấu trúc thư mục Scripts (Toàn bộ)

```
Assets/Scripts/
├── Coin/                        # Hệ thống pickup coin
│   └── PlayerCollision.cs       # Xử lý OnTriggerEnter2D với tag "Coin" → Destroy coin
├── Core/                        # Hệ thống Core tái sử dụng (Player + Enemy dùng chung)
│   ├── Core.cs                  # Container chứa các CoreComponent (Movement, CollisionSenses, Combat)
│   ├── IState.cs                # Interface chung cho mọi State: Enter(), Update(), FixedUpdate(), Exit()
│   ├── StateMachine.cs          # KHÔNG PHẢI FSM — là Stat Modifier System (baseValue + modifiers)
│   └── Component/
│       ├── CoreComponent.cs     # Base class cho mọi component trong Core (tự tìm Core trên parent)
│       ├── Movement.cs          # Xử lý di chuyển, flip, velocity (dùng Rigidbody2D.linearVelocity)
│       ├── CollisionSenses.cs   # Kiểm tra Ground, Wall, Ledge, Ceiling qua Physics2D
│       └── Combat.cs            # Xử lý Damage + Knockback (IDamageable + IKnockbackable + Event System)
├── Enemies/                     # Toàn bộ AI enemy
│   ├── Core/
│   │   ├── Enemy.cs             # Base class cho mọi Enemy — quản lý HP, agro detection, Gizmos
│   │   ├── EnemyState.cs        # Base class cho mọi EnemyState (animBoolName, startTime)
│   │   └── EnemyStateMachine.cs # FSM quản lý state hiện tại của Enemy
│   ├── Interfaces/
│   │   ├── IDamageable.cs       # Interface: Damage(float), Die()
│   │   └── IKnockbackable.cs    # Interface: Knockback(Vector2 angle, float strength, int direction)
│   ├── EnemyMove.cs             # Script patrol/attack đơn giản (LEGACY — không dùng FSM)
│   ├── SubStates/               # Generic enemy states (tái sử dụng cho mọi loại enemy)
│   │   ├── AttackState.cs       # Base attack state (TriggerAttack/FinishAttack, gán animationToStateMachine)
│   │   ├── MeleeAttackState.cs  # Melee attack: OverlapCircleAll → Damage + Knockback targets
│   │   ├── RangedAttackState.cs # Ranged attack: kế thừa AttackState (chưa implement logic bắn)
│   │   ├── ChargeState.cs       # Lao tới player: chargeSpeed, chargeTime, kiểm tra wall/ledge
│   │   ├── DeadState.cs         # State khi chết (khung xương — chưa implement logic destroy)
│   │   ├── HurtState.cs         # State khi bị thương (dừng velocity, chạy animation)
│   │   ├── IdleState.cs         # Đứng yên, random thời gian, flipAfterIdle, chuyển sang stateAfterIdle
│   │   ├── MoveState.cs         # Tuần tra qua lại trong phạm vi startPos ± moveDistance
│   │   ├── PlayerDetectedState.cs  # Phát hiện player, chuẩn bị tấn công (longRangeAction timer)
│   │   ├── LookForPlayerState.cs   # Tìm lại player sau khi mất dấu
│   │   └── Data/                # ScriptableObject data cho từng state
│   │       ├── D_Enemy.cs               # Base data: maxHealth, agroDistance, layers, stunResistance...
│   │       ├── D_IdleState.cs           # minIdleTime, maxIdleTime
│   │       ├── D_MoveState.cs           # movementSpeed, moveDistance
│   │       ├── D_HurtState.cs           # Data trạng thái hurt
│   │       ├── D_DeadState.cs           # Data trạng thái chết
│   │       ├── D_ChargeState.cs         # chargeSpeed, chargeTime
│   │       ├── D_PlayerDetectedState.cs # longRangeActionTime
│   │       ├── D_LookForPlayerState.cs  # Data tìm player
│   │       ├── D_MeleeAttackState.cs    # attackRadius, attackDame, knockbackAngle, knockbackStrength, whatIsPlayer
│   │       └── D_RangedAttackState.cs   # projectile, speed, damage, travelDistance
│   └── EnemySpecific/
│       ├── Enemy2/
│       │   └── Enemy2.cs                        # [Rỗng — chưa implement]
│       └── Succubus/
│           ├── Succubus.cs                      # Enemy Succubus — kế thừa Enemy, khởi tạo 8 states
│           ├── Succubus_IdleState.cs            # Override IdleState cho Succubus
│           ├── Succubus_MoveState.cs            # Override MoveState — thêm check agro → PlayerDetectedState
│           ├── Succubus_HurtState.cs            # Override HurtState cho Succubus
│           ├── Succubus_DeadState.cs            # Override DeadState cho Succubus
│           ├── Succubus_PlayerDetectedState.cs  # Override: closeRange→MeleeAttack, longRange→Charge
│           ├── Succubus_LookForPlayerState.cs   # Override: checkTime 0.2s → tìm lại hoặc về MoveState
│           ├── Succubus_MeleeAttackState.cs     # Override: khi xong → PlayerDetected hoặc Move
│           ├── Succubus_ChargeState.cs          # Override: lao tới player, xử lý wall/ledge/closeRange
│           └── Data/                            # Asset data của Succubus (ScriptableObject .asset)
├── Generics/
│   └── GenericNotImplementedError.cs  # TryGet<T>(value, name): kiểm tra null và log lỗi có tên
├── Intermediaries/              # Cầu nối Animation Event → Script logic
│   ├── AnimationToStateMachine.cs   # Animation Event → Enemy AttackState (TriggerAttack/FinishAttack)
│   ├── WeaponAnimationToWeapon.cs   # Animation Event → Weapon (Player) (AnimationActionTrigger/AnimationFinishTrigger)
│   └── WeaponHitboxToWeapon.cs      # Trigger Collider → AggressiveWeapon (AddToDetected/RemoveFromDetected)
├── Manager/
│   ├── GameManager.cs           # [Rỗng — chưa implement]
│   └── DeleteTextPopup.cs       # Auto-destroy popup text sau destructTime giây (damage number popup)
├── Player/
│   ├── PlayerFiniteStateMachine/
│   │   ├── Player.cs            # MonoBehaviour chính: khởi tạo Core, states, event subscription
│   │   ├── PlayerState.cs       # Base class cho mọi PlayerState (IState, input proxies)
│   │   └── PlayerStateMachine.cs # FSM: Initialize(), ChangeState()
│   ├── PlayerStats/
│   │   ├── PlayerHealth.cs      # Singleton quản lý HP/MP, damage popup, Death event
│   │   └── PlayerStats.cs       # UI controller cho HP/MP bars (fillAmount + text)
│   ├── SubStates/               # Các trạng thái cụ thể của Player
│   │   ├── PlayerIdleState.cs   # Đứng yên — chuyển sang Run/Attack/Kick/Jump
│   │   ├── PlayerRunState.cs    # Chạy — chuyển sang Attack/Kick/Jump/Idle
│   │   ├── PlayerJumpState.cs   # Nhảy — gravity biến thiên, variable jump cut
│   │   ├── PlayerAttackState.cs # Tấn công — hỗ trợ cả RunningAttack lẫn Normal Attack
│   │   ├── PlayerKickState.cs   # Đá — chờ animation xong mới chuyển state, chain kick support
│   │   ├── PlayerHurtState.cs   # Bị thương — trigger isHurt, chuyển Idle/Attack/Kick/Jump/Run sau khi xong
│   │   └── PlayerDeathState.cs  # Chết — [chưa implement logic]
│   └── Data/
│       └── Weapons/             # ScriptableObject data asset của weapon Player
│           ├── newWeaponData.asset           # SO_Data (movementSpeed)
│           └── newAggressiveWeaponData.asset # SO_AggressiveWeaponData (attackDetails)
├── PlayerInputHandler/
│   └── PlayerInputHandler.cs    # Xử lý input: Joystick + Keyboard fallback + UI Button callbacks
├── ScriptableObjects/
│   └── Weapons/
│       ├── SO_Data.cs                  # Base weapon data: movementSpeed
│       └── SO_AggressiveWeaponData.cs  # Kế thừa SO_Data, thêm attackDetails (WeaponAttackDetails)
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
- Cả hai implement `IState` interface: `Enter()`, `Update()`, `FixedUpdate()`, `Exit()`

### Core System

`Core` là một **child GameObject** của Player/Enemy chứa các component:
- `Movement` — velocity, flip, FacingDirection (dùng `Rigidbody2D.linearVelocity`)
- `CollisionSenses` — ground/wall/ledge/ceiling check (Physics2D OverlapCircle + Raycast)
- `Combat` — nhận damage + knockback (implements IDamageable & IKnockbackable) + Event System

> ⚠️ **Core component hierarchy:**
> ```
> Entity GO (Player/Enemy)
>   └─ Core GO
>       ├─ CoreComponent children chung namespace
>       └─ các component gắn trực tiếp: Movement, CollisionSenses, Combat
> ```
> `CoreComponent.Awake()` tự tìm `Core` trên **parent GO** bằng `transform.parent.GetComponent<Core>()`

### Input System

Input được tách riêng thành `PlayerInputHandler.cs`:
- **Joystick**: Ưu tiên cao nhất — đọc `Joystick.Horizontal/Vertical` mỗi frame
- **Keyboard**: Fallback khi Joystick magnitude < 0.1 — qua Unity Input System `PlayerInput`
- **UI Buttons**: `ClickBtnAttack()`, `ClickBtnJump()`, `ClickBtnKick()` — set flags trực tiếp
- Tất cả input được lưu vào `Player` fields: `moveInput`, `jumpPressed`, `attackPressed`, `kickPressed`

### Weapon System (Player)

```
[Player GameObject]
  └─ [Core child]
       ├─ Movement
       ├─ CollisionSenses
       └─ Combat
  └─ [Weapon child]   ← WeaponAnimationToWeapon gắn ở Player
       └─ AggressiveWeapon  (SetActive(false) mặc định, bật khi Enter/ExitWeapon)
            └─ [Hitbox child]
                 ├─ Collider2D  (IsTrigger = true)
                 └─ WeaponHitboxToWeapon
```

### Player Health System

```
PlayerHealth (Singleton — gắn trên Player GO)
  ├─ maxHealthHP / maxHealthMP → currentHealthHP / currentHealthMP
  ├─ AttackPlayer(damage) → trừ HP, spawn damage popup, update UI bars
  ├─ Death() → Destroy(gameObject, 1f)
  └─ onDeath (UnityEvent) → subcribe Death() listener

PlayerStats (gắn trên UI Canvas)
  ├─ fillBarHP / fillBarMP → Image.fillAmount
  └─ valueTextHP / valueTextMP → TextMeshProUGUI hiển thị "current / max"
```

### Enemy AI Flow (Succubus)

```mermaid
stateDiagram-v2
    [*] --> MoveState : Initialize
    MoveState --> IdleState : Tới biên giới / wall / ledge
    MoveState --> PlayerDetectedState : Player in MinAgroRange
    IdleState --> MoveState : idleTime hết + flipAfterIdle
    PlayerDetectedState --> MeleeAttackState : Player in CloseRange
    PlayerDetectedState --> ChargeState : longRangeActionTime hết
    PlayerDetectedState --> LookForPlayerState : Player out MaxAgroRange
    ChargeState --> MeleeAttackState : Player in CloseRange
    ChargeState --> PlayerDetectedState : chargeTime hết + player còn trong range
    ChargeState --> LookForPlayerState : chargeTime hết / wall / !ledge
    MeleeAttackState --> PlayerDetectedState : animation xong + player còn trong range
    MeleeAttackState --> MoveState : animation xong + player mất
    LookForPlayerState --> PlayerDetectedState : Tìm lại player (0.2s check)
    LookForPlayerState --> MoveState : Không tìm thấy player
```

---

**Luồng hoạt động Attack (từng bước chi tiết):**

| Bước | Mô tả |
|:----:|-------|
| 1 | Input → `PlayerInputHandler` set `player.attackPressed = true` |
| 2 | `PlayerIdleState` hoặc `PlayerRunState` detect `AttackPressed` → `ChangeState(attackState)` |
| 3 | `PlayerAttackState.Enter()` → reset flags → `weapon.EnterWeapon()` → set animation bool |
| 4 | Animator chạy clip `isAttacking` hoặc `isRunningAttack` |
| 5 | Animation Event gọi `WeaponAnimationToWeapon.AnimationActionTrigger()` |
| 6 | → `weapon.AnimationActionTrigger()` → `AggressiveWeapon.CheckMeleeAttack()` |
| 7 | **Damage** từng `IDamageable` + **Knockback** từng `IKnockbackable` trong `detectedDamageables` |
| 8 | Frame cuối Animation Event gọi `WeaponAnimationToWeapon.AnimationFinishTrigger()` |
| 9 | → `weapon.AnimationFinishTrigger()` → `attackState.AnimationFinishTrigger()` → `isAbilityDone = true` |
| 10 | `PlayerAttackState.Update()` detect `isAbilityDone == true` → chuyển state tiếp theo |

> ⚠️ **QUAN TRỌNG — Animation Event ĐÚNG cho Player:**
> - Frame gây damage: `AnimationActionTrigger` (KHÔNG phải `TriggerAttack` — cái đó cho Enemy)
> - Frame cuối clip: `AnimationFinishTrigger` (KHÔNG phải `FinishAttack` — cái đó cho Enemy)

**Luồng Enemy Attack → Player (Melee):**

| Bước | Mô tả |
|:----:|-------|
| 1 | Succubus → `PlayerDetectedState` → `MeleeAttackState` (khi player in closeRange) |
| 2 | `AttackState.Enter()` → gán `animationToStateMachine.attackState = this` |
| 3 | Animator chạy clip `isMeleeAttacking` |
| 4 | Animation Event gọi `AnimationToStateMachine.TriggerAttack()` |
| 5 | → `MeleeAttackState.TriggerAttack()` → `OverlapCircleAll` tìm Player collider |
| 6 | `root.GetComponentInChildren<IDamageable>()` → `Combat.Damage()` → `PlayerHealth.AttackPlayer()` |
| 7 | `root.GetComponentInChildren<IKnockbackable>()` → `Combat.Knockback()` → đẩy Player |
| 8 | `Combat.OnDamaged` event → `Player.OnTakeDamage()` → chuyển sang `PlayerHurtState` |
| 9 | Animation Event gọi `AnimationToStateMachine.FinishAttack()` → `isAnimationFinished = true` |
| 10 | `Succubus_MeleeAttackState.Update()` → chuyển sang `PlayerDetectedState` hoặc `MoveState` |

---

## 🔧 Chi tiết từng file quan trọng

---

### `Player.cs`
**Vị trí:** `Player/PlayerFiniteStateMachine/Player.cs`
**Chức năng:** MonoBehaviour chính của nhân vật — trung tâm điều phối toàn bộ hệ thống.

| Method | Chức năng |
|--------|-----------|
| `Awake()` | GetComponent các component, tạo toàn bộ 7 State objects (idle, jump, run, attack, kick, hurt, death) |
| `Start()` | `stateMachine.Initialize(idleState)` + subscribe `core.Combat.OnDamaged += OnTakeDamage` |
| `OnDestroy()` | Unsubscribe `core.Combat.OnDamaged -= OnTakeDamage` (tránh memory leak) |
| `OnTakeDamage()` | Callback từ Combat event: nếu HP > 0 → `HurtState`, nếu HP ≤ 0 → `DeathState` |
| `Update()` | Gọi `core.LogicUpdate()`, `stateMachine.CurrentState.Update()`, `HandleAnimation()` |
| `FixedUpdate()` | Gọi `stateMachine.CurrentState.FixedUpdate()` |
| `HandleAnimation()` | Cập nhật `isGrounded` và `yVelocity` cho Animator mỗi frame |
| `ApplyVariableGravity()` | Trọng lực biến thiên: rơi nhanh hơn nhảy lên |

> ⚠️ **Event-based Damage:** Player KHÔNG poll damage — dùng `Combat.OnDamaged` event để tự động chuyển HurtState/DeathState.

---

### `PlayerInputHandler.cs`
**Vị trí:** `PlayerInputHandler/PlayerInputHandler.cs`
**Chức năng:** Tách riêng xử lý input ra khỏi Player.cs — quản lý Joystick, Keyboard, UI Buttons.

| Method | Chức năng |
|--------|-----------|
| `Awake()` | Tìm `Player` và `PlayerInput` trên cùng GO |
| `Update()` | Gọi `JoyStickInput()` mỗi frame |
| `JoyStickInput()` | Ưu tiên Joystick → fallback keyboard input |
| `OnMove(InputValue)` | Unity Input System callback — set `player.moveInput` |
| `OnJump(InputValue)` | Set `jumpPressed` / `jumpReleased` tùy `isPressed` |
| `OnAttack(InputValue)` | Set `attackPressed` tùy `isPressed` |
| `OnKick(InputValue)` | Set `kickPressed` tùy `isPressed` |
| `ClickBtnAttack()` | UI Button callback — set `attackPressed = true` |
| `ClickBtnJump()` | UI Button callback — set `jumpPressed = true` |
| `ClickBtnKick()` | UI Button callback — set `kickPressed = true` |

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
| `RunPressed` | getter only → `player.runPressed` |
| `isAbilityDone` | Cờ báo animation đã hoàn thành |
| `AnimationFinishTrigger()` | Set `isAbilityDone = true` — gọi từ Weapon hoặc Animation Event |

**Constructor:** Nhận `Player player`, `PlayerStateMachine stateMachine` → lưu `player`, `anim`, `stateMachine`, `core`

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
| `AttackPressed` (reset về false trước) | `PlayerAttackState` |
| `KickPressed` (reset về false trước) | `PlayerKickState` |
| `JumpPressed && Ground` | `PlayerJumpState` |
| `moveInput.x > 0.1` | `PlayerRunState` |

**Animation:** Set `isIdle = true` khi Enter, `isIdle = false` khi Exit.
**FixedUpdate:** Nếu `Ground` → `SetVelocityX(0f)` (tránh trượt).

---

### `PlayerRunState.cs`
**Vị trí:** `Player/SubStates/PlayerRunState.cs`
**Chức năng:** Trạng thái chạy — di chuyển ngang có flip.

| Điều kiện kiểm tra | Chuyển sang State |
|--------------------|-------------------|
| `AttackPressed` (reset về false trước) | `PlayerAttackState` |
| `KickPressed` (reset về false trước) | `PlayerKickState` |
| `JumpPressed && Ground` | `PlayerJumpState` |
| `moveInput.x < 0.1` | `PlayerIdleState` |

**Update:** `CheckIfShouldFlip(xInput)` mỗi frame.
**FixedUpdate:** `SetVelocityX(|moveInput.x| * runSpeed * FacingDirection)`.

---

### `PlayerJumpState.cs`
**Vị trí:** `Player/SubStates/PlayerJumpState.cs`
**Chức năng:** Nhảy với variable jump height và gravity biến thiên.

- **Enter:** Set `isJumping = true`, `SetVelocityY(jumpForce)`, reset jump flags
- **Update:** `ApplyVariableGravity()`, kiểm tra flip, nếu `Ground || velocityY < 0.1` → chuyển Idle
- **FixedUpdate:** Variable Jump Cut (nếu `JumpReleased && velocityY > 0.1` → giảm velocity) + di chuyển ngang
- **Exit:** Set `isJumping = false`

---

### `PlayerAttackState.cs`
**Vị trí:** `Player/SubStates/PlayerAttackState.cs`
**Chức năng:** Quản lý toàn bộ logic tấn công — phức tạp nhất trong các State.

**Constructor:** Nhận thêm `Weapon weapon` → gọi `weapon.InitializeWeapon(this, player.core)`

**Phân chia rõ ràng Update / FixedUpdate:**

| Method | Chỉ xử lý |
|--------|-----------
| `Update()` | **Logic** — kiểm tra flip (nếu `shouldCheckFlip`), check `isAbilityDone`, chain attack/kick, ChangeState |
| `FixedUpdate()` | **Physics** — setVelocity (animation event), running attack slide (80% speed), hoặc đứng yên |

**Enter() Logic:**
1. Reset `isAbilityDone`, `setVelocity`, `shouldCheckFlip`
2. Gọi `weapon.EnterWeapon()` (SetActive true)
3. Tắt `isRunning = false`
4. Nếu `|moveInput.x| > 0.1` → Running Attack: `isRunningAttack = true`
5. Ngược lại → Normal Attack: `isAttacking = true`, `SetVelocityX(0f)`

**Exit() Logic:** Reset cả 2 bool `isAttacking`/`isRunningAttack` → gọi `weapon.ExitWeapon()`

| Method | Mô tả chi tiết |
|--------|----------------|
| `SetPlayerVelocity(float)` | Bật `setVelocity = true`, lưu `velocityX` — apply trong FixedUpdate |
| `StopPlayerVelocity()` | Chỉ tắt flag `setVelocity = false` — **KHÔNG** đặt velocity |
| `SetFlipCheck(bool)` | Bật/tắt `shouldCheckFlip` — tắt khi đang tấn công để không flip ngược |

> ⚠️ **Animation Event bắt buộc trong clip `isAttacking` và `isRunningAttack`:**
> - **Frame đánh:** `AnimationActionTrigger` → gây damage
> - **Frame cuối:** `AnimationFinishTrigger` → set `isAbilityDone = true`
> - **Nếu thiếu** `AnimationFinishTrigger` → nhân vật **kẹt trong AttackState mãi mãi**!

---

### `PlayerKickState.cs`
**Vị trí:** `Player/SubStates/PlayerKickState.cs`
**Chức năng:** Thực hiện đòn đá — đợi animation xong mới chuyển state.

| Method | Nội dung |
|--------|----------|
| `Enter()` | Reset `KickPressed = false`, `isAbilityDone = false` → set Trigger `isKicking` |
| `Update()` | Nếu `!isAbilityDone` return → khi xong: check chain Kick/Attack/Run/Idle |
| `FixedUpdate()` | `SetVelocityX(0)` — dừng hoàn toàn trong khi đá |

> ⚠️ **Animation kick PHẢI có Animation Event** gọi `AnimationFinishTrigger` ở frame cuối clip.

---

### `PlayerHurtState.cs`
**Vị trí:** `Player/SubStates/PlayerHurtState.cs`
**Chức năng:** Trạng thái bị thương — trigger bởi Combat.OnDamaged event.

- **Enter:** `isAbilityDone = false`, trigger `isHurt`, `SetVelocityX(0f)`
- **Update:** Khi `isAbilityDone` → chuyển sang Idle. Cũng check Attack/Kick/Jump/Run input
- Được gọi tự động từ `Player.OnTakeDamage()` khi `Combat.OnDamaged` event fire

> ⚠️ Animation hurt clip PHẢI có `AnimationFinishTrigger` ở frame cuối.

---

### `PlayerDeathState.cs`
**Vị trí:** `Player/SubStates/PlayerDeathState.cs`

> ⚠️ **TODO:** Chưa implement. Cần: trigger `isDeath` animation, disable input, hiện Game Over UI.

---

### `PlayerHealth.cs`
**Vị trí:** `Player/PlayerStats/PlayerHealth.cs`
**Chức năng:** Singleton quản lý HP/MP của Player, damage popup, death event.

| Property | Mô tả |
|----------|-------|
| `maxHealthHP` | Máu tối đa (SerializeField) |
| `maxHealthMP` | Mana tối đa (SerializeField) |
| `currentHealthHP` | Máu hiện tại |
| `currentHealthMP` | Mana hiện tại |
| `onDeath` | UnityEvent — invoke khi HP ≤ 0 |

| Method | Mô tả |
|--------|-------|
| `gI()` | Static method trả về singleton instance |
| `Start()` | Set `currentHP = maxHP`, update UI bars |
| `AttackPlayer(float damage)` | Trừ HP → if ≤ 0 invoke `onDeath` → spawn damage popup → update UI |
| `Death()` | `Destroy(gameObject, 1f)` |

**Damage Popup:** Instantiate `damepopup` prefab → set text = damage number → random offset position

---

### `PlayerStats.cs`
**Vị trí:** `Player/PlayerStats/PlayerStats.cs`
**Chức năng:** UI controller cho HP/MP bars.

| Method | Mô tả |
|--------|-------|
| `UpdateBarHP(current, max)` | Set `fillBarHP.fillAmount` + text "current / max" |
| `UpdateBarMP(current, max)` | Set `fillBarMP.fillAmount` + text "current / max" |

---

### `Weapon.cs`
**Vị trí:** `Weapons/Weapon.cs`
**Chức năng:** Base class cho mọi loại vũ khí.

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
| `AnimationTurnOnFlipTigger()` | → `attackState.SetFlipCheck(true)` (⚠️ typo: "Tigger" thay vì "Trigger") |

---

### `AggressiveWeapon.cs`
**Vị trí:** `Weapons/AggressiveWeapon.cs`
**Chức năng:** Weapon gây sát thương và knockback cho enemy.

| Method | Mô tả chi tiết |
|--------|----------------|
| `Awake()` | Base `Awake()` + ép kiểu `weaponData` sang `SO_AggressiveWeaponData` |
| `AnimationActionTrigger()` | Override → gọi `CheckMeleeAttack()` |
| `CheckMeleeAttack()` | Lặp qua `detectedDamageables` → `Damage()` + lặp `detectedKnockbackables` → `Knockback()` |
| `AddToDetected(Collider2D)` | Tìm từ `root` → `GetComponentInChildren` IDamageable/IKnockbackable |
| `RemoveFromDetected(Collider2D)` | Xóa từ `root` → `GetComponentInChildren` |

> ⚠️ **Bug đã fix #14 [2026-04-19]:** Trước đây dùng `GetComponentInParent` → không tìm thấy Combat trên Core child của Enemy.
> Đã đổi sang `collision.transform.root.GetComponentInChildren<IDamageable>()`.

---

### `WeaponAnimationToWeapon.cs`
**Vị trí:** `Intermediaries/WeaponAnimationToWeapon.cs`
**Chức năng:** Cầu nối Animation Event (Player Animator) → Weapon script.

- **Gắn lên:** Player GameObject
- **Awake():** Tìm `Weapon` trong children kể cả inactive (`GetComponentInChildren<Weapon>(true)`)
- **Tất cả method** đều có null-check trước khi forward

| Method nhận từ Animation Event | Forward sang |
|-------------------------------|--------------|
| `AnimationActionTrigger()` | `weapon.AnimationActionTrigger()` |
| `AnimationFinishTrigger()` | `weapon.AnimationFinishTrigger()` |
| `AnimationStartMovementTrigger()` | `weapon.AnimationStartMovementTrigger()` |
| `AnimationStopMovementTrigger()` | `weapon.AnimationStopMovementTrigger()` |
| `AnimationTurnOffFlipTrigger()` | `weapon.AnimationTurnOffFlipTrigger()` |
| `AnimationTurnOnFlipTigger()` | `weapon.AnimationTurnOnFlipTigger()` |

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

| Method | Forward sang |
|--------|-------------|
| `TriggerAttack()` | `attackState.TriggerAttack()` |
| `FinishAttack()` | `attackState.FinishAttack()` |

> ⚠️ **ĐỪNG NHẦM:** `TriggerAttack`/`FinishAttack` là CHO ENEMY.
> Player dùng `AnimationActionTrigger`/`AnimationFinishTrigger` (qua `WeaponAnimationToWeapon`).

---

### `Core.cs`
**Vị trí:** `Core/Core.cs`
**Chức năng:** Container quản lý tất cả CoreComponent trên một entity.

| Property | Truy cập |
|----------|----------|
| `Movement` | `GenericNotImplementedError.TryGet()` wrapper — log lỗi nếu null |
| `CollisionSenses` | `GenericNotImplementedError.TryGet()` wrapper |
| `Combat` | `GenericNotImplementedError.TryGet()` wrapper |

| Method | Mô tả |
|--------|-------|
| `Awake()` | Tìm `Movement`, `CollisionSenses`, `Combat` bằng `GetComponentInChildren<>()` |
| `LogicUpdate()` | `Movement.LogicUpdate()` + `if (combat != null) Combat.LogicUpdate()` |

> ⚠️ **Vị trí bắt buộc:** `Core` phải là **child GO** của Player/Enemy.
> Nếu gắn trực tiếp lên Player/Enemy, `GetComponentInChildren` sẽ tìm sai.

---

### `CoreComponent.cs`
**Vị trí:** `Core/Component/CoreComponent.cs`
**Chức năng:** Base class cho mọi component trong Core.

```csharp
protected virtual void Awake()
{
    core = transform.parent.GetComponent<Core>();
    if (core == null)
    {
        Debug.LogError("Không có Core trên đối tượng cha");
    }
}
```

> ⚠️ Component PHẢI nằm trên child GO ngay dưới Core GO (vì dùng `transform.parent`).

---

### `Movement.cs`
**Vị trí:** `Core/Component/Movement.cs`
**Chức năng:** Quản lý toàn bộ di chuyển vật lý của entity.

| Property | Kiểu | Mô tả |
|----------|------|-------|
| `FacingDirection` | int | 1 (phải) hoặc -1 (trái) |
| `CanSetVelocity` | bool | Cờ cho phép thay đổi velocity — tắt khi đang chịu knockback |
| `CurrentVelocity` | Vector2 | Cache velocity của Rigidbody — cập nhật mỗi `LogicUpdate()` |
| `rb2d` | Rigidbody2D | Tìm bằng `GetComponentInParent<Rigidbody2D>()` |

| Method | Mô tả |
|--------|-------|
| `LogicUpdate()` | `CurrentVelocity = rb2d.linearVelocity` |
| `SetVelocityX(float)` | Đặt velocity trục X (nếu `CanSetVelocity`) |
| `SetVelocityY(float)` | Đặt velocity trục Y (nếu `CanSetVelocity`) |
| `SetVelocityZero()` | Dừng hoàn toàn |
| `SetVelocity(speed, angle, direction)` | Tính velocity vector từ angle + direction — dùng cho knockback |
| `SetVelocity(velocity, direction)` | Đẩy theo hướng chéo |
| `CheckIfShouldFlip(xInput)` | Nếu `xInput != 0 && xInput != FacingDirection` → `Flip()` |
| `Flip()` | `FacingDirection *= -1` → `rb2d.transform.Rotate(0, 180, 0)` |

> ⚠️ Dùng `rb2d.linearVelocity` (Unity 6+), **KHÔNG phải** `rb2d.velocity`.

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
| `LedgeVertical` | `Raycast` theo `Vector2.down` | Mép vực theo chiều dọc |

**SerializeField cần assign trong Inspector:**
- `groundCheck`, `wallCheck`, `ledgeCheckHorizontal`, `ledgeCheckVertical`, `ceilingCheck` (Transform)
- `groundCheckRadius`, `wallCheckDistance` (float)
- `whatIsGround` (LayerMask)

---

### `Combat.cs`
**Vị trí:** `Core/Component/Combat.cs`
**Chức năng:** Xử lý nhận sát thương và knockback cho Player/Enemy — **có Event System**.

- Implements `IDamageable` và `IKnockbackable`
- Được entity (Player/Enemy) gán vào Core child GO

| Event | Mô tả |
|-------|-------|
| `OnDamaged` | `Action` event — fire khi `Damage()` được gọi → Player subscribe để chuyển HurtState |
| `OnDie` | `Action` event — fire khi `Die()` được gọi |

| Method | Mô tả |
|--------|-------|
| `Damage(float)` | Log damage → gọi `PlayerHealth.AttackPlayer()` (nếu là Player) → invoke `OnDamaged` |
| `Die()` | Invoke `OnDie` event |
| `Knockback(Vector2, float, int)` | Apply velocity qua `movement.SetVelocity()` + tắt `movement.CanSetVelocity = false` |
| `LogicUpdate()` | Gọi `CheckKnockback()` — phục hồi CanSetVelocity khi `velocityY ≤ 0.01 && Ground` |

> ⚠️ `Combat.cs` dùng chung cho Player + Enemy. `Damage()` có check `PlayerHealth.gI() != null`
> để chỉ gọi `AttackPlayer()` khi đây là Player. Nhưng nếu enemy cũng có Combat,
> cần cẩn thận tránh gọi AttackPlayer trên enemy's Combat (hiện tại check singleton nên OK).

---

### `Enemy.cs`
**Vị trí:** `Enemies/Core/Enemy.cs`
**Chức năng:** Base MonoBehaviour cho mọi loại enemy.

| Property | Mô tả |
|----------|-------|
| `enemyStateMachine` | FSM instance |
| `animationToStateMachine` | Bridge cho animation events |
| `Core` | Core system reference |
| `enemyData` | D_Enemy ScriptableObject |
| `startPos` | Vị trí ban đầu (set khi Awake) |
| `currentHealth` | Máu hiện tại |
| `enemyIdleState` / `enemyMoveState` | Public set — subclass gán vào |

| Method | Mô tả |
|--------|-------|
| `Awake()` | `startPos = position`, GetComponent Animator/AnimationToStateMachine/Core, tạo FSM |
| `Start()` | `currentHealth = maxHealth`, Initialize FSM với `enemyIdleState` (nếu có) |
| `Update()` | `Core.LogicUpdate()`, state Update, set `yVelocity` |
| `FixedUpdate()` | State FixedUpdate |
| `CheckPlayerInMinAgroRange()` | `Raycast` theo FacingDirection, `minAgroDistance`, `whatIsPlayer` |
| `CheckPlayerInMaxAgroRange()` | `Raycast` theo FacingDirection, `maxAgroDistance`, `whatIsPlayer` |
| `CheckPlayerInCloseRangeAction()` | `Raycast` theo FacingDirection, `closeRangeActionDistance`, `whatIsPlayer` |
| `OnDrawGizmos()` | Vẽ boundary, wall/ledge check, agro ranges |

> ⚠️ `Damage()` và `Die()` đã bị **comment out** — not implemented trên Enemy.cs nữa.
> Damage/Knockback cho enemy được xử lý qua `Combat.cs` trên Core child.

---

### `EnemyState.cs`
**Vị trí:** `Enemies/Core/EnemyState.cs`
**Chức năng:** Base class cho mọi Enemy state.

- **Constructor:** nhận `Enemy enemy`, `EnemyStateMachine`, `string animBoolName`
- **Enter():** `startTime = Time.time`, `SetBool(animBoolName, true)`
- **Exit():** `SetBool(animBoolName, false)`
- Lưu `core` reference từ `enemy.Core`

---

### `AttackState.cs` (Enemy Base)
**Vị trí:** `Enemies/SubStates/AttackState.cs`
**Chức năng:** Base attack state cho enemy — quản lý animation trigger bridge.

| Method | Mô tả |
|--------|-------|
| `Enter()` | Gán `enemy.animationToStateMachine.attackState = this` + `isAnimationFinished = false` + dừng velocity |
| `Update()` | `SetVelocityX(0f)` |
| `FixedUpdate()` | Check `isPlayerIsMinAgroRange` |
| `TriggerAttack()` | Virtual — override trong MeleeAttackState |
| `FinishAttack()` | Set `isAnimationFinished = true` |

---

### `MeleeAttackState.cs`
**Vị trí:** `Enemies/SubStates/MeleeAttackState.cs`
**Chức năng:** Enemy melee attack — OverlapCircle tìm target, gây Damage + Knockback.

| Method | Mô tả |
|--------|-------|
| `TriggerAttack()` | `OverlapCircleAll(attackPosition, attackRadius, whatIsPlayer)` → Damage + Knockback từng target |

**Target detection:** Dùng `root.GetComponentInChildren<IDamageable>()` (đã fix #15).

> ⚠️ Data trong `D_MeleeAttackState`:
> - `attackRadius`: bán kính vùng tấn công
> - `attackDame`: sát thương
> - `knocknackAngle` + `knockbackStrength`: hướng và lực knockback
> - `whatIsPlayer`: LayerMask chỉ tìm Player

---

### `ChargeState.cs`
**Vị trí:** `Enemies/SubStates/ChargeState.cs`
**Chức năng:** Enemy lao tới player với `chargeSpeed`.

- **Enter:** `SetVelocityX(chargeSpeed * FacingDirection)`
- **Update:** Tiếp tục di chuyển, check wall/ledge/chargeTime
- Khi `chargeTime` hết → `isChargeTimeOver = true`
- Check `performCloseRangeAction` để chuyển sang attack

---

### `RangedAttackState.cs`
**Vị trí:** `Enemies/SubStates/RangedAttackState.cs`
**Chức năng:** Enemy ranged attack — kế thừa AttackState.

> ⚠️ **Chưa implement logic bắn.** Hiện tại chỉ có khung class kế thừa `AttackState`.

---

### `Succubus.cs`
**Vị trí:** `Enemies/EnemySpecific/Succubus/Succubus.cs`
**Chức năng:** Concrete Enemy Succubus — kế thừa `Enemy`, khởi tạo 8 states.

| Method | Mô tả |
|--------|-------|
| `Awake()` | Khởi tạo 8 state objects + gán `base.enemyIdleState` / `base.enemyMoveState` |
| `Start()` | `enemyStateMachine.Initialize(moveState)` — bắt đầu ở MoveState |
| `OnDrawGizmos()` | Vẽ melee attack radius (red sphere) |

**SerializeField Data:**
- `idleStateData`, `moveStateData`, `hurtStateData`, `deadStateData`
- `playerDetectedStateData`, `lookForPlayerStateData`
- `meleeAttackStateData`, `chargeStateData`, `rangedAttackStateData`
- `meleeAttackPosition` (Transform)

**States của Succubus:**

| State | Class | animBoolName |
|-------|-------|-------------|
| Idle | `Succubus_IdleState` | `isIdle` |
| Move | `Succubus_MoveState` | `isRunning` |
| Hurt | `Succubus_HurtState` | `isHurt` |
| Dead | `Succubus_DeadState` | `isDeath` |
| PlayerDetected | `Succubus_PlayerDetectedState` | `isPlayerDetected` |
| LookForPlayer | `Succubus_LookForPlayerState` | `isLookForPlayer` |
| MeleeAttack | `Succubus_MeleeAttackState` | `isMeleeAttacking` |
| Charge | `Succubus_ChargeState` | `isCharge` |

**State Transitions chi tiết:**

| Succubus State | Điều kiện | Chuyển sang |
|:---|:---|:---|
| `MoveState` | Player in MinAgroRange | `PlayerDetectedState` |
| `MoveState` | Tới biên giới / wall / !ledge | `IdleState` (flipAfterIdle=true) |
| `IdleState` | idleTime hết | `stateAfterIdle` (MoveState) |
| `PlayerDetectedState` | Player in CloseRange | `MeleeAttackState` |
| `PlayerDetectedState` | longRangeActionTime hết | `ChargeState` |
| `PlayerDetectedState` | Player out MaxAgroRange | `LookForPlayerState` |
| `PlayerDetectedState` | !ledge | Flip + `IdleState` |
| `ChargeState` | Player in CloseRange | `MeleeAttackState` |
| `ChargeState` | !ledge && wall | `LookForPlayerState` |
| `ChargeState` | chargeTime hết + player in range | `PlayerDetectedState` |
| `ChargeState` | chargeTime hết + player gone | `LookForPlayerState` |
| `MeleeAttackState` | animation xong + player in range | `PlayerDetectedState` |
| `MeleeAttackState` | animation xong + player gone | `MoveState` |
| `LookForPlayerState` | 0.2s + player found | `PlayerDetectedState` |
| `LookForPlayerState` | 0.2s + player not found | `MoveState` |

---

### `EnemyMove.cs` (LEGACY)
**Vị trí:** `Enemies/EnemyMove.cs`
**Chức năng:** Script patrol/attack đơn giản — KHÔNG dùng FSM.

- Tuần tra qua lại trong `startPos ± distance`
- Phát hiện player trong `detectionRange` → đuổi theo
- Khi player trong `moveAttackPlayer` range → gọi `PlayerHealth.AttackPlayer(10)` trực tiếp
- Flip bằng `localScale.x *= -1` (khác với Movement.Flip dùng Rotate Y)
- Có `attackCooldown` giữa 2 đòn

> ⚠️ **Không nên sử dụng** cho enemy mới. Dùng FSM system (Enemy + States) thay thế.

---

### `DeleteTextPopup.cs`
**Vị trí:** `Manager/DeleteTextPopup.cs`
**Chức năng:** Auto-destroy popup text (damage numbers) sau thời gian nhất định.

- `destructTime` (SerializeField): thời gian sống
- `Update()`: đếm ngược `timer -= deltaTime` → `Destroy(gameObject)` khi hết

---

### `PlayerCollision.cs`
**Vị trí:** `Coin/PlayerCollision.cs`
**Chức năng:** Xử lý pickup coin khi Player chạm trigger.

```csharp
private void OnTriggerEnter2D(Collider2D collision)
{
    if (collision.CompareTag("Coin"))
    {
        Debug.Log("Coin Collision");
        Destroy(collision.gameObject);
    }
}
```

> ⚠️ Chưa có coin counter/UI. Hiện tại chỉ destroy coin GO.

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
> ⚠️ Comment trong code ghi "hàm này chưa setup" — chưa được sử dụng ở đâu.

---

### `SO_Data.cs`
**Vị trí:** `ScriptableObjects/Weapons/SO_Data.cs`

```csharp
[CreateAssetMenu(fileName = "newWeaponData", menuName = "Data/Weapon Data/Weapon")]
public class SO_Data : ScriptableObject {
    public float movementSpeed;  // Tốc độ di chuyển khi dùng vũ khí này
}
```

---

### `SO_AggressiveWeaponData.cs`
**Vị trí:** `ScriptableObjects/Weapons/SO_AggressiveWeaponData.cs`

```csharp
[CreateAssetMenu(fileName = "newAggressiveWeaponData", menuName = "Data/Weapon Data/Aggressive Weapon")]
public class SO_AggressiveWeaponData : SO_Data {
    public WeaponAttackDetails attackDetails;  // Thông tin đòn đánh (single, không phải array)
}
```

> ⚠️ `attackDetails` là **single struct**, không phải mảng. Dark-elf.md cũ ghi sai là `attackDetails[]`.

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
// Utility kiểm tra null — log lỗi kèm tên entity
public static class GenericNotImplementedError<T>
{
    public static T TryGet(T value, string name)
    {
        if (value != null) return value;
        Debug.LogError(typeof(T) + " chưa được triển khai trên " + name);
        return default;
    }
}
```

---

### `IDamageable.cs`
**Vị trí:** `Enemies/Interfaces/IDamageable.cs`

```csharp
public interface IDamageable {
    void Damage(float damageAmount);
    void Die();
}
```
**Ai implement:** `Combat.cs` (cho cả Player và Enemy)

---

### `IKnockbackable.cs`
**Vị trí:** `Enemies/Interfaces/IKnockbackable.cs`

```csharp
public interface IKnockbackable {
    void Knockback(Vector2 angle, float strength, int direction);
}
```
**Ai implement:** `Combat.cs` (cho cả Player và Enemy)

---

## 🎮 Các Animation Parameter (Animator)

### Player Animator

| Parameter | Type | Set bởi | Mục đích |
|-----------|------|---------|----------|
| `isIdle` | Bool | PlayerIdleState | Đứng yên |
| `isRunning` | Bool | PlayerRunState + PlayerAttackState | Chạy / Tắt khi vào Attack |
| `isJumping` | Bool | PlayerJumpState | Nhảy |
| `isAttacking` | Bool | PlayerAttackState | Tấn công thường |
| `isRunningAttack` | Bool | PlayerAttackState | Tấn công khi chạy |
| `isKicking` | **Trigger** | PlayerKickState | Đá |
| `isHurt` | **Trigger** | PlayerHurtState | Bị thương |
| `isGrounded` | Bool | Player.HandleAnimation() | Đang đứng trên đất |
| `yVelocity` | Float | Player.HandleAnimation() | Velocity Y — điều khiển blend nhảy/rơi |

**Animation Events cần có trên Player clips:**

| Clip | Animation Event | Gọi method trên | Mục đích |
|------|----------------|-----------------|----------|
| isAttacking | `AnimationActionTrigger` | WeaponAnimationToWeapon | Gây damage frame đánh chạm |
| isAttacking | `AnimationFinishTrigger` | WeaponAnimationToWeapon | Báo animation xong |
| isRunningAttack | `AnimationActionTrigger` | WeaponAnimationToWeapon | Gây damage frame đánh chạm |
| isRunningAttack | `AnimationFinishTrigger` | WeaponAnimationToWeapon | Báo animation xong |
| isKicking | `AnimationFinishTrigger` | WeaponAnimationToWeapon | Báo animation xong |
| isHurt | `AnimationFinishTrigger` | WeaponAnimationToWeapon | Báo animation xong |

### Enemy Animator

| Parameter | Type | Set bởi | Mục đích |
|-----------|------|---------|----------|
| `isIdle` | Bool | IdleState | Đứng yên |
| `isRunning` | Bool | MoveState | Di chuyển |
| `isPlayerDetected` | Bool | PlayerDetectedState | Đã thấy player |
| `isLookForPlayer` | Bool | LookForPlayerState | Đang tìm player |
| `isMeleeAttacking` | Bool | MeleeAttackState | Đang tấn công cận chiến |
| `isCharge` | Bool | ChargeState | Đang lao tới player |
| `isHurt` | Bool | HurtState | Bị thương |
| `isDeath` | Bool | DeadState | Chết |
| `yVelocity` | Float | Enemy.Update() | Velocity Y |

**Animation Events cần có trên Enemy clips:**

| Clip | Animation Event | Gọi method trên | Mục đích |
|------|----------------|-----------------|----------|
| isMeleeAttacking | `TriggerAttack` | AnimationToStateMachine | Gây damage frame đánh |
| isMeleeAttacking | `FinishAttack` | AnimationToStateMachine | Báo animation xong |

---

## ⚠️ Bảng so sánh Animation Event — Player vs Enemy

| | Player Attack | Enemy Attack |
|:---|:---|:---|
| **Script gắn trên GO** | `WeaponAnimationToWeapon.cs` | `AnimationToStateMachine.cs` |
| **Event gây damage** | `AnimationActionTrigger` | `TriggerAttack` |
| **Event báo xong** | `AnimationFinishTrigger` | `FinishAttack` |
| **Cách gây damage** | Qua AggressiveWeapon.CheckMeleeAttack() (hitbox trigger) | Qua MeleeAttackState.TriggerAttack() (OverlapCircle) |
| **❌ SAI nếu nhầm** | Dùng `TriggerAttack` → gọi AnimationToStateMachine (Enemy) → NULL | Dùng `AnimationActionTrigger` → gọi WeaponAnimationToWeapon (Player) → không effect |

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

## 🚧 TODO / Chưa hoàn thiện

| Ưu tiên | File/Tính năng | Việc cần làm |
|---------|----------------|--------------| 
| 🔴 Cao | `PlayerDeathState.cs` | Implement logic chết: trigger `isDeath` animation, disable input, hiện Game Over UI |
| ✅ Đã xong | Player Attack Animation | Animation Event `AnimationActionTrigger` + `AnimationFinishTrigger` đã được thêm đúng |
| 🟡 Trung | `RangedAttackState.cs` | Implement logic bắn projectile + tích hợp D_RangedAttackState data |
| 🟡 Trung | `GameManager.cs` | Implement: quản lý scene, điểm số, game state (Playing/Paused/GameOver) |
| 🟡 Trung | `Weapon.cs` | Fix typo: `AnimationTurnOnFlipTigger` → `AnimationTurnOnFlipTrigger` |
| 🟡 Trung | `Combat.cs` | Phân biệt Player Combat vs Enemy Combat rõ hơn (hiện tại check PlayerHealth singleton) |
| 🟡 Trung | Enemy Hurt/Dead | Succubus_HurtState và Succubus_DeadState chưa có logic chuyển state (trống) |
| 🟢 Thấp | `Enemy2.cs` | Implement enemy thứ 2 |
| 🟢 Thấp | `PlayerCollision.cs` | Thêm coin counter, UI hiển thị số coin |
| 🟢 Thấp | `StateMachine.cs` | Tích hợp Stat Modifier System vào PlayerStats/Enemy |

---

## 📐 Setup Unity Inspector (Checklist đầy đủ)

### Player GameObject
- [ ] `Player.cs` — assign runSpeed, jumpForce, jumpCutMultiplier, gravity values
- [ ] `PlayerInputHandler.cs` — assign `Joystick` reference
- [ ] `PlayerHealth.cs` — assign maxHealthHP, maxHealthMP, playerStats, damepopup prefab
- [ ] `PlayerInput` component — setup Input Action Asset
- [ ] `Rigidbody2D` — Gravity Scale: 1, Freeze Rotation Z, dùng `linearVelocity`
- [ ] `CapsuleCollider2D` — collider chính của nhân vật
- [ ] `BoxCollider2D` — movement collider
- [ ] `Animator` — assign Animator Controller
- [ ] `WeaponAnimationToWeapon.cs` — gắn ở đây (tự tìm Weapon trong children kể cả inactive)

### Player > Core (child GO — tên đặt: "Core")
- [ ] `Core.cs`
- [ ] `Movement.cs`
- [ ] `CollisionSenses.cs` — assign tất cả transform check points + groundCheckRadius + wallCheckDistance + whatIsGround layer
- [ ] `Combat.cs`

### Player > Core > Check Transforms (child GOs)
- [ ] `GroundCheck` — đặt ở chân nhân vật
- [ ] `WallCheck` — đặt ở trước mặt nhân vật
- [ ] `LedgeCheckHorizontal` — đặt ở sát mép ngang
- [ ] `LedgeCheckVertical` — đặt ở sát mép dọc
- [ ] `CeilingCheck` — đặt ở đầu nhân vật

### Player > Weapon (child GO — tên đặt: "Weapon")
- [ ] `AggressiveWeapon.cs` — assign `SO_AggressiveWeaponData` vào field `weaponData`

### Player > Weapon > Hitbox (child GO — tên đặt: "Hitbox")
- [ ] `Collider2D` — set `IsTrigger = true`, điều chỉnh size hit range
- [ ] `WeaponHitboxToWeapon.cs`
- [ ] Layer: phải được thiết lập để trigger với enemy layer

### UI Canvas
- [ ] `PlayerStats.cs` — assign fillBarHP, fillBarMP, valueTextHP, valueTextMP

### Enemy GameObject (ví dụ: Succubus)
- [ ] `Succubus.cs` (hoặc subclass enemy tương ứng) — assign tất cả D_ data + meleeAttackPosition
- [ ] `AnimationToStateMachine.cs`
- [ ] `Animator` — assign Animator Controller
- [ ] `CapsuleCollider2D`
- [ ] `Rigidbody2D`
- [ ] Assign: `wallCheck`, `ledgeCheck`, `playerCheck`, `groundCheck` transforms
- [ ] Assign: `enemyData` (D_Enemy ScriptableObject)

### Enemy > Core (child GO — tên đặt: "Core")
- [ ] `Core.cs`
- [ ] `Movement.cs`
- [ ] `CollisionSenses.cs` — assign check points + whatIsGround layer
- [ ] `Combat.cs` — **BẮT BUỘC** nếu muốn enemy nhận damage/knockback từ Player
