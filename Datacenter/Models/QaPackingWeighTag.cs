using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class QaPackingWeighTag
{
    public long Id { get; set; }

    public long QaPackingWeighFgid { get; set; }

    public short Year { get; set; }

    public short Month { get; set; }

    public long RunningNumber { get; set; }

    public string QrId { get; set; } = null!;

    public Guid GroupPrintId { get; set; }

    public long? RunningNumberForCustomer { get; set; }

    public string TagId { get; set; } = null!;

    public string? UniqueForCustomer { get; set; }

    public string Customer { get; set; } = null!;

    public string ProductDescription { get; set; } = null!;

    public string? ProductDetail { get; set; }

    public short LotQty { get; set; }

    public string? CustPo { get; set; }

    public string? CustLine { get; set; }

    public string? CustSeq { get; set; }

    public string? CustShop { get; set; }

    public int AdjQty { get; set; }

    public string? ConfirmAdjBy { get; set; }

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }
}
