# HƯỚNG DẪN THIẾT KẾ & VẼ NHÂN VẬT

Tài liệu này lưu trữ quy chuẩn thiết kế nhân vật chính (Player) bao gồm bản Nam và Nữ để đảm bảo tính đồng nhất về hình ảnh và hoạt ảnh trong suốt quá trình phát triển game.

---

## 1. Hình Tượng Gốc (Character Concept)

Nhân vật được thiết kế dựa trên hình tượng Nho Sĩ và Khuê Các truyền thống của Đại Việt.
- **Đặc điểm chung**: Tay luôn lồng vào nhau, giấu hoàn toàn trong ống tay áo rộng và để trước bụng/eo. Trang phục truyền thống (Áo tấc, Khăn vấn/Mũ Nho sĩ). KHÔNG mang vũ khí hay túi xách rườm rà.
- **Nam (Nho Sĩ)**: Hơi mập, có chiếc **bụng bự** đặc trưng tạo nét hài hước, bệ vệ.
- **Nữ (Khuê Các)**: Thanh thoát, duyên dáng, thân hình thon gọn thanh lịch.

---

## 2. Quy Chuẩn Animation & Tối Ưu Game NRO

Toàn bộ Sprite được thiết kế theo phong cách **2D Pixel Art**. Để tối ưu dung lượng và đạt độ mượt mà tối đa, áp dụng quy tắc sau:

### A. Hành Động Đứng Yên (Idle) - Chỉ cần 1 Frame
Tuyệt đối không vẽ 4 frame cho tư thế Idle. Chỉ cần vẽ **ĐÚNG 1 FRAME TĨNH** đẹp và sắc nét nhất. 
Hiệu ứng "nhịp thở / nhún gối" sẽ được lập trình trong Unity (dùng Code điều chỉnh Scale Y - cơ chế Squash & Stretch) để tạo cảm giác nhún bụng mượt mà ở 60 FPS mà không làm vỡ hình dáng.

### B. Hành Động Di Chuyển (Walk) - Bắt buộc 4 Frames
Di chuyển yêu cầu đổi bước chân và thay đổi trọng tâm, nên bắt buộc phải vẽ Spritesheet 4 Frames nằm ngang (Bước trái - Chạm đất chụm chân - Bước phải - Chạm đất chụm chân).

---

## 3. Bộ AI Prompt Dành Cho Họa Sĩ (Midjourney / DALL-E)

Sử dụng các prompt tiếng Anh dưới đây để ép AI vẽ chuẩn phong cách game. Tùy ý thay đổi màu sắc (dark blue, emerald green, pastel pink...) theo nhu cầu.

### DÀNH CHO NHÂN VẬT NAM (Assets/Sprites/Player/Nam)

**1. Idle Nhìn Thẳng (1 Frame):**
> *2D pixel art, white background. A chubby traditional Vietnamese scholar (Nho Sĩ) standing idle, facing directly forward. He has a very prominent big belly. He is wearing a traditional dark blue "áo tấc" tunic with wide sleeves, wide pants, a traditional scholar hat, and sandals. His hands are completely hidden inside the wide sleeves, resting together comfortably on his big belly. Clean game asset style, similar to Dragon Ball Z 2D fighting games, high quality pixel art.*

**2. Idle Nhìn Ngang (1 Frame):**
> *2D pixel art, white background. A chubby traditional Vietnamese scholar (Nho Sĩ) standing idle in side profile view. He has a very prominent big belly sticking out forward. Wearing traditional dark blue "áo tấc" tunic with wide sleeves, scholar hat, sandals. Hands completely hidden inside wide sleeves, resting together in front of his big belly. Clean game asset style, similar to Dragon Ball Z 2D games.*

**3. Walk Di Chuyển (4 Frames Spritesheet):**
> *2D pixel art walking spritesheet, exactly 4 frames in a single horizontal row, white background. A chubby traditional Vietnamese scholar (Nho Sĩ) walking in side profile view. Prominent big belly. Wearing traditional "áo tấc" tunic, wide pants, scholar hat, sandals. Hands hidden inside wide sleeves resting on belly. Animation: Seamless walking cycle. Legs stepping forward and backward. Tunic bottom flows realistically with leg movements. Clean retro game asset style.*

---

### DÀNH CHO NHÂN VẬT NỮ (Assets/Sprites/Player/Nu)

**1. Idle Nhìn Thẳng (1 Frame):**
> *2D pixel art, white background. A beautiful and elegant young Vietnamese female scholar standing idle, facing directly forward. Graceful, slender figure. Wearing a beautiful traditional Vietnamese "áo tấc" tunic with wide sleeves, wide flowing pants, and a traditional "khăn vấn" (halo-shaped turban). Hands completely hidden inside wide sleeves, resting elegantly together at her waist. Clean game asset style, similar to Dragon Ball Z 2D games, pastel colors.*

**2. Idle Nhìn Ngang (1 Frame):**
> *2D pixel art, white background. A beautiful and elegant young Vietnamese female scholar standing idle in side profile view. Graceful slender figure. Wearing traditional "áo tấc" tunic with wide sleeves, and a traditional "khăn vấn" turban. Hands completely hidden inside wide sleeves, resting elegantly together in front of her waist. Clean game asset style, similar to Dragon Ball Z 2D games, pastel colors.*

**3. Walk Di Chuyển (4 Frames Spritesheet):**
> *2D pixel art walking spritesheet, exactly 4 frames in a single horizontal row, white background. A beautiful, elegant young Vietnamese female scholar walking in side profile view. Graceful slender figure. Wearing traditional "áo tấc" tunic, wide pants, and a "khăn vấn" turban. Hands hidden inside wide sleeves resting at her waist. Animation: Graceful walking cycle. Legs stepping smoothly. Tunic and pants flow elegantly with movement. Clean retro game asset style.*

---

## 4. Xử Lý Sau Khi Vẽ (Post-Processing)
- Chọn hình ưng ý nhất, dùng phần mềm xóa nền trắng (Transparent).
- Lưu file vào đúng thư mục `Assets/Sprites/Player/Nam` hoặc `Assets/Sprites/Player/Nu`.
- Nếu là Spritesheet (Walk 4 frame), dùng Sprite Editor trong Unity cắt lưới `Grid By Cell Count` (Cột: 4, Dòng: 1).
- Đặt thông số `Pixels Per Unit` thống nhất (ví dụ: 32 hoặc 64) để nhân vật Nam và Nữ có kích thước tương xứng nhau trên bản đồ.
