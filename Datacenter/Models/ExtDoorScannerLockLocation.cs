using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class ExtDoorScannerLockLocation
{
    public long Id { get; set; }

    public string LocationName { get; set; } = null!;

    public bool Status { get; set; }

    public virtual ICollection<ExtDoorScannerLockSummarize> ExtDoorScannerLockSummarizes { get; set; } = new List<ExtDoorScannerLockSummarize>();

    public virtual ICollection<ExtDoorScannerLockUseLog> ExtDoorScannerLockUseLogs { get; set; } = new List<ExtDoorScannerLockUseLog>();
}
