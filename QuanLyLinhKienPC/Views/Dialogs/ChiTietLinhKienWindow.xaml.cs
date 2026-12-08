using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using QuanLyLinhKienPC.Data;
using QuanLyLinhKienPC.Models;

namespace QuanLyLinhKienPC.Views.Dialogs
{
    public enum CheDoChiTiet { Xem, Them, Sua }

    /// <summary>Một dòng thông số để sửa trên DataGrid.</summary>
    public class CapThongSo
    {
        public string Khoa { get; set; }
        public string GiaTri { get; set; }
    }

    public partial class ChiTietLinhKienWindow : Window
    {
        /// <summary>Các cột thông số của từng bảng con (v2 mục 5.1). Socket của tản nhiệt = bảng TanNhiet_Socket.</summary>
        private static readonly Dictionary<string, string[]> ThongSoTheoNhom = new()
        {
            ["CPU"] = new[] { "Socket", "DoiCPU", "SoNhan", "TDP", "CoIGPU", "KemTanNhiet", "DiemHieuNang" },
            ["MAIN"] = new[] { "Socket", "Chipset", "FormFactor", "LoaiRAM", "SoKheRAM", "RAMToiDaGB", "SoKheM2", "SoCongSATA" },
            ["RAM"] = new[] { "LoaiRAM", "DungLuongGB", "SoThanh", "BusMHz" },
            ["VGA"] = new[] { "VRAMGB", "ChieuDaiMM", "TDP", "SoDauNguonPhu", "DiemHieuNang" },
            ["SSD"] = new[] { "GiaoTiep", "DungLuongGB" },
            ["PSU"] = new[] { "CongSuatW", "SoDauPCIe", "ChuanHieuSuat" },
            ["CASE"] = new[] { "FormFactorToiDa", "VGAToiDaMM", "TanNhietToiDaMM" },
            ["TAN"] = new[] { "Loai", "ChieuCaoMM", "Socket" },
            ["MH"] = Array.Empty<string>(),
            ["PK"] = Array.Empty<string>(),
        };

        private readonly LinhKien _lk;
        private readonly CheDoChiTiet _cheDo;
        private ObservableCollection<CapThongSo> _thongSo = new();

        /// <summary>Linh kiện sau khi lưu (dùng khi Thêm).</summary>
        public LinhKien KetQua { get; private set; }

        public ChiTietLinhKienWindow() : this(null, CheDoChiTiet.Them) { }

        public ChiTietLinhKienWindow(LinhKien lk, CheDoChiTiet cheDo)
        {
            InitializeComponent();
            _cheDo = cheDo;
            _lk = lk;

            cboNhom.ItemsSource = DuLieuMau.Nhom;
            cboHang.ItemsSource = DuLieuMau.LinhKien.Select(x => x.MaHang).Distinct().OrderBy(x => x).ToList();
            dgThongSo.ItemsSource = _thongSo;

            bool quanLy = DuLieuMau.NguoiDungHienTai?.LaQuanLy ?? true;
            // Nhân viên không xem giá nhập (v2 mục 2.1)
            if (!quanLy) { lblGiaNhap.Visibility = Visibility.Collapsed; txtGiaNhap.Visibility = Visibility.Collapsed; }

            if (lk == null)
            {
                txtTieuDe.Text = "Thêm linh kiện mới";
                dpNgayCapNhat.SelectedDate = DateTime.Today;
                cboNhom.SelectedIndex = 0;
            }
            else
            {
                NapDuLieu(lk);
                txtTieuDe.Text = cheDo == CheDoChiTiet.Sua ? $"Sửa linh kiện {lk.MaLK}" : lk.TenLK;
                txtMaLK.IsReadOnly = true; // không sửa khóa chính
            }

            if (cheDo == CheDoChiTiet.Xem) KhoaNhap();
        }

        private void NapDuLieu(LinhKien lk)
        {
            txtMaLK.Text = lk.MaLK;
            txtPartNumber.Text = lk.PartNumber;
            txtTenLK.Text = lk.TenLK;
            cboNhom.SelectedItem = DuLieuMau.Nhom.FirstOrDefault(n => n.MaNhom == lk.MaNhom);
            cboHang.Text = lk.MaHang;
            txtGiaBan.Text = lk.GiaBan.ToString("N0");
            txtGiaNhap.Text = lk.GiaNhap?.ToString("N0");
            txtBaoHanh.Text = lk.BaoHanhThang.ToString();
            txtSoLuongTon.Text = lk.SoLuongTon.ToString();
            dpNgayCapNhat.SelectedDate = lk.NgayCapNhatGia;
            txtAnh.Text = lk.Anh;
            chkDaAn.IsChecked = lk.DaAn;
            HienAnh(lk.Anh);

            _thongSo = new ObservableCollection<CapThongSo>(lk.ThongSo.Select(kv => new CapThongSo { Khoa = kv.Key, GiaTri = kv.Value }));
            dgThongSo.ItemsSource = _thongSo;
            dgLichSuGia.ItemsSource = DuLieuMau.LichSuGia.Where(x => x.MaLK == lk.MaLK).OrderByDescending(x => x.NgayThayDoi).ToList();
        }

