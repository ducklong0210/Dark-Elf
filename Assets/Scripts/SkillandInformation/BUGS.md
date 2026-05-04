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

## ✅ TODO

| Item | Ưu tiên |
|------|---------|
| PlayerDeathState — implement chết | 🔴 Cao |
| RangedAttackState — bắn projectile | 🟡 Trung |
| GameManager — quản lý game state | 🟡 Trung |
| Enemy2 — enemy thứ 2 | 🟢 Thấp |
