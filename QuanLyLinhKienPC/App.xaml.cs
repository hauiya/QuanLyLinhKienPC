using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using QuanLyLinhKienPC.Views;

namespace QuanLyLinhKienPC
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // Hiển thị số tiền kiểu Việt Nam: 25.000.000 (dấu chấm ngăn cách hàng nghìn)
            var vi = new CultureInfo("vi-VN");
            Thread.CurrentThread.CurrentCulture = vi;
            Thread.CurrentThread.CurrentUICulture = vi;
            FrameworkElement.LanguageProperty.OverrideMetadata(typeof(FrameworkElement),
                new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(vi.IetfLanguageTag)));
            base.OnStartup(e);

            // Cách khởi động (theo yêu cầu nhóm 08/12):
            // 1. Tạo và mở màn hình chính trước, rồi ẩn đi.
            // 2. Hiện cửa sổ Đăng nhập dạng hộp thoại.
            // 3. Đăng nhập đúng → hiện lại màn hình chính; bấm Thoát/đóng → tắt ứng dụng.
            var main = new MainWindow();
            MainWindow = main;
            main.Show();
            main.Hide();
            main.YeuCauDangNhap();
        }
    }
}
