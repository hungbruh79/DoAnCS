using System;
using System.Collections.Generic;

namespace SmartHomeServer.Models;

public partial class Actuator
{
    public int ActuatorId { get; set; }

    public int DeviceId { get; set; }

    public string? Name { get; set; }

    public bool? Status { get; set; }

    public virtual ICollection<Command> Commands { get; set; } = new List<Command>();

    public virtual Device Device { get; set; } = null!;
}
