using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PnDeliveryPlanPairInvoice
{
    public long Id { get; set; }

    public long PnDeliveryPlanId { get; set; }

    public string Invoicereff { get; set; } = null!;

    public int? Invoiceline { get; set; }

    public decimal Invoiceqty { get; set; }

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public string? Importreff { get; set; }

    public long? PnDeliveryPlanCalId { get; set; }

    public string? DeleteUser { get; set; }

    public DateTime? DeleteDate { get; set; }

    public virtual PnDeliveryPlan PnDeliveryPlan { get; set; } = null!;
}
