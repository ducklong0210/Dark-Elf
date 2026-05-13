# Hướng Dẫn Setup Dark-Elf - Nhanh Gọn

## Yêu Cầu
- Git: https://git-scm.com/download/
- Unity Hub: https://unity.com/download
- RAM: 8GB trở lên
- Ổ cứng: 20GB trống

---

## Tải & Setup (5 bước)

### 1. Cài Git
Tải & cài Git từ https://git-scm.com/download/

### 2. Clone Dự Án
Mở PowerShell/Terminal, chạy:
```bash
git clone https://github.com/ducklong0210/Dark-Elf.git
cd Dark-Elf
```

### 3. Cài Unity Đúng Phiên Bản
- Mở Unity Hub
- Mở folder `Dark-Elf`
- Unity Hub tự động gợi ý phiên bản cần cài
- Cài và chờ hoàn tất (15-30 phút)

### 4. Mở Dự Án
- Unity Hub → Projects → Chọn Dark-Elf
- Chờ Unity import assets (~5-15 phút)

### 5. Chạy
Click nút Play (▶) để chạy game trong editor

---

## Cách Chạy

### Trong Unity Editor
- Click nút Play ▶ (hoặc Ctrl+P)
- Game sẽ hiển thị trong Game View
- Click Play lại để dừng

### Build Thành File Chạy
- File > Build and Run
- Chọn "PC, Mac & Linux Standalone"
- Chọn vị trí lưu & chờ xong

---

## Vấn đề Thường Gặp

Không thấy các nút UI?
- Xóa thư mục `Library/` > Mở lại dự án

Lỗi "Incompatible project"?
- Kiểm tra phiên bản Unity khớp với ProjectSettings/ProjectVersion.txt

Dự án chạy chậm?
- Đó là vì đang chạy trong Editor (chậm)
- Build ra file chạy sẽ nhanh hơn

---

