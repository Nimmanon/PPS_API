using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PnTmpCustomerInvoiceRinningTag
{
    public long Id { get; set; }

    public Guid GroupId { get; set; }

    public string? InvoiceId { get; set; }

    public int InvoiceLineId { get; set; }

    public string? ProductName { get; set; }

    public int Qty { get; set; }

    public int Pack { get; set; }

    public int TagQty { get; set; }

    public int Page { get; set; }
}
