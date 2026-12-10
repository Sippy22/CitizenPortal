namespace MsunduziCitizenPortal.ViewModel
{
    public class NewsFeedViewModel
    {
        /// <summary>The only categories the AI is allowed to assign.</summary>
        public static readonly string[] AllowedCategories =
        {
            "Service Delivery",
            "Water & Electricity",
            "Roads & Transport",
            "Community",
            "Safety",
            "Jobs",
            "Events",
            "General"
        };

        public List<NewsFeedItem> FeedItems { get; set; } = new List<NewsFeedItem>();
        public DateTime LastUpdated { get; set; }
        public string SelectedCategory { get; set; } = "All";
        public string SearchTerm { get; set; } = string.Empty;

        public List<string> Categories { get; set; } = new[] { "All" }.Concat(AllowedCategories).ToList();
    }

    public class NewsFeedItem
    {
        /// <summary>The NewsUpdates row this item comes from.</summary>
        public int NewsId { get; set; }

        public string Headline { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string Category { get; set; } = "General";

        /// <summary>Always the date stored in the database, never a date from the AI.</summary>
        public DateTime? PublishedDate { get; set; }

        /// <summary>True when the headline and summary were written by Gemini and passed every check.</summary>
        public bool IsAiSummary { get; set; }

        public string Source { get; set; } = "Msunduzi Municipality";

        // For UI
        public string TimeAgo
        {
            get
            {
                if (PublishedDate == null)
                    return string.Empty;

                var span = DateTime.Now - PublishedDate.Value;
                if (span.TotalSeconds < 0)
                    return PublishedDate.Value.ToString("dd MMM yyyy");
                if (span.TotalDays >= 365)
                    return PublishedDate.Value.ToString("dd MMM yyyy");
                if (span.TotalDays >= 30)
                    return $"{Math.Floor(span.TotalDays / 30)} month(s) ago";
                if (span.TotalDays >= 7)
                    return $"{Math.Floor(span.TotalDays / 7)} week(s) ago";
                if (span.TotalDays >= 1)
                    return $"{Math.Floor(span.TotalDays)} day(s) ago";
                if (span.TotalHours >= 1)
                    return $"{Math.Floor(span.TotalHours)} hour(s) ago";
                if (span.TotalMinutes >= 1)
                    return $"{Math.Floor(span.TotalMinutes)} minute(s) ago";
                return "Just now";
            }
        }

        /// <summary>CSS class used to colour the category badge and card edge.</summary>
        public string CategoryClass => Category switch
        {
            "Service Delivery" => "cat-service",
            "Water & Electricity" => "cat-utilities",
            "Roads & Transport" => "cat-roads",
            "Community" => "cat-community",
            "Safety" => "cat-safety",
            "Jobs" => "cat-jobs",
            "Events" => "cat-events",
            _ => "cat-general"
        };

        public string CategoryIcon => Category switch
        {
            "Service Delivery" => "tools",
            "Water & Electricity" => "lightning-charge",
            "Roads & Transport" => "sign-turn-right",
            "Community" => "people",
            "Safety" => "shield-check",
            "Jobs" => "briefcase",
            "Events" => "calendar-event",
            _ => "megaphone"
        };
    }
}
