using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace QuanLyLinhKienPC.Models
{
    /// <summary>
    /// Lớp cơ sở báo cho giao diện WPF biết khi một thuộc tính đổi giá trị (INotifyPropertyChanged),
    /// nhờ vậy DataGrid/TextBlock đang Binding sẽ tự cập nhật.
    /// </summary>
    public abstract class ObservableObject : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string ten = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(ten));

        protected bool Set<T>(ref T truong, T giaTri, [CallerMemberName] string ten = null)
        {
            if (EqualityComparer<T>.Default.Equals(truong, giaTri)) return false;
            truong = giaTri;
            OnPropertyChanged(ten);
            return true;
        }
    }
}
