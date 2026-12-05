using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace тапсырма_6.ViewModels;

public class StudentFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Студенттің атын енгізіңіз.")]
    [StringLength(60, ErrorMessage = "Аты 60 таңбадан аспауы керек.")]
    [Display(Name = "Аты")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Студенттің тегін енгізіңіз.")]
    [StringLength(60, ErrorMessage = "Тегі 60 таңбадан аспауы керек.")]
    [Display(Name = "Тегі")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Мамандықты енгізіңіз.")]
    [StringLength(100, ErrorMessage = "Мамандық 100 таңбадан аспауы керек.")]
    [Display(Name = "Мамандығы")]
    public string Specialty { get; set; } = string.Empty;

    [Required(ErrorMessage = "Электрондық поштаны енгізіңіз.")]
    [EmailAddress(ErrorMessage = "Электрондық пошта пішімі дұрыс емес.")]
    [StringLength(120)]
    [Display(Name = "Электрондық пошта")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Телефон нөмірін енгізіңіз.")]
    [Phone(ErrorMessage = "Телефон нөмірінің пішімі дұрыс емес.")]
    [StringLength(30)]
    [Display(Name = "Телефон нөмірі")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Display(Name = "Профиль суреті")]
    public IFormFile? ProfileImage { get; set; }

    public string? ExistingImagePath { get; set; }
}
