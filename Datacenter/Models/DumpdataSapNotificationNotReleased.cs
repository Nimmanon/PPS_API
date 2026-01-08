using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class DumpdataSapNotificationNotReleased
{
    public long Id { get; set; }

    public string PurchaseOrderId { get; set; } = null!;

    public int PurchaseOrderLine { get; set; }

    public string NotificationId { get; set; } = null!;

    public string NotificationLine { get; set; } = null!;

    public string? DocId { get; set; }

    public bool Cancel { get; set; }

    public string ItemId { get; set; } = null!;

    public decimal DeliveredQty { get; set; }

    public string SupplierId { get; set; } = null!;

    public decimal NetPrice { get; set; }
}
