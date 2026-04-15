using SmtpDaneAgent.Core.Context;

namespace SmtpDaneAgent.Core.Abstractions;

public interface IRotationStep
{
    Task ExecuteAsync(RotationContext ctx, CancellationToken ct);
}