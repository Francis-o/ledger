using Ledger.Core;

namespace Ledger.Integration.Tests;

public class ReconciliationTests : ScratchTestBase
{
    [Theory]
    [MemberData(nameof(Rows), 16, MemberType = typeof(ScratchTestBase))]
    public async Task Exported_file_matches_after_settlement(string id, decimal amount)
    {
        var path = ExportOne(id, amount);

        await Service.SettleFileAsync(path);

        Assert.Equal(amount, InvoiceExporter.Read(path).Amount);
    }
}
