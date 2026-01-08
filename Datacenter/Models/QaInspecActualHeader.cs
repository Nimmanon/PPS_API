using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class QaInspecActualHeader
{
    public long Id { get; set; }

    public int DocType { get; set; }

    public long? QaInspecTemplateReff { get; set; }

    public long? QaInspecSapIdReff { get; set; }

    public long QaInspecTemplateHeaderImageId { get; set; }

    public bool SystemGen { get; set; }

    public string SupplierId { get; set; } = null!;

    public string SupplierName { get; set; } = null!;

    public string ItemId { get; set; } = null!;

    public string ItemName { get; set; } = null!;

    public string ItemType { get; set; } = null!;

    public string IdentifiStockId { get; set; } = null!;

    public decimal Quantity { get; set; }

    public decimal AqlQuantity { get; set; }

    public DateTime InspecDate { get; set; }

    public string RoHsVersion { get; set; } = null!;

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public virtual ICollection<QaInspecActualTopicData> QaInspecActualTopicData { get; set; } = new List<QaInspecActualTopicData>();

    public virtual QaInspecTemplateHeaderImage QaInspecTemplateHeaderImage { get; set; } = null!;
}
