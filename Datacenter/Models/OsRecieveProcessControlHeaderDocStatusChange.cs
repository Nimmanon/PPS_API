using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class OsRecieveProcessControlHeaderDocStatusChange
{
    public long Id { get; set; }

    public long OsRecieveProcessControlHeaderId { get; set; }

    public int DocStatus { get; set; }

    public string ProcessBy { get; set; } = null!;

    public DateTime ProcessDate { get; set; }

    public virtual OsRecieveProcessControlHeader OsRecieveProcessControlHeader { get; set; } = null!;
}
