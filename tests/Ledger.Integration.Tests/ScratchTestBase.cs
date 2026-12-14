using Ledger.Core;
using Ledger.Tests.Shared;

namespace Ledger.Integration.Tests;

// Common setup: a clean scratch folder and a settlement service wired to the fake bank.
public abstract class ScratchTestBase
{
    protected readonly string Dir = TestScratch.Reset();
    protected readonly SettlementService Service = new(new FakeBankGateway());

    // Test data shared by the test classes: (invoice id, amount).
    public static IEnumerable<object[]> Rows(int count) =>
        Enumerable.Range(1, count).Select(i => new object[] { $"S{i:00}", 10m * i });

    protected string ExportOne(string id, decimal amount, string currency = "NGN") =>
        InvoiceExporter.Export([new Invoice(id, "Test Customer", amount, currency)], Dir)[0];
}
