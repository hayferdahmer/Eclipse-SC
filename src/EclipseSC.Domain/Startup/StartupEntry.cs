namespace EclipseSC.Domain.Startup;

public enum StartupEntryScope
{
    CurrentUser,
    AllUsers
}

public enum StartupRegistryView
{
    Native,
    Registry32,
    Registry64
}

public sealed record StartupEntry(
    string Id,
    string Name,
    string Command,
    string Source,
    StartupEntryScope Scope,
    StartupRegistryView RegistryView);

public sealed record StartupInventorySnapshot(
    IReadOnlyList<StartupEntry> Entries,
    IReadOnlyList<string> Warnings,
    DateTimeOffset CapturedAt);
