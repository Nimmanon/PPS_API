using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PdCrimpingTmpStockChangeLog
{
    public long Id { get; set; }

    public long ProductionOrderId { get; set; }

    public string Zone { get; set; } = null!;

    public string Location { get; set; } = null!;

    public DateTime ChangeDate { get; set; }

    public int StatusOfOrder { get; set; }
}
