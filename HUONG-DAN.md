# Giao diện WPF – Quản lý & đề xuất linh kiện PC (Nhóm 3)

## 1. Mở và chạy

1. Cài **Visual Studio 2022 (17.8 trở lên)** với workload **.NET desktop development** (có sẵn .NET 8).
2. Giải nén, mở file `QuanLyLinhKienPC.sln`.
3. Bấm **F5**. Đăng nhập bằng tài khoản mẫu (giả định):

| Tài khoản | Mật khẩu | Vai trò | Thấy gì |
|---|---|---|---|
| `quanly` | `123456` | Quản lý | Tổng quan + đủ 5 mục, thấy giá nhập |
| `nhanvien` | `123456` | Nhân viên | Tổng quan + 3 mục (ẩn Nhập dữ liệu và Cài đặt), không thấy giá nhập |
| `nv_cu` | `123456` | Nhân viên (đã khóa) | Không đăng nhập được |

4. Muốn kéo thả: mở một file `.xaml` bất kỳ, Visual Studio hiện **Designer** phía trên và mã XAML phía dưới. Kéo control từ **Toolbox** vào Designer, sửa thuộc tính ở cửa sổ **Properties**, gắn sự kiện ở tab ⚡ của Properties (code sinh vào file `.xaml.cs` đi kèm).

> Dùng Visual Studio 2026 / .NET 10 như mô tả v2: mở `QuanLyLinhKienPC.csproj`, đổi `net8.0-windows` thành `net10.0-windows`.

### Cách khởi động (đổi theo yêu cầu nhóm 08/12)

`App.xaml` không dùng `StartupUri`. Trong `App.xaml.cs` → `OnStartup`:

1. Tạo `MainWindow`, `Show()` rồi `Hide()` ngay (màn hình chính được dựng sẵn nhưng ẩn).
2. `MainWindow.YeuCauDangNhap()` mở `DangNhapWindow` bằng `ShowDialog()`.
3. Đăng nhập đúng → `DialogResult = true` → màn hình chính áp quyền theo vai trò rồi `Show()` lại.
   Bấm Thoát / đóng cửa sổ Đăng nhập → `Application.Current.Shutdown()`.
4. **Đăng xuất**: ẩn màn hình chính, hiện lại hộp thoại Đăng nhập (người sau đăng nhập thì các trang được tạo mới).
5. Đóng màn hình chính bằng nút X → tắt hẳn ứng dụng (`ShutdownMode="OnExplicitShutdown"`).

## 2. Cấu trúc thư mục

```
QuanLyLinhKienPC/
├── App.xaml (+ .cs)              Khởi động: mở cửa sổ Đăng nhập, định dạng tiền kiểu Việt Nam
├── Themes/Styles.xaml            Màu sắc, kiểu nút, kiểu bảng dùng chung (sửa 1 chỗ, đổi toàn bộ)
├── Views/
│   ├── DangNhapWindow.xaml       ① Đăng nhập
│   ├── MainWindow.xaml           ② Màn hình chính: thanh điều hướng (Tổng quan + 5 mục), Đổi mật khẩu, Đăng xuất
│   ├── Pages/                    Mỗi chức năng là một UserControl có XAML riêng
│   │   ├── TongQuanView.xaml     ⓪ Tổng quan (mới, lấy từ Dashboard của PCManagement)
│   │   ├── DanhMucView.xaml      ③ Danh mục linh kiện
│   │   ├── TuVanCauHinhView.xaml ④ Tư vấn cấu hình (Khuyến nghị + Nâng cấp)
│   │   ├── BaoGiaView.xaml       ⑤ Báo giá + Lịch sử báo giá
│   │   ├── NhapDuLieuView.xaml   ⑥ Nhập dữ liệu (trình hướng dẫn 5 bước)
│   │   └── CaiDatView.xaml       ⑦ Cài đặt
│   ├── Controls/CotCauHinh.xaml  Một cột phương án, dùng lại 2 lần ở màn hình Tư vấn
│   └── Dialogs/                  Hộp thoại
│       ├── ChiTietLinhKienWindow.xaml   Xem/Thêm/Sửa linh kiện, thông số, lịch sử giá
│       ├── ChonLinhKienWindow.xaml      Chọn/đổi linh kiện, thêm màn hình/phụ kiện
│       ├── DoiMatKhauWindow.xaml        Tự đổi mật khẩu (mới)
│       └── XemTruocBaoGiaWindow.xaml    Xem trước bản in, In/Lưu PDF
├── Models/                       Lớp dữ liệu: LinhKien, NguoiDung, HoSoNhuCau, BaoGia, CauHinh...
├── Services/                     Kiểm tra tương thích (ICompatibilityRule R1–R9), đề xuất (DeXuat),
│                                 SaoLuuService (sao lưu .zip), TongQuanService (số liệu Tổng quan)
├── Data/DuLieuMau.cs             Dữ liệu mẫu trong bộ nhớ (chưa nối SQL Server)
└── MauNhap/bao-gia-npp-mau.csv   File bảng giá mẫu để thử màn hình Nhập dữ liệu
```

