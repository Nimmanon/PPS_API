using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PcPurchaseOrderConfirmDelivery
{
    public long Id { get; set; }

    public string PurchaseOrderId { get; set; } = null!;

    public int PurchaseOrderItem { get; set; }

    public DateTime ConfirmDate { get; set; }

    public TimeOnly ConfirmTime { get; set; }

    public decimal ConfirmQty { get; set; }

    public decimal BalanceQty { get; set; }

    public decimal RemainQty { get; set; }

    public int Status { get; set; }

    public string? BalanceInboundText { get; set; }

    public string? Remark { get; set; }

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDateTime { get; set; }

    public string? ChangeBy { get; set; }

    public DateTime? ChangeDateTime { get; set; }

    public bool Active { get; set; }

    public string? ProductId { get; set; }

    public string? ProductName { get; set; }

    public string? SupplierId { get; set; }

    public string? SupplierName { get; set; }
}
