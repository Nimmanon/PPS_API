using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PcBalanceMatHeader
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public DateTime LastChangeDate { get; set; }

    public int DumpForecast { get; set; }

    public int DumpSupply { get; set; }

    public int DumpPurchaseMonitor { get; set; }

    public int DumpStockOnhand { get; set; }

    public int DumpQuantityConversions { get; set; }

    public bool BalanceForecast { get; set; }

    public bool BalancePurchaseDelivery { get; set; }

    public virtual ICollection<PcBalanceMatConfirm> PcBalanceMatConfirms { get; set; } = new List<PcBalanceMatConfirm>();

    public virtual ICollection<PcBalanceMatForecast> PcBalanceMatForecasts { get; set; } = new List<PcBalanceMatForecast>();

    public virtual ICollection<PcBalanceMatPurchaseMonitor> PcBalanceMatPurchaseMonitors { get; set; } = new List<PcBalanceMatPurchaseMonitor>();

    public virtual ICollection<PcBalanceMatQuantityConversion> PcBalanceMatQuantityConversions { get; set; } = new List<PcBalanceMatQuantityConversion>();

    public virtual ICollection<PcBalanceMatStockOnhand> PcBalanceMatStockOnhands { get; set; } = new List<PcBalanceMatStockOnhand>();

    public virtual ICollection<PcBalanceMatSupply> PcBalanceMatSupplies { get; set; } = new List<PcBalanceMatSupply>();
}
