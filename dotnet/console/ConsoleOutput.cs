namespace RsConsole;

/// <summary>Where the app writes. Never use <see cref="Console" /> directly, so tests can capture it.</summary>
internal sealed record ConsoleOutput(TextWriter Out, TextWriter Error);
