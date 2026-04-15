namespace SmtpDaneAgent.Core.Abstractions;

public interface IRotationEngine
{
    Task RunAsync(CancellationToken cancellationToken);
}