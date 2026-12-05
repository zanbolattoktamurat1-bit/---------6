using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;
using тапсырма_6.Data;
using тапсырма_6.Models;
using тапсырма_6.Services;
using тапсырма_6.ViewModels;

namespace тапсырма_6.Controllers;

public class StudentsController(AppDbContext db, ProfileImageService imageService) : Controller
{
    private const int PageSize = 5;

    public async Task<IActionResult> Index(string? searchString, int pageNumber = 1)
    {
        searchString = searchString?.Trim();
        pageNumber = Math.Max(1, pageNumber);

        var query = db.Students.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(searchString))
        {
            query = query.Where(student =>
                student.FirstName.Contains(searchString) ||
                student.LastName.Contains(searchString) ||
                student.Specialty.Contains(searchString));
        }

        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
        pageNumber = Math.Min(pageNumber, totalPages);
        var model = new StudentListViewModel
        {
            SearchString = searchString,
            PageNumber = pageNumber,
            TotalPages = totalPages,
            TotalCount = totalCount,
            Students = await query
                .OrderBy(student => student.LastName)
                .ThenBy(student => student.FirstName)
                .Skip((pageNumber - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync()
        };

        return View(model);
    }

    public IActionResult Create() => View(new StudentFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StudentFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var normalizedEmail = model.Email.Trim().ToLowerInvariant();
        if (await db.Students.AnyAsync(student => student.Email == normalizedEmail))
        {
            ModelState.AddModelError(nameof(model.Email), "Бұл электрондық пошта басқа студентке тіркелген.");
            return View(model);
        }

        string? imagePath = null;
        if (model.ProfileImage is not null)
        {
            try
            {
                imagePath = await imageService.SaveAsync(model.ProfileImage);
            }
            catch (InvalidDataException exception)
            {
                ModelState.AddModelError(nameof(model.ProfileImage), exception.Message);
                return View(model);
            }
        }

        var student = new Student
        {
            FirstName = model.FirstName.Trim(),
            LastName = model.LastName.Trim(),
            Specialty = model.Specialty.Trim(),
            Email = normalizedEmail,
            PhoneNumber = model.PhoneNumber.Trim(),
            ProfileImagePath = imagePath
        };

        db.Students.Add(student);
        await db.SaveChangesAsync();
        TempData["Success"] = "Студент сәтті қосылды.";
        return RedirectToAction(nameof(Details), new { id = student.Id });
    }

    public async Task<IActionResult> Details(int id)
    {
        var student = await db.Students.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        return student is null ? NotFound() : View(student);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var student = await db.Students.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        if (student is null)
        {
            return NotFound();
        }

        return View(new StudentFormViewModel
        {
            Id = student.Id,
            FirstName = student.FirstName,
            LastName = student.LastName,
            Specialty = student.Specialty,
            Email = student.Email,
            PhoneNumber = student.PhoneNumber,
            ExistingImagePath = student.ProfileImagePath
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StudentFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        var student = await db.Students.FirstOrDefaultAsync(item => item.Id == id);
        if (student is null)
        {
            return NotFound();
        }

        model.ExistingImagePath = student.ProfileImagePath;
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var normalizedEmail = model.Email.Trim().ToLowerInvariant();
        if (await db.Students.AnyAsync(item => item.Id != id && item.Email == normalizedEmail))
        {
            ModelState.AddModelError(nameof(model.Email), "Бұл электрондық пошта басқа студентке тіркелген.");
            return View(model);
        }

        string? newImagePath = null;
        if (model.ProfileImage is not null)
        {
            try
            {
                newImagePath = await imageService.SaveAsync(model.ProfileImage);
            }
            catch (InvalidDataException exception)
            {
                ModelState.AddModelError(nameof(model.ProfileImage), exception.Message);
                return View(model);
            }
        }

        student.FirstName = model.FirstName.Trim();
        student.LastName = model.LastName.Trim();
        student.Specialty = model.Specialty.Trim();
        student.Email = normalizedEmail;
        student.PhoneNumber = model.PhoneNumber.Trim();
        if (newImagePath is not null)
        {
            student.ProfileImagePath = newImagePath;
        }

        await db.SaveChangesAsync();
        if (newImagePath is not null && !string.IsNullOrEmpty(model.ExistingImagePath))
        {
            imageService.Delete(model.ExistingImagePath);
        }

        TempData["Success"] = "Студент деректері жаңартылды.";
        return RedirectToAction(nameof(Details), new { id = student.Id });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var student = await db.Students.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        return student is null ? NotFound() : View(student);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var student = await db.Students.FirstOrDefaultAsync(item => item.Id == id);
        if (student is null)
        {
            return NotFound();
        }

        db.Students.Remove(student);
        await db.SaveChangesAsync();
        if (!string.IsNullOrEmpty(student.ProfileImagePath))
        {
            imageService.Delete(student.ProfileImagePath);
        }

        TempData["Success"] = "Студент жойылды.";
        return RedirectToAction(nameof(Index));
    }
}
