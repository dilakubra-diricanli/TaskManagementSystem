using System.ComponentModel.DataAnnotations;

namespace TodoApp.Models;

public class AssignTaskViewModel
{
    [Required(ErrorMessage = "Kullanıcı seçimi zorunludur.")]
    [Display(Name = "Kullanıcı")]
    public int UserId { get; set; }

    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Görev başlığı zorunludur.")]
    [MaxLength(250)]
    [Display(Name = "Görev Başlığı")]
    public string Title { get; set; } = string.Empty;
}
