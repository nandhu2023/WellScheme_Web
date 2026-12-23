using BAL;
using ClosedXML.Excel;
using Microsoft.Extensions.Caching.Memory;
using Model.BeneficiaryConsole;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Utils;

namespace TAHDCO.Services
{
    public sealed class ConsoleMemoryCacheAdapter : IConsoleCache
    {
        private readonly IMemoryCache _memoryCache;

        public ConsoleMemoryCacheAdapter(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public bool TryGetValue<T>(string key, out T? value)
            => _memoryCache.TryGetValue(key, out value);

        public void Set<T>(string key, T value, TimeSpan ttl)
            => _memoryCache.Set(key, value, ttl);
    }

    /// <summary>
    /// Generates Excel workbooks with note rows, IST timestamp, sheet rollover (>1,048,575 rows),
    /// and a configurable server concurrency semaphore (NFR-08 / CRM-07).
    /// </summary>
    public sealed class ConsoleExcelExportService
    {
        private const int MaxRowsPerSheet = 1048575;
        private readonly SemaphoreSlim _exportLimiter;

        public ConsoleExcelExportService(BeneficiaryConsoleOptions options)
        {
            int max = Math.Max(1, options.MaxConcurrentExports);
            _exportLimiter = new SemaphoreSlim(max, max);
        }

        public async Task<byte[]> BuildWorkbookAsync(
            string title,
            IReadOnlyList<string> notes,
            IReadOnlyList<string> columns,
            IReadOnlyList<IReadOnlyList<string>> rows,
            CancellationToken ct = default)
        {
            await _exportLimiter.WaitAsync(ct);
            try
            {
                using var wb = new XLWorkbook();
                int sheetIdx = 1;
                int rowOffset = 0;

                do
                {
                    string sheetName = sheetIdx == 1 ? "Data" : $"Data_{sheetIdx}";
                    var ws = wb.Worksheets.Add(sheetName);
                    int r = 1;

                    // Title & note rows
                    ws.Cell(r, 1).Value = title;
                    ws.Cell(r, 1).Style.Font.Bold = true;
                    ws.Cell(r, 1).Style.Font.FontSize = 13;
                    r++;

                    foreach (string note in notes)
                    {
                        if (string.IsNullOrWhiteSpace(note)) continue;
                        ws.Cell(r, 1).Value = note;
                        ws.Cell(r, 1).Style.Font.Italic = true;
                        r++;
                    }
                    ws.Cell(r, 1).Value = $"Downloaded {IstDateHelper.FormatExportTimestampIst()}";
                    ws.Cell(r, 1).Style.Font.Italic = true;
                    r += 2;

                    // Column headers
                    for (int c = 0; c < columns.Count; c++)
                    {
                        var cell = ws.Cell(r, c + 1);
                        cell.Value = columns[c];
                        cell.Style.Font.Bold = true;
                        cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#EEF3F8");
                    }
                    r++;

                    int availableDataRows = MaxRowsPerSheet - r;
                    int take = Math.Min(availableDataRows, rows.Count - rowOffset);
                    for (int i = 0; i < take; i++)
                    {
                        var dataRow = rows[rowOffset + i];
                        for (int c = 0; c < columns.Count && c < dataRow.Count; c++)
                        {
                            string val = dataRow[c] ?? string.Empty;
                            string colName = columns[c];
                            bool keepAsText = colName.Contains("Aadhaar", StringComparison.OrdinalIgnoreCase)
                                || colName.Contains("Mobile", StringComparison.OrdinalIgnoreCase)
                                || colName.Contains("Account", StringComparison.OrdinalIgnoreCase)
                                || colName.Contains("Phone", StringComparison.OrdinalIgnoreCase)
                                || colName.Contains("Pincode", StringComparison.OrdinalIgnoreCase);

                            var cell = ws.Cell(r, c + 1);
                            if (!keepAsText && val.Length <= 9 && long.TryParse(val, out long num) && !val.StartsWith("0", StringComparison.Ordinal))
                            {
                                cell.Value = num;
                            }
                            else
                            {
                                cell.Value = val;
                            }
                        }
                        r++;
                    }

                    ws.Columns().AdjustToContents(1, Math.Min(columns.Count, 30));
                    rowOffset += take;
                    sheetIdx++;
                }
                while (rowOffset < rows.Count);

                using var ms = new MemoryStream();
                wb.SaveAs(ms);
                return ms.ToArray();
            }
            finally
            {
                _exportLimiter.Release();
            }
        }
    }

    /// <summary>
    /// Generates landscape A4 PDF tables using QuestPDF with repeating headers, page numbers,
    /// IST timestamp, and bounded row cap to protect server memory.
    /// </summary>
    public sealed class ConsolePdfExportService
    {
        private readonly SemaphoreSlim _exportLimiter;
        private readonly int _maxPdfRows;

