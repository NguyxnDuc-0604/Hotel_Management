using HotelManagement.BUS;
using HotelManagement.Dtos;
using HotelManagement.GUI.Forms.Dialogs;

namespace HotelManagement.GUI.Helper;

internal static class ExcelImportCatalog
{
    public static void AttachImportExportButtons(
        FlowLayoutPanel pnlTools,
        TextBox txtSearch,
        Form owner,
        Func<DataGridView> getGrid,
        string exportSheetName,
        string exportFilePrefix,
        Func<ExcelImportSpec> createSpec,
        Action onImported)
    {
        if (txtSearch.Width > 235)
            txtSearch.Width = 235;

        var btnImport = CreateToolButton("Nhập Excel", UiTheme.GoldButton);
        btnImport.Click += (_, _) =>
        {
            IWin32Window dialogOwner = owner.FindForm() ?? (IWin32Window)owner;
            using var dlg = new FrmImportExcel(createSpec());
            if (dlg.ShowDialog(dialogOwner) == DialogResult.OK && dlg.ImportedCount > 0)
                onImported();
        };

        var btnExport = CreateToolButton("Xuất Excel", UiTheme.EmeraldPrimary);
        btnExport.Click += (_, _) => ExportGridWithDialog(owner, getGrid(), exportSheetName, exportFilePrefix);

        pnlTools.Controls.Add(btnImport);
        pnlTools.Controls.Add(btnExport);
    }

