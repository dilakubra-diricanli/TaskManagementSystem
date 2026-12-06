using System.ComponentModel.DataAnnotations;

namespace TodoApp.Models;

public class Department
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty; 

    public List<User> Users { get; set; } = new();
}