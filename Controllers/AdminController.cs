using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Controllers;

public class AdminController : Controller
{
    private readonly AppDbContext _context;
    private readonly PasswordHasher<User> _passwordHasher;

    private static readonly string[] AllowedRoles =
    [
        "User",
        "Admin",
        "SuperAdmin"
    ];


    public AdminController(AppDbContext context)
    {
        _context = context;
        _passwordHasher = new PasswordHasher<User>();
    }

    private IActionResult? RedirectIfNotAdmin()
    {
        var userIdClaim = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (string.IsNullOrEmpty(userIdClaim))
        {
            return RedirectToAction("Login", "Account");
        }


        var currentUser = _context.Users
            .FirstOrDefault(u => u.Id == int.Parse(userIdClaim));


        if (currentUser == null)
        {
            return RedirectToAction("Login", "Account");
        }


        if(currentUser.Role == "Admin" ||
           currentUser.Role == "SuperAdmin")
        {
            return null;
        }


        return RedirectToAction("Index","Home");
    }
    private User GetCurrentUser()
    {
        var userId = int.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier
            )!
        );

        return _context.Users
            .First(x => x.Id == userId);
    }

    private void LoadDepartmentsToViewBag(int? selectedId = null)
    {
        ViewBag.Departments = new SelectList(
            _context.Departments
            .OrderBy(d => d.Name),
            "Id",
            "Name",
            selectedId
        );
    }

    public IActionResult Index()
    {
        var redirect = RedirectIfNotAdmin();

        if(redirect != null)
            return redirect;

        var currentUser = GetCurrentUser();

        IQueryable<User> usersQuery =
            _context.Users;


        IQueryable<Todo> todosQuery =
            _context.Todos;

        if(currentUser.Role == "Admin")
        {
            usersQuery =
                usersQuery.Where(
                    u => u.DepartmentId ==
                    currentUser.DepartmentId
                );


            todosQuery =
                todosQuery.Where(
                    t => t.User!.DepartmentId ==
                    currentUser.DepartmentId
                );
        }

        ViewBag.TotalUsers =
            usersQuery.Count();


        ViewBag.TotalTodos =
            todosQuery.Count();


        ViewBag.CompletedTodos =
            todosQuery.Count(
                t => t.IsCompleted
            );


        ViewBag.PendingTodos =
            todosQuery.Count(
                t => !t.IsCompleted
            );

        var todos = todosQuery
            .Include(t => t.User)
            .ThenInclude(u => u!.Department)
            .OrderByDescending(
                t => t.CreatedAt
            )
            .Take(10)
            .ToList();

        ViewBag.Users =
            usersQuery
            .Include(u => u.Department)
            .OrderBy(u => u.Username)
            .ToList();

        return View(todos);
    }

    public IActionResult EditUser(int id)
    {
        var redirect = RedirectIfNotAdmin();

        if(redirect != null)
            return redirect;

        var currentUser = GetCurrentUser();

        var user = _context.Users
            .Include(u => u.Department)
            .FirstOrDefault(
                u => u.Id == id
            );

        if(user == null)
            return NotFound();


        if(currentUser.Role == "Admin" &&
           user.DepartmentId != currentUser.DepartmentId)
        {
            return Unauthorized();
        }

        LoadDepartmentsToViewBag(
            user.DepartmentId
        );

        var model = new EditUserViewModel
        {
            Id = user.Id,
            Username = user.Username,
            Role = user.Role,
            DepartmentId = user.DepartmentId
        };

        ViewBag.UserTodos =
            _context.Todos
            .Where(t => t.UserId == id)
            .OrderByDescending(
                t => t.CreatedAt
            )
            .ToList();

        return View(model);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult EditUser(
        EditUserViewModel model
    )
    {

        var redirect = RedirectIfNotAdmin();

        if(redirect != null)
            return redirect;

        var currentUser = GetCurrentUser();

        var user = _context.Users
            .Find(model.Id);

        if(user == null)
            return NotFound();

        if(currentUser.Role == "Admin" &&
           user.DepartmentId != currentUser.DepartmentId)
        {
            return Unauthorized();
        }

        if(!AllowedRoles.Contains(model.Role))
        {
            ModelState.AddModelError(
                "Role",
                "Geçersiz rol seçildi."
            );
        }

        if(currentUser.Role == "Admin" &&
        model.Role == "SuperAdmin")
        {
            ModelState.AddModelError(
                "Role",
                "Admin kullanıcıları SuperAdmin yapamaz."
            );
        }

        if(currentUser.Role == "Admin" &&
        user.Role != "User" &&
        user.Id != currentUser.Id)
        {
            ModelState.AddModelError(
                "Role",
                "Admin başka yetkili kullanıcıların rolünü değiştiremez."
            );
        }

        model.Username = model.Username?.Trim() ?? string.Empty;

        if(_context.Users.Any(
            u =>
            u.Username == model.Username &&
            u.Id != model.Id
        ))
        {
            ModelState.AddModelError(
                "Username",
                "Bu kullanıcı adı zaten kullanılıyor."
            );
        }

        if(!ModelState.IsValid)
        {
            LoadDepartmentsToViewBag(
                model.DepartmentId
            );

            return View(model);
        }

        user.Username = model.Username;

        if(currentUser.Role == "SuperAdmin")
        {
            user.Role = model.Role;
        }

        else if(currentUser.Role == "Admin")
        {

            if(model.Role == "SuperAdmin")
            {
                ModelState.AddModelError(
                    "Role",
                    "Admin yetkisiyle SuperAdmin oluşturamazsınız."
                );
            }
            else
            {
                user.Role = model.Role;
            }

        }

        if(currentUser.Role == "SuperAdmin")
        {
            user.DepartmentId = model.DepartmentId;
        }

        else if(currentUser.Role == "Admin")
        {
            user.DepartmentId = currentUser.DepartmentId;
        }


        if(currentUser.Role == "Admin" &&
            user != null &&
            user.DepartmentId != currentUser.DepartmentId)
        {
            return Unauthorized();
        }

        if(user.Role == "SuperAdmin" &&
            currentUser.Role == "Admin")
        {
            return Unauthorized();
        }   


        if(!string.IsNullOrWhiteSpace(
            model.NewPassword
        ))
        {
            user.PasswordHash =
                _passwordHasher.HashPassword(
                    user,
                    model.NewPassword
                );
        }

        _context.SaveChanges();


        TempData["SuccessMessage"] ="Kullanıcı güncellendi.";


        return RedirectToAction(
            nameof(Index)
        );
    }

    public IActionResult AssignTask(int? userId)
    {

        var redirect = RedirectIfNotAdmin();

        if(redirect != null)
            return redirect;

        var currentUser = GetCurrentUser();

        IQueryable<User> usersQuery =
            _context.Users;

        if(currentUser.Role == "Admin")
        {
            usersQuery =
                usersQuery.Where(
                    u =>
                    u.DepartmentId ==
                    currentUser.DepartmentId
                );
        }

        ViewBag.Users =
            new SelectList(
                usersQuery.OrderBy(
                    u=>u.Username
                ),
                "Id",
                "Username",
                userId
            );

        return View(
            new AssignTaskViewModel()
        );
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AssignTask(
        AssignTaskViewModel model
    )
    {

        var redirect = RedirectIfNotAdmin();

        if(redirect != null)
            return redirect;

        var currentUser = GetCurrentUser();

        var user =
            _context.Users
            .FirstOrDefault(
                u => u.Id == model.UserId
            );

        if(user == null)
        {
            ModelState.AddModelError(
                "UserId",
                "Kullanıcı bulunamadı."
            );
        }

        if(currentUser.Role == "Admin" &&
           user != null &&
           user.DepartmentId != currentUser.DepartmentId)
        {
            return Unauthorized();
        }

        if(!ModelState.IsValid)
        {
            // Form hatalı dönerse kullanıcı listesi boş kalmasın diye tekrar yüklenir.
            IQueryable<User> usersQuery = _context.Users;

            if(currentUser.Role == "Admin")
            {
                usersQuery = usersQuery.Where(
                    u => u.DepartmentId == currentUser.DepartmentId
                );
            }

            ViewBag.Users = new SelectList(
                usersQuery.OrderBy(u => u.Username),
                "Id",
                "Username",
                model.UserId
            );

            return View(model);
        }

        var todo = new Todo
        {
            Title = model.Title,
            UserId = model.UserId,
            CreatedAt = DateTime.Now,
            IsCompleted = false
        };

        _context.Todos.Add(todo);

        _context.SaveChanges();

        TempData["SuccessMessage"] =
            $"'{model.Title}' görevi {user!.Username} kullanıcısına atandı.";

        return RedirectToAction(
            nameof(Index)
        );
    }

}