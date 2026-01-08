using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class OsRecieveDocLine
{
    public long Id { get; set; }

    public long DocId { get; set; }

    public long OsRecieveDocHeaderId { get; set; }

    public short Year { get; set; }

    public short Month { get; set; }

    public long RunningNumber { get; set; }

    public string PurchaseOrderId { get; set; } = null!;

    public int PurchaseOrderLine { get; set; }

    public string ItemId { get; set; } = null!;

    public string ItemDescription { get; set; } = null!;

    public string ExtProductionOrder { get; set; } = null!;

    public decimal DeliveredQty { get; set; }

    public decimal? WeighedQty { get; set; }

    public decimal? ConfirmQty { get; set; }

    public string? SendToLine { get; set; }

    public int DocLineType { get; set; }

    public int DocLineStatus { get; set; }

    public string? ItemForCustomer { get; set; }

    public string AccountId { get; set; } = null!;

    public string? ExtPurchaseOrder { get; set; }

    public DateTime? CreatePurchaseDate { get; set; }

    public virtual OsRecieveDocHeader OsRecieveDocHeader { get; set; } = null!;

    public virtual ICollection<OsRecieveDocLineDocStatusChange> OsRecieveDocLineDocStatusChanges { get; set; } = new List<OsRecieveDocLineDocStatusChange>();

    public virtual ICollection<OsRecieveDocLineWeighGroupPrint> OsRecieveDocLineWeighGroupPrints { get; set; } = new List<OsRecieveDocLineWeighGroupPrint>();

    public virtual ICollection<OsRecieveDocLineWeigh> OsRecieveDocLineWeighs { get; set; } = new List<OsRecieveDocLineWeigh>();

    public virtual ICollection<OsRecieveProcessControlLine> OsRecieveProcessControlLines { get; set; } = new List<OsRecieveProcessControlLine>();
}
