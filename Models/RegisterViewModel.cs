using System.ComponentModel.DataAnnotations;

namespace TodoApp.Models;

public class RegisterViewModel
{
    [Required(ErrorMessage ="Kullanıcı adı zorunludur")]
    [StringLength(25, MinimumLength =3, ErrorMessage ="Kullanıcı adı 3-25 karakter arası olmak zorundadır")]
    public String Username{get; set;}=string.Empty;

    [Required(ErrorMessage ="Şifre zorunludur")]
    [MinLength(6, ErrorMessage ="Şifre en az 6 karakter olmalıdır")]
    public string Password{get; set;}=string.Empty;

    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage ="Şifreler uyuşmuyor")]
    public string ConfirmPassword{get; set;}=string.Empty;

}
