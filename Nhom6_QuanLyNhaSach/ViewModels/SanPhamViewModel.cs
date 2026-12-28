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
                if (SelectedSanPham != null)
                {
                    MaSanPham = SelectedSanPham.MaSanPham;
                    TenSanPham = SelectedSanPham.TenSanPham;
                    SelectedLoai = DanhSachLoai.FirstOrDefault(x => x.MaLoai == SelectedSanPham.MaLoai);
                    SelectedNCC = DanhSachNCC.FirstOrDefault(x => x.MaNCC == SelectedSanPham.MaNCC);
                    TacGia = SelectedSanPham.TacGia;
                    NamXuatBan = SelectedSanPham.NamXuatBan?.ToString();
                    DonViTinh = SelectedSanPham.DonViTinh;
                    GiaNhap = SelectedSanPham.GiaNhap;
                    GiaBan = SelectedSanPham.GiaBan;
                    HinhAnh = SelectedSanPham.HinhAnh;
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

        // Biến tìm kiếm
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

            AddCommand = new RelayCommand(o => {
                if (string.IsNullOrWhiteSpace(MaSanPham) || string.IsNullOrWhiteSpace(TenSanPham) || SelectedLoai == null || SelectedNCC == null)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin bắt buộc!");
                    return;
                }
                using (var context = new QLNhaSachEntities())
                {
                    if (context.SanPham.Any(x => x.MaSanPham == MaSanPham)) { MessageBox.Show("Mã sản phẩm đã tồn tại!"); return; }
                    int? namXB = null; if (int.TryParse(NamXuatBan, out int n)) namXB = n;
                    var sp = new SanPham
                    {
                        MaSanPham = MaSanPham, TenSanPham = TenSanPham,
                        MaLoai = SelectedLoai.MaLoai, MaNCC = SelectedNCC.MaNCC,
                        TacGia = TacGia, NamXuatBan = namXB, DonViTinh = DonViTinh,
                        GiaNhap = GiaNhap, GiaBan = GiaBan, HinhAnh = HinhAnh, TrangThai = true
                    };
                    context.SanPham.Add(sp);
                    context.SaveChanges();
                    LoadData();
                    MessageBox.Show("Thêm thành công!");
                }
            });

            UpdateCommand = new RelayCommand(o => {
                if (SelectedSanPham == null) return;
                using (var context = new QLNhaSachEntities())
                {
                    var sp = context.SanPham.Find(SelectedSanPham.MaSanPham);
                    if (sp != null)
                    {
                        sp.TenSanPham = TenSanPham;
                        sp.MaLoai = SelectedLoai.MaLoai;
                        sp.MaNCC = SelectedNCC.MaNCC;
                        sp.TacGia = TacGia;
                        int? namXB = null; if (int.TryParse(NamXuatBan, out int n)) namXB = n;
                        sp.NamXuatBan = namXB;
                        sp.DonViTinh = DonViTinh;
                        sp.GiaNhap = GiaNhap;
                        sp.GiaBan = GiaBan;
                        sp.HinhAnh = HinhAnh;
                        context.SaveChanges();
                        LoadData();
                        MessageBox.Show("Cập nhật thành công!");
                    }
                }
            });

            DeleteCommand = new RelayCommand(o => {
                if (SelectedSanPham == null) return;
                using (var context = new QLNhaSachEntities())
                {
                    var sp = context.SanPham.Find(SelectedSanPham.MaSanPham);
                    if (sp != null)
                    {
                        sp.TrangThai = false; // Soft delete
                        context.SaveChanges();
                        LoadData();
                    }
                }
            });

            TimKiemCommand = new RelayCommand(o => {
                using (var context = new QLNhaSachEntities())
                {
                    var query = context.SanPham.Include("LoaiSanPham").Include("NhaCungCap").Where(x => x.TrangThai == true).AsQueryable();
                    
                    if (!string.IsNullOrWhiteSpace(TuKhoaTimKiem))
                        query = query.Where(x => x.TenSanPham.Contains(TuKhoaTimKiem) || x.TacGia.Contains(TuKhoaTimKiem));
                    
                    if (LoaiTimKiem != null && LoaiTimKiem.MaLoai != 0) // MaLoai == 0 is "Tất cả"
                        query = query.Where(x => x.MaLoai == LoaiTimKiem.MaLoai);
                        
                    DanhSachSanPham = new ObservableCollection<SanPham>(query.ToList());
                }
            });

            ChonAnhCommand = new RelayCommand(o => {
                OpenFileDialog ofd = new OpenFileDialog { Filter = "Image files|*.jpg;*.png;*.jpeg" };
                if (ofd.ShowDialog() == true)
                {
                    HinhAnh = ofd.FileName;
                }
            });
        }

        private void LoadData()
        {
            using (var context = new QLNhaSachEntities())
            {
                DanhSachSanPham = new ObservableCollection<SanPham>(context.SanPham.Include("LoaiSanPham").Include("NhaCungCap").Where(x => x.TrangThai == true).ToList());
                var loaiList = context.LoaiSanPham.ToList();
                DanhSachLoai = new ObservableCollection<LoaiSanPham>(loaiList);
                DanhSachNCC = new ObservableCollection<NhaCungCap>(context.NhaCungCap.ToList());

                // Khởi tạo List tìm kiếm có thêm "Tất cả"
                var timKiemLoaiList = loaiList.ToList();
                timKiemLoaiList.Insert(0, new LoaiSanPham { MaLoai = 0, TenLoai = "Tất cả" });
                LoaiTimKiem = timKiemLoaiList[0];
            }
        }
    }
}
