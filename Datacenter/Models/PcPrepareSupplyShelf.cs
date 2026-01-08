using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PcPrepareSupplyShelf
{
    public long Id { get; set; }

    public string Responsible { get; set; } = null!;

    public string Shelf { get; set; } = null!;

    public bool UseStatus { get; set; }

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDateTime { get; set; }

    public string? LastChangeBy { get; set; }

    public DateTime? LastChangeDateTime { get; set; }
}
