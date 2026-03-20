using System;
using System.Collections.Generic;

namespace MsunduziCitizenPortal.Models;

public partial class BusinessCategory
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public string Description { get; set; } = null!;
}
