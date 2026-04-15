namespace SmtpDaneAgent.Abstractions;

public record TslaRecord
{
    public TslaRecord(
        string id,
        int certificateUsage,
        int selector,
        int matchingTyoe,
        string certificateAssociationData)
    {
        Id = id;
        CertificateUsage = certificateUsage;
        Selector = selector;
        MatchingTyoe = matchingTyoe;
        CertificateAssociationData = certificateAssociationData;
    }

    public string Id { get; set; }
    public int CertificateUsage { get; init; }
    public int Selector { get; init; }
    public int MatchingTyoe { get; init; }
    public string CertificateAssociationData { get; init; }
}