using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PcBalanceMatConfirm
{
    public long Id { get; set; }

    public long PcBalanceMatHeaderId { get; set; }

    public DateTime DeliveryDate { get; set; }

    public string PeriodWeek { get; set; } = null!;

    public string PurchaseOrderId { get; set; } = null!;

    public int PurchaseOrderItemId { get; set; }

    public string ProductId { get; set; } = null!;

    public string UnitId { get; set; } = null!;

    public decimal ConfirmQuantity { get; set; }

    public DateTime CreateDate { get; set; }

    public virtual PcBalanceMatHeader PcBalanceMatHeader { get; set; } = null!;
}
