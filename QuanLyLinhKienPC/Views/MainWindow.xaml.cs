using System.Windows;
using System.Windows.Controls;
using QuanLyLinhKienPC.Data;
using QuanLyLinhKienPC.Models;
using QuanLyLinhKienPC.Views.Dialogs;
using QuanLyLinhKienPC.Views.Pages;

namespace QuanLyLinhKienPC.Views
{
    /// <summary>
    /// Màn hình chính. Cách chuyển chức năng: thanh điều hướng (RadioButton) + một ContentControl ở giữa;
    /// mỗi chức năng là một UserControl có file .xaml riêng (thư mục Views/Pages).
    /// UserControl được tạo một lần rồi giữ lại, nên khi quay lại một trang thì dữ liệu đang nhập vẫn còn.
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly Dictionary<string, UserControl> _trang = new();

        public MainWindow()
        {
            InitializeComponent();
            // Đóng màn hình chính (nút X) → tắt hẳn ứng dụng
            Closed += (s, e) => Application.Current.Shutdown();
        }

        /// <summary>
        /// Ẩn màn hình chính, hiện hộp thoại Đăng nhập. Đúng → áp quyền và hiện lại; Thoát → tắt ứng dụng.
        /// Dùng cả lúc khởi động và lúc Đăng xuất.
        /// </summary>
        public void YeuCauDangNhap()
        {
            Hide();
            var dn = new DangNhapWindow();
            if (dn.ShowDialog() != true)
            {
                Application.Current.Shutdown();
                return;
            }
            ApDungNguoiDung();
            Show();
            Activate();
        }

        /// <summary>Hiện tên/vai trò, ẩn mục theo quyền, tạo lại các trang cho người dùng mới.</summary>
        private void ApDungNguoiDung()
        {
            _trang.Clear();               // người khác đăng nhập → không giữ dữ liệu đang nhập của người trước
            vungNoiDung.Content = null;

            var nd = DuLieuMau.NguoiDungHienTai;
            txtHoTen.Text = nd?.HoTen;
            txtVaiTro.Text = nd == null ? "" : $"{nd.VaiTro} ({nd.TenDangNhap})";
            // Phân quyền (v2 mục 2.1): Nhân viên không nhập file báo giá và không vào Cài đặt → ẩn 2 mục
            var quyen = nd?.LaQuanLy == true ? Visibility.Visible : Visibility.Collapsed;
            rbNhapDuLieu.Visibility = quyen;
            rbCaiDat.Visibility = quyen;

            // Trang mặc định: Tư vấn cấu hình (chức năng cốt lõi). Bỏ chọn trước để sự kiện Checked luôn chạy.
            rbTuVan.IsChecked = false;
            rbTuVan.IsChecked = true;
        }

        private void DieuHuong_Checked(object sender, RoutedEventArgs e)
        {
            if (vungNoiDung == null) return; // sự kiện có thể chạy trước khi InitializeComponent xong
            if (sender == rbTongQuan) HienTrang("TongQuan", "Tổng quan", "Số liệu nhanh, việc cần chú ý và báo giá gần đây");
            else if (sender == rbDanhMuc) HienTrang("DanhMuc", "Danh mục linh kiện", "Xem, tìm kiếm, lọc, thêm/sửa/ẩn linh kiện");
            else if (sender == rbTuVan) HienTrang("TuVan", "Tư vấn cấu hình", "Nhập ngân sách + hồ sơ nhu cầu → phương án Khuyến nghị và Nâng cấp");
            else if (sender == rbBaoGia) HienTrang("BaoGia", "Báo giá", "Lập báo giá cho khách, xem trước bản in, xuất file, lịch sử báo giá");
            else if (sender == rbNhapDuLieu) HienTrang("NhapDuLieu", "Nhập dữ liệu", "Nhập bảng giá của nhà phân phối theo 5 bước");
            else if (sender == rbCaiDat) HienTrang("CaiDat", "Cài đặt", "Thông tin cửa hàng, thông số tính toán, hồ sơ nhu cầu, tài khoản, sao lưu");
        }

