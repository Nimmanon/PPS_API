using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PnDeliveryPlanCal
{
    public long Id { get; set; }

    public string? Remark { get; set; }

    public DateTime Dlvdate { get; set; }

    public string Period { get; set; } = null!;

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }
}
