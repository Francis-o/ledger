using Ledger.Core;
using Ledger.Tests.Shared;

namespace Ledger.Core.Tests;

public class ExporterTests
{
    [Fact]
    public void Writes_one_file_per_invoice()
    {
        var dir = TestScratch.Reset();
        var invoices = new[]
        {
            new Invoice("A1", "Acme", 120.50m, "NGN"),
            new Invoice("A2", "Bolt", 99m, "NGN"),
            new Invoice("A3", "Cora", 15.25m, "USD"),
        };

        InvoiceExporter.Export(invoices, dir);

        Assert.Equal(3, Directory.GetFiles(dir, "*.csv").Length);
    }

    [Fact]
    public void Round_trips_an_invoice()
    {
        var dir = TestScratch.Reset();
        var original = new Invoice("B7", "Dune", 42.10m, "EUR");

        var path = InvoiceExporter.Export([original], dir)[0];

        Assert.Equal(original, InvoiceExporter.Read(path));
    }

    [Fact]
    public void Exports_a_batch_of_any_size()
    {
        var dir = TestScratch.Reset();
        var count = Random.Shared.Next(1, 2001);
        var invoices = Enumerable.Range(1, count).Select(i => new Invoice($"R{i}", "Batch", i, "NGN"));

        InvoiceExporter.Export(invoices, dir);

        Assert.Equal(count, Directory.GetFiles(dir, "*.csv").Length);
    }
}