Mỗi màn hình gồm đúng 2 file: **`.xaml`** (thiết kế, kéo thả được) và **`.xaml.cs`** (code xử lý sự kiện).

## 3. Vì sao chuyển chức năng bằng UserControl (không dùng Page/Frame, không dùng MDI)?

Màn hình chính có một `ContentControl` tên `vungNoiDung`. Bấm mục nào ở thanh trái thì đặt UserControl tương ứng vào đó.

* **Đúng mô tả v2 mục 7**: một cửa sổ, thanh điều hướng bên trái có 5 mục. MDI (nhiều cửa sổ con) là kiểu của WinForms, WPF không hỗ trợ sẵn.
* **Page + Frame** mang theo cơ chế Back/Forward như trình duyệt, ứng dụng bán hàng tại quầy không cần, lại dễ bấm nhầm Backspace bị quay trang.
* **UserControl được tạo một lần rồi giữ lại** (xem `MainWindow.xaml.cs`, hàm `HienTrang`): đang nhập dở báo giá, sang Danh mục xem rồi quay lại thì dữ liệu vẫn còn.
* **Phân quyền đơn giản**: chỉ cần ẩn nút `rbNhapDuLieu`, `rbCaiDat` khi là Nhân viên.
* Mỗi UserControl vẫn mở được riêng trong Designer để kéo thả.

## 4. Đối chiếu màn hình với mô tả v2

| Màn hình | Nguồn trong mô tả v2 | Có gì |
|---|---|---|
| Đăng nhập | 2.1, 7 | Tên đăng nhập, mật khẩu, thông báo lỗi khi sai, tài khoản khóa không vào được, mật khẩu băm SHA-256 + salt |
| Màn hình chính | 7 | Thanh trái 5 mục, ẩn mục theo quyền, đăng xuất |
| Danh mục | 2.2, 7 | Cây nhóm trái, lưới thẻ / bảng chuyển được, bộ lọc phải (hãng, giá, còn hàng; socket cho CPU/Main; loại + dung lượng cho RAM; giao tiếp + dung lượng cho ổ cứng), tìm theo tên/mã, thêm/sửa/ẩn/nhân bản, nhấp đúp xem thông số + lịch sử giá |
| Tư vấn cấu hình | 2.3, 3.2–3.4, 7 | Ngân sách + hồ sơ, 2 cột Khuyến nghị / Nâng cấp (đổi theo nhóm, xem dưới), chênh lệch giá, tô màu món khác nhau, chấm xanh/vàng/đỏ (di chuột xem lý do), đổi từng linh kiện, Tự ghép, cảnh báo ngân sách thấp |
| Báo giá | 2.5, 7 | Thông tin khách (SĐT đúng 10 số, email @gmail.com), số BG-yyyyMMdd-xxx, ô "Bảo hành đến" tự nhập, bảng dòng sửa số lượng, chiết khấu % hoặc tiền, VAT, trạng thái, xem trước bản in, xuất PDF/Excel, tab Lịch sử (tìm, mở lại, nhân bản) |
| Nhập dữ liệu | 4 | 5 bước: chọn file → ánh xạ cột → ghép theo part number → xem trước (Mới/Đổi giá/Lỗi, >20% tô đỏ) → ghi |
| Cài đặt | 2.7 | Cửa hàng, thông số tính toán (VAT, ngày hiệu lực, mức Nâng cấp 20–30%, hệ số nguồn), hồ sơ nhu cầu (tỷ trọng tổng = 100%), tài khoản, sao lưu |

