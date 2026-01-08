using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class DumpdataSapProductionOrderHeader
{
    public long ProductionOrderId { get; set; }

    public long ProductionLotId { get; set; }

    public int ProductionOrderStatusId { get; set; }

    public string? ProductionOrderStatusText { get; set; }

    public long ProductionRequestId { get; set; }

    public bool MainOrder { get; set; }

    public string? So { get; set; }

    public string? Wo { get; set; }

    public string? ProductSpecificationId { get; set; }

    public string? ReleasedExecutionModelId { get; set; }

    public string? ReleasedExecutionModelVersionId { get; set; }

    public string? ProductId { get; set; }

    public string? ProductText { get; set; }

    public string? ProductCategoryId { get; set; }

    public DateTime? CreateOn { get; set; }

    public DateTime? RequestedStart { get; set; }

    public DateTime? RequestedEnd { get; set; }

    public DateTime? EarliestStart { get; set; }

    public DateTime? LatestStart { get; set; }

    public DateTime? EarliestEnd { get; set; }

    public DateTime? LatestEnd { get; set; }

    public DateTime ChangedOn { get; set; }

    public decimal PlanedQty { get; set; }

    public decimal FullfillQty { get; set; }

    public decimal ScrapFactor { get; set; }

    public decimal OpenQty { get; set; }

    public bool? _5000StatusFinished { get; set; }

    public decimal? _5000ConfirmQty { get; set; }

    public bool? _5500StatusFinished { get; set; }

    public decimal? _5500ConfirmQty { get; set; }

    public bool? _7000StatusFinished { get; set; }

    public decimal? _7000ConfirmQty { get; set; }

    public bool? _7100StatusFinished { get; set; }

    public decimal? _7100ConfirmQty { get; set; }

    public bool? _7200StatusFinished { get; set; }

    public decimal? _7200ConfirmQty { get; set; }

    public bool? _8000StatusFinished { get; set; }

    public decimal? _8000ConfirmQty { get; set; }

    public bool? _8900StatusFinished { get; set; }

    public decimal? _8900ConfirmQty { get; set; }

    public bool? _9000StatusFinished { get; set; }

    public decimal? _9000ConfirmQty { get; set; }

    public decimal? StockWh06Common { get; set; }

    public decimal? StockWh06Customer { get; set; }

    public DateTime DumpDateTime { get; set; }

    public int AsConsumtionMatStatus { get; set; }

    public int SmConsumtionMatStatus { get; set; }

    public decimal? SmFullfill { get; set; }

    public long? ProductionOrderIdSm { get; set; }
}
