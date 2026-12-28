using System.Windows;
using System.Windows.Input;
using Nhom6_QuanLyNhaSach.Commands;
using Nhom6_QuanLyNhaSach.Helpers;
using Nhom6_QuanLyNhaSach.Views;

namespace Nhom6_QuanLyNhaSach.ViewModels
{
    public class MainWindow_ViewModel : BaseViewModel
    {
        private object _currentView;
        public object CurrentView { get => _currentView; set { _currentView = value; OnPropertyChanged(); } }

        public string TenNhanVien => UserSession.TenNV ?? "Khách";
        public string VaiTroHienThi => $"Vai trò: {UserSession.VaiTro ?? "Chưa rõ"}";
        public string VaiTroGoc => UserSession.VaiTro ?? "";

        // Phân quyền Quản lý Nhà sách
        public bool IsQuanLy => VaiTroGoc == "Quản trị viên";
        public bool IsNhanVienKho => VaiTroGoc == "Nhân viên thủ kho";
        public bool IsNhanVienBanHang => VaiTroGoc == "Nhân viên bán hàng";

        public bool CanQuanLyHeThong => IsQuanLy;
        public bool CanNhapHang => IsQuanLy || IsNhanVienKho;
        public bool CanBanHang => IsQuanLy || IsNhanVienBanHang;
        public bool CanXemThongKe => IsQuanLy;

        public ICommand DangXuatCommand { get; set; }
        public ICommand OpenBanSachCommand { get; set; }
        public ICommand OpenDanhMucCommand { get; set; }
        public ICommand OpenSanPhamCommand { get; set; }
        public ICommand OpenHoaDonNhapCommand { get; set; }
        public ICommand OpenThongKeCommand { get; set; }
        public ICommand OpenReportCoBanCommand { get; set; }
        public ICommand OpenReportNangCaoCommand { get; set; }
        public ICommand OpenNhanVienCommand { get; set; }

        public MainWindow_ViewModel()
        {
            OpenSanPhamCommand = new RelayCommand(o => {
                CurrentView = new UCSanPham();
            });
            OpenNhanVienCommand = new RelayCommand(o => {
                CurrentView = new UCNhanVien();
            });
            OpenDanhMucCommand = new RelayCommand(o => {
                CurrentView = new UCDanhMuc();
            });
            OpenBanSachCommand = new RelayCommand(o => {
                CurrentView = new UCBanSach();
            });
            OpenHoaDonNhapCommand = new RelayCommand(o => {
                CurrentView = new UCHoaDonNhap();
            });
            OpenThongKeCommand = new RelayCommand(o => {
                CurrentView = new UCThongKe();
            });
            OpenReportCoBanCommand = new RelayCommand(o => {
                CurrentView = new UCReportCoBan();
            });
            OpenReportNangCaoCommand = new RelayCommand(o => {
                CurrentView = new UCReportNangCao();
            });

            DangXuatCommand = new RelayCommand(o => {
                var result = MessageBox.Show("Đăng xuất khỏi hệ thống?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    UserSession.MaNV = null; UserSession.TenNV = null; UserSession.VaiTro = null;
                    LoginWindow login = new LoginWindow();
                    login.Show();
                    Application.Current.MainWindow?.Close();
                    Application.Current.MainWindow = login;
                }
            });
        }
    }
}