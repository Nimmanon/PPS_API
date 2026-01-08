using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class QaProblemDocLineNgTask
{
    public long Id { get; set; }

    public long QaProblemDocLineNgId { get; set; }

    public DateTime? StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public decimal? CalTime { get; set; }

    public decimal TotalTime { get; set; }

    public decimal TaskQty { get; set; }

    public string TaskBy { get; set; } = null!;

    public virtual QaProblemDocLineNg QaProblemDocLineNg { get; set; } = null!;
}
