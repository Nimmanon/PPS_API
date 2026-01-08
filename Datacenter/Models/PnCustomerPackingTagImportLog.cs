using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PnCustomerPackingTagImportLog
{
    public long Id { get; set; }

    public string? Remark { get; set; }

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public virtual ICollection<PnCustomerPackingTagHeader> PnCustomerPackingTagHeaders { get; set; } = new List<PnCustomerPackingTagHeader>();
}