        private void HienTrang(string khoa, string tieuDe, string moTa)
        {
            if (!_trang.TryGetValue(khoa, out var uc))
            {
                uc = TaoTrang(khoa);
                _trang[khoa] = uc;
            }
            if (uc is TongQuanView tq) tq.TaiLai(); // trang Tổng quan luôn tính lại số liệu khi mở
            vungNoiDung.Content = uc;
            txtTieuDeTrang.Text = tieuDe;
            txtMoTaTrang.Text = moTa;
            txtTrangThai.Text = "Đang ở: " + tieuDe;
        }

        private UserControl TaoTrang(string khoa)
        {
            switch (khoa)
            {
                case "TongQuan":
                    var tqv = new TongQuanView();
                    tqv.YeuCauMoTrang += TongQuan_YeuCauMoTrang;
                    tqv.YeuCauMoBaoGia += TongQuan_YeuCauMoBaoGia;
                    return tqv;
                case "DanhMuc": return new DanhMucView();
                case "TuVan":
                    var tv = new TuVanCauHinhView();
                    tv.YeuCauTaoBaoGia += TuVan_YeuCauTaoBaoGia;
                    return tv;
                case "BaoGia": return new BaoGiaView();
                case "NhapDuLieu": return new NhapDuLieuView();
                default: return new CaiDatView();
            }
        }

        /// <summary>Từ màn hình Tư vấn bấm "Tạo báo giá" → chuyển sang Báo giá và nạp cấu hình (luồng tại quầy, v2 mục 7).</summary>
        private void TuVan_YeuCauTaoBaoGia(object sender, TaoBaoGiaEventArgs e)
        {
            rbBaoGia.IsChecked = true;
            ((BaoGiaView)_trang["BaoGia"]).NapCauHinh(e.CauHinh, e.HoSo);
        }

        /// <summary>Bấm nút trên màn Tổng quan → mở trang xử lý tương ứng.</summary>
        private void TongQuan_YeuCauMoTrang(object sender, string trang)
        {
            bool quanLy = DuLieuMau.NguoiDungHienTai?.LaQuanLy == true;
            switch (trang)
            {
                case "DoiMatKhau": btnDoiMatKhau_Click(this, null); break;
                case "TuVan": rbTuVan.IsChecked = true; break;
                case "DanhMuc": rbDanhMuc.IsChecked = true; break;
                case "BaoGiaMoi": rbBaoGia.IsChecked = true; ((BaoGiaView)_trang["BaoGia"]).MoTabLap(); break;
                case "BaoGia": rbBaoGia.IsChecked = true; ((BaoGiaView)_trang["BaoGia"]).MoTabLichSu(); break;
                case "NhapDuLieu": if (quanLy) rbNhapDuLieu.IsChecked = true; break;
                case "CaiDat": if (quanLy) { rbCaiDat.IsChecked = true; ((CaiDatView)_trang["CaiDat"]).MoTabSaoLuu(); } break;
            }
        }

        private void TongQuan_YeuCauMoBaoGia(object sender, BaoGia bg)
        {
            rbBaoGia.IsChecked = true;
            ((BaoGiaView)_trang["BaoGia"]).MoBaoGia(bg);
        }

        private void btnDoiMatKhau_Click(object sender, RoutedEventArgs e)
        {
            if (DuLieuMau.NguoiDungHienTai == null) return;
            if (new DoiMatKhauWindow { Owner = this }.ShowDialog() == true && _trang.TryGetValue("TongQuan", out var uc))
                ((TongQuanView)uc).TaiLai(); // hết nhắc "mật khẩu mặc định"
        }

        private void btnDangXuat_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show(this, "Đăng xuất khỏi phần mềm?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;
            DuLieuMau.NguoiDungHienTai = null;
            YeuCauDangNhap(); // ẩn màn hình chính, hiện lại Đăng nhập
        }
    }
}
