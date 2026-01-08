using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class QaInspecMeasuringResultType
{
    public long Id { get; set; }

    public string MeasuringResultTypeName { get; set; } = null!;

    public bool TypeInt { get; set; }

    public bool TypeDecimal4digit { get; set; }

    public bool TypeTextFree { get; set; }

    public bool TypeList { get; set; }

    public bool TypeIntList { get; set; }

    public bool TypeDecimal4digitList { get; set; }

    public bool TypeTextFreeList { get; set; }

    public bool Active { get; set; }

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public string? LastModifyBy { get; set; }

    public DateTime? LastModifyDate { get; set; }

    public virtual ICollection<QaInspecMeasuringResultList> QaInspecMeasuringResultLists { get; set; } = new List<QaInspecMeasuringResultList>();

    public virtual ICollection<QaInspecMeasuringTool> QaInspecMeasuringTools { get; set; } = new List<QaInspecMeasuringTool>();
}
