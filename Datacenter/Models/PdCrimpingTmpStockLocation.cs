using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PdCrimpingTmpStockLocation
{
    public long Id { get; set; }

    public string Zone { get; set; } = null!;

    public string? ZoneName { get; set; }

    public string Location { get; set; } = null!;
}
