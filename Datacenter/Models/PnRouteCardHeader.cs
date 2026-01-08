using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PnRouteCardHeader
{
    public long Id { get; set; }

    public string RouteCardId { get; set; } = null!;

    public string ProductionLineAssembly { get; set; } = null!;

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public int DocStatus { get; set; }

    public string? ErrorMessage { get; set; }

    public long? SapTransferConfirmationId { get; set; }

    public DateTime? SapTransferConfirmationDate { get; set; }

    public virtual ICollection<PnRouteCardConfirmationDetail> PnRouteCardConfirmationDetails { get; set; } = new List<PnRouteCardConfirmationDetail>();
}
