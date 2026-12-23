namespace RsTests;

/// <summary>What one run of the app returned and wrote.</summary>
internal sealed record RunResult(int ExitCode, string Output, string Error);
