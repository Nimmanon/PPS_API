using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class AcPhysicalInventoryTaskDetail
{
    public long Id { get; set; }

    public long AcPhysicalInventoryPeriodId { get; set; }

    public long TaskId { get; set; }

    public string? ResponsibleEmployeeId { get; set; }

    public int ItemId { get; set; }

    public string LogisticsAreaId { get; set; } = null!;

    public string? ProductCategoryId { get; set; }

    public decimal StdPacking { get; set; }

    public string? ProductId { get; set; }

    public string? ProductDescription { get; set; }

    public bool ZeroQuantityIndicator { get; set; }

    public decimal CountedQuantity { get; set; }

    public string? UnitCode { get; set; }

    public string? LogisticsUnitId { get; set; }

    public decimal LogisticsUnitQuantity { get; set; }

    public string? IdentifiedStockId { get; set; }

    public bool RestrictedQuantityIndicator { get; set; }

    public bool InspectionQuantityIndicator { get; set; }

    public string? SerialId { get; set; }

    public bool SerialNumberDeleteIndicator { get; set; }

    public bool AddData { get; set; }

    public virtual ICollection<AcPhysicalInventoryCounter> AcPhysicalInventoryCounters { get; set; } = new List<AcPhysicalInventoryCounter>();

    public virtual AcPhysicalInventoryPeriod AcPhysicalInventoryPeriod { get; set; } = null!;
}
