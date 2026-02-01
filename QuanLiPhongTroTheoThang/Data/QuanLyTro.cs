using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLiPhongTroTheoThang.Data
{
    public class QuanLyTro
    {
        public int ID { get; set; }
        public string HoVaTen { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public string ChucVu { get; set; }
        public int TaiKhoanID { get; set; }

        public virtual TaiKhoan TaiKhoan { get; set; } = null!;
    }
}