    private static Button CreateToolButton(string text, Color backColor)
    {
        var btn = new Button
        {
            Text = text,
            Size = new Size(105, 30),
            Margin = new Padding(8, -2, 0, 0),
            BackColor = backColor,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }

    private static void ExportGridWithDialog(Form owner, DataGridView grid, string sheetName, string filePrefix)
    {
        IWin32Window dialogOwner = owner.FindForm() ?? (IWin32Window)owner;
        if (grid.Rows.Cast<DataGridViewRow>().All(r => r.IsNewRow))
        {
            MessageBox.Show(dialogOwner, "Không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var sfd = new SaveFileDialog
        {
            Title = "Xuất dữ liệu ra Excel (.xlsx)",
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            FileName = $"{filePrefix}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
        };
        if (sfd.ShowDialog(dialogOwner) != DialogResult.OK) return;

        try
        {
            ExcelXlsxHelper.ExportGridToXlsx(sfd.FileName, sheetName, grid);
            MessageBox.Show(dialogOwner, $"Đã xuất Excel (.xlsx) thành công:\n{sfd.FileName}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(dialogOwner, "Xuất file thất bại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static ExcelImportPreviewRow BuildPreviewRow(int rowNumber, IReadOnlyList<string> displayCells, string error, object? payload)
    {
        bool ok = string.IsNullOrEmpty(error);
        return new ExcelImportPreviewRow
        {
            RowNumber = rowNumber,
            DisplayCells = displayCells.ToList(),
            IsValid = ok,
            StatusText = ok ? "Hợp lệ" : $"Lỗi: {error}",
            Payload = ok ? payload : null
        };
    }

    public static ExcelImportSpec ForLoaiPhong(LoaiPhongBUS bus)
    {
        var cols = new[]
        {
            new ExcelImportColumn("TenLoaiPhong", "Tên loại phòng", true, "Deluxe Ocean", "TenLoaiPhong", "Loai phong"),
            new ExcelImportColumn("GiaTheoDem", "Giá / đêm", true, 1200000, "GiaTheoDem", "Gia dem", "Gia theo dem"),
            new ExcelImportColumn("GiaTheoGio", "Giá / giờ", false, 300000, "GiaTheoGio", "Gia gio", "Gia theo gio"),
            new ExcelImportColumn("SoNguoiToiDa", "Số người", true, 2, "SoNguoiToiDa", "So nguoi toi da", "Toi da"),
            new ExcelImportColumn("MoTa", "Mô tả", false, "Phòng hướng biển, ban công riêng", "MoTa")
        };

        return new ExcelImportSpec
        {
            Title = "Import Loại phòng từ Excel",
            SheetName = "LoaiPhong",
            TemplateFileName = "Mau_LoaiPhong.xlsx",
            Note = "Bắt buộc: Tên loại phòng, Giá / đêm (> 0), Số người (> 0). Tên loại phòng không được trùng.",
            Columns = cols,
            ParseAndValidate = inputRows =>
            {
                var seenNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var result = new List<ExcelImportPreviewRow>(inputRows.Count);
                foreach (var r in inputRows)
                {
                    string ten = r.Get("TenLoaiPhong");
                    string giaDemRaw = r.Get("GiaTheoDem");
                    string giaGioRaw = r.Get("GiaTheoGio");
                    string soNguoiRaw = r.Get("SoNguoiToiDa");
                    string moTa = r.Get("MoTa");
                    var cells = new[] { ten, giaDemRaw, giaGioRaw, soNguoiRaw, moTa };

                    string err = string.Empty;
                    decimal giaDem = 0, giaGio = 0;
                    int soNguoi = 0;

                    if (!ExcelXlsxHelper.TryParseDecimal(giaDemRaw, out giaDem))
                        err = "Giá / đêm không hợp lệ.";
                    else if (!string.IsNullOrWhiteSpace(giaGioRaw) && !ExcelXlsxHelper.TryParseDecimal(giaGioRaw, out giaGio))
                        err = "Giá / giờ không hợp lệ.";
                    else if (!ExcelXlsxHelper.TryParseInt(soNguoiRaw, out soNguoi))
                        err = "Số người phải là số nguyên.";

                    var dto = new LoaiPhongDto
                    {
                        TenLoaiPhong = ten,
                        GiaTheoDem = giaDem,
                        GiaTheoGio = giaGio,
                        SoNguoiToiDa = soNguoi,
                        MoTa = moTa
                    };

                    if (string.IsNullOrEmpty(err))
                        err = bus.ValidateForAdd(dto);

                    if (string.IsNullOrEmpty(err) && !seenNames.Add(dto.TenLoaiPhong))
                        err = $"Trùng tên loại phòng \"{dto.TenLoaiPhong}\" trong file Excel.";

                    result.Add(BuildPreviewRow(r.RowNumber, cells, err, dto));
                }
                return result;
            },
            CommitItem = obj => bus.Add((LoaiPhongDto)obj)
        };
    }

    public static ExcelImportSpec ForPhong(PhongBUS bus)
    {
        var loaiList = bus.GetLoaiPhong();
        string sampleLoai = loaiList.FirstOrDefault()?.TenLoaiPhong ?? "Standard";
        var cols = new[]
        {
            new ExcelImportColumn("SoPhong", "Số phòng", true, "501", "SoPhong"),
            new ExcelImportColumn("Tang", "Tầng", true, 5, "Tang"),
            new ExcelImportColumn("LoaiPhong", "Loại phòng", true, sampleLoai, "TenLoaiPhong", "MaLoaiPhong"),
            new ExcelImportColumn("TrangThai", "Trạng thái", false, "TRONG", "TrangThai"),
            new ExcelImportColumn("GhiChu", "Ghi chú", false, "Phòng mới khai trương", "GhiChu")
        };

        return new ExcelImportSpec
        {
            Title = "Import Phòng từ Excel",
            SheetName = "Phong",
            TemplateFileName = "Mau_Phong.xlsx",
            Note = "Cột Loại phòng nhập Tên loại phòng hoặc Mã loại phòng đang hoạt động. Trạng thái mặc định: TRONG.",
            Columns = cols,
            ParseAndValidate = inputRows =>
            {
                var seenSoPhong = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var result = new List<ExcelImportPreviewRow>(inputRows.Count);
                foreach (var r in inputRows)
                {
                    string soPhong = r.Get("SoPhong");
                    string tangRaw = r.Get("Tang");
                    string loaiRaw = r.Get("LoaiPhong");
                    string trangThai = string.IsNullOrWhiteSpace(r.Get("TrangThai")) ? "TRONG" : r.Get("TrangThai");
                    string ghiChu = r.Get("GhiChu");
                    var cells = new[] { soPhong, tangRaw, loaiRaw, trangThai, ghiChu };

                    string err = string.Empty;
                    int tang = 0;
                    LoaiPhongDto? matchedLoai = null;

                    if (!ExcelXlsxHelper.TryParseInt(tangRaw, out tang))
                        err = "Tầng phải là số nguyên.";
                    else if (string.IsNullOrWhiteSpace(loaiRaw))
                        err = "Loại phòng không được để trống.";
                    else
                    {
                        matchedLoai = ExcelXlsxHelper.TryParseInt(loaiRaw, out int maLoai)
                            ? loaiList.FirstOrDefault(x => x.MaLoaiPhong == maLoai)
                            : loaiList.FirstOrDefault(x => x.TenLoaiPhong.Equals(loaiRaw, StringComparison.OrdinalIgnoreCase));

                        if (matchedLoai == null)
                            err = $"Không tìm thấy loại phòng \"{loaiRaw}\" đang hoạt động.";
                    }

                    var dto = new PhongDto
                    {
                        SoPhong = soPhong,
                        Tang = tang,
                        MaLoaiPhong = matchedLoai?.MaLoaiPhong ?? 0,
                        TenLoaiPhong = matchedLoai?.TenLoaiPhong ?? loaiRaw,
                        TrangThai = trangThai,
                        GhiChu = ghiChu
                    };

                    if (string.IsNullOrEmpty(err))
                        err = bus.ValidateForAdd(dto);

                    if (string.IsNullOrEmpty(err) && !seenSoPhong.Add(dto.SoPhong))
                        err = $"Trùng số phòng \"{dto.SoPhong}\" trong file Excel.";

                    result.Add(BuildPreviewRow(r.RowNumber, cells, err, dto));
                }
                return result;
            },
            CommitItem = obj => bus.Add((PhongDto)obj)
        };
    }

    public static ExcelImportSpec ForDichVu(DichVuBUS bus)
    {
        var cols = new[]
        {
            new ExcelImportColumn("TenDV", "Tên dịch vụ", true, "Giặt ủi nhanh", "TenDV", "Ten dich vu / Minibar"),
            new ExcelImportColumn("LoaiDV", "Phân loại", true, "DICH_VU", "LoaiDV", "Loai"),
            new ExcelImportColumn("DonViTinh", "ĐVT", true, "Lần", "DonViTinh", "Don vi tinh"),
            new ExcelImportColumn("DonGia", "Đơn giá", true, 50000, "DonGia", "Gia")
        };

        return new ExcelImportSpec
        {
            Title = "Import Dịch vụ & Minibar từ Excel",
            SheetName = "DichVu",
            TemplateFileName = "Mau_DichVu.xlsx",
            Note = "Phân loại hợp lệ: DICH_VU hoặc MINIBAR. Tên dịch vụ không được trùng.",
            Columns = cols,
            ParseAndValidate = inputRows =>
            {
                var seenNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var result = new List<ExcelImportPreviewRow>(inputRows.Count);
                foreach (var r in inputRows)
                {
                    string ten = r.Get("TenDV");
                    string loai = string.IsNullOrWhiteSpace(r.Get("LoaiDV")) ? "DICH_VU" : r.Get("LoaiDV").ToUpperInvariant();
                    string dvt = r.Get("DonViTinh");
                    string giaRaw = r.Get("DonGia");
                    var cells = new[] { ten, loai, dvt, giaRaw };

                    string err = string.Empty;
                    if (!ExcelXlsxHelper.TryParseDecimal(giaRaw, out decimal donGia))
                        err = "Đơn giá không hợp lệ.";

                    var dto = new DichVuDto
                    {
                        TenDV = ten,
                        LoaiDV = loai,
                        DonViTinh = dvt,
                        DonGia = donGia
                    };

                    if (string.IsNullOrEmpty(err))
                        err = bus.ValidateForAdd(dto);

                    if (string.IsNullOrEmpty(err) && !seenNames.Add(dto.TenDV))
                        err = $"Trùng tên dịch vụ \"{dto.TenDV}\" trong file Excel.";

                    result.Add(BuildPreviewRow(r.RowNumber, cells, err, dto));
                }
                return result;
            },
            CommitItem = obj => bus.Add((DichVuDto)obj)
        };
    }

    public static ExcelImportSpec ForNhaCungCap(NhaCungCapBUS bus)
    {
        var cols = new[]
        {
            new ExcelImportColumn("TenNCC", "Tên nhà cung cấp", true, "Công ty TNHH Đồ Dùng Khách Sạn An Phát", "TenNCC", "Ten NCC"),
            new ExcelImportColumn("SoDienThoai", "SĐT", false, "0901234567", "SoDienThoai", "So dien thoai"),
            new ExcelImportColumn("Email", "Email", false, "lienhe@anphat.vn", "Email"),
            new ExcelImportColumn("DiaChi", "Địa chỉ", false, "120 Nguyễn Văn Linh, Q.7, TP.HCM", "DiaChi", "Dia chi")
        };

        return new ExcelImportSpec
        {
            Title = "Import Nhà cung cấp từ Excel",
            SheetName = "NhaCungCap",
            TemplateFileName = "Mau_NhaCungCap.xlsx",
            Note = "SĐT (nếu có) gồm 9-11 chữ số bắt đầu bằng 0 (nên định dạng Text trong Excel).",
            Columns = cols,
            ParseAndValidate = inputRows =>
            {
                var seenNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var result = new List<ExcelImportPreviewRow>(inputRows.Count);
                foreach (var r in inputRows)
                {
                    string ten = r.Get("TenNCC");
                    string sdt = r.Get("SoDienThoai");
                    string email = r.Get("Email");
                    string diaChi = r.Get("DiaChi");
                    var cells = new[] { ten, sdt, email, diaChi };

                    var dto = new NhaCungCapDto
                    {
                        TenNCC = ten,
                        SoDienThoai = sdt,
                        Email = email,
                        DiaChi = diaChi
                    };

                    string err = bus.ValidateForAdd(dto);
                    if (string.IsNullOrEmpty(err) && !seenNames.Add(dto.TenNCC))
                        err = $"Trùng tên nhà cung cấp \"{dto.TenNCC}\" trong file Excel.";

                    result.Add(BuildPreviewRow(r.RowNumber, cells, err, dto));
                }
                return result;
            },
            CommitItem = obj => bus.Add((NhaCungCapDto)obj)
        };
    }

    public static ExcelImportSpec ForVatTu(VatTuBUS bus)
    {
        var nccList = bus.GetNhaCungCap().Where(x => x.TrangThai == "DANG_HOP_TAC").ToList();
        string sampleNcc = nccList.FirstOrDefault()?.TenNCC ?? "NCC mẫu";
        var cols = new[]
        {
            new ExcelImportColumn("TenVT", "Tên vật tư", true, "Khăn tắm cotton cao cấp", "TenVT", "Ten vat tu"),
            new ExcelImportColumn("NhaCungCap", "Nhà cung cấp", true, sampleNcc, "TenNCC", "MaNCC", "NCC"),
            new ExcelImportColumn("DonViTinh", "ĐVT", true, "Cái", "DonViTinh", "Don vi tinh"),
            new ExcelImportColumn("GiaNhapTT", "Giá nhập TT", true, 45000, "DonGiaNhapThoaThuan", "Gia nhap thoa thuan", "Gia nhap")
        };

        return new ExcelImportSpec
        {
            Title = "Import Vật tư khách sạn từ Excel",
            SheetName = "VatTu",
            TemplateFileName = "Mau_VatTu.xlsx",
            Note = "Cột Nhà cung cấp nhập Tên NCC hoặc Mã NCC đang hợp tác.",
            Columns = cols,
            ParseAndValidate = inputRows =>
            {
                var result = new List<ExcelImportPreviewRow>(inputRows.Count);
                foreach (var r in inputRows)
                {
                    string ten = r.Get("TenVT");
                    string nccRaw = r.Get("NhaCungCap");
                    string dvt = r.Get("DonViTinh");
                    string giaRaw = r.Get("GiaNhapTT");
                    var cells = new[] { ten, nccRaw, dvt, giaRaw };

                    string err = string.Empty;
                    NhaCungCapDto? matchedNcc = null;
                    decimal giaNhap = 0;

                    if (string.IsNullOrWhiteSpace(nccRaw))
                        err = "Nhà cung cấp không được để trống.";
                    else
                    {
                        matchedNcc = ExcelXlsxHelper.TryParseInt(nccRaw, out int maNcc)
                            ? nccList.FirstOrDefault(x => x.MaNCC == maNcc)
                            : nccList.FirstOrDefault(x => x.TenNCC.Equals(nccRaw, StringComparison.OrdinalIgnoreCase));

                        if (matchedNcc == null)
                            err = $"Không tìm thấy NCC \"{nccRaw}\" đang hợp tác.";
                    }

                    if (string.IsNullOrEmpty(err) && !ExcelXlsxHelper.TryParseDecimal(giaRaw, out giaNhap))
                        err = "Giá nhập thỏa thuận không hợp lệ.";

                    var dto = new VatTuDto
                    {
                        TenVT = ten,
                        MaNCC = matchedNcc?.MaNCC ?? 0,
                        TenNCC = matchedNcc?.TenNCC ?? nccRaw,
                        DonViTinh = dvt,
                        DonGiaNhapThoaThuan = giaNhap
                    };

                    if (string.IsNullOrEmpty(err))
                        err = bus.ValidateForAdd(dto);

                    result.Add(BuildPreviewRow(r.RowNumber, cells, err, dto));
                }
                return result;
            },
            CommitItem = obj => bus.Add((VatTuDto)obj)
        };
    }

    public static ExcelImportSpec ForKhachHang(KhachHangBUS bus)
    {
        var cols = new[]
        {
            new ExcelImportColumn("HoTen", "Họ tên", true, "Nguyễn Minh Tuấn", "HoTen"),
            new ExcelImportColumn("SoDienThoai", "SĐT", true, "0912345678", "SoDienThoai", "So dien thoai"),
            new ExcelImportColumn("CCCD", "CCCD", false, "079201001234", "CCCD", "CMND"),
            new ExcelImportColumn("DiaChi", "Địa chỉ", false, "25 Lê Lợi, Q.1, TP.HCM", "DiaChi", "Dia chi")
        };

        return new ExcelImportSpec
        {
            Title = "Import Khách hàng từ Excel",
            SheetName = "KhachHang",
            TemplateFileName = "Mau_KhachHang.xlsx",
            Note = "SĐT gồm 10 chữ số bắt đầu bằng 0 (bắt buộc, không trùng). CCCD gồm 9-12 chữ số. Nên định dạng Text trong Excel.",
            Columns = cols,
            ParseAndValidate = inputRows =>
            {
                var seenPhones = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var seenCccd = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var result = new List<ExcelImportPreviewRow>(inputRows.Count);
                foreach (var r in inputRows)
                {
                    string hoTen = r.Get("HoTen");
                    string sdt = r.Get("SoDienThoai");
                    string cccd = r.Get("CCCD");
                    string diaChi = r.Get("DiaChi");
                    var cells = new[] { hoTen, sdt, cccd, diaChi };

                    var dto = new KhachHangDto
                    {
                        HoTen = hoTen,
                        SoDienThoai = sdt,
                        CCCD = cccd,
                        DiaChi = diaChi
                    };

                    string err = bus.ValidateForAdd(dto);
                    if (string.IsNullOrEmpty(err) && !string.IsNullOrEmpty(dto.SoDienThoai) && !seenPhones.Add(dto.SoDienThoai))
                        err = $"Trùng SĐT \"{dto.SoDienThoai}\" trong file Excel.";
                    if (string.IsNullOrEmpty(err) && !string.IsNullOrEmpty(dto.CCCD) && !seenCccd.Add(dto.CCCD))
                        err = $"Trùng CCCD \"{dto.CCCD}\" trong file Excel.";

                    result.Add(BuildPreviewRow(r.RowNumber, cells, err, dto));
                }
                return result;
            },
            CommitItem = obj => bus.Add((KhachHangDto)obj)
        };
    }

    public static ExcelImportSpec ForNhanVien(NhanVienBUS bus)
    {
        var cols = new[]
        {
            new ExcelImportColumn("HoLot", "Họ lót", true, "Trần Văn", "HoLot", "Ho lot"),
            new ExcelImportColumn("Ten", "Tên", true, "Hùng", "Ten"),
            new ExcelImportColumn("GioiTinh", "Giới tính", false, "NAM", "GioiTinh", "Gioi tinh"),
            new ExcelImportColumn("SoDienThoai", "SĐT", false, "0987654321", "SoDienThoai", "So dien thoai"),
            new ExcelImportColumn("TenDangNhap", "Tên đăng nhập", true, "letan_moi", "TenDangNhap", "Ten DN"),
            new ExcelImportColumn("MatKhau", "Mật khẩu", true, "123456", "MatKhau", "Password"),
            new ExcelImportColumn("VaiTro", "Vai trò", true, "LE_TAN", "VaiTro"),
            new ExcelImportColumn("DiaChi", "Địa chỉ", false, "Quận 3, TP.HCM", "DiaChi", "Dia chi")
        };

        return new ExcelImportSpec
        {
            Title = "Import Nhân viên từ Excel",
            SheetName = "NhanVien",
            TemplateFileName = "Mau_NhanVien.xlsx",
            Note = "Giới tính: NAM / NU / KHONG_CONG_BO. Vai trò: ADMIN / QUAN_LY / LE_TAN / NHAN_VIEN_KHO. Mật khẩu tối thiểu 4 ký tự.",
            Columns = cols,
            ParseAndValidate = inputRows =>
            {
                var seenUsers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var result = new List<ExcelImportPreviewRow>(inputRows.Count);
                foreach (var r in inputRows)
                {
                    string hoLot = r.Get("HoLot");
                    string ten = r.Get("Ten");
                    string gt = string.IsNullOrWhiteSpace(r.Get("GioiTinh")) ? "KHONG_CONG_BO" : r.Get("GioiTinh").ToUpperInvariant();
                    string sdt = r.Get("SoDienThoai");
                    string user = r.Get("TenDangNhap");
                    string pass = r.Get("MatKhau");
                    string role = string.IsNullOrWhiteSpace(r.Get("VaiTro")) ? VaiTroConstants.LE_TAN : r.Get("VaiTro").ToUpperInvariant();
                    string diaChi = r.Get("DiaChi");
                    var cells = new[] { hoLot, ten, gt, sdt, user, string.IsNullOrEmpty(pass) ? "" : "••••••", role, diaChi };

                    var dto = new NhanVienDto
                    {
                        HoLot = hoLot,
                        Ten = ten,
                        GioiTinh = gt,
                        SoDienThoai = sdt,
                        TenDangNhap = user,
                        VaiTro = role,
                        DiaChi = diaChi
                    };

                    string err = bus.ValidateForAdd(dto, pass);
                    if (string.IsNullOrEmpty(err) && !seenUsers.Add(dto.TenDangNhap))
                        err = $"Trùng tên đăng nhập \"{dto.TenDangNhap}\" trong file Excel.";

                    result.Add(BuildPreviewRow(r.RowNumber, cells, err, (dto, pass)));
                }
                return result;
            },
            CommitItem = obj =>
            {
                var (dto, pass) = ((NhanVienDto, string))obj;
                return bus.Add(dto, pass);
            }
        };
    }

    public static ExcelImportSpec ForPhieuNhap(PhieuNhapBUS bus, int maNCC, string tenNCC, List<ChiTietPhieuNhapDto> gio)
    {
        var nccVatTu = bus.SearchVatTuByNCC(maNCC, string.Empty);
        var cols = new[]
        {
            new ExcelImportColumn("MaVT", "Mã VT", false, nccVatTu.FirstOrDefault()?.MaVT.ToString() ?? "1", "MaVT", "Ma vat tu"),
            new ExcelImportColumn("TenVT", "Tên vật tư", false, nccVatTu.FirstOrDefault()?.TenVT ?? "Vật tư mẫu", "TenVT", "Ten vat tu"),
            new ExcelImportColumn("SoLuong", "Số lượng", true, 10, "SoLuong", "SL")
        };

        var templateRows = nccVatTu
            .Take(5)
            .Select(vt => (IReadOnlyList<object?>)new object?[] { vt.MaVT, vt.TenVT, 10 })
            .ToList();

        return new ExcelImportSpec
        {
            Title = $"Nhập chi tiết phiếu nhập từ Excel ({tenNCC})",
            SheetName = "ChiTietPhieuNhap",
            TemplateFileName = $"Mau_PhieuNhap_NCC{maNCC}.xlsx",
            Note = "Nhập Mã VT hoặc Tên vật tư thuộc nhà cung cấp đang chọn, kèm Số lượng (> 0). Dòng hợp lệ sẽ được thêm vào phiếu hiện tại.",
            ActionVerb = "thêm vào phiếu",
            Columns = cols,
            CustomTemplateRows = templateRows.Count > 0 ? templateRows : null,
            ParseAndValidate = inputRows =>
            {
                var result = new List<ExcelImportPreviewRow>(inputRows.Count);
                foreach (var r in inputRows)
                {
                    string maRaw = r.Get("MaVT");
                    string tenRaw = r.Get("TenVT");
                    string slRaw = r.Get("SoLuong");

                    VatTuDto? vt = null;
                    string err = string.Empty;

                    if (string.IsNullOrWhiteSpace(maRaw) && string.IsNullOrWhiteSpace(tenRaw))
                    {
                        err = "Cần nhập Mã VT hoặc Tên vật tư.";
                    }
                    else
                    {
                        if (!string.IsNullOrWhiteSpace(maRaw))
                        {
                            if (!ExcelXlsxHelper.TryParseInt(maRaw, out int maVT))
                                err = "Mã VT phải là số nguyên.";
                            else
                                vt = nccVatTu.FirstOrDefault(x => x.MaVT == maVT);
                        }
                        else
                        {
                            vt = nccVatTu.FirstOrDefault(x => x.TenVT.Equals(tenRaw, StringComparison.OrdinalIgnoreCase));
                        }

                        if (string.IsNullOrEmpty(err) && vt == null)
                            err = $"Không tìm thấy vật tư đang sử dụng thuộc NCC \"{tenNCC}\".";
                    }

                    if (string.IsNullOrEmpty(err))
                    {
                        if (!ExcelXlsxHelper.TryParseInt(slRaw, out int soLuong) || soLuong <= 0)
                            err = "Số lượng nhập phải là số nguyên > 0.";
                        else if (vt != null)
                        {
                            var cells = new[] { vt.MaVT.ToString(), vt.TenVT, soLuong.ToString("N0") };
                            result.Add(BuildPreviewRow(r.RowNumber, cells, string.Empty, (vt, soLuong)));
                            continue;
                        }
                    }

                    result.Add(BuildPreviewRow(r.RowNumber, new[] { maRaw, tenRaw, slRaw }, err, null));
                }
                return result;
            },
            CommitItem = obj =>
            {
                var (vt, sl) = ((VatTuDto, int))obj;
                return bus.ThemVaoGio(gio, vt, sl);
            }
        };
    }
}
