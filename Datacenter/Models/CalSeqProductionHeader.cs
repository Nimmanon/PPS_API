using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class CalSeqProductionHeader
{
    public long Id { get; set; }

    public string? SeqPeriod { get; set; }

    public string? SeqName { get; set; }

    public int EstimateDays { get; set; }

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public bool BomChange { get; set; }

    public bool CalComplete { get; set; }

    public string WhLevel1 { get; set; } = null!;

    public bool WhLevel1DumpComplete { get; set; }

    public string? WhLevel2 { get; set; }

    public bool WhLevel2DumpComplete { get; set; }

    public decimal BomChangeRate { get; set; }

    public virtual ICollection<CalSeqProductionOrder> CalSeqProductionOrders { get; set; } = new List<CalSeqProductionOrder>();

    public virtual ICollection<CalSeqProductionStockAdjust> CalSeqProductionStockAdjusts { get; set; } = new List<CalSeqProductionStockAdjust>();

    public virtual ICollection<CalSeqProductionStockOnhand> CalSeqProductionStockOnhands { get; set; } = new List<CalSeqProductionStockOnhand>();

    public virtual ICollection<CalSeqProductionSupplyOpen> CalSeqProductionSupplyOpens { get; set; } = new List<CalSeqProductionSupplyOpen>();
}
