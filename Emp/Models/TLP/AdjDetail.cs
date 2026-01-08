using System;
using System.Collections.Generic;

namespace Emp.Models.TLP;

public partial class AdjDetail
{
    public long Id { get; set; }

    public long AdjHeaderId { get; set; }

    public string EmpId { get; set; } = null!;

    public decimal Welfare { get; set; }

    public decimal Refill { get; set; }

    public short Posted { get; set; }

    public Guid CheckId { get; set; }

    public virtual AdjHeader AdjHeader { get; set; } = null!;
}
