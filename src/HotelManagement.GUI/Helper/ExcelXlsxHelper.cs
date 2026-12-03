using System.Globalization;
using System.IO.Compression;
using System.Security;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace HotelManagement.GUI.Helper;

internal sealed class ExcelRowData
{
    public int RowNumber { get; init; }
    public List<string> Cells { get; init; } = new();

    public string GetCell(int index) => index >= 0 && index < Cells.Count ? Cells[index] : string.Empty;
}

internal sealed class ExcelSheetData
{
    public string SheetName { get; init; } = "Sheet1";
    public List<ExcelRowData> Rows { get; init; } = new();
}

internal sealed class ExcelWorkbookData
{
    public List<ExcelSheetData> Sheets { get; init; } = new();
}

internal sealed class ParsedReportSheet
{
    public string Title { get; init; } = string.Empty;
    public string Subtitle { get; init; } = string.Empty;
    public List<string> Headers { get; init; } = new();
    public List<List<string>> Rows { get; init; } = new();
}

internal static class ExcelXlsxHelper
{
    private static readonly XmlReaderSettings SafeXmlSettings = new()
    {
        DtdProcessing = DtdProcessing.Prohibit,
        IgnoreWhitespace = false
    };

    public static ExcelWorkbookData ReadWorkbook(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("Không tìm thấy file Excel.", filePath);

        using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var zip = new ZipArchive(fs, ZipArchiveMode.Read);

        var sharedStrings = ReadSharedStrings(zip);
        var sheetEntries = ResolveSheetEntries(zip);
        if (sheetEntries.Count == 0)
            throw new InvalidDataException("File Excel không chứa trang tính (worksheet) hợp lệ.");

        var sheets = new List<ExcelSheetData>();
        foreach (var (name, entry) in sheetEntries)
        {
            sheets.Add(ReadWorksheet(name, entry, sharedStrings));
        }

        return new ExcelWorkbookData { Sheets = sheets };
    }

    public static ParsedReportSheet ParseAsReportTable(ExcelSheetData sheet)
    {
        var nonEmpty = sheet.Rows;
        if (nonEmpty.Count == 0)
            return new ParsedReportSheet();

        int headerIdx = 0;
        string title = string.Empty;
        string subtitle = string.Empty;

        int firstMultiColIdx = nonEmpty.FindIndex(r => r.Cells.Count(c => !string.IsNullOrWhiteSpace(c)) > 1);
        if (firstMultiColIdx > 0 && firstMultiColIdx <= 5)
        {
            headerIdx = firstMultiColIdx;
            if (nonEmpty[0].Cells.Count(c => !string.IsNullOrWhiteSpace(c)) == 1)
                title = nonEmpty[0].Cells.First(c => !string.IsNullOrWhiteSpace(c)).Trim();
            if (headerIdx >= 2 && nonEmpty[1].Cells.Count(c => !string.IsNullOrWhiteSpace(c)) == 1)
                subtitle = nonEmpty[1].Cells.First(c => !string.IsNullOrWhiteSpace(c)).Trim();
        }

        var headerRow = nonEmpty[headerIdx];
        int colCount = nonEmpty.Skip(headerIdx).Max(r => r.Cells.Count);
        if (colCount <= 0) colCount = headerRow.Cells.Count;

        var headers = new List<string>(colCount);
        for (int c = 0; c < colCount; c++)
        {
            string h = headerRow.GetCell(c).Trim();
            headers.Add(string.IsNullOrEmpty(h) ? $"Cột {c + 1}" : h);
        }

        var rows = new List<List<string>>();
        for (int i = headerIdx + 1; i < nonEmpty.Count; i++)
        {
            var r = nonEmpty[i];
            var line = new List<string>(colCount);
            for (int c = 0; c < colCount; c++)
                line.Add(r.GetCell(c).Trim());
            rows.Add(line);
        }

        return new ParsedReportSheet
        {
            Title = title,
            Subtitle = subtitle,
            Headers = headers,
            Rows = rows
        };
    }

