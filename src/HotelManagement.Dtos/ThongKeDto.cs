namespace HotelManagement.Dtos
{
    public class ThongKeThuChiDto
    {
        public string Ky { get; set; } = string.Empty;
        public int SoHoaDon { get; set; }
        public decimal Thu { get; set; }
        public decimal ThuTienPhong { get; set; }
        public decimal ThuDichVu { get; set; }
        public int SoPhieuNhap { get; set; }
        public decimal Chi { get; set; }
        public decimal LoiNhuan => Thu - Chi;
    }

    public class ThongKeQuyDto
    {
        public string Ten { get; set; } = string.Empty;
        public decimal Q1 { get; set; }
        public decimal Q2 { get; set; }
        public decimal Q3 { get; set; }
        public decimal Q4 { get; set; }
        public decimal TongCong => Q1 + Q2 + Q3 + Q4;
    }
}
