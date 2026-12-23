//#if (cli)
using System.CommandLine;

//#endif
namespace RsConsole;

/// <summary>The work. Returns the exit code.</summary>
internal sealed class App(ConsoleOutput output)
{
    public async Task<int> RunAsync(string[] args, CancellationToken cancellationToken)
    {
//#if (cli)
        var root = new RootCommand("RsConsole");
        root.SetAction((_, _) => Task.FromResult(Program.Success));

        var configuration = new InvocationConfiguration
        {
            Output = output.Out,
            Error = output.Error,
            // The host handles Ctrl+C, Program handles exceptions and sets the exit codes.
            ProcessTerminationTimeout = null,
            EnableDefaultExceptionHandler = false,
        };

        return await root.Parse(args).InvokeAsync(configuration, cancellationToken);
//#else
        // Replace with the work.
        await output.Out.WriteLineAsync($"Hello, {string.Join(' ', args)}".AsMemory(), cancellationToken);
        return Program.Success;
//#endif
    }
}
