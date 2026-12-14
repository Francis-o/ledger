namespace Ledger.Integration.Tests;

public class PayoutTests : ScratchTestBase
{
    [Theory]
    [MemberData(nameof(Rows), 16, MemberType = typeof(ScratchTestBase))]
    public async Task Settles_a_usd_payout(string id, decimal amount)
    {
        var path = ExportOne(id, amount, "USD");

        var reference = await Service.SettleFileAsync(path);

        Assert.Equal($"BANK-USD-{id}", reference);
    }
}
