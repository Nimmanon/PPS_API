using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class ExtDoorScannerLockUseLog
{
    public long Id { get; set; }

    public long KeyUnique { get; set; }

    public long ExtDoorScannerLockLocationId { get; set; }

    public string EmpId { get; set; } = null!;

    public string Iomd { get; set; } = null!;

    public DateTime UseLogDatetime { get; set; }

    public DateTime ImportDate { get; set; }

    public bool CalSummarize { get; set; }

    public virtual ExtDoorScannerLockLocation ExtDoorScannerLockLocation { get; set; } = null!;
}
