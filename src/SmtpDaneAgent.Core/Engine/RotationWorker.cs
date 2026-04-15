using SmtpDaneAgent.Core.Abstractions;
using Microsoft.Extensions.Hosting;

namespace SmtpDaneAgent.Core.Engine;

public sealed class RotationWorker : IHostedService
{
    private readonly IRotationEngine _engine;

    public RotationWorker(IRotationEngine engine)
    {
        _engine = engine;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await _engine.RunAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}