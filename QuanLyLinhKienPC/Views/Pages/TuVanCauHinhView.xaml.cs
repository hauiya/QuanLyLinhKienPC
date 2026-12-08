using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using QuanLyLinhKienPC.Data;
using QuanLyLinhKienPC.Models;
using QuanLyLinhKienPC.Services;
using QuanLyLinhKienPC.Views.Controls;
using QuanLyLinhKienPC.Views.Dialogs;

namespace QuanLyLinhKienPC.Views.Pages
{
    public class TaoBaoGiaEventArgs : EventArgs
    {
        public CauHinh CauHinh { get; init; }
        public HoSoNhuCau HoSo { get; init; }
    }

    /// <summary>
    /// Màn hình Tư vấn cấu hình (v2 mục 2.3, 3.2–3.4, 7):
    /// nhập ngân sách + hồ sơ → 2 phương án Khuyến nghị / Nâng cấp (chỉnh theo yêu cầu nhóm 08/12);
    /// đổi từng linh kiện; tự ghép; ngân sách thấp → cảnh báo.
    /// </summary>
    public partial class TuVanCauHinhView : UserControl
    {
        public event EventHandler<TaoBaoGiaEventArgs> YeuCauTaoBaoGia;

        public TuVanCauHinhView()
        {
            InitializeComponent();
            if (DesignerProperties.GetIsInDesignMode(this)) return; // trong Designer chỉ vẽ giao diện

            cotNangCap.TieuDe = "NÂNG CẤP"; cotNangCap.MoTa = "Linh kiện tốt hơn, đắt hơn Khuyến nghị khoảng 20–30%";
            CheDoTuGhep(false);

            foreach (var cot in new[] { cotKhuyenNghi, cotNangCap })
            {
                cot.YeuCauDoiLinhKien += Cot_YeuCauDoiLinhKien;
                cot.YeuCauTaoBaoGia += Cot_YeuCauTaoBaoGia;
                cot.HienThi(null, null, thongBaoKhiTrong: "Bấm \"Đề xuất phương án\" để bắt đầu");
            }

            foreach (var pm in DuLieuMau.PhanMem) pm.DaChon = false;
            icPhanMem.ItemsSource = DuLieuMau.PhanMem;
            cboHoSo.ItemsSource = DuLieuMau.HoSo;
            cboHoSo.SelectedIndex = 2; // Game AAA (kịch bản demo v2 mục 9.2)
        }

        private HoSoNhuCau HoSo => cboHoSo.SelectedItem as HoSoNhuCau;

        /// <summary>
        /// Hồ sơ dùng để tính: hồ sơ đã chọn gộp với các phần mềm khách dùng (mỗi tiêu chí lấy mức cao nhất).
        /// Không tick phần mềm nào → chính là hồ sơ đã chọn, kết quả tư vấn như cũ.
        /// </summary>
        private HoSoNhuCau HoSoTuVan => HoSo?.GopPhanMem(DuLieuMau.PhanMem.Where(p => p.DaChon));

        private void PhanMem_Changed(object sender, RoutedEventArgs e) => cboHoSo_SelectionChanged(sender, null);

        private static bool DocTien(string s, out decimal giaTri)
            => decimal.TryParse(s.Replace(".", "").Replace(",", "").Replace(" ", ""), NumberStyles.Number, CultureInfo.InvariantCulture, out giaTri);

        private void txtNganSach_LostFocus(object sender, RoutedEventArgs e)
        {
            if (DocTien(txtNganSach.Text, out var v)) txtNganSach.Text = v.ToString("N0");
        }

        private void cboHoSo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var hs = HoSoTuVan;
            txtPhanMem.Text = hs == null ? "" :
                $"Phần mềm tiêu biểu: {HoSo.MoTa}.  Yêu cầu{(hs == HoSo ? "" : " (đã gộp phần mềm khách dùng)")}: RAM ≥ {hs.RAMToiThieuGB} GB, SSD ≥ {hs.SSDToiThieuGB} GB, " +
                $"điểm CPU ≥ {hs.DiemCPUToiThieu}" + (hs.CanVGARoi ? $", cần VGA rời (điểm ≥ {hs.DiemVGAToiThieu}" + (hs.VRAMToiThieuGB > 0 ? $", VRAM ≥ {hs.VRAMToiThieuGB} GB)" : ")") : ", không cần VGA rời");
        }

