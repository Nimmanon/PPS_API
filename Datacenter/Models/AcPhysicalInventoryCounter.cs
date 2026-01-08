using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class AcPhysicalInventoryCounter
{
    public long Id { get; set; }

    public long AcPhysicalInventoryTaskDetailId { get; set; }

    public string? CalculatorFuntion { get; set; }

    public decimal Packing { get; set; }

    public decimal CountedQuantity { get; set; }

    public DateTime CountedDate { get; set; }

    public virtual AcPhysicalInventoryTaskDetail AcPhysicalInventoryTaskDetail { get; set; } = null!;
}
