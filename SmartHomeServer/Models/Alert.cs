using System;
using System.Collections.Generic;

namespace SmartHomeServer.Models;

public partial class Alert
{
    public int AlertId { get; set; }

    public int DeviceId { get; set; }

    public string? Condition { get; set; }

    public double? Value { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Device Device { get; set; } = null!;
}
