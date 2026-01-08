using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PnCustomerPackingTagGroupPrintRepack
{
    public long Id { get; set; }

    public short Year { get; set; }

    public short Month { get; set; }

    public long RunningNumber { get; set; }

    public string QrId { get; set; } = null!;

    public Guid GroupPrintId { get; set; }

    public long? RunningNumberForCustomer { get; set; }

    public string TagId { get; set; } = null!;

    public string? UniqueForCustomer { get; set; }

    public string Customer { get; set; } = null!;

    public string? SaleOrderId { get; set; }

    public string? CustOrder { get; set; }

    public string? CustProductId { get; set; }

    public string? CustProductDetail { get; set; }

    public string SapProductId { get; set; } = null!;

    public string SapProductDescription { get; set; } = null!;

    public string? SapProductDetail { get; set; }

    public string? ProductType { get; set; }

    public string? CustomerSeq { get; set; }

    public string? Line { get; set; }

    public string? Shop { get; set; }

    public decimal RequestQty { get; set; }

    public decimal PackQty { get; set; }

    public decimal PageQty { get; set; }

    public short PageSplit { get; set; }

    public short PageMax { get; set; }

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public string ProductionOrder { get; set; } = null!;
}
