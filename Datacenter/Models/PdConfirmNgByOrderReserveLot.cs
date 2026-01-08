using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PdConfirmNgByOrderReserveLot
{
    public long Id { get; set; }

    public long PdConfirmNgByOrderDetailId { get; set; }

    public string IdentifiedStockId { get; set; } = null!;

    public string SourceLogisticsAreaId { get; set; } = null!;

    public string UnitCode { get; set; } = null!;

    public decimal ReserveQty { get; set; }

    public virtual PdConfirmNgByOrderDetail PdConfirmNgByOrderDetail { get; set; } = null!;
}
