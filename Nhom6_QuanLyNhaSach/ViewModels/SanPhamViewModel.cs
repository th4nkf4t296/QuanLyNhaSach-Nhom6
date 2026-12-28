using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using Nhom6_QuanLyNhaSach.Commands;
using Nhom6_QuanLyNhaSach.Models;

namespace Nhom6_QuanLyNhaSach.ViewModels
{
    public class SanPhamViewModel : BaseViewModel
    {
        private ObservableCollection<SanPham> _danhSachSanPham;
        public ObservableCollection<SanPham> DanhSachSanPham { get => _danhSachSanPham; set { _danhSachSanPham = value; OnPropertyChanged(); } }

        private ObservableCollection<LoaiSanPham> _danhSachLoai;
        public ObservableCollection<LoaiSanPham> DanhSachLoai { get => _danhSachLoai; set { _danhSachLoai = value; OnPropertyChanged(); } }

        private ObservableCollection<NhaCungCap> _danhSachNCC;
        public ObservableCollection<NhaCungCap> DanhSachNCC { get => _danhSachNCC; set { _danhSachNCC = value; OnPropertyChanged(); } }

        private SanPham _selectedSanPham;
        public SanPham SelectedSanPham
        {
            get => _selectedSanPham;
            set
            {
                _selectedSanPham = value;
                OnPropertyChanged();
                if (_selectedSanPham != null)
                {
                    MaSanPham = _selectedSanPham.MaSanPham;
                    TenSanPham = _selectedSanPham.TenSanPham;
                    SelectedLoai = DanhSachLoai?.FirstOrDefault(x => x.MaLoai == _selectedSanPham.MaLoai);
                    SelectedNCC = DanhSachNCC?.FirstOrDefault(x => x.MaNCC == _selectedSanPham.MaNCC);
                    TacGia = _selectedSanPham.TacGia;
                    NamXuatBan = _selectedSanPham.NamXuatBan?.ToString();
                    DonViTinh = _selectedSanPham.DonViTinh;
                    GiaNhap = _selectedSanPham.GiaNhap;
                    GiaBan = _selectedSanPham.GiaBan;
                    HinhAnh = _selectedSanPham.HinhAnh;
                }
            }
        }

        private string _maSanPham; public string MaSanPham { get => _maSanPham; set { _maSanPham = value; OnPropertyChanged(); } }
        private string _tenSanPham; public string TenSanPham { get => _tenSanPham; set { _tenSanPham = value; OnPropertyChanged(); } }
        private LoaiSanPham _selectedLoai; public LoaiSanPham SelectedLoai { get => _selectedLoai; set { _selectedLoai = value; OnPropertyChanged(); } }
        private NhaCungCap _selectedNCC; public NhaCungCap SelectedNCC { get => _selectedNCC; set { _selectedNCC = value; OnPropertyChanged(); } }
        private string _tacGia; public string TacGia { get => _tacGia; set { _tacGia = value; OnPropertyChanged(); } }
        private string _namXuatBan; public string NamXuatBan { get => _namXuatBan; set { _namXuatBan = value; OnPropertyChanged(); } }
        private string _donViTinh; public string DonViTinh { get => _donViTinh; set { _donViTinh = value; OnPropertyChanged(); } }
        private decimal _giaNhap; public decimal GiaNhap { get => _giaNhap; set { _giaNhap = value; OnPropertyChanged(); } }
        private decimal _giaBan; public decimal GiaBan { get => _giaBan; set { _giaBan = value; OnPropertyChanged(); } }
        private string _hinhAnh; public string HinhAnh { get => _hinhAnh; set { _hinhAnh = value; OnPropertyChanged(); } }

        private string _tuKhoaTimKiem; public string TuKhoaTimKiem { get => _tuKhoaTimKiem; set { _tuKhoaTimKiem = value; OnPropertyChanged(); } }
        private LoaiSanPham _loaiTimKiem; public LoaiSanPham LoaiTimKiem { get => _loaiTimKiem; set { _loaiTimKiem = value; OnPropertyChanged(); } }

        public ICommand AddCommand { get; set; }
        public ICommand UpdateCommand { get; set; }
        public ICommand DeleteCommand { get; set; }
        public ICommand ChonAnhCommand { get; set; }
        public ICommand TimKiemCommand { get; set; }

