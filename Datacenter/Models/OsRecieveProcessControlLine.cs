using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class OsRecieveProcessControlLine
{
    public long Id { get; set; }

    public long OsRecieveProcessControlHeaderId { get; set; }

    public long OsRecieveDocLineId { get; set; }

    public string? RefNotificationId { get; set; }

    public string? RefNotificationLineId { get; set; }

    public string? ErrorMsg { get; set; }

    public virtual OsRecieveDocLine OsRecieveDocLine { get; set; } = null!;

    public virtual OsRecieveProcessControlHeader OsRecieveProcessControlHeader { get; set; } = null!;
}
