using HotelManagement.GUI.Helper;

namespace HotelManagement.GUI.Forms.Dialogs;

internal sealed record ExcelImportColumn(
    string Key,
    string HeaderText,
    bool Required,
    object? SampleValue,
    params string[] Aliases);

internal sealed class ExcelImportInputRow
{
    public int RowNumber { get; init; }
    public Dictionary<string, string> Values { get; init; } = new(StringComparer.OrdinalIgnoreCase);

    public string Get(string key) => Values.TryGetValue(key, out var v) ? v.Trim() : string.Empty;
}

internal sealed class ExcelImportPreviewRow
{
    public int RowNumber { get; init; }
    public List<string> DisplayCells { get; init; } = new();
    public bool IsValid { get; init; }
    public string StatusText { get; init; } = string.Empty;
    public object? Payload { get; init; }
}

internal sealed class ExcelImportSpec
{
    public string Title { get; init; } = "Import dữ liệu từ Excel";
    public string SheetName { get; init; } = "Data";
    public string TemplateFileName { get; init; } = "Mau_Import.xlsx";
    public string Note { get; init; } = string.Empty;
    public string ActionVerb { get; init; } = "lưu";
    public IReadOnlyList<ExcelImportColumn> Columns { get; init; } = Array.Empty<ExcelImportColumn>();
    public IReadOnlyList<IReadOnlyList<object?>>? CustomTemplateRows { get; init; }
    public Func<IReadOnlyList<ExcelImportInputRow>, List<ExcelImportPreviewRow>> ParseAndValidate { get; init; } = _ => new();
    public Func<object, string> CommitItem { get; init; } = _ => string.Empty;
}

internal sealed class FrmImportExcel : Form
{
    private readonly ExcelImportSpec _spec;
    private ExcelWorkbookData? _workbook;
    private List<ExcelImportPreviewRow> _previewRows = new();

    private TextBox txtFile = null!;
    private ComboBox cboSheet = null!;
    private DataGridView dgv = null!;
    private Label lblSummary = null!;
    private CheckBox chkSkipErrors = null!;
    private Button btnImport = null!;

    public int ImportedCount { get; private set; }

    public FrmImportExcel(ExcelImportSpec spec)
    {
        _spec = spec;
        InitializeUI();
        DgvHelper.Format(dgv);
    }

    private void InitializeUI()
    {
        Text = _spec.Title;
        Size = new Size(1020, 650);
        MinimumSize = new Size(860, 520);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = UiTheme.WarmCanvas;
        Font = new Font("Segoe UI", 9.5F);

        var pnlTop = new Panel { Dock = DockStyle.Top, Height = string.IsNullOrWhiteSpace(_spec.Note) ? 62 : 84, BackColor = Color.White, Padding = new Padding(16, 12, 16, 10) };
        var lblTitle = UiTheme.CreatePageTitle(_spec.Title.ToUpperInvariant(), 16, 12);
        pnlTop.Controls.Add(lblTitle);

        if (!string.IsNullOrWhiteSpace(_spec.Note))
        {
            var lblNote = new Label
            {
                Text = _spec.Note,
                Location = new Point(16, 42),
                AutoSize = true,
                ForeColor = UiTheme.MutedText,
                Font = new Font("Segoe UI", 9F)
            };
            pnlTop.Controls.Add(lblNote);
        }
        pnlTop.Controls.Add(UiTheme.CreateGoldAccentLine());

        var pnlFile = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.White, Padding = new Padding(16, 10, 16, 10) };
        var lblFile = new Label { Text = "File Excel:", Location = new Point(16, 18), AutoSize = true };
        txtFile = new TextBox
        {
            Location = new Point(92, 14),
            Size = new Size(375, 27),
            ReadOnly = true,
            BackColor = Color.FromArgb(248, 250, 252),
            PlaceholderText = "Chọn file .xlsx cần nhập..."
        };
        var btnBrowse = MakeBtn("Chọn file (.xlsx)...", UiTheme.CharcoalDark, 477, 145, 30);
        btnBrowse.Location = new Point(477, 12);
        btnBrowse.Click += (_, _) => OnBrowse();

