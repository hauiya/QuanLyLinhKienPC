using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using QuanLyLinhKienPC.Data;
using QuanLyLinhKienPC.Models;
using QuanLyLinhKienPC.Services;

namespace QuanLyLinhKienPC.Views.Controls
{
    /// <summary>Một cột phương án cấu hình: danh sách linh kiện, tổng tiền, trạng thái tương thích.</summary>
    public partial class CotCauHinh : UserControl
    {
        public CauHinh CauHinh { get; private set; }

        /// <summary>Người dùng nhấp đúp một dòng → muốn đổi linh kiện của nhóm này.</summary>
        public event EventHandler<string> YeuCauDoiLinhKien;
        public event EventHandler YeuCauTaoBaoGia;

        public CotCauHinh()
        {
            InitializeComponent();
        }

        public string TieuDe { get => txtTieuDe.Text; set => txtTieuDe.Text = value; }
        public string MoTa { get => txtMoTa.Text; set => txtMoTa.Text = value; }

        /// <summary>Hiển thị cấu hình. soSanh = cấu hình Khuyến nghị để tô màu các món khác nhau.</summary>
        public void HienThi(CauHinh ch, HoSoNhuCau hoSo, CauHinh soSanh = null, string thongBaoKhiTrong = null)
        {
            CauHinh = ch;
            if (ch == null)
            {
                dgLinhKien.ItemsSource = null;
                txtTrong.Text = thongBaoKhiTrong ?? "Không có phương án phù hợp";
                txtTrong.Visibility = Visibility.Visible;
                txtTongTien.Text = "—";
                txtChenhLech.Text = "";
                DatTrangThai(Brushes.Gray, "Chưa có", null);
                btnTaoBaoGia.IsEnabled = false;
                return;
            }

            txtTrong.Visibility = Visibility.Collapsed;
            var dong = CauHinh.CacNhom
                .Where(n => n != "VGA" || hoSo == null || hoSo.CanVGARoi || ch.Lay("VGA") != null || ch.Muc == "Tự ghép")
                .Select(n => new DongCauHinh
                {
                    MaNhom = n,
                    TenNhom = DuLieuMau.TenNhom(n),
                    LinhKien = ch.Lay(n),
                    KhacMucKhac = soSanh != null && soSanh.Lay(n)?.MaLK != ch.Lay(n)?.MaLK
                }).ToList();
            dgLinhKien.ItemsSource = dong;
            txtTongTien.Text = $"{ch.TongTien:N0} đ";

            // Kiểm tra tương thích chạy lại mỗi khi hiển thị (v2 mục 2.4)
            var kq = CompatibilityEngine.KiemTra(ch, hoSo);
            if (ch.Trong) DatTrangThai(Brushes.Gray, "Trống", null);
            else if (kq.Any(k => k.MucDo == MucDo.Loi)) DatTrangThai((Brush)FindResource("BrErr"), "Có lỗi", kq);
            else if (kq.Any()) DatTrangThai((Brush)FindResource("BrWarn"), "Cảnh báo", kq);
            else DatTrangThai((Brush)FindResource("BrOk"), "Hợp lệ", kq);

            // Cấu hình còn lỗi đỏ thì không tạo được báo giá
            btnTaoBaoGia.IsEnabled = !ch.Trong && !kq.Any(k => k.MucDo == MucDo.Loi);
        }

        public void DatChenhLech(string text) => txtChenhLech.Text = text;

        private void DatTrangThai(Brush mau, string chu, List<KetQuaKiemTra> kq)
        {
            elTuongThich.Fill = mau;
            txtTuongThich.Text = chu;
            txtTuongThich.Foreground = mau;
            pnlTuongThich.ToolTip = kq == null ? null
                : kq.Count == 0 ? "Tất cả quy tắc R1–R9 đều đạt."
                : string.Join(Environment.NewLine, kq.Select(k => k.ToString()));
        }

        private void dgLinhKien_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (dgLinhKien.SelectedItem is DongCauHinh d)
                YeuCauDoiLinhKien?.Invoke(this, d.MaNhom);
        }

        private void btnTaoBaoGia_Click(object sender, RoutedEventArgs e) => YeuCauTaoBaoGia?.Invoke(this, EventArgs.Empty);
    }
}
