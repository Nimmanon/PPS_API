using System;
using System.Collections.Generic;

namespace Emp.Models.TLP;

public partial class SetupUser
{
    public string Id { get; set; } = null!;

    public string Password { get; set; } = null!;

    public bool Admin { get; set; }

    public bool Pos { get; set; }

    public bool Item { get; set; }

    public bool Adj { get; set; }

    public bool AdjFf1 { get; set; }

    public bool AdjFf2 { get; set; }

    public bool AdjFf3 { get; set; }
}
