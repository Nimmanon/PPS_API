using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PcBalanceMatQuantityConversion
{
    public long Id { get; set; }

    public long PcBalanceMatHeaderId { get; set; }

    public string ProductId { get; set; } = null!;

    public decimal QuantityQuantity { get; set; }

    public string QuantityUnitId { get; set; } = null!;

    public decimal CorrespondingQuantity { get; set; }

    public string CorrespondingUnitId { get; set; } = null!;

    public virtual PcBalanceMatHeader PcBalanceMatHeader { get; set; } = null!;
}
