using System;
using System.Collections.Generic;
using System.Linq;
using GasChromatographLab.Data;
using GasChromatographLab.Models;
using Microsoft.EntityFrameworkCore;

namespace GasChromatographLab.Repositories;

public class ChromatographRepository : IChromatographRepository
{
    private readonly AppDbContext _db;

    public ChromatographRepository(AppDbContext db)
    {
        _db = db;
    }

    public Chromatograph Add(Chromatograph chromatograph)
    {
        _db.Chromatographs.Add(chromatograph);
        _db.SaveChanges();
        return chromatograph;
    }

    public Chromatograph? GetById(int id)
    {
        return _db.Chromatographs.Include(c => c.GasStation).FirstOrDefault(c => c.Id == id);
    }

    public List<Chromatograph> GetAll()
    {
        return _db.Chromatographs.Include(c => c.GasStation).OrderBy(c => c.Id).ToList();
    }

    public List<Chromatograph> GetByStation(int stationId)
    {
        return _db.Chromatographs.Where(c => c.GasStationId == stationId).ToList();
    }

    public List<Chromatograph> GetWithoutAnalysesSince(DateTime since)
    {
        return _db.Chromatographs.Include(c => c.GasStation).Where(c => !c.Analyses.Any(a => a.PerformedAt >= since)).ToList();
    }

    public bool Update(Chromatograph chromatograph)
    {
        var existing = _db.Chromatographs.Find(chromatograph.Id);
        if (existing is null) return false;

        existing.SerialNumber = chromatograph.SerialNumber;
        existing.Model = chromatograph.Model;
        existing.CommissionedAt = chromatograph.CommissionedAt;
        existing.GasStationId = chromatograph.GasStationId;
        _db.SaveChanges();
        return true;
    }

    public bool Delete(int id)
    {
        var existing = _db.Chromatographs.Find(id);
        if (existing is null) return false;

        _db.Chromatographs.Remove(existing);
        _db.SaveChanges();
        return true;
    }
}
