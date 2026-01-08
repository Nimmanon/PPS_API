using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class OsRecieveDocLineWeigh
{
    public long Id { get; set; }

    public long OsRecieveDocLineId { get; set; }

    public decimal UnitWeigh { get; set; }

    public decimal GrossWeigh { get; set; }

    public decimal TareWeigh { get; set; }

    public decimal NetWeigh { get; set; }

    public decimal Qty { get; set; }

    public string WeighedBy { get; set; } = null!;

    public DateTime WeighedDate { get; set; }

    public virtual OsRecieveDocLine OsRecieveDocLine { get; set; } = null!;
}
