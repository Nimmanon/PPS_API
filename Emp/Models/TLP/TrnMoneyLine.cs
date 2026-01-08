using System;
using System.Collections.Generic;

namespace Emp.Models.TLP;

public partial class TrnMoneyLine
{
    public long Id { get; set; }

    public long FindId { get; set; }

    public DateOnly Date { get; set; }

    public string EmpId { get; set; } = null!;

    public decimal Welfare { get; set; }

    public decimal Refill { get; set; }

    public decimal WelfareBal { get; set; }

    public decimal RefillBal { get; set; }

    public decimal Cash { get; set; }

    public short Status { get; set; }

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDatetime { get; set; }

    public string RefId { get; set; } = null!;

    public long? RefDetailId { get; set; }

    public string? Remark { get; set; }
}
