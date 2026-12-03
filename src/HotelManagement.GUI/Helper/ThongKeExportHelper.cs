using System.Drawing.Printing;
using System.Globalization;
using System.IO.Compression;
using System.Security;
using System.Text;

namespace HotelManagement.GUI.Helper;

internal static class ThongKeExportHelper
{
    public static string XlsxFolderPath => EnsureSubFolder("xlsx");
    public static string PdfFolderPath => EnsureSubFolder("pdf");

    public static string GetXlsxPath(string fileBase) =>
        Path.Combine(XlsxFolderPath, $"{fileBase}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");

    public static string GetPdfPath(string fileBase) =>
        Path.Combine(PdfFolderPath, $"{fileBase}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");

    private static string EnsureSubFolder(string subFolder)
    {
        string folder = Path.Combine(ResolveSrcThongKeFolder(), subFolder);
        Directory.CreateDirectory(folder);
        return folder;
    }

    private static string ResolveSrcThongKeFolder()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            if (dir.Name.Equals("src", StringComparison.OrdinalIgnoreCase))
                return Path.Combine(dir.FullName, "ThongKe");

            string candidateSrc = Path.Combine(dir.FullName, "src");
            if (Directory.Exists(candidateSrc))
                return Path.Combine(candidateSrc, "ThongKe");

