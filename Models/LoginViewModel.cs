using System.ComponentModel.DataAnnotations;

namespace TodoApp.Models;

public class LoginViewModel
{
    
    [Required(ErrorMessage ="Kullanıcı adı zorunludur")]
    [StringLength(25, MinimumLength =3, ErrorMessage ="Kullanıcı adı 3-25 karakter arası olmak zorundadır")]
    public string Username{get; set;}=string.Empty;

    [Required(ErrorMessage ="Şifre zorunludur")]
    [DataType(DataType.Password)]
    public string Password{get; set;}=string.Empty;
}