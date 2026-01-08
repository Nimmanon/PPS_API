using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PcBalanceMatPurchaseMonitor
{
    public long Id { get; set; }

    public long PcBalanceMatHeaderId { get; set; }

    public string SupplierId { get; set; } = null!;

    public DateTime PurchaseOrderCreateDate { get; set; }

    public DateTime DeliveryDate { get; set; }

    public string PeriodWeek { get; set; } = null!;

    public string PurchaseOrderId { get; set; } = null!;

    public int PurchaseOrderItemId { get; set; }

    public string ProductId { get; set; } = null!;

    public string UnitId { get; set; } = null!;

    public decimal NetPrice { get; set; }

    public decimal OrderedQuantity { get; set; }

    public decimal DeliveredQuantity { get; set; }

    public decimal RemainQuantity { get; set; }

    public virtual PcBalanceMatHeader PcBalanceMatHeader { get; set; } = null!;
}
