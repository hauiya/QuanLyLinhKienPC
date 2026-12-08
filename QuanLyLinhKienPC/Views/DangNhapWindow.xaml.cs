using System.Windows;
using QuanLyLinhKienPC.Data;

namespace QuanLyLinhKienPC.Views
{
    /// <summary>
    /// Màn hình Đăng nhập (v2 mục 2.1 và 7): tên đăng nhập, mật khẩu, thông báo lỗi khi sai.
    /// Mật khẩu so sánh qua hàm băm SHA-256 + salt; tài khoản bị khóa thì không đăng nhập được.
    /// Mở dạng hộp thoại (ShowDialog) từ MainWindow: đúng → DialogResult = true; Thoát → false.
    /// </summary>
    public partial class DangNhapWindow : Window
    {
        public DangNhapWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e) => txtTenDangNhap.Focus();

        private string MatKhauDangNhap => chkHienMatKhau.IsChecked == true ? txtMatKhauHien.Text : pwdMatKhau.Password;

        private void chkHienMatKhau_Changed(object sender, RoutedEventArgs e)
        {
            if (chkHienMatKhau.IsChecked == true)
            {
                txtMatKhauHien.Text = pwdMatKhau.Password;
                txtMatKhauHien.Visibility = Visibility.Visible;
                pwdMatKhau.Visibility = Visibility.Collapsed;
            }
            else
            {
                pwdMatKhau.Password = txtMatKhauHien.Text;
                pwdMatKhau.Visibility = Visibility.Visible;
                txtMatKhauHien.Visibility = Visibility.Collapsed;
            }
        }

        private void btnDangNhap_Click(object sender, RoutedEventArgs e)
        {
            string tenDN = txtTenDangNhap.Text.Trim();
            string matKhau = MatKhauDangNhap;

            if (tenDN.Length == 0 || matKhau.Length == 0)
            {
                txtLoi.Text = "Vui lòng nhập tên đăng nhập và mật khẩu.";
                return;
            }

            // TODO khi nối CSDL: thay bằng truy vấn bảng NguoiDung qua EF Core
            var nd = DuLieuMau.NguoiDung.FirstOrDefault(x =>
                string.Equals(x.TenDangNhap, tenDN, StringComparison.OrdinalIgnoreCase));

            if (nd == null || !nd.KiemTraMatKhau(matKhau))
            {
                txtLoi.Text = "Tên đăng nhập hoặc mật khẩu không đúng.";
                pwdMatKhau.Clear(); txtMatKhauHien.Clear();
                return;
            }
            if (!nd.DangHoatDong)
            {
                txtLoi.Text = "Tài khoản đã bị khóa. Liên hệ Quản lý để mở lại.";
                return;
            }

            DuLieuMau.NguoiDungHienTai = nd;
            DialogResult = true; // báo cho màn hình chính biết đã đăng nhập đúng

        }

        private void btnThoat_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
