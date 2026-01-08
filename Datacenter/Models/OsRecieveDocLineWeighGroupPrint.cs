using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class OsRecieveDocLineWeighGroupPrint
{
    public long Id { get; set; }

    public long OsRecieveDocLineId { get; set; }

    public Guid GroupPrintId { get; set; }

    public decimal LotQty { get; set; }

    public decimal PackingQty { get; set; }

    public decimal PageQty { get; set; }

    public short PageSplit { get; set; }

    public short PageMax { get; set; }

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public string SumLastPage { get; set; } = null!;

    public string? IssueBy { get; set; }

    public DateTime? IssueDate { get; set; }

    public string Location { get; set; } = null!;

    public string? ReceiveBy { get; set; }

    public DateTime? ReceiveDate { get; set; }

    public string Zone { get; set; } = null!;

    public virtual OsRecieveDocLine OsRecieveDocLine { get; set; } = null!;
}
