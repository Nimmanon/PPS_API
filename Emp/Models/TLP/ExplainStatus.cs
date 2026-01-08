using System;
using System.Collections.Generic;

namespace Emp.Models.TLP;

public partial class ExplainStatus
{
    public short Id { get; set; }

    public string? Description { get; set; }

    public bool Adj { get; set; }
}
