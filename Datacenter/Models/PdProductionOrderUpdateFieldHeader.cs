using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PdProductionOrderUpdateFieldHeader
{
    public long Id { get; set; }

    public string DocumentName { get; set; } = null!;

    public int Status { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime? CompleteDate { get; set; }

    public virtual ICollection<PdProductionOrderUpdateFieldDetail> PdProductionOrderUpdateFieldDetails { get; set; } = new List<PdProductionOrderUpdateFieldDetail>();
}
