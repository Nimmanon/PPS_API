using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PcBalanceMatStockOnhand
{
    public long Id { get; set; }

    public long PcBalanceMatHeaderId { get; set; }

    public string ProductId { get; set; } = null!;

    public string StorageLocation { get; set; } = null!;

    public string UnitId { get; set; } = null!;

    public decimal OnhandQuantity { get; set; }

    public virtual PcBalanceMatHeader PcBalanceMatHeader { get; set; } = null!;
}
