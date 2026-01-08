using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class QaProblemDocLineLossMatPicking
{
    public long Id { get; set; }

    public string DocId { get; set; } = null!;

    public long QaProblemHeaderId { get; set; }

    public string Department { get; set; } = null!;

    public string? Cause { get; set; }

    public string? Remark { get; set; }

    public string? LossBy { get; set; }

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public bool Pass { get; set; }

    public string? PassBy { get; set; }

    public DateTime? PassDate { get; set; }

    public virtual ICollection<QaProblemDocLineLossMatPickingLine> QaProblemDocLineLossMatPickingLines { get; set; } = new List<QaProblemDocLineLossMatPickingLine>();

    public virtual QaProblemHeader QaProblemHeader { get; set; } = null!;
}
