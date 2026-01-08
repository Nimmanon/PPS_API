using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PdCrimpingTmpStock
{
    public long Id { get; set; }

    public long ProductionOrderId { get; set; }

    public long TaskId { get; set; }

    public string? OperationId { get; set; }

    public DateTime RevieveDate { get; set; }

    public string RevieveBy { get; set; } = null!;
}
