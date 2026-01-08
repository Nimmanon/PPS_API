using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PnCustomerPackingTagHeader
{
    public long Id { get; set; }

    public string Customer { get; set; } = null!;

    public int ProdYyyymm { get; set; }

    public string ProdOrderId { get; set; } = null!;

    public string SaleOrderId { get; set; } = null!;

    public string? CustOrder { get; set; }

    public string? CustProductId { get; set; }

    public string SapProductId { get; set; } = null!;

    public string SapProductDescription { get; set; } = null!;

    public string ProductType { get; set; } = null!;

    public string? CustomerSeq { get; set; }

    public string? Line { get; set; }

    public string? Shop { get; set; }

    public string? UniqueRemark { get; set; }

    public DateTime DueDate { get; set; }

    public decimal LotQty { get; set; }

    public decimal RequestQty { get; set; }

    public decimal UnitPack { get; set; }

    public decimal FullPack { get; set; }

    public decimal Remainpack { get; set; }

    public decimal SumPack { get; set; }

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public long PnCustomerPackingTagImportLogId { get; set; }

    public string? CustProductDetail { get; set; }

    public string? SapProductDetail { get; set; }

    public virtual ICollection<PnCustomerPackingTagGroupPrint> PnCustomerPackingTagGroupPrints { get; set; } = new List<PnCustomerPackingTagGroupPrint>();

    public virtual PnCustomerPackingTagImportLog PnCustomerPackingTagImportLog { get; set; } = null!;
}
