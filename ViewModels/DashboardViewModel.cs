using тапсырма_6.Models;

namespace тапсырма_6.ViewModels;

public class DashboardViewModel
{
    public int TotalStudents { get; set; }
    public List<SpecialtyCountViewModel> SpecialtyCounts { get; set; } = [];
    public List<Student> RecentStudents { get; set; } = [];
}

public class SpecialtyCountViewModel
{
    public string Specialty { get; set; } = string.Empty;
    public int Count { get; set; }
}
