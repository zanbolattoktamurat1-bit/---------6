using тапсырма_6.Models;

namespace тапсырма_6.ViewModels;

public class StudentListViewModel
{
    public List<Student> Students { get; set; } = [];
    public string? SearchString { get; set; }
    public int PageNumber { get; set; }
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
}
