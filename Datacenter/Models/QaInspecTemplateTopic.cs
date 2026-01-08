using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class QaInspecTemplateTopic
{
    public long Id { get; set; }

    public long QaInspecTemplateHeaderId { get; set; }

    public int GroupId { get; set; }

    public int GroupLineNumber { get; set; }

    public string TopicDetail { get; set; } = null!;

    public decimal? Min { get; set; }

    public decimal? Max { get; set; }

    public long QaInspecMeasuringToolId { get; set; }

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public string? LastModifyBy { get; set; }

    public DateTime? LastModifyDate { get; set; }

    public string? Remark { get; set; }

    public virtual QaInspecMeasuringTool QaInspecMeasuringTool { get; set; } = null!;

    public virtual QaInspecTemplateHeader QaInspecTemplateHeader { get; set; } = null!;
}
