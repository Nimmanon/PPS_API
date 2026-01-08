using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class CalSeqProductionOrder
{
    public long Id { get; set; }

    public long CalSeqProductionHeaderId { get; set; }

    public DateTime? DueDelivery { get; set; }

    public DateTime RequestEnd { get; set; }

    public bool ProductionProposal { get; set; }

    public bool ProductionRequest { get; set; }

    public bool ProductionOrder { get; set; }

    public long DocId { get; set; }

    public string CustomerName { get; set; } = null!;

    public string TagLocation { get; set; } = null!;

    public string OrderProductType { get; set; } = null!;

    public virtual CalSeqProductionHeader CalSeqProductionHeader { get; set; } = null!;
}
