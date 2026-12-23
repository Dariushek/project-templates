using Microsoft.Extensions.DependencyInjection;
using RsConsole;

namespace RsTests;

/// <summary>
/// Base of every test class. Each run gets its own host.
/// Add the Given helpers here. They set state by running the app.
/// </summary>
internal abstract class ConsoleFixture
{
    /// <summary>Runs the app with the arguments, as if typed on the command line.</summary>
    protected async Task<RunResult> RunAsync(params string[] args)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();

        var builder = Program.CreateBuilder();
        builder.Services.AddSingleton(new ConsoleOutput(output, error));
        ReplaceServices(builder.Services);

        using var host = builder.Build();
        var exitCode = await Program.RunAsync(host, args);

        return new RunResult(exitCode, output.ToString(), error.ToString());
    }

    /// <summary>Swap clients of services that cannot run locally for fakes.</summary>
    protected virtual void ReplaceServices(IServiceCollection services)
    {
    }
}
