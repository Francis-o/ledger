namespace Ledger.Integration.Tests;

[Trait("Category", "smoke")]
public class StatementImportTests : ScratchTestBase
{
    [Theory]
    [MemberData(nameof(Rows), 2, MemberType = typeof(ScratchTestBase))]
    public async Task Imports_a_euro_statement(string id, decimal amount)
    {
        var path = ExportOne(id, amount, "EUR");

        var reference = await Service.SettleFileAsync(path);

        Assert.Equal($"BANK-EUR-{id}", reference);
    }
}
