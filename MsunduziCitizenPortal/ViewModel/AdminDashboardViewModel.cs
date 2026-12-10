namespace MsunduziCitizenPortal.ViewModel
{
    public class AdminDashboardViewModel
    {
        public int OpenIssues { get; set; }
        public int TotalIssues { get; set; }
        public int RegisteredUsers { get; set; }
        public int ActiveJobs { get; set; }
        public int NewsPosts { get; set; }
        public int ActiveAlerts { get; set; }
        public int MessagesLast30Days { get; set; }

        public List<RecentIssue> RecentIssues { get; set; } = new();
        public List<RecentNews> RecentNews { get; set; } = new();
    }

    public class RecentIssue
    {
        public int IssueId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime? DateReported { get; set; }

        /// <summary>CSS class for the status pill.</summary>
        public string StatusClass => Status.ToLowerInvariant() switch
        {
            "resolved" or "closed" => "status-done",
            "in progress" => "status-progress",
            _ => "status-pending"
        };
    }

    public class RecentNews
    {
        public int NewsId { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime? PublishedDate { get; set; }
    }
}