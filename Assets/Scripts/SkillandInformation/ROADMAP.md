# 🗺️ Lộ Trình Ôn Tập Kiến Thức & Chuẩn Bị Phỏng Vấn Unity Developer Intern

Tài liệu này tích hợp lộ trình ôn luyện dựa trên thực tế dự án **Dark-Elf** và bộ câu hỏi phỏng vấn vị trí **Unity Developer Intern** phổ biến tại các công ty game hiện nay. 

---

## Part 1: Lộ Trình Ôn Tập Thực Tế (Dựa trên dự án Dark-Elf)

## 📅 Tuần 1: Làm Chủ Kiến Trúc Máy Trạng Thái (Finite State Machine - FSM)
*Trọng tâm: Nắm vững cách quản lý hành động nhân vật một cách chuyên nghiệp, tránh viết code "mỳ tôm" (spaghetti code) với quá nhiều câu lệnh `if-else` lồng nhau.*

### 1. Lý thuyết cần nắm vững
- **FSM là gì?** Tại sao nó lại là "tiêu chuẩn vàng" để viết logic di chuyển/chiến đấu cho Player và Enemy trong game 2D/3D?
- **Sự khác biệt giữa MonoBehaviour State và C# State thuần:** 
  - Tại sao các State (`PlayerState`, `EnemyState`) trong dự án này lại không kế thừa `MonoBehaviour`? (Để tối ưu bộ nhớ, dễ tái sử dụng và quản lý vòng đời chặt chẽ).
- **Vòng đời của một State:** Hiểu rõ khi nào hàm `Enter()`, `Update()`, `FixedUpdate()`, và `Exit()` chạy và nhiệm vụ của từng hàm.

### 2. Tư duy & Cách ôn tập thực hành
- **Vẽ Sơ đồ Chuyển Trạng thái (State Diagram):**
  - Hãy tự vẽ lại sơ đồ chuyển trạng thái của Player (từ `Idle` -> `Run` -> `Jump` -> `Attack` -> `Hurt` -> `Death`).
  - Phân tích: Điều kiện nào kích hoạt chuyển trạng thái? (Ví dụ: phím bấm `JumpPressed` kết hợp cờ cảm biến `Ground` để chuyển sang `JumpState`).
- **Bài tập tự luyện:**
  - Hãy thử đọc cách thiết kế trạng thái `PlayerJumpState.cs` và giải thích tại sao lực nhảy giảm dần khi ta thả nút nhảy sớm (Variable Jump Height).
  - Tìm hiểu lý do tại sao đòn tấn công cận chiến lại cần cờ `isAbilityDone` và cách nó kết hợp với Animator Event để tránh việc người chơi bị kẹt trạng thái.

---

## 📅 Tuần 2: Tư Duy Chia Tách Thành Phần (Component-Based) & Hệ Thống Core
*Trọng tâm: Hiểu cách tổ chức code theo nguyên lý đơn nhiệm (Single Responsibility Principle) để dễ mở rộng, bảo trì và hạn chế lỗi chồng chéo.*

### 1. Lý thuyết cần nắm vững
- **Khái niệm "Composition over Inheritance" (Ưu tiên kết hợp hơn thừa kế):**
  - Tại sao lại tạo một Object con mang tên `Core` thay vì viết toàn bộ code di chuyển, cảm biến, máu vào `Player.cs` hoặc `Enemy.cs`?
- **Các thành phần của Core:**
  - **`Movement`**: Quản lý Rigidbody2D.
  - **`CollisionSenses`**: Phát hiện va chạm bằng tia Raycast hoặc quét vòng tròn Overlap.
  - **`Combat`**: Nhận sát thương và chịu lực đẩy lùi.
- **Lập trình hướng giao diện (Interfaces):**
  - Ý nghĩa của `IDamageable` và `IKnockbackable`. Tại sao khi tấn công chỉ cần gọi `damageable.Damage()` mà không cần biết đối tượng là Player hay quái nào?

