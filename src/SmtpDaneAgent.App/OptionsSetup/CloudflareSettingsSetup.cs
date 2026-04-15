using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using SmtpDaneAgent.Infrastructure.DnsServices.Cloudflare;

namespace SmtpDaneAgent.App.OptionsSetup;

public class CloudflareSettingsSetup : IConfigureOptions<CloudflareSettings>
{
    private const string SECTION_NAME = "Cloudflare";
    private readonly IConfiguration _configuration;

    public CloudflareSettingsSetup(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public void Configure(CloudflareSettings options)
    {
        _configuration.GetSection(SECTION_NAME).Bind(options);
    }
}