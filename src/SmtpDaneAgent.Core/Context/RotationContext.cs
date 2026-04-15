namespace SmtpDaneAgent.Core.Context;

public class RotationContext
{
    public string Host { get; init; } = null!;
    public string TlsaName { get; init; } = null!;

    //public string CloudflareApiToken { get; init; } = null!;
    //public string CloudflareZoneId { get; init; } = null!;

    public string NewTlsaHash { get; set; }
    public CetificatePathData StagedCertificates { get; set; }
    public string?  NewTlsaRecordId { get; set; }
    public Dictionary<string, string> OldSymlinks { get; } = [];
}