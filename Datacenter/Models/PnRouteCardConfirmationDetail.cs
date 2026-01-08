using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PnRouteCardConfirmationDetail
{
    public long Id { get; set; }

    public long PnRouteCardHeaderId { get; set; }

    public long ConfId { get; set; }

    public bool Cancel { get; set; }

    public string? PostedErrorMessage { get; set; }

    public string? CancelBy { get; set; }

    public DateTime? CancelDate { get; set; }

    public decimal? SampleConfirmedQty { get; set; }

    public virtual PnRouteCardHeader PnRouteCardHeader { get; set; } = null!;
}
