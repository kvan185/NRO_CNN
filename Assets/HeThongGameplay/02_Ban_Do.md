# CHI TIẾT BẢN ĐỒ: ĐẠI VIỆT (PHIÊN BẢN 34 VÙNG)

Tài liệu này liệt kê 34 khu vực hành chính trong game, được gộp từ các tỉnh thành thực tế, kèm theo sơ đồ kết nối di chuyển.

---

## I. DANH SÁCH 34 VÙNG LINH THẠCH

1.  **Hà Nội**: Trung tâm quyền lực Bắc Giới. (Giữ nguyên)
2.  **TP. Hồ Chí Minh**: (HCM + Bà Rịa – Vũng Tàu + Bình Dương) - Thủ phủ kinh tế Nam Bộ.
3.  **Hải Phòng**: (Hải Phòng + Hải Dương) - Cửa ngõ giao thương đường biển phía Bắc.
4.  **Đà Nẵng**: (Đà Nẵng + Quảng Nam) - Trung sơn linh khí.
5.  **Cần Thơ**: (Cần Thơ + Sóc Trăng + Hậu Giang) - Trung tâm sông nước miền Tây.
6.  **Huế**: Cố đô cổ xưa. (Giữ nguyên)
7.  **Tuyên Quang**: (Tuyên Quang + Hà Giang) - Vùng cao nguyên đá.
8.  **Lào Cai**: (Lào Cai + Yên Bái) - Đỉnh núi tuyết.
9.  **Thái Nguyên**: (Thái Nguyên + Bắc Kạn) - Rừng xanh linh mộc.
10. **Phú Thọ**: (Phú Thọ + Vĩnh Phúc + Hòa Bình) - Đất tổ cội nguồn.
11. **Bắc Ninh**: (Bắc Ninh + Bắc Giang) - Vùng đất quan họ.
12. **Hưng Yên**: (Hưng Yên + Thái Bình) - Đồng bằng trù phú.
13. **Ninh Bình**: (Ninh Bình + Hà Nam + Nam Định) - Vịnh Hạ Long trên cạn.
14. **Quảng Trị**: (Quảng Trị + Quảng Bình) - Vùng đất lửa & hang động.
15. **Quảng Ngãi**: (Quảng Ngãi + Kon Tum) - Kết nối biển và đại ngàn.
16. **Gia Lai**: (Gia Lai + Bình Định) - Đất đỏ bazan & biển võ.
17. **Khánh Hòa**: (Khánh Hòa + Ninh Thuận) - Vùng biển nắng gió.
18. **Lâm Đồng**: (Lâm Đồng + Đắk Nông + Bình Thuận) - Cao nguyên hoa & cát.
19. **Đắk Lắk**: (Đắk Lắk + Phú Yên) - Thủ phủ cà phê & biển đá bia.
20. **Đồng Nai**: (Đồng Nai + Bình Phước) - Rừng cao su & cửa ngõ miền Đông.
21. **Tây Ninh**: (Tây Ninh + Long An) - **Chốt chặn quan trọng** giữa HCM và miền Tây.
22. **Vĩnh Long**: (Vĩnh Long + Bến Tre + Trà Vinh) - Cù lao tứ linh.
23. **Đồng Tháp**: (Đồng Tháp + Tiền Giang) - Vùng đất sen hồng.
24. **Cà Mau**: (Cà Mau + Bạc Liêu) - Điểm cực Nam.
25. **An Giang**: (An Giang + Kiên Giang) - Thất sơn huyền bí & biển đảo.
26. **Lai Châu**: Biên viễn phía Bắc. (Giữ nguyên)
27. **Điện Biên**: Chiến trường oai hùng. (Giữ nguyên)
28. **Sơn La**: Đèo mây & hoa ban. (Giữ nguyên)
29. **Lạng Sơn**: Cửa khẩu giao thương. (Giữ nguyên)
30. **Quảng Ninh**: Kỳ quan vịnh biển. (Giữ nguyên)
31. **Thanh Hóa**: Cửa ngõ miền Trung. (Giữ nguyên)
32. **Nghệ An**: Vùng đất học. (Giữ nguyên)
33. **Hà Tĩnh**: Núi Hồng sông Lam. (Giữ nguyên)
34. **Cao Bằng**: Thác nước hùng vĩ. (Giữ nguyên)

---

## II. SƠ ĐỒ KẾT NỐI (TOPOLOGY)

Dưới đây là sơ đồ kết nối giữa các vùng. Người chơi chỉ có thể di chuyển giữa các vùng có đường nối trực tiếp.

```mermaid
graph TD
    %% Miền Bắc
    34[Cao Bằng] --- 7[Tuyên Quang]
    34 --- 9[Thái Nguyên]
    34 --- 29[Lạng Sơn]
    
    7 --- 26[Lai Châu]
    7 --- 8[Lào Cai]
    7 --- 9
    
    26 --- 27[Điện Biên]
    8 --- 28[Sơn La]
    8 --- 10[Phú Thọ]
    27 --- 28
    28 --- 10
    
    9 --- 29
    9 --- 11[Bắc Ninh]
    
    29 --- 30[Quảng Ninh]
    29 --- 11
    
    30 --- 3[Hải Phòng]
    
    11 --- 1[Hà Nội]
    11 --- 3
    
    1 --- 10
    1 --- 12[Hưng Yên]
    1 --- 13[Ninh Bình]
    
    3 --- 12
    12 --- 13
    
    %% Kết nối Bắc - Trung
    10 --- 31[Thanh Hóa]
    13 --- 31
    28 --- 31
    
    %% Miền Trung
    31 --- 32[Nghệ An]
    32 --- 33[Hà Tĩnh]
    33 --- 14[Quảng Trị]
    14 --- 6[Hue]
    6 --- 4[Đà Nẵng]
    
    4 --- 15[Quảng Ngãi]
    4 --- 16[Gia Lai]
    
    15 --- 16
    16 --- 19[Đắk Lắk]
    
    19 --- 17[Khánh Hòa]
    19 --- 18[Lâm Đồng]
    
    17 --- 18
    
    %% Kết nối Trung - Nam
    18 --- 20[Đồng Nai]
    20 --- 2[HCM]
    
    %% Miền Nam (Ràng buộc đặc biệt)
    2[HCM] --- 21[Tây Ninh]
    2[HCM] --- 20
    
    %% Tuyến HCM -> Tây Ninh -> Đồng Tháp (Must pass through 21)
    21 --- 23[Đồng Tháp]
    21 --- 25[An Giang]
    
    23 --- 22[Vĩnh Long]
    23 --- 5[Cần Thơ]
    
    5 --- 22
    5 --- 24[Cà Mau]
    5 --- 25
    
    24 --- 25
```

---

## III. GHI CHÚ LUỒNG DI CHUYỂN
-   **Tuyến Nam Bộ**: Để đi từ **TP. HCM (2)** đến **Đồng Tháp (23)** hoặc **An Giang (25)**, người chơi bắt buộc phải đi qua vùng **Tây Ninh (21)**. Đây là chốt chặn huyết mạch của toàn bộ khu vực miền Tây.
-   **Trục Bắc - Nam**: Kết nối thông qua tuyến **Thanh Hóa (31)** ở phía Bắc và **Đồng Nai (20)** ở phía Nam.
-   **Khu vực Tây Nguyên**: Là cầu nối giữa miền Trung và miền Đông Nam Bộ thông qua vùng **Lâm Đồng (18)**.
