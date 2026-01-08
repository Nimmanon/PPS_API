using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PdAutoMakeDetail
{
    public long Id { get; set; }

    public long PdAutoMakeHeadeId { get; set; }

    public long ProductionOrderId { get; set; }

    public long ProductionTaskId { get; set; }

    public string OperationId { get; set; } = null!;

    public string ActivityId { get; set; } = null!;

    public int LineItemGroupId { get; set; }

    public string ProductId { get; set; } = null!;

    public string ProductName { get; set; } = null!;

    public decimal Quantity { get; set; }

    public string ProcessedBy { get; set; } = null!;

    public string IdentifiedStock { get; set; } = null!;

    public string UnitCode { get; set; } = null!;

    public string SourceLogisticsAreaId { get; set; } = null!;

    public string TargetLogisticsAreaId { get; set; } = null!;

    public bool CompleteStep1 { get; set; }

    public bool CompleteStep2 { get; set; }

    public bool CompleteStep3 { get; set; }

    public bool CompleteStep4 { get; set; }

    public bool CompleteStep5 { get; set; }

    public bool CompleteStep6 { get; set; }

    public bool ErrorStep { get; set; }

    public string? ErrorMessage { get; set; }

    public string? LastXmlText { get; set; }

    public bool Complete { get; set; }

    public bool MoveComplete { get; set; }

    public bool MoveWait { get; set; }

    public virtual PdAutoMakeHeader PdAutoMakeHeade { get; set; } = null!;
}
