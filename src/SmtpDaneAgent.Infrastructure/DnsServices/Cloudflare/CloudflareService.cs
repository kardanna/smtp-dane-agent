using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SmtpDaneAgent.Abstractions;
using SmtpDaneAgent.Core.Abstractions;

namespace SmtpDaneAgent.Infrastructure.DnsServices.Cloudflare;

public sealed class CloudflareService : IDnsService
{
    private readonly ILogger<CloudflareService> _logger;

    private readonly HttpClient _http;

    private readonly string _zoneId;

    public CloudflareService(
        ILogger<CloudflareService> logger,
        HttpClient httpClient,
        IOptions<ApiBaseUrls> apiBaseUrls,
        IOptions<CloudflareSettings> cloudflareSettings)
    {
        _logger = logger;
        _http = httpClient;
        _http.BaseAddress = new Uri(apiBaseUrls.Value.Cloudflare);
        _http.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", cloudflareSettings.Value.ApiToken);
        
        _zoneId = cloudflareSettings.Value.ZoneId;
    }

    public Task<List<TslaRecord>> ListTlsaRecordsAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<string> CreateTlsaRecordAsync(string record)
    {
        throw new NotImplementedException();
    }

    public Task<string> DeleteTlsaRecordAsync(string reocrdId)
    {
        throw new NotImplementedException();
    }    
}