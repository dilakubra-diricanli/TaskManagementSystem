using System.ComponentModel.DataAnnotations;

namespace TodoApp.Models;

public class EditUserViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    [StringLength(25, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3-25 karakter arası olmalıdır.")]
    [Display(Name = "Kullanıcı Adı")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Rol seçimi zorunludur.")]
    [Display(Name = "Rol")]
    public string Role { get; set; } = "User";

    [Display(Name = "Departman")]
    public int? DepartmentId { get; set; }

    [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Yeni Şifre (boş bırakılırsa değişmez)")]
    public string? NewPassword { get; set; }
}
