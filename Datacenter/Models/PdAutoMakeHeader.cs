using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PdAutoMakeHeader
{
    public long Id { get; set; }

    public string DocumentName { get; set; } = null!;

    public string? DocId { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime? CompleteDate { get; set; }

    public int Status { get; set; }

    public string MatType { get; set; } = null!;

    public long? MoveConfirmationId { get; set; }

    public DateTime? MoveDate { get; set; }

    public virtual ICollection<PdAutoMakeDetail> PdAutoMakeDetails { get; set; } = new List<PdAutoMakeDetail>();
}
