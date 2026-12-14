using System.Globalization;

namespace Ledger.Core;

public sealed record Invoice(string Id, string Customer, decimal Amount, string Currency)
{
    public string ToCsvLine() =>
        string.Join(',', Id, Customer, Amount.ToString(CultureInfo.InvariantCulture), Currency);
}
