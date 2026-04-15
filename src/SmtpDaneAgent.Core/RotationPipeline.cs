using SmtpDaneAgent.Core.Abstractions;
using SmtpDaneAgent.Core.Context;

namespace SmtpDaneAgent.Core;

public class RotationPipeline
{
    private readonly IReadOnlyList<IRotationStep> _steps;

    public async Task RunAsync(RotationContext ctx, CancellationToken ct)
    {
        var executed = new Stack<ITransactionalStep>();

        foreach (var step in _steps)
        {
            try
            {
                await step.ExecuteAsync(ctx, ct);

                if (step is ITransactionalStep tx)
                    executed.Push(tx);
            }
            catch
            {
                while (executed.Count > 0)
                {
                    var rollbackStep = executed.Pop();
                    try
                    {
                        await rollbackStep.RollbackAsync(ctx, ct);
                    }
                    catch { /* swallow or log */ }
                }

                throw;
            }
        }
    }
}