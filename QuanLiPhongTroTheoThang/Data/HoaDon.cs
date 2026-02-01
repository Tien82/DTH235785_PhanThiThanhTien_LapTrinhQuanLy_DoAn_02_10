using QuanLyPhongTro.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLiPhongTroTheoThang.Data
{
    public class HoaDon
    {
        public int ID { get; set; }
        public int PhongID { get; set; }
        public DateTime NgayLap { get; set; }
        public DateTime HanDong { get; set; }
        public decimal TongTien { get; set; }
        public decimal DaThanhToan { get; set; }
        public string TrangThai { get; set; } 

        public virtual Phong Phong { get; set; } = null!;
        public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();
        public virtual ICollection<LichSuThanhToan> LichSuThanhToans { get; set; } = new List<LichSuThanhToan>();
    }
}
