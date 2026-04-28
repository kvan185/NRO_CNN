# QUY ĐỊNH CHUNG: HỆ THỐNG LINH TRÙNG (TIÊN LINH)

Tài liệu này quy định các thông số kỹ thuật, cấp bậc và cơ chế vận hành cốt lõi cho toàn bộ hệ thống Linh Trùng trong game.

---

## 1. Hệ Thống Cấp Bậc (Tier System)

Hệ thống Linh Trùng được chia làm 10 Bậc (Tier). Mỗi Bậc bao gồm 10 Cấp (Level).

| Bậc (Tier) | Cấp (Level) | Màu Chân Nguyên (CN) | Yêu cầu Đột Phá |
| :--- | :--- | :--- | :--- |
| **Bậc 1** | 1 - 10 | Xanh Lá (Thạch Lục) | Mặc định |
| **Bậc 2** | 11 - 20 | Đỏ (Xích Thiết) | Linh Cấp tương ứng |
| **Bậc 3** | 21 - 30 | Trắng (Tuyết Ngân) | Linh Cấp tương ứng |
| **Bậc 4** | 31 - 40 | Vàng (Hoàng Kim) | Linh Cấp tương ứng |
| **Bậc 5** | 41 - 50 | Tím (Tử Tinh) | Linh Cấp tương ứng |
| **Bậc 6** | 51 - 60 | Mặc định | Hệ thống Tiên Linh |
| ... | ... | ... | ... |
| **Bậc 10** | 91 - 100 | Mặc định | **Tiên Linh (Max)** |

- **Đột phá**: Khi đạt cấp tối đa của một Bậc (ví dụ cấp 10, 20...), người chơi cần sử dụng vật phẩm **"Linh Cấp [Tên]"** (Linh Cấp 1, Linh Cấp 2, Linh Cấp 3, Linh Cấp 4, Linh Cấp 5) để nâng lên Bậc tiếp theo. Mốc 59 lên 60 là bước ngoặt quan trọng sang hệ thống Tiên Linh.

---

## 2. Độ Hiếm & Chỉ Số

Mỗi Linh Trùng khi thu thập sẽ có độ hiếm ngẫu nhiên:
- **Cấp D**: Phổ thông (Trắng)
- **Cấp C**: Ưu tú (Xanh dương)
- **Cấp B**: Tinh anh (Tím)
- **Cấp A**: Truyền thuyết (Cam)
- **Cấp S**: Thần thoại (Đỏ)

---

## 3. Cơ Chế Mở Ô (Slot Unlocking)

Người chơi có thể mở rộng không gian hành trang hoặc thêm ô phụ trong bộ Combo thông qua các vật phẩm quý hiếm.

### A. Linh Thực (Hiếm)
Dùng để mở rộng số lượng ô trong **Hành Trang**.

### B. Linh Thực Hoàn (Cực kỳ Hiếm)
Dùng để mở thêm ô phụ trong bộ **Combo 6 món**. Cho phép lắp thêm Linh Trùng để cộng dồn chỉ số (Công vật lý, % Công...).

- **Ô thứ 2**: Tỷ lệ thành công 90%.
- **Ô thứ 3**: Tỷ lệ thành công 50%.
- **Ô thứ 4**: Tỷ lệ thành công 10%.
- **Ô thứ 5**: Tỷ lệ thành công 1%.

---

## 4. Bộ Trang Bị & Combo Mặc Định

Mỗi người chơi khi bắt đầu sẽ có một bộ khung Linh Trùng cơ bản:

1. **Tấn Công**: **Huyền Linh Thủ Giáp** (Linh Trùng dạng bao tay, tăng sát thương).
2. **Phòng Thủ**: **Linh Hỏa Phi Phong** (Linh Trùng dạng áo choàng, giảm sát thương nhận vào).
3. **Di Chuyển**: **Linh Vân Giày** (Linh Trùng dạng Giày, tăng tốc độ di chuyển).
4. **Ẩn Nấp**: **Vô Hình Tán** (Linh Trùng dạng Ô dù, tạo môi trường ẩn thân).
5. **Tìm Kiếm**: **Thông Linh Nhãn Kính** (Linh Trùng dạng mắt kính, soi tìm kẻ địch ẩn nấp).
6. **Lưu Trữ**: **Càn Khôn Thư Nang** (Linh Trùng dạng Balo, chứa 6 ô combo và 20 ô hành trang).
7. **Phụ trợ**: Quần Linh Trùng (Buff hồi máu + Tăng sát thương + Hồi Chân Nguyên).

---

## 5. Cơ Chế Ẩn Thân & Soi Chiếu

- **Ẩn Lực (Vô Hình Tán)**: Chỉ số ẩn nấp của người chơi.
- **Nhãn Lực (Thông Linh Nhãn Kính)**: Chỉ số tìm kiếm của đối phương.
- **Quy tắc**: Nếu `Nhãn Lực` >= `Ẩn Lực`, người chơi sẽ bị lộ vị trí.

---
*Ghi chú: Mọi Linh Trùng đều có thể nâng cấp để tăng chỉ số gốc và chỉ số đột phá.*
