using Ledger.Core;

namespace Ledger.Integration.Tests;

[Trait("Category", "smoke")]
public class BatchExportTests : ScratchTestBase
{
    [Theory]
    [InlineData(2)]
    [InlineData(5)]
    public async Task Batch_export_keeps_every_file(int count)
    {
        var invoices = Enumerable.Range(1, count).Select(i => new Invoice($"B{i}", "Batch", i, "NGN"));
        InvoiceExporter.Export(invoices, Dir);

        await new FakeBankGateway().ConnectAsync();

        Assert.Equal(count, Directory.GetFiles(Dir, "*.csv").Length);
    }
}
