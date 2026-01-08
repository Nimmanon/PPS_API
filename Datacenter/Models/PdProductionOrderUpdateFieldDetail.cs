using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PdProductionOrderUpdateFieldDetail
{
    public long Id { get; set; }

    public long PdProductionOrderUpdateFieldHeaderId { get; set; }

    public long ProductionOrderId { get; set; }

    public string? Wo { get; set; }

    public string? Remark { get; set; }

    public DateTime? LatestEnd { get; set; }

    public string? BefObjectId { get; set; }

    public string? BefWo { get; set; }

    public string? BefRemark { get; set; }

    public DateTime? BefLatestEnd { get; set; }

    public DateTime? ChangeDate { get; set; }

    public bool Complete { get; set; }

    public bool ErrorStep { get; set; }

    public string? ErrorMessage { get; set; }

    public virtual PdProductionOrderUpdateFieldHeader PdProductionOrderUpdateFieldHeader { get; set; } = null!;
}
