using System;

namespace HotelManagement.Dtos
{
    public class GiaoDichDiemDto
    {
        public int MaGDDiem { get; set; }
        public int MaKH { get; set; }
        public int? MaHD { get; set; }
        public int? MaNV { get; set; }
        public string LoaiGiaoDich { get; set; } = string.Empty;
        public int SoDiemThayDoi { get; set; }
        public int DiemTruoc { get; set; }
        public int DiemSau { get; set; }
        public DateTime ThoiGian { get; set; }
        public string? GhiChu { get; set; }
    }
}
