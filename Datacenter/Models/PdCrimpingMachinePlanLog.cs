using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PdCrimpingMachinePlanLog
{
    public long Id { get; set; }

    public long PdCrimpingMachinePlanId { get; set; }

    public string? FromMachineId { get; set; }

    public int FromPriorityIndex { get; set; }

    public string? ToMachineId { get; set; }

    public int ToPriorityIndex { get; set; }

    public string? OhterChange { get; set; }

    public DateTime ChangeDate { get; set; }

    public virtual PdCrimpingMachinePlan PdCrimpingMachinePlan { get; set; } = null!;
}
