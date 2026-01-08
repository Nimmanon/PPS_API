using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class OsProductRelateLine
{
    public long Id { get; set; }

    public string ProductId { get; set; } = null!;

    public string ShortName { get; set; } = null!;

    public string SendToLine { get; set; } = null!;
}
