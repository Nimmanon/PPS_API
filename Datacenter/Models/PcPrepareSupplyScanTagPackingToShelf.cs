using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PcPrepareSupplyScanTagPackingToShelf
{
    public long Id { get; set; }

    public long ProductionOrderId { get; set; }

    public DateTime? ProductionOrderRequestedStartDate { get; set; }

    public string InputProduct { get; set; } = null!;

    public string SourceAreaId { get; set; } = null!;

    public string IdentifiedStockId { get; set; } = null!;

    public decimal PackingQty { get; set; }

    public string ToShelf { get; set; } = null!;

    public string CreateBy { get; set; } = null!;

    public DateTime StartDateTime { get; set; }

    public DateTime? EndDateTime { get; set; }
}
