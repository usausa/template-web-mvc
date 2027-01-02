namespace Template.WebApp.Host.Reports;

using OysterReport;

using Template.WebApp.Host.Infrastructure.Reports;

public sealed class InvoiceReportBuilder
{
    private const string TemplatePath = "Assets/Reports/Invoice.xlsx";
    private const string SheetName = "請求書";
    private const int RowsPerPage = 25;
    private const string FontPath = "Assets/Fonts/ipaexg.ttf";

    private readonly EmbeddedFontResolver fontResolver = new(FontPath);

    private readonly TimeProvider timeProvider;

    public InvoiceReportBuilder(TimeProvider timeProvider)
    {
        this.timeProvider = timeProvider;
    }

    public byte[] Build(IReadOnlyList<DataEntity> entities)
    {
        var engine = new OysterReportEngine
        {
            FontResolver = fontResolver
        };

        using var workbook = new TemplateWorkbook(TemplatePath);
        EditWorkbook(workbook, entities);

        using var output = new MemoryStream();
        engine.GeneratePdf(workbook, output);
        return output.ToArray();
    }

    private void EditWorkbook(TemplateWorkbook workbook, IReadOnlyList<DataEntity> entities)
    {
        var today = timeProvider.GetLocalNow();
        var subTotal = entities.Sum(static e => (long)e.Value);
        var tax = (long)(subTotal * 0.1);

        var chunks = entities.Chunk(RowsPerPage).ToList();
        for (var i = 0; i < chunks.Count; i++)
        {
            var offset = i * RowsPerPage;
            var sheet = workbook.CopySheet(SheetName, $"{SheetName} ({i + 1})");
            if (i < chunks.Count - 1)
            {
                sheet.FindRows("SubTotal").Delete();
            }

            sheet.ReplacePlaceholders(chunks[i].Select((e, j) => new Dictionary<string, string?>
            {
                ["No"] = (offset + j + 1).ToString(CultureInfo.InvariantCulture),
                ["Item"] = e.Name,
                ["Qty"] = "1",
                ["Price"] = e.Value.ToString("N0", CultureInfo.InvariantCulture),
                ["Amount"] = e.Value.ToString("N0", CultureInfo.InvariantCulture)
            }));
        }

        workbook.RemoveSheet(SheetName);

        workbook.ReplacePlaceholders(new Dictionary<string, string?>
        {
            ["Subject"] = "御請求書",
            ["BillingTo"] = "サンプル株式会社",
            ["InvoiceDate"] = today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["InvoiceNo"] = $"INV-{today:yyyyMMdd}-001",
            ["DeliveryDate"] = today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["SubTotal"] = subTotal.ToString("N0", CultureInfo.InvariantCulture),
            ["Tax"] = tax.ToString("N0", CultureInfo.InvariantCulture),
            ["TotalAmount"] = (subTotal + tax).ToString("N0", CultureInfo.InvariantCulture)
        });
    }
}
