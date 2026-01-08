using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class ExtDoorScannerLockSummarize
{
    public long Id { get; set; }

    public long ExtDoorScannerLockLocationId { get; set; }

    public string EmpId { get; set; } = null!;

    public bool BreakRecord { get; set; }

    public DateTime TransDate { get; set; }

    public bool BreakIn { get; set; }

    public DateTime? DateTimeIn { get; set; }

    public bool BreakOut { get; set; }

    public DateTime? DateTimeOut { get; set; }

    public int? TotalTimeSecond { get; set; }

    public int? TotalBreakSecond { get; set; }

    public bool Error { get; set; }

    public virtual ExtDoorScannerLockLocation ExtDoorScannerLockLocation { get; set; } = null!;
}
