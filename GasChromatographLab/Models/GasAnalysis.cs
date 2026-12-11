using System;

namespace GasChromatographLab.Models;

public class GasAnalysis
{
    public int Id { get; set; }
    public int ChromatographId { get; set; }
    public Chromatograph? Chromatograph { get; set; }
    public DateTime PerformedAt { get; set; }
    public double MethanePercent { get; set; }
    public double EthanePercent { get; set; }
    public double NitrogenPercent { get; set; }
    public double CarbonDioxidePercent { get; set; }
    public double DensityKgM3 { get; set; }
    public double LowerHeatingValueMjM3 { get; set; }
    public double WobbeIndexMjM3 { get; set; }
}
