using System;
using System.Collections.Generic;

namespace GasChromatographLab.Models;

public class GasStation
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public bool IsOperating { get; set; }
    public List<Chromatograph> Chromatographs { get; set; } = new();
}
