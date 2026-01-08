using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PdConfirmNgByOrderHeader
{
    public long Id { get; set; }

    public string DocumentName { get; set; } = null!;

    public DateTime NgStatrDate { get; set; }

    public DateTime NgEndDate { get; set; }

    public string Section { get; set; } = null!;

    public DateTime? CalDate { get; set; }

    public DateTime? MoveDate { get; set; }

    public long? MoveConfirmationId { get; set; }

    public DateTime? CompleteDate { get; set; }

    public int Status { get; set; }

    public DateTime CreateDate { get; set; }

    public string? DocId { get; set; }

    public virtual ICollection<PdConfirmNgByOrderDetail> PdConfirmNgByOrderDetails { get; set; } = new List<PdConfirmNgByOrderDetail>();
}