        private void KhoaNhap()
        {
            foreach (var tb in new[] { txtMaLK, txtPartNumber, txtTenLK, txtGiaBan, txtGiaNhap, txtBaoHanh, txtSoLuongTon, txtAnh })
                tb.IsReadOnly = true;
            cboNhom.IsEnabled = cboHang.IsEnabled = chkDaAn.IsEnabled = btnChonAnh.IsEnabled = false;
            dgThongSo.IsReadOnly = true;
            btnLuu.Visibility = Visibility.Collapsed;
        }

        private void cboNhom_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // Khi thêm mới: đổi nhóm → điền sẵn tên các thông số của nhóm đó
            if (_cheDo != CheDoChiTiet.Them || cboNhom.SelectedItem is not NhomLinhKien n) return;
            _thongSo = new ObservableCollection<CapThongSo>(ThongSoTheoNhom[n.MaNhom].Select(k => new CapThongSo { Khoa = k, GiaTri = "" }));
            dgThongSo.ItemsSource = _thongSo;
        }

        private void btnChonAnh_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog { Filter = "Ảnh (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg" };
            if (dlg.ShowDialog() != true) return;
            // v2 mục 5: CSDL chỉ lưu đường dẫn tương đối trong thư mục Images (việc chép file: làm khi nối CSDL)
            txtAnh.Text = Path.Combine("Images", Path.GetFileName(dlg.FileName));
            HienAnh(dlg.FileName);
        }

        private void HienAnh(string duongDan)
        {
            imgAnh.Source = null;
            txtAnhTrong.Visibility = Visibility.Visible;
            if (string.IsNullOrWhiteSpace(duongDan)) return;
            string day = Path.IsPathRooted(duongDan) ? duongDan : Path.Combine(AppContext.BaseDirectory, duongDan);
            if (!File.Exists(day)) return;
            imgAnh.Source = new BitmapImage(new Uri(day));
            txtAnhTrong.Visibility = Visibility.Collapsed;
        }

        private static bool DocSo(string s, out decimal v)
            => decimal.TryParse((s ?? "").Replace(".", "").Replace(",", "").Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out v);

        private void btnLuu_Click(object sender, RoutedEventArgs e)
        {
            // ---- Kiểm tra dữ liệu nhập
            string ma = txtMaLK.Text.Trim();
            if (ma.Length == 0 || txtTenLK.Text.Trim().Length == 0 || cboNhom.SelectedItem == null)
            { Bao("Mã, tên và nhóm là bắt buộc."); return; }
            if (_cheDo == CheDoChiTiet.Them && DuLieuMau.LinhKien.Any(x => x.MaLK.Equals(ma, StringComparison.OrdinalIgnoreCase)))
            { Bao("Mã linh kiện đã tồn tại."); return; }
            if (!DocSo(txtGiaBan.Text, out var giaBan) || giaBan < 0) { Bao("Giá bán phải là số ≥ 0."); return; }
            decimal? giaNhap = null;
            if (!string.IsNullOrWhiteSpace(txtGiaNhap.Text))
            {
                if (!DocSo(txtGiaNhap.Text, out var gn) || gn < 0) { Bao("Giá nhập phải là số ≥ 0."); return; }
                giaNhap = gn;
            }
            int.TryParse(txtBaoHanh.Text, out int baoHanh);
            int.TryParse(txtSoLuongTon.Text, out int ton);
            if (baoHanh < 0 || ton < 0) { Bao("Bảo hành và số lượng tồn không được âm."); return; }

            var lk = _lk ?? new LinhKien { MaLK = ma };
            // Đổi giá → ghi lịch sử giá + ngày cập nhật giá
            if (_lk != null && _lk.GiaBan != giaBan)
            {
                DuLieuMau.LichSuGia.Add(new LichSuGia { MaLK = ma, GiaCu = _lk.GiaBan, GiaMoi = giaBan, NgayThayDoi = DateTime.Now, Nguon = "Tay" });
                lk.NgayCapNhatGia = DateTime.Today;
            }
            if (_lk == null) lk.NgayCapNhatGia = DateTime.Today;

            lk.PartNumber = txtPartNumber.Text.Trim();
            lk.TenLK = txtTenLK.Text.Trim();
            lk.MaNhom = ((NhomLinhKien)cboNhom.SelectedItem).MaNhom;
            lk.MaHang = cboHang.Text.Trim();
            lk.GiaBan = giaBan;
            if (txtGiaNhap.Visibility == Visibility.Visible) lk.GiaNhap = giaNhap;
            lk.BaoHanhThang = baoHanh;
            lk.SoLuongTon = ton;
            lk.Anh = txtAnh.Text.Trim();
            lk.DaAn = chkDaAn.IsChecked == true;
            lk.ThongSo = _thongSo.Where(t => !string.IsNullOrWhiteSpace(t.GiaTri)).ToDictionary(t => t.Khoa, t => t.GiaTri.Trim());

            KetQua = lk;
            DialogResult = true;
        }

        private void Bao(string s) => MessageBox.Show(s, "Dữ liệu chưa hợp lệ", MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}
