using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class QaProblemDocLineNgLine
{
    public long Id { get; set; }

    public long QaProblemDocLineNgId { get; set; }

    public long QaProblemListId { get; set; }

    public decimal DetailNgQty { get; set; }

    public int FixIn { get; set; }

    public bool FixPass { get; set; }

    public string? FixPassBy { get; set; }

    public virtual QaProblemDocLineNg QaProblemDocLineNg { get; set; } = null!;

    public virtual QaProblemList QaProblemList { get; set; } = null!;
}
