using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoApp.Models;

public class User
{
    public int Id{get; set;}

    [Required, MaxLength(25)]
    public string Username{get; set;}= string.Empty;

    [Required]
    public string PasswordHash{get; set;}=string.Empty;

    public DateTime CreatedAt{get; set;}=DateTime.Now;

    [Required]
    public string Role{get; set;}="User";

    public int? DepartmentId{get; set;}

    [ForeignKey(nameof(DepartmentId))]
    public Department? Department{get; set;}

    public List<Todo> Todos{get; set;}=new();
    // her kullanıcının birden fazla görevi olabilir bu yüzden liste kullanıldı
    // one to many(bire çok) işlemi kullanıldı.
}