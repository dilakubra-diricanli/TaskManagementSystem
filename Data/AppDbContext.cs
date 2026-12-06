using Microsoft.EntityFrameworkCore;
using TodoApp.Models;

namespace TodoApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
    {
        
    }

    public DbSet<User> Users{get; set;}
    public DbSet<Todo> Todos { get; set; }
    public DbSet<Department> Departments{get; set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aynı kullanıcı adıyla ikinci bir kayıt veritabanı seviyesinde engellenir.
        // Kodda yapılan kontrol aşılsa bile (örneğin aynı anda gelen iki istek)
        // veritabanı bu kaydı kabul etmez.
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();
    }
}