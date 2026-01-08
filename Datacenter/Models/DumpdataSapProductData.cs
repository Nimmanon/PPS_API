using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class DumpdataSapProductData
{
    public string ProductId { get; set; } = null!;

    public string? ProductName { get; set; }

    public string? ProductCust { get; set; }

    public string? ProductDetail { get; set; }

    public string? ProductCatId { get; set; }

    public decimal ProductWeight { get; set; }

    public string? AxPartNo { get; set; }

    public string? UnitCode { get; set; }

    public decimal ProductPacking { get; set; }

    public string? CartonSize { get; set; }

    public decimal PackingWeight { get; set; }

    public string? GroupOs { get; set; }

    public string? Line { get; set; }
}
