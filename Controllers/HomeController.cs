using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using тапсырма_6.Data;
using тапсырма_6.Models;
using тапсырма_6.ViewModels;

namespace тапсырма_6.Controllers;

public class HomeController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var students = db.Students.AsNoTracking();
        var model = new DashboardViewModel
        {
            TotalStudents = await students.CountAsync(),
            SpecialtyCounts = await students
                .GroupBy(student => student.Specialty)
                .Select(group => new SpecialtyCountViewModel
                {
                    Specialty = group.Key,
                    Count = group.Count()
                })
                .OrderByDescending(item => item.Count)
                .ThenBy(item => item.Specialty)
                .ToListAsync(),
            RecentStudents = await students
                .OrderByDescending(student => student.Id)
                .Take(5)
                .ToListAsync()
        };

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel
    {
        RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
    });
}
