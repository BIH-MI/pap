namespace PAP.Web.Models.GitLab
{
    public class UpdateIssueModel
    {
        public required string Tttle { get; set; }
        public required string description { get; set; }
        public required string state_event { get; set; }
        public required string labels { get; set; }
        public required string add_labels { get; set; }
        public required string remove_labels { get; set; }
        public required int[] assignee_ids { get; set; }
        public int milestone_id { get; set; }
        public required string due_date { get; set; }
        public bool confidential { get; set; }
        public int weight { get; set; }
        public bool discussion_locked { get; set; }
        public int epic_id { get; set; }
        public required string issue_type { get; set; }
        public int relative_position { get; set; }
    }
}