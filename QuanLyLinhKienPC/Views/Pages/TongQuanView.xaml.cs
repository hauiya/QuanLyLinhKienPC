using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using QuanLyLinhKienPC.Data;
using QuanLyLinhKienPC.Models;
using QuanLyLinhKienPC.Services;

namespace QuanLyLinhKienPC.Views.Pages
{
    /// <summary>
    /// Màn hình Tổng quan (lấy từ Dashboard của PCManagement, GĐ7):
    /// lời chào, 6 thẻ số liệu, việc cần chú ý (bấm để đi tới màn xử lý), 5 báo giá gần đây, lối tắt.
    /// MainWindow gọi TaiLai() mỗi lần mở trang nên số liệu luôn mới.
    /// </summary>
    public partial class TongQuanView : UserControl
    {
        /// <summary>Yêu cầu MainWindow mở một trang: "TuVan", "BaoGia", "NhapDuLieu", "CaiDat", "DanhMuc" hoặc "DoiMatKhau".</summary>
        public event EventHandler<string> YeuCauMoTrang;
        /// <summary>Yêu cầu MainWindow mở một báo giá cũ ở màn Báo giá.</summary>
        public event EventHandler<BaoGia> YeuCauMoBaoGia;

        public TongQuanView()
        {
            InitializeComponent();
            if (DesignerProperties.GetIsInDesignMode(this)) return;
            TaiLai();
        }

        public void TaiLai()
        {
            var nd = DuLieuMau.NguoiDungHienTai;
            int gio = DateTime.Now.Hour;
            string buoi = gio < 11 ? "Chào buổi sáng" : gio < 14 ? "Chào buổi trưa" : gio < 18 ? "Chào buổi chiều" : "Chào buổi tối";
            txtLoiChao.Text = $"{buoi}, {nd?.HoTen}!";
            txtNgay.Text = DateTime.Today.ToString("dddd, dd/MM/yyyy");
            // Nhân viên không vào được Nhập dữ liệu → ẩn lối tắt
            btnNhapBangGia.Visibility = nd?.LaQuanLy == true ? Visibility.Visible : Visibility.Collapsed;

            var sl = TongQuanService.Tinh(nd);
            txtSoLinhKien.Text = sl.SoLinhKien.ToString("N0");
            txtHetHang.Text = $"{sl.SoLinhKienHetHang} hết hàng";
            txtBaoGiaTuan.Text = sl.SoBaoGiaTuanNay.ToString("N0");
            txtChoPhanHoi.Text = $"{sl.SoBaoGiaChoPhanHoi} báo giá đã gửi > {TongQuanService.SoNgayNhacGoiLai} ngày chưa chốt";
            txtDoanhSo.Text = $"{sl.DoanhSoChotThangNay:N0} đ";
            txtSoChot.Text = $"{sl.SoBaoGiaChotThangNay} báo giá khách chốt";
            txtSoHoSo.Text = sl.SoHoSoNhuCau.ToString();
            txtSoPhanMem.Text = $"{DuLieuMau.PhanMem.Count} phần mềm khách hay dùng";
            txtDoiGia.Text = sl.SoLanDoiGia7Ngay.ToString();
            var lanNhap = DuLieuMau.LanNhapFile.OrderByDescending(l => l.ThoiGian).FirstOrDefault();
            txtLanNhapCuoi.Text = lanNhap == null ? "Chưa nhập file lần nào" : $"Nhập file gần nhất: {lanNhap.ThoiGian:dd/MM/yyyy HH:mm}";
            txtSaoLuu.Text = sl.LanSaoLuuCuoi?.ToString("dd/MM HH:mm") ?? "Chưa có";

            icViec.ItemsSource = sl.ViecCanChuY;
            txtKhongCoViec.Visibility = sl.ViecCanChuY.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

            dgBaoGiaGanDay.ItemsSource = sl.BaoGiaGanDay;
            txtChuaCoBaoGia.Visibility = sl.BaoGiaGanDay.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void btnXuLy_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.DataContext is ViecCanChuY v) YeuCauMoTrang?.Invoke(this, v.Trang);
        }

        private void dgBaoGiaGanDay_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (dgBaoGiaGanDay.SelectedItem is BaoGia bg) YeuCauMoBaoGia?.Invoke(this, bg);
        }

        private void btnTuVan_Click(object sender, RoutedEventArgs e) => YeuCauMoTrang?.Invoke(this, "TuVan");
        private void btnBaoGiaMoi_Click(object sender, RoutedEventArgs e) => YeuCauMoTrang?.Invoke(this, "BaoGiaMoi");
        private void btnNhapBangGia_Click(object sender, RoutedEventArgs e) => YeuCauMoTrang?.Invoke(this, "NhapDuLieu");
        private void btnTaiLai_Click(object sender, RoutedEventArgs e) => TaiLai();
    }
}