    public static string NormalizeHeader(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;

        string replaced = input.Trim().Replace('đ', 'd').Replace('Đ', 'D');
        string decomposed = replaced.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(decomposed.Length);
        foreach (char ch in decomposed)
        {
            var cat = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (cat == UnicodeCategory.NonSpacingMark) continue;
            if (char.IsLetterOrDigit(ch))
                sb.Append(char.ToLowerInvariant(ch));
            else if (char.IsWhiteSpace(ch) || ch is '_' or '-' or '/')
                sb.Append(' ');
        }

        return string.Join(' ', sb.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }

    public static string CompactHeader(string? input) =>
        NormalizeHeader(input).Replace(" ", string.Empty);

    public static bool TryParseDecimal(string? raw, out decimal value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(raw)) return false;

        string s = raw.Trim();
        if (decimal.TryParse(s, NumberStyles.Number | NumberStyles.AllowExponent, CultureInfo.InvariantCulture, out value))
            return true;

        var vi = CultureInfo.GetCultureInfo("vi-VN");
        if (decimal.TryParse(s, NumberStyles.Number, vi, out value))
            return true;

        string digitsOnly = s.Replace(".", string.Empty).Replace(",", string.Empty).Replace(" ", string.Empty);
        return decimal.TryParse(digitsOnly, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
    }

    public static bool TryParseInt(string? raw, out int value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(raw)) return false;
        if (int.TryParse(raw.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
            return true;
        if (TryParseDecimal(raw, out decimal dec) && dec == Math.Truncate(dec) && dec >= int.MinValue && dec <= int.MaxValue)
        {
            value = (int)dec;
            return true;
        }
        return false;
    }

    public static void ExportTableToXlsx(
        string filePath,
        string sheetName,
        IReadOnlyList<string> headers,
        IReadOnlyList<IReadOnlyList<object?>> rows,
        string? title = null,
        string? subtitle = null)
    {
        string safeSheetName = SanitizeSheetName(sheetName);
        using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
        using var zip = new ZipArchive(fs, ZipArchiveMode.Create);

        WriteEntry(zip, "[Content_Types].xml", BuildContentTypesXml());
        WriteEntry(zip, "_rels/.rels", BuildRootRelsXml());
        WriteEntry(zip, "xl/workbook.xml", BuildWorkbookXml(safeSheetName));
        WriteEntry(zip, "xl/_rels/workbook.xml.rels", BuildWorkbookRelsXml());
        WriteEntry(zip, "xl/styles.xml", BuildStylesXml());
        WriteEntry(zip, "xl/worksheets/sheet1.xml", BuildSimpleSheetXml(title, subtitle, headers, rows));
    }

    public static void ExportGridToXlsx(
        string filePath,
        string sheetName,
        DataGridView grid,
        string? title = null,
        string? subtitle = null)
    {
        var cols = grid.Columns.Cast<DataGridViewColumn>()
            .Where(c => c.Visible)
            .OrderBy(c => c.DisplayIndex)
            .ToList();

        var headers = cols.Select(c => c.HeaderText).ToList();
        var dataRows = new List<IReadOnlyList<object?>>();

        foreach (DataGridViewRow row in grid.Rows)
        {
            if (row.IsNewRow) continue;
            var values = new List<object?>(cols.Count);
            foreach (var col in cols)
            {
                object? val = row.Cells[col.Index].Value;
                if (val == null || val is DBNull)
                    values.Add(string.Empty);
                else if (TryGetNumeric(val, out decimal num))
                    values.Add(num);
                else
                    values.Add(FormatCellText(col, val));
            }
            dataRows.Add(values);
        }

        ExportTableToXlsx(filePath, sheetName, headers, dataRows, title, subtitle);
    }

    private static List<string> ReadSharedStrings(ZipArchive zip)
    {
        var result = new List<string>();
        var entry = FindEntry(zip, "xl/sharedStrings.xml");
        if (entry == null) return result;

        using var stream = entry.Open();
        using var reader = XmlReader.Create(stream, SafeXmlSettings);
        var doc = XDocument.Load(reader);
        if (doc.Root == null) return result;

        foreach (var si in doc.Root.Elements().Where(e => e.Name.LocalName == "si"))
        {
            var text = string.Concat(si.Descendants().Where(e => e.Name.LocalName == "t").Select(t => t.Value));
            result.Add(text);
        }

        return result;
    }

    private static List<(string Name, ZipArchiveEntry Entry)> ResolveSheetEntries(ZipArchive zip)
    {
        var results = new List<(string, ZipArchiveEntry)>();
        var wbEntry = FindEntry(zip, "xl/workbook.xml");
        var relsEntry = FindEntry(zip, "xl/_rels/workbook.xml.rels");

        if (wbEntry != null && relsEntry != null)
        {
            var relMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            using (var rs = relsEntry.Open())
            using (var rr = XmlReader.Create(rs, SafeXmlSettings))
            {
                var relDoc = XDocument.Load(rr);
                foreach (var rel in relDoc.Root?.Elements().Where(e => e.Name.LocalName == "Relationship") ?? Enumerable.Empty<XElement>())
                {
                    string? id = rel.Attribute("Id")?.Value;
                    string? target = rel.Attribute("Target")?.Value;
                    if (!string.IsNullOrWhiteSpace(id) && !string.IsNullOrWhiteSpace(target))
                        relMap[id] = NormalizeZipTarget(target);
                }
            }

            using var ws = wbEntry.Open();
            using var wr = XmlReader.Create(ws, SafeXmlSettings);
            var wbDoc = XDocument.Load(wr);
            foreach (var sheetElem in wbDoc.Descendants().Where(e => e.Name.LocalName == "sheet"))
            {
                string name = sheetElem.Attribute("name")?.Value ?? "Sheet";
                string? rid = sheetElem.Attributes().FirstOrDefault(a => a.Name.LocalName == "id")?.Value;
                if (!string.IsNullOrWhiteSpace(rid) && relMap.TryGetValue(rid, out string? target))
                {
                    var targetEntry = FindEntry(zip, target);
                    if (targetEntry != null)
                        results.Add((name, targetEntry));
                }
            }
        }

        if (results.Count == 0)
        {
            var fallback = zip.Entries
                .Where(e => e.FullName.StartsWith("xl/worksheets/sheet", StringComparison.OrdinalIgnoreCase) &&
                            e.FullName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                .OrderBy(e => e.FullName, StringComparer.OrdinalIgnoreCase)
                .ToList();
            for (int i = 0; i < fallback.Count; i++)
                results.Add(($"Sheet{i + 1}", fallback[i]));
        }

        return results;
    }

    private static string NormalizeZipTarget(string target)
    {
        string clean = target.Replace('\\', '/').TrimStart('/');
        if (!clean.StartsWith("xl/", StringComparison.OrdinalIgnoreCase))
            clean = "xl/" + clean;
        return clean;
    }

    private static ZipArchiveEntry? FindEntry(ZipArchive zip, string path) =>
        zip.Entries.FirstOrDefault(e => e.FullName.Replace('\\', '/').Equals(path, StringComparison.OrdinalIgnoreCase));

    private static ExcelSheetData ReadWorksheet(string sheetName, ZipArchiveEntry entry, List<string> sharedStrings)
    {
        using var stream = entry.Open();
        using var reader = XmlReader.Create(stream, SafeXmlSettings);
        var doc = XDocument.Load(reader);

        var rows = new List<ExcelRowData>();
        var sheetData = doc.Root?.Elements().FirstOrDefault(e => e.Name.LocalName == "sheetData");
        if (sheetData == null)
            return new ExcelSheetData { SheetName = sheetName, Rows = rows };

        int autoRow = 1;
        foreach (var rowElem in sheetData.Elements().Where(e => e.Name.LocalName == "row"))
        {
            int rowNum = int.TryParse(rowElem.Attribute("r")?.Value, out int parsedRow) ? parsedRow : autoRow;
            autoRow = rowNum + 1;

            var cells = new List<string>();
            int autoCol = 0;
            foreach (var cellElem in rowElem.Elements().Where(e => e.Name.LocalName == "c"))
            {
                string? cellRef = cellElem.Attribute("r")?.Value;
                int colIdx = TryParseColumnIndex(cellRef, out int parsedCol) ? parsedCol : autoCol;
                autoCol = colIdx + 1;

                while (cells.Count <= colIdx)
                    cells.Add(string.Empty);

                cells[colIdx] = ReadCellValue(cellElem, sharedStrings);
            }

            while (cells.Count > 0 && string.IsNullOrEmpty(cells[^1]))
                cells.RemoveAt(cells.Count - 1);

            if (cells.Any(c => !string.IsNullOrWhiteSpace(c)))
            {
                rows.Add(new ExcelRowData
                {
                    RowNumber = rowNum,
                    Cells = cells
                });
            }
        }

        return new ExcelSheetData
        {
            SheetName = sheetName,
            Rows = rows
        };
    }

    private static string ReadCellValue(XElement cellElem, List<string> sharedStrings)
    {
        string? cellType = cellElem.Attribute("t")?.Value;
        if (cellType == "inlineStr")
        {
            var isElem = cellElem.Elements().FirstOrDefault(e => e.Name.LocalName == "is");
            if (isElem == null) return string.Empty;
            return string.Concat(isElem.Descendants().Where(e => e.Name.LocalName == "t").Select(t => t.Value));
        }

        string raw = cellElem.Elements().FirstOrDefault(e => e.Name.LocalName == "v")?.Value ?? string.Empty;
        if (cellType == "s")
        {
            if (int.TryParse(raw, out int idx) && idx >= 0 && idx < sharedStrings.Count)
                return sharedStrings[idx];
            return string.Empty;
        }

        if (cellType == "b")
            return raw == "1" ? "TRUE" : "FALSE";

        if (cellType is "str" or "e")
            return raw;

        if (!string.IsNullOrEmpty(raw) && (raw.Contains('E') || raw.Contains('e')) &&
            decimal.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal dec))
        {
            return dec.ToString(CultureInfo.InvariantCulture);
        }

        return raw;
    }

    private static bool TryParseColumnIndex(string? cellRef, out int colIndex)
    {
        colIndex = 0;
        if (string.IsNullOrWhiteSpace(cellRef)) return false;

        int acc = 0;
        bool hasLetter = false;
        foreach (char ch in cellRef)
        {
            if (ch is >= 'A' and <= 'Z')
            {
                acc = acc * 26 + (ch - 'A' + 1);
                hasLetter = true;
            }
            else if (ch is >= 'a' and <= 'z')
            {
                acc = acc * 26 + (ch - 'a' + 1);
                hasLetter = true;
            }
            else
            {
                break;
            }
        }

        if (!hasLetter) return false;
        colIndex = acc - 1;
        return colIndex >= 0;
    }

    private static string SanitizeSheetName(string name)
    {
        var invalid = new[] { '\\', '/', '?', '*', '[', ']', ':' };
        var clean = new string((name ?? "Sheet1").Where(c => !invalid.Contains(c)).ToArray()).Trim();
        if (string.IsNullOrEmpty(clean)) clean = "Sheet1";
        return clean.Length > 31 ? clean[..31] : clean;
    }

    internal static void WriteEntry(ZipArchive zip, string entryName, string content)
    {
        var entry = zip.CreateEntry(entryName, CompressionLevel.Optimal);
        using var writer = new StreamWriter(entry.Open(), new UTF8Encoding(false));
        writer.Write(content);
    }

    internal static string BuildContentTypesXml() => """
        <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
        <Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
          <Default Extension="rels" ContentType="application/vnd.openxmlformats-officedocument.relationships+xml"/>
          <Default Extension="xml" ContentType="application/xml"/>
          <Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>
          <Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>
          <Override PartName="/xl/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml"/>
        </Types>
        """;

    internal static string BuildRootRelsXml() => """
        <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
        <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
          <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/>
        </Relationships>
        """;

    internal static string BuildWorkbookXml(string sheetName)
    {
        string escaped = SecurityElement.Escape(sheetName) ?? "Sheet1";
        return $"""
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main"
                      xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships">
              <sheets>
                <sheet name="{escaped}" sheetId="1" r:id="rId1"/>
              </sheets>
            </workbook>
            """;
    }

    internal static string BuildWorkbookRelsXml() => """
        <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
        <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
          <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/>
          <Relationship Id="rId2" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/>
        </Relationships>
        """;

    internal static string BuildStylesXml() => """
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

    private static string BuildSimpleSheetXml(
        string? title,
        string? subtitle,
        IReadOnlyList<string> headers,
        IReadOnlyList<IReadOnlyList<object?>> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
        sb.AppendLine("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">");
        sb.AppendLine("  <cols>");
        for (int i = 0; i < headers.Count; i++)
        {
            double width = Math.Max(18, Math.Min(42, headers[i].Length * 1.4 + 6));
            sb.AppendLine($"    <col min=\"{i + 1}\" max=\"{i + 1}\" width=\"{width.ToString("0.##", CultureInfo.InvariantCulture)}\" customWidth=\"1\"/>");
        }
        sb.AppendLine("  </cols>");
        sb.AppendLine("  <sheetData>");

        int rowIdx = 1;
        if (!string.IsNullOrWhiteSpace(title))
        {
            sb.AppendLine($"    <row r=\"{rowIdx}\">{InlineStrCell("A", rowIdx, 1, title)}</row>");
            rowIdx++;
        }

        if (!string.IsNullOrWhiteSpace(subtitle))
        {
            sb.AppendLine($"    <row r=\"{rowIdx}\">{InlineStrCell("A", rowIdx, 2, subtitle)}</row>");
            rowIdx++;
        }

        if (!string.IsNullOrWhiteSpace(title) || !string.IsNullOrWhiteSpace(subtitle))
            rowIdx++;

        sb.Append($"    <row r=\"{rowIdx}\">");
        for (int c = 0; c < headers.Count; c++)
            sb.Append(InlineStrCell(ColLetter(c), rowIdx, 3, headers[c]));
        sb.AppendLine("</row>");
        rowIdx++;

        foreach (var r in rows)
        {
            sb.Append($"    <row r=\"{rowIdx}\">");
            for (int c = 0; c < headers.Count; c++)
            {
                string colRef = ColLetter(c);
                object? val = c < r.Count ? r[c] : string.Empty;
                if (TryGetNumeric(val, out decimal num))
                    sb.Append($"<c r=\"{colRef}{rowIdx}\" s=\"5\"><v>{num.ToString(CultureInfo.InvariantCulture)}</v></c>");
                else
                    sb.Append(InlineStrCell(colRef, rowIdx, 4, val?.ToString() ?? string.Empty));
            }
            sb.AppendLine("</row>");
            rowIdx++;
        }

        sb.AppendLine("  </sheetData>");
        sb.AppendLine("</worksheet>");
        return sb.ToString();
    }

    internal static string InlineStrCell(string col, int row, int style, string value)
    {
        string escaped = SecurityElement.Escape(value) ?? string.Empty;
        return $"<c r=\"{col}{row}\" t=\"inlineStr\" s=\"{style}\"><is><t>{escaped}</t></is></c>";
    }

    internal static string ColLetter(int index)
    {
        var sb = new StringBuilder();
        while (index >= 0)
        {
            sb.Insert(0, (char)('A' + (index % 26)));
            index = index / 26 - 1;
        }
        return sb.ToString();
    }

    internal static bool TryGetNumeric(object? val, out decimal num)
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

    internal static string FormatCellText(DataGridViewColumn col, object? val)
    {
        if (val == null || val is DBNull) return string.Empty;
        if (val is IFormattable fmt && !string.IsNullOrEmpty(col.DefaultCellStyle.Format))
            return fmt.ToString(col.DefaultCellStyle.Format, CultureInfo.CurrentCulture);
        return val.ToString() ?? string.Empty;
    }
}
