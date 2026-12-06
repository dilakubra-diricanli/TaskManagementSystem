using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Controllers;

[Authorize]
public class TodoController : Controller
{
    private readonly AppDbContext _context;

    public TodoController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userIdClaim))
        {
            return RedirectToAction("Login", "Account");
        }

        int currentUserId = int.Parse(userIdClaim);

        var currentUser = _context.Users
            .Include(u => u.Department)
            .FirstOrDefault(u => u.Id == currentUserId);

        if (currentUser == null)
        {
            return RedirectToAction("Login", "Account");
        }

        ViewBag.UserRole = currentUser.Role;

        IQueryable<Todo> query = _context.Todos
            .Include(t => t.User)
            .ThenInclude(u => u.Department);

        if (currentUser.Role == "SuperAdmin")
        {
            
        }
        else if (currentUser.Role == "Admin")
        {
            query = query.Where(t => t.User!= null && t.User.DepartmentId == currentUser.DepartmentId);
        }
        else
        {
            query = query.Where(t => t.UserId == currentUser.Id);
        }

        var todoList = query
            .OrderByDescending(t => t.CreatedAt)
            .ToList();

        return View(todoList);
    }

    
    public IActionResult Create()
    {
        return View();
    }

   
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Todo item)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userIdClaim))
        {
            return RedirectToAction("Login", "Account");
        }

        item.UserId = int.Parse(userIdClaim);
        item.CreatedAt = DateTime.Now;

        if (ModelState.IsValid)
        {
            _context.Todos.Add(item);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ToggleComplete(int id)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userIdClaim))
        {
            return RedirectToAction("Login", "Account");
        }

        int currentUserId = int.Parse(userIdClaim);

        var currentUser = _context.Users.FirstOrDefault(u => u.Id == currentUserId);

        if (currentUser == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var todo = _context.Todos
            .Include(t => t.User)
            .FirstOrDefault(t => t.Id == id);

        if (todo == null)
        {
            return NotFound();
        }

        // Görevi yalnızca listede görebilen kişiler değiştirebilir:
        // SuperAdmin tüm görevleri, Admin kendi departmanındaki görevleri,
        // User ise yalnızca kendi görevlerini.
        bool yetkiliMi =
            currentUser.Role == "SuperAdmin" ||
            (currentUser.Role == "Admin" &&
             todo.User != null &&
             todo.User.DepartmentId == currentUser.DepartmentId) ||
            todo.UserId == currentUser.Id;

        if (!yetkiliMi)
        {
            return Unauthorized();
        }

        todo.IsCompleted = !todo.IsCompleted;
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }
}