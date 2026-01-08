using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PdCrimpingMachinePlan
{
    public long Id { get; set; }

    public string? MachineId { get; set; }

    public int PriorityIndex { get; set; }

    public int PlanStatus { get; set; }

    public long TaskId { get; set; }

    public long ProductionOrderId { get; set; }

    public string? ProductName { get; set; }

    public string? Cust { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime? ActualOn { get; set; }

    public DateTime? DueDate { get; set; }

    public DateTime? RequestPlanEnd { get; set; }

    public bool Provoke { get; set; }

    public string? ProvokeRemark { get; set; }

    public bool Urgent { get; set; }

    public string? Remark { get; set; }

    public decimal Planed { get; set; }

    public DateTime? FinishedDate { get; set; }

    public bool FinishedAuto { get; set; }

    public bool AleartMessage { get; set; }

    public bool PrintPlanDetail { get; set; }

    public string? OperationId { get; set; }

    public virtual ICollection<PdCrimpingMachinePlanLog> PdCrimpingMachinePlanLogs { get; set; } = new List<PdCrimpingMachinePlanLog>();
}
