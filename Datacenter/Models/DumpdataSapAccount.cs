using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class DumpdataSapAccount
{
    public string AccountId { get; set; } = null!;

    public string? ShortName { get; set; }

    public string? AccountName { get; set; }

    public string? Address { get; set; }

    public bool Active { get; set; }

    public DateTime LastDumpUpdate { get; set; }

    public string? BranchId { get; set; }

    public string? BranchName { get; set; }

    public string? TaxNumber { get; set; }

    public string? Address2 { get; set; }
}
