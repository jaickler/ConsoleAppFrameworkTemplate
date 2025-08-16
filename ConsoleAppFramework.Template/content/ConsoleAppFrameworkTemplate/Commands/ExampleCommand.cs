using ConsoleAppFramework;
using Microsoft.Extensions.Logging;

namespace ConsoleAppFrameworkTemplate.Commands;

[RegisterCommands("example")]
public class ExampleCommand(ILogger<ExampleCommand> logger)
{
    private readonly ILogger<ExampleCommand> _logger = logger;

    /// <summary>
    /// Echoes the provided text back to the user.
    /// </summary>
    /// <param name="text">The text to echo.</param>
    /// <returns></returns>
    public int Echo([Argument] params string[] text)
    {
        var concatenatedText = string.Join(" ", text);
        Console.WriteLine(concatenatedText);
        _logger.LogTrace("Echoing user text: {text}",  concatenatedText);
        return 0;
    }
}