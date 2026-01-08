using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class AcBillingNoteReceipt
{
    public long Id { get; set; }

    public long AcBillingNoteDocHeaderId { get; set; }

    public string DocId { get; set; } = null!;

    public DateTime ReceiptDate { get; set; }

    public bool SelectCheque { get; set; }

    public string? BankCheque { get; set; }

    public string? ChequeNo { get; set; }

    public DateTime? ChequeDate { get; set; }

    public bool SelectTransfer { get; set; }

    public string? BankTransfer { get; set; }

    public bool SelectCash { get; set; }

    public DateTime CreateDate { get; set; }

    public string? ForPaymentOf { get; set; }

    public virtual AcBillingNoteDocHeader AcBillingNoteDocHeader { get; set; } = null!;
}
