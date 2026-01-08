using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class QaInspecMeasuringTool
{
    public long Id { get; set; }

    public string MeasuringToolId { get; set; } = null!;

    public string MeasuringToolName { get; set; } = null!;

    public long QaInspecMeasuringResultTypeId { get; set; }

    public bool Active { get; set; }

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public string? LastModifyBy { get; set; }

    public DateTime? LastModifyDate { get; set; }

    public virtual ICollection<QaInspecActualTopicData> QaInspecActualTopicData { get; set; } = new List<QaInspecActualTopicData>();

    public virtual QaInspecMeasuringResultType QaInspecMeasuringResultType { get; set; } = null!;

    public virtual ICollection<QaInspecTemplateTopic> QaInspecTemplateTopics { get; set; } = new List<QaInspecTemplateTopic>();
}
