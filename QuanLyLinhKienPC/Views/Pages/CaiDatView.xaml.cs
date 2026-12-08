using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using QuanLyLinhKienPC.Data;
using QuanLyLinhKienPC.Models;
using QuanLyLinhKienPC.Services;

namespace QuanLyLinhKienPC.Views.Pages
{
    /// <summary>Màn hình Cài đặt (v2 mục 2.7): cửa hàng, thông số tính toán, hồ sơ nhu cầu, tài khoản, sao lưu.</summary>
    public partial class CaiDatView : UserControl
    {
        private ObservableCollection<PhanBoNganSach> _tyTrong = new();

        public CaiDatView()
        {
            InitializeComponent();
            if (DesignerProperties.GetIsInDesignMode(this)) return;

            txtTenCuaHang.Text = DuLieuMau.CaiDat.TenCuaHang;
            txtDiaChi.Text = DuLieuMau.CaiDat.DiaChi;
            txtSDTCuaHang.Text = DuLieuMau.CaiDat.SoDienThoai;
            HienLogo(DuLieuMau.CaiDat.Logo);

            txtVAT.Text = DuLieuMau.CaiDat.ThueVAT.ToString("0.##");
            sldTyLeCaoCap.Value = (double)DuLieuMau.CaiDat.TyLeCaoCap;
            txtHeSoNguon.Text = DuLieuMau.CaiDat.HeSoDuPhongNguon.ToString("0.0#");

            lstHoSo.ItemsSource = DuLieuMau.HoSo;
            lstHoSo.SelectedIndex = 0;

            cboVaiTro.ItemsSource = new[] { NguoiDung.QuanLy, NguoiDung.NhanVien };
            cboVaiTro.SelectedIndex = 1;
            dgTaiKhoan.ItemsSource = DuLieuMau.NguoiDung;
            dgPhanMem.ItemsSource = DuLieuMau.PhanMem;
            HienLanSaoLuuCuoi();
        }

        private static bool DocSo(string s, out decimal v)
            => decimal.TryParse((s ?? "").Trim().Replace(",", "."), NumberStyles.Number, CultureInfo.InvariantCulture, out v);

        // ============================================================ Cửa hàng
        private void btnChonLogo_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog { Filter = "Ảnh (*.png;*.jpg)|*.png;*.jpg;*.jpeg" };
            if (dlg.ShowDialog() != true) return;
            DuLieuMau.CaiDat.Logo = dlg.FileName;
            HienLogo(dlg.FileName);
        }

        private void HienLogo(string duongDan)
            => imgLogo.Source = !string.IsNullOrEmpty(duongDan) && File.Exists(duongDan) ? new BitmapImage(new Uri(duongDan)) : null;

