using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class AcBillingNoteDocHeader
{
    public long Id { get; set; }

    public string? AccountId { get; set; }

    public string? ShortName { get; set; }

    public string? AccountName { get; set; }

    public string? Address { get; set; }

    public string DocId { get; set; } = null!;

    public DateTime BillDate { get; set; }

    public int PaymentTerms { get; set; }

    public DateTime DueDate { get; set; }

    public string? ReffNo { get; set; }

    public string? Remark { get; set; }

    public string ThaiBahtText { get; set; } = null!;

    public decimal TotalNetPrice { get; set; }

    public decimal TotalVatPrice { get; set; }

    public decimal TotalGrossPrice { get; set; }

    public DateTime CreateDate { get; set; }

    public virtual ICollection<AcBillingNoteDocLine> AcBillingNoteDocLines { get; set; } = new List<AcBillingNoteDocLine>();

    public virtual AcBillingNoteReceipt? AcBillingNoteReceipt { get; set; }
}
