using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class AcPhysicalInventoryPeriod
{
    public long Id { get; set; }

    public Guid AuditGroupGuid { get; set; }

    public int PeriodYear { get; set; }

    public int PeriodMonth { get; set; }

    public string AuditGroupName { get; set; } = null!;

    public int Status { get; set; }

    public DateTime ImportDate { get; set; }

    public DateTime? ChangeDate { get; set; }

    public virtual ICollection<AcPhysicalInventoryRelateLocation> AcPhysicalInventoryRelateLocations { get; set; } = new List<AcPhysicalInventoryRelateLocation>();

    public virtual ICollection<AcPhysicalInventoryTaskDetail> AcPhysicalInventoryTaskDetails { get; set; } = new List<AcPhysicalInventoryTaskDetail>();
}
