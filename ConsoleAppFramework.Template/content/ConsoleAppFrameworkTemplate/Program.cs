using ConsoleAppFramework;
using Microsoft.Extensions.Logging;

namespace ConsoleAppFrameworkTemplate;

public static class Program
{
    public static async Task<int> Main(string[] args)
    {
        var app = ConsoleApp.Create();

        app.ConfigureDefaultConfiguration();
        app.ConfigureLogging((configuration, builder) =>
        {
            builder.AddConsole();
            builder.AddDebug();
        });

        app.ConfigureServices((configuration, collection) =>
        {

        });

        await app.RunAsync(args);

        return Environment.ExitCode;
    }
}