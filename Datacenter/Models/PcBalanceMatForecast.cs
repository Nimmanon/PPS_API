using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PcBalanceMatForecast
{
    public long Id { get; set; }

    public long PcBalanceMatHeaderId { get; set; }

    public string ProductId { get; set; } = null!;

    public DateTime PlanDate { get; set; }

    public DateTime EstDate { get; set; }

    public string PeriodWeek { get; set; } = null!;

    public string UnitId { get; set; } = null!;

    public decimal UnConfirmQuantity { get; set; }

    public virtual PcBalanceMatHeader PcBalanceMatHeader { get; set; } = null!;
}
