using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class QaInspecTemplateHeader
{
    public long Id { get; set; }

    public int DocType { get; set; }

    public long QaInspecTemplateHeaderImageId { get; set; }

    public string ItemId { get; set; } = null!;

    public string ItemName { get; set; } = null!;

    public string ItemType { get; set; } = null!;

    public string RoHsVersion { get; set; } = null!;

    public bool Active { get; set; }

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public string? ChangeActiveBy { get; set; }

    public DateTime? ChangeActiveDate { get; set; }

    public string? ChangeActiveRemark { get; set; }

    public string? LastModifyBy { get; set; }

    public DateTime? LastModifyDate { get; set; }

    public virtual QaInspecTemplateHeaderImage QaInspecTemplateHeaderImage { get; set; } = null!;

    public virtual ICollection<QaInspecTemplateTopic> QaInspecTemplateTopics { get; set; } = new List<QaInspecTemplateTopic>();
}
