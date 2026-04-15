using SmtpDaneAgent.Core.Abstractions;
using SmtpDaneAgent.Core.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace SmtpDaneAgent.Core.Engine;

public class RotationEngine : IRotationEngine
{
    private readonly TestOptions _options;
    private readonly ILogger<RotationEngine> _logger;

    public RotationEngine(
        IOptions<TestOptions> options,
        ILogger<RotationEngine> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine($"Options: Test1 = {_options.Test1}, Test2 = {_options.Test2}");
        _logger.LogInformation("Logging information!");
    }
}