using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class DumpdataSapTmpInboundForCal
{
    public long Id { get; set; }

    public DateTime DeliveryDate { get; set; }

    public string PurchaseOrderId { get; set; } = null!;

    public int PurchaseOrderItem { get; set; }

    public string InboundDeliveryId { get; set; } = null!;

    public decimal DeliveredQty { get; set; }
}
