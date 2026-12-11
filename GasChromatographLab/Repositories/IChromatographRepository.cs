using System;
using System.Collections.Generic;
using GasChromatographLab.Models;

namespace GasChromatographLab.Repositories;

public interface IChromatographRepository
{
    Chromatograph Add(Chromatograph chromatograph);
    Chromatograph? GetById(int id);
    List<Chromatograph> GetAll();
    List<Chromatograph> GetByStation(int stationId);
    List<Chromatograph> GetWithoutAnalysesSince(DateTime since);
    bool Update(Chromatograph chromatograph);
    bool Delete(int id);
}
