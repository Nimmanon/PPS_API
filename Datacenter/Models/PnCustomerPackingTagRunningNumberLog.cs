using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PnCustomerPackingTagRunningNumberLog
{
    public long Id { get; set; }

    public string Customer { get; set; } = null!;

    public short Year { get; set; }

    public short Month { get; set; }

    public long RunningNumber { get; set; }

    public string RunningNumberText { get; set; } = null!;
}
