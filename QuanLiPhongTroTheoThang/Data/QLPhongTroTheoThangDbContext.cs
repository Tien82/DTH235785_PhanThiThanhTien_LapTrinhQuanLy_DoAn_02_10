using Microsoft.EntityFrameworkCore;
using QuanLyPhongTro.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

namespace QuanLiPhongTroTheoThang.Data
{
    internal class QLPhongTroTheoThangDbContext : DbContext
    {
        public DbSet<KhuVuc> KhuVuc { get; set; }
        public DbSet<LoaiPhong> LoaiPhong { get; set; }
        public DbSet<Phong> Phong { get; set; }
        public DbSet<ThietBi> ThietBi { get; set; }
        public DbSet<TaiKhoan> TaiKhoan { get; set; }
        public DbSet<QuanLyTro> QuanLyTro { get; set; }
        public DbSet<NguoiThue> NguoiThue { get; set; }
        public DbSet<HopDong> HopDong { get; set; }
        public DbSet<DichVu> DichVu { get; set; }
        public DbSet<HoaDon> HoaDon { get; set; }
        public DbSet<ChiTietHoaDon> ChiTietHoaDon { get; set; }
        public DbSet<LichSuThanhToan> LichSuThanhToan { get; set; }
        public DbSet<SuCo> SuCo { get; set; }
        public DbSet<DanhGia> DanhGia { get; set; }
        public DbSet<CauHinh> CauHinh { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=LAPTOP-7HQV8BBD\\SQLEXPRESS;Database=QL_PhongTroTheoThang;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}