        var lblSheet = new Label { Text = "Sheet:", Location = new Point(636, 18), AutoSize = true };
        cboSheet = new ComboBox { Location = new Point(686, 14), Size = new Size(145, 27), DropDownStyle = ComboBoxStyle.DropDownList, Enabled = false };
        cboSheet.SelectedIndexChanged += (_, _) => LoadSelectedSheet();

        var btnTemplate = MakeBtn("Tải file mẫu (.xlsx)", UiTheme.GoldButton, 842, 150, 30);
        btnTemplate.Location = new Point(842, 12);
        btnTemplate.Click += (_, _) => OnSaveTemplate();

        pnlFile.Controls.AddRange(new Control[] { lblFile, txtFile, btnBrowse, lblSheet, cboSheet, btnTemplate });

        dgv = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
        dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colRow", HeaderText = "Dòng", FillWeight = 45 });
        foreach (var col in _spec.Columns)
        {
            string header = col.Required ? $"{col.HeaderText} *" : col.HeaderText;
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "col_" + col.Key, HeaderText = header, FillWeight = 110 });
        }
        dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colStatus", HeaderText = "Kiểm tra", FillWeight = 175 });
        dgv.CellFormatting += Dgv_CellFormatting;

        var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 64, BackColor = Color.White, Padding = new Padding(16, 12, 16, 12) };
        lblSummary = new Label
        {
            Text = "Chưa chọn file Excel. Bạn có thể tải file mẫu để xem định dạng cột.",
            Location = new Point(16, 10),
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = UiTheme.SlateText
        };
        chkSkipErrors = new CheckBox
        {
            Text = "Bỏ qua dòng lỗi, chỉ import các dòng hợp lệ",
            Location = new Point(16, 34),
            AutoSize = true,
            Checked = true
        };

        var btnCancel = MakeBtn("Đóng", Color.FromArgb(127, 140, 141), 0, 100, 36);
        btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCancel.Location = new Point(pnlBottom.Width - 295, 14);
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        btnImport = MakeBtn("Xác nhận Import", UiTheme.EmeraldPrimary, 0, 170, 36);
        btnImport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnImport.Location = new Point(pnlBottom.Width - 186, 14);
        btnImport.Enabled = false;
        btnImport.Click += (_, _) => OnCommit();

        pnlBottom.Controls.AddRange(new Control[] { lblSummary, chkSkipErrors, btnCancel, btnImport });

        Controls.Add(dgv);
        Controls.Add(pnlBottom);
        Controls.Add(pnlFile);
        Controls.Add(pnlTop);
    }

    private static Button MakeBtn(string text, Color bg, int x, int w, int h)
    {
        var b = new Button
        {
            Text = text,
            Location = new Point(x, 12),
            Size = new Size(w, h),
            BackColor = bg,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        b.FlatAppearance.BorderSize = 0;
        return b;
    }

    private void Dgv_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= _previewRows.Count || e.CellStyle == null) return;
        var row = _previewRows[e.RowIndex];
        if (!row.IsValid)
        {
            e.CellStyle.BackColor = Color.FromArgb(254, 242, 242);
            e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
            e.CellStyle.SelectionBackColor = Color.FromArgb(254, 226, 226);
            e.CellStyle.SelectionForeColor = Color.FromArgb(153, 27, 27);
        }
        else if (e.ColumnIndex == dgv.Columns.Count - 1)
        {
            e.CellStyle.ForeColor = Color.FromArgb(21, 128, 61);
            e.CellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
        }
    }

    private void OnBrowse()
    {
        using var ofd = new OpenFileDialog
        {
            Title = _spec.Title,
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            Multiselect = false
        };
        if (ofd.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            _workbook = ExcelXlsxHelper.ReadWorkbook(ofd.FileName);
            txtFile.Text = ofd.FileName;

            cboSheet.SelectedIndexChanged -= OnSheetChanged;
            cboSheet.Items.Clear();
            foreach (var s in _workbook.Sheets)
                cboSheet.Items.Add(s.SheetName);
            cboSheet.Enabled = cboSheet.Items.Count > 1;
            cboSheet.SelectedIndexChanged += OnSheetChanged;

            if (cboSheet.Items.Count > 0)
                cboSheet.SelectedIndex = 0;
            LoadSelectedSheet();
        }
        catch (Exception ex)
        {
            _workbook = null;
            _previewRows.Clear();
            dgv.Rows.Clear();
            btnImport.Enabled = false;
            lblSummary.Text = "Không đọc được file Excel.";
            MessageBox.Show("Không thể đọc file Excel:\n" + ex.Message, "Lỗi đọc file", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OnSheetChanged(object? sender, EventArgs e) => LoadSelectedSheet();

    private void LoadSelectedSheet()
    {
        dgv.Rows.Clear();
        _previewRows.Clear();
        btnImport.Enabled = false;

        if (_workbook == null || cboSheet.SelectedIndex < 0 || cboSheet.SelectedIndex >= _workbook.Sheets.Count)
            return;

        var sheet = _workbook.Sheets[cboSheet.SelectedIndex];
        if (sheet.Rows.Count == 0)
        {
            lblSummary.Text = "Sheet đang chọn không có dữ liệu.";
            return;
        }

        if (!TryExtractInputRows(sheet, out var inputRows, out string headerErr))
        {
            lblSummary.Text = headerErr;
            MessageBox.Show(headerErr, "Định dạng cột không khớp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (inputRows.Count == 0)
        {
            lblSummary.Text = "File chỉ có dòng tiêu đề, chưa có dòng dữ liệu nào.";
            return;
        }

        _previewRows = _spec.ParseAndValidate(inputRows);
        foreach (var pr in _previewRows)
        {
            var cells = new object[_spec.Columns.Count + 2];
            cells[0] = pr.RowNumber;
            for (int i = 0; i < _spec.Columns.Count; i++)
                cells[i + 1] = i < pr.DisplayCells.Count ? pr.DisplayCells[i] : string.Empty;
            cells[^1] = pr.StatusText;
            dgv.Rows.Add(cells);
        }
        dgv.ClearSelection();

        int validCount = _previewRows.Count(r => r.IsValid);
        int errorCount = _previewRows.Count - validCount;
        lblSummary.Text = $"Tổng: {_previewRows.Count} dòng  |  Hợp lệ: {validCount}  |  Lỗi: {errorCount}";
        lblSummary.ForeColor = errorCount == 0 ? Color.FromArgb(21, 128, 61) : UiTheme.SlateText;
        btnImport.Text = $"Xác nhận Import ({validCount})";
        btnImport.Enabled = validCount > 0;
    }

    private bool TryExtractInputRows(ExcelSheetData sheet, out List<ExcelImportInputRow> rows, out string error)
    {
        rows = new List<ExcelImportInputRow>();
        error = string.Empty;

        var aliasLookup = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var col in _spec.Columns)
        {
            aliasLookup[ExcelXlsxHelper.CompactHeader(col.HeaderText)] = col.Key;
            aliasLookup[ExcelXlsxHelper.CompactHeader(col.Key)] = col.Key;
            foreach (string alias in col.Aliases)
                aliasLookup[ExcelXlsxHelper.CompactHeader(alias)] = col.Key;
        }

        int bestRowIdx = -1;
        int bestMatches = 0;
        Dictionary<string, int> bestColMap = new();

        int scanLimit = Math.Min(10, sheet.Rows.Count);
        for (int r = 0; r < scanLimit; r++)
        {
            var colMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var rowCells = sheet.Rows[r].Cells;
            for (int c = 0; c < rowCells.Count; c++)
            {
                string compact = ExcelXlsxHelper.CompactHeader(rowCells[c]);
                if (string.IsNullOrEmpty(compact)) continue;
                if (aliasLookup.TryGetValue(compact, out string? key) && !colMap.ContainsKey(key))
                    colMap[key] = c;
            }

            if (colMap.Count > bestMatches)
            {
                bestMatches = colMap.Count;
                bestRowIdx = r;
                bestColMap = colMap;
            }
        }

        int minRequiredMatches = _spec.Columns.Count(c => c.Required) >= 2 ? 2 : 1;
        if (bestRowIdx < 0 || bestMatches < minRequiredMatches)
        {
            string expectedCols = string.Join(", ", _spec.Columns.Select(c => c.HeaderText));
            error = $"Không tìm thấy dòng tiêu đề phù hợp trong sheet \"{sheet.SheetName}\". Các cột cần có: {expectedCols}.";
            return false;
        }

        var missingRequired = _spec.Columns
            .Where(c => c.Required && !bestColMap.ContainsKey(c.Key))
            .Select(c => c.HeaderText)
            .ToList();

        if (missingRequired.Count > 0)
        {
            error = $"Thiếu cột bắt buộc: {string.Join(", ", missingRequired)}. Hãy tải file mẫu để xem đúng tên cột.";
            return false;
        }

        for (int r = bestRowIdx + 1; r < sheet.Rows.Count; r++)
        {
            var srcRow = sheet.Rows[r];
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            bool hasAnyMapped = false;

            foreach (var kv in bestColMap)
            {
                string val = srcRow.GetCell(kv.Value);
                values[kv.Key] = val;
                if (!string.IsNullOrWhiteSpace(val))
                    hasAnyMapped = true;
            }

            if (!hasAnyMapped) continue;

            rows.Add(new ExcelImportInputRow
            {
                RowNumber = srcRow.RowNumber,
                Values = values
            });
        }

        return true;
    }

    private void OnSaveTemplate()
    {
        using var sfd = new SaveFileDialog
        {
            Title = "Lưu file mẫu Excel",
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            FileName = _spec.TemplateFileName
        };
        if (sfd.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            var headers = _spec.Columns.Select(c => c.HeaderText).ToList();
            IReadOnlyList<IReadOnlyList<object?>> rows = _spec.CustomTemplateRows ?? new List<IReadOnlyList<object?>>
            {
                _spec.Columns.Select(c => c.SampleValue).ToList()
            };

            ExcelXlsxHelper.ExportTableToXlsx(sfd.FileName, _spec.SheetName, headers, rows);
            MessageBox.Show($"Đã tạo file mẫu Excel thành công:\n{sfd.FileName}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không thể lưu file mẫu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OnCommit()
    {
        var validRows = _previewRows.Where(r => r.IsValid && r.Payload != null).ToList();
        int errorCount = _previewRows.Count - validRows.Count;

        if (validRows.Count == 0)
        {
            MessageBox.Show("Không có dòng hợp lệ nào để import.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (errorCount > 0 && !chkSkipErrors.Checked)
        {
            MessageBox.Show(
                $"Đang có {errorCount} dòng lỗi.\nVui lòng sửa file Excel hoặc tích chọn \"Bỏ qua dòng lỗi, chỉ import các dòng hợp lệ\".",
                "Có dòng lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show(
                $"Xác nhận {_spec.ActionVerb} {validRows.Count} dòng hợp lệ" +
                (errorCount > 0 ? $" (bỏ qua {errorCount} dòng lỗi)?" : "?"),
                "Xác nhận Import",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        int success = 0;
        var runtimeErrors = new List<string>();
        foreach (var row in validRows)
        {
            string err = _spec.CommitItem(row.Payload!);
            if (string.IsNullOrEmpty(err))
                success++;
            else
                runtimeErrors.Add($"Dòng {row.RowNumber}: {err}");
        }

        ImportedCount = success;

        if (runtimeErrors.Count == 0)
        {
            MessageBox.Show(
                $"Import thành công {success} dòng!" + (errorCount > 0 ? $"\n(Đã bỏ qua {errorCount} dòng lỗi)" : ""),
                "Hoàn tất",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        else
        {
            string previewErrs = string.Join("\n", runtimeErrors.Take(8));
            if (runtimeErrors.Count > 8)
                previewErrs += $"\n... và {runtimeErrors.Count - 8} lỗi khác.";
            MessageBox.Show(
                $"Đã import thành công {success}/{validRows.Count} dòng.\nMột số dòng gặp lỗi khi lưu:\n{previewErrs}",
                "Kết quả Import",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            if (success > 0)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}
