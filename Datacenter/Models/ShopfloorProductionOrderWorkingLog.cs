using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class ShopfloorProductionOrderWorkingLog
{
    public long ProductionOrderId { get; set; }

    public long ProductionTaskId { get; set; }

    public string? MainOutputProduct { get; set; }

    public string? OperationId { get; set; }

    public string? ConfirmMainResourceId { get; set; }

    public decimal? PlannedQuantity { get; set; }

    public decimal? TotalConfirmQty { get; set; }

    public decimal? Remain { get; set; }

    public string? EmployeeId { get; set; }

    public DateTime? StartDateTime { get; set; }

    public DateTime? EndDateTime { get; set; }

    public string? TotalTimeText { get; set; }

    public int? Canceled { get; set; }

    public string? Logs { get; set; }

    public string? CancelReason { get; set; }
}