### Chỉnh sửa theo góp ý nhóm ngày 08/12

1. **Bảng cố định cột**: mọi DataGrid dùng độ rộng cột cố định, bảng rộng hơn khung thì có thanh cuộn ngang (không còn co chữ/giá).
2. **Báo giá**: ô "Hiệu lực đến" đổi thành **"Bảo hành đến"**, để trống cho nhân viên tự nhập (khác v2 mục 2.5 vốn ghi "hiệu lực đến, mặc định 7 ngày"). Vì vậy bỏ ô "Số ngày hiệu lực" ở Cài đặt và bỏ việc tự chuyển trạng thái Hết hạn; trạng thái do nhân viên chọn.
3. **Số điện thoại** chỉ gõ/dán được chữ số, bắt buộc đúng 10 số bắt đầu bằng 0 (giả định đầu số 0); **email** nếu nhập phải là `...@gmail.com`. Sai thì viền đỏ + dòng báo lỗi, và không cho lưu/xuất.
4. *(thay bằng mục Đợt sửa 2 bên dưới)*
5. Bổ sung dữ liệu mẫu: i3-13100, i5-14400, i7-14700, Ryzen 5 8600G, Ryzen 7 7700, RX 7600, RTX 4070, RTX 4070 Ti SUPER, nguồn 750W, case ATX giá rẻ (giả định giá).
6. **Tự ghép**: chỉ còn cột Tự ghép (cột kia bị ẩn), có dòng "Còn dư / Vượt ngân sách".

### Đợt sửa 2 (08/12)

* **Bảng khóa cột**: không kéo đổi độ rộng, không đổi thứ tự cột. Mọi cột `Width="Auto"` tự vừa chữ dài nhất (kể cả tiêu đề); bảng rộng hơn khung thì kéo thanh cuộn ngang.
* Thông báo email đổi thành **"Email chưa đúng định dạng"**.
* **Tư vấn chỉ còn 2 phương án** (thay 3 mức Tối thiểu/Khuyến nghị/Cao cấp của v2 mục 3.3 — giả định theo yêu cầu nhóm):
  * **Khuyến nghị**: chạy DeXuat(hồ sơ, ngân sách) như v2, sau đó dùng tiền còn dư nâng từng món (CPU/VGA → RAM → SSD → Main → Tản → Nguồn → Case) để tổng **sát ngân sách nhất, được bằng nhưng không vượt**. Nếu ngân sách thấp hơn cấu hình rẻ nhất đạt yêu cầu: không hiện danh sách, chỉ hiện "Cần thêm X đ".
  * **Nâng cấp**: linh kiện tốt hơn cho đúng nhu cầu, trần = Khuyến nghị × (1 + mức Nâng cấp), mặc định 30%, chỉnh 20–30% ở Cài đặt; CPU/VGA không được yếu hơn Khuyến nghị, không thêm cảnh báo. Kết quả thường đắt hơn 20–30%. Luôn hiện danh sách để tư vấn upsale, kèm dòng "Cần thêm X đ so với ngân sách (+Y% so với Khuyến nghị)". Nếu Khuyến nghị đã dùng linh kiện tốt nhất kho có thì báo chưa có phương án nâng cấp.

Kết quả chạy thử với dữ liệu mẫu:

| Hồ sơ, ngân sách | Khuyến nghị | Nâng cấp |
|---|---|---|
| Văn phòng 10 tr | 9.850.000 | 12.800.000 (+30%) |
| Lập trình 15 tr | 14.800.000 | 18.950.000 (+28%) |
| Game AAA 25 tr | 24.650.000 | 31.450.000 (+28%) |
| Game FPS 20 tr | 20.000.000 | 25.550.000 (+28%) |
| AI/Render 40 tr | 39.700.000 | 51.400.000 (+30%) |
| Đồ họa 8 tr | cần thêm 11.300.000 | 24.850.000 |
| Văn phòng 40,45 tr | 34.300.000 (kho hết linh kiện tốt hơn) | chưa có |

