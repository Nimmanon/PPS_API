using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class OsRecieveDocHeader
{
    public long Id { get; set; }

    public string ShortName { get; set; } = null!;

    public string Remark { get; set; } = null!;

    public string DeliveredBy { get; set; } = null!;

    public DateTime ReceiveDate { get; set; }

    public virtual ICollection<OsRecieveDocLine> OsRecieveDocLines { get; set; } = new List<OsRecieveDocLine>();
}
