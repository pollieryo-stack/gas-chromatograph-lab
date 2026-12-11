using System;
using System.Collections.Generic;

namespace GasChromatographLab.Models;

public class Chromatograph
{
    public int Id { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public DateTime CommissionedAt { get; set; }
    public int GasStationId { get; set; }
    public GasStation? GasStation { get; set; }
    public List<GasAnalysis> Analyses { get; set; } = new();
}
