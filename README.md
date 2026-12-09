# Quản lý linh kiện PC

Ứng dụng WPF trên Windows dành cho cửa hàng linh kiện máy tính. Phần mềm hỗ trợ quản lý linh kiện, tư vấn cấu hình, tạo báo giá, nhập dữ liệu, phân quyền người dùng và sao lưu dữ liệu.

## Hình ảnh ứng dụng

<!-- Sau khi chụp màn hình, thêm ảnh vào thư mục docs/images và bỏ comment các dòng bên dưới. -->

<!--
### Màn hình đăng nhập

![Màn hình đăng nhập](docs/images/dang-nhap.png)

### Trang tổng quan

![Trang tổng quan](docs/images/tong-quan.png)

### Tư vấn cấu hình

![Tư vấn cấu hình](docs/images/tu-van-cau-hinh.png)

### Quản lý linh kiện

![Quản lý linh kiện](docs/images/danh-muc.png)

### Tạo báo giá

![Tạo báo giá](docs/images/bao-gia.png)
-->

> Các ảnh giao diện sẽ được hiển thị ở README sau khi các file PNG được thêm vào `docs/images/`.

## Tính năng

- Đăng nhập, phân quyền Quản lý/Nhân viên và đổi mật khẩu.
- Tổng quan tình hình bán hàng, tồn kho và báo giá.
- Quản lý danh mục linh kiện theo từng nhóm.
- Tư vấn hai phương án: **Khuyến nghị** và **Nâng cấp** theo ngân sách và nhu cầu.
- Kiểm tra khả năng tương thích giữa linh kiện.
- Tạo báo giá, xem trước, in hoặc lưu PDF.
- Quản lý lịch sử báo giá và trạng thái khách chốt.
- Nhập dữ liệu linh kiện và bảng giá từ file CSV.
- Sao lưu và phục hồi dữ liệu bằng file ZIP.
- Cấu hình cửa hàng, thuế VAT, tài khoản và mức nâng cấp.

## Công nghệ sử dụng

- C#
- WPF
- .NET 8
- Visual Studio 2022 trở lên
- XAML

## Yêu cầu hệ thống

- Windows 10 hoặc Windows 11, 64-bit.
- Visual Studio 2022 từ phiên bản 17.8 trở lên kèm workload **.NET desktop development** để chạy mã nguồn.
- Hoặc Windows 10/11 để chạy trực tiếp file `.exe` đã đóng gói.

## Tài khoản mẫu

| Tài khoản | Mật khẩu | Vai trò | Quyền |
|---|---|---|---|
| `quanly` | `123456` | Quản lý | Truy cập đầy đủ, xem giá nhập |
| `nhanvien` | `123456` | Nhân viên | Không thấy giá nhập; ẩn mục Nhập dữ liệu và Cài đặt |

## Chạy ứng dụng từ mã nguồn

1. Cài Visual Studio 2022 (17.8 trở lên) với workload **.NET desktop development**.
2. Mở file `QuanLyLinhKienPC.sln`.
3. Đặt project `QuanLyLinhKienPC` làm project khởi động nếu cần.
4. Nhấn `F5` để build và chạy ứng dụng.

Project sử dụng `net8.0-windows`. Dữ liệu mẫu được lưu trong bộ nhớ khi chạy; dữ liệu sẽ mất sau khi đóng ứng dụng trừ khi thực hiện sao lưu.

## Chạy file executable

File executable nằm tại:

```text
QuanLyLinhKienPC.exe.exe
```

Nhấn đúp chuột để chạy trên Windows 10/11 64-bit. Lần đầu chạy, SmartScreen có thể cảnh báo file chưa được ký số:

1. Chọn **More info**.
2. Chọn **Run anyway**.

## Cấu trúc thư mục

```text
QuanLyLinhKienPC/
├── App.xaml                     # Khởi động và cấu hình ứng dụng
├── Themes/                      # Kiểu giao diện chung
├── Views/
│   ├── DangNhapWindow.xaml      # Màn hình đăng nhập
│   ├── MainWindow.xaml          # Màn hình chính
│   ├── Pages/                   # Các trang chức năng
│   └── Dialogs/                 # Hộp thoại nghiệp vụ
├── Models/                      # Các lớp dữ liệu
├── Services/                    # Kiểm tra tương thích và đề xuất cấu hình
├── Data/                        # Dữ liệu mẫu
└── MauNhap/                     # File bảng giá CSV mẫu
```

## Hướng dẫn chi tiết

Xem thêm tài liệu:

- [Hướng dẫn sử dụng và đối chiếu chức năng](HUONG-DAN.md)
- [Ghi chú trước khi chạy](DOC-TRUOC.txt)

## Thêm ảnh vào README

1. Chụp ảnh các màn hình của ứng dụng.
2. Tạo thư mục `docs/images/` nếu chưa có.
3. Lưu ảnh PNG theo tên:
   - `dang-nhap.png`
   - `tong-quan.png`
   - `tu-van-cau-hinh.png`
   - `danh-muc.png`
   - `bao-gia.png`
4. Trong phần **Hình ảnh ứng dụng**, bỏ các dấu `<!--` và `-->` để hiển thị ảnh.

## Ghi chú

- Dữ liệu hiện đang nằm trong bộ nhớ và là dữ liệu mẫu.
- Phần mềm chưa kết nối SQL Server; có thể nối sau bằng Entity Framework Core.
- Các báo giá, nhân viên và linh kiện trong dữ liệu chạy thử đều mang tính demo.

## Tác giả

Nhóm 3 — Dự án quản lý linh kiện PC.