        private decimal _nganSach;

        private void btnDeXuat_Click(object sender, RoutedEventArgs e)
        {
            if (HoSo == null) { MessageBox.Show("Chọn hồ sơ nhu cầu."); return; }
            var hs = HoSoTuVan; // hồ sơ + phần mềm khách dùng
            if (!DocTien(txtNganSach.Text, out var nganSach) || nganSach <= 0)
            {
                MessageBox.Show("Ngân sách phải là số tiền lớn hơn 0.", "Ngân sách không hợp lệ", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtNganSach.Focus();
                return;
            }
            _nganSach = nganSach;
            CheDoTuGhep(false);

            var kq = TuVanService.Tinh(hs, nganSach);
            bdCanhBao.Visibility = Visibility.Collapsed;
            if (kq.ReNhat == null)
            {
                cotKhuyenNghi.HienThi(null, hs, thongBaoKhiTrong: "Kho không đủ linh kiện đạt yêu cầu tối thiểu của hồ sơ này");
                cotNangCap.HienThi(null, hs, thongBaoKhiTrong: "—");
                return;
            }

            // ---- Khuyến nghị: tổng ≤ ngân sách. Ngân sách thấp → không hiện danh sách, chỉ báo cần thêm bao nhiêu
            if (kq.ThieuNganSach)
            {
                decimal thieu = kq.ReNhat.TongTien - nganSach;
                txtCanhBao.Text = $"Ngân sách {nganSach:N0} đ chưa đủ cho hồ sơ \"{hs.TenHoSo}\". " +
                                  $"Cần thêm ít nhất {thieu:N0} đ (cấu hình rẻ nhất đạt yêu cầu có giá {kq.ReNhat.TongTien:N0} đ).";
                bdCanhBao.Visibility = Visibility.Visible;
                cotKhuyenNghi.HienThi(null, hs, thongBaoKhiTrong:
                    $"Vượt ngân sách.\nCần thêm {thieu:N0} đ\nđể có cấu hình Khuyến nghị\n(giá {kq.ReNhat.TongTien:N0} đ)");
            }
            else cotKhuyenNghi.HienThi(kq.KhuyenNghi, hs);

            // ---- Nâng cấp: luôn hiện danh sách (để tư vấn upsale) kèm số tiền cần thêm so với ngân sách
            if (kq.NangCap == null)
                cotNangCap.HienThi(null, hs, thongBaoKhiTrong:
                    "Cấu hình Khuyến nghị đã dùng linh kiện tốt nhất kho đang có cho nhu cầu này.\nChưa có phương án nâng cấp.");
            else
                cotNangCap.HienThi(kq.NangCap, hs, kq.KhuyenNghi);
            CapNhatChenhLech();
        }

        private void CapNhatChenhLech()
        {
            var kn = cotKhuyenNghi.CauHinh;
            if (kn != null && kn.Muc != "Tự ghép")
                cotKhuyenNghi.DatChenhLech(kn.TongTien <= _nganSach
                    ? $"Còn dư {_nganSach - kn.TongTien:N0} đ so với ngân sách" : $"Vượt ngân sách {kn.TongTien - _nganSach:N0} đ");

            var nc = cotNangCap.CauHinh;
            if (nc == null) { cotNangCap.DatChenhLech(""); return; }
            string phanTram = kn != null && kn.TongTien > 0 ? $" (+{(nc.TongTien / kn.TongTien - 1) * 100:0}% so với Khuyến nghị)" : "";
            cotNangCap.DatChenhLech(nc.TongTien > _nganSach
                ? $"Cần thêm {nc.TongTien - _nganSach:N0} đ so với ngân sách{phanTram}"
                : $"Trong ngân sách{phanTram}");
        }

        /// <summary>Tự ghép: chỉ hiện cột Tự ghép, ẩn cột Nâng cấp.</summary>
        private void CheDoTuGhep(bool bat)
        {
            cotNangCap.Visibility = bat ? Visibility.Collapsed : Visibility.Visible;
            colNangCap.Width = bat ? new GridLength(0) : new GridLength(1, GridUnitType.Star);
            colKhe.Width = new GridLength(bat ? 0 : 16);
            cotKhuyenNghi.TieuDe = bat ? "TỰ GHÉP" : "KHUYẾN NGHỊ";
            cotKhuyenNghi.MoTa = bat ? "Nhấp đúp từng dòng để chọn linh kiện" : "Tốt nhất trong ngân sách, không vượt ngân sách";
        }

        private void btnTuGhep_Click(object sender, RoutedEventArgs e)
        {
            // Chế độ tự ghép: bắt đầu từ cấu hình trống, nhân viên tự chọn từng món
            bdCanhBao.Visibility = Visibility.Collapsed;
            DocTien(txtNganSach.Text, out _nganSach);
            CheDoTuGhep(true);
            cotKhuyenNghi.HienThi(new CauHinh { Muc = "Tự ghép", NganSach = _nganSach }, HoSoTuVan);
            CapNhatTuGhep();
        }

        /// <summary>
        /// Tự ghép bắt đầu từ cấu hình Khuyến nghị đang hiện (giống "Ghép thủ công" từ một phương án của PCManagement):
        /// nhân viên chỉ cần đổi vài món theo ý khách thay vì chọn lại từ đầu. Vẫn chỉ hiện cột Tự ghép.
        /// </summary>
        private void btnGhepTiep_Click(object sender, RoutedEventArgs e)
        {
            var kn = cotKhuyenNghi.CauHinh;
            if (kn == null || kn.Trong || kn.Muc != "Khuyến nghị")
            {
                MessageBox.Show("Bấm \"Đề xuất phương án\" trước để có cấu hình Khuyến nghị.", "Tự ghép từ Khuyến nghị",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            bdCanhBao.Visibility = Visibility.Collapsed;
            var ch = DeXuatService.Sao(kn);
            ch.Muc = "Tự ghép"; ch.NganSach = _nganSach;
            CheDoTuGhep(true);
            cotKhuyenNghi.HienThi(ch, HoSoTuVan);
            CapNhatTuGhep();
        }

        /// <summary>Ở chế độ Tự ghép: báo còn dư hoặc vượt bao nhiêu so với ngân sách.</summary>
        private void CapNhatTuGhep()
        {
            var ch = cotKhuyenNghi.CauHinh;
            if (ch == null || _nganSach <= 0) { cotKhuyenNghi.DatChenhLech(""); return; }
            decimal du = _nganSach - ch.TongTien;
            cotKhuyenNghi.DatChenhLech(du >= 0 ? $"Còn dư {du:N0} đ so với ngân sách" : $"Vượt ngân sách {-du:N0} đ");
        }

        private void Cot_YeuCauDoiLinhKien(object sender, string maNhom)
        {
            var cot = (CotCauHinh)sender;
            if (cot.CauHinh == null) return;

            // Danh sách thay thế chỉ gồm món tương thích với phần còn lại, xếp theo giá
            var ds = DeXuatService.DanhSachThayThe(cot.CauHinh, maNhom);
            var dlg = new ChonLinhKienWindow($"Chọn {DuLieuMau.TenNhom(maNhom)} (chỉ hiện món tương thích)", ds, choPhepBoChon: true,
                                           tatCa: DeXuatService.DungDuoc(maNhom).OrderBy(x => x.GiaBan).ToList())
            { Owner = Window.GetWindow(this) };
            if (dlg.ShowDialog() != true) return;

            if (dlg.BoChon) cot.CauHinh.LinhKien.Remove(maNhom);
            else cot.CauHinh.LinhKien[maNhom] = dlg.LinhKienDuocChon;

            // Tổng tiền và trạng thái tương thích cập nhật ngay
            var soSanh = cot == cotKhuyenNghi ? null : cotKhuyenNghi.CauHinh;
            cot.HienThi(cot.CauHinh, HoSoTuVan, soSanh);
            if (cot.CauHinh.Muc == "Tự ghép") { CapNhatTuGhep(); return; }
            if (cot == cotKhuyenNghi && cotNangCap.CauHinh != null) cotNangCap.HienThi(cotNangCap.CauHinh, HoSoTuVan, cot.CauHinh);
            CapNhatChenhLech();
        }

        private void Cot_YeuCauTaoBaoGia(object sender, EventArgs e)
        {
            var cot = (CotCauHinh)sender;
            YeuCauTaoBaoGia?.Invoke(this, new TaoBaoGiaEventArgs { CauHinh = cot.CauHinh, HoSo = HoSo });
        }
    }
}