Kịch bản demo v2 mục 9.2 chạy được: 25 triệu + Game AAA ra 2 phương án; 8 triệu + Đồ họa ra cảnh báo thiếu tiền; nhấp đúp dòng Mainboard, tick "Hiện cả món không tương thích", chọn main khác socket → chấm đỏ + lý do R1.

## 4a. Bổ sung từ mã nguồn PCManagement (08/12)

So với mã nguồn chính PCManagement (MVVM + EF Core + SQL Server, GĐ1–GĐ7), bản này thêm những tính năng còn thiếu, **vẫn giữ cấu trúc code-behind và dữ liệu trong bộ nhớ**. Những gì PCManagement làm bằng SQL Server/EF Core thì ở đây làm tương đương trên `Data/DuLieuMau.cs` (chỗ cần thay khi nối CSDL ghi `TODO khi nối CSDL`). **Không đổi** các chỗ đã sửa ở 2 đợt trước: bảng khóa cột/tự vừa chữ/cuộn ngang, ô "Bảo hành đến" để trống, SĐT 10 số + email @gmail.com + câu "Email chưa đúng định dạng", Tư vấn chỉ 2 phương án Khuyến nghị / Nâng cấp, Tự ghép chỉ hiện cột Tự ghép, cách khởi động/đăng xuất.

| # | Tính năng mới | Ở đâu | Ưu điểm |
|---|---|---|---|
| 1 | **Tổng quan** (Dashboard): lời chào, 6 thẻ số liệu (linh kiện đang bán / hết hàng, báo giá tuần này, doanh số khách chốt tháng này, hồ sơ nhu cầu, lần đổi giá 7 ngày, sao lưu gần nhất), **việc cần chú ý** (mật khẩu mặc định, chưa sao lưu / quá 7 ngày, linh kiện nhập từ file chờ bổ sung, báo giá đã gửi > 3 ngày chưa chốt, linh kiện hết hàng) có nút đi thẳng tới màn xử lý, 5 báo giá gần đây (nhấp đúp để mở), lối tắt | Mục **Tổng quan** đầu thanh trái, `Views/Pages/TongQuanView`, `Services/TongQuanService.cs` | Mở ra là biết cửa hàng đang có gì cần làm |
| 2 | **Đổi mật khẩu** cho mọi người dùng (kể cả Nhân viên): nhập mật khẩu hiện tại, mới ≥ 6 ký tự, khác mật khẩu cũ, nhập lại khớp | Nút **Đổi mật khẩu** ở góc dưới thanh trái, `Views/Dialogs/DoiMatKhauWindow` | Trước đây chỉ Quản lý "đặt lại" được, Nhân viên không tự đổi được |
| 3 | **Phần mềm khách dùng**: tick Photoshop / AutoCAD / Premiere / Blender… thì yêu cầu của hồ sơ được nâng lên (RAM, SSD, điểm CPU, điểm VGA, VRAM, cần VGA rời: lấy mức cao nhất). Quản lý thêm/sửa/xóa phần mềm ở **Cài đặt → Phần mềm** | Tư vấn cấu hình (dòng "Phần mềm khách dùng"), `HoSoNhuCau.GopPhanMem`, `Models/HoSoNhuCau.cs` (lớp `PhanMem`) | Tư vấn sát nhu cầu thật của khách hơn chỉ chọn 1 hồ sơ. Không tick gì thì kết quả y như cũ |
| 4 | **Tự ghép từ Khuyến nghị**: lấy cấu hình Khuyến nghị đang hiện làm điểm bắt đầu rồi đổi từng món (giống "Ghép thủ công" từ một phương án của PCManagement) | Nút cạnh dòng phần mềm ở Tư vấn | Không phải chọn lại 8 món từ đầu. Vẫn chỉ hiện cột Tự ghép |
| 5 | **Kiểm tra tương thích bổ sung**: R2 chipset chạy được nhưng **cần cập nhật BIOS** → cảnh báo vàng; R6 tản nhiệt **không chịu nổi TDP** của CPU → cảnh báo vàng; **R7 khe lưu trữ** (ổ M.2 mà main không có khe M.2, ổ SATA mà main không có cổng SATA) → cảnh báo vàng | `Services/KiemTraTuongThich.cs`, dữ liệu `ChipsetCanCapNhatBIOS`, thông số tản `TDPToiDa` | Đủ R1–R9 như PCManagement (bản cũ còn thiếu R7) |
| 6 | **Sao lưu / phục hồi thật** ra file `.zip` (data.json chứa mọi bảng + thư mục Images). Phục hồi: kiểm tra file trước, hỏi xác nhận, **tự sao lưu dữ liệu hiện tại** vào `%AppData%\QuanLyLinhKienPC\SaoLuuTuDong`, thay dữ liệu rồi bắt đăng nhập lại | Cài đặt → Sao lưu, `Services/SaoLuuService.cs` | Bản cũ chỉ là nút giả. Cách .zip của PCManagement không bị lỗi quyền ghi (OS 5) như `BACKUP DATABASE … .bak` và chuyển được giữa các máy |
| 7 | **Nhật ký các lần nhập** (bảng LanNhapFile: thời gian, nhà phân phối, file, người nhập, số dòng mới / đổi giá / lỗi); nhà phân phối gõ tên mới thì được nhớ lại | Nhập dữ liệu → Bước 1 (bảng "Lịch sử các lần nhập") | Truy vết được giá đổi từ lần nhập nào |
| 8 | Nhập dữ liệu → Bước 4: nút **Chọn mọi dòng đổi giá / Chọn mọi dòng mới / Bỏ chọn hết** | `NhapDuLieuView` | File dài không phải tick từng dòng |
| 9 | Lịch sử báo giá: **lọc theo trạng thái** + dòng **thống kê** (số báo giá, tổng tiền, số theo từng trạng thái, tiền khách chốt) | Báo giá → Lịch sử báo giá | Xem nhanh doanh số và báo giá đang treo |

