namespace Ledger.Tests.Shared;

// Scratch folder for tests that write files.
public static class TestScratch
{
    public static readonly string Root = Path.Combine(Path.GetTempPath(), "ledger-tests");

    // Wipes the folder so each test starts clean.
    public static string Reset()
    {
        if (Directory.Exists(Root)) Directory.Delete(Root, recursive: true);
        Directory.CreateDirectory(Root);
        return Root;
    }
}
