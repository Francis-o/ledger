namespace Ledger.Integration.Tests;

public class SettlementTests : ScratchTestBase
{
    [Theory]
    [MemberData(nameof(Rows), 16, MemberType = typeof(ScratchTestBase))]
    public async Task Settles_an_exported_invoice(string id, decimal amount)
    {
        var path = ExportOne(id, amount);

        var reference = await Service.SettleFileAsync(path);

        Assert.Equal($"BANK-NGN-{id}", reference);
    }
}
