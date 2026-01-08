using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class QaPackingWeighFg
{
    public long Id { get; set; }

    public long ProductionOrderId { get; set; }

    public long TaskId { get; set; }

    public decimal WeightPerUnit { get; set; }

    public decimal WeightGross { get; set; }

    public decimal WeightTare { get; set; }

    public decimal WeightPackage { get; set; }

    public decimal WeightNet { get; set; }

    public int QtyConvert { get; set; }

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public string ProductId { get; set; } = null!;

    public bool SaveImage { get; set; }
}