### 2. Tư duy & Cách ôn tập thực hành
- **Phân tích luồng truyền tin (Communication Flow):**
  - Đi theo luồng của đòn đánh: Vũ khí của Player (`AggressiveWeapon`) va chạm với Enemy -> Tìm thành phần `Combat` trên `Core` con của Enemy -> Gọi `Damage()` -> Gây sát thương lên quái.
  - Giải thích tại sao lỗi tìm kiếm component ngược lên cha (`GetComponentInParent`) ở bản cũ lại khiến quái không nhận sát thương (do `Combat` nằm trên Core con, chứ không phải quái cha).
- **Bài tập tự luyện:**
  - Viết sơ đồ liên kết giữa: `Player` -> `Core` -> `CollisionSenses` -> Phản hồi lại trạng thái `PlayerState`.

---

## 📅 Tuần 3: Làm Chủ Sự Kiện & Đồng Bộ Hoạt Ảnh (Animation & Bridge Events)
*Trọng tâm: Giải quyết vấn đề đồng bộ hóa giữa hình ảnh (Animation) và mã nguồn C# một cách mượt mà nhất.*

### 1. Lý thuyết cần nắm vững
- **Animation Events là gì?** Cách Unity gọi một hàm C# từ một mốc thời gian cụ thể trên dòng hoạt ảnh (Timeline).
- **Lớp cầu nối (Intermediary/Bridge Pattern):**
  - Tại sao cần các file trung gian như `WeaponAnimationToWeapon.cs` hay `AnimationToStateMachine.cs`? (Để tránh việc Animator gọi trực tiếp vào các script chính gây lỗi khi tắt mở GameObject).

### 2. Tư duy & Cách ôn tập thực hành
- **Sự khác biệt quan trọng (Player vs Enemy Events):**
  - Ghi nhớ sự khác biệt giữa các tên Event: Player dùng `AnimationActionTrigger` / `AnimationFinishTrigger`, còn Enemy dùng `TriggerAttack` / `FinishAttack`.
  - Phân tích lỗi: Chuyện gì xảy ra nếu bạn thiết lập nhầm tên event của Player cho Enemy? (Ngoại lệ `NullReferenceException` sẽ xuất hiện).
- **Bài tập tự luyện:**
  - Mở một clip hoạt ảnh tấn công của Player trong Unity, chỉ ra vị trí đặt Event gây sát thương và Event kết thúc đòn đánh.

---

## 📅 Tuần 4: Tư Duy Vật Lý Game & Xử Lý Dữ Liệu Bền Vững (Physics & Data Persistence)
*Trọng tâm: Giải quyết các lỗi vật lý phức tạp (lò xo, xuyên tường) và thiết kế hệ thống Save/Load không bị crash.*

### 1. Lý thuyết cần nắm vững
- **Cơ chế hoạt động của Rigidbody2D:**
  - Phân biệt việc gán trực tiếp vận tốc (`rb.linearVelocity = ...`) và tác dụng lực (`AddForce`).
  - Khi nào dùng trực tiếp vận tốc? (Khi muốn độ cao, tốc độ cố định 100% như lò xo nảy, cổng dịch chuyển). Khi nào dùng lực? (Khi muốn mô phỏng gia tốc vật lý tự nhiên).
- **Lỗi xuyên thấu (Depenetration) trong Unity:**
  - Cơ chế tự đẩy nhau của Unity khi hai Collider rắn đè lên nhau.
- **Lưu trữ dữ liệu bằng JSON:**
  - Cách `JsonUtility.FromJson` hoạt động. Cách tránh lỗi `NullReferenceException` khi bắt đầu game lần đầu tiên (nạp sẵn giá trị mặc định cho dữ liệu).

### 2. Tư duy & Cách ôn tập thực hành
- **Phân tích ca sửa lỗi Lò xo nảy (JumpPad):**
  - Tại sao việc gán trực tiếp `linearVelocity` trục Y và tắt tạm thời Collider rắn của lò xo lại sửa được lỗi "thi thoảng nhảy cao gấp đôi"?
  - Trả lời: Vì nó triệt tiêu hoàn toàn hiện tượng **cộng dồn lực** khi va chạm nhiều lần và hiện tượng **đẩy xuyên thấu** khi animation lò xo co giãn lấn vào collider của nhân vật.
