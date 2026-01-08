using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class DumpdataSapMaterialData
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

    public decimal MaximumLotSizeQuantity { get; set; }

    public decimal MinimumLotSizeQuantity { get; set; }

    public decimal PlannedDeliveryDuration { get; set; }

    public decimal RmMaximumLotSizeQuantity { get; set; }

    public decimal RmMinimumLotSizeQuantity { get; set; }

    public decimal RmPlannedDeliveryDuration { get; set; }

    public decimal RmProductPacking { get; set; }
}
