namespace PAP.Web.Models.GitLab
{
    public class ProjectTemplate
    {
        // Project information
        public string RecordId { get; set; }
        public string Title { get; set; }
        public string Akronym { get; set; }
        public string ShortDesc { get; set; }
        public string BeginDate { get; set; }
        public string EndDate { get; set; }

        // Services
        public string HdpInvolvement { get; set; }
        public string PseudoType { get; set; }
        public string HpcNeeded { get; set; }

        // Contacts
        public ContactInfo Contact1 { get; set; }
        public ContactInfo Contact2 { get; set; }
        public ContactInfo Contact3 { get; set; }
        public ContactInfo Contact4 { get; set; }
        public ContactInfo Contact5 { get; set; }

        // data categories
        public string DataCategories { get; set; }

        // Ethics und data protection
        public string LegalBasis { get; set; }
        public string EthicsClearance { get; set; }
        public string PrivacyClearance { get; set; }
        public string PrivacyClearanceCtoCode { get; set; }
        public string Tbc { get; set; }

        // Links
        public string RcUrl { get; set; }
        public string WikiUrl { get; set; }
    }
}