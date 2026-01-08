using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class QaProblemDocLineReturn
{
    public long Id { get; set; }

    public string DocId { get; set; } = null!;

    public long QaProblemHeaderId { get; set; }

    public DateTime ReturnDate { get; set; }

    public string ShortName { get; set; } = null!;

    public string? So { get; set; }

    public string? ProductionOrder { get; set; }

    public string ProductId { get; set; } = null!;

    public string? AccountId { get; set; }

    public decimal ReturnQty { get; set; }

    public DateTime? PoCreateDate { get; set; }

    public string? Po { get; set; }

    public DateTime? OldDue { get; set; }

    public DateTime? NewDue { get; set; }

    public string? Remark { get; set; }

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public string? ReturnBy { get; set; }

    public string? ReceiveBy { get; set; }

    public bool Pass { get; set; }

    public string? PassBy { get; set; }

    public DateTime? PassDate { get; set; }

    public virtual QaProblemHeader QaProblemHeader { get; set; } = null!;
}
