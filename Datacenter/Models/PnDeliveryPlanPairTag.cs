using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PnDeliveryPlanPairTag
{
    public long Id { get; set; }

    public long PnDeliveryPlanId { get; set; }

    public string Tagid { get; set; } = null!;

    public decimal Packqty { get; set; }

    public string? Split { get; set; }

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public long? PnDeliveryPlanCalId { get; set; }

    public string? DeleteUser { get; set; }

    public DateTime? DeleteDate { get; set; }

    public virtual PnDeliveryPlan PnDeliveryPlan { get; set; } = null!;
}
