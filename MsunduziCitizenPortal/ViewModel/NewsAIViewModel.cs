namespace MsunduziCitizenPortal.ViewModel
{
    public class NewsFeedViewModel
    {
        public List<NewsFeedItem> FeedItems { get; set; } = new List<NewsFeedItem>();
        public DateTime LastUpdated { get; set; }
        public string SelectedCategory { get; set; } = "All";
        public string SearchTerm { get; set; }

        public List<string> Categories { get; set; } = new List<string>
        {
            "All",
            "Headlines",
            "Development",
            "Events",
            "Updates",
            "Community",
            "Infrastructure",
            "Safety"
        };
    }

    public class NewsFeedItem
    {
        public string Id { get; set; }
        public string Headline { get; set; }
        public string Summary { get; set; }
        public string Category { get; set; }
        public string Location { get; set; }
        public DateTime PublishedDate { get; set; }
        public string ImageUrl { get; set; }
        public bool IsImportant { get; set; }
        public string Source { get; set; } = "AI Community News";

        // For UI
        public string TimeAgo
        {
            get
            {
                var span = DateTime.Now - PublishedDate;
                if (span.TotalDays > 30)
                    return $"{Math.Floor(span.TotalDays / 30)} months ago";
                if (span.TotalDays > 7)
                    return $"{Math.Floor(span.TotalDays / 7)} weeks ago";
                if (span.TotalDays > 1)
                    return $"{Math.Floor(span.TotalDays)} days ago";
                if (span.TotalHours > 1)
                    return $"{Math.Floor(span.TotalHours)} hours ago";
                if (span.TotalMinutes > 1)
                    return $"{Math.Floor(span.TotalMinutes)} minutes ago";
                return "Just now";
            }
        }

        public string CategoryColor
        {
            get
            {
                return Category?.ToLower() switch
                {
                    "headlines" => "primary",
                    "development" => "success",
                    "events" => "warning",
                    "updates" => "info",
                    "community" => "secondary",
                    "infrastructure" => "dark",
                    "safety" => "danger",
                    _ => "primary"
                };
            }
        }

        public string CategoryIcon
        {
            get
            {
                return Category?.ToLower() switch
                {
                    "headlines" => "newspaper",
                    "development" => "building",
                    "events" => "calendar",
                    "updates" => "megaphone",
                    "community" => "people",
                    "infrastructure" => "gear",
                    "safety" => "shield",
                    _ => "info-circle"
                };
            }
        }
    }
}