**Giả định của đợt này**

* Điểm CPU/VGA tối thiểu của phần mềm quy về thang 0–100 của dữ liệu mẫu (PCManagement dùng thang khác). Số liệu phần mềm, cặp chipset cần cập nhật BIOS (B650 + Ryzen 8000G) và TDP tối đa của tản là giả định.
* PCManagement nhắc "báo giá sắp hết hiệu lực"; bản này đã bỏ ngày hiệu lực (thay bằng "Bảo hành đến") nên Tổng quan nhắc **báo giá đã gửi quá 3 ngày chưa chốt**.
* Trang mặc định sau đăng nhập vẫn là **Tư vấn cấu hình** như trước; Tổng quan bấm ở thanh trái.
* Mật khẩu vẫn băm SHA-256 + salt theo v2 mục 2.1 (PCManagement dùng PBKDF2).
* Đã chạy lại 54 trường hợp tư vấn (6 hồ sơ × 9 mức ngân sách) trước và sau khi thêm: kết quả Khuyến nghị / Nâng cấp **giống hệt** bản cũ khi không tick phần mềm.

## 4b. Chức năng xóa

Mọi nút xóa đều hiện hộp thoại xác nhận (nút mặc định là **No**), dùng chung hàm `Views/XacNhan.cs`.

| Xóa gì | Ở đâu | Khi nào bị chặn | Nguồn |
|---|---|---|---|
| Linh kiện | Danh mục → nút **Xóa** (chỉ Quản lý) | Linh kiện đã nằm trong báo giá → yêu cầu dùng **Ẩn** | v2 mục 2.2 bảo ẩn thay vì xóa; cho xóa linh kiện chưa dùng là (giả định) |
| Báo giá | Báo giá → tab Lịch sử → **Xóa báo giá** | Trạng thái **Khách chốt** (giữ để đối chiếu); **Đã gửi** thì cảnh báo thêm | (giả định) |
| Tài khoản | Cài đặt → Tài khoản → **Xóa tài khoản** | Tài khoản đang đăng nhập; Quản lý cuối cùng; tài khoản đã lập báo giá → yêu cầu dùng **Khóa** | v2 mục 2.1 giữ tài khoản khóa để truy vết; phần còn lại (giả định) |
| Dữ liệu | Cài đặt → tab **Xóa dữ liệu** | | Toàn bộ là (giả định), v2 không có |

