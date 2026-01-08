using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class DatacenterLogin
{
    public long Id { get; set; }

    public string EmployeeId { get; set; } = null!;

    public string Username { get; set; } = null!;

    public byte[] PasswordHash { get; set; } = null!;

    public byte[] PasswordSalt { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public bool ActiveUser { get; set; }

    public DateTime ChangeActiveDate { get; set; }

    public virtual ICollection<DatacenterPageRole> DatacenterPageRoles { get; set; } = new List<DatacenterPageRole>();
}
