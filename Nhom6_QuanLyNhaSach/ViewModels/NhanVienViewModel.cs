using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using Nhom6_QuanLyNhaSach.Commands;
using Nhom6_QuanLyNhaSach.Models;

namespace Nhom6_QuanLyNhaSach.ViewModels
{
    public class NhanVienViewModel : BaseViewModel
    {
        private static readonly Regex PhoneRegex = new Regex(@"^0\d{9,10}$");
        private static readonly Regex UsernameRegex = new Regex(@"^[a-zA-Z0-9_]{3,30}$");

        private ObservableCollection<NhanVien> _danhSachNhanVien;
        public ObservableCollection<NhanVien> DanhSachNhanVien { get => _danhSachNhanVien; set { _danhSachNhanVien = value; OnPropertyChanged(); } }

        private ObservableCollection<VaiTro> _danhSachVaiTro;
        public ObservableCollection<VaiTro> DanhSachVaiTro { get => _danhSachVaiTro; set { _danhSachVaiTro = value; OnPropertyChanged(); } }

        private NhanVien _selectedNhanVien;
        public NhanVien SelectedNhanVien
        {
            get => _selectedNhanVien;
            set
            {
                _selectedNhanVien = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsEditMode));
                if (_selectedNhanVien != null)
                {
                    MaNhanVien = _selectedNhanVien.MaNhanVien;
                    HoTen = _selectedNhanVien.HoTen;
                    IsMale = _selectedNhanVien.GioiTinh == "Nam";
                    NgaySinh = _selectedNhanVien.NgaySinh ?? DateTime.Now.AddYears(-20);
                    SoDienThoai = _selectedNhanVien.SoDienThoai;
                    DiaChi = _selectedNhanVien.DiaChi;
                    TenDangNhap = _selectedNhanVien.TenDangNhap;
                    TrangThai = _selectedNhanVien.TrangThai;
                    SelectedVaiTro = DanhSachVaiTro.FirstOrDefault(x => x.MaVaiTro == _selectedNhanVien.MaVaiTro);
                }
            }
        }

        public bool IsEditMode => SelectedNhanVien != null;

        // Tìm kiếm
        private string _tuKhoaTimKiem;
        public string TuKhoaTimKiem { get => _tuKhoaTimKiem; set { _tuKhoaTimKiem = value; OnPropertyChanged(); } }

        private VaiTro _loaiTimKiem;
        public VaiTro LoaiTimKiem { get => _loaiTimKiem; set { _loaiTimKiem = value; OnPropertyChanged(); } }

        // Form Fields
        private string _maNhanVien;
        public string MaNhanVien { get => _maNhanVien; set { _maNhanVien = value; OnPropertyChanged(); } }

        private string _hoTen;
        public string HoTen { get => _hoTen; set { _hoTen = value; OnPropertyChanged(); } }

        private bool _isMale = true;
        public bool IsMale { get => _isMale; set { _isMale = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsFemale)); } }
        public bool IsFemale { get => !_isMale; set { _isMale = !value; OnPropertyChanged(); OnPropertyChanged(nameof(IsMale)); } }

        private DateTime _ngaySinh = DateTime.Now.AddYears(-20);
        public DateTime NgaySinh { get => _ngaySinh; set { _ngaySinh = value; OnPropertyChanged(); } }

        private string _soDienThoai;
        public string SoDienThoai { get => _soDienThoai; set { _soDienThoai = value; OnPropertyChanged(); } }

        private string _diaChi;
        public string DiaChi { get => _diaChi; set { _diaChi = value; OnPropertyChanged(); } }

        private string _tenDangNhap;
        public string TenDangNhap { get => _tenDangNhap; set { _tenDangNhap = value; OnPropertyChanged(); } }

        private string _matKhauMoi;
        public string MatKhauMoi { get => _matKhauMoi; set { _matKhauMoi = value; OnPropertyChanged(); } } // Chỉ đổi mật khẩu khi có giá trị

        private bool _trangThai = true;
        public bool TrangThai { get => _trangThai; set { _trangThai = value; OnPropertyChanged(); } }

        private VaiTro _selectedVaiTro;
        public VaiTro SelectedVaiTro { get => _selectedVaiTro; set { _selectedVaiTro = value; OnPropertyChanged(); } }

        public ICommand TimKiemCommand { get; set; }
        public ICommand AddCommand { get; set; }
        public ICommand UpdateCommand { get; set; }
        public ICommand DeleteCommand { get; set; }
        public ICommand ClearFormCommand { get; set; }

        public NhanVienViewModel()
        {
            LoadData();

            TimKiemCommand = new RelayCommand(o => {
                using (var context = new QLNhaSachEntities())
                {
                    var query = context.NhanVien.Include("VaiTro").AsQueryable();

                    if (!string.IsNullOrWhiteSpace(TuKhoaTimKiem))
                    {
                        query = query.Where(x => x.HoTen.Contains(TuKhoaTimKiem) || x.SoDienThoai.Contains(TuKhoaTimKiem) || x.MaNhanVien.Contains(TuKhoaTimKiem));
                    }
                    
                    if (LoaiTimKiem != null && LoaiTimKiem.MaVaiTro > 0) // MaVaiTro = 0 cho tùy chọn "Tất cả"
                    {
                        query = query.Where(x => x.MaVaiTro == LoaiTimKiem.MaVaiTro);
                    }

                    DanhSachNhanVien = new ObservableCollection<NhanVien>(query.ToList());
                }
            });

            ClearFormCommand = new RelayCommand(o => {
                SelectedNhanVien = null;
                MaNhanVien = "";
                HoTen = "";
                IsMale = true;
                NgaySinh = DateTime.Now.AddYears(-20);
                SoDienThoai = "";
                DiaChi = "";
                TenDangNhap = "";
                MatKhauMoi = "";
                TrangThai = true;
                SelectedVaiTro = null;
            });

            AddCommand = new RelayCommand(o => {
                string ma = (MaNhanVien ?? "").Trim();
                string ten = (HoTen ?? "").Trim();
                string user = (TenDangNhap ?? "").Trim();
                string sdt = (SoDienThoai ?? "").Trim();

                if (string.IsNullOrWhiteSpace(ma) || string.IsNullOrWhiteSpace(ten) || SelectedVaiTro == null)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ Mã, Họ tên và Chọn Vai trò!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!UsernameRegex.IsMatch(user))
                {
                    MessageBox.Show("Tên đăng nhập phải từ 3–30 ký tự, chỉ gồm chữ/số/gạch dưới (không khoảng trắng)!", "Ràng buộc tài khoản", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!string.IsNullOrEmpty(sdt) && !PhoneRegex.IsMatch(sdt))
                {
                    MessageBox.Show("Số điện thoại không hợp lệ (bắt đầu bằng 0, gồm 10–11 chữ số)!", "Ràng buộc SĐT", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                int age = DateTime.Today.Year - NgaySinh.Year;
                if (age < 16 || age > 75)
                {
                    MessageBox.Show("Tuổi nhân viên phải nằm trong khoảng 16–75 tuổi!", "Ràng buộc ngày sinh", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(MatKhauMoi))
                {
                    var ok = MessageBox.Show("Bạn đang để trống mật khẩu — hệ thống sẽ gán mật khẩu mặc định '123456'.\nTiếp tục?",
                        "Cảnh báo bảo mật", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                    if (ok != MessageBoxResult.Yes) return;
                }

                try
                {
                    using (var context = new QLNhaSachEntities())
                    {
                        var checkExist = context.NhanVien.FirstOrDefault(x => x.MaNhanVien == ma || x.TenDangNhap == user);
                        if (checkExist != null)
                        {
                            MessageBox.Show("Mã nhân viên hoặc Tên đăng nhập đã tồn tại!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        var nv = new NhanVien
                        {
                            MaNhanVien = ma,
                            HoTen = ten,
                            GioiTinh = IsMale ? "Nam" : "Nữ",
                            NgaySinh = NgaySinh,
                            SoDienThoai = sdt,
                            DiaChi = DiaChi?.Trim(),
                            TenDangNhap = user,
                            MatKhau = string.IsNullOrWhiteSpace(MatKhauMoi) ? "123456" : MatKhauMoi,
                            TrangThai = TrangThai,
                            MaVaiTro = SelectedVaiTro.MaVaiTro
                        };

                        context.NhanVien.Add(nv);
                        context.SaveChanges();
                    }
                    LoadData();
                    ClearFormCommand.Execute(null);
                    MessageBox.Show("Thêm nhân viên thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi thêm nhân viên: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            });

            UpdateCommand = new RelayCommand(o => {
                if (SelectedNhanVien == null || SelectedVaiTro == null) return;
                
                try
                {
                    using (var context = new QLNhaSachEntities())
                    {
                        var id = SelectedNhanVien.MaNhanVien.Trim();
                        var nv = context.NhanVien.FirstOrDefault(x => x.MaNhanVien.Trim() == id);
                        if (nv != null)
                        {
                            // Kiểm tra trùng Tài khoản (TenDangNhap) ở nhân viên khác
                            if (!string.IsNullOrWhiteSpace(TenDangNhap))
                            {
                                var newUsername = TenDangNhap.Trim();
                                var dup = context.NhanVien.FirstOrDefault(x => x.TenDangNhap.Trim() == newUsername && x.MaNhanVien.Trim() != id);
                                if (dup != null)
                                {
                                    MessageBox.Show("Tài khoản (Tên đăng nhập) này đã được sử dụng bởi nhân viên khác!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                                    return;
                                }
                            }

                            nv.HoTen = HoTen?.Trim();
                            nv.GioiTinh = IsMale ? "Nam" : "Nữ";
                            nv.NgaySinh = NgaySinh;
                            nv.SoDienThoai = SoDienThoai?.Trim();
                            nv.DiaChi = DiaChi?.Trim();
                            nv.TenDangNhap = TenDangNhap?.Trim();
                            if (!string.IsNullOrWhiteSpace(MatKhauMoi))
                            {
                                nv.MatKhau = MatKhauMoi.Trim();
                            }
                            nv.TrangThai = TrangThai;
                            nv.MaVaiTro = SelectedVaiTro.MaVaiTro;

                            // Ép EF nhận diện là có thay đổi và sinh câu UPDATE
                            context.Entry(nv).State = System.Data.Entity.EntityState.Modified;

                            int rows = context.SaveChanges();
                            if (rows > 0)
                            {
                                MessageBox.Show("Cập nhật nhân viên thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                            }
                            else
                            {
                                MessageBox.Show("Cập nhật thành công! (Dữ liệu không có thay đổi so với hiện tại)", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                            }
                            LoadData();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy nhân viên cần cập nhật trong cơ sở dữ liệu!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi cập nhật: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            });

            DeleteCommand = new RelayCommand(o => {
                if (SelectedNhanVien == null) return;
                var res = MessageBox.Show($"Xác nhận xóa nhân viên {SelectedNhanVien.HoTen.Trim()}?", "Xóa", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (res == MessageBoxResult.Yes)
                {
                    using (var context = new QLNhaSachEntities())
                    {
                        var id = SelectedNhanVien.MaNhanVien.Trim();
                        var nv = context.NhanVien.FirstOrDefault(x => x.MaNhanVien.Trim() == id);
                        if (nv != null)
                        {
                            try
                            {
                                context.NhanVien.Remove(nv);
                                context.SaveChanges();
                                MessageBox.Show("Xóa nhân viên thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                                LoadData();
                                ClearFormCommand.Execute(null);
                            }
                            catch (Exception)
                            {
                                MessageBox.Show("Không thể xóa nhân viên này vì đang có ràng buộc dữ liệu hóa đơn.\nHãy chuyển Trạng thái thành Ngừng hoạt động thay thế.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy nhân viên cần xóa trong cơ sở dữ liệu!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            });
        }

        private void LoadData()
        {
            using (var context = new QLNhaSachEntities())
            {
                DanhSachNhanVien = new ObservableCollection<NhanVien>(context.NhanVien.Include("VaiTro").ToList());
                
                var listVaiTro = context.VaiTro.ToList();
                DanhSachVaiTro = new ObservableCollection<VaiTro>(listVaiTro);
                
                var listTimKiem = listVaiTro.ToList();
                listTimKiem.Insert(0, new VaiTro { MaVaiTro = 0, TenVaiTro = "-- Tất cả vai trò --" });
            }
        }
    }
}
