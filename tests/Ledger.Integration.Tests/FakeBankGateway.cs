using Ledger.Core;

namespace Ledger.Integration.Tests;

// Stands in for the bank's sandbox API, which takes about 9 seconds to open a session.
public sealed class FakeBankGateway : IBankGateway
{
    public static readonly TimeSpan HandshakeTime = TimeSpan.FromSeconds(9);

    public Task ConnectAsync(CancellationToken ct = default) => Task.Delay(HandshakeTime, ct);

    public Task<string> SettleAsync(Invoice invoice, CancellationToken ct = default) =>
        Task.FromResult($"BANK-{invoice.Currency}-{invoice.Id}");
}