Tab **Xóa dữ liệu** có 4 mục: (1) xóa lịch sử giá trước một ngày; (2) xóa báo giá Hết hạn lập trước một ngày; (3) xóa linh kiện nhập từ file còn ẩn, chưa có nhóm, chưa vào báo giá; (4) xóa toàn bộ báo giá + lịch sử giá, phải gõ chữ `XOA` mới mở được nút. Danh mục, hồ sơ nhu cầu, tài khoản và cài đặt không bị đụng tới.

## 5. Những chỗ (giả định) – không có trong mô tả

* Giao diện làm bằng **code-behind** (`.xaml.cs`) theo yêu cầu "file thiết kế + file .cs đi kèm". Mô tả v2 mục 6 ghi MVVM; khi cần có thể tách sang ViewModel sau.
* **Dữ liệu mẫu**: tên linh kiện, giá, tồn kho, thông số, tài khoản, báo giá cũ đều là giả định để chạy thử. Hồ sơ nhu cầu, tỷ trọng, yêu cầu tối thiểu chép từ bảng 3.1a, 3.1b của v2.
* Cột "Case + Tản" ở bảng 3.1a gộp 2 nhóm nên lưu chung một tỷ lệ. 1 TB tính là 1000 GB.
* VAT mặc định 10%: v2 không ghi con số.
* Ô "Bảo hành đến", kiểm tra SĐT/email, cách chọn 3 mức: xem mục "Chỉnh sửa theo góp ý nhóm ngày 08/12".
* Thứ tự tính tiền: tạm tính → trừ chiết khấu → cộng VAT trên phần còn lại.
* **Xuất PDF** tạm dùng máy in ảo "Microsoft Print to PDF" của Windows (v2 dự kiến QuestPDF). **Xuất Excel** tạm ra file `.csv` UTF-8 (v2 dự kiến ClosedXML). Nhập file `.xlsx` cũng chờ ClosedXML; hiện đọc được `.csv`.
* Quy tắc R7 (khe lưu trữ) chỉ kiểm tra mainboard có ít nhất 1 khe M.2 / cổng SATA đúng loại ổ, vì mỗi cấu hình chỉ chọn 1 ổ.
* Linh kiện không có ảnh thật nên thẻ hiện mã nhóm thay cho ảnh.
* Màu sắc, biểu tượng (font Segoe MDL2 Assets có sẵn trên Windows 10/11).

## 6. Lưu ý về CSDL

* Lớp Model đặt tên theo **mô tả v2 mục 5** và **Class Diagram** (bảng chung `LinhKien` + bảng con theo nhóm). File `csdl-linhkien-lab04.sql` hiện làm theo **Cách 1** (mỗi nhóm một bảng `tblCPU`, `tblMainboard`…) nên tên bảng/cột khác. Nhóm cần chốt một trong hai trước khi nối CSDL.
* Thông số theo nhóm tạm gom vào `LinhKien.ThongSo` (từ điển) để màn hình dùng chung. Khi nối SQL Server bằng EF Core (`Scaffold-DbContext`), thay các danh sách trong `Data/DuLieuMau.cs` bằng truy vấn; các chỗ cần thay đã ghi `TODO khi nối CSDL`.

## 7. Đã kiểm tra

* `dotnet build`: 0 lỗi, 0 cảnh báo (trình biên dịch XAML đã kiểm tra toàn bộ file .xaml).
* Đợt bổ sung 08/12: chạy thử phần logic (không có giao diện) cho phần mềm khách dùng, R2 BIOS / R6 TDP / R7 khe lưu trữ, số liệu Tổng quan, sao lưu rồi phục hồi lại (đủ linh kiện, báo giá, tài khoản đăng nhập được, tư vấn ra kết quả như trước), file sao lưu hỏng bị từ chối.
* Chạy thử phần đề xuất + kiểm tra tương thích với dữ liệu mẫu (25 triệu Game AAA, 8 triệu Đồ họa, đổi main sai socket ra lỗi R1, R3).
* **Chưa** mở được bằng Visual Studio Designer và chưa bấm thử giao diện trên Windows (máy kiểm tra không phải Windows). Nếu Designer báo lỗi ở màn hình nào, gửi ảnh chụp để sửa.
