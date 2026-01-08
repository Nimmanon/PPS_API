using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class QaProblemList
{
    public long Id { get; set; }

    public string ProblemGroup { get; set; } = null!;

    public string ProblemName { get; set; } = null!;

    public bool Status { get; set; }

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public string? LastUpdateBy { get; set; }

    public DateTime? LastUpdateDate { get; set; }

    public virtual ICollection<QaProblemDocLineNgLine> QaProblemDocLineNgLines { get; set; } = new List<QaProblemDocLineNgLine>();
}
