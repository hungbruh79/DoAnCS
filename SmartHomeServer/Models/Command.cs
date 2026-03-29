using System;
using System.Collections.Generic;

namespace SmartHomeServer.Models;

public partial class Command
{
    public int CommandId { get; set; }

    public int UserId { get; set; }

    public int DeviceId { get; set; }

    public int? ActuatorId { get; set; }

    public string? Action { get; set; }

    public DateTime? Timestamp { get; set; }

    public virtual Actuator? Actuator { get; set; }

    public virtual Device Device { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