        private void ChiNhapSo_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e) => KiemTraNhap.ChiChoSo(e);
        private void ChiDanSo_Pasting(object sender, DataObjectPastingEventArgs e) => KiemTraNhap.ChiChoDanSo(e);

        private void btnLuuCuaHang_Click(object sender, RoutedEventArgs e)
        {
            if (txtTenCuaHang.Text.Trim().Length == 0) { MessageBox.Show("Tên cửa hàng không được trống."); return; }
            if (!KiemTraNhap.LaSoDienThoai(txtSDTCuaHang.Text)) { MessageBox.Show(KiemTraNhap.LoiSoDienThoai); txtSDTCuaHang.Focus(); return; }
            DuLieuMau.CaiDat.TenCuaHang = txtTenCuaHang.Text.Trim();
            DuLieuMau.CaiDat.DiaChi = txtDiaChi.Text.Trim();
            DuLieuMau.CaiDat.SoDienThoai = txtSDTCuaHang.Text.Trim();
            MessageBox.Show("Đã lưu thông tin cửa hàng.", "Cài đặt");
        }

        // ============================================================ Thông số tính toán
        private void btnLuuThongSo_Click(object sender, RoutedEventArgs e)
        {
            if (!DocSo(txtVAT.Text, out var vat) || vat < 0 || vat > 100) { MessageBox.Show("VAT phải trong khoảng 0–100%."); return; }
            if (!DocSo(txtHeSoNguon.Text, out var heSo) || heSo < 1) { MessageBox.Show("Hệ số dự phòng nguồn phải ≥ 1."); return; }
            DuLieuMau.CaiDat.ThueVAT = vat;
            DuLieuMau.CaiDat.TyLeCaoCap = (decimal)sldTyLeCaoCap.Value;
            DuLieuMau.CaiDat.HeSoDuPhongNguon = heSo;
            MessageBox.Show("Đã lưu thông số tính toán. Lần đề xuất sau sẽ dùng giá trị mới.", "Cài đặt");
        }

        // ============================================================ Hồ sơ nhu cầu
        private HoSoNhuCau HoSoChon => lstHoSo.SelectedItem as HoSoNhuCau;

        private void lstHoSo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var hs = HoSoChon; if (hs == null) return;
            txtTenHoSo.Text = hs.TenHoSo;
            txtMoTaHoSo.Text = hs.MoTa;
            chkCanVGARoi.IsChecked = hs.CanVGARoi;
            txtRAMToiThieu.Text = hs.RAMToiThieuGB.ToString();
            txtSSDToiThieu.Text = hs.SSDToiThieuGB.ToString();
            txtDiemCPU.Text = hs.DiemCPUToiThieu.ToString();
            txtDiemVGA.Text = hs.DiemVGAToiThieu.ToString();

            string[] nhom = { "CPU", "MAIN", "RAM", "VGA", "SSD", "PSU", "CASE" };
            _tyTrong = new ObservableCollection<PhanBoNganSach>(nhom.Select(n => new PhanBoNganSach
            {
                MaNhom = n,
                TenNhom = n == "CASE" ? "Case + Tản nhiệt" : DuLieuMau.TenNhom(n),
                TyLe = hs.TyTrong.TryGetValue(n, out var t) ? t : 0
            }));
            dgTyTrong.ItemsSource = _tyTrong;
            CapNhatTongTyLe();
        }

        private void dgTyTrong_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
            => Dispatcher.BeginInvoke(new Action(CapNhatTongTyLe));

        private void CapNhatTongTyLe()
        {
            decimal tong = _tyTrong.Sum(x => x.TyLe);
            txtTongTyLe.Text = $"Tổng: {tong:0.##}%" + (tong == 100 ? " ✓" : " (phải bằng 100%)");
            txtTongTyLe.Foreground = (System.Windows.Media.Brush)FindResource(tong == 100 ? "BrOk" : "BrErr");
        }

        private void btnLuuHoSo_Click(object sender, RoutedEventArgs e)
        {
            var hs = HoSoChon; if (hs == null) return;
            // Tổng tỷ lệ = 100 kiểm tra ở ứng dụng (v2 mục 5.2)
            if (_tyTrong.Sum(x => x.TyLe) != 100) { MessageBox.Show("Tổng tỷ trọng phải bằng 100%."); return; }
            if (_tyTrong.Any(x => x.TyLe < 0 || x.TyLe > 100)) { MessageBox.Show("Mỗi tỷ lệ phải trong khoảng 0–100."); return; }
            if (!int.TryParse(txtRAMToiThieu.Text, out int ram) || !int.TryParse(txtSSDToiThieu.Text, out int ssd)
                || !int.TryParse(txtDiemCPU.Text, out int dCpu) || !int.TryParse(txtDiemVGA.Text, out int dVga))
            { MessageBox.Show("Yêu cầu tối thiểu phải là số nguyên."); return; }
            if (dCpu is < 0 or > 100 || dVga is < 0 or > 100) { MessageBox.Show("Điểm hiệu năng dùng thang 0–100."); return; }

            hs.TenHoSo = txtTenHoSo.Text.Trim();
            hs.MoTa = txtMoTaHoSo.Text.Trim();
            hs.CanVGARoi = chkCanVGARoi.IsChecked == true;
            hs.RAMToiThieuGB = ram; hs.SSDToiThieuGB = ssd; hs.DiemCPUToiThieu = dCpu; hs.DiemVGAToiThieu = dVga;
            foreach (var t in _tyTrong) hs.TyTrong[t.MaNhom] = t.TyLe;
            lstHoSo.Items.Refresh();
            MessageBox.Show("Đã lưu hồ sơ. Chạy lại đề xuất để thấy kết quả thay đổi.", "Cài đặt");
        }

        private void btnThemHoSo_Click(object sender, RoutedEventArgs e)
        {
            var hs = new HoSoNhuCau
            {
                MaHoSo = $"HS{DuLieuMau.HoSo.Count + 1:00}", TenHoSo = "Hồ sơ mới", MoTa = "",
                TyTrong = new() { ["CPU"] = 30, ["MAIN"] = 15, ["RAM"] = 15, ["VGA"] = 20, ["SSD"] = 10, ["PSU"] = 5, ["CASE"] = 5 }
            };
            DuLieuMau.HoSo.Add(hs);
            lstHoSo.Items.Refresh();
            lstHoSo.SelectedItem = hs;
        }

        // ============================================================ Tài khoản
        private NguoiDung TaiKhoanChon => dgTaiKhoan.SelectedItem as NguoiDung;

        private void dgTaiKhoan_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TaiKhoanChon is not NguoiDung nd) return;
            txtTenDN.Text = nd.TenDangNhap; txtHoTenND.Text = nd.HoTen; cboVaiTro.SelectedItem = nd.VaiTro;
        }

        private void btnThemTK_Click(object sender, RoutedEventArgs e)
        {
            string tk = txtTenDN.Text.Trim();
            if (tk.Length == 0 || txtHoTenND.Text.Trim().Length == 0 || pwdMatKhau.Password.Length < 6)
            { MessageBox.Show("Nhập tên đăng nhập, họ tên và mật khẩu ít nhất 6 ký tự (giả định độ dài tối thiểu)."); return; }
            if (DuLieuMau.NguoiDung.Any(x => x.TenDangNhap.Equals(tk, StringComparison.OrdinalIgnoreCase)))
            { MessageBox.Show("Tên đăng nhập đã tồn tại."); return; }
            var nd = new NguoiDung { MaND = $"ND{DuLieuMau.NguoiDung.Count + 1:00}", TenDangNhap = tk, HoTen = txtHoTenND.Text.Trim(), VaiTro = (string)cboVaiTro.SelectedItem };
            nd.DatMatKhau(pwdMatKhau.Password);
            DuLieuMau.NguoiDung.Add(nd);
            dgTaiKhoan.Items.Refresh();
            pwdMatKhau.Clear();
        }

        private void btnKhoaTK_Click(object sender, RoutedEventArgs e)
        {
            if (TaiKhoanChon is not NguoiDung nd) { MessageBox.Show("Chọn một tài khoản."); return; }
            if (nd == DuLieuMau.NguoiDungHienTai) { MessageBox.Show("Không thể tự khóa tài khoản đang đăng nhập."); return; }
            nd.DangHoatDong = !nd.DangHoatDong;
            dgTaiKhoan.Items.Refresh();
        }

        private void btnDatLaiMK_Click(object sender, RoutedEventArgs e)
        {
            if (TaiKhoanChon is not NguoiDung nd) { MessageBox.Show("Chọn một tài khoản."); return; }
            if (pwdMatKhau.Password.Length < 6) { MessageBox.Show("Nhập mật khẩu mới (ít nhất 6 ký tự) vào ô Mật khẩu."); return; }
            nd.DatMatKhau(pwdMatKhau.Password);
            pwdMatKhau.Clear();
            MessageBox.Show($"Đã đặt lại mật khẩu cho {nd.TenDangNhap}.");
        }

        private void btnXoaTK_Click(object sender, RoutedEventArgs e)
        {
            if (TaiKhoanChon is not NguoiDung nd) { MessageBox.Show("Chọn một tài khoản."); return; }
            if (nd == DuLieuMau.NguoiDungHienTai) { XacNhan.KhongXoaDuoc(this, "Không thể xóa tài khoản đang đăng nhập."); return; }
            if (nd.LaQuanLy && DuLieuMau.NguoiDung.Count(x => x.LaQuanLy && x.DangHoatDong && x != nd) == 0)
            { XacNhan.KhongXoaDuoc(this, "Phải còn ít nhất một tài khoản Quản lý đang hoạt động."); return; }
            // v2 mục 2.1: tài khoản cũ được giữ để truy vết báo giá → đã lập báo giá thì chỉ được Khóa
            int soBG = DuLieuMau.BaoGia.Count(b => b.MaND == nd.MaND);
            if (soBG > 0)
            {
                XacNhan.KhongXoaDuoc(this, $"Tài khoản {nd.TenDangNhap} đã lập {soBG} báo giá nên phải giữ lại để truy vết.\nHãy dùng nút \"Khóa / Mở khóa\".");
                return;
            }
            if (!XacNhan.Xoa(this, $"Xóa tài khoản {nd.TenDangNhap} ({nd.HoTen})?")) return;
            DuLieuMau.NguoiDung.Remove(nd);
            dgTaiKhoan.Items.Refresh();
            txtTenDN.Clear(); txtHoTenND.Clear(); pwdMatKhau.Clear();
        }

        // ============================================================ Xóa dữ liệu (giả định)
        private void btnXoaLichSuGia_Click(object sender, RoutedEventArgs e)
        {
            if (dpXoaLichSuGia.SelectedDate is not DateTime moc) { MessageBox.Show("Chọn ngày."); return; }
            int n = DuLieuMau.LichSuGia.Count(x => x.NgayThayDoi.Date < moc.Date);
            if (n == 0) { txtKetQuaXoa.Text = "Không có dòng lịch sử giá nào trước ngày này."; return; }
            if (!XacNhan.Xoa(this, $"Xóa {n} dòng lịch sử giá trước ngày {moc:dd/MM/yyyy}?")) return;
            DuLieuMau.LichSuGia.RemoveAll(x => x.NgayThayDoi.Date < moc.Date);
            txtKetQuaXoa.Text = $"Đã xóa {n} dòng lịch sử giá.";
        }

        private void btnXoaBaoGiaHetHan_Click(object sender, RoutedEventArgs e)
        {
            if (dpXoaBaoGia.SelectedDate is not DateTime moc) { MessageBox.Show("Chọn ngày."); return; }
            var ds = DuLieuMau.BaoGia.Where(b => b.TrangThai == BaoGia.HetHan && b.NgayBaoGia.Date < moc.Date).ToList();
            if (ds.Count == 0) { txtKetQuaXoa.Text = "Không có báo giá hết hạn nào trước ngày này."; return; }
            if (!XacNhan.Xoa(this, $"Xóa {ds.Count} báo giá Hết hạn lập trước ngày {moc:dd/MM/yyyy}?")) return;
            foreach (var b in ds) DuLieuMau.BaoGia.Remove(b);
            txtKetQuaXoa.Text = $"Đã xóa {ds.Count} báo giá hết hạn. Mở lại tab Lịch sử báo giá và bấm Tìm để thấy danh sách mới.";
        }

        private void btnXoaLKChuaPhanNhom_Click(object sender, RoutedEventArgs e)
        {
            var ds = DuLieuMau.LinhKien.Where(x => x.DaAn && string.IsNullOrEmpty(x.MaNhom)
                                                && !DuLieuMau.BaoGia.Any(b => b.ChiTiet.Any(c => c.MaLK == x.MaLK))).ToList();
            if (ds.Count == 0) { txtKetQuaXoa.Text = "Không có linh kiện nào thỏa điều kiện."; return; }
            if (!XacNhan.Xoa(this, $"Xóa {ds.Count} linh kiện chưa phân nhóm:\n" + string.Join("\n", ds.Take(10).Select(x => $"- {x.MaLK} {x.TenLK}")))) return;
            foreach (var lk in ds) { DuLieuMau.LinhKien.Remove(lk); DuLieuMau.LichSuGia.RemoveAll(x => x.MaLK == lk.MaLK); }
            txtKetQuaXoa.Text = $"Đã xóa {ds.Count} linh kiện.";
        }

        private void txtGoXacNhan_TextChanged(object sender, TextChangedEventArgs e)
            => btnXoaToanBo.IsEnabled = txtGoXacNhan.Text.Trim() == "XOA";

        private void btnXoaToanBo_Click(object sender, RoutedEventArgs e)
        {
            if (!XacNhan.Xoa(this, $"Xóa TOÀN BỘ {DuLieuMau.BaoGia.Count} báo giá và {DuLieuMau.LichSuGia.Count} dòng lịch sử giá?", "Xác nhận lần cuối")) return;
            // TODO khi nối CSDL: DELETE trong một transaction, xóa ChiTietBaoGia trước rồi tới BaoGia
            DuLieuMau.BaoGia.Clear();
            DuLieuMau.LichSuGia.Clear();
            txtGoXacNhan.Clear();
            txtKetQuaXoa.Text = "Đã xóa toàn bộ báo giá và lịch sử giá.";
        }

        // ============================================================ Sao lưu
        // ============================================================ PHẦN MỀM
        private void btnThemPhanMem_Click(object sender, RoutedEventArgs e)
        {
            int so = DuLieuMau.PhanMem.Count + 1;
            while (DuLieuMau.PhanMem.Any(p => p.MaPM == $"PM{so:00}")) so++;
            var pm = new PhanMem { MaPM = $"PM{so:00}", TenPM = "Phần mềm mới", RAMToiThieuGB = 8 };
            DuLieuMau.PhanMem.Add(pm);
            dgPhanMem.Items.Refresh();
            dgPhanMem.SelectedItem = pm;
            dgPhanMem.ScrollIntoView(pm);
        }

        private void btnXoaPhanMem_Click(object sender, RoutedEventArgs e)
        {
            if (dgPhanMem.SelectedItem is not PhanMem pm) { MessageBox.Show("Chọn một phần mềm."); return; }
            if (!XacNhan.Xoa(this, $"Xóa phần mềm {pm.TenPM}? (Màn Tư vấn sẽ không còn ô tick này.)")) return;
            DuLieuMau.PhanMem.Remove(pm);
            dgPhanMem.Items.Refresh();
        }

        // ============================================================ SAO LƯU
        /// <summary>Gọi từ màn Tổng quan ("Chưa sao lưu dữ liệu...") → mở thẳng tab Sao lưu.</summary>
        public void MoTabSaoLuu()
        {
            tabSaoLuu.IsSelected = true;
            HienLanSaoLuuCuoi();
        }

        private void HienLanSaoLuuCuoi()
            => txtLanSaoLuuCuoi.Text = DuLieuMau.CaiDat.LanSaoLuuCuoi is DateTime t
                ? $"Lần sao lưu gần nhất: {t:dd/MM/yyyy HH:mm}" : "Chưa sao lưu lần nào.";

        private void btnSaoLuu_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new SaveFileDialog { Title = "Lưu bản sao lưu", Filter = "Bản sao lưu (*.zip)|*.zip", FileName = SaoLuuService.TenFileGoiY() };
            if (dlg.ShowDialog() != true) return;
            try
            {
                var (soBanGhi, soAnh) = SaoLuuService.SaoLuu(dlg.FileName);
                long kb = (new FileInfo(dlg.FileName).Length + 1023) / 1024;
                txtKetQuaSaoLuu.Text = $"Đã sao lưu {soBanGhi} bản ghi, {soAnh} ảnh ({kb:N0} KB) vào {dlg.FileName}.";
                HienLanSaoLuuCuoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không sao lưu được: " + ex.Message, "Sao lưu", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnPhucHoi_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog { Title = "Chọn bản sao lưu", Filter = "Bản sao lưu (*.zip)|*.zip" };
            if (dlg.ShowDialog() != true) return;
            BanSaoLuu ban;
            try { ban = SaoLuuService.Doc(dlg.FileName); }
            catch (Exception ex)
            {
                MessageBox.Show("File không dùng được: " + ex.Message, "Phục hồi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (MessageBox.Show(Window.GetWindow(this),
                    $"Thay TOÀN BỘ dữ liệu hiện tại bằng bản sao lưu lúc {ban.ThoiGian:dd/MM/yyyy HH:mm}?\n" +
                    $"({ban.LinhKien.Count} linh kiện, {ban.BaoGia.Count} báo giá, {ban.NguoiDung.Count} tài khoản)\n\n" +
                    "Dữ liệu hiện tại sẽ được tự sao lưu trước. Phục hồi xong phải đăng nhập lại.",
                    "Xác nhận phục hồi", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) != MessageBoxResult.Yes)
                return;
            try
            {
                string tuDong = SaoLuuService.KhoiPhuc(dlg.FileName);
                MessageBox.Show(Window.GetWindow(this), $"Đã phục hồi dữ liệu.\nBản tự sao lưu trước khi phục hồi: {tuDong}\n\nHãy đăng nhập lại.",
                                "Phục hồi", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không phục hồi được: " + ex.Message, "Phục hồi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            // Tài khoản / dữ liệu đã thay → đăng nhập lại để mọi trang được tạo mới với dữ liệu vừa phục hồi
            DuLieuMau.NguoiDungHienTai = null;
            (Window.GetWindow(this) as MainWindow)?.YeuCauDangNhap();
        }
    }
}
