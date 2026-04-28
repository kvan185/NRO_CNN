# Hướng dẫn Thiết lập Rung màn hình & UI Máu

Tài liệu này giúp bạn kết nối hệ thống Camera Shake với thanh HP để tạo cảm giác chiến đấu mạnh mẽ hơn.

## 1. Cài đặt Rung màn hình (Camera Shake)
1.  Chọn **Main Camera** trong Hierarchy.
2.  Kéo script `CameraShake.cs` vào.
3.  Bây giờ Camera đã sẵn sàng nhận lệnh "rung" từ bất kỳ đâu trong game.

## 2. Cài đặt Thanh HP cho Player
1.  Chọn thanh máu của người chơi (ví dụ: `Player_Health_Bar`).
2.  Đảm bảo đã gắn script `UIPolish.cs` vào thanh này.
3.  Trong script `GeneralHealthUI`:
    *   Kéo chính cái `UIPolish` của thanh đó vào ô **UI Polish**.
    *   Tích chọn vào ô **Is Player**.
    *   Kéo đối tượng `Player` vào ô **Health System**.

## 3. Cài đặt Thanh HP cho Quái vật (Enemy)
1.  Chọn thanh máu của quái vật.
2.  Trong script `GeneralHealthUI`:
    *   **KHÔNG** tích ô **Is Player** (trừ khi bạn muốn đánh quái mà màn hình cũng rung).
    *   Vẫn kéo `UIPolish` vào ô **UI Polish** để thanh máu của quái rung lên khi bị trúng đòn.

## 4. Tùy chỉnh độ mạnh nhẹ
*   Nếu muốn màn hình rung mạnh hơn: Mở script `GeneralHealthUI.cs`, tìm dòng `CameraShake.Instance.Shake(0.2f, 0.3f);` và tăng số `0.3f` lên.
*   Nếu muốn thanh máu rung mạnh hơn: Chỉnh thông số `Shake Amount` trong script `UIPolish` trên Inspector.

---

> [!IMPORTANT]
> **Lưu ý**: Để Camera Shake hoạt động, bạn phải đảm bảo script `Health.cs` trên Player đã được kéo vào ô **Health System** của thanh máu tương ứng.
