using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class GetShopFloorError
{
    public long UserWorkingTransactionId { get; set; }

    public long ProductionOrderId { get; set; }

    public long ProductionTaskId { get; set; }

    public string? OperationId { get; set; }

    public string? ActivityId { get; set; }

    public string? EmployeeId { get; set; }

    public string? StartDateTime { get; set; }

    public string? EndDateTime { get; set; }

    public string? UserWorkingTransactionLogs { get; set; }

    public long? ProductionOrderSupplyTransId { get; set; }

    public string? LineItemGroupId { get; set; }

    public string? ProductId { get; set; }

    public string? ProductName { get; set; }

    public decimal? PlannedQty { get; set; }

    public decimal? AllocatedQty { get; set; }

    public decimal? ConfirmedQty { get; set; }

    public decimal? PostedQty { get; set; }

    public decimal? IssueQty { get; set; }

    public string? IdentifiedStockId { get; set; }

    public string? LogisticsAreaId { get; set; }

    public string? ReplaceProductId { get; set; }

    public string? ReplaceOperationId { get; set; }

    public string? ReplaceActivityId { get; set; }

    public string? ProductionOrderSupplyTransLogs { get; set; }

    public int? Completed { get; set; }
}
