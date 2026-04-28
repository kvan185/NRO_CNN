# Hướng dẫn Thiết lập Nhân vật & Giao diện (UI) Cao cấp

Tài liệu này giúp bạn thay thế ô vuông trắng bằng nhân vật Nho sĩ và hoàn thiện hệ thống UI theo phong cách chuyên nghiệp.

## 1. Thay thế Sprite cho Player
1.  **Lưu ảnh**: Chuột phải vào ảnh nhân vật tôi vừa vẽ ở trên và chọn "Lưu hình ảnh thành..." đặt tên là `Player_Scholar.png`.
2.  **Import**: Kéo file ảnh này vào thư mục `Assets` trong Unity.
3.  **Thiết lập Sprite**:
    *   Chọn ảnh `Player_Scholar` trong cửa sổ Project.
    *   Trong bảng Inspector, chỉnh `Pixels Per Unit` thành **100**.
    *   Chỉnh `Filter Mode` thành **Point (no filter)** nếu bạn muốn ảnh sắc nét kiểu Pixel, hoặc để **Bilinear** nếu muốn mịn.
    *   Nhấn **Apply**.
4.  **Gán cho Player**:
    *   Chọn đối tượng **Player** trong Hierarchy.
    *   Kéo ảnh `Player_Scholar` vào ô **Sprite** của thành phần `Sprite Renderer`.
    *   **Lưu ý**: Nếu nhân vật bị lún xuống đất, hãy chỉnh lại `Offset` trong **Box Collider 2D** cho khớp với chân nhân vật.

## 2. Thiết lập Billboard (Để UI không bị xoay)
Đây là lỗi bạn hay gặp nhất khi làm UI đi theo nhân vật.
1.  Chọn đối tượng **Player_World_UI** (Canvas con của Player).
2.  Nhấn **Add Component** -> Tìm và chọn **Billboard**.
3.  Bây giờ, khi Player quay mặt sang trái (Scale X = -1), thanh UI sẽ vẫn nhìn thẳng vào màn hình.

## 3. Cài đặt Hiệu ứng Phát sáng (UIPolish)
Để giao diện trông "xịn" hơn:
1.  Chọn **Aperture_Container** (hoặc thanh Chân nguyên của bạn).
2.  Gắn script `UIPolish.cs`.
3.  Trong bảng Inspector của `UIPolish`:
    *   `Pulse Speed`: Để **2**.
    *   `Pulse Amount`: Để **0.05** (nhấp nháy nhẹ).
    *   `Flash Color`: Chọn màu trắng tinh hoặc vàng nhạt.
4.  Quay lại script `ApertureUI`, kéo chính cái `UIPolish` này vào ô **UI Polish**.

## 4. Tùy chỉnh thanh Máu Quái vật (Enemy UI)
1.  Mở Prefab của **Slime_Enemy**.
2.  Đảm bảo Canvas chứa thanh máu của nó cũng có script **Billboard**.
3.  Chỉnh `Hide If Full` trong script `GeneralHealthUI` thành **True** để quái khi đầy máu sẽ không hiện thanh máu (giống các game RPG hiện đại).

---

> [!TIP]
> **Mẹo nhỏ**: Nếu ảnh nhân vật bị mờ, hãy chọn ảnh đó trong Project và chỉnh **Compression** thành **None** ở dưới cùng bảng Inspector.
