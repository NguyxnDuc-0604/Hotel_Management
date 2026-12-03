using System.Data;
using HotelManagement.BUS;
using HotelManagement.Dtos;
using HotelManagement.GUI.Helper;

namespace HotelManagement.GUI.Forms.QuanLy
{
    public class FrmThongKe : Form
    {
        private readonly ThongKeBUS _bus = new();
        private readonly Font _boldFont;

        private TabControl tabMain = null!;
        private TabPage tabThuChi = null!, tabNV = null!, tabKH = null!, tabPDV = null!;
        private TabPage? tabImport;
        private ComboBox cboKieu = null!, cboNam1 = null!, cboNamNV = null!, cboNamKH = null!, cboNamPDV = null!;
        private ComboBox? cboImportSheet;
        private DateTimePicker dtTu = null!, dtDen = null!;
        private Label lblTu = null!, lblDen = null!, lblNam1 = null!, lblThu = null!, lblChi = null!, lblLoiNhuan = null!;
        private Label? lblImportTitle, lblImportSub;
        private DataGridView dgvThuChi = null!, dgvNV = null!, dgvKH = null!, dgvPDV = null!;
        private DataGridView? dgvImport;
        private ExcelWorkbookData? _importedWorkbook;
        private string _importedFileName = string.Empty;

        public FrmThongKe()
        {
            _boldFont = new Font(Font, FontStyle.Bold);
            InitializeUI();
            foreach (var g in new[] { dgvThuChi, dgvNV, dgvKH, dgvPDV }) DgvHelper.Format(g);
            Load += (_, _) => LoadData();
        }

