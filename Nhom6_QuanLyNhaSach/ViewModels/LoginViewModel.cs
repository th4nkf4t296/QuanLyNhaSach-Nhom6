using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Nhom6_QuanLyNhaSach.Commands;
using Nhom6_QuanLyNhaSach.Helpers; // Gọi PasswordBoxHelper và UserSession từ đây
using Nhom6_QuanLyNhaSach.Views;

namespace Nhom6_QuanLyNhaSach.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private string _username;
        public string Username { get => _username; set { _username = value; OnPropertyChanged(); } }

        private string _password;
        public string Password { get => _password; set { _password = value; OnPropertyChanged(); } }

        public ICommand LoginCommand { get; set; }

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(o => {
                if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                try
                {
                    using (var context = new Nhom6_QuanLyNhaSach.Models.QLNhaSachEntities())
                    {
                        var nv = context.NhanVien.Include("VaiTro").FirstOrDefault(x => x.TenDangNhap == Username && x.MatKhau == Password && x.TrangThai == true);
                        if (nv != null)
                        {
                            UserSession.MaNV = nv.MaNhanVien;
                            UserSession.TenNV = nv.HoTen;
                            UserSession.VaiTro = nv.VaiTro?.TenVaiTro ?? "Unknown";

                            Nhom6_QuanLyNhaSach.Views.MainWindow main = new Nhom6_QuanLyNhaSach.Views.MainWindow();
                            main.Show();
                            Application.Current.MainWindow?.Close();
                            Application.Current.MainWindow = main;
                        }
                        else
                        {
                            MessageBox.Show("Tài khoản hoặc mật khẩu không chính xác, hoặc tài khoản đã bị khóa!", "Lỗi đăng nhập", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            });
        }
    }
}