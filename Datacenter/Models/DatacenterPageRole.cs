using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class DatacenterPageRole
{
    public long Id { get; set; }

    public long DatacenterLoginId { get; set; }

    public string DatacenterPageMasterId { get; set; } = null!;

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public bool ActiveUser { get; set; }

    public DateTime ChangeActiveDate { get; set; }

    public virtual DatacenterLogin DatacenterLogin { get; set; } = null!;

    public virtual DatacenterPageMaster DatacenterPageMaster { get; set; } = null!;
}
