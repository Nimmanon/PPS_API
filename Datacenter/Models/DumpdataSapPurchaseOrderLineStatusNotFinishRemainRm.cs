using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class DumpdataSapPurchaseOrderLineStatusNotFinishRemainRm
{
    public long Id { get; set; }

    public string? SupplierId { get; set; }

    public string? SupplierName { get; set; }

    public string? PurchaseOrderId { get; set; }

    public int PurchaseOrderItem { get; set; }

    public DateTime PurchaseOrderCreateDate { get; set; }

    public DateTime? PurchaseOrderDueDate { get; set; }

    public DateTime PurchaseOrderItemLastChange { get; set; }

    public string? ProductId { get; set; }

    public string? ProductName { get; set; }

    public string? CategoryName { get; set; }

    public decimal OrderPlan { get; set; }

    public decimal OrderDelivered { get; set; }

    public decimal OrderRemain { get; set; }

    public string? Unit { get; set; }

    public DateTime LastDumpUpdate { get; set; }
}
