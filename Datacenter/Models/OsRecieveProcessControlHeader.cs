using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class OsRecieveProcessControlHeader
{
    public long Id { get; set; }

    public string DocId { get; set; } = null!;

    public int DocType { get; set; }

    public int DocStatus { get; set; }

    public string? Remark { get; set; }

    public string? ErrorMsg { get; set; }

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public string ShortName { get; set; } = null!;

    public string AccountId { get; set; } = null!;

    public virtual ICollection<OsRecieveProcessControlHeaderDocStatusChange> OsRecieveProcessControlHeaderDocStatusChanges { get; set; } = new List<OsRecieveProcessControlHeaderDocStatusChange>();

    public virtual ICollection<OsRecieveProcessControlLine> OsRecieveProcessControlLines { get; set; } = new List<OsRecieveProcessControlLine>();
}
