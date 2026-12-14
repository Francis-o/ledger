namespace Ledger.Core;

public interface IBankGateway
{
    Task ConnectAsync(CancellationToken ct = default);
    Task<string> SettleAsync(Invoice invoice, CancellationToken ct = default);
}

public sealed class SettlementService(IBankGateway gateway)
{
    // Opens a bank session, reads the exported invoice file, settles it and returns the bank reference.
    public async Task<string> SettleFileAsync(string path, CancellationToken ct = default)
    {
        await gateway.ConnectAsync(ct);
        var invoice = InvoiceExporter.Read(path);
        if (invoice.Amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(path), "Amount must be positive.");
        return await gateway.SettleAsync(invoice, ct);
    }
}
