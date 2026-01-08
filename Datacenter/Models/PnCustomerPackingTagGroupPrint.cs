using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PnCustomerPackingTagGroupPrint
{
    public long Id { get; set; }

    public long PnCustomerPackingTagHeaderId { get; set; }

    public short Year { get; set; }

    public short Month { get; set; }

    public long RunningNumber { get; set; }

    public string QrId { get; set; } = null!;

    public Guid GroupPrintId { get; set; }

    public long? RunningNumberForCustomer { get; set; }

    public string TagId { get; set; } = null!;

    public string? UniqueForCustomer { get; set; }

    public decimal RequestQty { get; set; }

    public decimal PackQty { get; set; }

    public decimal PageQty { get; set; }

    public short PageSplit { get; set; }

    public short PageMax { get; set; }

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public virtual PnCustomerPackingTagHeader PnCustomerPackingTagHeader { get; set; } = null!;
}
