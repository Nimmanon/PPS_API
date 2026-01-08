using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class ExtSapMakerMaster
{
    public long Id { get; set; }

    public string? MakerId { get; set; }

    public string? MakerName { get; set; }

    public string? MakerForUse { get; set; }
}
