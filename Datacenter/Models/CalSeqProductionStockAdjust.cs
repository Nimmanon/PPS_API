using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class CalSeqProductionStockAdjust
{
    public long Id { get; set; }

    public long CalSeqProductionHeaderId { get; set; }

    public string MaterialId { get; set; } = null!;

    public string StorageLocation { get; set; } = null!;

    public decimal OnhandStock { get; set; }

    public bool Adj { get; set; }

    public string? AdjRemark { get; set; }

    public bool Cal { get; set; }

    public long? DocId { get; set; }

    public virtual CalSeqProductionHeader CalSeqProductionHeader { get; set; } = null!;
}
