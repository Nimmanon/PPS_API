using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PcPrepareSupplyPrepareOrderLineAss
{
    public long Id { get; set; }

    public long ProductionOrderId { get; set; }

    public DateTime? ProductionOrderRequestedStartDate { get; set; }

    public string? ProductId { get; set; }

    public string? ProductText { get; set; }

    public decimal PlanedQty { get; set; }

    public bool PrintDocumentProduction { get; set; }

    public string PcIssueBy { get; set; } = null!;

    public DateTime PcIssueDateTime { get; set; }

    public string? PpReceiveBy { get; set; }

    public DateTime? PpReceiveDateTime { get; set; }

    public string? PpReceiveToShelf { get; set; }

    public string? PpIssueBy { get; set; }

    public DateTime? PpIssueDateTime { get; set; }

    public int OsPoStatus { get; set; }

    public bool PpIssueStatus { get; set; }

    public string? PpToLine { get; set; }
}
