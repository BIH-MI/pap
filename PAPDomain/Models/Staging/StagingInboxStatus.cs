namespace PAP.Domain.Models.Staging
{
    public enum IntegrationInboxStatus : byte
    {
        New = 0,
        Processing,
        Processed,
        Failed
    }
}
