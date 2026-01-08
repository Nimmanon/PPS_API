using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class QaProblemDocLineNg
{
    public long Id { get; set; }

    public string DocId { get; set; } = null!;

    public long QaProblemHeaderId { get; set; }

    public decimal NgQty { get; set; }

    public decimal PriceOfOverHeadHours { get; set; }

    public decimal PriceOfStartCostFix { get; set; }

    public decimal TotalServicelCost { get; set; }

    public decimal TotalMaterialCost { get; set; }

    public decimal TotalfineCost { get; set; }

    public string? Remark { get; set; }

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public bool Pass { get; set; }

    public string? PassBy { get; set; }

    public DateTime? PassDate { get; set; }

    public string FromLine { get; set; } = null!;

    public decimal TotalSummarize { get; set; }

    public virtual ICollection<QaProblemDocLineNgFine> QaProblemDocLineNgFines { get; set; } = new List<QaProblemDocLineNgFine>();

    public virtual ICollection<QaProblemDocLineNgLine> QaProblemDocLineNgLines { get; set; } = new List<QaProblemDocLineNgLine>();

    public virtual ICollection<QaProblemDocLineNgTask> QaProblemDocLineNgTasks { get; set; } = new List<QaProblemDocLineNgTask>();

    public virtual QaProblemHeader QaProblemHeader { get; set; } = null!;
}
