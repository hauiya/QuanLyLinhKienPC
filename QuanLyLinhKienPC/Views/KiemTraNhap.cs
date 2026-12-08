using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

namespace QuanLyLinhKienPC.Views
{
    /// <summary>Kiểm tra dữ liệu nhập dùng chung (số điện thoại, email) – theo yêu cầu nhóm ngày 08/12.</summary>
    public static class KiemTraNhap
    {
        /// <summary>Đúng 10 chữ số (giả định: số di động Việt Nam bắt đầu bằng 0).</summary>
        public static bool LaSoDienThoai(string s) => Regex.IsMatch(s ?? "", @"^0\d{9}$");

        /// <summary>Email phải có đuôi @gmail.com.</summary>
        public static bool LaGmail(string s) => Regex.IsMatch(s ?? "", @"^[A-Za-z0-9._%+-]+@gmail\.com$", RegexOptions.IgnoreCase);

        public const string LoiSoDienThoai = "Số điện thoại phải gồm đúng 10 chữ số và bắt đầu bằng 0.";
        public const string LoiEmail = "Email chưa đúng định dạng";

        /// <summary>Chặn gõ ký tự không phải số (gắn vào PreviewTextInput).</summary>
        public static void ChiChoSo(TextCompositionEventArgs e) => e.Handled = !e.Text.All(char.IsDigit);

        /// <summary>Chặn dán chuỗi có ký tự không phải số (gắn vào DataObject.Pasting).</summary>
        public static void ChiChoDanSo(DataObjectPastingEventArgs e)
        {
            var text = e.DataObject.GetDataPresent(DataFormats.UnicodeText) ? e.DataObject.GetData(DataFormats.UnicodeText) as string : null;
            if (text == null || !text.All(char.IsDigit)) e.CancelCommand();
        }
    }
}
