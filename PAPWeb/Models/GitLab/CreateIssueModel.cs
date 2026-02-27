namespace PAP.Web.Models.GitLab
{
    public class CreateIssueModel
    {
        public string title { get; set; }
        public string description { get; set; }
        public string labels { get; set; }
        public string add_labels { get; set; }
        public string remove_labels { get; set; }
        public int[] assignee_ids { get; set; }
        public int milestone_id { get; set; }
        public string due_date { get; set; }
        public bool confidential { get; set; }
        public int weight { get; set; }
        public bool discussion_locked { get; set; }
        public int epic_id { get; set; }
        public string issue_type { get; set; }
        public DateTimeOffset created_at { get; set; }
    }
}