using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class QaInspecMeasuringResultList
{
    public long Id { get; set; }

    public long QaInspecMeasuringResultTypeId { get; set; }

    public int ListSortNum { get; set; }

    public string Value { get; set; } = null!;

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public string? LastModifyBy { get; set; }

    public DateTime? LastModifyDate { get; set; }

    public virtual QaInspecMeasuringResultType QaInspecMeasuringResultType { get; set; } = null!;
}
