using System;
using System.Collections.Generic;

namespace MsunduziCitizenPortal.Models;

public partial class IssueCategory
{
    public int CategoryId { get; set; }

    public string? CategoryName { get; set; }

    public virtual ICollection<Issue> Issues { get; set; } = new List<Issue>();
}
