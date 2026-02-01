using QuanLyPhongTro.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLiPhongTroTheoThang.Data
{
    public class DanhGia
    {
        public int ID { get; set; }
        public int PhongID { get; set; }
        public int NguoiThueID { get; set; }
        public int DiemSao { get; set; }
        public string NhanXet { get; set; }
        public DateTime NgayDanhGia { get; set; }
        public bool CongKhai { get; set; }

        public virtual Phong Phong { get; set; } = null!;
        public virtual NguoiThue NguoiThue { get; set; } = null!;
    }
}
