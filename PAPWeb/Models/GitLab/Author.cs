namespace PAP.Web.Models.GitLab
{
    public class Author
    {
        public int id { get; set; }
        public required string username { get; set; }
        public required string name { get; set; }
        public required string state { get; set; }
        public bool locked { get; set; }
        public required string avatar_url { get; set; }
        public required string web_url { get; set; }
    }
}