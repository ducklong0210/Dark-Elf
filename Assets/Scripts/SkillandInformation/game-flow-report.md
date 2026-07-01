# 🎮 Báo Cáo Trình Tự & Luồng Chức Năng Game Dark-Elf

Tài liệu này mô tả chi tiết trình tự vận hành của dự án **Dark-Elf** từ lúc khởi động màn hình tải game (Loading Game) cho đến các tương tác trong Gameplay, bao gồm lưu trữ dữ liệu (Data Persistence), máy trạng thái (FSM) của nhân vật và kẻ địch.

---

## 📌 Tóm Tắt Luồng Vận Hành Tổng Quan

```mermaid
graph TD
    A[Khởi động / Màn Loading] -->|100% + Nạp RAM| B(Menu Chính - MenuNew)
    B -->|Tiếp Tục Game| C[Tải Màn chơi Lưu trữ]
    B -->|Bắt Đầu Mới| D[Chạy Intro / Cốt Truyện]
    D -->|Hoàn Thành / Skip| E[Khởi Tạo Dữ Liệu Mới]
    E -->|Tải Màn Main| F[Gameplay Loop]
    C -->|Tải Màn| F
```

---

## 1. Màn Hình Khởi Động & Tải Tài Nguyên (Loading Scene)
*Quản lý bởi file:* [LoadingApp.cs](file:///Users/nguyenduclong/Documents/GitHub/Dark-Elf/Assets/Scripts/Scene/LoadingApp.cs)

Khi cảnh Loading được load lên, quá trình tải dữ liệu diễn ra hoàn toàn không đồng bộ (Async) để tránh hiện tượng nghẽn luồng chính:

### Bước 1.1: Khởi động quá trình tải (`Start`)
- Gọi Coroutine `LoadSceneWithResourcesRoutine(sceneName)` với Scene đích mặc định là `"MenuNew"`.

### Bước 1.2: Nạp dữ liệu ngầm vào bộ đệm RAM (`PreloadResourcesRoutine`)
- **Tải dữ liệu Save của người chơi**: Gọi qua `SaveManager.instance` để nạp file `PlayerSaveData.dat` nằm trong ổ cứng (`Application.persistentDataPath`).
- **Kích hoạt trước các Shop Manager**: Tự động tạo và đính kèm các Component quản lý Shop để nạp trước cấu hình JSON lên RAM:
  - `DiamondShopManager`
  - `GoldShopManager`
  - `WeaponShopManager`
- **Tải trước tài nguyên hình ảnh (Preload Sprites)**: Sử dụng `Resources.LoadAsync` để nạp trước toàn bộ ảnh gói sản phẩm Shop (ví dụ: `diamond_pack_small`, `gold_pack_large`...) giúp người chơi mở Shop lần đầu trong game không bị giật/khựng hình (stutter).

### Bước 1.3: Cập nhật giao diện thanh tiến trình (UI Update)
- Sử dụng thời gian tải tối thiểu (`loadingTime = 3f`) kết hợp với trạng thái tải thực tế.
- Nếu tài nguyên chưa nạp xong nhưng thời gian đã hết, thanh tiến độ sẽ được giữ ở mức **99%**.
- Cập nhật liên tục `fillAmount` của thanh Loading và Text hiển thị phần trăm (từ `0%` đến `100%`).

### Bước 1.4: Chuyển Cảnh
- Khi tiến trình đạt `100%`, hệ thống chờ thêm `0.2s` rồi gọi `SceneManager.LoadScene("MenuNew")`.

---

## 2. Màn Hình Menu Chính (Main Menu)
*Quản lý bởi file:* [UIManager.cs](file:///Users/nguyenduclong/Documents/GitHub/Dark-Elf/Assets/Scripts/UI/UIManager.cs)

Sau khi chuyển cảnh thành công vào `"MenuNew"`, giao diện Menu chính được khởi tạo:

### Bước 2.1: Đồng bộ dữ liệu hiển thị (`Start` & `Update`)
- Kiểm tra xem người chơi đã có file save cũ hay chưa bằng cách kiểm tra biến `currentPlayerData.currentHP` trong [SaveManager.cs](file:///Users/nguyenduclong/Documents/GitHub/Dark-Elf/Assets/Scripts/DataPersistence/SaveManager.cs).
- **Nút Continue (Chơi Tiếp)**: 
  - Nếu `currentHP > 0` (đã chơi và nhân vật chưa chết): Hiển thị nút **Continue**.
  - Nếu không có dữ liệu save hoặc nhân vật đã chết (`currentHP <= 0`): Ẩn nút **Continue** đi.
- **Tiền tệ**: Lấy thông tin `coins` và `diamons` từ dữ liệu save đang lưu trên RAM hiển thị lên góc giao diện.

### Bước 2.2: Các tương tác nút bấm của người chơi
- **Launch (`OnClickLaunch`)**: Tải màn giới thiệu game (`"Launch"`).
- **Continue (`OnClickContinue`)**: 
  - Gọi `SaveManager.instance.LoadPlayerData()`.
  - Thực hiện đọc trực tiếp file save và chuyển người chơi vào màn chơi tương ứng thông qua Build Index lưu trữ (`currentPlayerData.level`).
- **Quit (`OnClickQuit`)**: Đóng ứng dụng game (`Application.Quit()`).

---

## 3. Màn Giới Thiệu Cốt Truyện (Intro Scene)
*Quản lý bởi file:* [IntroManager.cs](file:///Users/nguyenduclong/Documents/GitHub/Dark-Elf/Assets/Scripts/Manager/IntroManager.cs)

Được kích hoạt khi người chơi chọn chơi mới hoặc kích hoạt cốt truyện:

### Bước 3.1: Hiệu ứng chữ chạy (Typing Effect)
- Toàn bộ text giới thiệu cốt truyện bị ẩn lúc ban đầu.
- Một Coroutine `PlayIntroSequence()` được bắt đầu để hiển thị từng câu thoại.
- Với mỗi câu thoại, thuộc tính `maxVisibleCharacters` của TextMeshPro sẽ tăng dần theo thời gian (`typingSpeed = 0.04f`) để tạo hiệu ứng chữ chạy.
- Sau khi chạy xong một câu thoại, hệ thống tạm dừng `delayBetweenTexts = 0.8f` trước khi ẩn/chuyển sang câu tiếp theo.

### Bước 3.2: Tính năng Bỏ Qua (Skip Intro)
- Nút **Skip** luôn hiển thị trong quá trình chạy chữ.
- Khi click Skip (`OnClickSkip`):
  - Dừng Coroutine đang gõ chữ.
  - Kích hoạt hiển thị đầy đủ (full text) tất cả các câu thoại cùng một lúc.
  - Gọi hàm kết thúc intro `OnIntroComplete()`.

### Bước 3.3: Lựa chọn tiếp theo sau khi kết thúc Intro
- Nút **Start Menu** (tải trực tiếp màn chơi `"MapMain"`) và nút **New Game** được kích hoạt.
- **Bấm New Game (`OnClickNewGame`)**:
  - Gọi `SaveManager.instance.CreateNewPlayer()`.
  - Thiết lập các chỉ số cơ bản cho nhân vật mới:
    - Máu tối đa (`hpMaxBase`): `120`
    - Mana tối đa (`mpMaxBase`): `120`
    - Sát thương cơ bản (`damageBase`): `20`
    - Tiền khởi đầu: `20 Coins`, `10 Diamonds`
    - Tọa độ hồi sinh khởi đầu: `x: -42, y: 3, z: 0`
  - Ghi đè file save mới xuống ổ cứng qua `SavePlayerData()`.
  - Chuyển cảnh vào màn chơi `"MapMain"`.

---

## 4. Quản Lý Trạng Thế Cảnh Chơi & Chuyển Cảnh (Gameplay Phase)
*Quản lý bởi file:* [GameManager.cs](file:///Users/nguyenduclong/Documents/GitHub/Dark-Elf/Assets/Scripts/Manager/GameManager.cs) và [LevelManager.cs](file:///Users/nguyenduclong/Documents/GitHub/Dark-Elf/Assets/Scripts/Manager/LevelManager.cs)

### Bước 4.1: Khởi tạo Scene mới (`OnSceneLoaded`)
- `GameManager` (Singleton) bắt sự kiện chuyển Scene để quản lý giao diện UI:
  - Nếu là các màn hình Menu (`Menu`, `MenuNew`, `Launch`), toàn bộ các UI Gameplay bên trong GameManager sẽ được tắt đi để tránh xung đột giao diện.
  - Nếu là màn chơi Gameplay, tự động kích hoạt các UI điều khiển, thanh máu, mana, tiền tệ. Đồng thời ẩn các UI tạm như Pause Menu, Game Over, Information Menu.

### Bước 4.2: Tạm Dừng & Tiếp Tục Game (Pause / Resume)
- Nhấn nút `Escape` hoặc nút Pause trên UI:
  - Dừng thời gian vật lý trong game (`Time.timeScale = 0`).
  - Tạm dừng phát nhạc nền thông qua `AudioManager.instance.PauseGame()`.
  - Hiển thị menu Pause, ẩn các phím bấm điều khiển nhân vật.
- Nhấn Resume:
  - Khôi phục thời gian vật lý (`Time.timeScale = 1`).
  - Phát lại nhạc nền qua `AudioManager.instance.ResumGame()`.
  - Tắt menu Pause và khôi phục phím điều khiển.

### Bước 4.3: Thoát & Quay Lại Menu Chính (Return to Main Menu)
Khi người chơi bấm quay lại menu chính từ menu tạm dừng:
- **Trường hợp Nhân vật đã chết (HP <= 0)**:
  - Hệ thống nạp lại dữ liệu cũ từ bộ nhớ tạm RAM (`LoadPlayerDataInMemory()`) để ghi đè, tránh việc lưu trạng thái chết của nhân vật vào file Save.
- **Trường hợp Nhân vật còn sống**:
  - Lưu lại trạng thái hiện tại (bao gồm cả vị trí x, y, z trên bản đồ) thông qua `player.SaveDataPlayer()`.
- Hủy đối tượng Player trong màn chơi và gọi `LevelManager.instance.LoadScene("MenuNew")`.

### Bước 4.4: Lưu trữ tự động khi thoát ứng dụng đột ngột (`OnApplicationQuit`)
- Nếu phát hiện người chơi đóng ứng dụng, game tự động kiểm tra xem đối tượng Player còn tồn tại hay không. Nếu có, thực hiện ghi đè toàn bộ dữ liệu vị trí và chỉ số hiện tại vào file save JSON để không làm mất tiến trình của người chơi.

### Bước 4.5: Hiệu ứng chuyển cảnh mượt mà (Fade Transition)
Mỗi lần chuyển cảnh qua `LevelManager`:
1. Bật CanvasGroup chứa hình ảnh đen bao phủ toàn màn hình (`fadeCanvasGroup`).
2. Tăng dần Alpha từ `0` lên `1` trong `0.4` giây (Fade Out).
3. Sử dụng `SceneManager.LoadSceneAsync` để tải ngầm cảnh mới.
4. Chờ cảnh mới tải xong đến `90%`, sau đó kích hoạt hiển thị cảnh mới (`allowSceneActivation = true`).
5. Tìm lại CanvasGroup ở cảnh mới, thực hiện giảm Alpha từ `1` về `0` trong `0.4` giây (Fade In).
6. Tắt CanvasGroup để giải phóng tương tác chuột của người chơi.

---

## 5. Máy Trạng Thái Nhân Vật & Cơ Chế Chiến Đấu (Player States & Combat)
*Quản lý bởi:* [Player.cs](file:///Users/nguyenduclong/Documents/GitHub/Dark-Elf/Assets/Scripts/Player/PlayerFiniteStateMachine/Player.cs), các trạng thái con trong thư mục `SubStates/`, và [Combat.cs](file:///Users/nguyenduclong/Documents/GitHub/Dark-Elf/Assets/Scripts/Core/Component/Combat.cs)

Nhân vật chính hoạt động dựa trên mô hình **Finite State Machine (FSM)** kết hợp với hệ thống **Core Component**.

```mermaid
stateDiagram-v2
    [*] --> IdleState
    IdleState --> RunState : moveInput.x > 0.1
    RunState --> IdleState : moveInput.x < 0.1
    IdleState --> JumpState : jumpPressed && Ground
    RunState --> JumpState : jumpPressed && Ground
    IdleState --> AttackState : attackPressed
    RunState --> AttackState : attackPressed
    IdleState --> KickState : kickPressed
    RunState --> KickState : kickPressed
    
    state CombatFlow {
        AttackState --> HurtState : Nhận sát thương từ Enemy (OnDamaged Event)
        HurtState --> IdleState : Hoàn thành Animation Hurt
        HurtState --> DeathState : Máu về 0
    }
```

### Bước 5.1: Tiếp nhận và xử lý đầu vào (Input)
- [PlayerInputHandler.cs](file:///Users/nguyenduclong/Documents/GitHub/Dark-Elf/Assets/Scripts/PlayerInputHandler/PlayerInputHandler.cs) đọc Joystick và Keyboard để gán các giá trị di chuyển ngang dọc (`moveInput`) hoặc kích hoạt cờ bấm nút (`attackPressed`, `jumpPressed`, `kickPressed`, `dashPressed`).
- Hỗ trợ cơ chế **Coyote Time** (cho phép nhảy thêm một khoảng thời gian ngắn sau khi rơi khỏi mép vực) và **Jump Buffer** (nhận diện lệnh bấm nhảy sớm trước khi chạm đất).

### Bước 5.2: Phân tích luồng trạng thái Tấn công (Attack State Flow)

| Thứ tự | Mô tả luồng chạy chi tiết |
|:---:|---|
| **1** | Cờ `attackPressed` được kích hoạt bởi người chơi. |
| **2** | State Machine chuyển trạng thái hiện tại sang `PlayerAttackState`. |
| **3** | Khởi động đòn đánh (`Enter`): <br>- Gọi vũ khí `weapon.EnterWeapon()` (kích hoạt GameObject vũ khí). <br>- Tắt xoay hướng nhân vật (`SetFlipCheck(false)`). <br>- Nếu đang di chuyển, kích hoạt trạng thái tấn công khi chạy (`isRunningAttack = true`), trượt nhẹ về phía trước với `80%` tốc độ chạy. |
| **4** | Animator kích hoạt phát hoạt ảnh đòn chém (`isAttacking` hoặc `isRunningAttack`). |
| **5** | **Gây Sát Thương**: Khi hoạt ảnh chạm đến frame ra đòn, Animation Event sẽ gọi hàm `AnimationActionTrigger()` trong [WeaponAnimationToWeapon.cs](file:///Users/nguyenduclong/Documents/GitHub/Dark-Elf/Assets/Scripts/Intermediaries/WeaponAnimationToWeapon.cs). <br>- Chuyển tiếp yêu cầu đến `AggressiveWeapon.CheckMeleeAttack()`. <br>- Duyệt qua danh sách kẻ địch đang nằm trong vùng Trigger Collider của Hitbox vũ khí. <br>- Gọi phương thức `Damage()` và `Knockback()` trên Component `Combat` của kẻ địch. |
| **6** | **Kết thúc đòn đánh**: Tại frame cuối cùng của hoạt ảnh chém, Animation Event gọi `AnimationFinishTrigger()`. <br>- Gán cờ `isAbilityDone = true`. <br>- `PlayerAttackState` phát hiện hành động kết thúc, tự động đưa nhân vật về lại trạng thái `Idle` hoặc `Run` tùy thuộc vào đầu vào di chuyển. |

### Bước 5.3: Cơ chế Nhận Sát Thương và Tử Vong (Hurt & Death)
- Khi kẻ địch tấn công trúng Player, phương thức `Combat.Damage()` trên Player sẽ được gọi.
- Phương thức này thực hiện trừ máu trực tiếp qua `PlayerHealth.TakeDamage(damage)`.
- Kích hoạt hiệu ứng tàn ảnh máu (`CFXR`).
- Đồng thời phát đi Sự Kiện `OnDamaged`:
  - Nếu máu nhân vật vẫn lớn hơn 0, State Machine tự động ép nhân vật chuyển sang trạng thái bị thương `PlayerHurtState`. Trạng thái này tạm khóa điều khiển của người chơi cho đến khi hoạt ảnh Hurt kết thúc.
  - Nếu máu bé hơn hoặc bằng 0, nhân vật chuyển sang `PlayerDeathState`, vô hiệu hóa toàn bộ tương tác và kích hoạt Panel Game Over hiển thị màn hình thua cuộc (`ShowOver`).

---

## 6. Luồng Hoạt Động AI Kẻ Địch (Enemy AI Behavior)
*Quản lý bởi các file trong thư mục:* `Enemies/`

Kẻ địch cũng vận hành dựa trên máy trạng thái FSM tương tự như Player, nhưng được dẫn hướng bởi các cảm biến khoảng cách (Raycast/OverlapCircle):

### Bước 6.1: Vòng tuần tra thụ động (Patrol Phase)
- Bắt đầu ở trạng thái di chuyển tuần tra (`MoveState`).
- Kẻ địch đi qua lại trên mặt đất. Các cảm biến [CollisionSenses.cs](file:///Users/nguyenduclong/Documents/GitHub/Dark-Elf/Assets/Scripts/Core/Component/CollisionSenses.cs) liên tục kiểm tra nếu kẻ địch chạm tường (`WallFront`) hoặc đi đến mép vực không có đất (`!LedgeVertical`).
- Khi phát hiện chướng ngại vật hoặc mép vực, AI chuyển sang `IdleState`, chờ một khoảng thời gian ngắn rồi quay đầu di chuyển tiếp theo hướng ngược lại.

### Bước 6.2: Phát hiện và truy đuổi người chơi (Chase Phase)
- Mỗi frame trong `Update()`, AI phát tia kiểm tra khoảng cách người chơi (`CheckPlayerInMinAgroRange` / `CheckPlayerInMaxAgroRange`).
- Nếu Player đi vào phạm vi cảnh giác, AI chuyển trạng thái sang `PlayerDetectedState`.
- Từ đây, nếu khoảng cách xa, AI sẽ chuyển sang `ChargeState` để tăng tốc lao nhanh trực tiếp về phía người chơi.

### Bước 6.3: Tấn công người chơi (Attack Phase)
- Khi Player đi vào tầm đánh cực cận (`CheckPlayerInCloseRangeAction`), AI chuyển trạng thái sang `MeleeAttackState`.
- Hoạt ảnh tấn công của kẻ địch được phát.
- Hoạt ảnh kích hoạt Animation Event `TriggerAttack()` trong [AnimationToStateMachine.cs](file:///Users/nguyenduclong/Documents/GitHub/Dark-Elf/Assets/Scripts/Intermediaries/AnimationToStateMachine.cs).
- Thực hiện quét một vòng tròn ảo (`Physics2D.OverlapCircleAll`) tại vị trí ra đòn của kẻ địch.
- Nếu phát hiện Player nằm trong vùng quét:
  - Gọi component `Combat` trên Player để gây sát thương và đẩy lùi (Knockback) Player.
- Khi hoạt ảnh kết thúc, Animation Event gọi `FinishAttack()` để đưa kẻ địch trở lại trạng thái truy đuổi hoặc tuần tra tùy thuộc vào vị trí hiện tại của Player.
