using System;
using System.Collections.Generic;

namespace Emp.Models.TLP;

public partial class SetupEmpInformal
{
    public string Empid { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Dept { get; set; } = null!;

    public bool Resignstatus { get; set; }
}
