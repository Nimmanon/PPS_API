using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PnDeliveryPlan
{
    public long Id { get; set; }

    public string Cust { get; set; } = null!;

    public DateTime Dlvdate { get; set; }

    public string Period { get; set; } = null!;

    public string Line { get; set; } = null!;

    public string? Seq { get; set; }

    public string Po { get; set; } = null!;

    public string Itemid { get; set; } = null!;

    public decimal Request { get; set; }

    public string? Remark { get; set; }

    public string CreateUser { get; set; } = null!;

    public long? SplitId { get; set; }

    public bool SplitStatus { get; set; }

    public string? SplitRemark { get; set; }

    public DateTime CreateDate { get; set; }

    public virtual ICollection<PnDeliveryPlanPairInvoice> PnDeliveryPlanPairInvoices { get; set; } = new List<PnDeliveryPlanPairInvoice>();

    public virtual ICollection<PnDeliveryPlanPairTag> PnDeliveryPlanPairTags { get; set; } = new List<PnDeliveryPlanPairTag>();
}
