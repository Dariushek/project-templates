using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace RsConsole;

internal static partial class Program
{
    public const int Success = 0;
    public const int Failure = 1;
    public const int Cancelled = 130;

    public static async Task<int> Main(string[] args)
    {
        using var host = CreateBuilder().Build();
        return await RunAsync(host, args);
    }

    /// <summary>Tests call it too, to replace services before the host is built.</summary>
    public static HostApplicationBuilder CreateBuilder()
    {
        // Arguments belong to App, not to configuration. Settings sit next to the executable, wherever it runs from.
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
        {
            ContentRootPath = AppContext.BaseDirectory,
        });

        // Standard output is for results only.
        builder.Logging.AddConsole(options => options.LogToStandardErrorThreshold = LogLevel.Trace);

        builder.Services.AddSingleton(new ConsoleOutput(Console.Out, Console.Error));
        builder.Services.AddSingleton<App>();

        return builder;
    }

    public static async Task<int> RunAsync(IHost host, string[] args)
    {
        // Starting the host turns Ctrl+C and SIGTERM into the stopping token.
        await host.StartAsync();
        var stopping = host.Services.GetRequiredService<IHostApplicationLifetime>().ApplicationStopping;
        var logger = host.Services.GetRequiredService<ILogger<App>>();

        try
        {
            return await host.Services.GetRequiredService<App>().RunAsync(args, stopping);
        }
        catch (OperationCanceledException) when (stopping.IsCancellationRequested)
        {
            return Cancelled;
        }
#pragma warning disable CA1031 // Last resort: log and exit with a code instead of a crash dump.
        catch (Exception exception)
#pragma warning restore CA1031
        {
            LogUnhandled(logger, exception);
            return Failure;
        }
        finally
        {
            await host.StopAsync(CancellationToken.None);
        }
    }

    [LoggerMessage(Level = LogLevel.Critical, Message = "Unhandled exception")]
    private static partial void LogUnhandled(ILogger logger, Exception exception);
}
