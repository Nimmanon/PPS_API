using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class DatacenterPageMaster
{
    public string Id { get; set; } = null!;

    public string PageName { get; set; } = null!;

    public string? PageDescription { get; set; }

    public string? MenuName { get; set; }

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public bool SelectPage { get; set; }

    public bool ActivePage { get; set; }

    public DateTime ChangeActiveDate { get; set; }

    public virtual ICollection<DatacenterPageRole> DatacenterPageRoles { get; set; } = new List<DatacenterPageRole>();
}
