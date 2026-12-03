using System.Drawing.Printing;
using HotelManagement.Dtos;

namespace HotelManagement.GUI.Helper
{
    internal static class HoaDonExportHelper
    {
        public static string HardCopyFolderPath
        {
            get
            {
                string folder = ResolveSrcHoaDonFolder();
                Directory.CreateDirectory(folder);
                return folder;
            }
        }

        private static string ResolveSrcHoaDonFolder()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (dir.Name.Equals("src", StringComparison.OrdinalIgnoreCase))
                    return Path.Combine(dir.FullName, "HoaDon");

                string candidateSrc = Path.Combine(dir.FullName, "src");
                if (Directory.Exists(candidateSrc))
                    return Path.Combine(candidateSrc, "HoaDon");

                dir = dir.Parent;
            }
            return Path.Combine(AppContext.BaseDirectory, "HoaDon");
        }

        public static string GetInvoicePdfPath(int maHD) =>
            Path.Combine(HardCopyFolderPath, $"HoaDon_{maHD}.pdf");

        public static string TenPhuongThuc(string? pt) => pt switch
        {
            "TIEN_MAT" => "Tiền mặt",
            "CHUYEN_KHOAN" => "Chuyển khoản",
            "THE" => "Thẻ",
            "KHAC" => "Khác",
            _ => pt ?? "Không có"
        };

        public static string TrangThaiHienThi(string trangThai) => trangThai switch
        {
            "HOAN_TAT" => "Hoàn tất",
            "DA_HUY" => "Đã hủy",
            "CHO_THANH_TOAN" => "Chờ thanh toán",
            _ => trangThai
        };

        public static bool ExportToPdf(HoaDonDto hd, List<ChiTietHoaDonDto> items, out string outputPath, out string error)
        {
            outputPath = GetInvoicePdfPath(hd.MaHD);
            error = string.Empty;

            var pdfPrinter = PrinterSettings.InstalledPrinters.Cast<string>()
                .FirstOrDefault(p => p.Equals("Microsoft Print to PDF", StringComparison.OrdinalIgnoreCase));
            if (pdfPrinter == null)
            {
                error = "Máy chưa bật Microsoft Print to PDF. Hãy bật tại Windows Features.";
                return false;
            }

            try
            {
                using var document = new PrintDocument();
                document.PrinterSettings.PrinterName = pdfPrinter;
                document.PrinterSettings.PrintToFile = true;
                document.PrinterSettings.PrintFileName = outputPath;
                document.PrintController = new StandardPrintController();
                document.DefaultPageSettings.PaperSize = new PaperSize("A4", 827, 1169);
                int index = 0, page = 0;
                document.PrintPage += (_, e) =>
                {
                    if (e.Graphics == null) return;
                    page++;
                    VeTrangHoaDon(e, hd, items, ref index, page);
                };
                document.Print();
                return File.Exists(outputPath);
            }
            catch (Exception ex)
            {
                error = "Không xuất được PDF: " + ex.Message;
                return false;
            }
        }

        private static void VeTrangHoaDon(PrintPageEventArgs e, HoaDonDto hd,
            List<ChiTietHoaDonDto> items, ref int index, int page)
        {
            Graphics g = e.Graphics!;
            using var font = new Font("Segoe UI", 10);
            using var small = new Font("Segoe UI", 9);
            using var bold = new Font("Segoe UI", 10, FontStyle.Bold);
            using var title = new Font("Segoe UI", 16, FontStyle.Bold);
            using var big = new Font("Segoe UI", 12, FontStyle.Bold);
            using var pen = new Pen(Color.Gray);
            var m = e.MarginBounds;
            float x = m.Left, y = m.Top, w = m.Width;
            var center = new StringFormat { Alignment = StringAlignment.Center };
            var right = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
            var left = new StringFormat
            {
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap,
                LineAlignment = StringAlignment.Center
            };
            var mid = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            // Cột: STT | Mục (Phòng / Dịch vụ) | SL | Đơn giá | % giảm | Thành tiền
            float[] cw = { 35, w - 35 - 50 - 110 - 80 - 120, 50, 110, 80, 120 };
            float[] cx = new float[cw.Length];
            for (int i = 0, a = 0; i < cw.Length; i++) { cx[i] = x + a; a += (int)cw[i]; }

            if (page == 1)
            {
                g.DrawString("HOTEL MANAGEMENT", title, Brushes.Black, new RectangleF(x, y, w, 30), center); y += 34;
                g.DrawString("HÓA ĐƠN THANH TOÁN LƯU TRÚ & DỊCH VỤ", big, Brushes.Black, new RectangleF(x, y, w, 24), center); y += 38;

                void Info(string a, string b)
                {
                    g.DrawString(a, font, Brushes.Black, x, y);
                    g.DrawString(b, bold, Brushes.Black, x + 150, y);
                    y += 23;
                }
                Info("Số hóa đơn:", hd.MaHD.ToString());
                if (hd.MaDP.HasValue) Info("Mã đặt phòng:", "#" + hd.MaDP.Value);
                Info("Ngày lập:", hd.NgayLap.ToString("dd/MM/yyyy HH:mm"));
                Info("Lễ tân / Thu ngân:", hd.TenNV);
                Info("Khách hàng:", hd.TenKhachHienThi);
                Info("Số điện thoại:", string.IsNullOrWhiteSpace(hd.SoDienThoaiKH) ? "Không có" : hd.SoDienThoaiKH);
                Info("PT thanh toán:", TenPhuongThuc(hd.PhuongThucThanhToan));
                Info("Trạng thái:", TrangThaiHienThi(hd.TrangThai));
                y += 6;
            }

            string[] heads = { "STT", "Hạng mục (Phòng / Dịch vụ)", "SL", "Đơn giá", "% giảm", "Thành tiền" };
            g.FillRectangle(Brushes.Gainsboro, x, y, w, 26);
            for (int i = 0; i < heads.Length; i++)
                g.DrawString(heads[i], bold, Brushes.Black, new RectangleF(cx[i] + 2, y, cw[i] - 6, 26),
                    i == 1 ? left : (i >= 3 ? right : mid));
            y += 26;
            g.DrawLine(pen, x, y, x + w, y);

            const float rowH = 24, tongH = 240;
            while (index < items.Count && y + rowH < m.Bottom - tongH)
            {
                var ct = items[index++];
                string[] cells = { index.ToString(), ct.TenMuc, ct.SoLuong.ToString(), ct.DonGia.ToString("N0"),
                    ct.PhanTramGiamGia.ToString("0.##") + "%", ct.ThanhTien.ToString("N0") };
                for (int i = 0; i < cells.Length; i++)
                    g.DrawString(cells[i], small, Brushes.Black, new RectangleF(cx[i] + 2, y, cw[i] - 6, rowH),
                        i == 1 ? left : (i >= 3 ? right : mid));
                y += rowH;
                g.DrawLine(Pens.LightGray, x, y, x + w, y);
            }

            if (index < items.Count)
            {
                e.HasMorePages = true;
            }
            else
            {
                y += 10;
                float lx = x + w - 360, vw = 360;
                void Tong(string a, string b, Font f, Brush? br = null, float h = 23)
                {
                    g.DrawString(a, f, br ?? Brushes.Black, new RectangleF(lx, y, vw, h), left);
                    g.DrawString(b, f, br ?? Brushes.Black, new RectangleF(lx, y, vw, h), right);
                    y += h;
                }
                Tong("Tạm tính:", hd.TamTinh.ToString("N0") + " đ", font);
                Tong("Giảm giá hóa đơn:", "-" + hd.TienGiamDonHang.ToString("N0") + " đ", font);
                Tong($"Điểm quy đổi ({hd.DiemSuDung:N0} điểm):", "-" + hd.TienGiamDiem.ToString("N0") + " đ", font);
                Tong($"VAT ({hd.TyLeVAT:0.##}%):", hd.TienVAT.ToString("N0") + " đ", font);
                if (hd.TienCocDaTru > 0)
                    Tong("Tiền cọc đã trừ:", "-" + hd.TienCocDaTru.ToString("N0") + " đ", font);
                g.DrawLine(pen, lx, y + 2, x + w, y + 2); y += 8;
                Tong("TỔNG THANH TOÁN:", hd.TongThanhToan.ToString("N0") + " đ", big, null, 30);
                Tong("Điểm được cộng:", hd.DiemDuocCong.ToString("N0"), font);
                y += 14;
                g.DrawString("Cảm ơn quý khách đã lưu trú tại khách sạn!", font, Brushes.Black, new RectangleF(x, y, w, 24), center);
                e.HasMorePages = false;
            }
        }
    }
}
