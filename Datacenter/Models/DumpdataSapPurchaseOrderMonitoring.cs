using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class DumpdataSapPurchaseOrderMonitoring
{
    public long Id { get; set; }

    public string AccountId { get; set; } = null!;

    public string? AccountName { get; set; }

    public int StatusId { get; set; }

    public string StatusName { get; set; } = null!;

    public string PurchaseOrderId { get; set; } = null!;

    public int PurchaseOrderLine { get; set; }

    public string ItemId { get; set; } = null!;

    public string ItemDescription { get; set; } = null!;

    public DateTime CreatePurchaseDate { get; set; }

    public string ExtSo { get; set; } = null!;

    public string ExtPo { get; set; } = null!;

    public string ExtProductionOrder { get; set; } = null!;

    public decimal OderQty { get; set; }

    public decimal DeliveredQty { get; set; }

    public decimal OpenQty { get; set; }

    public DateTime LastDumpUpdate { get; set; }

    public decimal UnitPrice { get; set; }

    public DateTime? DeliveredDate { get; set; }
}
