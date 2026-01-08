using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class QaProblemDocLineNgFine
{
    public long Id { get; set; }

    public long QaProblemDocLineNgId { get; set; }

    public int FineType { get; set; }

    public decimal FineQty { get; set; }

    public decimal FineUnitPrice { get; set; }

    public decimal Total { get; set; }

    public virtual QaProblemDocLineNg QaProblemDocLineNg { get; set; } = null!;
}
