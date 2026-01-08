using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class DumpdataSapProductionTaskMaterialConfirm
{
    public long Id { get; set; }

    public long ProductionOrderId { get; set; }

    public long ProductionLotId { get; set; }

    public long TaskId { get; set; }

    public int StatusId { get; set; }

    public string? StatusText { get; set; }

    public string? OperationTypeText { get; set; }

    public string? InputProductId { get; set; }

    public string? InputProductText { get; set; }

    public string? IdentifiedStockId { get; set; }

    public decimal OpenQuantity { get; set; }

    public decimal PlannedQuantity { get; set; }

    public decimal TotalConfirmedQuantity { get; set; }

    public DateTime DumpDateTime { get; set; }

    public string? ProductSpecificationId { get; set; }

    public string? Wo { get; set; }

    public string? ResourceId { get; set; }

    public string? ResourceText { get; set; }

    public string? OpenQuantityUom { get; set; }

    public string? PlannedQuantityUom { get; set; }

    public string? TotalConfirmedQuantityUom { get; set; }

    public string? OperationId { get; set; }
}
