using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PdProductionRequestMatSeq
{
    public long Id { get; set; }

    public string? SeqName { get; set; }

    public long ProductionOrderId { get; set; }

    public DateTime CaldateTime { get; set; }

    public int EstimateDays { get; set; }

    public bool SeqActive { get; set; }

    public string? ReasonActiveChange { get; set; }

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public string? ChangeBy { get; set; }

    public DateTime? ChangeDate { get; set; }

    public long AsProductionOrderId { get; set; }

    public bool AsMaterialReadyToSupply { get; set; }

    public string? AsRemark { get; set; }
}
