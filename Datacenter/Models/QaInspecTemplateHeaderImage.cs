using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class QaInspecTemplateHeaderImage
{
    public long Id { get; set; }

    public int DocType { get; set; }

    public string? ImageReff { get; set; }

    public string ImageBase64 { get; set; } = null!;

    public bool Active { get; set; }

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public string? ChangeActiveBy { get; set; }

    public DateTime? ChangeActiveDate { get; set; }

    public virtual ICollection<QaInspecActualHeader> QaInspecActualHeaders { get; set; } = new List<QaInspecActualHeader>();

    public virtual ICollection<QaInspecTemplateHeader> QaInspecTemplateHeaders { get; set; } = new List<QaInspecTemplateHeader>();
}
