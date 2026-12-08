using System.Windows;
using QuanLyLinhKienPC.Models;

namespace QuanLyLinhKienPC.Views.Dialogs
{
    public partial class ChonLinhKienWindow : Window
    {
        private readonly List<LinhKien> _nguon;
        private readonly List<LinhKien> _tatCa;

        public LinhKien LinhKienDuocChon { get; private set; }
        /// <summary>true khi người dùng bấm "Bỏ món của nhóm này" (dùng ở chế độ Tự ghép/đổi linh kiện).</summary>
        public bool BoChon { get; private set; }

        /// <summary>Hàm khởi tạo không tham số để Visual Studio Designer mở được.</summary>
        public ChonLinhKienWindow() : this("Chọn linh kiện", new List<LinhKien>(), false) { }

        /// <param name="tatCa">Nếu khác null: hiện ô "Hiện cả món không tương thích" (để demo lỗi đỏ như v2 mục 9.2).</param>
        public ChonLinhKienWindow(string tieuDe, List<LinhKien> danhSach, bool choPhepBoChon, List<LinhKien> tatCa = null)
        {
            InitializeComponent();
            _nguon = danhSach;
            _tatCa = tatCa;
            if (tatCa != null) chkHienTatCa.Visibility = Visibility.Visible;
            txtTieuDe.Text = tieuDe;
            Title = tieuDe;
            btnBoChon.Visibility = choPhepBoChon ? Visibility.Visible : Visibility.Collapsed;
            dgDanhSach.ItemsSource = _nguon;
            if (_nguon.Count == 0) txtTieuDe.Text += " — không có món nào phù hợp";
        }

        private void Loc_Changed(object sender, RoutedEventArgs e)
        {
            if (dgDanhSach == null) return;
            var nguon = chkHienTatCa.IsChecked == true && _tatCa != null ? _tatCa : _nguon;
            string k = txtTim.Text.Trim();
            dgDanhSach.ItemsSource = k.Length == 0 ? nguon
                : nguon.Where(x => x.TenLK.Contains(k, StringComparison.OrdinalIgnoreCase)
                                 || x.MaLK.Contains(k, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        private void btnChon_Click(object sender, RoutedEventArgs e)
        {
            if (dgDanhSach.SelectedItem is not LinhKien lk)
            {
                MessageBox.Show("Chọn một linh kiện trong danh sách.", Title);
                return;
            }
            LinhKienDuocChon = lk;
            DialogResult = true;
        }

        private void dgDanhSach_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (dgDanhSach.SelectedItem != null) btnChon_Click(sender, e);
        }

        private void btnBoChon_Click(object sender, RoutedEventArgs e)
        {
            BoChon = true;
            DialogResult = true;
        }
    }
}
