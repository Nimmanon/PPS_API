using System;
using System.Collections.Generic;

namespace Emp.Models.TLP;

public partial class StockAlertWarning
{
    public int Id { get; set; }

    public string ExpBarcod { get; set; } = null!;

    public string ExpLoccod { get; set; } = null!;

    public bool Alert { get; set; }

    public decimal MinQty { get; set; }

    public short MinPer { get; set; }

    public decimal MinAlert { get; set; }

    public bool MinActive { get; set; }

    public decimal MaxQty { get; set; }

    public short MaxPer { get; set; }

    public decimal MaxAlert { get; set; }

    public bool MaxActive { get; set; }

    public bool Favorite { get; set; }
}
