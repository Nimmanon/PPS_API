using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PdConfirmNgByOrderDetail
{
    public long Id { get; set; }

    public long PdConfirmNgByOrderHeaderId { get; set; }

    public long ReffShopFloorId { get; set; }

    public long ProductionOrderId { get; set; }

    public long ProductionTaskId { get; set; }

    public string OperationId { get; set; } = null!;

    public string ActivityId { get; set; } = null!;

    public string LineItemGroupId { get; set; } = null!;

    public string ProductId { get; set; } = null!;

    public string ProductName { get; set; } = null!;

    public decimal ScarpQty { get; set; }

    public string ProcessedBy { get; set; } = null!;

    public bool CompleteStep1 { get; set; }

    public bool CompleteStep2 { get; set; }

    public bool CompleteStep3 { get; set; }

    public bool CompleteStep4 { get; set; }

    public bool CompleteStep5 { get; set; }

    public bool CompleteStep6 { get; set; }

    public bool ErrorStep { get; set; }

    public string? ErrorMessage { get; set; }

    public bool Complete { get; set; }

    public string? LastXmlText { get; set; }

    public virtual PdConfirmNgByOrderHeader PdConfirmNgByOrderHeader { get; set; } = null!;

    public virtual ICollection<PdConfirmNgByOrderReserveLot> PdConfirmNgByOrderReserveLots { get; set; } = new List<PdConfirmNgByOrderReserveLot>();
}
