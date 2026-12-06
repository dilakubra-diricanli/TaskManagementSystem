using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Controllers;

public class AccountController : Controller
{
    private readonly AppDbContext _context;
    private readonly PasswordHasher<User> _passwordHasher;
    public AccountController(AppDbContext context)
    {
        _context=context;
        _passwordHasher=new PasswordHasher<User>();
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if(!ModelState.IsValid)
            return View(model);

        // " ali" ile "ali" farklı kullanıcı sayılmasın diye baştaki ve sondaki boşluklar silinir.
        var username = model.Username.Trim();

        bool userExists=await _context.Users.AnyAsync(u=>u.Username==username);
        if (userExists)
        {
            ModelState.AddModelError("Username", "Bu kullanıcı adı zaten kullanılıyor");
            return View(model);
        }

        var user =new User
        {
            Username=username
        };

        user.PasswordHash=_passwordHasher.HashPassword(user,model.Password);

        _context.Users.Add(user);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Kontrolden sonra, kayıttan önce aynı isimle başka bir kayıt oluşmuşsa
            // (örneğin butona iki kez hızlıca basılırsa) veritabanındaki benzersiz
            // index kaydı reddeder; kullanıcıya aynı hata mesajı gösterilir.
            ModelState.AddModelError("Username", "Bu kullanıcı adı zaten kullanılıyor");
            return View(model);
        }

        return RedirectToAction("Login", "Account");
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var username = model.Username.Trim();

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        if (user == null)
        {
            ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
            return View(model);
        }

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
            return View(model);
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username)
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity));

        return RedirectToAction("Index", "Home");
    }
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }

}