            dir = dir.Parent;
        }
        return Path.Combine(AppContext.BaseDirectory, "ThongKe");
    }

    public static void ExportToXlsx(string filePath, string title, string subtitle, DataGridView grid)
    {
        var cols = grid.Columns.Cast<DataGridViewColumn>()
            .Where(c => c.Visible)
            .OrderBy(c => c.DisplayIndex)
            .ToList();

        var rows = grid.Rows.Cast<DataGridViewRow>()
            .Where(r => !r.IsNewRow)
            .ToList();

        using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
        using var zip = new ZipArchive(fs, ZipArchiveMode.Create);

        WriteEntry(zip, "[Content_Types].xml", BuildContentTypesXml());
        WriteEntry(zip, "_rels/.rels", BuildRootRelsXml());
        WriteEntry(zip, "xl/workbook.xml", BuildWorkbookXml());
        WriteEntry(zip, "xl/_rels/workbook.xml.rels", BuildWorkbookRelsXml());
        WriteEntry(zip, "xl/styles.xml", BuildStylesXml());
        WriteEntry(zip, "xl/worksheets/sheet1.xml", BuildSheetXml(title, subtitle, cols, rows));
    }

    public static bool ExportToPdf(string filePath, string title, string subtitle, DataGridView grid, out string error)
    {
        error = string.Empty;
        if (!PrinterSettings.InstalledPrinters.Cast<string>().Any(p =>
            p.Equals("Microsoft Print to PDF", StringComparison.OrdinalIgnoreCase)))
        {
            error = "Máy chưa bật Microsoft Print to PDF. Hãy bật tại Windows Features.";
            return false;
        }

        var cols = grid.Columns.Cast<DataGridViewColumn>()
            .Where(c => c.Visible)
            .OrderBy(c => c.DisplayIndex)
            .ToList();

        var rows = grid.Rows.Cast<DataGridViewRow>()
            .Where(r => !r.IsNewRow)
            .ToList();

        using var document = new PrintDocument();
        document.PrinterSettings.PrinterName = "Microsoft Print to PDF";
        document.PrinterSettings.PrintToFile = true;
        document.PrinterSettings.PrintFileName = filePath;
        document.PrintController = new StandardPrintController();
        document.DefaultPageSettings.PaperSize = new PaperSize("A4", 827, 1169);
        document.DefaultPageSettings.Landscape = cols.Count > 5;

        int rowIndex = 0;
        int page = 0;
        document.PrintPage += (_, e) =>
        {
            page++;
            DrawPage(e, title, subtitle, cols, rows, ref rowIndex, page);
        };
        document.Print();
        return File.Exists(filePath);
    }

    private static void WriteEntry(ZipArchive zip, string entryName, string content)
    {
        var entry = zip.CreateEntry(entryName, CompressionLevel.Optimal);
        using var writer = new StreamWriter(entry.Open(), new UTF8Encoding(false));
        writer.Write(content);
    }

    private static string BuildContentTypesXml() => """
        <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
        <Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
          <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
          <Default Extension="xml" ContentType="application/xml"/>
          <Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>
          <Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>
          <Override PartName="/xl/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml"/>
        </Types>
        """;

    private static string BuildRootRelsXml() => """
        <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
        <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
          <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/>
        </Relationships>
        """;

    private static string BuildWorkbookXml() => """
        <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
        <workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main"
                  xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships">
          <sheets>
            <sheet name="ThongKe" sheetId="1" r:id="rId1"/>
          </sheets>
        </workbook>
        """;

    private static string BuildWorkbookRelsXml() => """
        <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
        <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
          <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/>
          <Relationship Id="rId2" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/>
        </Relationships>
        """;

    private static string BuildStylesXml() => """
        <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
        <styleSheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">
          <numFmts count="1">
            <numFmt numFmtId="164" formatCode="#,##0"/>
          </numFmts>
          <fonts count="4">
            <font><sz val="11"/><name val="Segoe UI"/></font>
            <font><b/><sz val="14"/><name val="Segoe UI"/></font>
            <font><i/><sz val="10"/><color rgb="FF555555"/><name val="Segoe UI"/></font>
            <font><b/><sz val="11"/><name val="Segoe UI"/></font>
          </fonts>
          <fills count="4">
            <fill><patternFill patternType="none"/></fill>
            <fill><patternFill patternType="gray125"/></fill>
            <fill><patternFill patternType="solid"><fgColor rgb="FFE0E0E0"/></patternFill></fill>
            <fill><patternFill patternType="solid"><fgColor rgb="FFD5F5E3"/></patternFill></fill>
          </fills>
          <borders count="2">
            <border><left/><right/><top/><bottom/><diagonal/></border>
            <border>
              <left style="thin"><color rgb="FFB0B0B0"/></left>
              <right style="thin"><color rgb="FFB0B0B0"/></right>
              <top style="thin"><color rgb="FFB0B0B0"/></top>
              <bottom style="thin"><color rgb="FFB0B0B0"/></bottom>
              <diagonal/>
            </border>
          </borders>
          <cellStyleXfs count="1">
            <xf numFmtId="0" fontId="0" fillId="0" borderId="0"/>
          </cellStyleXfs>
          <cellXfs count="8">
            <xf numFmtId="0" fontId="0" fillId="0" borderId="0" xfId="0"/>
            <xf numFmtId="0" fontId="1" fillId="0" borderId="0" xfId="0" applyFont="1"/>
            <xf numFmtId="0" fontId="2" fillId="0" borderId="0" xfId="0" applyFont="1"/>
            <xf numFmtId="0" fontId="3" fillId="2" borderId="1" xfId="0" applyFont="1" applyFill="1" applyBorder="1"/>
            <xf numFmtId="0" fontId="0" fillId="0" borderId="1" xfId="0" applyBorder="1"/>
            <xf numFmtId="164" fontId="0" fillId="0" borderId="1" xfId="0" applyNumberFormat="1" applyBorder="1"/>
            <xf numFmtId="0" fontId="3" fillId="3" borderId="1" xfId="0" applyFont="1" applyFill="1" applyBorder="1"/>
            <xf numFmtId="164" fontId="3" fillId="3" borderId="1" xfId="0" applyNumberFormat="1" applyFont="1" applyFill="1" applyBorder="1"/>
          </cellXfs>
          <cellStyles count="1">
            <cellStyle name="Normal" xfId="0" builtinId="0"/>
          </cellStyles>
        </styleSheet>
        """;

    private static string BuildSheetXml(string title, string subtitle, List<DataGridViewColumn> cols, List<DataGridViewRow> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
        sb.AppendLine("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">");
        sb.AppendLine("  <cols>");
        for (int i = 0; i < cols.Count; i++)
        {
            double width = Math.Max(16, cols[i].Width / 6.5);
            sb.AppendLine($"    <col min=\"{i + 1}\" max=\"{i + 1}\" width=\"{width.ToString("0.##", CultureInfo.InvariantCulture)}\" customWidth=\"1\"/>");
        }
        sb.AppendLine("  </cols>");
        sb.AppendLine("  <sheetData>");

        int rowIdx = 1;
        sb.AppendLine($"    <row r=\"{rowIdx}\">{InlineStrCell("A", rowIdx, 1, title)}</row>");
        rowIdx++;

        if (!string.IsNullOrWhiteSpace(subtitle))
        {
            sb.AppendLine($"    <row r=\"{rowIdx}\">{InlineStrCell("A", rowIdx, 2, subtitle)}</row>");
            rowIdx++;
        }

        rowIdx++;
        sb.Append($"    <row r=\"{rowIdx}\">");
        for (int c = 0; c < cols.Count; c++)
            sb.Append(InlineStrCell(ColLetter(c), rowIdx, 3, cols[c].HeaderText));
        sb.AppendLine("</row>");
        rowIdx++;

        for (int r = 0; r < rows.Count; r++)
        {
            bool isTotal = r == rows.Count - 1;
            sb.Append($"    <row r=\"{rowIdx}\">");
            for (int c = 0; c < cols.Count; c++)
            {
                string colRef = ColLetter(c);
                object? val = rows[r].Cells[cols[c].Index].Value;
                if (TryGetNumeric(val, out decimal num))
                {
                    int style = isTotal ? 7 : 5;
                    sb.Append($"<c r=\"{colRef}{rowIdx}\" s=\"{style}\"><v>{num.ToString(CultureInfo.InvariantCulture)}</v></c>");
                }
                else
                {
                    int style = isTotal ? 6 : 4;
                    sb.Append(InlineStrCell(colRef, rowIdx, style, FormatCellText(cols[c], val)));
                }
            }
            sb.AppendLine("</row>");
            rowIdx++;
        }

        sb.AppendLine("  </sheetData>");
        sb.AppendLine("</worksheet>");
        return sb.ToString();
    }

    private static string InlineStrCell(string col, int row, int style, string value)
    {
        string escaped = SecurityElement.Escape(value) ?? "";
        return $"<c r=\"{col}{row}\" t=\"inlineStr\" s=\"{style}\"><is><t>{escaped}</t></is></c>";
    }

    private static string ColLetter(int index)
    {
        var sb = new StringBuilder();
        while (index >= 0)
        {
            sb.Insert(0, (char)('A' + (index % 26)));
            index = index / 26 - 1;
        }
        return sb.ToString();
    }

    private static bool TryGetNumeric(object? val, out decimal num)
    {
        num = 0;
        if (val == null || val is DBNull) return false;
        switch (val)
        {
            case int i: num = i; return true;
            case long l: num = l; return true;
            case decimal d: num = d; return true;
            case double db: num = (decimal)db; return true;
            case float f: num = (decimal)f; return true;
            default: return false;
        }
    }

    private static string FormatCellText(DataGridViewColumn col, object? val)
    {
        if (val == null || val is DBNull) return "";
        if (val is IFormattable fmt && !string.IsNullOrEmpty(col.DefaultCellStyle.Format))
            return fmt.ToString(col.DefaultCellStyle.Format, CultureInfo.CurrentCulture);
        return val.ToString() ?? "";
    }

    private static void DrawPage(PrintPageEventArgs e, string title, string subtitle,
        List<DataGridViewColumn> cols, List<DataGridViewRow> rows, ref int rowIndex, int page)
    {
        var g = e.Graphics!;
        using var font = new Font("Segoe UI", 9.5f);
        using var bold = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        using var titleFont = new Font("Segoe UI", 14f, FontStyle.Bold);
        using var subFont = new Font("Segoe UI", 9.5f, FontStyle.Italic);

        var m = e.MarginBounds;
        float x = m.Left, y = m.Top, w = m.Width;
        var center = new StringFormat { Alignment = StringAlignment.Center };
        var left = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap, LineAlignment = StringAlignment.Center };
        var right = new StringFormat { Alignment = StringAlignment.Far, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap, LineAlignment = StringAlignment.Center };

        if (page == 1)
        {
            g.DrawString("HOTEL MANAGEMENT", bold, Brushes.DimGray, new RectangleF(x, y, w, 20), center); y += 22;
            g.DrawString(title, titleFont, Brushes.Black, new RectangleF(x, y, w, 28), center); y += 30;
            if (!string.IsNullOrWhiteSpace(subtitle))
            {
                g.DrawString(subtitle, subFont, Brushes.DimGray, new RectangleF(x, y, w, 20), center); y += 22;
            }
            y += 8;
        }

        float totalW = cols.Sum(c => Math.Max(60f, c.Width));
        float[] cw = cols.Select(c => Math.Max(60f, c.Width) / totalW * w).ToArray();
        float[] cx = new float[cols.Count];
        float acc = x;
        for (int i = 0; i < cols.Count; i++) { cx[i] = acc; acc += cw[i]; }

        const float headerH = 26f, rowH = 22f;
        g.FillRectangle(Brushes.Gainsboro, x, y, w, headerH);
        for (int i = 0; i < cols.Count; i++)
        {
            bool isRight = cols[i].DefaultCellStyle.Alignment == DataGridViewContentAlignment.MiddleRight;
            g.DrawString(cols[i].HeaderText, bold, Brushes.Black, new RectangleF(cx[i] + 4, y, cw[i] - 8, headerH), isRight ? right : left);
        }
        y += headerH;
        g.DrawLine(Pens.Gray, x, y, x + w, y);

        while (rowIndex < rows.Count && y + rowH <= m.Bottom - 20)
        {
            bool isTotal = rowIndex == rows.Count - 1;
            if (isTotal)
            {
                using var greenBrush = new SolidBrush(ColorTranslator.FromHtml("#D5F5E3"));
                g.FillRectangle(greenBrush, x, y, w, rowH);
            }

            var row = rows[rowIndex++];
            for (int c = 0; c < cols.Count; c++)
            {
                object? val = row.Cells[cols[c].Index].Value;
                string txt = FormatCellText(cols[c], val);
                bool isRight = cols[c].DefaultCellStyle.Alignment == DataGridViewContentAlignment.MiddleRight || TryGetNumeric(val, out _);
                g.DrawString(txt, isTotal ? bold : font, Brushes.Black, new RectangleF(cx[c] + 4, y, cw[c] - 8, rowH), isRight ? right : left);
            }
            y += rowH;
            g.DrawLine(Pens.LightGray, x, y, x + w, y);
        }

        g.DrawString($"Trang {page} - Xuất lúc {DateTime.Now:dd/MM/yyyy HH:mm}", subFont, Brushes.Gray, new RectangleF(x, m.Bottom - 16, w, 16), right);
        e.HasMorePages = rowIndex < rows.Count;
    }
}
