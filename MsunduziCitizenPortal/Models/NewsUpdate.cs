using System;
using System.Collections.Generic;

namespace MsunduziCitizenPortal.Models;

public partial class NewsUpdate
{
    public int NewsId { get; set; }

    public string? Title { get; set; }

    public string? Content { get; set; }

    public DateTime? PublishedDate { get; set; }

    public int? CreatedBy { get; set; }

    public virtual User? CreatedByNavigation { get; set; }
}
