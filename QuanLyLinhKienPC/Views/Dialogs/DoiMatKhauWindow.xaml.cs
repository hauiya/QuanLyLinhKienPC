using System.Windows;
using QuanLyLinhKienPC.Data;
using QuanLyLinhKienPC.Models;

namespace QuanLyLinhKienPC.Views.Dialogs
{
    /// <summary>
    /// Hộp thoại tự đổi mật khẩu của người đang đăng nhập (lấy từ PCManagement).
    /// Quy tắc: phải nhập đúng mật khẩu hiện tại, mật khẩu mới ≥ 6 ký tự, khác mật khẩu cũ, nhập lại khớp.
    /// Lưu lại bằng SHA-256 + salt mới (NguoiDung.DatMatKhau) như v2 mục 2.1.
    /// </summary>
    public partial class DoiMatKhauWindow : Window
    {
        private readonly NguoiDung _nd;

        public DoiMatKhauWindow()
        {
            InitializeComponent();
            _nd = DuLieuMau.NguoiDungHienTai;
            txtTaiKhoan.Text = _nd == null ? "" : $"Tài khoản: {_nd.TenDangNhap} – {_nd.HoTen}";
            Loaded += (s, e) => pwdCu.Focus();
        }

        private void btnDoi_Click(object sender, RoutedEventArgs e)
        {
            string cu = pwdCu.Password, moi = pwdMoi.Password, lai = pwdNhapLai.Password;
            if (_nd == null) { txtLoi.Text = "Chưa đăng nhập."; return; }
            if (!_nd.KiemTraMatKhau(cu)) { txtLoi.Text = "Mật khẩu hiện tại không đúng."; pwdCu.Clear(); pwdCu.Focus(); return; }
            if (moi.Length < 6) { txtLoi.Text = "Mật khẩu mới phải có ít nhất 6 ký tự."; pwdMoi.Focus(); return; }
            if (moi.Length > 100) { txtLoi.Text = "Mật khẩu tối đa 100 ký tự."; pwdMoi.Focus(); return; }
            if (moi == cu) { txtLoi.Text = "Mật khẩu mới phải khác mật khẩu hiện tại."; pwdMoi.Focus(); return; }
            if (moi != lai) { txtLoi.Text = "Nhập lại mật khẩu mới không khớp."; pwdNhapLai.Clear(); pwdNhapLai.Focus(); return; }

            _nd.DatMatKhau(moi); // TODO khi nối CSDL: cập nhật MatKhauHash, Salt rồi SaveChanges
            MessageBox.Show(this, "Đã đổi mật khẩu. Lần đăng nhập sau dùng mật khẩu mới.", "Đổi mật khẩu",
                            MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
        }
    }
}
