namespace SmtpDaneAgent.Infrastructure.DnsServices.Cloudflare;

public class CloudflareSettings
{
    public string ApiToken { get; init; } = null!;
    public string ZoneId { get; init; } = null!;
}