using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class OsRecieveDocLineDocStatusChange
{
    public long Id { get; set; }

    public long OsRecieveDocLineId { get; set; }

    public int DocStatus { get; set; }

    public string ChangeBy { get; set; } = null!;

    public DateTime ChangeDate { get; set; }

    public virtual OsRecieveDocLine OsRecieveDocLine { get; set; } = null!;
}
