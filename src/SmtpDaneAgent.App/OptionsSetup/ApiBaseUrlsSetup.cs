using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using SmtpDaneAgent.Infrastructure.DnsServices;

namespace SmtpDaneAgent.App.OptionsSetup;

public class ApiBaseUrlsSetup : IConfigureOptions<ApiBaseUrls>
{
    private const string SECTION_NAME = "ApiBaseUrls";
    private readonly IConfiguration _configuration;

    public ApiBaseUrlsSetup(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public void Configure(ApiBaseUrls options)
    {
        _configuration.GetSection(SECTION_NAME).Bind(options);
    }
}