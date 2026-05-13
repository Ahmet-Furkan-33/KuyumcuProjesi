using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SQLitePCL;
using Microsoft.AspNetCore.Identity;
using KuyumcuApp.Models;

namespace KuyumcuApp.Controllers;

public class LoginController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly SignInManager<IdentityUser> _signInManager;

    public LoginController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, SignInManager<IdentityUser> signInManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _signInManager = signInManager;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Index(Admin model)
    {
        if(ModelState.IsValid)
        {
            var user = await _userManager.FindByNameAsync(model.AdminUserName);
            if (user != null)
            {
                // Giriş yapmadan önce varsa eski oturumu temizle
                await _signInManager.SignOutAsync();
                
                var result = await _signInManager.PasswordSignInAsync(model.AdminUserName, model.AdminPassword, true, true);
                
                if (result.Succeeded)
                {
                    await _userManager.ResetAccessFailedCountAsync(user);
                    await _userManager.SetLockoutEndDateAsync(user, null);
                    
                    return RedirectToAction("Index", "Home");
                }
                else if(result.IsLockedOut)
                {
                    var lockoutDate = await _userManager.GetLockoutEndDateAsync(user);
                    var timeLeft = lockoutDate.Value.UtcDateTime - DateTime.UtcNow;
                    ModelState.AddModelError("", $"Hesabınız geçici olarak kilitlenmiştir. Lütfen {timeLeft.Minutes} dakika sonra tekrar deneyiniz.");
                }
                else
                {
                    ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
                }
            }
            else
            {
                ModelState.AddModelError("", "Kullanıcı bulunamadı.");
            }
        }
        return View(model);
    }

    // --- EKLEDİĞİM ÇIKIŞ YAPMA METODU ---
    [HttpPost]
    [ValidateAntiForgeryToken] // CSRF saldırılarını önlemek için güvenlik önlemi
    public async Task<IActionResult> Logout()
    {
        // Oturumu sonlandır
        await _signInManager.SignOutAsync();
        
        // Çıkış yaptıktan sonra kullanıcıyı ana sayfaya yönlendir
        return RedirectToAction("Index", "Home");
    }
}