using System;
using System.Linq;
using GasChromatographLab.Data;
using GasChromatographLab.Models;
using GasChromatographLab.Repositories;
using Microsoft.EntityFrameworkCore;

Console.OutputEncoding = System.Text.Encoding.UTF8;

using var db = new AppDbContext();
db.Database.Migrate();

db.Chromatographs.RemoveRange(db.Chromatographs.Where(c => c.SerialNumber.StartsWith("DEMO-")));
db.SaveChanges();

if (!db.GasStations.Any())
{
    db.GasStations.Add(new GasStation { Name = "ГРС-1 (демо, работает)", Region = "Владимирская область", IsOperating = true });
    db.GasStations.Add(new GasStation { Name = "ГРС-2 (демо, простаивает)", Region = "Владимирская область", IsOperating = false });
    db.SaveChanges();
}

var working = db.GasStations.First(s => s.IsOperating);
var idle = db.GasStations.First(s => !s.IsOperating);

IChromatographRepository repo = new ChromatographRepository(db);

Console.WriteLine("=== CREATE ===");
var c1 = repo.Add(new Chromatograph { SerialNumber = "DEMO-001", Model = "Поточный хроматограф (демо)", CommissionedAt = new DateTime(2024, 5, 20), GasStationId = working.Id });
var c2 = repo.Add(new Chromatograph { SerialNumber = "DEMO-002", Model = "Поточный хроматограф (демо)", CommissionedAt = new DateTime(2023, 11, 3), GasStationId = idle.Id });
Console.WriteLine($"Добавлены хроматографы: #{c1.Id} {c1.SerialNumber}, #{c2.Id} {c2.SerialNumber}");

db.GasAnalyses.Add(new GasAnalysis
{
    ChromatographId = c1.Id, PerformedAt = DateTime.Now,
    MethanePercent = 96.32, EthanePercent = 2.57, NitrogenPercent = 0.358, CarbonDioxidePercent = 0.314,
    DensityKgM3 = 0.6951, LowerHeatingValueMjM3 = 34.16, WobbeIndexMjM3 = 49.85
});
db.SaveChanges();

Console.WriteLine("\n=== READ: все хроматографы ===");
foreach (var c in repo.GetAll())
    Console.WriteLine($"#{c.Id} {c.SerialNumber} | {c.Model} | {c.GasStation?.Name} | запуск {c.CommissionedAt:dd.MM.yyyy}");

Console.WriteLine("\n=== UPDATE ===");
c1.Model = "Поточный хроматограф (демо, обновлён)";
Console.WriteLine(repo.Update(c1) ? $"Хроматограф #{c1.Id} обновлён" : "Хроматограф не найден");
Console.WriteLine($"Читаем по Id: {repo.GetById(c1.Id)?.Model}");

Console.WriteLine("\n=== QUERY: хроматографы без анализов за последние 30 суток ===");
foreach (var c in repo.GetWithoutAnalysesSince(DateTime.Now.AddDays(-30)))
    Console.WriteLine($"#{c.Id} {c.SerialNumber} | {c.GasStation?.Name}");

Console.WriteLine("\n=== DELETE ===");
Console.WriteLine(repo.Delete(c2.Id) ? $"Хроматограф #{c2.Id} удалён" : "Хроматограф не найден");
Console.WriteLine($"Осталось хроматографов: {repo.GetAll().Count}");
