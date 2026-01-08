using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class QaPackingRefCustomer
{
    public long Id { get; set; }

    public string ProductId { get; set; } = null!;

    public string? CustLine { get; set; }

    public string? CustSeq { get; set; }

    public string? CustShop { get; set; }

    public DateTime CreateDate { get; set; }
}
