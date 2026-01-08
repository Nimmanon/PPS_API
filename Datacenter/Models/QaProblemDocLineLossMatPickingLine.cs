using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class QaProblemDocLineLossMatPickingLine
{
    public long Id { get; set; }

    public long QaProblemDocLineLossMatPickingId { get; set; }

    public int LineNum { get; set; }

    public string? MatType { get; set; }

    public string MatId { get; set; } = null!;

    public string MatName { get; set; } = null!;

    public decimal OriginPrice { get; set; }

    public decimal? EditPrice { get; set; }

    public decimal Qty { get; set; }

    public decimal TotalPrice { get; set; }

    public string? Remark { get; set; }

    public virtual QaProblemDocLineLossMatPicking QaProblemDocLineLossMatPicking { get; set; } = null!;
}
