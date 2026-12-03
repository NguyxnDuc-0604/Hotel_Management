using HotelManagement.Dtos;
using HotelManagement.GUI.Helper;

namespace HotelManagement.GUI.Forms.Dialogs
{
    public class FrmChiTietHoaDon : Form
    {
        public FrmChiTietHoaDon(HoaDonDto hd, List<ChiTietHoaDonDto> items)
        {
            Text = $"Chi tiết hóa đơn #{hd.MaHD}";
            Size = new Size(780, 560);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9.5F);

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 120, BackColor = Color.White, Padding = new Padding(16) };
            var lblHeader = new Label
            {
                Text = $"HÓA ĐƠN #{hd.MaHD}  —  {HoaDonExportHelper.TrangThaiHienThi(hd.TrangThai).ToUpper()}",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 43, 73),
                Location = new Point(16, 10),
                AutoSize = true
            };
            var lblInfo1 = new Label
            {
                Text = $"Ngày lập: {hd.NgayLap:dd/MM/yyyy HH:mm}    |    Lễ tân: {hd.TenNV}    |    Thanh toán: {HoaDonExportHelper.TenPhuongThuc(hd.PhuongThucThanhToan)}",
                Location = new Point(16, 44),
                AutoSize = true
            };
            var lblInfo2 = new Label
            {
                Text = $"Khách hàng: {hd.TenKhachHienThi}    |    SĐT: {(string.IsNullOrWhiteSpace(hd.SoDienThoaiKH) ? "Không có" : hd.SoDienThoaiKH)}" +
                       (hd.MaDP.HasValue ? $"    |    Đặt phòng: #{hd.MaDP}" : ""),
                Location = new Point(16, 72),
                AutoSize = true
            };
            pnlTop.Controls.AddRange(new Control[] { lblHeader, lblInfo1, lblInfo2 });

            var lv = new ListView { Dock = DockStyle.Fill };
            DgvHelper.FormatListView(lv);
            lv.Columns.Add("STT", 50);
            lv.Columns.Add("Loại", 95);
            lv.Columns.Add("Hạng mục (Phòng / Dịch vụ)", 260);
            lv.Columns.Add("SL", 55, HorizontalAlignment.Right);
            lv.Columns.Add("Đơn giá", 100, HorizontalAlignment.Right);
            lv.Columns.Add("Giảm giá", 95, HorizontalAlignment.Right);
            lv.Columns.Add("Thành tiền", 110, HorizontalAlignment.Right);

            for (int i = 0; i < items.Count; i++)
            {
                var ct = items[i];
                var lvi = new ListViewItem((i + 1).ToString());
                lvi.SubItems.Add(ct.LoaiMuc == "TIEN_PHONG" ? "Tiền phòng" : "Dịch vụ");
                lvi.SubItems.Add(ct.TenMuc);
                lvi.SubItems.Add(ct.SoLuong.ToString("N0"));
                lvi.SubItems.Add(ct.DonGia.ToString("N0"));
                lvi.SubItems.Add(ct.GiamGia.ToString("N0"));
                lvi.SubItems.Add(ct.ThanhTien.ToString("N0"));
                lv.Items.Add(lvi);
            }

            var pnlBot = new Panel { Dock = DockStyle.Bottom, Height = 125, BackColor = Color.White, Padding = new Padding(16) };
            var lblTotals = new Label
            {
                Text = $"Tạm tính: {hd.TamTinh:N0} đ   |   Giảm HĐ: -{hd.TienGiamDonHang:N0} đ   |   Giảm điểm ({hd.DiemSuDung:N0}): -{hd.TienGiamDiem:N0} đ\n" +
                       $"VAT ({hd.TyLeVAT:0.##}%): {hd.TienVAT:N0} đ   |   Tiền cọc đã trừ: -{hd.TienCocDaTru:N0} đ   |   Điểm cộng: +{hd.DiemDuocCong:N0}",
                Location = new Point(16, 12),
                Size = new Size(730, 42)
            };
            var lblFinal = new Label
            {
                Text = $"TỔNG THANH TOÁN: {hd.TongThanhToan:N0} đ",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(16, 124, 65),
                Location = new Point(16, 68),
                AutoSize = true
            };
            var btnClose = new Button
            {
                Text = "Đóng",
                Size = new Size(100, 36),
                Location = new Point(645, 65),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (_, _) => Close();

            pnlBot.Controls.AddRange(new Control[] { lblTotals, lblFinal, btnClose });

            Controls.Add(lv);
            Controls.Add(pnlBot);
            Controls.Add(pnlTop);
        }
    }
}
