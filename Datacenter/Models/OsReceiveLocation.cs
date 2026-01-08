using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class OsReceiveLocation
{
    public long Id { get; set; }

    public string Zone { get; set; } = null!;

    public string Location { get; set; } = null!;
}
