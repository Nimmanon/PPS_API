using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class DumpdataSapProductionConfirmFgToWh06
{
    public long ConfId { get; set; }

    public int ConfTypeId { get; set; }

    public string? ConfTypeText { get; set; }

    public int ReversalStatusId { get; set; }

    public string? ReversalStatusText { get; set; }

    public long? ReversedConfirmationId { get; set; }

    public string? CreatedOn { get; set; }

    public DateTime ActualExecutionOnDate { get; set; }

    public string? SapProductionOrder { get; set; }

    public string? AxOrderNo { get; set; }

    public long TaskId { get; set; }

    public string? ProductId { get; set; }

    public string? ProductText { get; set; }

    public string? ProductCategoryId { get; set; }

    public string? ProductCategoryText { get; set; }

    public string? LogisticsAreaId { get; set; }

    public string? IdentifiedStockId { get; set; }

    public decimal ConfirmedScrapQty { get; set; }

    public decimal ConfirmedQty { get; set; }

    public decimal IncreasingQty { get; set; }

    public decimal DecreasingQty { get; set; }

    public decimal EffectiveQty { get; set; }

    public string? RouteCardId { get; set; }

    public bool AddManual { get; set; }
}
