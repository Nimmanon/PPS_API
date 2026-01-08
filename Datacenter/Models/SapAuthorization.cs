using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class SapAuthorization
{
    public long Id { get; set; }

    public string Tenent { get; set; } = null!;

    public string Authorization { get; set; } = null!;

    public string Cookie { get; set; } = null!;

    public int TenentId { get; set; }
}
