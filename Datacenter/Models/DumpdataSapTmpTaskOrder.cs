using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class DumpdataSapTmpTaskOrder
{
    public long Id { get; set; }

    public long OrderId { get; set; }

    public string? OrderStatus { get; set; }

    public string? OutputProductId { get; set; }

    public string? OutputProductText { get; set; }

    public long TaskId { get; set; }

    public string? OperationType { get; set; }

    public string? TaskStatus { get; set; }

    public string? InputProductId { get; set; }

    public string? InputProductText { get; set; }

    public string? ResourceId { get; set; }

    public string? ResourceText { get; set; }

    public decimal PlaneQty { get; set; }

    public decimal ConfirmQty { get; set; }

    public decimal OpenQty { get; set; }
}