        public SanPhamViewModel()
        {
            LoadData();

            AddCommand = new RelayCommand(_ => ExecuteSave(isUpdate: false));
            UpdateCommand = new RelayCommand(_ => ExecuteSave(isUpdate: true));

            DeleteCommand = new RelayCommand(_ =>
            {
                if (SelectedSanPham == null) return;
                var ok = MessageBox.Show(
                    $"Bạn chắc chắn muốn ngưng bán / xóa sách '{SelectedSanPham.TenSanPham}' ({SelectedSanPham.MaSanPham})?",
                    "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (ok != MessageBoxResult.Yes) return;

                try
                {
                    using (var context = new QLNhaSachEntities())
                    {
                        var sp = context.SanPham.Find(SelectedSanPham.MaSanPham);
                        if (sp != null)
                        {
                            sp.TrangThai = false;
                            context.SaveChanges();
                        }
                    }
                    LoadData();
                    ClearForm();
                    MessageBox.Show("Đã ẩn sản phẩm khỏi danh mục đang bán.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa sản phẩm: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            });

            TimKiemCommand = new RelayCommand(_ =>
            {
                using (var context = new QLNhaSachEntities())
                {
                    var query = context.SanPham.Include("LoaiSanPham").Include("NhaCungCap").Where(x => x.TrangThai == true).AsQueryable();
                    if (!string.IsNullOrWhiteSpace(TuKhoaTimKiem))
                    {
                        string kw = TuKhoaTimKiem.Trim();
                        query = query.Where(x => x.MaSanPham.Contains(kw) || x.TenSanPham.Contains(kw) || (x.TacGia != null && x.TacGia.Contains(kw)));
                    }
                    if (LoaiTimKiem != null && LoaiTimKiem.MaLoai != 0)
                        query = query.Where(x => x.MaLoai == LoaiTimKiem.MaLoai);

                    DanhSachSanPham = new ObservableCollection<SanPham>(query.ToList());
                }
            });

            ChonAnhCommand = new RelayCommand(_ =>
            {
                var ofd = new OpenFileDialog { Filter = "Image files|*.jpg;*.png;*.jpeg;*.webp" };
                if (ofd.ShowDialog() == true) HinhAnh = ofd.FileName;
            });
        }

        private void ExecuteSave(bool isUpdate)
        {
            if (isUpdate && SelectedSanPham == null)
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm để cập nhật!", "Chú ý", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            string ma = (MaSanPham ?? "").Trim();
            string ten = (TenSanPham ?? "").Trim();
            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten) || SelectedLoai == null || SelectedNCC == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã sách, Tên sách, Thể loại và Nhà cung cấp!", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (GiaNhap < 0 || GiaBan <= 0)
            {
                MessageBox.Show("Giá nhập không được âm và Giá bán phải lớn hơn 0₫!", "Ràng buộc giá", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (GiaBan < GiaNhap)
            {
                var ok = MessageBox.Show(
                    $"Cảnh báo: Giá bán ({GiaBan:N0}₫) đang THẤP HƠN giá nhập ({GiaNhap:N0}₫ — bán lỗ).\nBạn vẫn muốn lưu?",
                    "Cảnh báo giá bán", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (ok != MessageBoxResult.Yes) return;
            }

            int? namXB = null;
            if (!string.IsNullOrWhiteSpace(NamXuatBan))
            {
                if (!int.TryParse(NamXuatBan.Trim(), out int n) || n < 1900 || n > DateTime.Now.Year + 1)
                {
                    MessageBox.Show($"Năm xuất bản phải nằm trong khoảng 1900–{DateTime.Now.Year + 1}!", "Dữ liệu không hợp lệ", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                namXB = n;
            }

            try
            {
                using (var context = new QLNhaSachEntities())
                {
                    if (!isUpdate)
                    {
                        if (context.SanPham.Any(x => x.MaSanPham == ma))
                        {
                            MessageBox.Show($"Mã sản phẩm '{ma}' đã tồn tại!", "Trùng mã", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        context.SanPham.Add(new SanPham
                        {
                            MaSanPham = ma,
                            TenSanPham = ten,
                            MaLoai = SelectedLoai.MaLoai,
                            MaNCC = SelectedNCC.MaNCC,
                            TacGia = TacGia?.Trim(),
                            NamXuatBan = namXB,
                            DonViTinh = string.IsNullOrWhiteSpace(DonViTinh) ? "Quyển" : DonViTinh.Trim(),
                            GiaNhap = GiaNhap,
                            GiaBan = GiaBan,
                            HinhAnh = HinhAnh,
                            TrangThai = true
                        });
                    }
                    else
                    {
                        var sp = context.SanPham.Find(SelectedSanPham.MaSanPham);
                        if (sp == null) return;
                        sp.TenSanPham = ten;
                        sp.MaLoai = SelectedLoai.MaLoai;
                        sp.MaNCC = SelectedNCC.MaNCC;
                        sp.TacGia = TacGia?.Trim();
                        sp.NamXuatBan = namXB;
                        sp.DonViTinh = string.IsNullOrWhiteSpace(DonViTinh) ? "Quyển" : DonViTinh.Trim();
                        sp.GiaNhap = GiaNhap;
                        sp.GiaBan = GiaBan;
                        sp.HinhAnh = HinhAnh;
                    }
                    context.SaveChanges();
                }
                LoadData();
                if (!isUpdate) ClearForm();
                MessageBox.Show(isUpdate ? "Cập nhật sản phẩm thành công!" : "Thêm sản phẩm thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearForm()
        {
            SelectedSanPham = null;
            MaSanPham = TenSanPham = TacGia = NamXuatBan = DonViTinh = HinhAnh = "";
            GiaNhap = GiaBan = 0;
            SelectedLoai = null;
            SelectedNCC = null;
        }

        private void LoadData()
        {
            using (var context = new QLNhaSachEntities())
            {
                DanhSachSanPham = new ObservableCollection<SanPham>(context.SanPham.Include("LoaiSanPham").Include("NhaCungCap").Where(x => x.TrangThai == true).ToList());
                var loaiList = context.LoaiSanPham.ToList();
                DanhSachLoai = new ObservableCollection<LoaiSanPham>(loaiList);
                DanhSachNCC = new ObservableCollection<NhaCungCap>(context.NhaCungCap.ToList());

                var timKiemLoaiList = loaiList.ToList();
                timKiemLoaiList.Insert(0, new LoaiSanPham { MaLoai = 0, TenLoai = "Tất cả" });
                LoaiTimKiem = timKiemLoaiList[0];
            }
        }
    }
}
