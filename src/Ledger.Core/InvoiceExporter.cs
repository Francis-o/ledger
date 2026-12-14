using System.Globalization;

namespace Ledger.Core;

public static class InvoiceExporter
{
    // Writes one CSV file per invoice into the folder and returns the file paths.
    public static IReadOnlyList<string> Export(IEnumerable<Invoice> invoices, string folder)
    {
        var paths = new List<string>();
        foreach (var invoice in invoices)
        {
            var path = Path.Combine(folder, $"invoice-{invoice.Id}.csv");
            File.WriteAllText(path, "id,customer,amount,currency\n" + invoice.ToCsvLine() + "\n");
            paths.Add(path);
        }
        return paths;
    }

    public static Invoice Read(string path)
    {
        var f = File.ReadAllLines(path)[1].Split(',');
        return new Invoice(f[0], f[1], decimal.Parse(f[2], CultureInfo.InvariantCulture), f[3]);
    }
}
