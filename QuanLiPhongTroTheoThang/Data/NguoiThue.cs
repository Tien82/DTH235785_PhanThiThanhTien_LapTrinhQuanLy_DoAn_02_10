using QuanLiPhongTroTheoThang;
using QuanLiPhongTroTheoThang.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyPhongTro.Data
{
    public class NguoiThue
    {
        public int ID { get; set; }
        public string HoVaTen { get; set; }
        public string CCCD { get; set; }
        public string SoDienThoai { get; set; }
        public string QueQuan { get; set; }
        public int? PhongID { get; set; }
        public int? TaiKhoanID { get; set; }

        public virtual Phong Phong { get; set; }
        public virtual TaiKhoan TaiKhoan { get; set; }
        public virtual ICollection<HopDong> HopDongs { get; set; } = new List<HopDong>();
        public virtual ICollection<SuCo> SuCos { get; set; } = new List<SuCo>();
        public virtual ICollection<DanhGia> DanhGias { get; set; } = new List<DanhGia>();
    }
}
