using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class DumpdataSapProductDataO
{
    public string ProductId { get; set; } = null!;

    public string? ProductName { get; set; }

    public string? ProductCust { get; set; }

    public string? ProductDetail { get; set; }

    public string? ProductCatId { get; set; }

    public decimal ProductWeight { get; set; }

    public string? AxPartNo { get; set; }

    public string? UnitCode { get; set; }
}
