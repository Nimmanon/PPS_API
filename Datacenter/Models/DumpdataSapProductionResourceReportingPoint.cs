using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class DumpdataSapProductionResourceReportingPoint
{
    public long Id { get; set; }

    public long ProductionOrderId { get; set; }

    public long ProductionLotId { get; set; }

    public string? OperationId { get; set; }

    public string? ResourceId { get; set; }

    public string? ReportingPointId { get; set; }

    public bool ResourceFinished { get; set; }

    public decimal NumberOfResources { get; set; }

    public decimal ActualProcessingTime { get; set; }

    public decimal PlannedQuantity { get; set; }

    public decimal TotalConfirmedYield { get; set; }

    public decimal TotalConfirmedScrap { get; set; }

    public decimal OpenQuantity { get; set; }

    public DateTime DumpDateTime { get; set; }

    public string? ProductSpecificationId { get; set; }

    public string? Wo { get; set; }

    public decimal PlannedProcessingTime { get; set; }

    public long? TaskId { get; set; }
}
