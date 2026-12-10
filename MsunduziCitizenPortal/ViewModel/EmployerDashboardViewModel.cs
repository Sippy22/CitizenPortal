namespace MsunduziCitizenPortal.ViewModel
{
    public class EmployerDashboardViewModel
    {
        public int ActiveJobs { get; set; }
        public int ClosingThisWeek { get; set; }
        public int TotalApplications { get; set; }
        public int NewApplications { get; set; }
        public int Departments { get; set; }
        public int Employers { get; set; }

        public List<EmployerJobRow> RecentJobs { get; set; } = new();
    }

    public class EmployerJobRow
    {
        public int JobId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public int Applications { get; set; }
        public DateOnly? ClosingDate { get; set; }
        public bool IsActive { get; set; }

        /// <summary>Short status text shown in the jobs table.</summary>
        public string StatusText
        {
            get
            {
                if (!IsActive) return "Inactive";
                if (ClosingDate == null) return "Open";

                var daysLeft = ClosingDate.Value.DayNumber - DateOnly.FromDateTime(DateTime.Today).DayNumber;
                if (daysLeft < 0) return "Closed";
                if (daysLeft == 0) return "Closes today";
                if (daysLeft <= 7) return $"Closes in {daysLeft} day{(daysLeft == 1 ? "" : "s")}";
                return "Open";
            }
        }

        /// <summary>CSS class for the status pill.</summary>
        public string StatusClass => StatusText switch
        {
            "Open" => "status-done",
            "Inactive" or "Closed" => "status-closed",
            _ => "status-pending"
        };
    }
}