using System;
using System.Collections.Generic;

namespace Emp.Models.TLP;

public partial class InvHeader
{
    public long Id { get; set; }

    public string RefId { get; set; } = null!;

    public int InvPeriod { get; set; }

    public int InvNumber { get; set; }

    public short Status { get; set; }

    public string EmpId { get; set; } = null!;

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDatetime { get; set; }

    public Guid CheckId { get; set; }

    public decimal SumPrice { get; set; }

    public virtual ICollection<InvDetail> InvDetails { get; set; } = new List<InvDetail>();
}
