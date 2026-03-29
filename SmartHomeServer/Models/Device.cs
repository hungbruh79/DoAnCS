using System;
using System.Collections.Generic;

namespace SmartHomeServer.Models;

public partial class Device
{
    public int DeviceId { get; set; }

    public string DeviceName { get; set; } = null!;

    public int UserId { get; set; }

    public bool? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Actuator> Actuators { get; set; } = new List<Actuator>();

    public virtual ICollection<Alert> Alerts { get; set; } = new List<Alert>();

    public virtual ICollection<Command> Commands { get; set; } = new List<Command>();

    public virtual ICollection<SensorDatum> SensorData { get; set; } = new List<SensorDatum>();

    public virtual User User { get; set; } = null!;
}
