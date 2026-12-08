using System.Windows;

namespace QuanLyLinhKienPC.Views
{
    /// <summary>Hộp thoại xác nhận dùng chung trước mọi thao tác xóa. Nút mặc định là "No" để tránh bấm Enter nhầm.</summary>
    public static class XacNhan
    {
        public static bool Xoa(DependencyObject noiGoi, string noiDung, string tieuDe = "Xác nhận xóa")
        {
            var owner = noiGoi == null ? null : Window.GetWindow(noiGoi);
            var kq = owner == null
                ? MessageBox.Show(noiDung + "\n\nThao tác này không hoàn tác được.", tieuDe, MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No)
                : MessageBox.Show(owner, noiDung + "\n\nThao tác này không hoàn tác được.", tieuDe, MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No);
            return kq == MessageBoxResult.Yes;
        }

        public static void KhongXoaDuoc(DependencyObject noiGoi, string lyDo)
        {
            var owner = noiGoi == null ? null : Window.GetWindow(noiGoi);
            if (owner == null) MessageBox.Show(lyDo, "Không xóa được", MessageBoxButton.OK, MessageBoxImage.Information);
            else MessageBox.Show(owner, lyDo, "Không xóa được", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
