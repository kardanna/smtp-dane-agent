namespace SmtpDaneAgent.Core;

public readonly record struct CetificatePathData
{
    public string FullchainPath { get; }
    public string PrivkeyPath { get; }
    public string? CertPath { get; }
    public string? ChainPath { get; }

    public CetificatePathData(
        string fullchainPath,
        string privkeyPath,
        string? certPath = null,
        string? chainPath = null)
    {
        if (string.IsNullOrWhiteSpace(fullchainPath))
            throw new ArgumentException("Path cannot be empty", nameof(fullchainPath));
        
        if (string.IsNullOrWhiteSpace(privkeyPath))
            throw new ArgumentException("Path cannot be empty", nameof(privkeyPath));
        
        FullchainPath = fullchainPath;
        PrivkeyPath = privkeyPath;
        CertPath = certPath;
        ChainPath = chainPath;
    }
}