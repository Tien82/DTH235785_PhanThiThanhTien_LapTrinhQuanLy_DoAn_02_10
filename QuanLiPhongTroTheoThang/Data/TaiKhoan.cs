using QuanLyPhongTro.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLiPhongTroTheoThang.Data
{
    public class TaiKhoan
    {
        public int ID { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string VaiTro { get; set; }
        public bool TrangThaiHoatDong { get; set; }

        public virtual QuanLyTro QuanLyTro { get; set; }
        public virtual NguoiThue NguoiThue { get; set; }
        public virtual ICollection<CauHinh> CauHinhs { get; set; } = new List<CauHinh>();
    }
}