- **Phân tích ca sửa lỗi Menu chính:**
  - Tại sao việc mua đồ ở Menu cần thao tác trực tiếp trên dữ liệu `SaveManager` thay vì gọi qua thực thể `Player`? (Vì ngoài Menu không có nhân vật Player nào được tạo ra cả).
- **Bài tập tự luyện:**
  - Thực hành tạo mới một file dữ liệu lưu trữ, bổ sung một trường dữ liệu mới (ví dụ: `currentLevelName`) và viết code lưu/load trường này.

---

## Part 2: Lộ Trình Ôn Luyện Phỏng Vấn Unity Developer Intern

Để vượt qua vòng phỏng vấn Intern tại các công ty phát triển game, bạn cần chuẩn bị kỹ càng 4 khối kiến thức nền tảng sau:

### 🏢 Khối 1: Kiến thức Core Engine Unity (Lý thuyết & Cơ chế)
Nhà tuyển dụng muốn biết bạn hiểu công cụ mình đang sử dụng sâu đến mức nào.

1.  **Vòng đời của Script (Execution Order of Event Functions):**
    *   *Câu hỏi phổ biến:* Phân biệt `Awake()`, `Start()`, `Update()`, `FixedUpdate()`, `LateUpdate()`.
    *   *Kiến thức cốt lõi:* 
        *   `Awake` chạy khi script instance được load, dùng để khởi tạo biến nội bộ/liên kết component cùng GameObject.
        *   `Start` chạy trước frame đầu tiên của Update, dùng để liên kết với các GameObject khác.
        *   `Update` chạy mỗi frame (không cố định thời gian, phụ thuộc FPS).
        *   `FixedUpdate` chạy theo chu kỳ vật lý cố định (mặc định 0.02s), dùng cho Rigidbody.
        *   `LateUpdate` chạy sau khi tất cả hàm Update đã hoàn thành, thường dùng để di chuyển Camera bám theo Player.
2.  **Hệ thống Vật lý (Physics):**
    *   *Câu hỏi phổ biến:* Phân biệt `OnTriggerEnter2D` và `OnCollisionEnter2D`. Khi nào dùng Raycast?
    *   *Kiến thức cốt lõi:* `Collision` có phản lực đẩy vật thể rắn ra ngoài. `Trigger` chỉ phát hiện đi qua vùng mà không có lực cản.
3.  **Prefabs:**
    *   *Câu hỏi phổ biến:* Prefab là gì và tại sao cần dùng chúng?
    *   *Kiến thức cốt lõi:* Prefab là một khuôn mẫu cấu hình sẵn của GameObject, cho phép nhân bản và đồng bộ hóa hàng loạt thay đổi trong toàn bộ dự án.

---

### 💻 Khối 2: Lập trình C# & Hướng đối tượng (C# OOP & Scripting)
C# là ngôn ngữ chính trong Unity. Kiến thức lập trình vững vàng là điều kiện tiên quyết.

1.  **4 tính chất của OOP trong Game:**
    *   *Encapsulation (Đóng gói):* Dùng `private` / `public` / `protected` (Ví dụ: `CurrentState` trong FSM chỉ được đổi qua hàm `ChangeState()`).
    *   *Inheritance (Kế thừa):* Các lớp `PlayerRunState`, `PlayerJumpState` kế thừa từ `PlayerState`.
    *   *Polymorphism (Đa hình):* Các State ghi đè (`override`) hàm `Update()` và `FixedUpdate()` của lớp cha.
    *   *Abstraction (Trừu tượng):* Sử dụng Interface `IDamageable` để vũ khí gây damage lên bất cứ đối tượng nào mà không cần biết cụ thể đối tượng đó là gì.
2.  **Cấu trúc dữ liệu (Collections):**
    *   *Câu hỏi phổ biến:* Phân biệt `List`, `Array`, `Dictionary`. Khi nào nên dùng?
    *   *Kiến thức cốt lõi:* Array có kích thước cố định, truy xuất nhanh. List có kích thước động, dễ thêm xóa. Dictionary dùng cặp Key-Value để tra cứu cực nhanh với độ phức tạp $O(1)$.
