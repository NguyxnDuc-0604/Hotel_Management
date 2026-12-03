using HotelManagement.BUS;
using HotelManagement.Dtos;
using HotelManagement.GUI.Helper;

namespace HotelManagement.GUI.Forms.Dialogs
{
    public class FrmThemLoaiPhong : Form
    {
        public FrmThemLoaiPhong(LoaiPhongBUS bus)
        {
            Text = "Thêm loại phòng mới";
            Size = new Size(500, 380);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(236, 240, 241);
            Font = new Font("Segoe UI", 10F);

            var body = AddDialogHelper.CreateBodyPanel();
            var txtTen = new TextBox();
            var numGiaDem = new NumericUpDown { Maximum = 100_000_000, Increment = 50_000, ThousandsSeparator = true };
            var numGiaGio = new NumericUpDown { Maximum = 50_000_000, Increment = 20_000, ThousandsSeparator = true };
            var numSoNguoi = new NumericUpDown { Minimum = 1, Maximum = 20, Value = 2 };
            var txtMoTa = new TextBox { Multiline = true, Height = 64 };

            int y = 16;
            AddDialogHelper.AddField(body, "Tên loại phòng", true, y, txtTen); y += 42;
            AddDialogHelper.AddField(body, "Giá theo đêm (đ)", true, y, numGiaDem); y += 42;
            AddDialogHelper.AddField(body, "Giá theo giờ (đ)", false, y, numGiaGio); y += 42;
            AddDialogHelper.AddField(body, "Số người tối đa", true, y, numSoNguoi); y += 42;
            AddDialogHelper.AddField(body, "Mô tả", false, y, txtMoTa);

            Controls.Add(body);
            AddDialogHelper.AddFooter(this, () =>
            {
                var lp = new LoaiPhongDto
                {
                    TenLoaiPhong = txtTen.Text,
                    GiaTheoDem = numGiaDem.Value,
                    GiaTheoGio = numGiaGio.Value,
                    SoNguoiToiDa = (int)numSoNguoi.Value,
                    MoTa = txtMoTa.Text
                };
                string err = bus.Add(lp);
                if (err != "")
                {
                    MessageBox.Show(err, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult = DialogResult.OK;
                Close();
            });
        }
    }

    public class FrmThemPhong : Form
    {
        public FrmThemPhong(PhongBUS bus)
        {
            Text = "Thêm phòng mới";
            Size = new Size(500, 340);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(236, 240, 241);
            Font = new Font("Segoe UI", 10F);

            var body = AddDialogHelper.CreateBodyPanel();
            var txtSoPhong = new TextBox();
            var numTang = new NumericUpDown { Minimum = 1, Maximum = 50, Value = 1 };
            var cboLoai = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cboLoai.DataSource = bus.GetLoaiPhong();
            cboLoai.DisplayMember = nameof(LoaiPhongDto.TenLoaiPhong);
            cboLoai.ValueMember = nameof(LoaiPhongDto.MaLoaiPhong);
            var txtGhiChu = new TextBox { Multiline = true, Height = 58 };

            int y = 18;
            AddDialogHelper.AddField(body, "Số phòng", true, y, txtSoPhong); y += 42;
            AddDialogHelper.AddField(body, "Tầng", true, y, numTang); y += 42;
            AddDialogHelper.AddField(body, "Loại phòng", true, y, cboLoai); y += 42;
            AddDialogHelper.AddField(body, "Ghi chú", false, y, txtGhiChu);

            Controls.Add(body);
            AddDialogHelper.AddFooter(this, () =>
            {
                var p = new PhongDto
                {
                    SoPhong = txtSoPhong.Text,
                    Tang = (int)numTang.Value,
                    MaLoaiPhong = cboLoai.SelectedValue is int lp ? lp : 0,
                    GhiChu = txtGhiChu.Text,
                    TrangThai = "TRONG"
                };
                string err = bus.Add(p);
                if (err != "")
                {
                    MessageBox.Show(err, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult = DialogResult.OK;
                Close();
            });
        }
    }

    public class FrmThemDichVu : Form
    {
        public FrmThemDichVu(DichVuBUS bus)
        {
            Text = "Thêm dịch vụ / Minibar";
            Size = new Size(500, 330);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(236, 240, 241);
            Font = new Font("Segoe UI", 10F);

            var body = AddDialogHelper.CreateBodyPanel();
            var txtTen = new TextBox();
            var cboLoai = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cboLoai.Items.AddRange(new object[] { "DICH_VU", "MINIBAR" });
            cboLoai.SelectedIndex = 0;
            var txtDVT = new TextBox();
            var numGia = new NumericUpDown { Maximum = 100_000_000, Increment = 10_000, ThousandsSeparator = true };

            int y = 18;
            AddDialogHelper.AddField(body, "Tên dịch vụ", true, y, txtTen); y += 42;
            AddDialogHelper.AddField(body, "Phân loại", true, y, cboLoai); y += 42;
            AddDialogHelper.AddField(body, "Đơn vị tính", true, y, txtDVT); y += 42;
            AddDialogHelper.AddField(body, "Đơn giá (đ)", true, y, numGia);

            Controls.Add(body);
            AddDialogHelper.AddFooter(this, () =>
            {
                var dv = new DichVuDto
                {
                    TenDV = txtTen.Text,
                    LoaiDV = cboLoai.SelectedItem?.ToString() ?? "DICH_VU",
                    DonViTinh = txtDVT.Text,
                    DonGia = numGia.Value
                };
                string err = bus.Add(dv);
                if (err != "")
                {
                    MessageBox.Show(err, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult = DialogResult.OK;
                Close();
            });
        }
    }

    public class FrmThemNhaCungCap : Form
    {
        public FrmThemNhaCungCap(NhaCungCapBUS bus)
        {
            Text = "Thêm nhà cung cấp";
            Size = new Size(500, 330);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(236, 240, 241);
            Font = new Font("Segoe UI", 10F);

            var body = AddDialogHelper.CreateBodyPanel();
            var txtTen = new TextBox();
            var txtSDT = new TextBox { MaxLength = 11 };
            txtSDT.KeyPress += AddDialogHelper.DigitsOnly;
            var txtEmail = new TextBox();
            var txtDiaChi = new TextBox();

            int y = 18;
            AddDialogHelper.AddField(body, "Tên nhà cung cấp", true, y, txtTen); y += 42;
            AddDialogHelper.AddField(body, "Số điện thoại", false, y, txtSDT); y += 42;
            AddDialogHelper.AddField(body, "Email", false, y, txtEmail); y += 42;
            AddDialogHelper.AddField(body, "Địa chỉ", false, y, txtDiaChi);

            Controls.Add(body);
            AddDialogHelper.AddFooter(this, () =>
            {
                var ncc = new NhaCungCapDto
                {
                    TenNCC = txtTen.Text,
                    SoDienThoai = txtSDT.Text,
                    Email = txtEmail.Text,
                    DiaChi = txtDiaChi.Text
                };
                string err = bus.Add(ncc);
                if (err != "")
                {
                    MessageBox.Show(err, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult = DialogResult.OK;
                Close();
            });
        }
    }

    public class FrmThemVatTu : Form
    {
        public FrmThemVatTu(VatTuBUS bus)
        {
            Text = "Thêm vật tư khách sạn";
            Size = new Size(500, 330);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(236, 240, 241);
            Font = new Font("Segoe UI", 10F);

            var body = AddDialogHelper.CreateBodyPanel();
            var txtTen = new TextBox();
            var cboNCC = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cboNCC.DataSource = bus.GetNhaCungCap().Where(x => x.TrangThai == "DANG_HOP_TAC").ToList();
            cboNCC.DisplayMember = nameof(NhaCungCapDto.TenNCC);
            cboNCC.ValueMember = nameof(NhaCungCapDto.MaNCC);
            var txtDVT = new TextBox();
            var numGia = new NumericUpDown { Maximum = 100_000_000, Increment = 5_000, ThousandsSeparator = true };

            int y = 18;
            AddDialogHelper.AddField(body, "Tên vật tư", true, y, txtTen); y += 42;
            AddDialogHelper.AddField(body, "Nhà cung cấp", true, y, cboNCC); y += 42;
            AddDialogHelper.AddField(body, "Đơn vị tính", true, y, txtDVT); y += 42;
            AddDialogHelper.AddField(body, "Giá nhập thỏa thuận", true, y, numGia);

            Controls.Add(body);
            AddDialogHelper.AddFooter(this, () =>
            {
                var vt = new VatTuDto
                {
                    TenVT = txtTen.Text,
                    MaNCC = cboNCC.SelectedValue is int ncc ? ncc : 0,
                    DonViTinh = txtDVT.Text,
                    DonGiaNhapThoaThuan = numGia.Value
                };
                string err = bus.Add(vt);
                if (err != "")
                {
                    MessageBox.Show(err, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult = DialogResult.OK;
                Close();
            });
        }
    }
}
