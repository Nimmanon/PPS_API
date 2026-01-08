using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class QaProblemHeader
{
    public long Id { get; set; }

    public long DocId { get; set; }

    public long? ReffOsRecieveDocLineDocId { get; set; }

    public string? ReffOsRecieveProcessControlHeaderDocId { get; set; }

    public string ProductionOrder { get; set; } = null!;

    public int DocType { get; set; }

    public int DocStatus { get; set; }

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public bool Pass { get; set; }

    public string? PassBy { get; set; }

    public DateTime? PassDate { get; set; }

    public virtual ICollection<QaProblemDocLineLossMatPicking> QaProblemDocLineLossMatPickings { get; set; } = new List<QaProblemDocLineLossMatPicking>();

    public virtual ICollection<QaProblemDocLineNg> QaProblemDocLineNgs { get; set; } = new List<QaProblemDocLineNg>();

    public virtual ICollection<QaProblemDocLineReturn> QaProblemDocLineReturns { get; set; } = new List<QaProblemDocLineReturn>();
}
