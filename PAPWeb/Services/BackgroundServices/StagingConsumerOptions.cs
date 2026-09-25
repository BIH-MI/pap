namespace PAP.Web.Services.BackgroundServices
{
    public class StagingConsumerOptions
    {
        public bool Enabled { get; set; } = false;
        public int BatchSize { get; set; } = 10;
        public int PollIntervalSeconds { get; set; } = 30;

        public int StartHourLocal { get; set; } = 1;
        public int EndHourLocal { get; set; } = 5;

        public string ServicePrincipalClientId { get; set; } = "fdpg-consumer";
    }
}
