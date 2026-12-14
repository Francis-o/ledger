namespace Ledger.Integration.Tests;

public class RefundTests : ScratchTestBase
{
    [Theory]
    [MemberData(nameof(Rows), 16, MemberType = typeof(ScratchTestBase))]
    public async Task Rejects_a_negative_amount(string id, decimal amount)
    {
        var path = ExportOne(id, -amount);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => Service.SettleFileAsync(path));
    }
}
