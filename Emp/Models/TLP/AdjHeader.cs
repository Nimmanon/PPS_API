using System;
using System.Collections.Generic;

namespace Emp.Models.TLP;

public partial class AdjHeader
{
    public long Id { get; set; }

    public string RefId { get; set; } = null!;

    public int AdjPeriod { get; set; }

    public int AdjNumber { get; set; }

    public short Status { get; set; }

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDatetime { get; set; }

    public Guid CheckId { get; set; }

    public string? Remark { get; set; }

    public short Posted { get; set; }

    public virtual ICollection<AdjDetail> AdjDetails { get; set; } = new List<AdjDetail>();
}
