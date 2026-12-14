using System.Globalization;
using Ledger.Core;

namespace Ledger.Core.Tests;

public class InvoiceTests
{
    [Theory]
    [InlineData("A1", "Acme", "120.50", "NGN", "A1,Acme,120.50,NGN")]
    [InlineData("A2", "Bolt", "99", "NGN", "A2,Bolt,99,NGN")]
    [InlineData("A3", "Cora", "0.05", "USD", "A3,Cora,0.05,USD")]
    public void Formats_a_csv_line(string id, string customer, string amount, string currency, string expected)
    {
        var invoice = new Invoice(id, customer, decimal.Parse(amount, CultureInfo.InvariantCulture), currency);

        Assert.Equal(expected, invoice.ToCsvLine());
    }
}
