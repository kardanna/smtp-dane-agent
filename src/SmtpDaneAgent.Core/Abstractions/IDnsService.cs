using SmtpDaneAgent.Abstractions;

namespace SmtpDaneAgent.Core.Abstractions;

public interface IDnsService
{
    Task<List<TslaRecord>> ListTlsaRecordsAsync(CancellationToken cancellationToken);
    Task<string> CreateTlsaRecordAsync(string record);
    Task<string> DeleteTlsaRecordAsync(string reocrdId);
}