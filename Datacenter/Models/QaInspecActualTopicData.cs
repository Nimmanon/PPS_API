using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class QaInspecActualTopicData
{
    public long Id { get; set; }

    public long QaInspecActualHeaderId { get; set; }

    public int GroupId { get; set; }

    public int GroupLineNumber { get; set; }

    public string TopicDetail { get; set; } = null!;

    public decimal? Min { get; set; }

    public decimal? Max { get; set; }

    public long QaInspecMeasuringToolId { get; set; }

    public string? Value1 { get; set; }

    public string? Value2 { get; set; }

    public string? Value3 { get; set; }

    public string? Value4 { get; set; }

    public string? Value5 { get; set; }

    public string? ValueJudgement { get; set; }

    public string? ValueRemark { get; set; }

    public virtual QaInspecActualHeader QaInspecActualHeader { get; set; } = null!;

    public virtual QaInspecMeasuringTool QaInspecMeasuringTool { get; set; } = null!;
}
