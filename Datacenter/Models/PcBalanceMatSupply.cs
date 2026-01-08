using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PcBalanceMatSupply
{
    public long Id { get; set; }

    public long PcBalanceMatHeaderId { get; set; }

    public long ProductionOrderId { get; set; }

    public string ReffKey { get; set; } = null!;

    public string ProductId { get; set; } = null!;

    public DateTime LatestEnd { get; set; }

    public DateTime EstDate { get; set; }

    public string PeriodWeek { get; set; } = null!;

    public string UnitId { get; set; } = null!;

    public decimal PlannedQuantity { get; set; }

    public decimal FulfilledQuantity { get; set; }

    public decimal OpenQuantity { get; set; }

    public virtual PcBalanceMatHeader PcBalanceMatHeader { get; set; } = null!;
}
