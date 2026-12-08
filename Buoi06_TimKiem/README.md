# Buổi 06 – Tìm kiếm và Cây nhị phân tìm kiếm (BST)

Họ tên: Nguyễn Minh Hiển · MSV: 12425024

## Bài đã làm
 Bài tập áp dụng: bài 1, 2.
Bài tập thực hành: bài 6.

## Cách chạy
dotnet run --project Buoi06_TimKiem

## Kết quả chạy
=== BAI 1 (8.9.2): QUAN LY DANH BA ===
Nhap so luong nguoi dung: 2
Ten nguoi dung 1: Tran Thi Binh
So dien thoai: 0912345678
Ten nguoi dung 2: Nguyen Van An
So dien thoai: 0987654321

Danh sach danh ba:

Tran Thi Binh - 0912345678

Nguyen Van An - 0987654321

Nhap ten hoac SDT can tim (Tim tuan tu): 0987654321
Tim thay: Nguyen Van An - 0987654321

--- Them nguoi dung moi ---
Ten moi: Le Minh Chau
SDT moi: 0909123456
Nhap ten nguoi dung can xoa (bo trong neu bo qua): Tran Thi Binh
Da xoa: Tran Thi Binh

Danh ba sau khi sap xep theo ten:

Le Minh Chau - 0909123456

Nguyen Van An - 0987654321

Nhap ten can tim (Tim nhi phan): Nguyen Van An
Tim thay (Binary Search): Nguyen Van An - 0987654321

=== BAI 2 (8.9.2): QUAN LY SINH VIEN BANG CAY BST ===
Nhap so luong sinh vien: 3
--- Sinh vien thu 1 ---
Ma SV: SV02
Ten SV: Tran Thi Binh
Diem TB: 8.2
--- Sinh vien thu 2 ---
Ma SV: SV01
Ten SV: Nguyen Van An
Diem TB: 9.0
--- Sinh vien thu 3 ---
Ma SV: SV03
Ten SV: Le Minh Chau
Diem TB: 7.5

Danh sach sinh vien theo MaSV tang dan:
SV01       | Nguyen Van An          | DTB: 9.00
SV02       | Tran Thi Binh          | DTB: 8.20
SV03       | Le Minh Chau           | DTB: 7.50

Nhap MaSV can tim: SV02
Tim thay: SV02 | Tran Thi Binh | DTB: 8.20

Nhap MaSV can xoa: SV02

Danh sach sinh vien sau khi xoa:
SV01       | Nguyen Van An          | DTB: 9.00
SV03       | Le Minh Chau           | DTB: 7.50

=== BAI 6: QUAN LY SINH VIEN (TIM KIEM + CAY NHI PHAN) ===
Nhap so luong sinh vien: 3
--- Sinh vien thu 1 ---
Ma SV: SV02
Ten SV: Tran Thi Binh
Diem TB: 6.8
--- Sinh vien thu 2 ---
Ma SV: SV01
Ten SV: Nguyen Van An
Diem TB: 8.5
--- Sinh vien thu 3 ---
Ma SV: SV03
Ten SV: Le Minh Chau
Diem TB: 7.8

Danh sach sinh vien co DiemTB > 7:
SV01       | Nguyen Van An          | DTB: 8.50
SV03       | Le Minh Chau           | DTB: 7.80

Nhap MaSV can tim nhanh trong cay BST: SV03
Tim thay: SV03 | Le Minh Chau | DTB: 7.80