        private void InitializeUI()
        {
            BackColor = UiTheme.WarmCanvas;
            Font = new Font("Segoe UI", 9.5F);

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.White, Padding = new Padding(14, 12, 14, 10) };
            var lblTitle = UiTheme.CreatePageTitle("BÁO CÁO & THỐNG KÊ KHÁCH SẠN", 14, 15);
            var pnlTools = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
            var btnImportXls = new Button { Text = "Nhập Excel (.xlsx)", Size = new Size(145, 34), Margin = new Padding(0, 0, 8, 0), BackColor = UiTheme.GoldButton, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnImportXls.FlatAppearance.BorderSize = 0;
            btnImportXls.Click += (_, _) => ImportExcelReport();
            var btnXls = new Button { Text = "Xuất Excel (.xlsx)", Size = new Size(145, 34), Margin = new Padding(0, 0, 8, 0), BackColor = UiTheme.EmeraldPrimary, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnXls.FlatAppearance.BorderSize = 0;
            btnXls.Click += (_, _) => ExportCurrentTab(isPdf: false);
            var btnPdf = new Button { Text = "Xuất PDF", Size = new Size(115, 34), BackColor = Color.FromArgb(185, 28, 28), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnPdf.FlatAppearance.BorderSize = 0;
            btnPdf.Click += (_, _) => ExportCurrentTab(isPdf: true);
            pnlTools.Controls.AddRange(new Control[] { btnImportXls, btnXls, btnPdf });
            pnlTop.Controls.AddRange(new Control[] { lblTitle, pnlTools });

            tabMain = new TabControl { Dock = DockStyle.Fill };

            // Tab 1: Thu - Chi - Loi nhuan
            tabThuChi = new TabPage("Thu - Chi - Lợi nhuận");
            var pnlFilter1 = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.White };
            cboKieu = new ComboBox { Location = new Point(95, 12), Size = new Size(160, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cboKieu.Items.AddRange(new object[] { "Theo khoảng ngày", "Theo tháng", "Theo quý", "Theo năm" });
            cboKieu.SelectedIndex = 1;
            cboKieu.SelectedIndexChanged += (_, _) => UpdateKieuUI();

            lblTu = new Label { Text = "Từ ngày", Location = new Point(275, 16), AutoSize = true };
            dtTu = new DateTimePicker { Location = new Point(335, 12), Size = new Size(125, 26), Format = DateTimePickerFormat.Short, Value = DateTime.Now.AddMonths(-1) };
            lblDen = new Label { Text = "Đến ngày", Location = new Point(475, 16), AutoSize = true };
            dtDen = new DateTimePicker { Location = new Point(545, 12), Size = new Size(125, 26), Format = DateTimePickerFormat.Short };
            lblNam1 = new Label { Text = "Năm", Location = new Point(275, 16), AutoSize = true };
            cboNam1 = new ComboBox { Location = new Point(320, 12), Size = new Size(95, 26), DropDownStyle = ComboBoxStyle.DropDownList };

            var btnTK = new Button { Text = "Thống kê", Location = new Point(690, 10), Size = new Size(110, 32), BackColor = Color.FromArgb(13, 110, 253), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnTK.FlatAppearance.BorderSize = 0;
            btnTK.Click += (_, _) => OnThongKe();
            pnlFilter1.Controls.AddRange(new Control[] { new Label { Text = "Kiểu xem", Location = new Point(16, 16), AutoSize = true }, cboKieu, lblTu, dtTu, lblDen, dtDen, lblNam1, cboNam1, btnTK });

            dgvThuChi = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            dgvThuChi.Columns.AddRange(
                new DataGridViewTextBoxColumn { DataPropertyName = "Ky", HeaderText = "Kỳ thống kê", Width = 150 },
                new DataGridViewTextBoxColumn { DataPropertyName = "SoHoaDon", HeaderText = "Số HĐ", Width = 75, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "ThuTienPhong", HeaderText = "Thu tiền phòng", Width = 135, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "ThuDichVu", HeaderText = "Thu dịch vụ", Width = 130, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Thu", HeaderText = "Tổng thu", Width = 140, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "SoPhieuNhap", HeaderText = "Số PN kho", Width = 80, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Chi", HeaderText = "Chi nhập VT", Width = 135, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "LoiNhuan", HeaderText = "Chênh lệch Thu - Chi", Width = 155, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } }
            );
            dgvThuChi.CellFormatting += (_, e) =>
            {
                if (e.RowIndex < 0 || e.CellStyle == null) return;
                if (e.RowIndex == dgvThuChi.Rows.Count - 1) ApplySummaryRowFormatting(dgvThuChi, e);
            };

            var pnlSum1 = new Panel { Dock = DockStyle.Bottom, Height = 46, BackColor = Color.White };
            lblThu = new Label { Location = new Point(16, 13), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(13, 110, 253) };
            lblChi = new Label { Location = new Point(290, 13), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(217, 119, 6) };
            lblLoiNhuan = new Label { Location = new Point(560, 13), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            pnlSum1.Controls.AddRange(new Control[] { lblThu, lblChi, lblLoiNhuan });

            tabThuChi.Controls.Add(dgvThuChi);
            tabThuChi.Controls.Add(pnlSum1);
            tabThuChi.Controls.Add(pnlFilter1);

            // Tab 2, 3, 4: Quy 1-4
            (tabNV, cboNamNV, dgvNV) = CreateQuarterTab("Theo Nhân viên (Quý)", "Nhân viên", () => RefreshNV());
            (tabKH, cboNamKH, dgvKH) = CreateQuarterTab("Theo Khách hàng (Quý)", "Khách hàng", () => RefreshKH());
            (tabPDV, cboNamPDV, dgvPDV) = CreateQuarterTab("Theo Phòng & Dịch vụ (Quý)", "Phòng / Dịch vụ", () => RefreshPDV());

            tabMain.TabPages.AddRange(new[] { tabThuChi, tabNV, tabKH, tabPDV });

            Controls.Add(tabMain);
            Controls.Add(pnlTop);
        }

        private (TabPage Tab, ComboBox CboNam, DataGridView Grid) CreateQuarterTab(string title, string firstColHeader, Action onChanged)
        {
            var tab = new TabPage(title);
            var pnl = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Color.White };
            var cbo = new ComboBox { Location = new Point(70, 11), Size = new Size(100, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cbo.SelectedIndexChanged += (_, _) => onChanged();
            pnl.Controls.AddRange(new Control[] { new Label { Text = "Năm", Location = new Point(16, 15), AutoSize = true }, cbo });

            var grid = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            grid.Columns.AddRange(
                new DataGridViewTextBoxColumn { DataPropertyName = "Ten", HeaderText = firstColHeader, Width = 280 },
                new DataGridViewTextBoxColumn { DataPropertyName = "Q1", HeaderText = "Quý 1", Width = 125, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Q2", HeaderText = "Quý 2", Width = 125, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Q3", HeaderText = "Quý 3", Width = 125, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Q4", HeaderText = "Quý 4", Width = 125, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TongCong", HeaderText = "Tổng cộng", Width = 145, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } }
            );
            grid.CellFormatting += (s, e) => { if (s is DataGridView g) ApplySummaryRowFormatting(g, e); };

            tab.Controls.Add(grid);
            tab.Controls.Add(pnl);
            return (tab, cbo, grid);
        }

        private void ApplySummaryRowFormatting(DataGridView grid, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex != grid.Rows.Count - 1 || e.CellStyle == null) return;
            e.CellStyle.Font = _boldFont;
            e.CellStyle.BackColor = Color.FromArgb(243, 239, 230);
            e.CellStyle.SelectionBackColor = Color.FromArgb(230, 224, 212);
            e.CellStyle.SelectionForeColor = Color.Black;
        }

        private void LoadData()
        {
            _bus.LoadData();
            var nam = _bus.GetNam();
            foreach (var cbo in new[] { cboNam1, cboNamNV, cboNamKH, cboNamPDV })
            {
                cbo.Items.Clear();
                foreach (int n in nam) cbo.Items.Add(n);
                if (cbo.Items.Count > 0) cbo.SelectedIndex = 0;
            }
            UpdateKieuUI();
            OnThongKe();
        }

        private static int NamChon(ComboBox cbo) => cbo.SelectedItem is int n ? n : DateTime.Now.Year;

        private void UpdateKieuUI()
        {
            bool khoang = cboKieu.SelectedIndex == 0;
            bool canNam = cboKieu.SelectedIndex == 1 || cboKieu.SelectedIndex == 2;
            lblTu.Visible = dtTu.Visible = lblDen.Visible = dtDen.Visible = khoang;
            lblNam1.Visible = cboNam1.Visible = canNam;
        }

        private void OnThongKe()
        {
            List<ThongKeThuChiDto> rows;
            switch (cboKieu.SelectedIndex)
            {
                case 0:
                    string err = _bus.KiemTraKhoang(dtTu.Value, dtDen.Value);
                    if (err != "") { MessageBox.Show(err, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                    rows = _bus.TheoKhoang(dtTu.Value, dtDen.Value);
                    break;
                case 1: rows = _bus.TheoThang(NamChon(cboNam1)); break;
                case 2: rows = _bus.TheoQuy(NamChon(cboNam1)); break;
                default: rows = _bus.TheoNam(); break;
            }
            dgvThuChi.DataSource = null;
            dgvThuChi.DataSource = rows;
            dgvThuChi.ClearSelection();
            if (rows.Count > 0)
            {
                var tong = rows[^1];
                lblThu.Text = $"Tổng thu: {tong.Thu:N0} đ";
                lblChi.Text = $"Tổng chi kho: {tong.Chi:N0} đ";
                lblLoiNhuan.Text = $"Chênh lệch Thu - Chi: {tong.LoiNhuan:N0} đ";
                lblLoiNhuan.ForeColor = tong.LoiNhuan >= 0 ? ColorTranslator.FromHtml("#27AE60") : Color.Firebrick;
            }
        }

        private void RefreshNV() => ShowQuy(dgvNV, _bus.TheoNhanVien(NamChon(cboNamNV)));
        private void RefreshKH() => ShowQuy(dgvKH, _bus.TheoKhachHang(NamChon(cboNamKH)));
        private void RefreshPDV() => ShowQuy(dgvPDV, _bus.TheoPhongDichVu(NamChon(cboNamPDV)));

        private static void ShowQuy(DataGridView g, List<ThongKeQuyDto> rows)
        {
            g.DataSource = null;
            g.DataSource = rows;
            g.ClearSelection();
        }

        private (string Title, string Subtitle, string FileBase, DataGridView Grid) GetCurrentExportInfo()
        {
            if (tabImport != null && dgvImport != null && tabMain.SelectedTab == tabImport)
            {
                string impTitle = string.IsNullOrWhiteSpace(lblImportTitle?.Text) ? "DỮ LIỆU EXCEL ĐÃ NHẬP" : lblImportTitle.Text;
                string impSub = lblImportSub?.Text ?? _importedFileName;
                string baseName = Path.GetFileNameWithoutExtension(_importedFileName);
                if (string.IsNullOrWhiteSpace(baseName)) baseName = "Excel_Imported";
                return (impTitle, impSub, baseName, dgvImport);
            }
            if (tabMain.SelectedTab == tabNV)
                return ("THỐNG KÊ HÓA ĐƠN THEO NHÂN VIÊN", $"Năm {NamChon(cboNamNV)} (hóa đơn hoàn tất)", $"ThongKe_NhanVien_{NamChon(cboNamNV)}", dgvNV);
            if (tabMain.SelectedTab == tabKH)
                return ("THỐNG KÊ HÓA ĐƠN THEO KHÁCH HÀNG", $"Năm {NamChon(cboNamKH)} (hóa đơn hoàn tất)", $"ThongKe_KhachHang_{NamChon(cboNamKH)}", dgvKH);
            if (tabMain.SelectedTab == tabPDV)
                return ("THỐNG KÊ DOANH THU PHÒNG & DỊCH VỤ", $"Năm {NamChon(cboNamPDV)}", $"ThongKe_PhongDichVu_{NamChon(cboNamPDV)}", dgvPDV);

            string sub = cboKieu.SelectedIndex switch
            {
                0 => $"Từ {dtTu.Value:dd/MM/yyyy} đến {dtDen.Value:dd/MM/yyyy}",
                1 => $"Theo tháng - Năm {NamChon(cboNam1)}",
                2 => $"Theo quý - Năm {NamChon(cboNam1)}",
                _ => "Theo các năm"
            };
            return ("THỐNG KÊ THU - CHI KHÁCH SẠN", sub, "ThongKe_ThuChi", dgvThuChi);
        }

        private void ImportExcelReport()
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Chọn file Excel (.xlsx) để nhập / xem dữ liệu",
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                InitialDirectory = Directory.Exists(ThongKeExportHelper.XlsxFolderPath) ? ThongKeExportHelper.XlsxFolderPath : string.Empty
            };
            if (ofd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                _importedWorkbook = ExcelXlsxHelper.ReadWorkbook(ofd.FileName);
                _importedFileName = Path.GetFileName(ofd.FileName);
                EnsureImportTab();

                cboImportSheet!.SelectedIndexChanged -= CboImportSheet_Changed;
                cboImportSheet.Items.Clear();
                foreach (var s in _importedWorkbook.Sheets)
                    cboImportSheet.Items.Add(s.SheetName);
                cboImportSheet.Enabled = cboImportSheet.Items.Count > 1;
                cboImportSheet.SelectedIndexChanged += CboImportSheet_Changed;

                if (cboImportSheet.Items.Count > 0)
                    cboImportSheet.SelectedIndex = 0;

                RenderImportedSheet();
                tabMain.SelectedTab = tabImport;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nhập file Excel thất bại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EnsureImportTab()
        {
            if (tabImport != null) return;

            tabImport = new TabPage("Excel đã nhập");
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.White, Padding = new Padding(14, 8, 14, 8) };
            lblImportTitle = new Label { Location = new Point(14, 8), AutoSize = true, Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), ForeColor = UiTheme.CharcoalDark };
            lblImportSub = new Label { Location = new Point(14, 32), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Italic), ForeColor = UiTheme.MutedText };

            var lblSheet = new Label { Text = "Sheet:", Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(pnlHeader.Width - 220, 18), AutoSize = true };
            cboImportSheet = new ComboBox { Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(pnlHeader.Width - 170, 14), Size = new Size(155, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            pnlHeader.Controls.AddRange(new Control[] { lblImportTitle, lblImportSub, lblSheet, cboImportSheet });

            dgvImport = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            DgvHelper.Format(dgvImport);
            dgvImport.AutoGenerateColumns = true;

            tabImport.Controls.Add(dgvImport);
            tabImport.Controls.Add(pnlHeader);
            tabMain.TabPages.Add(tabImport);
        }

        private void CboImportSheet_Changed(object? sender, EventArgs e) => RenderImportedSheet();

        private void RenderImportedSheet()
        {
            if (_importedWorkbook == null || cboImportSheet == null || dgvImport == null) return;
            int idx = cboImportSheet.SelectedIndex;
            if (idx < 0 || idx >= _importedWorkbook.Sheets.Count) return;

            var parsed = ExcelXlsxHelper.ParseAsReportTable(_importedWorkbook.Sheets[idx]);
            lblImportTitle!.Text = string.IsNullOrWhiteSpace(parsed.Title) ? $"Dữ liệu file: {_importedFileName}" : parsed.Title;
            lblImportSub!.Text = string.IsNullOrWhiteSpace(parsed.Subtitle)
                ? $"File: {_importedFileName} | Sheet: {_importedWorkbook.Sheets[idx].SheetName} ({parsed.Rows.Count} dòng)"
                : $"{parsed.Subtitle} | File: {_importedFileName} ({parsed.Rows.Count} dòng)";

            var dt = new DataTable();
            for (int c = 0; c < parsed.Headers.Count; c++)
            {
                string colName = parsed.Headers[c];
                string uniqueName = colName;
                int suffix = 2;
                while (dt.Columns.Contains(uniqueName))
                    uniqueName = $"{colName} ({suffix++})";
                dt.Columns.Add(uniqueName, typeof(string));
            }

            foreach (var row in parsed.Rows)
            {
                var dr = dt.NewRow();
                for (int c = 0; c < dt.Columns.Count; c++)
                    dr[c] = c < row.Count ? row[c] : string.Empty;
                dt.Rows.Add(dr);
            }

            dgvImport.DataSource = null;
            dgvImport.DataSource = dt;
            dgvImport.ClearSelection();
        }

        private void ExportCurrentTab(bool isPdf)
        {
            var (title, subtitle, fileBase, grid) = GetCurrentExportInfo();
            if (grid.Rows.Count == 0) { MessageBox.Show("Không có dữ liệu để xuất."); return; }

            string outputPath = isPdf ? ThongKeExportHelper.GetPdfPath(fileBase) : ThongKeExportHelper.GetXlsxPath(fileBase);
            try
            {
                if (isPdf)
                {
                    if (ThongKeExportHelper.ExportToPdf(outputPath, title, subtitle, grid, out string err))
                        MessageBox.Show($"Đã xuất PDF thành công:\n{outputPath}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show(string.IsNullOrEmpty(err) ? "Không tạo được file PDF." : err, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    ThongKeExportHelper.ExportToXlsx(outputPath, title, subtitle, grid);
                    MessageBox.Show($"Đã xuất Excel (.xlsx) thành công:\n{outputPath}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xuất file thất bại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