3.  **Coroutines:**
    *   *Câu hỏi phổ biến:* Coroutine là gì? Nó có chạy đa luồng (Multi-threading) không?
    *   *Kiến thức cốt lõi:* Coroutine chạy trên **đơn luồng (Single-thread)** của Unity. Nó cho phép tạm dừng thực thi hoạt động (`yield return`) và tiếp tục chạy ở các frame tiếp theo, rất thích hợp làm hiệu ứng mờ dần (Fade) hoặc trì hoãn thời gian.

---

### ⚡ Khối 3: Tư duy tối ưu hóa & Giải quyết vấn đề (Optimization & Debugging)
Nhà tuyển dụng đánh giá cao tư duy tối ưu hóa hiệu năng, đặc biệt cho các game di động.

1.  **Tránh Garbage Collector (GC Alloc) & Tránh các hàm đắt đỏ:**
    *   *Câu hỏi phổ biến:* Tại sao không nên dùng `GameObject.Find()` hoặc `GetComponent()` trong hàm `Update()`?
    *   *Kiến thức cốt lõi:* Các hàm này thực hiện tìm kiếm đệ quy toàn bộ phân cảnh hoặc mảng component, gây tốn tài nguyên và sụt giảm FPS nghiêm trọng. Luôn thực hiện cache các biến này ở `Awake()` hoặc `Start()`.
2.  **Object Pooling (Bể chứa đối tượng):**
    *   *Câu hỏi phổ biến:* Làm thế nào để tối ưu hiệu năng khi sinh ra (Instantiate) và hủy (Destroy) đạn liên tục?
    *   *Kiến thức cốt lõi:* Sử dụng Object Pooling để tái sử dụng đạn (bật/tắt Active) thay vì Instantiate/Destroy liên tục gây rác bộ nhớ (GC).
3.  **Kỹ năng Debug:**
    *   Biết cách sử dụng công cụ Profiler của Unity để kiểm tra xem CPU, GPU hoặc Bộ nhớ đang bị nghẽn ở đâu.

---

### 🗣️ Khối 4: Thuyết trình Dự án & Kỹ năng thể hiện (Showcase dự án Dark-Elf)
Khi phỏng vấn, hãy chủ động giới thiệu dự án **Dark-Elf** bằng cách sử dụng các thuật ngữ chuyên môn:

1.  **Khoe Kiến trúc chuyên nghiệp (FSM & Core Component):**
    *   *"Dự án Dark-Elf của em được tổ chức dựa trên mô hình Máy trạng thái (FSM) hướng đối tượng thuần C# để phân tách các hành vi của nhân vật và AI quái vật. Kết hợp với hệ thống Core Components để đóng gói riêng biệt các chức năng Di chuyển (Movement), Va chạm (CollisionSenses) và Chiến đấu (Combat) giúp tăng tính mở rộng (Loose Coupling) và dễ dàng debug."*
2.  **Kể về thử thách kỹ thuật và giải pháp (Problem Solving Showcase):**
    *   *"Thử thách khó khăn nhất em gặp phải là lỗi nhân vật thỉnh thoảng bật nảy quá cao khi va chạm ngang hoặc rơi xuống JumpPad. Em đã phân tích và tìm ra nguyên nhân là do lỗi Depenetration (xung đột xuyên thấu) của Unity và sự cộng dồn xung lực từ hàm AddForce. Giải pháp của em là chuyển sang gán trực tiếp vận tốc trục Y của Rigidbody (`linearVelocity`) và tắt tạm thời Collider rắn của lò xo trong 0.5 giây đầu nảy. Kết quả là cơ chế bật nhảy hoạt động ổn định 100%."*
3.  **Hệ thống dữ liệu tĩnh:**
    *   *"Em sử dụng ScriptableObjects để lưu trữ các chỉ số vũ khí và chỉ số quái vật nhằm giảm dung lượng bộ nhớ và giúp dễ dàng cân bằng game trực tiếp từ Editor."*
