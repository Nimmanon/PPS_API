using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class AcPhysicalInventoryRelateLocation
{
    public long Id { get; set; }

    public long AcPhysicalInventoryPeriodId { get; set; }

    public string LogisticsAreaId { get; set; } = null!;

    public bool InUse { get; set; }

    public virtual AcPhysicalInventoryPeriod AcPhysicalInventoryPeriod { get; set; } = null!;
}
