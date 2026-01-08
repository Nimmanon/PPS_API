using System;
using System.Collections.Generic;

namespace Emp.Models.TLP;

public partial class InvDetail
{
    public long Id { get; set; }

    public long InvHeaderId { get; set; }

    public string Barcode { get; set; } = null!;

    public decimal Qty { get; set; }

    public decimal Price { get; set; }

    public virtual InvHeader InvHeader { get; set; } = null!;
}
