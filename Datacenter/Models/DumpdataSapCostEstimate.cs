using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class DumpdataSapCostEstimate
{
    public long Id { get; set; }

    public string ProducId { get; set; } = null!;

    public string? ProductName { get; set; }

    public string? ProductCatId { get; set; }

    public string? ProductCatName { get; set; }

    public string? CostTypeId { get; set; }

    public string? CostTypeName { get; set; }

    public string? MaterialId { get; set; }

    public string? MaterialName { get; set; }

    public string? OriginalGlid { get; set; }

    public string? OriginalGlname { get; set; }

    public decimal? MaterialCost { get; set; }

    public string? MaterialCostCurrency { get; set; }

    public decimal? ServiceCost { get; set; }

    public string? ServiceCostCurrency { get; set; }

    public decimal? OverHeadCost { get; set; }

    public string? OverHeadCostCurrency { get; set; }

    public decimal? TotalCost { get; set; }

    public string? TotalCostCurrency { get; set; }

    public DateTime DumpDate { get; set; }

    public string? ValueQty { get; set; }
}
