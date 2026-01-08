using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class AcBillingNoteDocLine
{
    public long Id { get; set; }

    public long AcBillingNoteDocHeaderId { get; set; }

    public string InvoiceId { get; set; } = null!;

    public DateTime InvoiceDate { get; set; }

    public decimal NetPrice { get; set; }

    public decimal VatPrice { get; set; }

    public decimal GrossPrice { get; set; }

    public virtual AcBillingNoteDocHeader AcBillingNoteDocHeader { get; set; } = null!;
}
