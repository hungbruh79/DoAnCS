using System;
using System.Collections.Generic;

namespace SmartHomeServer.Models;

public partial class SensorDatum
{
    public int DataId { get; set; }

    public int DeviceId { get; set; }

    public double? Temperature { get; set; }

    public double? Humidity { get; set; }

    public double? Light { get; set; }

    public DateTime? Timestamp { get; set; }

    public virtual Device Device { get; set; } = null!;
}