        static ConsolePdfExportService()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public ConsolePdfExportService(BeneficiaryConsoleOptions options, ReportSchedulerOptions schedulerOptions)
        {
            int max = Math.Max(1, options.MaxConcurrentExports);
            _exportLimiter = new SemaphoreSlim(max, max);
            _maxPdfRows = Math.Clamp(schedulerOptions.MaxPdfRows, 100, 10000);
        }

        public async Task<byte[]> BuildPdfAsync(
            string title,
            IReadOnlyList<string> notes,
            IReadOnlyList<string> columns,
            IReadOnlyList<IReadOnlyList<string>> rows,
            CancellationToken ct = default)
        {
            await _exportLimiter.WaitAsync(ct);
            try
            {
                ct.ThrowIfCancellationRequested();
                bool truncated = rows.Count > _maxPdfRows;
                var displayRows = truncated ? rows.Take(_maxPdfRows).ToList() : rows;
                string generatedAt = IstDateHelper.FormatExportTimestampIst();
                var cleanNotes = notes.Where(n => !string.IsNullOrWhiteSpace(n)).ToList();
                if (truncated)
                {
                    cleanNotes.Add($"Note: PDF preview shows the first {_maxPdfRows:N0} of {rows.Count:N0} matching rows. Choose Excel or Both for full rows.");
                }

                byte[] pdfBytes = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4.Landscape());
                        page.Margin(22);
                        page.DefaultTextStyle(x => x.FontSize(8).FontColor(Colors.Grey.Darken4));

                        page.Header().Column(col =>
                        {
                            col.Item().Row(row =>
                            {
                                row.RelativeItem().Text(title).Bold().FontSize(13).FontColor("#0B3A66");
                                row.ConstantItem(160).AlignRight().Text($"Generated {generatedAt}").FontSize(8).FontColor(Colors.Grey.Darken1);
                            });

                            foreach (string note in cleanNotes)
                            {
                                col.Item().PaddingTop(2).Text(note).Italic().FontSize(8).FontColor(Colors.Grey.Darken2);
                            }

                            col.Item().PaddingTop(5).LineHorizontal(1).LineColor("#CBD5E1");
                        });

                        page.Content().PaddingTop(8).Table(table =>
                        {
                            table.ColumnsDefinition(cols =>
                            {
                                for (int i = 0; i < columns.Count; i++)
                                {
                                    cols.RelativeColumn();
                                }
                            });

                            table.Header(header =>
                            {
                                foreach (string colName in columns)
                                {
                                    header.Cell()
                                        .Background("#0B3A66")
                                        .PaddingVertical(4)
                                        .PaddingHorizontal(4)
                                        .Text(colName)
                                        .Bold()
                                        .FontSize(7.5f)
                                        .FontColor(Colors.White);
                                }
                            });

                            if (displayRows.Count == 0)
                            {
                                table.Cell().ColumnSpan((uint)Math.Max(1, columns.Count))
                                    .Padding(12)
                                    .AlignCenter()
                                    .Text("No matching records found for this period and scope.")
                                    .Italic()
                                    .FontColor(Colors.Grey.Darken1);
                            }
                            else
                            {
                                for (int r = 0; r < displayRows.Count; r++)
                                {
                                    var rowVals = displayRows[r];
                                    string bg = (r % 2 == 1) ? "#F8FAFC" : "#FFFFFF";
                                    for (int c = 0; c < columns.Count; c++)
                                    {
                                        string val = c < rowVals.Count ? (rowVals[c] ?? string.Empty) : string.Empty;
                                        table.Cell()
                                            .Background(bg)
                                            .BorderBottom(0.5f)
                                            .BorderColor("#E2E8F0")
                                            .PaddingVertical(3)
                                            .PaddingHorizontal(4)
                                            .Text(val)
                                            .FontSize(7.5f);
                                    }
                                }
                            }
                        });

                        page.Footer().AlignCenter().Text(txt =>
                        {
                            txt.Span($"Total rows: {rows.Count:N0}   |   Page ").FontSize(8).FontColor(Colors.Grey.Darken1);
                            txt.CurrentPageNumber().FontSize(8).FontColor(Colors.Grey.Darken1);
                            txt.Span(" of ").FontSize(8).FontColor(Colors.Grey.Darken1);
                            txt.TotalPages().FontSize(8).FontColor(Colors.Grey.Darken1);
                        });
                    });
                }).GeneratePdf();

                return pdfBytes;
            }
            finally
            {
                _exportLimiter.Release();
            }
        }
    }
}
