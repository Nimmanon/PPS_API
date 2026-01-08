using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class DumpdataSapProductionLogOutsourcePo
{
    public long Id { get; set; }

    public long ProductionOrderId { get; set; }

    public string? ExtProductionOrder { get; set; }

    public string AccountId { get; set; } = null!;

    public string PurchaseOrderId { get; set; } = null!;

    public int PurchaseOrderLine { get; set; }

    public DateTime CreatePurchaseDate { get; set; }

    public decimal OderQty { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal? RecieveBeforeMonth11 { get; set; }

    public DateTime? DeliveredDate { get; set; }
}
