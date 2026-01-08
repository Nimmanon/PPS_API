using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PdProductionOrderRemark
{
    public long Id { get; set; }

    public string Dept { get; set; } = null!;

    public long ProductionOrderId { get; set; }

    public bool Import { get; set; }

    public bool Active { get; set; }

    public bool HaveSeqNotShow { get; set; }

    public DateTime? ConfirmDate { get; set; }

    public string? Remark { get; set; }

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }
}
