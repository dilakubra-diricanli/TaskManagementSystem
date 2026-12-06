using System.ComponentModel.DataAnnotations;

namespace TodoApp.Models;

public class Todo
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Görev başlığı zorunludur.")]
    [MaxLength(250)]
    [Display(Name = "Görev Başlığı")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Tamamlandı mı?")]
    public bool IsCompleted { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public int UserId { get; set; }

    public User? User { get; set; }
}