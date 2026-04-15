using SmtpDaneAgent.Core.Context;

namespace SmtpDaneAgent.Core.Abstractions;

public interface ITransactionalStep : IRotationStep
{
    Task RollbackAsync(RotationContext ctx, CancellationToken ct);
}