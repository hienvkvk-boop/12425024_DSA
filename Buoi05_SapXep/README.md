# Buổi 05 – Sắp xếp

Họ tên: Nguyễn Minh Hiển · MSV: 12425024

## Bài đã làm
 Bài tập áp dụng: bài 1, 2.
 Bài tập tự thực hành: bài 3, 4.

## Cách chạy
dotnet run --project Buoi05_SapXep

## Kết quả chạy
=== BAI 1 ===
Nhap so luong sinh vien: 2
--- Sinh vien thu 1 ---
Ma SV: SV01
Ho ten: Nguyen Van An
Diem mon 1: 7.5
Diem mon 2: 8.0
Diem mon 3: 8.5
--- Sinh vien thu 2 ---
Ma SV: SV02
Ho ten: Tran Thi Binh
Diem mon 1: 9.0
Diem mon 2: 8.5
Diem mon 3: 9.5

Danh sach sau khi sap xep diem TB giam dan:
SV02       | Tran Thi Binh          | DTB: 9.00
SV01       | Nguyen Van An          | DTB: 8.00

=== BAI 2 ===
Nhap so luong sinh vien: 2
--- Sinh vien thu 1 ---
Ma SV: SV01
Ho ten: Tran Thi Binh
Diem mon 1: 8.0
Diem mon 2: 8.0
Diem mon 3: 8.0
--- Sinh vien thu 2 ---
Ma SV: SV02
Ho ten: Le Minh Chau
Diem mon 1: 7.0
Diem mon 2: 9.0
Diem mon 3: 8.0

Danh sach sinh vien sau khi sap xep theo ho ten:
SV02       | Le Minh Chau           | DTB: 8.00
SV01       | Tran Thi Binh          | DTB: 8.00

=== BAI 3 ===
Nhap so phan tu n: 5
arr[0] = 34
arr[1] = 12
arr[2] = 56
arr[3] = 7
arr[4] = 23
Mang sau khi sap xep tang dan: 7 12 23 34 56

=== BAI 4 ===
Nhap so luong sinh vien: 2
--- Nhap sinh vien thu 1 ---
Ma sinh vien: SV02
Ten: Binh
Ngay sinh: 15/05/2007
Que quan: Hai Duong
Lop: 12425024
DiemTB: 8.2
--- Nhap sinh vien thu 2 ---
Ma sinh vien: SV01
Ten: An
Ngay sinh: 20/10/2007
Que quan: Hung Yen
Lop: 12425024
DiemTB: 9.0

--- Danh sach ban dau ---
SV02       | Binh         | 15/05/2007   | Hai Duong      | 12425024   | DTB: 8.20
SV01       | An           | 20/10/2007   | Hung Yen       | 12425024   | DTB: 9.00

--- Sap xep theo Ten (alphabet) ---
SV01       | An           | 20/10/2007   | Hung Yen       | 12425024   | DTB: 9.00
SV02       | Binh         | 15/05/2007   | Hai Duong      | 12425024   | DTB: 8.20

--- Sap xep theo MaSV (tang dan) ---
SV01       | An           | 20/10/2007   | Hung Yen       | 12425024   | DTB: 9.00
SV02       | Binh         | 15/05/2007   | Hai Duong      | 12425024   | DTB: 8.20

--- Sap xep theo DiemTB (giam dan) ---
SV01       | An           | 20/10/2007   | Hung Yen       | 12425024   | DTB: 9.00
SV02       | Binh         | 15/05/2007   | Hai Duong      | 12425024   | DTB: 8.20