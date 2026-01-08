using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class DumpdataProductionProposalModel
{
    public long Id { get; set; }

    public long ProposalId { get; set; }

    public string? ProductId { get; set; }

    public decimal? PlanningQuantity { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? AvailabilityDate { get; set; }

    public string? AxWo { get; set; }

    public string? AxSo { get; set; }

    public string? RpmVersion { get; set; }
}
